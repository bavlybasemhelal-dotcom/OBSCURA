using Microsoft.EntityFrameworkCore;
using Obscura.Web.Data;
using Obscura.Web.Models.Cases;

namespace Obscura.Web.Services.Cases;

public sealed record PublicConditionRowDto(
    ConditionKind Kind,
    Guid? EvidenceId,
    Guid? EvidenceDetailId,
    Guid? InterviewQuestionId,
    Guid? PuzzleId,
    Guid? ContradictionRuleId,
    Guid? LocationId,
    Guid? ObjectiveId,
    Guid? ComparisonRuleId,
    int? MinimumCount);

public sealed record PublicConditionGroupDto(
    Guid Id,
    ConditionMode Mode,
    IReadOnlyList<PublicConditionRowDto> Conditions);

public sealed record PublicEffectDto(
    Guid Id,
    EffectTrigger Trigger,
    Guid? SceneHotspotId,
    Guid? SourceDetailId,
    Guid? SourceQuestionId,
    Guid? PuzzleId,
    Guid? ComparisonRuleId,
    Guid? ContradictionRuleId,
    Guid? ConditionGroupId,
    EffectTarget Target,
    Guid? EvidenceId,
    Guid? EvidenceDetailId,
    Guid? InterviewQuestionId,
    Guid? LocationId,
    Guid? ObjectiveId);

public sealed record PublicRuleObjectiveDto(
    Guid Id,
    string Key,
    string LabelEn,
    string LabelAr,
    bool IsRequired,
    Guid? ConditionGroupId);

public sealed record SceneLocationDto(
    Guid Id,
    string Key,
    int Order,
    string TitleEn,
    string TitleAr,
    string? DescriptionEn,
    string? DescriptionAr,
    Guid? PanoramaMediaId,
    string PanoramaAltEn,
    string PanoramaAltAr,
    decimal? MapX,
    decimal? MapY,
    bool StartsAccessible,
    Guid? ConditionGroupId);

public sealed record SceneHotspotDto(
    Guid Id,
    Guid LocationId,
    string Key,
    decimal X,
    decimal Y,
    string LabelEn,
    string LabelAr,
    string ObservationEn,
    string ObservationAr,
    Guid? EvidenceId,
    Guid? ConditionGroupId);

public sealed record SceneEvidenceLinkDto(
    Guid Id,
    string Key,
    string NameEn,
    string NameAr,
    EvidenceKind Kind,
    bool StartsAvailable,
    Guid? ConditionGroupId);

public sealed record SceneExplorerDto(
    PublicCaseHeaderDto Case,
    int StoryChapterCount,
    string? RequestedLocationKey,
    bool HasMap,
    IReadOnlyList<SceneLocationDto> Locations,
    IReadOnlyList<SceneHotspotDto> Hotspots,
    IReadOnlyList<SceneEvidenceLinkDto> EvidenceIndex,
    IReadOnlyList<PublicConditionGroupDto> ConditionGroups,
    IReadOnlyList<PublicEffectDto> Effects,
    IReadOnlyList<PublicRuleObjectiveDto> Objectives);

public sealed record CaseMapDto(
    PublicCaseHeaderDto Case,
    int StoryChapterCount,
    Guid? MapMediaId,
    string MapAltEn,
    string MapAltAr,
    IReadOnlyList<SceneLocationDto> Locations,
    IReadOnlyList<SceneEvidenceLinkDto> EvidenceIndex,
    IReadOnlyList<PublicConditionGroupDto> ConditionGroups,
    IReadOnlyList<PublicEffectDto> Effects,
    IReadOnlyList<PublicRuleObjectiveDto> Objectives);

public sealed record PublicEvidenceDetailDto(
    Guid Id,
    Guid EvidenceId,
    Guid EvidencePageId,
    string Key,
    decimal X,
    decimal Y,
    string LabelEn,
    string LabelAr,
    string DescriptionEn,
    string DescriptionAr,
    EvidenceTools RequiredTool,
    Guid? ConditionGroupId,
    Guid? LinkedEvidenceId,
    Guid? DetailMediaId,
    bool DetailMediaNeedsInspection,
    string DetailMediaAltEn,
    string DetailMediaAltAr,
    decimal? CropX,
    decimal? CropY,
    decimal? CropWidth,
    decimal? CropHeight);

