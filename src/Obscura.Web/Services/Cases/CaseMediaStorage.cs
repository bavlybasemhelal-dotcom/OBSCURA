using System.Buffers.Binary;
using System.Text.RegularExpressions;
using Obscura.Web.Models.Cases;

namespace Obscura.Web.Services.Cases;

public sealed record StoredMediaInfo(
    string StorageName,
    string OriginalName,
    string ContentType,
    long SizeBytes,
    int Width,
    int Height);

public sealed record MediaSaveOutcome(bool Succeeded, StoredMediaInfo? Media, string? ErrorKey)
{
    public static MediaSaveOutcome Ok(StoredMediaInfo media) => new(true, media, null);
    public static MediaSaveOutcome Fail(string errorKey) => new(false, null, errorKey);
}

public sealed class CaseMediaStorage
{
    public const long MaxFileBytes = 10 * 1024 * 1024;
    public const int MaxDimension = 8192;

    private static readonly Regex SafeStorageNameRegex = new(
        @"^[a-z0-9][a-z0-9_-]{0,119}\.(png|jpe?g|webp)$",
        RegexOptions.Compiled | RegexOptions.CultureInvariant);

    private readonly ILogger<CaseMediaStorage> logger;
    public string RootPath { get; }

    public CaseMediaStorage(IWebHostEnvironment environment, IConfiguration configuration, ILogger<CaseMediaStorage> logger)
    {
        this.logger = logger;
        var configured = configuration["Storage:CaseMediaPath"];
        var relativeOrAbsolute = string.IsNullOrWhiteSpace(configured) ? "App_Data/case-media" : configured.Trim();
        var combined = Path.IsPathRooted(relativeOrAbsolute)
            ? relativeOrAbsolute
            : Path.Combine(environment.ContentRootPath, relativeOrAbsolute);
        RootPath = Path.GetFullPath(combined);
        var webRoot = Path.GetFullPath(environment.WebRootPath ?? Path.Combine(environment.ContentRootPath, "wwwroot"));
        if (IsWithin(RootPath, webRoot) || IsWithin(webRoot, RootPath))
        {
            throw new InvalidOperationException("Case media must use a dedicated directory outside the web root.");
        }
    }

    public async Task<MediaSaveOutcome> SaveUploadedImageAsync(
        Guid caseId,
        MediaRole role,
        IFormFile? file,
        CancellationToken cancellationToken = default)
    {
        if (file is null || file.Length <= 0)
        {
            return MediaSaveOutcome.Fail("MediaFileRequired");
        }

        if (file.Length > MaxFileBytes)
        {
            return MediaSaveOutcome.Fail("MediaFileTooLarge");
        }

        var originalFileName = Path.GetFileName(file.FileName ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(originalFileName))
        {
            originalFileName = "upload.png";
        }
        if (originalFileName.Length > 255)
        {
            originalFileName = originalFileName[..255];
        }

        var extension = Path.GetExtension(originalFileName).ToLowerInvariant();
        if (extension is not (".png" or ".jpg" or ".jpeg" or ".webp"))
        {
            return MediaSaveOutcome.Fail("MediaUnsupportedType");
        }

        await using var buffer = new MemoryStream((int)Math.Min(file.Length, MaxFileBytes));
        await file.CopyToAsync(buffer, cancellationToken);
        if (buffer.Length <= 0 || buffer.Length > MaxFileBytes)
        {
            return MediaSaveOutcome.Fail("MediaFileTooLarge");
        }

        var byteLength = (int)buffer.Length;
        if (!InspectBufferedImage(buffer.GetBuffer(), byteLength, extension, file.ContentType,
                out var detectedMime, out var width, out var height, out var errorKey))
        {
            return MediaSaveOutcome.Fail(errorKey);
        }

        var normalizedExt = detectedMime switch
        {
            "image/png" => "png",
            "image/jpeg" => extension == ".jpeg" ? "jpeg" : "jpg",
            "image/webp" => "webp",
            _ => "png"
        };

        var prefix = role.ToString().ToLowerInvariant();
        var storageName = $"{prefix}-{Guid.NewGuid():N}.{normalizedExt}";
        if (!SafeStorageNameRegex.IsMatch(storageName))
        {
            return MediaSaveOutcome.Fail("MediaInvalidSignature");
        }

        var caseDir = ResolveCaseDirectory(caseId);
        Directory.CreateDirectory(caseDir);
        var targetPath = ResolveMediaPath(caseId, storageName);

        buffer.Position = 0;
        var created = false;
        try
        {
            await using var output = new FileStream(targetPath, FileMode.CreateNew, FileAccess.Write, FileShare.None, 81920, useAsync: true);
            created = true;
            await buffer.CopyToAsync(output, cancellationToken);
        }
        catch
        {
            if (created)
            {
                DeleteFile(caseId, storageName);
            }
            throw;
        }

        return MediaSaveOutcome.Ok(new StoredMediaInfo(
            storageName,
            originalFileName,
            detectedMime,
            byteLength,
            width,
            height));
    }

