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

    public string RootPath { get; }

    public CaseMediaStorage(IWebHostEnvironment environment, IConfiguration configuration)
    {
        var configured = configuration["Storage:CaseMediaPath"];
        var relativeOrAbsolute = string.IsNullOrWhiteSpace(configured) ? "App_Data/case-media" : configured.Trim();
        var combined = Path.IsPathRooted(relativeOrAbsolute)
            ? relativeOrAbsolute
            : Path.Combine(environment.ContentRootPath, relativeOrAbsolute);
        RootPath = Path.GetFullPath(combined);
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
        await using var output = new FileStream(targetPath, FileMode.CreateNew, FileAccess.Write, FileShare.None, 81920, useAsync: true);
        await buffer.CopyToAsync(output, cancellationToken);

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
        return File.Exists(path)
            ? new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read, 65536, useAsync: true)
            : null;
    }

    public void DeleteFile(Guid caseId, string storageName)
    {
        if (!SafeStorageNameRegex.IsMatch(storageName))
        {
            return;
        }

        var path = ResolveMediaPath(caseId, storageName);
        if (File.Exists(path))
        {
            File.Delete(path);
        }
    }

    public void DeleteCaseDirectory(Guid caseId)
    {
        var caseDir = ResolveCaseDirectory(caseId);
        if (Directory.Exists(caseDir))
        {
            Directory.Delete(caseDir, recursive: true);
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
        var normalizedRoot = root.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)
            + Path.DirectorySeparatorChar;
        if (!candidate.StartsWith(normalizedRoot, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("Media path escapes the configured storage root.");
        }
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
        if (data.Length < 24)
        {
            return false;
        }

        ReadOnlySpan<byte> sig = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];
        if (!data[..8].SequenceEqual(sig))
        {
            return false;
        }

        // First chunk must be IHDR ("IHDR" = 49 48 44 52)
        if (data[12] != (byte)'I' || data[13] != (byte)'H' || data[14] != (byte)'D' || data[15] != (byte)'R')
        {
            return false;
        }

        var w = BinaryPrimitives.ReadUInt32BigEndian(data.Slice(16, 4));
        var h = BinaryPrimitives.ReadUInt32BigEndian(data.Slice(20, 4));
        if (w == 0 || h == 0 || w > int.MaxValue || h > int.MaxValue)
        {
            return false;
        }

        width = (int)w;
        height = (int)h;
        return true;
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

            if (marker == 0xD9 || marker == 0xDA)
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

            var isSof = marker is (>= 0xC0 and <= 0xC3) or (>= 0xC5 and <= 0xC7) or (>= 0xC9 and <= 0xCB) or (>= 0xCD and <= 0xCF);
            if (isSof)
            {
                if (segmentLength < 7)
                {
                    return false;
                }

                height = BinaryPrimitives.ReadUInt16BigEndian(data.Slice(i + 3, 2));
                width = BinaryPrimitives.ReadUInt16BigEndian(data.Slice(i + 5, 2));
                return width > 0 && height > 0;
            }

            i += segmentLength;
        }

        return false;
    }

    private static bool TryReadWebP(ReadOnlySpan<byte> data, out int width, out int height)
    {
        width = 0;
        height = 0;
        if (data.Length < 30)
        {
            return false;
        }

        if (data[0] != (byte)'R' || data[1] != (byte)'I' || data[2] != (byte)'F' || data[3] != (byte)'F' ||
            data[8] != (byte)'W' || data[9] != (byte)'E' || data[10] != (byte)'B' || data[11] != (byte)'P')
        {
            return false;
        }

        var chunk = data.Slice(12, 4);
        if (chunk[0] == (byte)'V' && chunk[1] == (byte)'P' && chunk[2] == (byte)'8' && chunk[3] == (byte)' ')
        {
            // Lossy VP8: frame tag (3 bytes at 20..22), sync code 9D 01 2A at 23..25
            if (data[23] != 0x9D || data[24] != 0x01 || data[25] != 0x2A)
            {
                return false;
            }

            width = BinaryPrimitives.ReadUInt16LittleEndian(data.Slice(26, 2)) & 0x3FFF;
            height = BinaryPrimitives.ReadUInt16LittleEndian(data.Slice(28, 2)) & 0x3FFF;
            return width > 0 && height > 0;
        }

        if (chunk[0] == (byte)'V' && chunk[1] == (byte)'P' && chunk[2] == (byte)'8' && chunk[3] == (byte)'L')
        {
            if (data.Length < 25 || data[20] != 0x2F)
            {
                return false;
            }

            var bits = BinaryPrimitives.ReadUInt32LittleEndian(data.Slice(21, 4));
            width = (int)(bits & 0x3FFF) + 1;
            height = (int)((bits >> 14) & 0x3FFF) + 1;
            return width > 0 && height > 0;
        }

        if (chunk[0] == (byte)'V' && chunk[1] == (byte)'P' && chunk[2] == (byte)'8' && chunk[3] == (byte)'X')
        {
            width = (data[24] | (data[25] << 8) | (data[26] << 16)) + 1;
            height = (data[27] | (data[28] << 8) | (data[29] << 16)) + 1;
            return width > 0 && height > 0;
        }

        return false;
    }
}