public sealed record PublicEvidencePageDto(
    Guid Id,
    Guid EvidenceId,
    int Order,
    EvidencePageRole Role,
    Guid? MediaId,
    bool MediaNeedsInspection,
    string MediaAltEn,
    string MediaAltAr,
    string? TranscriptionEn,
    string? TranscriptionAr,
    int SupportedTools,
    IReadOnlyList<PublicEvidenceDetailDto> Details);

public sealed record PublicEvidenceItemDto(
    Guid Id,
    string Key,
    int Order,
    EvidenceKind Kind,
    string NameEn,
    string NameAr,
    string? DescriptionEn,
    string? DescriptionAr,
    bool StartsAvailable,
    Guid? ConditionGroupId,
    Guid? ThumbnailMediaId,
    string ThumbnailAltEn,
    string ThumbnailAltAr,
    IReadOnlyList<PublicEvidencePageDto> Pages);

public sealed record EvidenceViewerDto(
    PublicCaseHeaderDto Case,
    int StoryChapterCount,
    string? RequestedEvidenceKey,
    IReadOnlyList<PublicEvidenceItemDto> Evidence,
    IReadOnlyList<PublicConditionGroupDto> ConditionGroups,
    IReadOnlyList<PublicEffectDto> Effects,
    IReadOnlyList<PublicRuleObjectiveDto> Objectives);

public sealed record EvidenceBoardCardDto(
    Guid Id,
    string Key,
    int Order,
    EvidenceKind Kind,
    string NameEn,
    string NameAr,
    string? DescriptionEn,
    string? DescriptionAr,
    bool StartsAvailable,
    Guid? ConditionGroupId,
    Guid? ThumbnailMediaId,
    string ThumbnailAltEn,
    string ThumbnailAltAr);

public sealed record EvidenceBoardDto(
    PublicCaseHeaderDto Case,
    int StoryChapterCount,
    IReadOnlyList<EvidenceBoardCardDto> Evidence,
    IReadOnlyList<PublicConditionGroupDto> ConditionGroups,
    IReadOnlyList<PublicEffectDto> Effects,
    IReadOnlyList<PublicRuleObjectiveDto> Objectives);

public sealed class InvestigationEngineReader(ApplicationDbContext db)
{
    private Guid? _adminPlaytestCaseId;

    internal void EnableAdminPlaytestForCase(Guid caseId) => _adminPlaytestCaseId = caseId;

    public async Task<SceneExplorerDto?> GetSceneExplorerAsync(string slug, string? locationKey,
        CancellationToken cancellationToken = default)
    {
        var published = await FindPublishedCaseAsync(slug, cancellationToken);
        if (published is null) return null;

        var header = await BuildHeaderAsync(published, cancellationToken);
        var storyCount = await db.StoryChapters.AsNoTracking().CountAsync(x => x.CaseId == published.Id, cancellationToken);
        var locations = await LoadLocationsAsync(published.Id, cancellationToken);
        var requestedLocationKey = locationKey?.Trim().ToLowerInvariant();
        if (!string.IsNullOrEmpty(requestedLocationKey) && !locations.Any(l => l.Key == requestedLocationKey))
        {
            return null;
        }

        var hotspots = await db.SceneHotspots.AsNoTracking()
            .Where(x => x.CaseId == published.Id)
            .OrderBy(x => x.Key)
            .Select(x => new SceneHotspotDto(
                x.Id, x.LocationId, x.Key, x.X, x.Y,
                x.LabelEn, x.LabelAr, x.ObservationEn, x.ObservationAr,
                x.EvidenceId, x.ConditionGroupId))
            .ToListAsync(cancellationToken);

        var evidence = await LoadEvidenceIndexAsync(published.Id, cancellationToken);

        var groups = await LoadConditionGroupsAsync(published.Id, cancellationToken);
        var effects = await LoadEffectsAsync(published.Id, cancellationToken);
        var objectives = await LoadObjectivesAsync(published.Id, cancellationToken);

        var hasMap = published.MapMediaId is Guid mapId && await db.CaseMedia.AsNoTracking()
            .AnyAsync(m => m.CaseId == published.Id && m.Id == mapId && m.Role == MediaRole.Map && m.Access == MediaAccess.PublicCase, cancellationToken);

        return new SceneExplorerDto(
            header,
            storyCount,
            requestedLocationKey,
            hasMap,
            locations,
            hotspots,
            evidence,
            groups,
            effects,
            objectives);
    }

