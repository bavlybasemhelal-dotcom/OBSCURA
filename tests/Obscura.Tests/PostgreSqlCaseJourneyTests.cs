using System.Net;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using Obscura.Tests.Fixtures;
using Obscura.Web.Data;
using Obscura.Web.Models;
using Obscura.Web.Models.Cases;
using Obscura.Web.Models.Cases.Private;
using Obscura.Web.Services;
using Xunit;

namespace Obscura.Tests;

public sealed class PostgreSqlCaseJourneyTests
{
    [Stage07PostgresFact]
    public async Task InvestigatorJourneyEnforcesPublishedReadOnlyFilteringOrderingAndNoSpoilers()
    {
        var connection = GetScratchConnection();
        var tempMediaDir = Path.Combine(Path.GetTempPath(), "obscura-stage07-tests-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempMediaDir);

        var key = Guid.NewGuid().ToString("N")[..8];
        var adminEmail = $"admin-st07-{key}@example.invalid";
        var userEmail = $"player-st07-{key}@example.invalid";
        var password = $"Local!9a{Guid.NewGuid():N}";

        var createdCaseIds = new List<Guid>();
        var createdCategoryIds = new List<Guid>();

        try
        {
            using var factory = new JourneyFactory(connection, tempMediaDir);
            await SeedAccountsAsync(factory, adminEmail, userEmail, password);

            Guid pubEasyId, pubHardId, draftId;
            Guid pubEasyCoverId, pubEasyStory1MediaId, pubEasyEndingId, pubEasyEvidenceId, pubEasyUnusedStoryId;
            Guid pubHardCoverId, draftCoverId;
            string pubEasySlug, pubHardSlug, draftSlug, catBSlug, draftCategorySlug;

            await using (var scope = factory.Services.CreateAsyncScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                var now = DateTimeOffset.UtcNow;

                var catA = new Category { Slug = $"st07-cat-a-{key}", NameEn = "Museum Archive", NameAr = "أرشيف المتحف" };
                var catB = new Category { Slug = $"st07-cat-b-{key}", NameEn = "Harbor Deception", NameAr = "خداع الميناء" };
                var draftCategory = new Category
                {
                    Slug = $"st07-cat-draft-{key}",
                    NameEn = "Draft-only category",
                    NameAr = "تصنيف مسودات فقط"
                };
                catBSlug = catB.Slug;
                draftCategorySlug = draftCategory.Slug;
                createdCategoryIds.AddRange([catA.Id, catB.Id, draftCategory.Id]);

                // Published Easy Case with 2 ordered story chapters and private solution/ending.
                var pubEasy = new CaseFile
                {
                    Code = $"ST07-E-{key.ToUpperInvariant()}",
                    Slug = $"st07-easy-{key}",
                    CategoryId = catA.Id,
                    Difficulty = CaseDifficulty.Easy,
                    TitleEn = "The Amber Seal",
                    TitleAr = "الختم الكهرماني",
                    SummaryEn = "An archival seal goes missing overnight.",
                    SummaryAr = "اختفاء ختم أرشيفي خلال الليل.",
                    BriefingEn = "Compare the night log with the cabinet records.",
                    BriefingAr = "قارن سجل الليل بسجلات الخزانة.",
                    Revision = 2,
                    CreatedAt = now,
                    UpdatedAt = now,
                    PublishedAt = now
                };
                pubEasyId = pubEasy.Id;
                pubEasySlug = pubEasy.Slug;
                createdCaseIds.Add(pubEasy.Id);

                var easyCover = TestOnlySampleCaseFixture.CreateMediaRecord(pubEasy.Id, MediaRole.Cover, MediaAccess.PublicCase, "cover.png");
                var easyStory1Media = TestOnlySampleCaseFixture.CreateMediaRecord(pubEasy.Id, MediaRole.Story, MediaAccess.PublicCase, "ch1.png");
                var easyStory2Media = TestOnlySampleCaseFixture.CreateMediaRecord(pubEasy.Id, MediaRole.Story, MediaAccess.PublicCase, "ch2.png");
                var easyEndingMedia = TestOnlySampleCaseFixture.CreateMediaRecord(pubEasy.Id, MediaRole.Ending, MediaAccess.Solution, "ending.png");
                var easyEvidence = TestOnlySampleCaseFixture.CreateMediaRecord(pubEasy.Id, MediaRole.Evidence, MediaAccess.PublicCase, "evidence.png");
                var unusedStory = TestOnlySampleCaseFixture.CreateMediaRecord(pubEasy.Id, MediaRole.Story, MediaAccess.PublicCase, "unused-story.png");
                pubEasyCoverId = easyCover.Id;
                pubEasyStory1MediaId = easyStory1Media.Id;
                pubEasyEndingId = easyEndingMedia.Id;
                pubEasyEvidenceId = easyEvidence.Id;
                pubEasyUnusedStoryId = unusedStory.Id;

                WriteMinimalPngToDisk(tempMediaDir, pubEasy.Id, easyCover.StorageName);
                WriteMinimalPngToDisk(tempMediaDir, pubEasy.Id, easyStory1Media.StorageName);
                WriteMinimalPngToDisk(tempMediaDir, pubEasy.Id, easyStory2Media.StorageName);
                WriteMinimalPngToDisk(tempMediaDir, pubEasy.Id, easyEndingMedia.StorageName);
                WriteMinimalPngToDisk(tempMediaDir, pubEasy.Id, easyEvidence.StorageName);
                WriteMinimalPngToDisk(tempMediaDir, pubEasy.Id, unusedStory.StorageName);

                var ch1 = new StoryChapter
                {
                    CaseId = pubEasy.Id,
                    Order = 0,
                    TitleEn = "Chapter One: Locked Vault",
                    TitleAr = "الفصل الأول: الخزنة المغلقة",
                    BodyEn = "First ordered story body.",
                    BodyAr = "نص الفصل الأول.",
                    MediaId = easyStory1Media.Id
                };
                var ch2 = new StoryChapter
                {
                    CaseId = pubEasy.Id,
                    Order = 1,
                    TitleEn = "Chapter Two: Missing Stamp",
                    TitleAr = "الفصل الثاني: الختم المفقود",
                    BodyEn = "Second ordered story body.",
                    BodyAr = "نص الفصل الثاني.",
                    MediaId = easyStory2Media.Id
                };
                var suspect = new Character
                {
                    CaseId = pubEasy.Id,
                    Key = "keeper",
                    Order = 0,
                    NameEn = "Tariq Mansour",
                    NameAr = "طارق منصور",
                    RoleEn = "Vault Keeper",
                    RoleAr = "أمين الخزنة"
                };
                var motive = new MotiveOption { CaseId = pubEasy.Id, Key = "debt", Order = 0, TextEn = "Debt", TextAr = "دين" };
                var solution = new CaseSolution
                {
                    CaseId = pubEasy.Id,
                    CorrectCharacterId = suspect.Id,
                    CorrectMotiveOptionId = motive.Id,
                    ExplanationEn = "TOP_SECRET_SOLUTION_EXPLANATION_DO_NOT_LEAK",
                    ExplanationAr = "تفسير_سري_للغاية"
                };
                var ending = new EndingChapter
                {
                    CaseId = pubEasy.Id,
                    Order = 0,
                    TitleEn = "SECRET_ENDING_TITLE",
                    TitleAr = "نهاية_سرية",
                    BodyEn = "SECRET_ENDING_BODY",
                    BodyAr = "نص_نهاية_سري",
                    MediaId = easyEndingMedia.Id
                };

                // Second Published Hard Case in Category B.
                var pubHard = new CaseFile
                {
                    Code = $"ST07-H-{key.ToUpperInvariant()}",
                    Slug = $"st07-hard-{key}",
                    CategoryId = catB.Id,
                    Difficulty = CaseDifficulty.Hard,
                    TitleEn = "Signal at Pier Four",
                    TitleAr = "إشارة الرصيف الرابع",
                    SummaryEn = "A forged manifest stalls a night cargo.",
                    SummaryAr = "بيان شحن مزور يوقف شحنة ليلية.",
                    BriefingEn = "Verify the harbor timetable.",
                    BriefingAr = "تحقق من جدول الميناء.",
                    Revision = 1,
                    CreatedAt = now,
                    UpdatedAt = now,
                    PublishedAt = now
                };
                pubHardId = pubHard.Id;
                pubHardSlug = pubHard.Slug;
                createdCaseIds.Add(pubHard.Id);

                var hardCover = TestOnlySampleCaseFixture.CreateMediaRecord(pubHard.Id, MediaRole.Cover, MediaAccess.PublicCase, "hard-cover.png");
                pubHardCoverId = hardCover.Id;
                WriteMinimalPngToDisk(tempMediaDir, pubHard.Id, hardCover.StorageName);

                // Unpublished Draft Case (must NEVER be accessible to User).
                var draft = new CaseFile
                {
                    Code = $"ST07-D-{key.ToUpperInvariant()}",
                    Slug = $"st07-draft-{key}",
                    CategoryId = draftCategory.Id,
                    Difficulty = CaseDifficulty.Medium,
                    Status = CaseStatus.Draft,
                    TitleEn = "UNPUBLISHED_DRAFT_SECRET_CASE",
                    TitleAr = "مسودة_غير_منشورة",
                    Revision = 1,
                    CreatedAt = now,
                    UpdatedAt = now
                };
                draftId = draft.Id;
                draftSlug = draft.Slug;
                createdCaseIds.Add(draft.Id);

                var draftCover = TestOnlySampleCaseFixture.CreateMediaRecord(draft.Id, MediaRole.Cover, MediaAccess.PublicCase, "draft.png");
                draftCoverId = draftCover.Id;
                WriteMinimalPngToDisk(tempMediaDir, draft.Id, draftCover.StorageName);

                db.AddRange(catA, catB, draftCategory, pubEasy, pubHard, draft);
                await db.SaveChangesAsync();

                pubEasy.CoverMediaId = easyCover.Id;
                pubHard.CoverMediaId = hardCover.Id;
                draft.CoverMediaId = draftCover.Id;
                db.AddRange(easyCover, easyStory1Media, easyStory2Media, easyEndingMedia,
                    easyEvidence, unusedStory,
                    ch1, ch2, suspect, motive, solution, ending, hardCover, draftCover);
                await db.SaveChangesAsync();

                pubEasy.Status = pubHard.Status = CaseStatus.Published;
                await db.SaveChangesAsync();
            }

            using var guest = NewClient(factory);
            using var player = NewClient(factory);
            using var admin = NewClient(factory);

            // Guest must redirect to /Login on Investigator & Case Journey routes.
            AssertRedirect(await guest.GetAsync("/Investigator"), "/Login");
            AssertRedirect(await guest.GetAsync("/Cases"), "/Login");
            AssertRedirect(await guest.GetAsync($"/Cases/{pubEasySlug}/Story/1"), "/Login");
            AssertRedirect(await guest.GetAsync($"/Cases/{pubEasySlug}/Media/{pubEasyCoverId}"), "/Login");

            // Admin cannot open User routes; User cannot open Admin preview.
            await SignInAsync(admin, "/Admin/Login", adminEmail, password);
            AssertRedirect(await admin.GetAsync("/Investigator"), "/AccessDenied");
            AssertRedirect(await admin.GetAsync("/Cases"), "/AccessDenied");
            Assert.Equal(HttpStatusCode.OK, (await admin.GetAsync($"/Admin/Cases/{draftId}/Preview")).StatusCode);

            await SignInAsync(player, "/Login", userEmail, password);
            AssertRedirect(await player.GetAsync($"/Admin/Cases/{pubEasyId}/Preview"), "/AccessDenied");

            // Capture DB row counts before player browsing to assert Q04 read-only invariant.
            var countsBefore = await SnapshotCountsAsync(factory);

            // Published case templates are inert until matched with local progress.
            var dashHtml = await player.GetStringAsync("/Investigator");
            Assert.Contains("data-ob-investigator-desk", dashHtml);
            Assert.Contains("/images/investigator-desk/investigation-office.webp", dashHtml);
            Assert.Matches(@"<template\b[^>]*data-ob-desk-case[^>]*>[\s\S]*?The Amber Seal", dashHtml);
            Assert.Matches(@"<template\b[^>]*data-ob-desk-case[^>]*>[\s\S]*?Signal at Pier Four", dashHtml);
            var visibleDashboardHtml = Regex.Replace(dashHtml, @"<template\b[^>]*>.*?</template>", "", RegexOptions.Singleline);
            Assert.DoesNotContain("The Amber Seal", visibleDashboardHtml);
            Assert.DoesNotContain("Signal at Pier Four", visibleDashboardHtml);
            Assert.DoesNotContain("UNPUBLISHED_DRAFT_SECRET_CASE", dashHtml);
            Assert.DoesNotContain("TOP_SECRET_SOLUTION_EXPLANATION_DO_NOT_LEAK", dashHtml);

            // Library filters: search, category, difficulty, no-results.
            var hardHtml = await player.GetStringAsync($"/Cases?difficulty=Hard&category={catBSlug}");
            Assert.Contains("Signal at Pier Four", hardHtml);
            Assert.DoesNotContain("The Amber Seal", hardHtml);

            var searchHtml = await player.GetStringAsync("/Cases?search=Amber");
            Assert.Contains("The Amber Seal", searchHtml);
            Assert.DoesNotContain("Signal at Pier Four", searchHtml);
            Assert.DoesNotContain(draftCategorySlug, searchHtml);

            var emptyHtml = await player.GetStringAsync("/Cases?search=no-such-case-99999");
            Assert.DoesNotContain("The Amber Seal", emptyHtml);

            // Story ordering + out-of-range 404.
            var story1Html = await player.GetStringAsync($"/Cases/{pubEasySlug}/Story/1");
            Assert.Contains("Chapter One: Locked Vault", story1Html);
            Assert.DoesNotContain("TOP_SECRET_SOLUTION_EXPLANATION_DO_NOT_LEAK", story1Html);

            var story2Html = await player.GetStringAsync($"/Cases/{pubEasySlug}/Story/2");
            Assert.Contains("Chapter Two: Missing Stamp", story2Html);

            using var storyOutOfRange = await player.GetAsync($"/Cases/{pubEasySlug}/Story/9");
            Assert.Equal(HttpStatusCode.NotFound, storyOutOfRange.StatusCode);
            using var missingChapter = await player.GetAsync($"/Cases/{pubHardSlug}/Story/2");
            Assert.Equal(HttpStatusCode.NotFound, missingChapter.StatusCode);

            // Briefing & Investigation Room render cleanly with zero solution/ending leakage.
            var briefingHtml = await player.GetStringAsync($"/Cases/{pubEasySlug}/Briefing");
            Assert.Contains("Compare the night log with the cabinet records.", briefingHtml);
            Assert.Contains("Tariq Mansour", briefingHtml);
            Assert.DoesNotContain("TOP_SECRET_SOLUTION_EXPLANATION_DO_NOT_LEAK", briefingHtml);
            Assert.DoesNotContain("SECRET_ENDING_BODY", briefingHtml);

            var roomHtml = await player.GetStringAsync($"/Cases/{pubEasySlug}/Room");
            Assert.Contains("The Amber Seal", roomHtml);
            Assert.DoesNotContain("TOP_SECRET_SOLUTION_EXPLANATION_DO_NOT_LEAK", roomHtml);
            Assert.DoesNotContain("SECRET_ENDING_TITLE", roomHtml);

            // Draft case and forged slugs must return 404.
            Assert.Equal(HttpStatusCode.NotFound, (await player.GetAsync($"/Cases/{draftSlug}/Story/1")).StatusCode);
            Assert.Equal(HttpStatusCode.NotFound, (await player.GetAsync($"/Cases/{draftSlug}/Briefing")).StatusCode);
            Assert.Equal(HttpStatusCode.NotFound, (await player.GetAsync($"/Cases/{draftSlug}/Room")).StatusCode);
            Assert.Equal(HttpStatusCode.NotFound, (await player.GetAsync("/Cases/nonexistent-case-xyz/Room")).StatusCode);

            // Authorized media allows public cover/story, denies Solution/Ending, Draft, and cross-case media IDs.
            using var okCover = await player.GetAsync($"/Cases/{pubEasySlug}/Media/{pubEasyCoverId}");
            Assert.Equal(HttpStatusCode.OK, okCover.StatusCode);
            Assert.Equal("image/png", okCover.Content.Headers.ContentType?.MediaType);

            using var okStory = await player.GetAsync($"/Cases/{pubEasySlug}/Media/{pubEasyStory1MediaId}");
            Assert.Equal(HttpStatusCode.OK, okStory.StatusCode);

            Assert.Equal(HttpStatusCode.NotFound, (await player.GetAsync($"/Cases/{pubEasySlug}/Media/{pubEasyEndingId}")).StatusCode);
            Assert.Equal(HttpStatusCode.NotFound, (await player.GetAsync($"/Cases/{pubEasySlug}/Media/{pubEasyEvidenceId}")).StatusCode);
            Assert.Equal(HttpStatusCode.NotFound, (await player.GetAsync($"/Cases/{pubEasySlug}/Media/{pubEasyUnusedStoryId}")).StatusCode);
            Assert.Equal(HttpStatusCode.NotFound, (await player.GetAsync($"/Cases/{pubEasySlug}/Media/{pubHardCoverId}")).StatusCode);
            Assert.Equal(HttpStatusCode.NotFound, (await player.GetAsync($"/Cases/{draftSlug}/Media/{draftCoverId}")).StatusCode);

            // Assert Q04: zero DB writes during investigator journey.
            var countsAfter = await SnapshotCountsAsync(factory);
            Assert.Equal(countsBefore, countsAfter);
        }
        finally
        {
            await using var cleanupDb = new ApplicationDbContext(
                new DbContextOptionsBuilder<ApplicationDbContext>().UseNpgsql(connection).Options);
            if (createdCaseIds.Count > 0)
            {
                await cleanupDb.Cases.Where(c => createdCaseIds.Contains(c.Id)).ExecuteDeleteAsync();
            }
            if (createdCategoryIds.Count > 0)
            {
                await cleanupDb.Categories.Where(c => createdCategoryIds.Contains(c.Id)).ExecuteDeleteAsync();
            }
            await cleanupDb.Users.Where(u => u.Email == adminEmail || u.Email == userEmail).ExecuteDeleteAsync();
            if (Directory.Exists(tempMediaDir))
            {
                Directory.Delete(tempMediaDir, recursive: true);
            }
        }
    }

    private static async Task<(int Cases, int Stories, int Media, int Solutions)> SnapshotCountsAsync(JourneyFactory factory)
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        return (
            await db.Cases.CountAsync(),
            await db.StoryChapters.CountAsync(),
            await db.CaseMedia.CountAsync(),
            await db.CaseSolutions.CountAsync());
    }

