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
using Obscura.Web.Services.Cases;
using Xunit;

namespace Obscura.Tests;

public sealed class PostgreSqlAdvancedInvestigationTests
{
    [Stage09PostgresFact]
    public async Task Stage09EndpointsEnforceGatesAnswersNoLeakCrossCaseRejectionAndReadOnlyDb()
    {
        var connection = GetScratchConnection();
        var tempMediaDir = Path.Combine(Path.GetTempPath(), "obscura-stage09-tests-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempMediaDir);

        var key = Guid.NewGuid().ToString("N")[..8];
        var adminEmail = $"admin-st09-{key}@example.invalid";
        var userEmail = $"player-st09-{key}@example.invalid";
        var password = $"Local!9a{Guid.NewGuid():N}";

        var createdCaseIds = new List<Guid>();
        var createdCategoryIds = new List<Guid>();

        try
        {
            using var factory = new AdvancedFactory(connection, tempMediaDir);
            await SeedAccountsAsync(factory, adminEmail, userEmail, password);

            string pubSlug, draftSlug;
            Guid evAId, evBId, detailId, qOpenId, qGatedId, foreignEvId, foreignQId;
            Guid pChoiceId, pChoiceRightOptId, pChoiceWrongOptId, pTextId, pNumberId, pOrderId;
            Guid ord1Id, ord2Id, hint1Id, hint2Id;

            await using (var scope = factory.Services.CreateAsyncScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                var now = DateTimeOffset.UtcNow;

                var cat = new Category { Slug = $"st09-cat-{key}", NameEn = "Archive", NameAr = "الأرشيف" };
                createdCategoryIds.Add(cat.Id);

                var pub = new CaseFile
                {
                    Code = $"ST09-P-{key.ToUpperInvariant()}",
                    Slug = $"st09-pub-{key}",
                    CategoryId = cat.Id,
                    Difficulty = CaseDifficulty.Medium,
                    Status = CaseStatus.Draft,
                    TitleEn = "Altered Ledger",
                    TitleAr = "دفتر الجرد",
                    SummaryEn = "Check the records.",
                    SummaryAr = "افحص السجلات.",
                    BriefingEn = "Cross-check statements.",
                    BriefingAr = "راجع الإفادات.",
                    Revision = 1,
                    CreatedAt = now,
                    UpdatedAt = now,
                    PublishedAt = now
                };
                pubSlug = pub.Slug;
                createdCaseIds.Add(pub.Id);

                var draft = new CaseFile
                {
                    Code = $"ST09-D-{key.ToUpperInvariant()}",
                    Slug = $"st09-draft-{key}",
                    CategoryId = cat.Id,
                    Difficulty = CaseDifficulty.Easy,
                    Status = CaseStatus.Draft,
                    TitleEn = "DRAFT_ST09",
                    TitleAr = "مسودة",
                    Revision = 1,
                    CreatedAt = now,
                    UpdatedAt = now
                };
                draftSlug = draft.Slug;
                createdCaseIds.Add(draft.Id);

                db.AddRange(cat, pub, draft);
                await db.SaveChangesAsync();

                var portrait = TestOnlySampleCaseFixture.CreateMediaRecord(pub.Id, MediaRole.Portrait, MediaAccess.PublicCase, "p.png");
                var evImg = TestOnlySampleCaseFixture.CreateMediaRecord(pub.Id, MediaRole.Evidence, MediaAccess.PublicCase, "e.png");
                WritePng(tempMediaDir, pub.Id, portrait.StorageName);
                WritePng(tempMediaDir, pub.Id, evImg.StorageName);

                var ch = new Character
                {
                    CaseId = pub.Id, Key = "sara", Order = 0,
                    NameEn = "Sara", NameAr = "سارة", RoleEn = "Archivist", RoleAr = "أمينة",
                    PortraitMediaId = portrait.Id
                };
                var foreignCh = new Character
                {
                    CaseId = draft.Id, Key = "foreign-char", Order = 0,
                    NameEn = "Foreign", NameAr = "أجنبي", RoleEn = "Other", RoleAr = "آخر"
                };

                var evA = new Evidence { CaseId = pub.Id, Key = "roster", Order = 0, Kind = EvidenceKind.Document, NameEn = "Roster", NameAr = "الجدول", StartsAvailable = true };
                var evB = new Evidence { CaseId = pub.Id, Key = "log", Order = 1, Kind = EvidenceKind.Record, NameEn = "Log", NameAr = "السجل", StartsAvailable = false };
                var foreignEv = new Evidence { CaseId = draft.Id, Key = "foreign-ev", Order = 0, Kind = EvidenceKind.Document, NameEn = "Foreign", NameAr = "أجنبي" };
                var page = new EvidencePage { CaseId = pub.Id, EvidenceId = evB.Id, Order = 0, Role = EvidencePageRole.Front, MediaId = evImg.Id };
                var det = new EvidenceDetail { CaseId = pub.Id, EvidenceId = evB.Id, EvidencePageId = page.Id, Key = "time", X = 0.5m, Y = 0.5m, LabelEn = "Time", LabelAr = "الوقت", DescriptionEn = "20:15", DescriptionAr = "20:15" };

                var cgHasB = new ConditionGroup { CaseId = pub.Id, Key = "has-log", Mode = ConditionMode.All };
                var qOpen = new InterviewQuestion { CaseId = pub.Id, CharacterId = ch.Id, Key = "q-open", Order = 0, QuestionEn = "When?", QuestionAr = "متى؟" };
                var qGated = new InterviewQuestion { CaseId = pub.Id, CharacterId = ch.Id, Key = "q-gated", Order = 1, QuestionEn = "Why 20:15?", QuestionAr = "لماذا؟", ConditionGroupId = cgHasB.Id };
                var foreignQ = new InterviewQuestion { CaseId = draft.Id, CharacterId = foreignCh.Id, Key = "q-foreign", Order = 0, QuestionEn = "Foreign?", QuestionAr = "أجنبي؟" };

                var (c1, c2) = CaseAuthoringRules.CanonicalEvidencePair(evA.Id, evB.Id);
                var cmp = new ComparisonRule { CaseId = pub.Id, FirstEvidenceId = c1, SecondEvidenceId = c2, ResultEn = "SECRET_CMP_RESULT_ST09", ResultAr = "نتيجة_مقارنة" };
                var contra = new ContradictionRule { CaseId = pub.Id, InterviewQuestionId = qOpen.Id, EvidenceId = evB.Id, EvidenceDetailId = det.Id, ExplanationEn = "SECRET_CONTRA_ST09", ExplanationAr = "تناقض_سري" };

                var pChoice = new Puzzle { CaseId = pub.Id, Key = "p-choice", Order = 0, Kind = PuzzleKind.Choice, PromptEn = "Pick", PromptAr = "اختر", SuccessEn = "OK_CHOICE", SuccessAr = "صح" };
                var optWrong = new PuzzleOption { CaseId = pub.Id, PuzzleId = pChoice.Id, Key = "o1", Order = 0, TextEn = "Wrong", TextAr = "خطأ" };
                var optRight = new PuzzleOption { CaseId = pub.Id, PuzzleId = pChoice.Id, Key = "o2", Order = 1, TextEn = "Right", TextAr = "صح" };

                var pText = new Puzzle { CaseId = pub.Id, Key = "p-text", Order = 1, Kind = PuzzleKind.Text, PromptEn = "Word", PromptAr = "كلمة", SuccessEn = "OK_TEXT", SuccessAr = "صح" };
                var pNumber = new Puzzle { CaseId = pub.Id, Key = "p-num", Order = 2, Kind = PuzzleKind.Number, PromptEn = "Num", PromptAr = "رقم", SuccessEn = "OK_NUM", SuccessAr = "صح" };
                var pOrder = new Puzzle { CaseId = pub.Id, Key = "p-ord", Order = 3, Kind = PuzzleKind.Order, PromptEn = "Order", PromptAr = "رتب", SuccessEn = "OK_ORD", SuccessAr = "صح" };
                var ord1 = new PuzzleOption { CaseId = pub.Id, PuzzleId = pOrder.Id, Key = "s1", Order = 0, TextEn = "Second", TextAr = "ثاني" };
                var ord2 = new PuzzleOption { CaseId = pub.Id, PuzzleId = pOrder.Id, Key = "s2", Order = 1, TextEn = "First", TextAr = "أول" };

                var h1 = new Hint { CaseId = pub.Id, Order = 0, Cost = 5, TextEn = "SECRET_HINT_1_ST09", TextAr = "تلميح_1" };
                var h2 = new Hint { CaseId = pub.Id, Order = 1, Cost = 10, TextEn = "SECRET_HINT_2_ST09", TextAr = "تلميح_2" };

                evAId = evA.Id; evBId = evB.Id; detailId = det.Id;
                qOpenId = qOpen.Id; qGatedId = qGated.Id;
                foreignEvId = foreignEv.Id; foreignQId = foreignQ.Id;
                pChoiceId = pChoice.Id; pChoiceRightOptId = optRight.Id; pChoiceWrongOptId = optWrong.Id;
                pTextId = pText.Id; pNumberId = pNumber.Id; pOrderId = pOrder.Id;
                ord1Id = ord1.Id; ord2Id = ord2.Id;
                hint1Id = h1.Id; hint2Id = h2.Id;

                db.AddRange(portrait, evImg, ch, foreignCh, evA, evB, foreignEv, page, det, cgHasB,
                    new CaseCondition { CaseId = pub.Id, ConditionGroupId = cgHasB.Id, Order = 0, Kind = ConditionKind.DiscoveredEvidence, EvidenceId = evB.Id },
                    qOpen, qGated, foreignQ,
                    new InterviewAnswer { CaseId = pub.Id, InterviewQuestionId = qOpen.Id, AnswerEn = "SECRET_ANSWER_OPEN_ST09", AnswerAr = "إجابة_١" },
                    new InterviewAnswer { CaseId = pub.Id, InterviewQuestionId = qGated.Id, AnswerEn = "SECRET_ANSWER_GATED_ST09", AnswerAr = "إجابة_٢" },
                    cmp, contra,
                    pChoice, optWrong, optRight, new PuzzleAnswer { CaseId = pub.Id, PuzzleId = pChoice.Id, Order = 0, PuzzleOptionId = optRight.Id },
                    pText, new PuzzleAnswer { CaseId = pub.Id, PuzzleId = pText.Id, Order = 0, TextEn = "SECRET_WORD_ST09", TextAr = "إدارة" },
                    pNumber, new PuzzleAnswer { CaseId = pub.Id, PuzzleId = pNumber.Id, Order = 0, Number = 402m },
                    pOrder, ord1, ord2,
                    new PuzzleAnswer { CaseId = pub.Id, PuzzleId = pOrder.Id, Order = 0, PuzzleOptionId = ord2.Id },
                    new PuzzleAnswer { CaseId = pub.Id, PuzzleId = pOrder.Id, Order = 1, PuzzleOptionId = ord1.Id },
                    h1, h2,
                    new CaseSolution { CaseId = pub.Id, ExplanationEn = "PRIVATE_SOLUTION_ST09", ExplanationAr = "حل" });
                await db.SaveChangesAsync();

                pub.Status = CaseStatus.Published;
                await db.SaveChangesAsync();
            }

            using var guest = NewClient(factory);
            using var player = NewClient(factory);
            using var admin = NewClient(factory);

            AssertRedirect(await guest.GetAsync($"/Cases/{pubSlug}/Interrogation"), "/Login");
            await SignInAsync(admin, "/Admin/Login", adminEmail, password);
            AssertRedirect(await admin.GetAsync($"/Cases/{pubSlug}/Puzzles"), "/AccessDenied");

            await SignInAsync(player, "/Login", userEmail, password);
            var before = await SnapshotCountsAsync(factory);

            // GET pages succeed with zero private answer/solution/rule leakage.
            string csrf = "";
            foreach (var route in new[] { "Suspects", "Interrogation", "Timeline", "Compare", "Contradictions", "Puzzles", "Notebook", "Hints", "Theories", "Objectives" })
            {
                using var res = await player.GetAsync($"/Cases/{pubSlug}/{route}");
                Assert.Equal(HttpStatusCode.OK, res.StatusCode);
                var html = await res.Content.ReadAsStringAsync();
                Assert.DoesNotContain("SECRET_ANSWER_OPEN_ST09", html);
                Assert.DoesNotContain("SECRET_ANSWER_GATED_ST09", html);
                Assert.DoesNotContain("SECRET_CMP_RESULT_ST09", html);
                Assert.DoesNotContain("SECRET_CONTRA_ST09", html);
                Assert.DoesNotContain("SECRET_WORD_ST09", html);
                Assert.DoesNotContain("SECRET_HINT_1_ST09", html);
                Assert.DoesNotContain("PRIVATE_SOLUTION_ST09", html);
                if (csrf.Length == 0)
                {
                    var match = Regex.Match(html, "name=\"ob-csrf-token\" content=\"([^\"]+)\"");
                    Assert.True(match.Success);
                    csrf = WebUtility.HtmlDecode(match.Groups[1].Value);
                }
            }

            // Draft case blocked with 404.
            Assert.Equal(HttpStatusCode.NotFound, (await player.GetAsync($"/Cases/{draftSlug}/Suspects")).StatusCode);

            // Gated question blocked (409) before clue discovered, succeeds after clue reported.
            using (var locked = await PostJsonAsync(player, csrf, $"/Cases/{pubSlug}/Interrogation/Ask", new { questionId = qGatedId, revision = 1 }))
                Assert.Equal(HttpStatusCode.Conflict, locked.StatusCode);

            using (var unlocked = await PostJsonAsync(player, csrf, $"/Cases/{pubSlug}/Interrogation/Ask",
                new { questionId = qGatedId, revision = 1, progress = new { discoveredEvidenceIds = new[] { evBId } } }))
            {
                Assert.Equal(HttpStatusCode.OK, unlocked.StatusCode);
                Assert.Contains("SECRET_ANSWER_GATED_ST09", await unlocked.Content.ReadAsStringAsync());
            }

            // Cross-case IDs rejected on Ask, Compare, Contradictions.
            using (var badQ = await PostJsonAsync(player, csrf, $"/Cases/{pubSlug}/Interrogation/Ask", new { questionId = foreignQId, revision = 1 }))
                Assert.Equal(HttpStatusCode.BadRequest, badQ.StatusCode);
            using (var selfCmp = await PostJsonAsync(player, csrf, $"/Cases/{pubSlug}/Compare/Check", new { firstEvidenceId = evAId, secondEvidenceId = evAId, revision = 1 }))
                Assert.Equal(HttpStatusCode.BadRequest, selfCmp.StatusCode);
            using (var foreignCmp = await PostJsonAsync(player, csrf, $"/Cases/{pubSlug}/Compare/Check", new { firstEvidenceId = evAId, secondEvidenceId = foreignEvId, revision = 1 }))
                Assert.Equal(HttpStatusCode.BadRequest, foreignCmp.StatusCode);

            using (var lockedCmp = await PostJsonAsync(player, csrf, $"/Cases/{pubSlug}/Compare/Check", new { firstEvidenceId = evAId, secondEvidenceId = evBId, revision = 1 }))
                Assert.Equal(HttpStatusCode.Conflict, lockedCmp.StatusCode);

            // The roster starts available, while the log must be discovered.
            var discoveries = new { discoveredEvidenceIds = new[] { evBId } };
            using (var okCmp = await PostJsonAsync(player, csrf, $"/Cases/{pubSlug}/Compare/Check", new { firstEvidenceId = evBId, secondEvidenceId = evAId, revision = 1, progress = discoveries }))
            {
                Assert.Equal(HttpStatusCode.OK, okCmp.StatusCode);
                var doc = JsonDocument.Parse(await okCmp.Content.ReadAsStringAsync());
                Assert.True(doc.RootElement.GetProperty("matched").GetBoolean());
            }

            var contradictionUrl = $"/Cases/{pubSlug}/Contradictions/Check";
            using (var unanswered = await PostJsonAsync(player, csrf, contradictionUrl, new { interviewQuestionId = qOpenId, evidenceId = evBId, revision = 1, progress = discoveries }))
                Assert.Equal(HttpStatusCode.Conflict, unanswered.StatusCode);

            var testimony = new { discoveries.discoveredEvidenceIds, answeredQuestionIds = new[] { qOpenId } };
            using (var uninspected = await PostJsonAsync(player, csrf, contradictionUrl, new { interviewQuestionId = qOpenId, evidenceId = evBId, evidenceDetailId = detailId, revision = 1, progress = testimony }))
                Assert.Equal(HttpStatusCode.Conflict, uninspected.StatusCode);

            // The rule requires the inspected detail to be selected.
            using (var missContra = await PostJsonAsync(player, csrf, contradictionUrl, new { interviewQuestionId = qOpenId, evidenceId = evBId, revision = 1, progress = testimony }))
            {
                Assert.Equal(HttpStatusCode.OK, missContra.StatusCode);
                Assert.False(JsonDocument.Parse(await missContra.Content.ReadAsStringAsync()).RootElement.GetProperty("matched").GetBoolean());
            }
            var inspected = new { testimony.discoveredEvidenceIds, testimony.answeredQuestionIds, inspectedDetailIds = new[] { detailId } };
            using (var hitContra = await PostJsonAsync(player, csrf, contradictionUrl, new { interviewQuestionId = qOpenId, evidenceId = evBId, evidenceDetailId = detailId, revision = 1, progress = inspected }))
            {
                Assert.Equal(HttpStatusCode.OK, hitContra.StatusCode);
                Assert.True(JsonDocument.Parse(await hitContra.Content.ReadAsStringAsync()).RootElement.GetProperty("matched").GetBoolean());
            }

            // Puzzles: wrong then right for Choice, Text, Number, Order.
            using (var badChoice = await PostJsonAsync(player, csrf, $"/Cases/{pubSlug}/Puzzles/Check", new { puzzleId = pChoiceId, revision = 1, selectedOptionId = pChoiceWrongOptId }))
                Assert.False(JsonDocument.Parse(await badChoice.Content.ReadAsStringAsync()).RootElement.GetProperty("solved").GetBoolean());
            using (var okChoice = await PostJsonAsync(player, csrf, $"/Cases/{pubSlug}/Puzzles/Check", new { puzzleId = pChoiceId, revision = 1, selectedOptionId = pChoiceRightOptId }))
                Assert.True(JsonDocument.Parse(await okChoice.Content.ReadAsStringAsync()).RootElement.GetProperty("solved").GetBoolean());
            using (var okText = await PostJsonAsync(player, csrf, $"/Cases/{pubSlug}/Puzzles/Check", new { puzzleId = pTextId, revision = 1, textAnswer = "اداره" }))
                Assert.True(JsonDocument.Parse(await okText.Content.ReadAsStringAsync()).RootElement.GetProperty("solved").GetBoolean());
            using (var okNum = await PostJsonAsync(player, csrf, $"/Cases/{pubSlug}/Puzzles/Check", new { puzzleId = pNumberId, revision = 1, numberAnswer = "٤٠٢" }))
                Assert.True(JsonDocument.Parse(await okNum.Content.ReadAsStringAsync()).RootElement.GetProperty("solved").GetBoolean());
            using (var okOrd = await PostJsonAsync(player, csrf, $"/Cases/{pubSlug}/Puzzles/Check", new { puzzleId = pOrderId, revision = 1, orderedOptionIds = new[] { ord2Id, ord1Id } }))
                Assert.True(JsonDocument.Parse(await okOrd.Content.ReadAsStringAsync()).RootElement.GetProperty("solved").GetBoolean());

            // Hints: out-of-order hint 2 blocked (409), hint 1 succeeds, then hint 2 succeeds.
            using (var skipHint = await PostJsonAsync(player, csrf, $"/Cases/{pubSlug}/Hints/Reveal", new { hintId = hint2Id, revision = 1 }))
                Assert.Equal(HttpStatusCode.Conflict, skipHint.StatusCode);
            using (var okHint1 = await PostJsonAsync(player, csrf, $"/Cases/{pubSlug}/Hints/Reveal", new { hintId = hint1Id, revision = 1 }))
                Assert.Equal(HttpStatusCode.OK, okHint1.StatusCode);
            using (var okHint2 = await PostJsonAsync(player, csrf, $"/Cases/{pubSlug}/Hints/Reveal", new { hintId = hint2Id, revision = 1, progress = new { revealedHintIds = new[] { hint1Id } } }))
                Assert.Equal(HttpStatusCode.OK, okHint2.StatusCode);

            // Q04: zero DB gameplay writes across all GET + POST calls.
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

    private static Task<HttpResponseMessage> PostJsonAsync(HttpClient client, string csrf, string url, object payload)
    {
        var req = new HttpRequestMessage(HttpMethod.Post, url) { Content = JsonContent.Create(payload) };
        req.Headers.Add("RequestVerificationToken", csrf);
        return client.SendAsync(req);
    }

    private static async Task<(int Cases, int Questions, int Puzzles, int Hints)> SnapshotCountsAsync(AdvancedFactory factory)
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        return (await db.Cases.CountAsync(), await db.InterviewQuestions.CountAsync(), await db.Puzzles.CountAsync(), await db.Hints.CountAsync());
    }

    private static void WritePng(string root, Guid caseId, string name)
    {
        var dir = Path.Combine(root, caseId.ToString("N"));
        Directory.CreateDirectory(dir);
        File.WriteAllBytes(Path.Combine(dir, name), TestOnlySampleCaseFixture.CreateMinimalPng());
    }

    private static async Task SeedAccountsAsync(AdvancedFactory factory, string adminEmail, string userEmail, string password)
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

    private static HttpClient NewClient(AdvancedFactory factory) =>
        factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false, HandleCookies = true });

