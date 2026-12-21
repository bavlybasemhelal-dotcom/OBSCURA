using System.Data;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Obscura.Web.Data;
using Obscura.Web.Models.Cases;
using Obscura.Web.Services.Cases;

namespace Obscura.Web.Development;

internal static class OfficialCaseSetup
{
    private static readonly string[] SeedCodes = ["OBS-E01", "OBS-E02", "OBS-M01", "OBS-M02", "OBS-H01", "OBS-H02"];

    public static async Task<int> RunAsync(WebApplication app, string[] args)
    {
        if (!app.Environment.IsDevelopment() || args.Length != 2 || !Path.IsPathFullyQualified(args[1]))
        {
            Console.Error.WriteLine("Use Development and supply the absolute docs/case-packs directory.");
            return 1;
        }

        var seed = args[0] == "--seed-official-cases";
        var refresh = args[0] == "--refresh-official-case-presentation";
        await using var scope = app.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var validator = scope.ServiceProvider.GetRequiredService<CasePublicationValidator>();
        var storage = scope.ServiceProvider.GetRequiredService<CaseMediaStorage>();
        var createdMediaDirectories = new List<Guid>();
        var committing = false;
        var current = "case packages";

        try
        {
            var packs = new List<OfficialCasePack>();
            foreach (var (prefix, difficulty, count) in new[]
            {
                ('E', CaseDifficulty.Easy, 4), ('M', CaseDifficulty.Medium, 5), ('H', CaseDifficulty.Hard, 4)
            })
            {
                for (var number = 1; number <= count; number++)
                {
                    current = $"OBS-{prefix}{number:D2}";
                    if ((seed || refresh) && !SeedCodes.Contains(current))
                    {
                        continue;
                    }
                    var pack = OfficialCasePack.Read(db, args[1], current, difficulty);
                    pack.Case.CoverMediaId = pack.Cover;
                    var validation = await validator.ValidatePackAsync(pack.Case, pack.Category, pack.Rows);
                    RequireValid(validation);
                    packs.Add(pack);
                    Console.WriteLine($"{current}: pack, assets, and publication rules validated.");
                }
            }
            if (!seed && !refresh)
            {
                Console.WriteLine($"Validated {packs.Count} case packages without connecting to PostgreSQL.");
                return 0;
            }

            var connection = new NpgsqlConnectionStringBuilder(app.Configuration.GetConnectionString("Obscura"));
            if (connection.Host is not ("localhost" or "127.0.0.1" or "::1") || string.IsNullOrWhiteSpace(connection.Database))
            {
                throw new InvalidDataException("Configure an explicit local PostgreSQL database before updating case content.");
            }
            if (refresh)
            {
                return await OfficialCasePresentation.RefreshAsync(db, storage, packs);
            }
            Console.WriteLine($"Seeding into local PostgreSQL database {connection.Database}.");

            await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
            var added = 0;
            foreach (var pack in packs)
            {
                var entry = pack.Case;
                current = entry.Code;
                var conflicts = await db.Cases.AsNoTracking()
                    .Where(row => row.Code == entry.Code || row.Slug == entry.Slug).ToListAsync();
                if (conflicts.Count != 0)
                {
                    if (conflicts is not [{ Status: CaseStatus.Published } existing]
                        || existing.Code != entry.Code)
                    {
                        throw new InvalidDataException("The canonical code or slug is occupied. Review it in Admin Cases.");
                    }
                    Console.WriteLine($"{current}: existing published case preserved.");
                    continue;
                }

                var categoryId = await db.Categories.Where(row => row.Slug == pack.Category.Slug)
                    .Select(row => (Guid?)row.Id).SingleOrDefaultAsync();
                if (categoryId is null)
                {
                    db.Categories.Add(pack.Category);
                }
                entry.CategoryId = categoryId ?? pack.Category.Id;
                entry.CoverMediaId = null;
                db.Cases.Add(entry);
                await db.SaveChangesAsync();

                createdMediaDirectories.Add(entry.Id);
                foreach (var media in pack.Rows.OfType<CaseMedia>())
                {
                    using var source = new MemoryStream(pack.Images[media.Id], writable: false);
                    var upload = new FormFile(source, 0, source.Length, "image", media.OriginalName)
                    {
                        Headers = new HeaderDictionary(),
                        ContentType = "image/jpeg"
                    };
                    var saved = await storage.SaveUploadedImageAsync(entry.Id, media.Role, upload);
                    media.StorageName = saved.Media?.StorageName
                        ?? throw new InvalidDataException($"Upload failed for {media.OriginalName}: {saved.ErrorKey}.");
                }

                db.AddRange(pack.Rows);
                await db.SaveChangesAsync();
                entry.CoverMediaId = pack.Cover;
                await db.SaveChangesAsync();
                RequireValid(await validator.ValidateForPublishAsync(entry.Id));

                entry.Status = CaseStatus.Published;
                entry.PublishedAt = entry.UpdatedAt = DateTimeOffset.UtcNow;
                entry.Revision++;
                await db.SaveChangesAsync();
                added++;
            }

            // A failed commit acknowledgement may still mean the DB committed. Keep its media in that case.
            committing = true;
            await transaction.CommitAsync();
            Console.WriteLine($"Official case setup committed. Added {added}; preserved {SeedCodes.Length - added}.");
            return 0;
        }
        catch (Exception exception)
        {
            if (!committing)
            {
                foreach (var caseId in createdMediaDirectories)
                {
                    storage.DeleteCaseDirectory(caseId);
                }
            }
            Console.Error.WriteLine($"{current}: {exception.Message}");
            if (committing)
            {
                Console.Error.WriteLine("Commit outcome is uncertain. Inspect the official case rows before removing any media.");
            }
            return 1;
        }
    }

    private static void RequireValid(CaseValidationReport report)
    {
        if (!report.IsValid)
        {
            throw new InvalidDataException(string.Join(", ", report.Issues));
        }
    }
}
