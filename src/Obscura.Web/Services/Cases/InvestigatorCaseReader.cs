using Microsoft.EntityFrameworkCore;
using Obscura.Web.Data;
using Obscura.Web.Models.Cases;

namespace Obscura.Web.Services.Cases;

public sealed record PublicCategoryDto(
    Guid Id,
    string Slug,
    string NameEn,
    string NameAr);

public sealed record PublicCaseCardDto(
    Guid Id,
    string Code,
    string Slug,
    string TitleEn,
    string TitleAr,
    string? SummaryEn,
    string? SummaryAr,
    CaseDifficulty Difficulty,
    int Revision,
    string CategoryNameEn,
    string CategoryNameAr,
    Guid? CoverMediaId,
    string CoverAltEn,
    string CoverAltAr,
    int StoryChapterCount,
    int LocationCount,
    int ObjectiveCount);

public sealed record PublicCaseHeaderDto(
    Guid Id,
    string Code,
    string Slug,
    string TitleEn,
    string TitleAr,
    CaseDifficulty Difficulty,
    int Revision,
    string CategoryNameEn,
    string CategoryNameAr);

public sealed record StoryChapterViewDto(
    int ChapterNumber,
    int TotalChapters,
    string TitleEn,
    string TitleAr,
    string BodyEn,
    string BodyAr,
    string? CaptionEn,
    string? CaptionAr,
    Guid? MediaId,
    string MediaAltEn,
    string MediaAltAr);

public sealed record CaseStoryResult(
    PublicCaseHeaderDto Case,
    StoryChapterViewDto? Chapter,
    bool ChapterOutOfRange);

public sealed record BriefingCharacterDto(
    Guid Id,
    string Key,
    string NameEn,
    string NameAr,
    string RoleEn,
    string RoleAr,
    Guid? PortraitMediaId,
    string PortraitAltEn,
    string PortraitAltAr);

public sealed record PublicObjectiveDto(
    Guid Id,
    string Key,
    string LabelEn,
    string LabelAr,
    bool IsRequired);

public sealed record CaseBriefingDto(
    PublicCaseHeaderDto Case,
    string? SummaryEn,
    string? SummaryAr,
    string? BriefingEn,
    string? BriefingAr,
    Guid? CoverMediaId,
    string CoverAltEn,
    string CoverAltAr,
    int StoryChapterCount,
    int StartingLocationCount,
    int TotalLocationCount,
    int StartingEvidenceCount,
    IReadOnlyList<BriefingCharacterDto> Characters,
    IReadOnlyList<PublicObjectiveDto> Objectives);

public sealed record InvestigationRoomDto(
    PublicCaseHeaderDto Case,
    string? SummaryEn,
    string? SummaryAr,
    Guid? CoverMediaId,
    string CoverAltEn,
    string CoverAltAr,
    int StoryChapterCount,
    int TotalLocations,
    int TotalEvidence,
    int TotalCharacters,
    int TotalQuestions,
    int TotalTimelineEvents,
    int TotalPuzzles,
    int TotalHints,
    IReadOnlyList<Guid> StartingLocationIds,
    IReadOnlyList<Guid> StartingEvidenceIds,
    IReadOnlyList<PublicObjectiveDto> Objectives);

public sealed record PublicMediaFileDto(
    Guid CaseId,
    string StorageName,
    string ContentType);

public sealed class InvestigatorCaseReader(ApplicationDbContext db)
{
    private Guid? _adminPlaytestCaseId;

    // Scoped strictly to AdminPlaytestController ([Authorize(Roles = Admin)]) so draft cases can be playtested
    // through the exact same reader logic while User routes always enforce Status == Published.
    internal void EnableAdminPlaytestForCase(Guid caseId) => _adminPlaytestCaseId = caseId;

