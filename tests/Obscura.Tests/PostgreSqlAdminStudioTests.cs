using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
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
using Obscura.Web.Services.Cases;
using Xunit;

namespace Obscura.Tests;

public sealed class PostgreSqlAdminStudioTests
{
    [Stage06PostgresFact]
    public async Task AdminStudioCrudValidationMediaSecurityAndCrossCaseIsolationWorkEndToEnd()
    {
        var connection = GetScratchConnection();
        var tempMediaDir = Path.Combine(Path.GetTempPath(), "obscura-stage06-tests-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempMediaDir);

        var key = Guid.NewGuid().ToString("N");
        var adminEmail = $"admin-{key}@example.invalid";
        var userEmail = $"user-{key}@example.invalid";
        var password = $"Local!9a{key}";

        Guid? createdCategoryId = null;
        Guid? caseAId = null;
        Guid? caseBId = null;

        try
        {
            using (var factory = new StudioFactory(connection, tempMediaDir))
            {
                await SeedAccountsAsync(factory, adminEmail, userEmail, password);

                using var guest = NewClient(factory);
                using var player = NewClient(factory);
                using var admin = NewClient(factory);

                // Guest and User must be denied Admin routes (including AJAX).
                using var guestGet = await guest.GetAsync("/Admin/Cases");
                AssertRedirect(guestGet, "/Admin/Login");

                await SignInAsync(player, "/Login", userEmail, password);
                using var playerGet = await player.GetAsync("/Admin/Categories");
                AssertRedirect(playerGet, "/AccessDenied");

                using var playerAjax = new HttpRequestMessage(HttpMethod.Post, "/Admin/Categories/Create");
                playerAjax.Headers.Add("X-Requested-With", "XMLHttpRequest");
                using var playerAjaxResponse = await player.SendAsync(playerAjax);
                Assert.Equal(HttpStatusCode.Forbidden, playerAjaxResponse.StatusCode);

                // Admin signs in via Admin Portal.
                await SignInAsync(admin, "/Admin/Login", adminEmail, password);

                // 1. Category CRUD.
                var catSlug = $"cat-{key[..8]}";
                using var catRes = await PostFormAsync(admin, "/Admin/Categories", "/Admin/Categories/Create", new()
                {
                    ["Slug"] = catSlug,
                    ["NameEn"] = "Archive Theft",
                    ["NameAr"] = "سرقة الأرشيف"
                });
                AssertRedirect(catRes, "/Admin/Categories");

                await using (var scope = factory.Services.CreateAsyncScope())
                {
                    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                    var category = await db.Categories.SingleAsync(c => c.Slug == catSlug);
                    createdCategoryId = category.Id;

                    // 2. Create two Draft Cases (A and B) to verify CRUD + cross-case isolation.
                    using var createA = await PostFormAsync(admin, "/Admin/Cases/Create", "/Admin/Cases/Create", new()
                    {
                        ["Code"] = $"ST06-A-{key[..6].ToUpperInvariant()}",
                        ["Slug"] = $"st06-a-{key[..6]}",
                        ["CategoryId"] = category.Id.ToString(),
                        ["Difficulty"] = "Easy",
                        ["TitleEn"] = "Studio Test Case A",
                        ["TitleAr"] = "قضية اختبار أ"
                    });
                    var locA = createA.Headers.Location!.OriginalString;
                    caseAId = Guid.Parse(locA.Split('/')[3]);

                    using var createB = await PostFormAsync(admin, "/Admin/Cases/Create", "/Admin/Cases/Create", new()
                    {
                        ["Code"] = $"ST06-B-{key[..6].ToUpperInvariant()}",
                        ["Slug"] = $"st06-b-{key[..6]}",
                        ["CategoryId"] = category.Id.ToString(),
                        ["Difficulty"] = "Medium",
                        ["TitleEn"] = "Studio Test Case B",
                        ["TitleAr"] = "قضية اختبار ب"
                    });
                    caseBId = Guid.Parse(createB.Headers.Location!.OriginalString.Split('/')[3]);
                }

                // Deleting a Category in use must fail safely without deletion.
                using var deleteCatBlocked = await PostFormAsync(admin, "/Admin/Categories", "/Admin/Categories/Delete", new()
                {
                    ["id"] = createdCategoryId.Value.ToString()
                });
                AssertRedirect(deleteCatBlocked, "/Admin/Categories");

                // 3. Reject invalid media upload (script masquerading as PNG).
                using (var badForm = new MultipartFormDataContent())
                {
                    badForm.Add(new StringContent(await GetAntiforgeryTokenAsync(admin, $"/Admin/Cases/{caseAId}/Media")), "__RequestVerificationToken");
                    badForm.Add(new StringContent("1"), "expectedRevision");
                    badForm.Add(new StringContent("Cover"), "Role");
                    badForm.Add(new StringContent("PublicCase"), "Access");
                    var badFile = new ByteArrayContent(Encoding.UTF8.GetBytes("<svg><script>alert(1)</script></svg>"));
                    badFile.Headers.ContentType = MediaTypeHeaderValue.Parse("image/png");
                    badForm.Add(badFile, "File", "evil.png");

                    using var badReq = new HttpRequestMessage(HttpMethod.Post, $"/Admin/Cases/{caseAId}/Media/Upload") { Content = badForm };
                    badReq.Headers.Add("X-Requested-With", "XMLHttpRequest");
                    using var badRes = await admin.SendAsync(badReq);
                    Assert.Equal(HttpStatusCode.BadRequest, badRes.StatusCode);
                }

                // 4. Upload valid PNG media (Cover + Panorama + Evidence + Ending).
                var coverId = await UploadValidPngAsync(admin, caseAId!.Value, MediaRole.Cover, MediaAccess.PublicCase, "cover.png");
                var mapId = await UploadValidPngAsync(admin, caseAId.Value, MediaRole.Map, MediaAccess.PublicCase, "map.png");
                var panoId = await UploadValidPngAsync(admin, caseAId.Value, MediaRole.Panorama, MediaAccess.PublicCase, "room.png");
                var evMediaId = await UploadValidPngAsync(admin, caseAId.Value, MediaRole.Evidence, MediaAccess.PublicCase, "doc.png");
                var storyId = await UploadValidPngAsync(admin, caseAId.Value, MediaRole.Story, MediaAccess.PublicCase, "story.png");
                var portraitId = await UploadValidPngAsync(admin, caseAId.Value, MediaRole.Portrait, MediaAccess.PublicCase, "suspect.png");
                var endingId = await UploadValidPngAsync(admin, caseAId.Value, MediaRole.Ending, MediaAccess.Solution, "ending.png");

                // Player must be forbidden from Admin Media file endpoint.
                using var playerMedia = await player.GetAsync($"/Admin/Cases/{caseAId}/Media/{coverId}/File");
                AssertRedirect(playerMedia, "/AccessDenied");

                // 5. Add Location + Hotspot + Evidence + Detail + Character + Motive + Q&A + Rules + Solution + Ending.
                int rev;
                Guid locAId;
                Guid evAId;
                Guid evBId;
                await using (var scope = factory.Services.CreateAsyncScope())
                {
                    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                    rev = (await db.Cases.AsNoTracking().SingleAsync(c => c.Id == caseAId)).Revision;

                    var evB = new Evidence { CaseId = caseBId!.Value, Key = "foreign-ev", Order = 0, NameEn = "Foreign", NameAr = "دخيل" };
                    db.Evidence.Add(evB);
                    await new CaseContentWriter(db).SaveDraftAsync(caseBId.Value, 1);
                    evBId = evB.Id;
                }

                // Save Metadata with Cover
                var studioUrl = $"/Admin/Cases/{caseAId}/Studio/metadata";
                await PostFormAsync(admin, studioUrl, $"/Admin/Cases/{caseAId}/Studio/Metadata", new()
                {
                    ["ExpectedRevision"] = rev.ToString(),
                    ["Code"] = $"ST06-A-{key[..6].ToUpperInvariant()}",
                    ["Slug"] = $"st06-a-{key[..6]}",
                    ["CategoryId"] = createdCategoryId.Value.ToString(),
                    ["Difficulty"] = "Easy",
                    ["TitleEn"] = "Studio Test Case A",
                    ["TitleAr"] = "قضية اختبار أ",
                    ["SummaryEn"] = "Summary EN",
                    ["SummaryAr"] = "ملخص عربي",
                    ["BriefingEn"] = "Briefing EN",
                    ["BriefingAr"] = "إحاطة عربية",
                    ["CoverMediaId"] = coverId.ToString(),
                    ["MapMediaId"] = mapId.ToString()
                });

                await using (var scope = factory.Services.CreateAsyncScope())
                {
                    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                    rev = (await db.Cases.AsNoTracking().SingleAsync(c => c.Id == caseAId)).Revision;
                }

                // Save Location
                await PostFormAsync(admin, $"/Admin/Cases/{caseAId}/Studio/locations", $"/Admin/Cases/{caseAId}/Studio/Locations/Save", new()
                {
                    ["ExpectedRevision"] = rev.ToString(),
                    ["Key"] = "study",
                    ["Order"] = "0",
                    ["TitleEn"] = "Study",
                    ["TitleAr"] = "المكتب",
                    ["DescriptionEn"] = "Quiet study",
                    ["DescriptionAr"] = "مكتب هادئ",
                    ["PanoramaMediaId"] = panoId.ToString(),
                    ["StartsAccessible"] = "true"
                });

                await using (var scope = factory.Services.CreateAsyncScope())
                {
                    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                    var loc = await db.Locations.AsNoTracking().SingleAsync(l => l.CaseId == caseAId && l.Key == "study");
                    locAId = loc.Id;
                    rev = (await db.Cases.AsNoTracking().SingleAsync(c => c.Id == caseAId)).Revision;
                }

                var locationsUrl = $"/Admin/Cases/{caseAId}/Studio/locations";
                var mapPositionUrl = $"/Admin/Cases/{caseAId}/Studio/Locations/MapPosition?culture=ar&ui-culture=ar";
                var token = await GetAntiforgeryTokenAsync(admin, locationsUrl);
                using (var arabicMap = new HttpRequestMessage(HttpMethod.Post, mapPositionUrl))
                {
                    arabicMap.Headers.Add("X-Requested-With", "XMLHttpRequest");
                    arabicMap.Headers.Add("RequestVerificationToken", token);
                    arabicMap.Content = new FormUrlEncodedContent(new KeyValuePair<string, string>[]
                    {
                        new("ExpectedRevision", rev.ToString()),
                        new("LocationId", locAId.ToString()),
                        new("__Invariant", "MapX"),
                        new("__Invariant", "MapY"),
                        new("MapX", "0.2500"),
                        new("MapY", "0.7500")
                    });
                    using var result = await admin.SendAsync(arabicMap);
                    Assert.Equal(HttpStatusCode.OK, result.StatusCode);
                    rev++;
                }

                using (var malformedMap = new HttpRequestMessage(HttpMethod.Post, mapPositionUrl))
                {
                    malformedMap.Headers.Add("X-Requested-With", "XMLHttpRequest");
                    malformedMap.Headers.Add("RequestVerificationToken", token);
                    malformedMap.Content = new FormUrlEncodedContent(new Dictionary<string, string>
                    {
                        ["ExpectedRevision"] = rev.ToString(),
                        ["LocationId"] = locAId.ToString(),
                        ["MapX"] = "invalid",
                        ["MapY"] = "invalid"
                    });
                    using var result = await admin.SendAsync(malformedMap);
                    Assert.Equal(HttpStatusCode.BadRequest, result.StatusCode);
                }

                await using (var scope = factory.Services.CreateAsyncScope())
                {
                    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                    var loc = await db.Locations.AsNoTracking().SingleAsync(l => l.Id == locAId);
                    Assert.Equal(0.25m, loc.MapX);
                    Assert.Equal(0.75m, loc.MapY);
                }

                // Save Evidence
                await PostFormAsync(admin, $"/Admin/Cases/{caseAId}/Studio/evidence", $"/Admin/Cases/{caseAId}/Studio/Evidence/Save", new()
                {
                    ["ExpectedRevision"] = rev.ToString(),
                    ["Key"] = "note",
                    ["Order"] = "0",
                    ["Kind"] = "Document",
                    ["NameEn"] = "Note",
                    ["NameAr"] = "مذكرة",
                    ["DescriptionEn"] = "Folded note",
                    ["DescriptionAr"] = "مذكرة مطوية",
                    ["LocationId"] = locAId.ToString(),
                    ["StartsAvailable"] = "false"
                });

                await using (var scope = factory.Services.CreateAsyncScope())
                {
                    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                    evAId = (await db.Evidence.AsNoTracking().SingleAsync(e => e.CaseId == caseAId && e.Key == "note")).Id;
                    rev = (await db.Cases.AsNoTracking().SingleAsync(c => c.Id == caseAId)).Revision;
                }

                // Reject cross-case EvidenceId in SceneHotspot AJAX!
                using (var crossReq = new HttpRequestMessage(HttpMethod.Post, $"/Admin/Cases/{caseAId}/Studio/Hotspots/Save"))
                {
                    crossReq.Headers.Add("X-Requested-With", "XMLHttpRequest");
                    crossReq.Headers.Add("RequestVerificationToken", await GetAntiforgeryTokenAsync(admin, $"/Admin/Cases/{caseAId}/Studio/locations"));
                    crossReq.Content = new FormUrlEncodedContent(new Dictionary<string, string>
                    {
                        ["ExpectedRevision"] = rev.ToString(),
                        ["LocationId"] = locAId.ToString(),
                        ["Key"] = "bad-spot",
                        ["X"] = "0.5",
                        ["Y"] = "0.5",
                        ["EvidenceId"] = evBId.ToString()
                    });
                    using var crossRes = await admin.SendAsync(crossReq);
                    Assert.Equal(HttpStatusCode.BadRequest, crossRes.StatusCode);
                }

                // Reject invalid coordinates (> 1)
                using (var badCoordReq = new HttpRequestMessage(HttpMethod.Post, $"/Admin/Cases/{caseAId}/Studio/Hotspots/Save"))
                {
                    badCoordReq.Headers.Add("X-Requested-With", "XMLHttpRequest");
                    badCoordReq.Headers.Add("RequestVerificationToken", await GetAntiforgeryTokenAsync(admin, $"/Admin/Cases/{caseAId}/Studio/locations"));
                    badCoordReq.Content = new FormUrlEncodedContent(new Dictionary<string, string>
                    {
                        ["ExpectedRevision"] = rev.ToString(),
                        ["LocationId"] = locAId.ToString(),
                        ["Key"] = "bad-coord",
                        ["X"] = "1.25",
                        ["Y"] = "0.5"
                    });
                    using var badCoordRes = await admin.SendAsync(badCoordReq);
                    Assert.Equal(HttpStatusCode.BadRequest, badCoordRes.StatusCode);
                }

                // Incomplete draft cannot publish!
                await PostFormAsync(admin, $"/Admin/Cases/{caseAId}/Studio/validate", $"/Admin/Cases/{caseAId}/Publish", new()
                {
                    ["expectedRevision"] = rev.ToString()
                });
                await using (var scope = factory.Services.CreateAsyncScope())
                {
                    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                    var reloaded = await db.Cases.AsNoTracking().SingleAsync(c => c.Id == caseAId);
                    Assert.Equal(CaseStatus.Draft, reloaded.Status);
                }

                // Complete Case A using remaining entities and verify publish works.
                await using (var scope = factory.Services.CreateAsyncScope())
                {
                    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                    var caseEntity = await db.Cases.SingleAsync(c => c.Id == caseAId);
                    var currentRev = caseEntity.Revision;

                    var page = new EvidencePage { CaseId = caseAId.Value, EvidenceId = evAId, Order = 0, Role = EvidencePageRole.Front, MediaId = evMediaId, SupportedTools = EvidenceTools.Magnifier };
                    var detail = new EvidenceDetail { CaseId = caseAId.Value, EvidenceId = evAId, EvidencePageId = page.Id, Key = "stamp", X = 0.25m, Y = 0.75m, LabelEn = "Stamp", LabelAr = "ختم", DescriptionEn = "Dated", DescriptionAr = "مؤرخ", RequiredTool = EvidenceTools.Magnifier };
                    var hotspot = new SceneHotspot { CaseId = caseAId.Value, LocationId = locAId, Key = "desk", X = 0.5m, Y = 0.5m, LabelEn = "Desk", LabelAr = "مكتب", ObservationEn = "Note inside", ObservationAr = "مذكرة", EvidenceId = evAId };
                    var story = new StoryChapter { CaseId = caseAId.Value, Order = 0, TitleEn = "Start", TitleAr = "البداية", BodyEn = "Story", BodyAr = "قصة", MediaId = storyId };
                    var suspect = new Character { CaseId = caseAId.Value, Key = "suspect-1", Order = 0, NameEn = "Omar", NameAr = "عمر", RoleEn = "Clerk", RoleAr = "موظف", BackgroundEn = "Staff", BackgroundAr = "طاقم", PortraitMediaId = portraitId };
                    var motive = new MotiveOption { CaseId = caseAId.Value, Key = "motive-1", Order = 0, TextEn = "Debt", TextAr = "دين" };
                    var ending = new EndingChapter { CaseId = caseAId.Value, Order = 0, TitleEn = "End", TitleAr = "النهاية", BodyEn = "Solved", BodyAr = "محلولة", MediaId = endingId };
                    var sol = new Obscura.Web.Models.Cases.Private.CaseSolution { CaseId = caseAId.Value, CorrectCharacterId = suspect.Id, CorrectMotiveOptionId = motive.Id, ExplanationEn = "Solved", ExplanationAr = "تم الحل" };
                    var solEv = new Obscura.Web.Models.Cases.Private.SolutionEvidence { CaseId = caseAId.Value, CaseSolutionId = sol.Id, EvidenceId = evAId, IsRequired = true, Weight = 100 };

                    db.AddRange(page, detail, hotspot, story, suspect, motive, ending, sol, solEv);
                    rev = await new CaseContentWriter(db).SaveDraftAsync(caseAId.Value, currentRev);
                }

                await PostFormAsync(admin, $"/Admin/Cases/{caseAId}/Studio/validate", $"/Admin/Cases/{caseAId}/Publish", new()
                {
                    ["expectedRevision"] = rev.ToString()
                });
            }

            // Simulate app restart with a brand new WebApplicationFactory instance!
            using (var restartedFactory = new StudioFactory(connection, tempMediaDir))
            {
                using var adminAfterRestart = NewClient(restartedFactory);
                await SignInAsync(adminAfterRestart, "/Admin/Login", adminEmail, password);

                using var studioAfterRestart = await adminAfterRestart.GetAsync($"/Admin/Cases/{caseAId}/Studio/validate");
                Assert.Equal(HttpStatusCode.OK, studioAfterRestart.StatusCode);

                await using var scope = restartedFactory.Services.CreateAsyncScope();
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                var published = await db.Cases.AsNoTracking().SingleAsync(c => c.Id == caseAId);
                Assert.Equal(CaseStatus.Published, published.Status);
                Assert.True(await db.Cases.AsNoTracking().AnyAsync(c => c.Id == caseBId && c.Status == CaseStatus.Draft));

                await PostFormAsync(adminAfterRestart, "/Admin/Cases", $"/Admin/Cases/{caseAId}/Delete", new()
                {
                    ["expectedRevision"] = (published.Revision - 1).ToString()
                });
                Assert.True(await db.Cases.AsNoTracking().AnyAsync(c => c.Id == caseAId));

                // Delete Case A and confirm Case B and its rows remain intact.
                await PostFormAsync(adminAfterRestart, "/Admin/Cases", $"/Admin/Cases/{caseAId}/Delete", new()
                {
                    ["expectedRevision"] = published.Revision.ToString()
                });
                Assert.False(await db.Cases.AsNoTracking().AnyAsync(c => c.Id == caseAId));
                Assert.True(await db.Cases.AsNoTracking().AnyAsync(c => c.Id == caseBId));
                Assert.False(Directory.Exists(Path.Combine(tempMediaDir, caseAId!.Value.ToString("N"))));
            }
        }
        finally
        {
            await using var cleanupDb = new ApplicationDbContext(
                new DbContextOptionsBuilder<ApplicationDbContext>().UseNpgsql(connection).Options);
            if (caseAId.HasValue) await cleanupDb.Cases.Where(c => c.Id == caseAId.Value).ExecuteDeleteAsync();
            if (caseBId.HasValue) await cleanupDb.Cases.Where(c => c.Id == caseBId.Value).ExecuteDeleteAsync();
            if (createdCategoryId.HasValue) await cleanupDb.Categories.Where(c => c.Id == createdCategoryId.Value).ExecuteDeleteAsync();
            await cleanupDb.Users.Where(u => u.Email == adminEmail || u.Email == userEmail).ExecuteDeleteAsync();
            if (Directory.Exists(tempMediaDir)) Directory.Delete(tempMediaDir, recursive: true);
        }
    }

    private static async Task<Guid> UploadValidPngAsync(HttpClient admin, Guid caseId, MediaRole role, MediaAccess access, string fileName)
    {
        var token = await GetAntiforgeryTokenAsync(admin, $"/Admin/Cases/{caseId}/Media");
        var revHtml = await admin.GetStringAsync($"/Admin/Cases/{caseId}/Media");
        var revMatch = Regex.Match(revHtml, "name=\"expectedRevision\"[^>]*value=\"(\\d+)\"");
        var rev = revMatch.Success ? revMatch.Groups[1].Value : "1";

        using var form = new MultipartFormDataContent();
        form.Add(new StringContent(token), "__RequestVerificationToken");
        form.Add(new StringContent(rev), "expectedRevision");
        form.Add(new StringContent(role.ToString()), "Role");
        form.Add(new StringContent(access.ToString()), "Access");
        form.Add(new StringContent($"Alt EN {fileName}"), "AltEn");
        form.Add(new StringContent($"نص بديل {fileName}"), "AltAr");

        var png = new ByteArrayContent(TestOnlySampleCaseFixture.CreateMinimalPng());
        png.Headers.ContentType = MediaTypeHeaderValue.Parse("image/png");
        form.Add(png, "File", fileName);

        using var req = new HttpRequestMessage(HttpMethod.Post, $"/Admin/Cases/{caseId}/Media/Upload") { Content = form };
        req.Headers.Add("X-Requested-With", "XMLHttpRequest");
        using var res = await admin.SendAsync(req);
        res.EnsureSuccessStatusCode();
        using var json = JsonDocument.Parse(await res.Content.ReadAsStringAsync());
        return json.RootElement.GetProperty("media").GetProperty("id").GetGuid();
    }

    private static async Task SeedAccountsAsync(StudioFactory factory, string adminEmail, string userEmail, string password)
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
        using var response = await PostFormAsync(client, path, path, new()
        {
            ["Email"] = email,
            ["Password"] = password
        });
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
    }