    public async Task<CaseMapDto?> GetCaseMapAsync(string slug, CancellationToken cancellationToken = default)
    {
        var published = await FindPublishedCaseAsync(slug, cancellationToken);
        if (published is null) return null;

        var header = await BuildHeaderAsync(published, cancellationToken);
        var storyCount = await db.StoryChapters.AsNoTracking().CountAsync(x => x.CaseId == published.Id, cancellationToken);
        var locations = await LoadLocationsAsync(published.Id, cancellationToken);
        var groups = await LoadConditionGroupsAsync(published.Id, cancellationToken);
        var effects = await LoadEffectsAsync(published.Id, cancellationToken);

        CaseMedia? mapMedia = null;
        if (published.MapMediaId is Guid mapId)
        {
            mapMedia = await db.CaseMedia.AsNoTracking()
                .SingleOrDefaultAsync(m => m.CaseId == published.Id && m.Id == mapId && m.Role == MediaRole.Map && m.Access == MediaAccess.PublicCase, cancellationToken);
        }

        return new CaseMapDto(
            header,
            storyCount,
            mapMedia?.Id,
            mapMedia?.AltEn ?? "",
            mapMedia?.AltAr ?? "",
            locations,
            await LoadEvidenceIndexAsync(published.Id, cancellationToken),
            groups,
            effects,
            await LoadObjectivesAsync(published.Id, cancellationToken));
    }

    public async Task<EvidenceViewerDto?> GetEvidenceViewerAsync(string slug, string? evidenceKey,
        CancellationToken cancellationToken = default)
    {
        var published = await FindPublishedCaseAsync(slug, cancellationToken);
        if (published is null) return null;

        var header = await BuildHeaderAsync(published, cancellationToken);
        var storyCount = await db.StoryChapters.AsNoTracking().CountAsync(x => x.CaseId == published.Id, cancellationToken);

        var mediaMap = await db.CaseMedia.AsNoTracking()
            .Where(m => m.CaseId == published.Id
                && (m.Role == MediaRole.Evidence || m.Role == MediaRole.Detail)
                && (m.Access == MediaAccess.PublicCase || m.Access == MediaAccess.LockedDetail))
            .ToDictionaryAsync(m => m.Id, cancellationToken);

        var evidenceRows = await db.Evidence.AsNoTracking()
            .Where(x => x.CaseId == published.Id)
            .OrderBy(x => x.Order)
            .ToListAsync(cancellationToken);
        var requestedEvidenceKey = evidenceKey?.Trim().ToLowerInvariant();
        if (!string.IsNullOrEmpty(requestedEvidenceKey) && !evidenceRows.Any(e => e.Key == requestedEvidenceKey))
        {
            return null;
        }

        var pages = await db.EvidencePages.AsNoTracking()
            .Where(x => x.CaseId == published.Id)
            .OrderBy(x => x.Order)
            .ToListAsync(cancellationToken);

        var details = await db.EvidenceDetails.AsNoTracking()
            .Where(x => x.CaseId == published.Id)
            .OrderBy(x => x.Key)
            .ToListAsync(cancellationToken);

        var detailsByPage = details.ToLookup(d => d.EvidencePageId);
        var pagesByEvidence = pages.ToLookup(p => p.EvidenceId);

        var evidenceItems = evidenceRows.Select(ev =>
        {
            var evPages = pagesByEvidence[ev.Id].Select(pg =>
            {
                var pgMedia = pg.MediaId is Guid mid && mediaMap.TryGetValue(mid, out var found) && found.Role == MediaRole.Evidence ? found : null;
                var pgDetails = detailsByPage[pg.Id].Select(d =>
                {
                    var dMedia = d.DetailMediaId is Guid dmid && mediaMap.TryGetValue(dmid, out var df) && df.Role == MediaRole.Detail ? df : null;
                    return new PublicEvidenceDetailDto(
                        d.Id, d.EvidenceId, d.EvidencePageId, d.Key, d.X, d.Y,
                        d.LabelEn, d.LabelAr, d.DescriptionEn, d.DescriptionAr,
                        d.RequiredTool, d.ConditionGroupId, d.LinkedEvidenceId,
                        dMedia?.Id, dMedia?.Access == MediaAccess.LockedDetail, dMedia?.AltEn ?? "", dMedia?.AltAr ?? "",
                        d.CropX, d.CropY, d.CropWidth, d.CropHeight);
                }).ToList();

                return new PublicEvidencePageDto(
                    pg.Id, pg.EvidenceId, pg.Order, pg.Role,
                    pgMedia?.Id, pgMedia?.Access == MediaAccess.LockedDetail, pgMedia?.AltEn ?? "", pgMedia?.AltAr ?? "",
                    pg.TranscriptionEn, pg.TranscriptionAr,
                    (int)pg.SupportedTools, pgDetails);
            }).ToList();

            var firstPage = evPages.FirstOrDefault(p => p.MediaId.HasValue && !p.MediaNeedsInspection);
            return new PublicEvidenceItemDto(
                ev.Id, ev.Key, ev.Order, ev.Kind,
                ev.NameEn, ev.NameAr, ev.DescriptionEn, ev.DescriptionAr,
                ev.StartsAvailable, ev.ConditionGroupId,
                firstPage?.MediaId, firstPage?.MediaAltEn ?? "", firstPage?.MediaAltAr ?? "",
                evPages);
        }).ToList();

        var groups = await LoadConditionGroupsAsync(published.Id, cancellationToken);
        var effects = await LoadEffectsAsync(published.Id, cancellationToken);
        var objectives = await LoadObjectivesAsync(published.Id, cancellationToken);

        return new EvidenceViewerDto(
            header,
            storyCount,
            requestedEvidenceKey,
            evidenceItems,
            groups,
            effects,
            objectives);
    }