    private static bool InspectBufferedImage(
        byte[] buffer,
        int length,
        string extension,
        string? rawContentType,
        out string detectedMime,
        out int width,
        out int height,
        out string errorKey)
    {
        var bytes = buffer.AsSpan(0, length);
        if (!TryInspectImage(bytes, out detectedMime, out width, out height))
        {
            errorKey = "MediaInvalidSignature";
            return false;
        }

        if (!ExtensionMatchesMime(extension, detectedMime))
        {
            errorKey = "MediaInvalidSignature";
            return false;
        }

        if (!string.IsNullOrWhiteSpace(rawContentType))
        {
            var declared = rawContentType.Split(';', 2)[0].Trim().ToLowerInvariant();
            if (declared != "application/octet-stream" && !DeclaredMimeCompatible(declared, detectedMime))
            {
                errorKey = "MediaInvalidSignature";
                return false;
            }
        }

        if (width < 1 || height < 1 || width > MaxDimension || height > MaxDimension)
        {
            errorKey = "MediaDimensionsOutOfRange";
            return false;
        }

        errorKey = string.Empty;
        return true;
    }

    public bool FileExists(Guid caseId, string storageName)
    {
        if (!SafeStorageNameRegex.IsMatch(storageName))
        {
            return false;
        }

        var path = ResolveMediaPath(caseId, storageName);
        return File.Exists(path);
    }

