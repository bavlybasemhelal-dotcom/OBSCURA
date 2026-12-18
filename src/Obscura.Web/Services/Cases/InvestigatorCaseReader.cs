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
    DateTimeOffset? PublishedAt,
    string CategorySlug,
    string CategoryNameEn,
    string CategoryNameAr,
    Guid? CoverMediaId,
    string CoverAltEn,
    string CoverAltAr,
    int StoryChapterCount,
    int LocationCount,
    int EvidenceCount,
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
    public async Task<IReadOnlyList<PublicCategoryDto>> GetCategoriesAsync(CancellationToken cancellationToken = default) =>
        await db.Categories.AsNoTracking()
            .OrderBy(c => c.NameEn)
            .Select(c => new PublicCategoryDto(c.Id, c.Slug, c.NameEn, c.NameAr))
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<PublicCaseCardDto>> GetPublishedCasesAsync(
        string? search = null,
        string? categorySlug = null,
        CaseDifficulty? difficulty = null,
        int? limit = null,
        CancellationToken cancellationToken = default)
    {
        var query = db.Cases.AsNoTracking()
            .Where(c => c.Status == CaseStatus.Published);

        if (!string.IsNullOrWhiteSpace(categorySlug))
        {
            var normalizedCat = categorySlug.Trim().ToLowerInvariant();
            var catId = await db.Categories.AsNoTracking()
                .Where(c => c.Slug == normalizedCat)
                .Select(c => (Guid?)c.Id)
                .SingleOrDefaultAsync(cancellationToken);

            if (catId is null)
            {
                return [];
            }

            query = query.Where(c => c.CategoryId == catId.Value);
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

        var ordered = query
            .OrderByDescending(c => c.PublishedAt)
            .ThenBy(c => c.TitleEn);

        var cases = limit.HasValue
            ? await ordered.Take(limit.Value).ToListAsync(cancellationToken)
            : await ordered.ToListAsync(cancellationToken);

        if (cases.Count == 0)
        {
            return [];
        }

        var caseIds = cases.Select(c => c.Id).ToArray();
        var catIds = cases.Where(c => c.CategoryId.HasValue).Select(c => c.CategoryId!.Value).Distinct().ToArray();

        var categories = await db.Categories.AsNoTracking()
            .Where(c => catIds.Contains(c.Id))
            .ToDictionaryAsync(c => c.Id, cancellationToken);

        var covers = await db.CaseMedia.AsNoTracking()
            .Where(m => caseIds.Contains(m.CaseId) && m.Role == MediaRole.Cover && m.Access == MediaAccess.PublicCase)
            .ToDictionaryAsync(m => (m.CaseId, m.Id), cancellationToken);

        var storyCounts = await db.StoryChapters.AsNoTracking()
            .Where(x => caseIds.Contains(x.CaseId))
            .GroupBy(x => x.CaseId)
            .Select(g => new { g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.Key, x => x.Count, cancellationToken);

        var locationCounts = await db.Locations.AsNoTracking()
            .Where(x => caseIds.Contains(x.CaseId))
            .GroupBy(x => x.CaseId)
            .Select(g => new { g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.Key, x => x.Count, cancellationToken);

        var evidenceCounts = await db.Evidence.AsNoTracking()
            .Where(x => caseIds.Contains(x.CaseId))
            .GroupBy(x => x.CaseId)
            .Select(g => new { g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.Key, x => x.Count, cancellationToken);

        var objectiveCounts = await db.Objectives.AsNoTracking()
            .Where(x => caseIds.Contains(x.CaseId))
            .GroupBy(x => x.CaseId)
            .Select(g => new { g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.Key, x => x.Count, cancellationToken);

        return cases.Select(c =>
        {
            var cat = c.CategoryId is Guid cid && categories.TryGetValue(cid, out var foundCat) ? foundCat : null;
            var cover = c.CoverMediaId is Guid mid && covers.TryGetValue((c.Id, mid), out var foundCover) ? foundCover : null;
            return new PublicCaseCardDto(
                c.Id,
                c.Code,
                c.Slug,
                c.TitleEn,
                c.TitleAr,
                c.SummaryEn,
                c.SummaryAr,
                c.Difficulty,
                c.Revision,
                c.PublishedAt,
                cat?.Slug ?? "",
                cat?.NameEn ?? "",
                cat?.NameAr ?? "",
                cover?.Id,
                cover?.AltEn ?? "",
                cover?.AltAr ?? "",
                storyCounts.GetValueOrDefault(c.Id),
                locationCounts.GetValueOrDefault(c.Id),
                evidenceCounts.GetValueOrDefault(c.Id),
                objectiveCounts.GetValueOrDefault(c.Id));
        }).ToList();
    }

    public async Task<CaseStoryResult?> GetStoryAsync(string slug, int chapterNumber, CancellationToken cancellationToken = default)
    {
        var published = await FindPublishedCaseAsync(slug, cancellationToken);
        if (published is null)
        {
            return null;
        }

        var header = await BuildHeaderAsync(published, cancellationToken);
        var chapters = await db.StoryChapters.AsNoTracking()
            .Where(x => x.CaseId == published.Id)
            .OrderBy(x => x.Order)
            .ToListAsync(cancellationToken);

        if (chapters.Count == 0)
        {
            return new CaseStoryResult(header, null, ChapterOutOfRange: false);
        }

        if (chapterNumber < 1 || chapterNumber > chapters.Count)
        {
            return new CaseStoryResult(header, null, ChapterOutOfRange: true);
        }

        var current = chapters[chapterNumber - 1];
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
                chapters.Count,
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
        var published = await FindPublishedCaseAsync(slug, cancellationToken);
        if (published is null)
        {
            return null;
        }

        var media = await db.CaseMedia.AsNoTracking()
            .SingleOrDefaultAsync(m =>
                m.CaseId == published.Id &&
                m.Id == mediaId &&
                m.Access == MediaAccess.PublicCase &&
                m.Role != MediaRole.Ending, cancellationToken);

        return media is null
            ? null
            : new PublicMediaFileDto(published.Id, media.StorageName, media.ContentType);
    }

    private async Task<CaseFile?> FindPublishedCaseAsync(string slug, CancellationToken cancellationToken)
    {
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