    public async Task<EvidenceBoardDto?> GetEvidenceBoardAsync(string slug, CancellationToken cancellationToken = default)
    {
        var published = await FindPublishedCaseAsync(slug, cancellationToken);
        if (published is null) return null;

        var header = await BuildHeaderAsync(published, cancellationToken);
        var storyCount = await db.StoryChapters.AsNoTracking().CountAsync(x => x.CaseId == published.Id, cancellationToken);

        var evMedia = await db.CaseMedia.AsNoTracking()
            .Where(m => m.CaseId == published.Id && m.Role == MediaRole.Evidence
                && m.Access == MediaAccess.PublicCase)
            .ToDictionaryAsync(m => m.Id, cancellationToken);

        var firstPageByEvidence = (await db.EvidencePages.AsNoTracking()
            .Where(p => p.CaseId == published.Id && p.MediaId != null
                && db.CaseMedia.Any(m => m.CaseId == p.CaseId && m.Id == p.MediaId
                    && m.Role == MediaRole.Evidence && m.Access == MediaAccess.PublicCase))
            .OrderBy(p => p.Order)
            .Select(p => new { p.EvidenceId, p.MediaId })
            .ToListAsync(cancellationToken))
            .GroupBy(p => p.EvidenceId)
            .ToDictionary(g => g.Key, g => g.First().MediaId);

        var evidenceRows = await db.Evidence.AsNoTracking()
            .Where(x => x.CaseId == published.Id)
            .OrderBy(x => x.Order)
            .ToListAsync(cancellationToken);

        var cards = evidenceRows.Select(ev =>
        {
            CaseMedia? thumb = firstPageByEvidence.TryGetValue(ev.Id, out var mid) && mid is Guid id && evMedia.TryGetValue(id, out var found)
                ? found : null;
            return new EvidenceBoardCardDto(
                ev.Id, ev.Key, ev.Order, ev.Kind,
                ev.NameEn, ev.NameAr, ev.DescriptionEn, ev.DescriptionAr,
                ev.StartsAvailable, ev.ConditionGroupId,
                thumb?.Id, thumb?.AltEn ?? "", thumb?.AltAr ?? "");
        }).ToList();

        var groups = await LoadConditionGroupsAsync(published.Id, cancellationToken);
        var effects = await LoadEffectsAsync(published.Id, cancellationToken);

        return new EvidenceBoardDto(header, storyCount, cards, groups, effects,
            await LoadObjectivesAsync(published.Id, cancellationToken));
    }