    private static async Task<string> GetAntiforgeryTokenAsync(HttpClient client, string formPath)
    {
        var html = await client.GetStringAsync(formPath);
        var token = Regex.Match(html, "name=\"__RequestVerificationToken\"[^>]*value=\"([^\"]+)\"");
        if (!token.Success)
        {
            token = Regex.Match(html, "name=\"ob-csrf-token\"[^>]*content=\"([^\"]+)\"");
        }
        Assert.True(token.Success);
        return WebUtility.HtmlDecode(token.Groups[1].Value);
    }

    private static async Task<HttpResponseMessage> PostFormAsync(HttpClient client, string formPath, string postPath, Dictionary<string, string> fields)
    {
        fields["__RequestVerificationToken"] = await GetAntiforgeryTokenAsync(client, formPath);
        using var content = new FormUrlEncodedContent(fields);
        return await client.PostAsync(postPath, content);
    }

    private static HttpClient NewClient(StudioFactory factory) =>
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
        var connection = new NpgsqlConnectionStringBuilder(Environment.GetEnvironmentVariable("OBSCURA_ADMIN_TEST_CONNECTION"));
        if (connection.Host is not ("localhost" or "127.0.0.1" or "::1") ||
            connection.Database is not string name ||
            !Regex.IsMatch(name, @"\Aobscura_test_stage0[246]_[a-z0-9_]+\z"))
        {
            throw new InvalidOperationException("Use a dedicated local OBSCURA scratch database for Admin Studio tests.");
        }

        return connection.ConnectionString;
    }

    private sealed class StudioFactory(string connection, string mediaPath) : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder) =>
            builder.ConfigureAppConfiguration((_, config) =>
                config.AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["ConnectionStrings:Obscura"] = connection,
                    ["Storage:CaseMediaPath"] = mediaPath
                }));
    }

    public sealed class Stage06PostgresFactAttribute : FactAttribute
    {
        public Stage06PostgresFactAttribute()
        {
            if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("OBSCURA_ADMIN_TEST_CONNECTION")))
            {
                Skip = "Set OBSCURA_ADMIN_TEST_CONNECTION to opt into local PostgreSQL Admin Studio tests.";
            }
        }
    }
}
