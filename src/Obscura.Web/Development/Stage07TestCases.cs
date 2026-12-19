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
        Text Category, Text Title, Text Summary, Text Chapter, string? SceneImage,
        string StagePrefix = "st07-test-", bool EngineCase = false, bool AdvancedCase = false,
        bool ResultsCase = false, bool KeepDraft = false)
    {
        public string Slug => StagePrefix + Key;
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

    private static readonly TestCase EngineFixture =
        new(new Guid("08000000-0000-4000-8000-000000000001"), new Guid("08000000-0000-4000-8000-000000000101"),
            "transfer", CaseDifficulty.Easy,
            new("Archive Investigation (test)", "تحقيق الأرشيف (اختبار)"),
            new("The Missing Transfer", "عملية النقل المفقودة"),
            new("Find the transfer log and inspect the annex.", "ابحث عن سجل النقل وافحص الملحق."),
            new("A folder was left on the archive desk after the evening shift.", "تُرك ملف على مكتب الأرشيف بعد انتهاء الوردية."),
            "museum-archive.png", StagePrefix: "st08-test-", EngineCase: true);

    private static readonly TestCase AdvancedFixture =
        new(new Guid("09000000-0000-4000-8000-000000000001"), new Guid("09000000-0000-4000-8000-000000000101"),
            "ledger", CaseDifficulty.Medium,
            new("Advanced Investigation (test)", "التحقيق المتقدم (اختبار)"),
            new("The Altered Ledger", "دفتر الجرد المعدّل"),
            new("Cross-check statements, compare records, expose a contradiction, and solve analytical puzzles.",
                "قارن السجلات وراجع الإفادات واكشف التناقض وحلّ الألغاز التحليلية."),
            new("An evening sign-off sheet clashes with a late transfer entry in the annex.",
                "تعارضت ورقة تسليم الوردية المسائية مع قيد نقل متأخر في الملحق."),
            "museum-archive.png", StagePrefix: "st09-test-", EngineCase: true, AdvancedCase: true);

    private static readonly TestCase[] Stage10Fixtures =
    [
        new(new Guid("10000000-0000-4000-8000-000000000001"), new Guid("10000000-0000-4000-8000-000000000101"),
            "verdict", CaseDifficulty.Medium,
            new("End-to-End Verdict (test)", "الحكم الختامي (اختبار)"),
            new("The Sealed Verdict", "الحكم المختوم"),
            new("Complete the full investigation, submit a verified deduction, and unlock the two-chapter reconstruction.",
                "أكمل التحقيق وقدّم استنتاجًا موثّقًا لفتح إعادة البناء المكوّنة من فصلين والتقرير الختامي."),
            new("An evening transfer log and shift roster point to an unauthorized late entry.",
                "يشير سجل النقل وجدول الوردية إلى دخول غير مصرّح به في وقت متأخر."),
            "museum-archive.png", StagePrefix: "st10-test-", EngineCase: true, AdvancedCase: true, ResultsCase: true),
        new(new Guid("10000000-0000-4000-8000-000000000002"), new Guid("10000000-0000-4000-8000-000000000102"),
            "draft", CaseDifficulty.Easy,
            new("Playtest Draft (test)", "مسودة التجربة (اختبار)"),
            new("Draft Annex Audit", "مسودة جرد الملحق"),
            new("A complete valid draft ready for Admin Playtest, validation review, and publishing.",
                "مسودة مكتملة جاهزة لتجربة المشرف ومراجعة التحقق والنشر."),
            new("The evening archive audit awaits admin playtest before publication.",
                "ينتظر جرد الأرشيف المسائي تجربة المشرف قبل النشر."),
            "museum-archive.png", StagePrefix: "st10-test-", EngineCase: true, AdvancedCase: true, ResultsCase: true, KeepDraft: true)
    ];

    public static async Task<int> RunAsync(WebApplication app, bool remove, string stage)
    {
        if (!app.Environment.IsDevelopment())
        {
            Console.Error.WriteLine($"Stage {stage} test cases require the local Development profile.");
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
            TestCase[] cases = stage switch
            {
                "10" => Stage10Fixtures,
                "09" => [AdvancedFixture],
                "08" => [EngineFixture],
                _ => Cases
            };

            if (remove)
            {
                await fixture.RemoveAsync(cases);
                Console.WriteLine($"Stage {stage} test cases removed.");
            }
            else
            {
                var added = await fixture.PrepareAsync(cases);
                Console.WriteLine($"Stage {stage} test cases ready. Added {added}; any existing test cases were kept.");
            }
            return 0;
        }
        catch (PostgresException exception)
        {
            Console.Error.WriteLine($"The local database could not prepare the Stage {stage} test cases (PostgreSQL {exception.SqlState}).");
            return 1;
        }
        catch (DbUpdateException exception) when (exception.InnerException is PostgresException databaseError)
        {
            var constraint = databaseError.ConstraintName ?? "unspecified";
            Console.Error.WriteLine($"The local database rejected the Stage {stage} test data (PostgreSQL {databaseError.SqlState}, constraint {constraint}).");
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
                Console.Error.WriteLine($"Check the local connection and schema from Stage 04, then try the Stage {stage} launcher again.");
            }
            return 1;
        }
    }

    private async Task<int> PrepareAsync(IReadOnlyList<TestCase> cases)
    {
        var added = 0;
        var newMedia = new List<CaseMedia>();
        await using var transaction = await db.Database.BeginTransactionAsync();
        await db.Database.ExecuteSqlRawAsync(FixtureLock);
        try
        {
            foreach (var fixture in cases)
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
            LocationId = location.Id, StartsAvailable = !fixture.EngineCase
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

        var frontPage = new EvidencePage
        {
            CaseId = entry.Id, EvidenceId = evidence.Id, Order = 0, Role = EvidencePageRole.Front,
            MediaId = evidenceImage.Id, SupportedTools = fixture.EngineCase
                ? EvidenceTools.Magnifier | EvidenceTools.Flashlight | EvidenceTools.Ultraviolet | EvidenceTools.Scanner
                : EvidenceTools.Scanner,
            TranscriptionEn = "Transfer Log. Time: " + TransferTime,
            TranscriptionAr = "سجل النقل. الوقت: " + TransferTime
        };

        db.AddRange(location, evidence, character, motive, group, solution, frontPage,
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
        if (fixture.EngineCase)
        {
            var timeDetail = await AddInvestigationDataAsync(entry, location, evidence, frontPage, panorama, newMedia);
            if (fixture.AdvancedCase)
            {
                var dutyRoster = await AddAdvancedInvestigationDataAsync(entry, location, evidence, timeDetail, character, group, newMedia);
                if (fixture.ResultsCase)
                {
                    var solved = new ConditionGroup { CaseId = entry.Id, Key = "verified-verdict", Mode = ConditionMode.All };
                    // Add optional accepted supporting evidence (duty-roster) while leaving cabinet-photo irrelevant,
                    // plus a second ordered ending chapter with private Solution media for multi-chapter reconstruction.
                    var closingImageTwo = await AddMediaAsync(entry.Id, MediaRole.Ending, "test-archive-closed.png",
                        new Text("Closed archive file stamped ARCHIVED", "ملف الأرشيف المغلق يحمل ختم التوثيق"), newMedia);
                    db.AddRange(
                        solved,
                        new CaseCondition { CaseId = entry.Id, ConditionGroupId = solved.Id, Order = 0, Kind = ConditionKind.CorrectDeduction },
                        new Objective
                        {
                            CaseId = entry.Id, Key = "verify-verdict", Order = 4, ConditionGroupId = solved.Id,
                            LabelEn = "Verify the final deduction", LabelAr = "تحقّق من الاستنتاج النهائي", IsRequired = false
                        },
                        new SolutionEvidence
                        {
                            CaseId = entry.Id, CaseSolutionId = solution.Id, EvidenceId = dutyRoster.Id,
                            IsRequired = false, Weight = 1
                        },
                        new EndingChapter
                        {
                            CaseId = entry.Id, Order = 1, MediaId = closingImageTwo.Id,
                            TitleEn = "Case Closed and Archived", TitleAr = "إغلاق القضية وتوثيقها",
                            CaptionEn = "The reviewed file has been archived.", CaptionAr = "تم توثيق الملف بعد مراجعته.",
                            BodyEn = "Sara's late entry into locker 402 is formally logged and the catalog audit resumes cleanly.",
                            BodyAr = "تم توثيق دخول سارة المتأخر إلى الخزانة 402 رسميًا واستؤنف جرد الفهرس بسلاسة."
                        });
                }
            }
        }
        await db.SaveChangesAsync();

        var report = await validator.ValidateForPublishAsync(entry.Id);
        if (!report.IsValid)
        {
            throw new InvalidOperationException($"Test case {entry.Code} failed validation: {string.Join(", ", report.Issues)}");
        }

        if (!fixture.KeepDraft)
        {
            entry.Status = CaseStatus.Published;
            entry.PublishedAt = entry.UpdatedAt = DateTimeOffset.UtcNow;
            entry.Revision++;
            await db.SaveChangesAsync();
        }
    }

    private async Task<EvidenceDetail> AddInvestigationDataAsync(CaseFile entry, Location office, Evidence log, EvidencePage front,
        CaseMedia panorama, List<CaseMedia> newMedia)
    {
        var id = entry.Id;
        var map = await AddMediaAsync(id, MediaRole.Map, "investigation-map.png",
            new Text("Records office on the left, annex on the right.", "مكتب السجلات على اليسار والملحق على اليمين."), newMedia);
        var cabinetPhoto = await AddMediaAsync(id, MediaRole.Evidence, "museum-archive.png",
            new Text("An empty cabinet under a brass lamp.", "خزانة فارغة تحت مصباح نحاسي."), newMedia);
        var uvImage = await AddMediaAsync(id, MediaRole.Detail, "transfer-time-detail.png",
            new Text("Transfer time 20:15.", "وقت النقل 20:15."), newMedia);
        uvImage.Access = MediaAccess.LockedDetail;
        entry.MapMediaId = map.Id;
        office.MapX = 0.25m;
        office.MapY = 0.5m;

        var annex = new Location
        {
            CaseId = id, Key = "annex", Order = 1, PanoramaMediaId = panorama.Id, MapX = 0.75m, MapY = 0.5m,
            TitleEn = "Archive Annex", TitleAr = "ملحق الأرشيف",
            DescriptionEn = "An inventory cabinet in an adjoining room.", DescriptionAr = "خزانة للجرد في غرفة مجاورة."
        };
        var drawer = new SceneHotspot
        {
            CaseId = id, LocationId = office.Id, Key = "transfer-folder", X = 0.72m, Y = 0.74m, EvidenceId = log.Id,
            LabelEn = "Transfer folder", LabelAr = "ملف النقل",
            ObservationEn = "The transfer log inside the folder points to the annex.", ObservationAr = "يشير سجل النقل داخل الملف إلى الملحق."
        };
        var photo = new Evidence
        {
            CaseId = id, LocationId = annex.Id, Key = "cabinet-photo", Order = 1, Kind = EvidenceKind.Photograph,
            NameEn = "Cabinet photograph", NameAr = "صورة الخزانة",
            DescriptionEn = "A photograph of the empty cabinet.", DescriptionAr = "صورة للخزانة الفارغة."
        };
        var timeDetail = new EvidenceDetail
        {
            CaseId = id, EvidenceId = log.Id, EvidencePageId = front.Id, Key = "time-entry",
            X = 0.24m, Y = 0.55m, CropX = 0.16m, CropY = 0.50m, CropWidth = 0.28m, CropHeight = 0.12m,
            RequiredTool = EvidenceTools.Magnifier,
            LabelEn = "Written time", LabelAr = "الوقت المكتوب",
            DescriptionEn = "The log records the transfer at 20:15.", DescriptionAr = "يسجل الدفتر النقل في الساعة 20:15."
        };
        db.AddRange(annex, drawer, photo, timeDetail,
            new SceneHotspot
            {
                CaseId = id, LocationId = annex.Id, Key = "cabinet", X = 0.30m, Y = 0.59m, EvidenceId = photo.Id,
                LabelEn = "Display cabinet", LabelAr = "خزانة العرض",
                ObservationEn = "The cabinet is empty. Keep a photograph.", ObservationAr = "الخزانة فارغة. احتفظ بصورة لها."
            },
            new CaseEffect
            {
                CaseId = id, Trigger = EffectTrigger.SceneHotspot, SceneHotspotId = drawer.Id,
                Target = EffectTarget.Location, LocationId = annex.Id
            },
            new EvidencePage
            {
                CaseId = id, EvidenceId = log.Id, Order = 1, Role = EvidencePageRole.Back,
                MediaId = cabinetPhoto.Id, SupportedTools = EvidenceTools.Magnifier | EvidenceTools.Flashlight
            },
            new EvidencePage
            {
                CaseId = id, EvidenceId = photo.Id, Order = 0, Role = EvidencePageRole.Front,
                MediaId = cabinetPhoto.Id, SupportedTools = EvidenceTools.Magnifier
            },
            new EvidenceDetail
            {
                CaseId = id, EvidenceId = log.Id, EvidencePageId = front.Id, Key = "uv-entry",
                X = 0.48m, Y = 0.56m, RequiredTool = EvidenceTools.Ultraviolet, DetailMediaId = uvImage.Id,
                LabelEn = "UV annotation", LabelAr = "علامة الأشعة",
                DescriptionEn = "A separate UV close-up confirms the time.", DescriptionAr = "تؤكد لقطة مقرّبة منفصلة بالأشعة الوقت المسجل."
            });
        return timeDetail;
    }

    private async Task<Evidence> AddAdvancedInvestigationDataAsync(
        CaseFile entry,
        Location office,
        Evidence transferLog,
        EvidenceDetail timeDetail,
        Character archivist,
        ConditionGroup hasTransferLogGroup,
        List<CaseMedia> newMedia)
    {
        var id = entry.Id;
        var rosterImg = await AddMediaAsync(id, MediaRole.Evidence, "evening-duty-roster.png",
            new Text("Evening duty roster showing 19:30 sign-off.", "جدول الوردية المسائية يوضح الانصراف الساعة 19:30."), newMedia);
        var guardPortrait = await AddMediaAsync(id, MediaRole.Portrait, "night-guard-id.png",
            new Text("Night guard identification card for Karim Mansour.", "بطاقة تعريف الحارس الليلي كريم منصور."), newMedia);

        var dutyRoster = new Evidence
        {
            CaseId = id, LocationId = office.Id, Key = "duty-roster", Order = 2, Kind = EvidenceKind.Document,
            NameEn = "Evening Duty Roster", NameAr = "جدول الوردية المسائية",
            DescriptionEn = "Lists Sara Nader signing off at 19:30.", DescriptionAr = "يُظهر انصراف سارة نادر الساعة 19:30.",
            StartsAvailable = true
        };
        var rosterPage = new EvidencePage
        {
            CaseId = id, EvidenceId = dutyRoster.Id, Order = 0, Role = EvidencePageRole.Front,
            MediaId = rosterImg.Id, SupportedTools = EvidenceTools.Magnifier | EvidenceTools.Compare,
            TranscriptionEn = "Records Office. Evening Duty Roster. Staff member: Sara Nader. Sign-off: 19:30.",
            TranscriptionAr = "مكتب السجلات. جدول الوردية المسائية. الموظفة: سارة نادر. الانصراف: 19:30."
        };

        archivist.PotentialMotiveEn = "Wanted to avoid an audit delay on the catalog.";
        archivist.PotentialMotiveAr = "أرادت تجنّب تأخير مراجعة الفهرس.";

        var guard = new Character
        {
            CaseId = id, Key = "guard", Order = 1,
            NameEn = "Karim Mansour", NameAr = "كريم منصور",
            RoleEn = "Night Guard", RoleAr = "حارس ليلي",
            BackgroundEn = "Patrols the hallway between the records office and annex.",
            BackgroundAr = "يمرّ في الممر بين مكتب السجلات والملحق.",
            PotentialMotiveEn = "Hoped to cover a missed patrol check.",
            PotentialMotiveAr = "أراد تغطية جولة حراسة فائتة.",
            PortraitMediaId = guardPortrait.Id
        };
        var secondMotive = new MotiveOption
        {
            CaseId = id, Key = "hide-audit-gap", Order = 1,
            TextEn = "Hide a catalog audit discrepancy.", TextAr = "إخفاء فجوة في جرد الفهرس."
        };

        var qShift = new InterviewQuestion
        {
            CaseId = id, CharacterId = archivist.Id, Key = "q-shift", Order = 0,
            QuestionEn = "When did you lock the archive office?",
            QuestionAr = "متى أغلقتِ مكتب الأرشيف؟"
        };
        var qOverride = new InterviewQuestion
        {
            CaseId = id, CharacterId = archivist.Id, Key = "q-override", Order = 1,
            QuestionEn = "Why does the transfer log record an entry at 20:15?",
            QuestionAr = "لماذا يسجل دفتر النقل قيدًا في الساعة 20:15؟",
            ConditionGroupId = hasTransferLogGroup.Id
        };
        var qGuard = new InterviewQuestion
        {
            CaseId = id, CharacterId = guard.Id, Key = "q-guard-round", Order = 0,
            QuestionEn = "Did anyone enter the annex after 20:00?",
            QuestionAr = "هل دخل أحد الملحق بعد الساعة 20:00؟"
        };

        var (firstCmp, secondCmp) = CaseAuthoringRules.CanonicalEvidencePair(dutyRoster.Id, transferLog.Id);
        var comparison = new ComparisonRule
        {
            CaseId = id, FirstEvidenceId = firstCmp, SecondEvidenceId = secondCmp,
            ResultEn = "The duty roster shows a 19:30 sign-off, yet the transfer is recorded 45 minutes later at 20:15.",
            ResultAr = "يُظهر جدول الوردية الانصراف الساعة 19:30، بينما سُجّل النقل بعد 45 دقيقة في الساعة 20:15."
        };

        var contradiction = new ContradictionRule
        {
            CaseId = id, InterviewQuestionId = qShift.Id, EvidenceId = transferLog.Id, EvidenceDetailId = timeDetail.Id,
            ExplanationEn = "Sara claimed she locked the archive at 19:30, but the transfer log's written time proves activity at 20:15.",
            ExplanationAr = "ادّعت سارة أنها أغلقت الأرشيف الساعة 19:30، لكن الوقت المكتوب في سجل النقل يثبت حركة في الساعة 20:15."
        };

        var cgCompared = new ConditionGroup { CaseId = id, Key = "cg-compared", Mode = ConditionMode.All };
        var cgContra = new ConditionGroup { CaseId = id, Key = "cg-contradiction", Mode = ConditionMode.All };
        var cgTheories = new ConditionGroup { CaseId = id, Key = "cg-two-theories", Mode = ConditionMode.All };
        var cgSolvedChoice = new ConditionGroup { CaseId = id, Key = "cg-solved-choice", Mode = ConditionMode.All };

        var pChoice = new Puzzle
        {
            CaseId = id, Key = "puzzle-room", Order = 0, Kind = PuzzleKind.Choice,
            PromptEn = "Which room did the 20:15 transfer folder point toward?",
            PromptAr = "إلى أي غرفة أشار ملف النقل المسجل في الساعة 20:15؟",
            SuccessEn = "Correct — the transfer entry leads to the Archive Annex and unlocks a follow-up question for Karim.",
            SuccessAr = "صحيح — يشير قيد النقل إلى ملحق الأرشيف ويفتح سؤال متابعة لكريم."
        };
        var qGuardAnnex = new InterviewQuestion
        {
            CaseId = id, CharacterId = guard.Id, Key = "q-guard-annex", Order = 1,
            QuestionEn = "Was the Archive Annex key signed out after 20:00?",
            QuestionAr = "هل تم استلام مفتاح ملحق الأرشيف بعد الساعة 20:00؟",
            ConditionGroupId = cgSolvedChoice.Id
        };
        var optOffice = new PuzzleOption { CaseId = id, PuzzleId = pChoice.Id, Key = "opt-office", Order = 0, TextEn = "Records Office", TextAr = "مكتب السجلات" };
        var optAnnex = new PuzzleOption { CaseId = id, PuzzleId = pChoice.Id, Key = "opt-annex", Order = 1, TextEn = "Archive Annex", TextAr = "ملحق الأرشيف" };
        var optLobby = new PuzzleOption { CaseId = id, PuzzleId = pChoice.Id, Key = "opt-lobby", Order = 2, TextEn = "Main Lobby", TextAr = "البهو الرئيسي" };

        var pNumber = new Puzzle
        {
            CaseId = id, Key = "puzzle-locker", Order = 1, Kind = PuzzleKind.Number,
            PromptEn = "Enter the 3-digit locker number Sara mentioned after reviewing the 20:15 log.",
            PromptAr = "أدخل رقم الخزانة المكوّن من 3 أرقام الذي ذكرته سارة بعد مراجعة سجل 20:15.",
            SuccessEn = "Locker 402 confirmed.",
            SuccessAr = "تم تأكيد رقم الخزانة 402."
        };

        var pText = new Puzzle
        {
            CaseId = id, Key = "puzzle-keyword", Order = 2, Kind = PuzzleKind.Text,
            PromptEn = "What action word heads the 20:15 archive record? (English or Arabic)",
            PromptAr = "ما الكلمة المفتاحية التي يتصدرها سجل الساعة 20:15؟ (بالعربية أو الإنجليزية)",
            SuccessEn = "Keyword verified — the record is an official transfer log.",
            SuccessAr = "تم التحقق من الكلمة المفتاحية — السجل هو دفتر نقل رسمي."
        };

        var pOrder = new Puzzle
        {
            CaseId = id, Key = "puzzle-sequence", Order = 3, Kind = PuzzleKind.Order,
            PromptEn = "Order the evening events from earliest to latest.",
            PromptAr = "رتّب أحداث المساء من الأقدم إلى الأحدث.",
            SuccessEn = "Chronology confirmed: 19:30 sign-off, 20:15 transfer log, 20:30 empty cabinet check.",
            SuccessAr = "تم تأكيد التسلسل الزمني: 19:30 الانصراف، 20:15 قيد النقل، 20:30 فحص الخزانة الفارغة.",
            ConditionGroupId = hasTransferLogGroup.Id
        };
        var ordStep2 = new PuzzleOption { CaseId = id, PuzzleId = pOrder.Id, Key = "step-transfer", Order = 0, TextEn = "20:15 — Transfer entry logged", TextAr = "20:15 — تسجيل قيد النقل" };
        var ordStep3 = new PuzzleOption { CaseId = id, PuzzleId = pOrder.Id, Key = "step-cabinet", Order = 1, TextEn = "20:30 — Annex cabinet checked", TextAr = "20:30 — فحص خزانة الملحق" };
        var ordStep1 = new PuzzleOption { CaseId = id, PuzzleId = pOrder.Id, Key = "step-roster", Order = 2, TextEn = "19:30 — Evening duty sign-off", TextAr = "19:30 — توقيع انتهاء الوردية" };

        db.AddRange(
            dutyRoster, rosterPage, guard, secondMotive,
            qShift, qOverride, qGuard, qGuardAnnex,
            new InterviewAnswer
            {
                CaseId = id, InterviewQuestionId = qShift.Id,
                AnswerEn = "I locked the records office at 19:30 sharp and never returned.",
                AnswerAr = "أغلقت مكتب السجلات في الساعة 19:30 تمامًا ولم أعد إليه."
            },
            new InterviewAnswer
            {
                CaseId = id, InterviewQuestionId = qOverride.Id,
                AnswerEn = "I only stepped back in briefly to move a box into locker 402 before auditing.",
                AnswerAr = "عدتُ لدقائق فقط لنقل صندوق إلى الخزانة 402 قبل الجرد."
            },
            new InterviewAnswer
            {
                CaseId = id, InterviewQuestionId = qGuard.Id,
                AnswerEn = "The annex lamp flickered on shortly after 20:10 while I was on the lower floor.",
                AnswerAr = "أضاء مصباح الملحق بعد الساعة 20:10 بقليل أثناء وجودي في الطابق السفلي."
            },
            new InterviewAnswer
            {
                CaseId = id, InterviewQuestionId = qGuardAnnex.Id,
                AnswerEn = "No key was signed out at the desk — only the archivist's spare copy opens the annex.",
                AnswerAr = "لم يُسجّل استلام أي مفتاح عند المكتب — فقط النسخة الاحتياطية لأمينة السجلات تفتح الملحق."
            },
            new CharacterRelationship
            {
                CaseId = id, FromCharacterId = archivist.Id, ToCharacterId = guard.Id,
                LabelEn = "Evening shift colleagues", LabelAr = "زملاء الوردية المسائية"
            },
            new CharacterRelationship
            {
                CaseId = id, FromCharacterId = guard.Id, ToCharacterId = archivist.Id,
                LabelEn = "Disputed 20:15 annex access", LabelAr = "خلاف حول دخول الملحق الساعة 20:15",
                ConditionGroupId = cgContra.Id
            },
            new TimelineEvent
            {
                CaseId = id, Key = "tl-1930", Order = 0,
                DisplayTimeEn = "19:30", DisplayTimeAr = "19:30",
                TitleEn = "Evening shift sign-off", TitleAr = "توقيع انتهاء الوردية",
                DetailsEn = "The duty roster shows the records office closing for the evening.",
                DetailsAr = "يُظهر جدول الوردية إغلاق مكتب السجلات في نهاية الدوام.",
                InterviewQuestionId = qShift.Id
            },
            new TimelineEvent
            {
                CaseId = id, Key = "tl-2015", Order = 1,
                DisplayTimeEn = "20:15", DisplayTimeAr = "20:15",
                TitleEn = "Late transfer logged", TitleAr = "تسجيل نقل متأخر",
                DetailsEn = "A transfer entry appears 45 minutes after the official closing time.",
                DetailsAr = "ظهر قيد نقل بعد 45 دقيقة من وقت الإغلاق الرسمي.",
                EvidenceId = transferLog.Id
            },
            comparison, contradiction, cgCompared, cgContra, cgTheories, cgSolvedChoice,
            new CaseCondition { CaseId = id, ConditionGroupId = cgCompared.Id, Order = 0, Kind = ConditionKind.MadeComparison, ComparisonRuleId = comparison.Id },
            new CaseCondition { CaseId = id, ConditionGroupId = cgContra.Id, Order = 0, Kind = ConditionKind.ConfirmedContradiction, ContradictionRuleId = contradiction.Id },
            new CaseCondition { CaseId = id, ConditionGroupId = cgTheories.Id, Order = 0, Kind = ConditionKind.RecordedTheory, MinimumCount = 2 },
            new CaseCondition { CaseId = id, ConditionGroupId = cgSolvedChoice.Id, Order = 0, Kind = ConditionKind.SolvedPuzzle, PuzzleId = pChoice.Id },
            new CaseEffect { CaseId = id, Trigger = EffectTrigger.Puzzle, PuzzleId = pChoice.Id, Target = EffectTarget.InterviewQuestion, InterviewQuestionId = qGuardAnnex.Id },
            new Objective { CaseId = id, Key = "compare-records", Order = 1, ConditionGroupId = cgCompared.Id, LabelEn = "Compare the duty roster with the transfer log", LabelAr = "قارن جدول الوردية مع سجل النقل", IsRequired = true },
            new Objective { CaseId = id, Key = "expose-contradiction", Order = 2, ConditionGroupId = cgContra.Id, LabelEn = "Expose the 19:30 vs 20:15 contradiction", LabelAr = "اكشف تناقض الساعة 19:30 مقابل 20:15", IsRequired = true },
            new Objective { CaseId = id, Key = "record-two-theories", Order = 3, ConditionGroupId = cgTheories.Id, LabelEn = "Record at least two working hypotheses", LabelAr = "سجّل فرضيتين على الأقل في بناء النظريات", IsRequired = false },
            pChoice, optOffice, optAnnex, optLobby,
            new PuzzleAnswer { CaseId = id, PuzzleId = pChoice.Id, Order = 0, PuzzleOptionId = optAnnex.Id },
            pNumber,
            new PuzzleAnswer { CaseId = id, PuzzleId = pNumber.Id, Order = 0, Number = 402m },
            pText,
            new PuzzleAnswer { CaseId = id, PuzzleId = pText.Id, Order = 0, TextEn = "Transfer", TextAr = "النقل" },
            pOrder, ordStep2, ordStep3, ordStep1,
            new PuzzleAnswer { CaseId = id, PuzzleId = pOrder.Id, Order = 0, PuzzleOptionId = ordStep1.Id },
            new PuzzleAnswer { CaseId = id, PuzzleId = pOrder.Id, Order = 1, PuzzleOptionId = ordStep2.Id },
            new PuzzleAnswer { CaseId = id, PuzzleId = pOrder.Id, Order = 2, PuzzleOptionId = ordStep3.Id },
            new Hint
            {
                CaseId = id, Order = 0, Cost = 5,
                TextEn = "Inspect the transfer folder in the Records Office to discover the Transfer Log and unlock Sara's follow-up question.",
                TextAr = "افحص ملف النقل في مكتب السجلات لاكتشاف سجل النقل وفتح سؤال المتابعة لسارة."
            },
            new Hint
            {
                CaseId = id, Order = 1, Cost = 10,
                TextEn = "Inspect the Written Time detail with the Magnifier, compare the Duty Roster with the Transfer Log, then test Sara's 19:30 statement in Contradictions.",
                TextAr = "افحص تفصيل الوقت المكتوب بالمكبّر، ثم قارن جدول الوردية بسجل النقل، واختبر إفادة سارة حول 19:30 في كاشف التناقضات."
            });
        return dutyRoster;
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

    private async Task RemoveAsync(IReadOnlyList<TestCase> fixtures)
    {
        await using var transaction = await db.Database.BeginTransactionAsync();
        await db.Database.ExecuteSqlRawAsync(FixtureLock);
        var fixtureIds = fixtures.Select(c => c.Id).ToArray();
        var categoryIds = fixtures.Select(c => c.CategoryId).ToArray();
        var cases = db.Cases.Where(c => fixtureIds.Contains(c.Id));
        var existingIds = await cases.Select(c => c.Id).ToListAsync();
        await cases.ExecuteDeleteAsync();
        await db.Categories.Where(category => categoryIds.Contains(category.Id) &&
            !db.Cases.Any(c => c.CategoryId == category.Id)).ExecuteDeleteAsync();
        await transaction.CommitAsync();

        foreach (var id in existingIds) storage.DeleteCaseDirectory(id);
    }
}