    private static void WriteMinimalPngToDisk(string root, Guid caseId, string storageName)
    {
        var dir = Path.Combine(root, caseId.ToString("N"));
        Directory.CreateDirectory(dir);
        File.WriteAllBytes(Path.Combine(dir, storageName), TestOnlySampleCaseFixture.CreateMinimalPng());
    }

    private static async Task SeedAccountsAsync(JourneyFactory factory, string adminEmail, string userEmail, string password)
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var roles = scope.ServiceProvider.GetRequiredService<IdentityRoleSeeder>();
        await roles.EnsureRolesAsync();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        if (await users.FindByEmailAsync(adminEmail) is null)
        {
            var admin = new ApplicationUser { UserName = adminEmail, Email = adminEmail };
            Assert.True((await users.CreateAsync(admin, password)).Succeeded);
            Assert.True((await users.AddToRoleAsync(admin, AppRoles.Admin)).Succeeded);
        }

        if (await users.FindByEmailAsync(userEmail) is null)
        {
            var user = new ApplicationUser { UserName = userEmail, Email = userEmail };
            Assert.True((await users.CreateAsync(user, password)).Succeeded);
            Assert.True((await users.AddToRoleAsync(user, AppRoles.User)).Succeeded);
        }
    }

    private static async Task SignInAsync(HttpClient client, string path, string email, string password)
    {
        var html = await client.GetStringAsync(path);
        var token = Regex.Match(html, "name=\"__RequestVerificationToken\"[^>]*value=\"([^\"]+)\"");
        Assert.True(token.Success);
        using var content = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["__RequestVerificationToken"] = WebUtility.HtmlDecode(token.Groups[1].Value),
            ["Email"] = email,
            ["Password"] = password
        });
        using var response = await client.PostAsync(path, content);
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
    }

    private static HttpClient NewClient(JourneyFactory factory) =>
        factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

    private static void AssertRedirect(HttpResponseMessage response, string path)
    {
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        var location = response.Headers.Location;
        Assert.NotNull(location);
        Assert.Equal(path, location.IsAbsoluteUri ? location.AbsolutePath : location.OriginalString.Split('?')[0]);
    }

    private static string GetScratchConnection()
    {
        var connection = new NpgsqlConnectionStringBuilder(Environment.GetEnvironmentVariable("OBSCURA_JOURNEY_TEST_CONNECTION"));
        if (connection.Host is not ("localhost" or "127.0.0.1" or "::1") ||
            connection.Database is not string name ||
            !Regex.IsMatch(name, @"\Aobscura_test_stage0[2467]_[a-z0-9_]+\z"))
        {
            throw new InvalidOperationException("Use a dedicated local OBSCURA scratch database for Case Journey tests.");
        }

        return connection.ConnectionString;
    }

    private sealed class JourneyFactory(string connection, string mediaPath) : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder) =>
            builder.ConfigureAppConfiguration((_, config) =>
                config.AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["ConnectionStrings:Obscura"] = connection,
                    ["Storage:CaseMediaPath"] = mediaPath
                }));
    }

    public sealed class Stage07PostgresFactAttribute : FactAttribute
    {
        public Stage07PostgresFactAttribute()
        {
            if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("OBSCURA_JOURNEY_TEST_CONNECTION")))
            {
                Skip = "Set OBSCURA_JOURNEY_TEST_CONNECTION to opt into local PostgreSQL Case Journey tests.";
            }
        }
    }
}