    public async Task<IReadOnlyList<PublicCategoryDto>> GetCategoriesAsync(CancellationToken cancellationToken = default) =>
        await db.Categories.AsNoTracking()
            .Where(category => db.Cases.Any(c => c.CategoryId == category.Id && c.Status == CaseStatus.Published))
            .OrderBy(c => c.NameEn)
            .Select(c => new PublicCategoryDto(c.Id, c.Slug, c.NameEn, c.NameAr))
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<PublicCaseCardDto>> GetPublishedCasesAsync(
        string? search = null,
        string? categorySlug = null,
        CaseDifficulty? difficulty = null,
        CancellationToken cancellationToken = default)
    {
        var query = db.Cases.AsNoTracking().Where(c => c.Status == CaseStatus.Published);

        if (!string.IsNullOrWhiteSpace(categorySlug))
        {
            var normalized = categorySlug.Trim().ToLowerInvariant();
            query = query.Where(c => db.Categories.Any(category => category.Id == c.CategoryId && category.Slug == normalized));
        }

        if (difficulty.HasValue)
        {
            query = query.Where(c => c.Difficulty == difficulty.Value);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLowerInvariant();
            query = query.Where(c =>
                c.Code.ToLower().Contains(term) ||
                c.Slug.ToLower().Contains(term) ||
                c.TitleEn.ToLower().Contains(term) ||
                c.TitleAr.ToLower().Contains(term) ||
                (c.SummaryEn != null && c.SummaryEn.ToLower().Contains(term)) ||
                (c.SummaryAr != null && c.SummaryAr.ToLower().Contains(term)));
        }

        var covers = db.CaseMedia.AsNoTracking()
            .Where(m => m.Role == MediaRole.Cover && m.Access == MediaAccess.PublicCase);
        var cards = from c in query
                    join cat in db.Categories.AsNoTracking() on c.CategoryId equals (Guid?)cat.Id into categories
                    from category in categories.DefaultIfEmpty()
                    join m in covers on new { CaseId = c.Id, MediaId = c.CoverMediaId }
                        equals new { m.CaseId, MediaId = (Guid?)m.Id } into coverImages
                    from cover in coverImages.DefaultIfEmpty()
                    orderby c.PublishedAt descending, c.TitleEn, c.Id
                    select new PublicCaseCardDto(
                        c.Id, c.Code, c.Slug, c.TitleEn, c.TitleAr, c.SummaryEn, c.SummaryAr,
                        c.Difficulty, c.Revision,
                        category == null ? "" : category.NameEn,
                        category == null ? "" : category.NameAr,
                        cover == null ? null : (Guid?)cover.Id,
                        cover == null ? "" : cover.AltEn,
                        cover == null ? "" : cover.AltAr,
                        db.StoryChapters.Count(chapter => chapter.CaseId == c.Id),
                        db.Locations.Count(location => location.CaseId == c.Id),
                        db.Objectives.Count(objective => objective.CaseId == c.Id));

        return await cards.ToListAsync(cancellationToken);
    }

    public async Task<CaseStoryResult?> GetStoryAsync(string slug, int chapterNumber, CancellationToken cancellationToken = default)
    {
        var published = await FindPublishedCaseAsync(slug, cancellationToken);
        if (published is null)
        {
            return null;
        }

        var header = await BuildHeaderAsync(published, cancellationToken);
        var chapters = db.StoryChapters.AsNoTracking().Where(x => x.CaseId == published.Id);
        var totalChapters = await chapters.CountAsync(cancellationToken);

        if (totalChapters == 0 && chapterNumber == 1)
        {
            return new CaseStoryResult(header, null, ChapterOutOfRange: false);
        }

        if (chapterNumber < 1 || chapterNumber > totalChapters)
        {
            return new CaseStoryResult(header, null, ChapterOutOfRange: true);
        }

        var current = await chapters.OrderBy(x => x.Order).Skip(chapterNumber - 1).FirstOrDefaultAsync(cancellationToken);
        if (current is null)
        {
            return new CaseStoryResult(header, null, ChapterOutOfRange: true);
        }
        CaseMedia? media = null;
        if (current.MediaId is Guid mid)
        {
            media = await db.CaseMedia.AsNoTracking()
                .SingleOrDefaultAsync(m =>
                    m.CaseId == published.Id &&
                    m.Id == mid &&
                    m.Role == MediaRole.Story &&
                    m.Access == MediaAccess.PublicCase, cancellationToken);
        }

        return new CaseStoryResult(
            header,
            new StoryChapterViewDto(
                chapterNumber,
                totalChapters,
                current.TitleEn,
                current.TitleAr,
                current.BodyEn,
                current.BodyAr,
                current.CaptionEn,
                current.CaptionAr,
                media?.Id,
                media?.AltEn ?? "",
                media?.AltAr ?? ""),
            ChapterOutOfRange: false);
    }

