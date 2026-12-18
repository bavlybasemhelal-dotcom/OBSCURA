using System.Net;
using System.Net.Http.Json;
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

public sealed class PostgreSqlInvestigationEngineTests
{
    [Stage08PostgresFact]
    public async Task Stage08EndpointsEnforcePublishedReadOnlyMediaScopeAndNoSecrets()
    {
        var connection = GetScratchConnection();
        var tempMediaDir = Path.Combine(Path.GetTempPath(), "obscura-stage08-tests-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempMediaDir);

        var key = Guid.NewGuid().ToString("N")[..8];
        var adminEmail = $"admin-st08-{key}@example.invalid";
        var userEmail = $"player-st08-{key}@example.invalid";
        var password = $"Local!9a{Guid.NewGuid():N}";

        var createdCaseIds = new List<Guid>();
        var createdCategoryIds = new List<Guid>();

        try
        {
            using var factory = new EngineFactory(connection, tempMediaDir);
            await SeedAccountsAsync(factory, adminEmail, userEmail, password);

            string pubSlug, draftSlug;
            Guid panoId, mapId, evMediaId, detailMediaId, endingMediaId, unreferencedEvMediaId, foreignMediaId;
            Guid inspectionPageId, inspectionDetailId;

            await using (var scope = factory.Services.CreateAsyncScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                var now = DateTimeOffset.UtcNow;

                var cat = new Category { Slug = $"st08-cat-{key}", NameEn = "Archive", NameAr = "الأرشيف" };
                createdCategoryIds.Add(cat.Id);

                var pub = new CaseFile
                {
                    Code = $"ST08-P-{key.ToUpperInvariant()}",
                    Slug = $"st08-pub-{key}",
                    CategoryId = cat.Id,
                    Difficulty = CaseDifficulty.Easy,
                    Status = CaseStatus.Draft,
                    TitleEn = "Vault Inspection",
                    TitleAr = "فحص الخزنة",
                    SummaryEn = "Check the brass drawer.",
                    SummaryAr = "افحص الدرج النحاسي.",
                    BriefingEn = "Inspect the vault and ledger.",
                    BriefingAr = "افحص الخزنة والسجل.",
                    Revision = 1,
                    CreatedAt = now,
                    UpdatedAt = now,
                    PublishedAt = now
                };
                pubSlug = pub.Slug;
                createdCaseIds.Add(pub.Id);

                var draft = new CaseFile
                {
                    Code = $"ST08-D-{key.ToUpperInvariant()}",
                    Slug = $"st08-draft-{key}",
                    CategoryId = cat.Id,
                    Difficulty = CaseDifficulty.Easy,
                    Status = CaseStatus.Draft,
                    TitleEn = "DRAFT_CASE_ST08",
                    TitleAr = "مسودة",
                    Revision = 1,
                    CreatedAt = now,
                    UpdatedAt = now
                };
                draftSlug = draft.Slug;
                createdCaseIds.Add(draft.Id);

                db.AddRange(cat, pub, draft);
                await db.SaveChangesAsync();

                var cover = TestOnlySampleCaseFixture.CreateMediaRecord(pub.Id, MediaRole.Cover, MediaAccess.PublicCase, "cover.png");
                var pano = TestOnlySampleCaseFixture.CreateMediaRecord(pub.Id, MediaRole.Panorama, MediaAccess.PublicCase, "pano.png");
                var map = TestOnlySampleCaseFixture.CreateMediaRecord(pub.Id, MediaRole.Map, MediaAccess.PublicCase, "map.png");
                var evImg = TestOnlySampleCaseFixture.CreateMediaRecord(pub.Id, MediaRole.Evidence, MediaAccess.PublicCase, "ev.png");
                var detailImg = TestOnlySampleCaseFixture.CreateMediaRecord(pub.Id, MediaRole.Detail, MediaAccess.LockedDetail, "detail.png");
                var endingImg = TestOnlySampleCaseFixture.CreateMediaRecord(pub.Id, MediaRole.Ending, MediaAccess.Solution, "ending.png");
                var unusedEvImg = TestOnlySampleCaseFixture.CreateMediaRecord(pub.Id, MediaRole.Evidence, MediaAccess.PublicCase, "unused.png");
                var foreignImg = TestOnlySampleCaseFixture.CreateMediaRecord(draft.Id, MediaRole.Panorama, MediaAccess.PublicCase, "foreign.png");

                panoId = pano.Id;
                mapId = map.Id;
                evMediaId = evImg.Id;
                detailMediaId = detailImg.Id;
                endingMediaId = endingImg.Id;
                unreferencedEvMediaId = unusedEvImg.Id;
                foreignMediaId = foreignImg.Id;

                foreach (var m in new[] { cover, pano, map, evImg, detailImg, endingImg, unusedEvImg })
                    WritePng(tempMediaDir, pub.Id, m.StorageName);
                WritePng(tempMediaDir, draft.Id, foreignImg.StorageName);

                pub.CoverMediaId = cover.Id;
                pub.MapMediaId = map.Id;

                var loc = new Location
                {
                    CaseId = pub.Id, Key = "vault-room", Order = 0,
                    TitleEn = "Vault Room", TitleAr = "غرفة الخزنة",
                    PanoramaMediaId = pano.Id, MapX = 0.45m, MapY = 0.55m, StartsAccessible = true
                };
                var ev = new Evidence
                {
                    CaseId = pub.Id, Key = "wax-seal", Order = 0, Kind = EvidenceKind.Object,
                    NameEn = "Wax Seal", NameAr = "ختم شمعي", LocationId = loc.Id, StartsAvailable = false
                };
                var page = new EvidencePage
                {
                    CaseId = pub.Id, EvidenceId = ev.Id, Order = 0, Role = EvidencePageRole.Front,
                    MediaId = evImg.Id, SupportedTools = EvidenceTools.Magnifier | EvidenceTools.Ultraviolet | EvidenceTools.Scanner,
                    TranscriptionEn = "STAMP 20:15", TranscriptionAr = "ختم ٢٠:١٥"
                };
                var detail = new EvidenceDetail
                {
                    CaseId = pub.Id, EvidenceId = ev.Id, EvidencePageId = page.Id, Key = "uv-mark",
                    X = 0.4m, Y = 0.6m, LabelEn = "UV Mark", LabelAr = "علامة UV",
                    DescriptionEn = "Faint initials.", DescriptionAr = "أحرف باهتة.",
                    RequiredTool = EvidenceTools.Ultraviolet, DetailMediaId = detailImg.Id
                };
                inspectionPageId = page.Id;
                inspectionDetailId = detail.Id;
                var spot = new SceneHotspot
                {
                    CaseId = pub.Id, LocationId = loc.Id, Key = "brass-drawer",
                    X = 0.35m, Y = 0.65m, LabelEn = "Brass Drawer", LabelAr = "درج نحاسي",
                    ObservationEn = "A broken wax seal.", ObservationAr = "ختم شمعي مكسور.",
                    EvidenceId = ev.Id
                };
                var solution = new CaseSolution
                {
                    CaseId = pub.Id,
                    ExplanationEn = "PRIVATE_SOLUTION_ST08_SECRET",
                    ExplanationAr = "حل_سري_٠٨"
                };
                var ending = new EndingChapter
                {
                    CaseId = pub.Id, Order = 0, TitleEn = "PRIVATE_ENDING_ST08", TitleAr = "نهاية_سرية",
                    BodyEn = "PRIVATE_ENDING_BODY_ST08", BodyAr = "نص_نهاية", MediaId = endingImg.Id
                };

                db.AddRange(cover, pano, map, evImg, detailImg, endingImg, unusedEvImg, foreignImg,
                    loc, ev, page, detail, spot, solution, ending);
                await db.SaveChangesAsync();

                pub.Status = CaseStatus.Published;
                await db.SaveChangesAsync();
            }

            using var guest = NewClient(factory);
            using var player = NewClient(factory);
            using var admin = NewClient(factory);

            // Guest and Admin blocked on Stage 08 User screens.
            AssertRedirect(await guest.GetAsync($"/Cases/{pubSlug}/Scenes"), "/Login");
            AssertRedirect(await guest.GetAsync($"/Cases/{pubSlug}/Evidence"), "/Login");
            AssertRedirect(await guest.GetAsync($"/Cases/{pubSlug}/Board"), "/Login");
            AssertRedirect(await guest.GetAsync($"/Cases/{pubSlug}/Map"), "/Login");

            await SignInAsync(admin, "/Admin/Login", adminEmail, password);
            AssertRedirect(await admin.GetAsync($"/Cases/{pubSlug}/Scenes"), "/AccessDenied");

            await SignInAsync(player, "/Login", userEmail, password);

            var before = await SnapshotCountsAsync(factory);

            // Published Stage 08 screens render with real DB data and zero secret leakage.
            foreach (var path in new[]
            {
                $"/Cases/{pubSlug}/Scenes",
                $"/Cases/{pubSlug}/Scenes/vault-room",
                $"/Cases/{pubSlug}/Map",
                $"/Cases/{pubSlug}/Evidence",
                $"/Cases/{pubSlug}/Board"
            })
            {
                using var res = await player.GetAsync(path);
                Assert.Equal(HttpStatusCode.OK, res.StatusCode);
                var html = await res.Content.ReadAsStringAsync();
                Assert.DoesNotContain("PRIVATE_SOLUTION_ST08_SECRET", html);
                Assert.DoesNotContain("PRIVATE_ENDING_ST08", html);
                Assert.DoesNotContain("PRIVATE_ENDING_BODY_ST08", html);
            }

            // Draft case blocked (404) on all Stage 08 screens.
            Assert.Equal(HttpStatusCode.NotFound, (await player.GetAsync($"/Cases/{draftSlug}/Scenes")).StatusCode);
            Assert.Equal(HttpStatusCode.NotFound, (await player.GetAsync($"/Cases/{draftSlug}/Map")).StatusCode);
            Assert.Equal(HttpStatusCode.NotFound, (await player.GetAsync($"/Cases/{draftSlug}/Evidence")).StatusCode);
            Assert.Equal(HttpStatusCode.NotFound, (await player.GetAsync($"/Cases/{draftSlug}/Board")).StatusCode);

            // Public images are readable, while a locked detail is fetched by the inspection view.
            Assert.Equal(HttpStatusCode.OK, (await player.GetAsync($"/Cases/{pubSlug}/Media/{panoId}")).StatusCode);
            Assert.Equal(HttpStatusCode.OK, (await player.GetAsync($"/Cases/{pubSlug}/Media/{mapId}")).StatusCode);
            Assert.Equal(HttpStatusCode.OK, (await player.GetAsync($"/Cases/{pubSlug}/Media/{evMediaId}")).StatusCode);
            Assert.Equal(HttpStatusCode.NotFound, (await player.GetAsync($"/Cases/{pubSlug}/Media/{detailMediaId}")).StatusCode);

            var evidenceHtml = await player.GetStringAsync($"/Cases/{pubSlug}/Evidence");
            var token = Regex.Match(evidenceHtml, "name=\"ob-csrf-token\" content=\"([^\"]+)\"");
            Assert.True(token.Success);
            using var inspection = new HttpRequestMessage(HttpMethod.Post,
                $"/Cases/{pubSlug}/Media/{detailMediaId}/Inspect")
            {
                Content = JsonContent.Create(new
                {
                    pageId = inspectionPageId, detailId = inspectionDetailId, revision = 1,
                    tool = (int)EvidenceTools.Ultraviolet
                })
            };
            inspection.Headers.Add("RequestVerificationToken", WebUtility.HtmlDecode(token.Groups[1].Value));
            using var inspected = await player.SendAsync(inspection);
            Assert.Equal(HttpStatusCode.OK, inspected.StatusCode);
            Assert.Equal("image/png", inspected.Content.Headers.ContentType?.MediaType);

            Assert.Equal(HttpStatusCode.NotFound, (await player.GetAsync($"/Cases/{pubSlug}/Media/{endingMediaId}")).StatusCode);
            Assert.Equal(HttpStatusCode.NotFound, (await player.GetAsync($"/Cases/{pubSlug}/Media/{unreferencedEvMediaId}")).StatusCode);
            Assert.Equal(HttpStatusCode.NotFound, (await player.GetAsync($"/Cases/{pubSlug}/Media/{foreignMediaId}")).StatusCode);

            // Assert Q04: zero DB writes during Stage 08 reads.
            Assert.Equal(before, await SnapshotCountsAsync(factory));
        }
        finally
        {
            await using var cleanupDb = new ApplicationDbContext(
                new DbContextOptionsBuilder<ApplicationDbContext>().UseNpgsql(connection).Options);
            if (createdCaseIds.Count > 0)
                await cleanupDb.Cases.Where(c => createdCaseIds.Contains(c.Id)).ExecuteDeleteAsync();
            if (createdCategoryIds.Count > 0)
                await cleanupDb.Categories.Where(c => createdCategoryIds.Contains(c.Id)).ExecuteDeleteAsync();
            await cleanupDb.Users.Where(u => u.Email == adminEmail || u.Email == userEmail).ExecuteDeleteAsync();
            if (Directory.Exists(tempMediaDir))
                Directory.Delete(tempMediaDir, recursive: true);
        }
    }

    private static async Task<(int Cases, int Locations, int Evidence, int Solutions)> SnapshotCountsAsync(EngineFactory factory)
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        return (await db.Cases.CountAsync(), await db.Locations.CountAsync(), await db.Evidence.CountAsync(), await db.CaseSolutions.CountAsync());
    }