    private static void AssertRedirect(HttpResponseMessage response, string expectedPrefix)
    {
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.StartsWith(expectedPrefix, response.Headers.Location?.AbsolutePath ?? "", StringComparison.OrdinalIgnoreCase);
    }

    private static string GetScratchConnection()
    {
        var conn = Environment.GetEnvironmentVariable("OBSCURA_STAGE09_TEST_CONNECTION");
        if (string.IsNullOrWhiteSpace(conn)) throw new InvalidOperationException("Set OBSCURA_STAGE09_TEST_CONNECTION.");
        var csb = new NpgsqlConnectionStringBuilder(conn);
        if (csb.Host is not ("localhost" or "127.0.0.1" or "::1")
            || string.IsNullOrWhiteSpace(csb.Database)
            || !Regex.IsMatch(csb.Database, "^obscura_test_stage0[246789]_", RegexOptions.CultureInvariant))
        {
            throw new InvalidOperationException("Use a local scratch test database name starting with obscura_test_stage09_ (or 02/04/06/07/08).");
        }
        return csb.ConnectionString;
    }

    private sealed class AdvancedFactory(string connectionString, string mediaRoot) : WebApplicationFactory<Program>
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

    private sealed class Stage09PostgresFactAttribute : FactAttribute
    {
        public Stage09PostgresFactAttribute()
        {
            if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("OBSCURA_STAGE09_TEST_CONNECTION")))
            {
                Skip = "Set OBSCURA_STAGE09_TEST_CONNECTION to a local scratch PostgreSQL database to run Stage 09 PG integration tests.";
            }
        }
    }
}
