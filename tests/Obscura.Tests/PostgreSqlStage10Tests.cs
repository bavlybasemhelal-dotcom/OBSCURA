using System.Net;
using System.Net.Http.Json;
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
using Xunit;

namespace Obscura.Tests;

public sealed class PostgreSqlStage10Tests
{
    [Stage10PostgresFact]
    public async Task EndToEndDeductionTicketsEndingMediaAdminPlaytestPublishAndReadOnlyDb()
    {
        var connection = GetScratchConnection();
        var tempMediaDir = Path.Combine(Path.GetTempPath(), "obscura-stage10-tests-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempMediaDir);

        var key = Guid.NewGuid().ToString("N")[..8];
        var adminEmail = $"admin-st10-{key}@example.invalid";
        var userAEmail = $"player-a-st10-{key}@example.invalid";
        var userBEmail = $"player-b-st10-{key}@example.invalid";
        var password = $"Local!9a{Guid.NewGuid():N}";

        var createdCaseIds = new List<Guid>();
        var createdCategoryIds = new List<Guid>();

        try
        {
            using var factory = new Stage10Factory(connection, tempMediaDir);
            await SeedAccountsAsync(factory, adminEmail, userAEmail, userBEmail, password);

            string pubSlug, draftSlug;
            Guid pubId, draftId;
            Guid culpritId, innocentId, rightMotiveId, wrongMotiveId;
            Guid reqEvId, optEvId, irrelEvId, foreignEvId;
            Guid endingMediaId, draftCulpritId, draftMotiveId, draftEvId;

            await using (var scope = factory.Services.CreateAsyncScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                var now = DateTimeOffset.UtcNow;

                var cat = new Category { Slug = $"st10-cat-{key}", NameEn = "Verdict", NameAr = "الحكم" };
                createdCategoryIds.Add(cat.Id);

                var pub = new CaseFile
                {
                    Code = $"ST10-P-{key.ToUpperInvariant()}", Slug = $"st10-pub-{key}",
                    CategoryId = cat.Id, Difficulty = CaseDifficulty.Medium, Status = CaseStatus.Draft,
                    TitleEn = "Sealed Verdict", TitleAr = "الحكم المختوم",
                    SummaryEn = "Public summary without secret.", SummaryAr = "ملخص عام.",
                    BriefingEn = "Public briefing without secret.", BriefingAr = "إحاطة عامة.",
                    Revision = 1, CreatedAt = now, UpdatedAt = now, PublishedAt = now
                };
                var draft = new CaseFile
                {
                    Code = $"ST10-D-{key.ToUpperInvariant()}", Slug = $"st10-draft-{key}",
                    CategoryId = cat.Id, Difficulty = CaseDifficulty.Easy, Status = CaseStatus.Draft,
                    TitleEn = "Draft Playtest Case", TitleAr = "مسودة تجربة",
                    SummaryEn = "Draft summary.", SummaryAr = "ملخص مسودة.",
                    BriefingEn = "Draft briefing.", BriefingAr = "إحاطة مسودة.",
                    Revision = 1, CreatedAt = now, UpdatedAt = now
                };

                pubId = pub.Id; pubSlug = pub.Slug;
                draftId = draft.Id; draftSlug = draft.Slug;
                createdCaseIds.AddRange([pub.Id, draft.Id]);
                db.AddRange(cat, pub, draft);
                await db.SaveChangesAsync();

                // Populate complete valid published case.
                var pubCover = TestOnlySampleCaseFixture.CreateMediaRecord(pub.Id, MediaRole.Cover, MediaAccess.PublicCase, "cover.png");
                var pubStory = TestOnlySampleCaseFixture.CreateMediaRecord(pub.Id, MediaRole.Story, MediaAccess.PublicCase, "story.png");
                var pubPano = TestOnlySampleCaseFixture.CreateMediaRecord(pub.Id, MediaRole.Panorama, MediaAccess.PublicCase, "pano.png");
                var pubPortrait = TestOnlySampleCaseFixture.CreateMediaRecord(pub.Id, MediaRole.Portrait, MediaAccess.PublicCase, "portrait.png");
                var pubEvImg = TestOnlySampleCaseFixture.CreateMediaRecord(pub.Id, MediaRole.Evidence, MediaAccess.PublicCase, "ev.png");
                var pubEndImg = TestOnlySampleCaseFixture.CreateMediaRecord(pub.Id, MediaRole.Ending, MediaAccess.Solution, "end.png");
                foreach (var m in new[] { pubCover, pubStory, pubPano, pubPortrait, pubEvImg, pubEndImg })
                    WritePng(tempMediaDir, pub.Id, m.StorageName);
                pub.CoverMediaId = pubCover.Id;
                endingMediaId = pubEndImg.Id;

                var loc = new Location { CaseId = pub.Id, Key = "room-1", Order = 0, TitleEn = "Office", TitleAr = "المكتب", DescriptionEn = "Desk.", DescriptionAr = "مكتب.", PanoramaMediaId = pubPano.Id, StartsAccessible = true };
                var culprit = new Character { CaseId = pub.Id, Key = "sara", Order = 0, NameEn = "Sara", NameAr = "سارة", RoleEn = "Archivist", RoleAr = "أمينة", BackgroundEn = "Staff.", BackgroundAr = "موظفة.", PortraitMediaId = pubPortrait.Id };
                var innocent = new Character { CaseId = pub.Id, Key = "karim", Order = 1, NameEn = "Karim", NameAr = "كريم", RoleEn = "Guard", RoleAr = "حارس", BackgroundEn = "Guard.", BackgroundAr = "حارس.", PortraitMediaId = pubPortrait.Id };
                var rightMotive = new MotiveOption { CaseId = pub.Id, Key = "m-right", Order = 0, TextEn = "Audit delay", TextAr = "تأخير الجرد" };
                var wrongMotive = new MotiveOption { CaseId = pub.Id, Key = "m-wrong", Order = 1, TextEn = "Theft", TextAr = "سرقة" };
                var reqEv = new Evidence { CaseId = pub.Id, Key = "req-log", Order = 0, Kind = EvidenceKind.Record, NameEn = "Transfer Log", NameAr = "سجل النقل", DescriptionEn = "Key log.", DescriptionAr = "سجل.", StartsAvailable = true };
                var optEv = new Evidence { CaseId = pub.Id, Key = "opt-roster", Order = 1, Kind = EvidenceKind.Document, NameEn = "Roster", NameAr = "جدول", DescriptionEn = "Roster.", DescriptionAr = "جدول.", StartsAvailable = true };
                var irrelEv = new Evidence { CaseId = pub.Id, Key = "irrel-photo", Order = 2, Kind = EvidenceKind.Photograph, NameEn = "Hall Photo", NameAr = "صورة", DescriptionEn = "Unrelated.", DescriptionAr = "غير مرتبط.", StartsAvailable = true };

                var sol = new CaseSolution
                {
                    CaseId = pub.Id, CorrectCharacterId = culprit.Id, CorrectMotiveOptionId = rightMotive.Id,
                    ExplanationEn = "PRIVATE_EXPLANATION_ST10_SECRET_TEXT", ExplanationAr = "تفسير_سري_١٠"
                };

                culpritId = culprit.Id; innocentId = innocent.Id;
                rightMotiveId = rightMotive.Id; wrongMotiveId = wrongMotive.Id;
                reqEvId = reqEv.Id; optEvId = optEv.Id; irrelEvId = irrelEv.Id;

                db.AddRange(pubCover, pubStory, pubPano, pubPortrait, pubEvImg, pubEndImg,
                    loc, culprit, innocent, rightMotive, wrongMotive, reqEv, optEv, irrelEv, sol,
                    new StoryChapter { CaseId = pub.Id, Order = 0, TitleEn = "Intro", TitleAr = "مقدمة", BodyEn = "Start.", BodyAr = "بداية.", MediaId = pubStory.Id },
                    new EvidencePage { CaseId = pub.Id, EvidenceId = reqEv.Id, Order = 0, Role = EvidencePageRole.Front, MediaId = pubEvImg.Id },
                    new EvidencePage { CaseId = pub.Id, EvidenceId = optEv.Id, Order = 0, Role = EvidencePageRole.Front, MediaId = pubEvImg.Id },
                    new EvidencePage { CaseId = pub.Id, EvidenceId = irrelEv.Id, Order = 0, Role = EvidencePageRole.Front, MediaId = pubEvImg.Id },
                    new SolutionEvidence { CaseId = pub.Id, CaseSolutionId = sol.Id, EvidenceId = reqEv.Id, IsRequired = true, Weight = 100 },
                    new SolutionEvidence { CaseId = pub.Id, CaseSolutionId = sol.Id, EvidenceId = optEv.Id, IsRequired = false, Weight = 1 },
                    new EvaluationSettings { CaseId = pub.Id, SuspectWeight = 40, MotiveWeight = 20, EvidenceWeight = 30, HintsWeight = 10 },
                    new EndingChapter { CaseId = pub.Id, Order = 0, TitleEn = "PRIVATE_ENDING_CH1_ST10", TitleAr = "نهاية_١", BodyEn = "PRIVATE_BODY_CH1_ST10", BodyAr = "نص_١", MediaId = pubEndImg.Id },
                    new EndingChapter { CaseId = pub.Id, Order = 1, TitleEn = "PRIVATE_ENDING_CH2_ST10", TitleAr = "نهاية_٢", BodyEn = "PRIVATE_BODY_CH2_ST10", BodyAr = "نص_٢", MediaId = pubEndImg.Id });

                // Populate complete valid Draft case for Admin Playtest & Publish check.
                var dCover = TestOnlySampleCaseFixture.CreateMediaRecord(draft.Id, MediaRole.Cover, MediaAccess.PublicCase, "dcover.png");
                var dStory = TestOnlySampleCaseFixture.CreateMediaRecord(draft.Id, MediaRole.Story, MediaAccess.PublicCase, "dstory.png");
                var dPano = TestOnlySampleCaseFixture.CreateMediaRecord(draft.Id, MediaRole.Panorama, MediaAccess.PublicCase, "dpano.png");
                var dPortrait = TestOnlySampleCaseFixture.CreateMediaRecord(draft.Id, MediaRole.Portrait, MediaAccess.PublicCase, "dportrait.png");
                var dEvImg = TestOnlySampleCaseFixture.CreateMediaRecord(draft.Id, MediaRole.Evidence, MediaAccess.PublicCase, "dev.png");
                var dEndImg = TestOnlySampleCaseFixture.CreateMediaRecord(draft.Id, MediaRole.Ending, MediaAccess.Solution, "dend.png");
                foreach (var m in new[] { dCover, dStory, dPano, dPortrait, dEvImg, dEndImg })
                    WritePng(tempMediaDir, draft.Id, m.StorageName);
                draft.CoverMediaId = dCover.Id;

                var dLoc = new Location { CaseId = draft.Id, Key = "d-room", Order = 0, TitleEn = "Vault", TitleAr = "الخزنة", DescriptionEn = "Vault.", DescriptionAr = "خزنة.", PanoramaMediaId = dPano.Id, StartsAccessible = true };
                var dChar = new Character { CaseId = draft.Id, Key = "d-suspect", Order = 0, NameEn = "Omar", NameAr = "عمر", RoleEn = "Clerk", RoleAr = "كاتب", BackgroundEn = "Clerk.", BackgroundAr = "كاتب.", PortraitMediaId = dPortrait.Id };
                var dMotive = new MotiveOption { CaseId = draft.Id, Key = "d-motive", Order = 0, TextEn = "Cover error", TextAr = "تغطية خطأ" };
                var dEv = new Evidence { CaseId = draft.Id, Key = "d-ev", Order = 0, Kind = EvidenceKind.Document, NameEn = "Memo", NameAr = "مذكرة", DescriptionEn = "Memo.", DescriptionAr = "مذكرة.", StartsAvailable = true };
                var dSol = new CaseSolution { CaseId = draft.Id, CorrectCharacterId = dChar.Id, CorrectMotiveOptionId = dMotive.Id, ExplanationEn = "DRAFT_PRIVATE_EXPLANATION_ST10", ExplanationAr = "تفسير_مسودة" };

                foreignEvId = dEv.Id;
                draftCulpritId = dChar.Id; draftMotiveId = dMotive.Id; draftEvId = dEv.Id;

                db.AddRange(dCover, dStory, dPano, dPortrait, dEvImg, dEndImg, dLoc, dChar, dMotive, dEv, dSol,
                    new StoryChapter { CaseId = draft.Id, Order = 0, TitleEn = "Draft Ch1", TitleAr = "فصل ١", BodyEn = "Draft body.", BodyAr = "نص.", MediaId = dStory.Id },
                    new EvidencePage { CaseId = draft.Id, EvidenceId = dEv.Id, Order = 0, Role = EvidencePageRole.Front, MediaId = dEvImg.Id },
                    new SolutionEvidence { CaseId = draft.Id, CaseSolutionId = dSol.Id, EvidenceId = dEv.Id, IsRequired = true, Weight = 100 },
                    new EvaluationSettings { CaseId = draft.Id, SuspectWeight = 40, MotiveWeight = 20, EvidenceWeight = 30, HintsWeight = 10 },
                    new EndingChapter { CaseId = draft.Id, Order = 0, TitleEn = "Draft End", TitleAr = "نهاية", BodyEn = "Draft resolved.", BodyAr = "تم الحل.", MediaId = dEndImg.Id });

                await db.SaveChangesAsync();
                pub.Status = CaseStatus.Published;
                await db.SaveChangesAsync();
            }

            using var userA = NewClient(factory);
            using var userB = NewClient(factory);
            using var admin = NewClient(factory);

            await SignInAsync(userA, "/Login", userAEmail, password);
            await SignInAsync(userB, "/Login", userBEmail, password);
            await SignInAsync(admin, "/Admin/Login", adminEmail, password);

            var before = await SnapshotCountsAsync(factory);

            // User cannot open Draft or Admin Playtest.
            Assert.Equal(HttpStatusCode.NotFound, (await userA.GetAsync($"/Cases/{draftSlug}/Deduction")).StatusCode);
            AssertRedirect(await userA.GetAsync($"/Admin/Cases/{draftId}/Playtest/Room"), "/AccessDenied");

            // Deduction page leaks ZERO secrets.
            var deductHtml = await userA.GetStringAsync($"/Cases/{pubSlug}/Deduction");
            Assert.DoesNotContain("PRIVATE_EXPLANATION_ST10_SECRET_TEXT", deductHtml);
            Assert.DoesNotContain("PRIVATE_ENDING_CH1_ST10", deductHtml);
            var csrfA = ExtractCsrfMeta(deductHtml);

            // Direct Reconstruction / Debrief / EndingMedia without ticket -> 403 Forbidden.
            Assert.Equal(HttpStatusCode.Forbidden, (await userA.GetAsync($"/Cases/{pubSlug}/Reconstruction/1")).StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, (await userA.GetAsync($"/Cases/{pubSlug}/Debrief")).StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, (await userA.GetAsync($"/Cases/{pubSlug}/EndingMedia/{endingMediaId}")).StatusCode);

            // Reject duplicate evidence, cross-case evidence, and wrong revision with 400.
            Assert.Equal(HttpStatusCode.BadRequest, (await PostJsonAsync(userA, csrfA, $"/Cases/{pubSlug}/Deduction/Evaluate",
                new { characterId = culpritId, motiveOptionId = rightMotiveId, evidenceIds = new[] { reqEvId, reqEvId }, revision = 1, hintCount = 0, hintCostUsed = 0 })).StatusCode);
            Assert.Equal(HttpStatusCode.BadRequest, (await PostJsonAsync(userA, csrfA, $"/Cases/{pubSlug}/Deduction/Evaluate",
                new { characterId = culpritId, motiveOptionId = rightMotiveId, evidenceIds = new[] { foreignEvId }, revision = 1, hintCount = 0, hintCostUsed = 0 })).StatusCode);
            Assert.Equal(HttpStatusCode.BadRequest, (await PostJsonAsync(userA, csrfA, $"/Cases/{pubSlug}/Deduction/Evaluate",
                new { characterId = culpritId, motiveOptionId = rightMotiveId, evidenceIds = new[] { reqEvId }, revision = 99, hintCount = 0, hintCostUsed = 0 })).StatusCode);

            // Wrong deduction (select-all with irrelevant evidence) -> isCorrect false, no ticket, no secret.
            using (var wrongRes = await PostJsonAsync(userA, csrfA, $"/Cases/{pubSlug}/Deduction/Evaluate",
                new { characterId = innocentId, motiveOptionId = wrongMotiveId, evidenceIds = new[] { reqEvId, irrelEvId }, revision = 1, hintCount = 1, hintCostUsed = 5 }))
            {
                Assert.Equal(HttpStatusCode.OK, wrongRes.StatusCode);
                var body = await wrongRes.Content.ReadAsStringAsync();
                Assert.DoesNotContain("PRIVATE_EXPLANATION_ST10_SECRET_TEXT", body);
                var doc = JsonDocument.Parse(body).RootElement;
                Assert.False(doc.GetProperty("isCorrect").GetBoolean());
                Assert.Equal(JsonValueKind.Null, doc.GetProperty("ticket").ValueKind);
            }

            // Correct deduction (required + optional proof) -> mints valid ticket.
            string ticket;
            using (var okRes = await PostJsonAsync(userA, csrfA, $"/Cases/{pubSlug}/Deduction/Evaluate",
                new { characterId = culpritId, motiveOptionId = rightMotiveId, evidenceIds = new[] { reqEvId, optEvId }, revision = 1, hintCount = 0, hintCostUsed = 0 }))
            {
                Assert.Equal(HttpStatusCode.OK, okRes.StatusCode);
                var doc = JsonDocument.Parse(await okRes.Content.ReadAsStringAsync()).RootElement;
                Assert.True(doc.GetProperty("isCorrect").GetBoolean());
                Assert.Equal(100, doc.GetProperty("scores").GetProperty("totalScore").GetInt32());
                ticket = doc.GetProperty("ticket").GetString()!;
                Assert.False(string.IsNullOrWhiteSpace(ticket));
            }

            // Valid ticket unlocks Reconstruction chapters 1 & 2, Debrief, and private EndingMedia for User A.
            var encodedTicket = Uri.EscapeDataString(ticket);
            var recon1 = await userA.GetAsync($"/Cases/{pubSlug}/Reconstruction/1?ticket={encodedTicket}");
            Assert.Equal(HttpStatusCode.OK, recon1.StatusCode);
            Assert.Contains("PRIVATE_ENDING_CH1_ST10", await recon1.Content.ReadAsStringAsync());

            var recon2 = await userA.GetAsync($"/Cases/{pubSlug}/Reconstruction/2?ticket={encodedTicket}");
            Assert.Equal(HttpStatusCode.OK, recon2.StatusCode);
            Assert.Contains("PRIVATE_ENDING_CH2_ST10", await recon2.Content.ReadAsStringAsync());

            var debrief = await userA.GetAsync($"/Cases/{pubSlug}/Debrief?ticket={encodedTicket}");
            Assert.Equal(HttpStatusCode.OK, debrief.StatusCode);
            Assert.Contains("PRIVATE_EXPLANATION_ST10_SECRET_TEXT", await debrief.Content.ReadAsStringAsync());

            var endMedia = await userA.GetAsync($"/Cases/{pubSlug}/EndingMedia/{endingMediaId}?ticket={encodedTicket}");
            Assert.Equal(HttpStatusCode.OK, endMedia.StatusCode);
            Assert.Equal("image/png", endMedia.Content.Headers.ContentType?.MediaType);

            // Ticket minted for User A is strictly forbidden for User B!
            Assert.Equal(HttpStatusCode.Forbidden, (await userB.GetAsync($"/Cases/{pubSlug}/Debrief?ticket={encodedTicket}")).StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, (await userB.GetAsync($"/Cases/{pubSlug}/EndingMedia/{endingMediaId}?ticket={encodedTicket}")).StatusCode);

            // Q04: zero DB writes across all User gameplay & evaluation calls!
            Assert.Equal(before, await SnapshotCountsAsync(factory));

            // Admin Playtest works on Draft case end-to-end.
            var playtestDeductHtml = await admin.GetStringAsync($"/Admin/Cases/{draftId}/Playtest/Deduction");
            var csrfAdmin = ExtractCsrfMeta(playtestDeductHtml);
            using var ptRes = await PostJsonAsync(admin, csrfAdmin, $"/Admin/Cases/{draftId}/Playtest/Deduction/Evaluate",
                new { characterId = draftCulpritId, motiveOptionId = draftMotiveId, evidenceIds = new[] { draftEvId }, revision = 1, hintCount = 0, hintCostUsed = 0 });
            Assert.Equal(HttpStatusCode.OK, ptRes.StatusCode);
            var ptTicket = JsonDocument.Parse(await ptRes.Content.ReadAsStringAsync()).RootElement.GetProperty("ticket").GetString()!;
            var ptDebrief = await admin.GetAsync($"/Admin/Cases/{draftId}/Playtest/Debrief?ticket={Uri.EscapeDataString(ptTicket)}");
            Assert.Equal(HttpStatusCode.OK, ptDebrief.StatusCode);
            Assert.Contains("DRAFT_PRIVATE_EXPLANATION_ST10", await ptDebrief.Content.ReadAsStringAsync());

            // Admin publishes Draft -> revision updates -> User can now access newly published case!
            var validateHtml = await admin.GetStringAsync($"/Admin/Cases/{draftId}/Studio/validate");
            var formToken = ExtractFormToken(validateHtml);
            using var pubPost = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["__RequestVerificationToken"] = formToken,
                ["expectedRevision"] = "1"
            });
            using var publishedRes = await admin.PostAsync($"/Admin/Cases/{draftId}/Publish", pubPost);
            Assert.Equal(HttpStatusCode.Redirect, publishedRes.StatusCode);
            Assert.Equal(HttpStatusCode.OK, (await userA.GetAsync($"/Cases/{draftSlug}/Deduction")).StatusCode);
        }
        finally
        {
            await using var cleanupDb = new ApplicationDbContext(
                new DbContextOptionsBuilder<ApplicationDbContext>().UseNpgsql(connection).Options);
            if (createdCaseIds.Count > 0)
                await cleanupDb.Cases.Where(c => createdCaseIds.Contains(c.Id)).ExecuteDeleteAsync();
            if (createdCategoryIds.Count > 0)
                await cleanupDb.Categories.Where(c => createdCategoryIds.Contains(c.Id)).ExecuteDeleteAsync();
            await cleanupDb.Users.Where(u => u.Email == adminEmail || u.Email == userAEmail || u.Email == userBEmail).ExecuteDeleteAsync();
            if (Directory.Exists(tempMediaDir))
                Directory.Delete(tempMediaDir, recursive: true);
        }
    }

    private static string ExtractCsrfMeta(string html)
    {
        var match = Regex.Match(html, "name=\"ob-csrf-token\" content=\"([^\"]+)\"");
        Assert.True(match.Success);
        return WebUtility.HtmlDecode(match.Groups[1].Value);
    }

    private static string ExtractFormToken(string html)
    {
        var match = Regex.Match(html, "name=\"__RequestVerificationToken\"[^>]*value=\"([^\"]+)\"");
        Assert.True(match.Success);
        return WebUtility.HtmlDecode(match.Groups[1].Value);
    }

    private static Task<HttpResponseMessage> PostJsonAsync(HttpClient client, string csrf, string url, object payload)
    {
        var req = new HttpRequestMessage(HttpMethod.Post, url) { Content = JsonContent.Create(payload) };
        req.Headers.Add("RequestVerificationToken", csrf);
        return client.SendAsync(req);
    }

    private static async Task<(int Cases, int Evidence, int Solutions, int Endings)> SnapshotCountsAsync(Stage10Factory factory)
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        return (await db.Cases.CountAsync(), await db.Evidence.CountAsync(), await db.CaseSolutions.CountAsync(), await db.EndingChapters.CountAsync());
    }

    private static void WritePng(string root, Guid caseId, string name)
    {
        var dir = Path.Combine(root, caseId.ToString("N"));
        Directory.CreateDirectory(dir);
        File.WriteAllBytes(Path.Combine(dir, name), TestOnlySampleCaseFixture.CreateMinimalPng());
    }

    private static async Task SeedAccountsAsync(Stage10Factory factory, string adminEmail, string userA, string userB, string password)
    {
        await using var scope = factory.Services.CreateAsyncScope();
        await scope.ServiceProvider.GetRequiredService<IdentityRoleSeeder>().EnsureRolesAsync();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        foreach (var (email, role) in new[] { (adminEmail, AppRoles.Admin), (userA, AppRoles.User), (userB, AppRoles.User) })
        {
            if (await users.FindByEmailAsync(email) is null)
            {
                var u = new ApplicationUser { UserName = email, Email = email };
                Assert.True((await users.CreateAsync(u, password)).Succeeded);
                Assert.True((await users.AddToRoleAsync(u, role)).Succeeded);
            }
        }
    }

    private static async Task SignInAsync(HttpClient client, string path, string email, string password)
    {
        var html = await client.GetStringAsync(path);
        using var content = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["__RequestVerificationToken"] = ExtractFormToken(html),
            ["Email"] = email,
            ["Password"] = password
        });
        using var response = await client.PostAsync(path, content);
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
    }

    private static HttpClient NewClient(Stage10Factory factory) =>
        factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false, HandleCookies = true });

    private static void AssertRedirect(HttpResponseMessage response, string expectedPrefix)
    {
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.StartsWith(expectedPrefix, response.Headers.Location?.AbsolutePath ?? "", StringComparison.OrdinalIgnoreCase);
    }

    private static string GetScratchConnection()
    {
        var conn = Environment.GetEnvironmentVariable("OBSCURA_STAGE10_TEST_CONNECTION");
        if (string.IsNullOrWhiteSpace(conn)) throw new InvalidOperationException("Set OBSCURA_STAGE10_TEST_CONNECTION.");
        var csb = new NpgsqlConnectionStringBuilder(conn);
        if (csb.Host is not ("localhost" or "127.0.0.1" or "::1")
            || string.IsNullOrWhiteSpace(csb.Database)
            || !Regex.IsMatch(csb.Database, "^obscura_test_stage(0[246789]|10)_", RegexOptions.CultureInvariant))
        {
            throw new InvalidOperationException("Use a local scratch test database name starting with obscura_test_stage10_ (or 02/04/06/07/08/09).");
        }
        return csb.ConnectionString;
    }

    private sealed class Stage10Factory(string connectionString, string mediaRoot) : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Development");
            builder.ConfigureAppConfiguration((_, config) => config.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:Obscura"] = connectionString,
                ["ObscuraMedia:RootPath"] = mediaRoot
            }));
        }
    }

    private sealed class Stage10PostgresFactAttribute : FactAttribute
    {
        public Stage10PostgresFactAttribute()
        {
            if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("OBSCURA_STAGE10_TEST_CONNECTION")))
            {
                Skip = "Set OBSCURA_STAGE10_TEST_CONNECTION to a local scratch PostgreSQL database to run Stage 10 PG integration tests.";
            }
        }
    }
}
