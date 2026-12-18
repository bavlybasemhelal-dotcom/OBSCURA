using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Obscura.Web.Data;
using Obscura.Web.Models.Cases;
using Obscura.Web.Models.Cases.Private;
using Obscura.Web.Services.Cases;
using Xunit;

namespace Obscura.Tests;

public sealed class PostgreSqlCaseSchemaTests
{
    [Stage02PostgresFact]
    public async Task SaveDraftIncrementsRevisionAndRejectsAConcurrentSave()
    {
        await using var db = Context();
        await using var transaction = await db.Database.BeginTransactionAsync();
        var draft = NewDraft();
        db.Add(draft);
        db.Add(NewLocation(draft.Id));

        var writer = new CaseContentWriter(db);
        Assert.Equal(1, await writer.SaveDraftAsync(draft.Id, 0));
        Assert.Equal(2, await writer.SaveDraftAsync(draft.Id, 1));
        Assert.True(await db.Locations.AnyAsync(row => row.CaseId == draft.Id));
        Assert.Contains("Ending.Content", await new CasePublicationValidator(db).GetStructuralIssuesAsync(draft.Id));

        await db.Cases.Where(row => row.Id == draft.Id)
            .ExecuteUpdateAsync(update => update.SetProperty(row => row.Revision, 3));
        await Assert.ThrowsAsync<DbUpdateConcurrencyException>(() => writer.SaveDraftAsync(draft.Id, 2));
    }

    [Stage02PostgresFact]
    public async Task SameCaseConstraintsRejectForeignAndMissingIds()
    {
        await using var db = Context();
        await using var transaction = await db.Database.BeginTransactionAsync();
        var first = NewDraft();
        var second = NewDraft();
        var archive = NewLocation(first.Id);
        var otherArchive = NewLocation(second.Id);
        db.AddRange(first, second, archive, otherArchive);
        await db.SaveChangesAsync();

        var foreign = NewHotspot(first.Id, otherArchive.Id);
        db.Add(foreign);
        await Assert.ThrowsAsync<InvalidOperationException>(() => new CaseContentWriter(db).SaveDraftAsync(first.Id, 1));
        await RejectAsync(db, foreign, PostgresErrorCodes.ForeignKeyViolation);
        await RejectAsync(db, NewHotspot(first.Id, Guid.NewGuid()), PostgresErrorCodes.ForeignKeyViolation);
    }

    [Stage02PostgresFact]
    public async Task RejectsCoordinatesDuplicatesAndInvalidWeights()
    {
        await using var db = Context();
        await using var transaction = await db.Database.BeginTransactionAsync();
        var draft = NewDraft();
        var location = NewLocation(draft.Id);
        db.AddRange(draft, location);
        await db.SaveChangesAsync();

        var invalid = NewHotspot(draft.Id, location.Id);
        invalid.X = 1.01m;
        await RejectAsync(db, invalid, PostgresErrorCodes.CheckViolation);
        var duplicate = NewLocation(draft.Id);
        duplicate.Order = 1;
        await RejectAsync(db, duplicate, PostgresErrorCodes.UniqueViolation);
        await RejectAsync(db, new EvaluationSettings { CaseId = draft.Id, SuspectWeight = 50 },
            PostgresErrorCodes.CheckViolation);
    }

    [Stage02PostgresFact]
    public async Task DeletingAReferencedChildIsBlockedAndCaseDeletionRemovesOwnedRows()
    {
        await using var db = Context();
        await using var transaction = await db.Database.BeginTransactionAsync();
        var draft = NewDraft();
        var location = NewLocation(draft.Id);
        var hotspot = NewHotspot(draft.Id, location.Id);
        var cover = NewCover(draft.Id);
        db.AddRange(draft, location, hotspot, cover);
        await db.SaveChangesAsync();
        draft.CoverMediaId = cover.Id;
        await db.SaveChangesAsync();

        db.Remove(location);
        var exception = await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
        Assert.Equal(PostgresErrorCodes.ForeignKeyViolation, Assert.IsType<PostgresException>(exception.InnerException).SqlState);
        db.ChangeTracker.Clear();

        Assert.Equal(1, await db.Cases.Where(row => row.Id == draft.Id).ExecuteDeleteAsync());
        Assert.False(await db.SceneHotspots.AnyAsync(row => row.CaseId == draft.Id));
        Assert.False(await db.CaseMedia.AnyAsync(row => row.CaseId == draft.Id));
    }