    private Task<List<SceneEvidenceLinkDto>> LoadEvidenceIndexAsync(Guid caseId, CancellationToken cancellationToken) =>
        db.Evidence.AsNoTracking()
            .Where(x => x.CaseId == caseId)
            .OrderBy(x => x.Order)
            .Select(x => new SceneEvidenceLinkDto(
                x.Id, x.Key, x.NameEn, x.NameAr, x.Kind, x.StartsAvailable, x.ConditionGroupId))
            .ToListAsync(cancellationToken);

    private async Task<List<SceneLocationDto>> LoadLocationsAsync(Guid caseId, CancellationToken cancellationToken)
    {
        var panoramas = await db.CaseMedia.AsNoTracking()
            .Where(m => m.CaseId == caseId && m.Role == MediaRole.Panorama && m.Access == MediaAccess.PublicCase)
            .ToDictionaryAsync(m => m.Id, cancellationToken);

        var rows = await db.Locations.AsNoTracking()
            .Where(x => x.CaseId == caseId)
            .OrderBy(x => x.Order)
            .ToListAsync(cancellationToken);

        return rows.Select(l =>
        {
            var pano = l.PanoramaMediaId is Guid pid && panoramas.TryGetValue(pid, out var m) ? m : null;
            return new SceneLocationDto(
                l.Id, l.Key, l.Order, l.TitleEn, l.TitleAr, l.DescriptionEn, l.DescriptionAr,
                pano?.Id, pano?.AltEn ?? "", pano?.AltAr ?? "",
                l.MapX, l.MapY, l.StartsAccessible, l.ConditionGroupId);
        }).ToList();
    }

    private async Task<List<PublicConditionGroupDto>> LoadConditionGroupsAsync(Guid caseId, CancellationToken cancellationToken)
    {
        var groups = await db.ConditionGroups.AsNoTracking()
            .Where(x => x.CaseId == caseId)
            .ToListAsync(cancellationToken);

        var conditions = (await db.CaseConditions.AsNoTracking()
            .Where(x => x.CaseId == caseId)
            .OrderBy(x => x.Order)
            .ToListAsync(cancellationToken))
            .ToLookup(c => c.ConditionGroupId);

        return groups.Select(g => new PublicConditionGroupDto(
            g.Id,
            g.Mode,
            conditions[g.Id].Select(c => new PublicConditionRowDto(
                c.Kind, c.EvidenceId, c.EvidenceDetailId, c.InterviewQuestionId,
                c.PuzzleId, c.ContradictionRuleId, c.LocationId, c.ObjectiveId,
                c.ComparisonRuleId, c.MinimumCount)).ToList())).ToList();
    }

    private async Task<List<PublicEffectDto>> LoadEffectsAsync(Guid caseId, CancellationToken cancellationToken) =>
        await db.CaseEffects.AsNoTracking()
            .Where(x => x.CaseId == caseId)
            .Select(x => new PublicEffectDto(
                x.Id, x.Trigger, x.SceneHotspotId, x.SourceDetailId, x.SourceQuestionId,
                x.PuzzleId, x.ComparisonRuleId, x.ContradictionRuleId, x.ConditionGroupId,
                x.Target, x.EvidenceId, x.EvidenceDetailId, x.InterviewQuestionId, x.LocationId, x.ObjectiveId))
            .ToListAsync(cancellationToken);

    private async Task<List<PublicRuleObjectiveDto>> LoadObjectivesAsync(Guid caseId, CancellationToken cancellationToken) =>
        await db.Objectives.AsNoTracking()
            .Where(x => x.CaseId == caseId)
            .OrderBy(x => x.Order)
            .Select(x => new PublicRuleObjectiveDto(x.Id, x.Key, x.LabelEn, x.LabelAr, x.IsRequired, x.ConditionGroupId))
            .ToListAsync(cancellationToken);

    private async Task<CaseFile?> FindPublishedCaseAsync(string slug, CancellationToken cancellationToken)
    {
        if (_adminPlaytestCaseId is Guid playtestId)
        {
            return await db.Cases.AsNoTracking()
                .SingleOrDefaultAsync(c => c.Id == playtestId, cancellationToken);
        }

        if (string.IsNullOrWhiteSpace(slug)) return null;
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
            caseFile.Id, caseFile.Code, caseFile.Slug,
            caseFile.TitleEn, caseFile.TitleAr, caseFile.Difficulty, caseFile.Revision,
            category?.NameEn ?? "", category?.NameAr ?? "");
    }
}