    public FileStream? OpenRead(Guid caseId, string storageName)
    {
        if (!SafeStorageNameRegex.IsMatch(storageName))
        {
            return null;
        }

        var path = ResolveMediaPath(caseId, storageName);
        try
        {
            return new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read | FileShare.Delete, 65536, useAsync: true);
        }
        catch (IOException ex) when (ex is FileNotFoundException or DirectoryNotFoundException)
        {
            return null;
        }
    }

    public void DeleteFile(Guid caseId, string storageName)
    {
        if (!SafeStorageNameRegex.IsMatch(storageName))
        {
            return;
        }

        var path = ResolveMediaPath(caseId, storageName);
        try
        {
            File.Delete(path);
        }
        catch (DirectoryNotFoundException)
        {
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            logger.LogWarning(ex, "Could not remove a local media file for case {CaseId}.", caseId);
        }
    }

    public void DeleteCaseDirectory(Guid caseId)
    {
        var caseDir = ResolveCaseDirectory(caseId);
        try
        {
            Directory.Delete(caseDir, recursive: true);
        }
        catch (DirectoryNotFoundException)
        {
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            logger.LogWarning(ex, "Could not remove the local media directory for case {CaseId}.", caseId);
        }
    }

    private string ResolveCaseDirectory(Guid caseId)
    {
        var dir = Path.GetFullPath(Path.Combine(RootPath, caseId.ToString("N")));
        EnsureUnderRoot(dir, RootPath);
        return dir;
    }

    private string ResolveMediaPath(Guid caseId, string storageName)
    {
        if (!SafeStorageNameRegex.IsMatch(storageName))
        {
            throw new InvalidOperationException("Unsafe media file name.");
        }

        var caseDir = ResolveCaseDirectory(caseId);
        var full = Path.GetFullPath(Path.Combine(caseDir, storageName));
        EnsureUnderRoot(full, caseDir);
        return full;
    }

    private static void EnsureUnderRoot(string candidate, string root)
    {
        if (!IsWithin(candidate, root) || Path.GetRelativePath(root, candidate) == ".")
        {
            throw new InvalidOperationException("Media path escapes the configured storage root.");
        }
    }

    private static bool IsWithin(string candidate, string root)
    {
        var relative = Path.GetRelativePath(root, candidate);
        return !Path.IsPathRooted(relative)
            && relative != ".."
            && !relative.StartsWith(".." + Path.DirectorySeparatorChar, StringComparison.Ordinal);
    }

    private static bool ExtensionMatchesMime(string extension, string mime) => (extension, mime) switch
    {
        (".png", "image/png") => true,
        (".jpg" or ".jpeg", "image/jpeg") => true,
        (".webp", "image/webp") => true,
        _ => false
    };

    private static bool DeclaredMimeCompatible(string declared, string detected) => (declared, detected) switch
    {
        ("image/png", "image/png") => true,
        ("image/jpeg" or "image/jpg" or "image/pjpeg", "image/jpeg") => true,
        ("image/webp", "image/webp") => true,
        _ => false
    };

    public static bool TryInspectImage(ReadOnlySpan<byte> data, out string contentType, out int width, out int height)
    {
        if (TryReadPng(data, out width, out height))
        {
            contentType = "image/png";
            return true;
        }

        if (TryReadJpeg(data, out width, out height))
        {
            contentType = "image/jpeg";
            return true;
        }

        if (TryReadWebP(data, out width, out height))
        {
            contentType = "image/webp";
            return true;
        }

        contentType = string.Empty;
        width = 0;
        height = 0;
        return false;
    }

    private static bool TryReadPng(ReadOnlySpan<byte> data, out int width, out int height)
    {
        width = 0;
        height = 0;
        if (data.Length < 33)
        {
            return false;
        }

        ReadOnlySpan<byte> sig = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];
        if (!data[..8].SequenceEqual(sig))
        {
            return false;
        }

        if (BinaryPrimitives.ReadUInt32BigEndian(data[8..12]) != 13 || !data[12..16].SequenceEqual("IHDR"u8))
        {
            return false;
        }

        var w = BinaryPrimitives.ReadUInt32BigEndian(data.Slice(16, 4));
        var h = BinaryPrimitives.ReadUInt32BigEndian(data.Slice(20, 4));
        if (w == 0 || h == 0 || w > int.MaxValue || h > int.MaxValue)
        {
            return false;
        }

        var hasImageData = false;
        for (var offset = 33; data.Length - offset >= 12;)
        {
            var length = BinaryPrimitives.ReadUInt32BigEndian(data.Slice(offset, 4));
            if (length > data.Length - offset - 12) return false;
            var kind = data.Slice(offset + 4, 4);
            offset += 12 + (int)length;
            if (kind.SequenceEqual("IDAT"u8) && length > 0) hasImageData = true;
            if (kind.SequenceEqual("IEND"u8))
            {
                if (!hasImageData || length != 0 || offset != data.Length) return false;
                width = (int)w;
                height = (int)h;
                return true;
            }
        }
        return false;
    }

    private static bool TryReadJpeg(ReadOnlySpan<byte> data, out int width, out int height)
    {
        width = 0;
        height = 0;
        if (data.Length < 4 || data[0] != 0xFF || data[1] != 0xD8)
        {
            return false;
        }

        var i = 2;
        while (i + 1 < data.Length)
        {
            if (data[i] != 0xFF)
            {
                return false;
            }

            while (i < data.Length && data[i] == 0xFF)
            {
                i++;
            }

            if (i >= data.Length)
            {
                return false;
            }

            var marker = data[i++];
            if (marker == 0x00 || marker == 0x01 || (marker >= 0xD0 && marker <= 0xD7))
            {
                continue;
            }

            if (marker == 0xD9)
            {
                return false;
            }

            if (i + 2 > data.Length)
            {
                return false;
            }

            var segmentLength = BinaryPrimitives.ReadUInt16BigEndian(data.Slice(i, 2));
            if (segmentLength < 2 || i + segmentLength > data.Length)
            {
                return false;
            }

            if (marker == 0xDA)
            {
                return width > 0 && height > 0 && segmentLength >= 6
                    && data.Length > i + segmentLength + 2 && data[^2] == 0xFF && data[^1] == 0xD9;
            }

            var isSof = marker is (>= 0xC0 and <= 0xC3) or (>= 0xC5 and <= 0xC7) or (>= 0xC9 and <= 0xCB) or (>= 0xCD and <= 0xCF);
            if (isSof)
            {
                if (segmentLength < 7)
                {
                    return false;
                }

                height = BinaryPrimitives.ReadUInt16BigEndian(data.Slice(i + 3, 2));
                width = BinaryPrimitives.ReadUInt16BigEndian(data.Slice(i + 5, 2));
            }

            i += segmentLength;
        }

        return false;
    }

    private static bool TryReadWebP(ReadOnlySpan<byte> data, out int width, out int height)
    {
        width = 0;
        height = 0;
        if (data.Length < 20)
        {
            return false;
        }

        if (data[0] != (byte)'R' || data[1] != (byte)'I' || data[2] != (byte)'F' || data[3] != (byte)'F' ||
            data[8] != (byte)'W' || data[9] != (byte)'E' || data[10] != (byte)'B' || data[11] != (byte)'P')
        {
            return false;
        }

        if (BinaryPrimitives.ReadUInt32LittleEndian(data[4..8]) != data.Length - 8) return false;

        var chunk = data[12..16];
        var length = BinaryPrimitives.ReadUInt32LittleEndian(data[16..20]);
        var paddedChunkLength = (long)length + (length & 1);
        if (paddedChunkLength > data.Length - 20) return false;
        if (chunk.SequenceEqual("VP8 "u8))
        {
            // Lossy VP8: frame tag (3 bytes at 20..22), sync code 9D 01 2A at 23..25
            if (length <= 10 || paddedChunkLength != data.Length - 20
                || data[23] != 0x9D || data[24] != 0x01 || data[25] != 0x2A)
            {
                return false;
            }

            width = BinaryPrimitives.ReadUInt16LittleEndian(data.Slice(26, 2)) & 0x3FFF;
            height = BinaryPrimitives.ReadUInt16LittleEndian(data.Slice(28, 2)) & 0x3FFF;
            return width > 0 && height > 0;
        }

        if (chunk.SequenceEqual("VP8L"u8))
        {
            if (length <= 5 || paddedChunkLength != data.Length - 20 || data[20] != 0x2F)
            {
                return false;
            }

            var bits = BinaryPrimitives.ReadUInt32LittleEndian(data.Slice(21, 4));
            if ((bits >> 29) != 0) return false;
            width = (int)(bits & 0x3FFF) + 1;
            height = (int)((bits >> 14) & 0x3FFF) + 1;
            return width > 0 && height > 0;
        }

        if (chunk.SequenceEqual("VP8X"u8) && length == 10)
        {
            var hasFrame = false;
            var offset = 30;
            for (; data.Length - offset >= 8;)
            {
                var kind = data.Slice(offset, 4);
                var size = BinaryPrimitives.ReadUInt32LittleEndian(data.Slice(offset + 4, 4));
                var paddedLength = (long)size + (size & 1);
                if (paddedLength > data.Length - offset - 8) return false;
                hasFrame |= (kind.SequenceEqual("VP8 "u8) && size > 10)
                    || (kind.SequenceEqual("VP8L"u8) && size > 5)
                    || (kind.SequenceEqual("ANMF"u8) && size > 16);
                offset += 8 + (int)paddedLength;
            }
            if (!hasFrame || offset != data.Length) return false;
            width = (data[24] | (data[25] << 8) | (data[26] << 16)) + 1;
            height = (data[27] | (data[28] << 8) | (data[29] << 16)) + 1;
            return width > 0 && height > 0;
        }

        return false;
    }
}