    public async Task<CaseBriefingDto?> GetBriefingAsync(string slug, CancellationToken cancellationToken = default)
    {
        var published = await FindPublishedCaseAsync(slug, cancellationToken);
        if (published is null)
        {
            return null;
        }

        var header = await BuildHeaderAsync(published, cancellationToken);
        var cover = await FindPublicMediaAsync(published.Id, published.CoverMediaId, MediaRole.Cover, cancellationToken);
        var storyCount = await db.StoryChapters.AsNoTracking().CountAsync(x => x.CaseId == published.Id, cancellationToken);
        var totalLocations = await db.Locations.AsNoTracking().CountAsync(x => x.CaseId == published.Id, cancellationToken);
        var startingLocations = await db.Locations.AsNoTracking()
            .CountAsync(x => x.CaseId == published.Id && x.StartsAccessible && x.ConditionGroupId == null, cancellationToken);
        var startingEvidence = await db.Evidence.AsNoTracking()
            .CountAsync(x => x.CaseId == published.Id && x.StartsAvailable && x.ConditionGroupId == null, cancellationToken);

        var portraits = await db.CaseMedia.AsNoTracking()
            .Where(m => m.CaseId == published.Id && m.Role == MediaRole.Portrait && m.Access == MediaAccess.PublicCase)
            .ToDictionaryAsync(m => m.Id, cancellationToken);

        var charactersRaw = await db.Characters.AsNoTracking()
            .Where(x => x.CaseId == published.Id)
            .OrderBy(x => x.Order)
            .Select(x => new { x.Id, x.Key, x.NameEn, x.NameAr, x.RoleEn, x.RoleAr, x.PortraitMediaId })
            .ToListAsync(cancellationToken);

        var characters = charactersRaw.Select(c =>
        {
            var portrait = c.PortraitMediaId is Guid pid && portraits.TryGetValue(pid, out var m) ? m : null;
            return new BriefingCharacterDto(c.Id, c.Key, c.NameEn, c.NameAr, c.RoleEn, c.RoleAr,
                portrait?.Id, portrait?.AltEn ?? "", portrait?.AltAr ?? "");
        }).ToList();

        var objectives = await db.Objectives.AsNoTracking()
            .Where(x => x.CaseId == published.Id)
            .OrderBy(x => x.Order)
            .Select(x => new PublicObjectiveDto(x.Id, x.Key, x.LabelEn, x.LabelAr, x.IsRequired))
            .ToListAsync(cancellationToken);

        return new CaseBriefingDto(
            header,
            published.SummaryEn,
            published.SummaryAr,
            published.BriefingEn,
            published.BriefingAr,
            cover?.Id,
            cover?.AltEn ?? "",
            cover?.AltAr ?? "",
            storyCount,
            startingLocations,
            totalLocations,
            startingEvidence,
            characters,
            objectives);
    }

