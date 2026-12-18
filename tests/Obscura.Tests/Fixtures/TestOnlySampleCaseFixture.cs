using Obscura.Web.Data;
using Obscura.Web.Models.Cases;
using Obscura.Web.Models.Cases.Private;

namespace Obscura.Tests.Fixtures;

public static class TestOnlySampleCaseFixture
{
    // Valid 1x1 transparent PNG bytes for test-only upload and media inspection (not an official seed).
    public static byte[] CreateMinimalPng(int width = 1, int height = 1)
    {
        var bytes = new byte[]
        {
            0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, // PNG signature
            0x00, 0x00, 0x00, 0x0D, // IHDR length
            0x49, 0x48, 0x44, 0x52, // IHDR
            0x00, 0x00, 0x00, 0x01, // width
            0x00, 0x00, 0x00, 0x01, // height
            0x08, 0x06, 0x00, 0x00, 0x00, // RGBA
            0x1F, 0x15, 0xC4, 0x89, // CRC
            0x00, 0x00, 0x00, 0x0A, // IDAT length
            0x49, 0x44, 0x41, 0x54, // IDAT
            0x78, 0x9C, 0x63, 0x00, 0x01, 0x00, 0x00, 0x05, 0x00, 0x01,
            0x0D, 0x0A, 0x2D, 0xB4, // CRC
            0x00, 0x00, 0x00, 0x00, // IEND length
            0x49, 0x45, 0x4E, 0x44, // IEND
            0xAE, 0x42, 0x60, 0x82  // CRC
        };
        bytes[16] = (byte)((width >> 24) & 0xFF);
        bytes[17] = (byte)((width >> 16) & 0xFF);
        bytes[18] = (byte)((width >> 8) & 0xFF);
        bytes[19] = (byte)(width & 0xFF);
        bytes[20] = (byte)((height >> 24) & 0xFF);
        bytes[21] = (byte)((height >> 16) & 0xFF);
        bytes[22] = (byte)((height >> 8) & 0xFF);
        bytes[23] = (byte)(height & 0xFF);
        return bytes;
    }

    public static CaseMedia CreateMediaRecord(Guid caseId, MediaRole role, MediaAccess access, string name) => new()
    {
        CaseId = caseId,
        StorageName = $"{role.ToString().ToLowerInvariant()}-{Guid.NewGuid():N}.png",
        OriginalName = name,
        ContentType = "image/png",
        SizeBytes = 67,
        Width = 640,
        Height = 360,
        Role = role,
        Access = access,
        AltEn = $"Test {role} image",
        AltAr = $"صورة اختبار {role}"
    };