    [Stage02PostgresFact]
    public async Task CatalogExcludesDraftsAndProjectsOnlySafeSummary()
    {
        await using var db = Context();
        await using var transaction = await db.Database.BeginTransactionAsync();
        var draft = NewDraft();
        var category = new Category
        {
            Slug = draft.Slug,
            NameEn = "Fixture category",
            NameAr = "تصنيف اختبار"
        };
        var cover = NewCover(draft.Id);
        db.AddRange(category, draft, cover, new CaseSolution
        {
            CaseId = draft.Id,
            ExplanationEn = "private-fixture-answer",
            ExplanationAr = "حل خاص للاختبار"
        });
        await db.SaveChangesAsync();

        var catalog = new PublishedCaseCatalog(db);
        Assert.Null(await catalog.Query().SingleOrDefaultAsync(row => row.Id == draft.Id));

        // Set publish metadata directly to test this read projection independently of the future workflow.
        draft.CategoryId = category.Id;
        draft.CoverMediaId = cover.Id;
        draft.PublishedAt = DateTimeOffset.UtcNow;
        draft.Status = CaseStatus.Published;
        await db.SaveChangesAsync();

        var result = await catalog.Query().SingleAsync(row => row.Id == draft.Id);
        using var json = JsonDocument.Parse(JsonSerializer.Serialize(result));
        Assert.Equal(draft.TitleEn, json.RootElement.GetProperty("TitleEn").GetString());
        Assert.Equal(8, json.RootElement.EnumerateObject().Count());
        Assert.DoesNotContain("private-fixture-answer", json.RootElement.GetRawText());
    }

    private static ApplicationDbContext Context()
    {
        var value = Environment.GetEnvironmentVariable("OBSCURA_TEST_CONNECTION")
            ?? throw new InvalidOperationException("Set OBSCURA_TEST_CONNECTION to a migrated Stage 02 scratch database.");
        var connection = new NpgsqlConnectionStringBuilder(value);
        if (connection.Host is not ("localhost" or "127.0.0.1" or "::1") ||
            connection.Database is not string database ||
            !Regex.IsMatch(database, @"\Aobscura_test_stage02_[a-z0-9_]+\z"))
        {
            throw new InvalidOperationException("Schema tests require a dedicated local Stage 02 scratch database.");
        }

        return new ApplicationDbContext(new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseNpgsql(connection.ConnectionString).Options);
    }

    private static async Task RejectAsync(ApplicationDbContext db, object invalid, string sqlState)
    {
        var entry = db.Add(invalid);
        var exception = await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
        Assert.Equal(sqlState, Assert.IsType<PostgresException>(exception.InnerException).SqlState);
        entry.State = EntityState.Detached;
    }

    private static CaseFile NewDraft()
    {
        var key = Guid.NewGuid().ToString("N");
        return new CaseFile { Code = $"TEST-{key.ToUpperInvariant()}", Slug = $"test-{key}",
            TitleEn = "Fixture case", TitleAr = "قضية اختبار" };
    }

    private static Location NewLocation(Guid caseId) => new()
    {
        CaseId = caseId, Key = "archive", TitleEn = "Archive", TitleAr = "الأرشيف", StartsAccessible = true
    };

    private static SceneHotspot NewHotspot(Guid caseId, Guid locationId) => new()
    {
        CaseId = caseId, LocationId = locationId, Key = "drawer", X = 0.25m, Y = 0.75m,
        LabelEn = "Drawer", LabelAr = "درج", ObservationEn = "Closed drawer", ObservationAr = "درج مغلق"
    };

    private static CaseMedia NewCover(Guid caseId) => new()
    {
        CaseId = caseId, Role = MediaRole.Cover, Access = MediaAccess.PublicCase,
        StorageName = "fixture.png", OriginalName = "fixture.png", ContentType = "image/png",
        SizeBytes = 1, Width = 1, Height = 1, AltEn = "Fixture cover", AltAr = "غلاف اختبار"
    };

    public sealed class Stage02PostgresFactAttribute : FactAttribute
    {
        public Stage02PostgresFactAttribute()
        {
            if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("OBSCURA_TEST_CONNECTION")))
            {
                Skip = "Set OBSCURA_TEST_CONNECTION to opt into local PostgreSQL tests.";
            }
        }
    }
}
