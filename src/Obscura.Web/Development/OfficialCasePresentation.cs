using System.Data;
using System.Security.Cryptography;
using Microsoft.EntityFrameworkCore;
using Obscura.Web.Data;
using Obscura.Web.Models.Cases;
using Obscura.Web.Services.Cases;

namespace Obscura.Web.Development;

internal static class OfficialCasePresentation
{
    public static async Task<int> RefreshAsync(
        ApplicationDbContext db, CaseMediaStorage storage, IReadOnlyList<OfficialCasePack> packs)
    {
        var newFiles = new List<(Guid CaseId, string StorageName)>();
        var previousFiles = new HashSet<(Guid CaseId, string StorageName)>();
        var refreshed = new List<string>();
        var committing = false;

        try
        {
            await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
            foreach (var pack in packs)
            {
                var current = await db.Cases.SingleOrDefaultAsync(c =>
                    c.Code == pack.Case.Code && c.Slug == pack.Case.Slug && c.Status == CaseStatus.Published);
                if (current is null)
                {
                    throw new InvalidDataException($"{pack.Case.Code} is missing from the published cases. Run Open-OBSCURA-Stage11.cmd first.");
                }

                var media = await db.CaseMedia.Where(m => m.CaseId == current.Id).ToListAsync();
                var mediaIds = new Dictionary<Guid, Guid>();
                foreach (var artwork in pack.Rows.OfType<CaseMedia>().Where(m => pack.RedesignedMediaIds.Contains(m.Id)))
                {
                    var matches = media.Where(m => m.OriginalName == artwork.OriginalName
                        && m.Role == artwork.Role && m.Access == artwork.Access).ToArray();
                    if (matches is not [var item])
                    {
                        throw Missing(pack, artwork.OriginalName);
                    }

                    var bytes = pack.Images[artwork.Id];
                    if (!await HasSameImageAsync(storage, item, bytes))
                    {
                        using var source = new MemoryStream(bytes, writable: false);
                        var upload = new FormFile(source, 0, source.Length, "image", artwork.OriginalName)
                        {
                            Headers = new HeaderDictionary(),
                            ContentType = artwork.ContentType
                        };
                        var result = await storage.SaveUploadedImageAsync(current.Id, artwork.Role, upload);
                        var saved = result.Media
                            ?? throw new InvalidDataException($"{pack.Case.Code}: could not save {artwork.OriginalName} ({result.ErrorKey}).");
                        newFiles.Add((current.Id, saved.StorageName));
                        previousFiles.Add((current.Id, item.StorageName));
                        item.StorageName = saved.StorageName;
                    }

                    item.ContentType = artwork.ContentType;
                    item.SizeBytes = artwork.SizeBytes;
                    item.Width = artwork.Width;
                    item.Height = artwork.Height;
                    item.AltEn = artwork.AltEn;
                    item.AltAr = artwork.AltAr;
                    mediaIds.Add(artwork.Id, item.Id);
                }

                if (mediaIds.TryGetValue(pack.Cover, out var coverId) && current.CoverMediaId != coverId)
                {
                    throw Missing(pack, "the current cover");
                }

                await UpdateStoryAsync(db, current.Id, pack, mediaIds);
                await UpdatePinsAsync(db, current.Id, pack, mediaIds);
                // These are presentation changes to the current published revision.
                await db.SaveChangesAsync();
                refreshed.Add(current.Code);
            }

            committing = true;
            await transaction.CommitAsync();
        }
        catch
        {
            if (!committing)
            {
                foreach (var (caseId, storageName) in newFiles)
                {
                    storage.DeleteFile(caseId, storageName);
                }
            }
            else
            {
                Console.Error.WriteLine("Commit outcome is uncertain. The new images were kept for database recovery.");
            }
            throw;
        }

        var removed = 0;
        foreach (var (caseId, oldName) in previousFiles)
        {
            // Only remove a file that this successful refresh replaced and the case no longer references.
            if (await db.CaseMedia.AnyAsync(m => m.CaseId == caseId && m.StorageName == oldName)
                || !storage.FileExists(caseId, oldName))
            {
                continue;
            }

            storage.DeleteFile(caseId, oldName);
            if (!storage.FileExists(caseId, oldName))
            {
                removed++;
            }
        }

        Console.WriteLine($"Case presentation ready: {string.Join(", ", refreshed)}. " +
            $"Replaced {newFiles.Count} media files and removed {removed} unused previous copies.");
        return 0;
    }

    private static async Task<bool> HasSameImageAsync(CaseMediaStorage storage, CaseMedia current, byte[] bytes)
    {
        await using var present = storage.OpenRead(current.CaseId, current.StorageName);
        return present is not null && present.Length == bytes.LongLength
            && (await SHA256.HashDataAsync(present)).SequenceEqual(SHA256.HashData(bytes));
    }

    private static async Task UpdateStoryAsync(ApplicationDbContext db, Guid caseId,
        OfficialCasePack pack, Dictionary<Guid, Guid> mediaIds)
    {
        var chapters = await db.StoryChapters.Where(ch => ch.CaseId == caseId).ToListAsync();
        foreach (var authored in pack.Rows.OfType<StoryChapter>())
        {
            var chapter = chapters.SingleOrDefault(ch => ch.Order == authored.Order)
                ?? throw Missing(pack, $"story chapter {authored.Order}");
            if (authored.MediaId is Guid artId && mediaIds.TryGetValue(artId, out var storyArt)
                && chapter.MediaId != storyArt)
            {
                throw Missing(pack, $"the current picture of story chapter {authored.Order}");
            }
            chapter.TitleEn = authored.TitleEn;
            chapter.TitleAr = authored.TitleAr;
            chapter.BodyEn = authored.BodyEn;
            chapter.BodyAr = authored.BodyAr;
            chapter.CaptionEn = authored.CaptionEn;
            chapter.CaptionAr = authored.CaptionAr;
        }
    }

    private static async Task UpdatePinsAsync(ApplicationDbContext db, Guid caseId,
        OfficialCasePack pack, Dictionary<Guid, Guid> mediaIds)
    {
        var locations = await db.Locations.Where(l => l.CaseId == caseId).ToListAsync();
        var pins = await db.SceneHotspots.Where(h => h.CaseId == caseId).ToListAsync();
        foreach (var authored in pack.Rows.OfType<Location>())
        {
            if (authored.PanoramaMediaId is not Guid panorama || !mediaIds.TryGetValue(panorama, out var panoramaId))
            {
                continue;
            }
            var location = locations.SingleOrDefault(l => l.Key == authored.Key && l.PanoramaMediaId == panoramaId)
                ?? throw Missing(pack, $"location {authored.Key} and its picture");
            foreach (var authoredPin in pack.Rows.OfType<SceneHotspot>().Where(h => h.LocationId == authored.Id))
            {
                var pin = pins.SingleOrDefault(h => h.LocationId == location.Id && h.Key == authoredPin.Key)
                    ?? throw Missing(pack, $"pin {authored.Key}/{authoredPin.Key}");
                pin.X = authoredPin.X;
                pin.Y = authoredPin.Y;
            }
        }
    }

    private static InvalidDataException Missing(OfficialCasePack pack, string record) =>
        new($"{pack.Case.Code}: could not match {record} to the official package. The refresh was cancelled.");
}