    public async Task<InvestigationRoomDto?> GetRoomAsync(string slug, CancellationToken cancellationToken = default)
    {
        var published = await FindPublishedCaseAsync(slug, cancellationToken);
        if (published is null)
        {
            return null;
        }

        var header = await BuildHeaderAsync(published, cancellationToken);
        var cover = await FindPublicMediaAsync(published.Id, published.CoverMediaId, MediaRole.Cover, cancellationToken);
        var storyCount = await db.StoryChapters.AsNoTracking().CountAsync(x => x.CaseId == published.Id, cancellationToken);
        var totalLocations = await db.Locations.AsNoTracking().CountAsync(x => x.CaseId == published.Id, cancellationToken);
        var totalEvidence = await db.Evidence.AsNoTracking().CountAsync(x => x.CaseId == published.Id, cancellationToken);
        var totalCharacters = await db.Characters.AsNoTracking().CountAsync(x => x.CaseId == published.Id, cancellationToken);
        var totalQuestions = await db.InterviewQuestions.AsNoTracking().CountAsync(x => x.CaseId == published.Id, cancellationToken);
        var totalTimeline = await db.TimelineEvents.AsNoTracking().CountAsync(x => x.CaseId == published.Id, cancellationToken);
        var totalPuzzles = await db.Puzzles.AsNoTracking().CountAsync(x => x.CaseId == published.Id, cancellationToken);
        var totalHints = await db.Hints.AsNoTracking().CountAsync(x => x.CaseId == published.Id, cancellationToken);

        var startingLocations = await db.Locations.AsNoTracking()
            .Where(x => x.CaseId == published.Id && x.StartsAccessible && x.ConditionGroupId == null)
            .OrderBy(x => x.Order)
            .Select(x => x.Id)
            .ToListAsync(cancellationToken);

        var startingEvidence = await db.Evidence.AsNoTracking()
            .Where(x => x.CaseId == published.Id && x.StartsAvailable && x.ConditionGroupId == null)
            .OrderBy(x => x.Order)
            .Select(x => x.Id)
            .ToListAsync(cancellationToken);

        var objectives = await db.Objectives.AsNoTracking()
            .Where(x => x.CaseId == published.Id)
            .OrderBy(x => x.Order)
            .Select(x => new PublicObjectiveDto(x.Id, x.Key, x.LabelEn, x.LabelAr, x.IsRequired))
            .ToListAsync(cancellationToken);

        return new InvestigationRoomDto(
            header,
            published.SummaryEn,
            published.SummaryAr,
            cover?.Id,
            cover?.AltEn ?? "",
            cover?.AltAr ?? "",
            storyCount,
            totalLocations,
            totalEvidence,
            totalCharacters,
            totalQuestions,
            totalTimeline,
            totalPuzzles,
            totalHints,
            startingLocations,
            startingEvidence,
            objectives);
    }

    public async Task<PublicMediaFileDto?> GetAuthorizedPublicMediaAsync(string slug, Guid mediaId,
        CancellationToken cancellationToken = default)
    {
        var normalized = slug.Trim().ToLowerInvariant();
        var playtestId = _adminPlaytestCaseId;

        // Each file must be actively referenced by a screen available in the investigation workflow.
        var media = from asset in db.CaseMedia.AsNoTracking()
                    join entry in db.Cases.AsNoTracking() on asset.CaseId equals entry.Id
                    where (playtestId.HasValue
                            ? entry.Id == playtestId.Value
                            : entry.Slug == normalized && entry.Status == CaseStatus.Published)
                        && asset.Id == mediaId
                        && asset.Access == MediaAccess.PublicCase
                        && ((asset.Role == MediaRole.Cover && entry.CoverMediaId == asset.Id)
                            || (asset.Role == MediaRole.Map && entry.MapMediaId == asset.Id)
                            || (asset.Role == MediaRole.Story && db.StoryChapters.Any(chapter =>
                                chapter.CaseId == entry.Id && chapter.MediaId == asset.Id))
                            || (asset.Role == MediaRole.Portrait && db.Characters.Any(character =>
                                character.CaseId == entry.Id && character.PortraitMediaId == asset.Id))
                            || (asset.Role == MediaRole.Panorama && db.Locations.Any(location =>
                                location.CaseId == entry.Id && location.PanoramaMediaId == asset.Id))
                            || (asset.Role == MediaRole.Evidence
                                && db.EvidencePages.Any(page => page.CaseId == entry.Id && page.MediaId == asset.Id))
                            || (asset.Role == MediaRole.Detail
                                && db.EvidenceDetails.Any(detail => detail.CaseId == entry.Id && detail.DetailMediaId == asset.Id)))
                    select new PublicMediaFileDto(asset.CaseId, asset.StorageName, asset.ContentType);

        return await media.SingleOrDefaultAsync(cancellationToken);
    }