    private static void WritePng(string root, Guid caseId, string name)
    {
        var dir = Path.Combine(root, caseId.ToString("N"));
        Directory.CreateDirectory(dir);
        File.WriteAllBytes(Path.Combine(dir, name), TestOnlySampleCaseFixture.CreateMinimalPng());
    }

    private static async Task SeedAccountsAsync(EngineFactory factory, string adminEmail, string userEmail, string password)
    {
        await using var scope = factory.Services.CreateAsyncScope();
        await scope.ServiceProvider.GetRequiredService<IdentityRoleSeeder>().EnsureRolesAsync();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        if (await users.FindByEmailAsync(adminEmail) is null)
        {
            var a = new ApplicationUser { UserName = adminEmail, Email = adminEmail };
            Assert.True((await users.CreateAsync(a, password)).Succeeded);
            Assert.True((await users.AddToRoleAsync(a, AppRoles.Admin)).Succeeded);
        }
        if (await users.FindByEmailAsync(userEmail) is null)
        {
            var u = new ApplicationUser { UserName = userEmail, Email = userEmail };
            Assert.True((await users.CreateAsync(u, password)).Succeeded);
            Assert.True((await users.AddToRoleAsync(u, AppRoles.User)).Succeeded);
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

    private static HttpClient NewClient(EngineFactory factory) =>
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
        var connection = new NpgsqlConnectionStringBuilder(Environment.GetEnvironmentVariable("OBSCURA_ENGINE_TEST_CONNECTION"));
        if (connection.Host is not ("localhost" or "127.0.0.1" or "::1") ||
            connection.Database is not string name ||
            !Regex.IsMatch(name, @"\Aobscura_test_stage0[24678]_[a-z0-9_]+\z"))
        {
            throw new InvalidOperationException("Use a dedicated local OBSCURA scratch database for Stage 08 tests.");
        }

        return connection.ConnectionString;
    }

    private sealed class EngineFactory(string connection, string mediaPath) : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder) =>
            builder.ConfigureAppConfiguration((_, config) =>
                config.AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["ConnectionStrings:Obscura"] = connection,
                    ["Storage:CaseMediaPath"] = mediaPath
                }));
    }

    public sealed class Stage08PostgresFactAttribute : FactAttribute
    {
        public Stage08PostgresFactAttribute()
        {
            if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("OBSCURA_ENGINE_TEST_CONNECTION")))
            {
                Skip = "Set OBSCURA_ENGINE_TEST_CONNECTION to opt into local PostgreSQL Stage 08 tests.";
            }
        }
    }
}