    public static async Task<CaseFile> SeedTestOnlyCompleteDraftAsync(ApplicationDbContext db, string suffix)
    {
        var category = new Category
        {
            Slug = $"test-cat-{suffix}",
            NameEn = "Test Mystery",
            NameAr = "غموض اختبار"
        };
        var caseFile = new CaseFile
        {
            Code = $"TEST-{suffix.ToUpperInvariant()}",
            Slug = $"test-case-{suffix}",
            CategoryId = category.Id,
            Difficulty = CaseDifficulty.Easy,
            Status = CaseStatus.Draft,
            TitleEn = "The Missing Ledger",
            TitleAr = "السجل المفقود",
            SummaryEn = "A museum ledger disappears before inventory.",
            SummaryAr = "اختفاء سجل متحف قبل الجرد.",
            BriefingEn = "Inspect the archive desk and compare statements.",
            BriefingAr = "افحص مكتب الأرشيف وقارن الأقوال.",
            Revision = 1
        };

        var cover = CreateMediaRecord(caseFile.Id, MediaRole.Cover, MediaAccess.PublicCase, "cover.png");
        var storyImg = CreateMediaRecord(caseFile.Id, MediaRole.Story, MediaAccess.PublicCase, "story.png");
        var panoImg = CreateMediaRecord(caseFile.Id, MediaRole.Panorama, MediaAccess.PublicCase, "archive.png");
        var evImg = CreateMediaRecord(caseFile.Id, MediaRole.Evidence, MediaAccess.PublicCase, "ledger.png");
        var portraitImg = CreateMediaRecord(caseFile.Id, MediaRole.Portrait, MediaAccess.PublicCase, "curator.png");
        var endingImg = CreateMediaRecord(caseFile.Id, MediaRole.Ending, MediaAccess.Solution, "ending.png");

        caseFile.CoverMediaId = cover.Id;

        var story = new StoryChapter
        {
            CaseId = caseFile.Id,
            Order = 0,
            TitleEn = "Night Inventory",
            TitleAr = "جرد المساء",
            BodyEn = "The curator locked the archive before dusk.",
            BodyAr = "أغلق أمين المتحف الأرشيف قبل الغسق.",
            MediaId = storyImg.Id
        };

        var location = new Location
        {
            CaseId = caseFile.Id,
            Key = "archive-desk",
            Order = 0,
            TitleEn = "Archive Desk",
            TitleAr = "مكتب الأرشيف",
            DescriptionEn = "A walnut desk beneath a brass lamp.",
            DescriptionAr = "مكتب خشبي تحت مصباح نحاسي.",
            PanoramaMediaId = panoImg.Id,
            StartsAccessible = true
        };

        var evidence = new Evidence
        {
            CaseId = caseFile.Id,
            Key = "receipt-slip",
            Order = 0,
            Kind = EvidenceKind.Document,
            NameEn = "Receipt Slip",
            NameAr = "إيصال استلام",
            DescriptionEn = "A signed transfer slip.",
            DescriptionAr = "إيصال تسليم موقع.",
            LocationId = location.Id,
            StartsAvailable = false
        };

        var page = new EvidencePage
        {
            CaseId = caseFile.Id,
            EvidenceId = evidence.Id,
            Order = 0,
            Role = EvidencePageRole.Front,
            MediaId = evImg.Id,
            SupportedTools = EvidenceTools.Magnifier | EvidenceTools.Scanner,
            TranscriptionEn = "Signed at 21:00.",
            TranscriptionAr = "تم التوقيع الساعة ٩ مساءً."
        };

        var detail = new EvidenceDetail
        {
            CaseId = caseFile.Id,
            EvidenceId = evidence.Id,
            EvidencePageId = page.Id,
            Key = "time-stamp",
            X = 0.40m,
            Y = 0.60m,
            LabelEn = "Timestamp",
            LabelAr = "ختم الوقت",
            DescriptionEn = "Shows 21:00 sharp.",
            DescriptionAr = "يظهر الساعة التاسعة تمامًا.",
            RequiredTool = EvidenceTools.Magnifier
        };

        var hotspot = new SceneHotspot
        {
            CaseId = caseFile.Id,
            LocationId = location.Id,
            Key = "desk-drawer",
            X = 0.30m,
            Y = 0.70m,
            LabelEn = "Desk Drawer",
            LabelAr = "درج المكتب",
            ObservationEn = "A receipt slip rests inside.",
            ObservationAr = "يوجد إيصال داخل الدرج.",
            EvidenceId = evidence.Id
        };

        var suspect = new Character
        {
            CaseId = caseFile.Id,
            Key = "curator",
            Order = 0,
            NameEn = "Nadia Farid",
            NameAr = "نادية فريد",
            RoleEn = "Deputy Curator",
            RoleAr = "نائبة أمين المتحف",
            BackgroundEn = "Holds the archive key.",
            BackgroundAr = "تحمل مفتاح الأرشيف.",
            PortraitMediaId = portraitImg.Id
        };

        var motive = new MotiveOption
        {
            CaseId = caseFile.Id,
            Key = "hide-audit",
            Order = 0,
            TextEn = "Hide an unrecorded loan.",
            TextAr = "إخفاء إعارة غير مسجلة."
        };

        var group = new ConditionGroup
        {
            CaseId = caseFile.Id,
            Key = "found-receipt",
            Mode = ConditionMode.All
        };

        var condition = new CaseCondition
        {
            CaseId = caseFile.Id,
            ConditionGroupId = group.Id,
            Order = 0,
            Kind = ConditionKind.DiscoveredEvidence,
            EvidenceId = evidence.Id
        };

        var objective = new Objective
        {
            CaseId = caseFile.Id,
            Key = "find-receipt",
            Order = 0,
            LabelEn = "Recover the receipt slip",
            LabelAr = "استعادة إيصال الاستلام",
            ConditionGroupId = group.Id,
            IsRequired = true
        };

        var solution = new CaseSolution
        {
            CaseId = caseFile.Id,
            CorrectCharacterId = suspect.Id,
            CorrectMotiveOptionId = motive.Id,
            ExplanationEn = "Nadia signed the slip at 21:00 to conceal the loan.",
            ExplanationAr = "وقعت نادية الإيصال لإخفاء الإعارة."
        };

        var solEvidence = new SolutionEvidence
        {
            CaseId = caseFile.Id,
            CaseSolutionId = solution.Id,
            EvidenceId = evidence.Id,
            IsRequired = true,
            Weight = 100
        };

        var settings = new EvaluationSettings
        {
            CaseId = caseFile.Id,
            SuspectWeight = 40,
            MotiveWeight = 20,
            EvidenceWeight = 30,
            HintsWeight = 10
        };

        var ending = new EndingChapter
        {
            CaseId = caseFile.Id,
            Order = 0,
            TitleEn = "Ledger Returned",
            TitleAr = "عودة السجل",
            BodyEn = "The museum restores the missing record.",
            BodyAr = "يستعيد المتحف السجل المفقود.",
            MediaId = endingImg.Id
        };

        db.AddRange(category, caseFile, cover, storyImg, panoImg, evImg, portraitImg, endingImg,
            story, location, evidence, page, detail, hotspot, suspect, motive,
            group, condition, objective, solution, solEvidence, settings, ending);
        await db.SaveChangesAsync();
        return caseFile;
    }
}