    public Task<PublicMediaFileDto?> GetInspectionMediaAsync(string slug, Guid mediaId, Guid pageId,
        Guid? detailId, int revision, EvidenceTools tool, CancellationToken cancellationToken)
    {
        var normalized = slug.Trim().ToLowerInvariant();
        var playtestId = _adminPlaytestCaseId;
        var page = db.EvidencePages.AsNoTracking().Where(p => p.Id == pageId);

        var media = from asset in db.CaseMedia.AsNoTracking()
                    join entry in db.Cases.AsNoTracking() on asset.CaseId equals entry.Id
                    from p in page.Where(p => p.CaseId == entry.Id)
                    where (playtestId.HasValue
                            ? entry.Id == playtestId.Value
                            : entry.Slug == normalized && entry.Status == CaseStatus.Published)
                        && entry.Revision == revision
                        && asset.Id == mediaId && asset.Access == MediaAccess.LockedDetail
                        && ((detailId == null && asset.Role == MediaRole.Evidence && p.MediaId == asset.Id)
                            || (detailId != null && asset.Role == MediaRole.Detail && (p.SupportedTools & tool) == tool
                                && db.EvidenceDetails.Any(detail => detail.CaseId == entry.Id
                                    && detail.EvidencePageId == p.Id && detail.Id == detailId
                                    && detail.DetailMediaId == asset.Id && detail.RequiredTool == tool)))
                    select new PublicMediaFileDto(asset.CaseId, asset.StorageName, asset.ContentType);

        return media.SingleOrDefaultAsync(cancellationToken);
    }

    private async Task<CaseFile?> FindPublishedCaseAsync(string slug, CancellationToken cancellationToken)
    {
        if (_adminPlaytestCaseId is Guid playtestId)
        {
            return await db.Cases.AsNoTracking()
                .SingleOrDefaultAsync(c => c.Id == playtestId, cancellationToken);
        }

        if (string.IsNullOrWhiteSpace(slug))
        {
            return null;
        }

        var normalized = slug.Trim().ToLowerInvariant();
        return await db.Cases.AsNoTracking()
            .SingleOrDefaultAsync(c => c.Slug == normalized && c.Status == CaseStatus.Published, cancellationToken);
    }

    private async Task<PublicCaseHeaderDto> BuildHeaderAsync(CaseFile caseFile, CancellationToken cancellationToken)
    {
        var category = caseFile.CategoryId is Guid cid
            ? await db.Categories.AsNoTracking().SingleOrDefaultAsync(c => c.Id == cid, cancellationToken)
            : null;

        return new PublicCaseHeaderDto(
            caseFile.Id,
            caseFile.Code,
            caseFile.Slug,
            caseFile.TitleEn,
            caseFile.TitleAr,
            caseFile.Difficulty,
            caseFile.Revision,
            category?.NameEn ?? "",
            category?.NameAr ?? "");
    }

    private async Task<CaseMedia?> FindPublicMediaAsync(Guid caseId, Guid? mediaId, MediaRole role,
        CancellationToken cancellationToken)
    {
        if (mediaId is not Guid id)
        {
            return null;
        }

        return await db.CaseMedia.AsNoTracking()
            .SingleOrDefaultAsync(m =>
                m.CaseId == caseId &&
                m.Id == id &&
                m.Role == role &&
                m.Access == MediaAccess.PublicCase, cancellationToken);
    }
}
