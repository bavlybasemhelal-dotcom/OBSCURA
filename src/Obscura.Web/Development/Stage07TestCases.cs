using Microsoft.EntityFrameworkCore;
using Npgsql;
using Obscura.Web.Data;
using Obscura.Web.Models.Cases;
using Obscura.Web.Models.Cases.Private;
using Obscura.Web.Services.Cases;

namespace Obscura.Web.Development;

internal sealed class Stage07TestCases(
    ApplicationDbContext db,
    CaseMediaStorage storage,
    CasePublicationValidator validator)
{
    private const string FixtureLock = "SELECT pg_advisory_xact_lock(407007)";
    private const string TransferTime = "20:15";

    private sealed record Text(string En, string Ar);

    private sealed record TestCase(
        Guid Id, Guid CategoryId, string Key, CaseDifficulty Difficulty,
        Text Category, Text Title, Text Summary, Text Chapter, string? SceneImage)
    {
        public string Slug => "st07-test-" + Key;
        public string Code => Slug.ToUpperInvariant();
        public string CategorySlug => Slug + "-category";
    }

    private static readonly TestCase[] Cases =
    [
        new(new Guid("07000000-0000-4000-8000-000000000001"), new Guid("07000000-0000-4000-8000-000000000101"),
            "amber", CaseDifficulty.Easy,
            new("Museum Archive (test)", "أرشيف المتحف (اختبار)"),
            new("The Amber Seal", "الختم الكهرماني"),
            new("An amber seal is missing from its cabinet.", "اختفى ختم كهرماني من خزانته."),
            new("The archive opens to an empty display cabinet.", "فتح أمين الأرشيف القاعة فوجد خزانة العرض فارغة."),
            "museum-archive.png"),
        new(new Guid("07000000-0000-4000-8000-000000000002"), new Guid("07000000-0000-4000-8000-000000000102"),
            "pier", CaseDifficulty.Hard,
            new("Harbor Office (test)", "مكتب الميناء (اختبار)"),
            new("Signal at Pier Four", "إشارة الرصيف الرابع"),
            new("A shipment record goes missing during the evening shift.", "اختفى سجل شحنة أثناء الوردية المسائية."),
            new("A light is on at the pier while the shipping office is closed.", "كان مصباح الرصيف مضاءً بينما مكتب الشحن مغلق."),
            "harbor-office.png"),
        new(new Guid("07000000-0000-4000-8000-000000000003"), new Guid("07000000-0000-4000-8000-000000000103"),
            "draft", CaseDifficulty.Medium,
            new("Draft Category (test)", "تصنيف المسودة (اختبار)"),
            new("Unpublished Transfer", "عملية نقل غير منشورة"),
            new("A draft for checking case visibility.", "مسودة للتحقق من ظهور القضايا."),
            new("", ""), null)
    ];

    public static async Task<int> RunAsync(WebApplication app, bool remove)
    {
        if (!app.Environment.IsDevelopment())
        {
            Console.Error.WriteLine("Stage 07 test cases require the local Development profile.");
            return 1;
        }

        var configured = app.Configuration.GetConnectionString("Obscura");
        try
        {
            var connection = new NpgsqlConnectionStringBuilder(configured);
            if (connection.Host is not ("localhost" or "127.0.0.1" or "::1") ||
                string.IsNullOrWhiteSpace(connection.Database))
            {
                Console.Error.WriteLine("Select the existing local OBSCURA development database.");
                return 1;
            }

            await using var scope = app.Services.CreateAsyncScope();
            var fixture = new Stage07TestCases(
                scope.ServiceProvider.GetRequiredService<ApplicationDbContext>(),
                scope.ServiceProvider.GetRequiredService<CaseMediaStorage>(),
                scope.ServiceProvider.GetRequiredService<CasePublicationValidator>());

            if (remove)
            {
                await fixture.RemoveAsync();
                Console.WriteLine("Stage 07 test cases removed.");
            }
            else
            {
                var added = await fixture.PrepareAsync();
                Console.WriteLine($"Stage 07 test cases ready. Added {added}; any existing test cases were kept.");
            }
            return 0;
        }
        catch (PostgresException exception)
        {
            Console.Error.WriteLine($"The local database could not prepare the Stage 07 test cases (PostgreSQL {exception.SqlState}).");
            return 1;
        }
        catch (Exception exception) when (exception is ArgumentException or IOException or InvalidOperationException
            or NpgsqlException or DbUpdateException or UnauthorizedAccessException)
        {
            if (exception is InvalidOperationException or IOException)
            {
                Console.Error.WriteLine(exception.Message);
            }
            else
            {
                Console.Error.WriteLine("Check the local connection and schema from Stage 04, then try the Stage 07 launcher again.");
            }
            return 1;
        }
    }

    private async Task<int> PrepareAsync()
    {
        var added = 0;
        var newMedia = new List<CaseMedia>();
        await using var transaction = await db.Database.BeginTransactionAsync();
        await db.Database.ExecuteSqlRawAsync(FixtureLock);
        try
        {
            foreach (var fixture in Cases)
            {
                if (await db.Cases.AnyAsync(c => c.Id == fixture.Id)) continue;
                if (await db.Cases.AnyAsync(c => c.Code == fixture.Code || c.Slug == fixture.Slug))
                {
                    throw new InvalidOperationException($"A different case already uses {fixture.Slug}.");
                }

                await AddCaseAsync(fixture, newMedia);
                added++;
            }
        }
        catch
        {
            foreach (var asset in newMedia) storage.DeleteFile(asset.CaseId, asset.StorageName);
            throw;
        }

        await transaction.CommitAsync();
        return added;
    }

    private async Task AddCaseAsync(TestCase fixture, List<CaseMedia> newMedia)
    {
        if (!await db.Categories.AnyAsync(c => c.Id == fixture.CategoryId))
        {
            if (await db.Categories.AnyAsync(c => c.Slug == fixture.CategorySlug))
            {
                throw new InvalidOperationException($"A different category already uses {fixture.CategorySlug}.");
            }
            db.Categories.Add(new Category
            {
                Id = fixture.CategoryId, Slug = fixture.CategorySlug,
                NameEn = fixture.Category.En, NameAr = fixture.Category.Ar
            });
        }

        var entry = new CaseFile
        {
            Id = fixture.Id, CategoryId = fixture.CategoryId, Code = fixture.Code, Slug = fixture.Slug,
            TitleEn = fixture.Title.En, TitleAr = fixture.Title.Ar, Difficulty = fixture.Difficulty,
            SummaryEn = fixture.Summary.En, SummaryAr = fixture.Summary.Ar,
            BriefingEn = "Review the location and the transfer log.",
            BriefingAr = "راجع الموقع وسجل النقل."
        };
        db.Cases.Add(entry);
        // Save the owner row before adding media and its references back to this case.
        await db.SaveChangesAsync();
        if (fixture.SceneImage is null) return;

        var imageLabel = new Text(fixture.Category.En, fixture.Category.Ar);
        var noteLabel = new Text("Transfer log", "سجل النقل");
        var cover = await AddMediaAsync(entry.Id, MediaRole.Cover, fixture.SceneImage, imageLabel, newMedia);
        var chapter = await AddMediaAsync(entry.Id, MediaRole.Story, fixture.SceneImage, imageLabel, newMedia);
        var chapterTwo = await AddMediaAsync(entry.Id, MediaRole.Story, "transfer-note.png", noteLabel, newMedia);
        var panorama = await AddMediaAsync(entry.Id, MediaRole.Panorama, fixture.SceneImage, imageLabel, newMedia);
        var portrait = await AddMediaAsync(entry.Id, MediaRole.Portrait, "archivist.png",
            new Text("Case archivist", "أمينة السجلات"), newMedia);
        var evidenceImage = await AddMediaAsync(entry.Id, MediaRole.Evidence, "transfer-note.png", noteLabel, newMedia);
        var closingImage = await AddMediaAsync(entry.Id, MediaRole.Ending, "test-ending.png",
            new Text("Private case conclusion", "خاتمة القضية الخاصة"), newMedia);

        entry.CoverMediaId = cover.Id;
        var location = new Location
        {
            CaseId = entry.Id, Key = "records-office", Order = 0,
            TitleEn = "Records Office", TitleAr = "مكتب السجلات",
            DescriptionEn = fixture.Chapter.En, DescriptionAr = fixture.Chapter.Ar,
            PanoramaMediaId = panorama.Id, StartsAccessible = true
        };
        var evidence = new Evidence
        {
            CaseId = entry.Id, Key = "transfer-log", Order = 0, Kind = EvidenceKind.Record,
            NameEn = noteLabel.En, NameAr = noteLabel.Ar,
            DescriptionEn = "The recorded time of the transfer.", DescriptionAr = "الوقت المسجل لعملية النقل.",
            LocationId = location.Id, StartsAvailable = true
        };
        var character = new Character
        {
            CaseId = entry.Id, Key = "archivist", Order = 0,
            NameEn = "Sara Nader", NameAr = "سارة نادر", RoleEn = "Archivist", RoleAr = "أمينة السجلات",
            BackgroundEn = "Sara reviews the transfer logs.", BackgroundAr = "تراجع سارة سجلات النقل.",
            PortraitMediaId = portrait.Id
        };
        var motive = new MotiveOption
        {
            CaseId = entry.Id, Key = "pending-review", Order = 0,
            TextEn = "Hold the item for review.", TextAr = "الاحتفاظ بالمادة لحين مراجعتها."
        };
        var group = new ConditionGroup { CaseId = entry.Id, Key = "read-transfer", Mode = ConditionMode.All };
        var solution = new CaseSolution
        {
            CaseId = entry.Id, CorrectCharacterId = character.Id, CorrectMotiveOptionId = motive.Id,
            ExplanationEn = "SECRET-CHECK-07: Sara set the material aside for review at 20:15.",
            ExplanationAr = "SECRET-CHECK-07: وضعت سارة المادة جانبًا للمراجعة في الساعة 20:15."
        };

        db.AddRange(location, evidence, character, motive, group, solution,
            new StoryChapter
            {
                CaseId = entry.Id, Order = 0, MediaId = chapter.Id,
                TitleEn = "The Evening Shift", TitleAr = "الوردية المسائية",
                BodyEn = fixture.Chapter.En, BodyAr = fixture.Chapter.Ar
            },
            new StoryChapter
            {
                CaseId = entry.Id, Order = 1, MediaId = chapterTwo.Id,
                TitleEn = "The Transfer Log", TitleAr = "سجل النقل",
                BodyEn = "The log shows a transfer at 20:15.", BodyAr = "يشير السجل إلى عملية نقل في الساعة 20:15."
            },
            new EvidencePage
            {
                CaseId = entry.Id, EvidenceId = evidence.Id, Order = 0, Role = EvidencePageRole.Front,
                MediaId = evidenceImage.Id, SupportedTools = EvidenceTools.Scanner,
                TranscriptionEn = "Transfer Log. Time: " + TransferTime,
                TranscriptionAr = "سجل النقل. الوقت: " + TransferTime
            },
            new CaseCondition
            {
                CaseId = entry.Id, ConditionGroupId = group.Id, Order = 0,
                Kind = ConditionKind.DiscoveredEvidence, EvidenceId = evidence.Id
            },
            new Objective
            {
                CaseId = entry.Id, Key = "review-log", Order = 0, ConditionGroupId = group.Id,
                LabelEn = "Find the transfer log", LabelAr = "اعثر على سجل النقل", IsRequired = true
            },
            new SolutionEvidence
            {
                CaseId = entry.Id, CaseSolutionId = solution.Id, EvidenceId = evidence.Id, IsRequired = true, Weight = 100
            },
            new EvaluationSettings
            {
                CaseId = entry.Id, SuspectWeight = 40, MotiveWeight = 20, EvidenceWeight = 30, HintsWeight = 10
            },
            new EndingChapter
            {
                CaseId = entry.Id, Order = 0, MediaId = closingImage.Id,
                TitleEn = "The Transfer Explained", TitleAr = "تفسير عملية النقل",
                BodyEn = "The material is returned safely.", BodyAr = "أُعيدت المادة بأمان."
            });
        await db.SaveChangesAsync();

        var report = await validator.ValidateForPublishAsync(entry.Id);
        if (!report.IsValid)
        {
            throw new InvalidOperationException($"Test case {entry.Code} failed validation: {string.Join(", ", report.Issues)}");
        }

        entry.Status = CaseStatus.Published;
        entry.PublishedAt = entry.UpdatedAt = DateTimeOffset.UtcNow;
        entry.Revision++;
        await db.SaveChangesAsync();
    }

    private async Task<CaseMedia> AddMediaAsync(
        Guid caseId, MediaRole role, string fileName, Text alt, List<CaseMedia> newMedia)
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Development", "Stage07Assets", fileName);
        await using var stream = File.OpenRead(path);
        var upload = new FormFile(stream, 0, stream.Length, "File", fileName)
        {
            Headers = new HeaderDictionary(),
            ContentType = "image/png"
        };
        var result = await storage.SaveUploadedImageAsync(caseId, role, upload);
        if (result.Media is not { } saved)
        {
            throw new InvalidOperationException($"Could not read test media {fileName}: {result.ErrorKey}");
        }
        var asset = new CaseMedia
        {
            CaseId = caseId, Role = role,
            Access = role == MediaRole.Ending ? MediaAccess.Solution : MediaAccess.PublicCase,
            OriginalName = saved.OriginalName, StorageName = saved.StorageName, ContentType = saved.ContentType,
            Width = saved.Width, Height = saved.Height, SizeBytes = saved.SizeBytes,
            AltEn = alt.En, AltAr = alt.Ar
        };
        newMedia.Add(asset);
        db.CaseMedia.Add(asset);
        return asset;
    }

    private async Task RemoveAsync()
    {
        await using var transaction = await db.Database.BeginTransactionAsync();
        await db.Database.ExecuteSqlRawAsync(FixtureLock);
        var fixtureIds = Cases.Select(c => c.Id).ToArray();
        var categoryIds = Cases.Select(c => c.CategoryId).ToArray();
        var cases = db.Cases.Where(c => fixtureIds.Contains(c.Id));
        var existingIds = await cases.Select(c => c.Id).ToListAsync();
        await cases.ExecuteDeleteAsync();
        await db.Categories.Where(category => categoryIds.Contains(category.Id) &&
            !db.Cases.Any(c => c.CategoryId == category.Id)).ExecuteDeleteAsync();
        await transaction.CommitAsync();

        foreach (var id in existingIds) storage.DeleteCaseDirectory(id);
    }
}
