using Microsoft.EntityFrameworkCore;
using Obscura.Web.Data;
using Obscura.Web.Models.Cases;

namespace Obscura.Web.Services.Cases;

public sealed record DeductionWorkspaceDto(
    PublicCaseHeaderDto Case,
    int StoryChapterCount,
    int SuspectWeight,
    int MotiveWeight,
    int EvidenceWeight,
    int HintsWeight,
    IReadOnlyList<PublicSuspectProfileDto> Suspects,
    IReadOnlyList<PublicMotiveOptionDto> Motives,
    IReadOnlyList<SceneEvidenceLinkDto> EvidenceIndex,
    IReadOnlyList<PublicConditionGroupDto> ConditionGroups,
    IReadOnlyList<PublicEffectDto> Effects,
    IReadOnlyList<PublicRuleObjectiveDto> Objectives);

public sealed record EndingChapterViewDto(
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

public sealed record CaseReconstructionDto(
    PublicCaseHeaderDto Case,
    int StoryChapterCount,
    EndingChapterViewDto Chapter,
    string Ticket);

public sealed record DebriefProofItemDto(
    Guid Id,
    string NameEn,
    string NameAr,
    bool IsRequired);

public sealed record CaseDebriefDto(
    PublicCaseHeaderDto Case,
    int StoryChapterCount,
    int EndingChapterCount,
    int TotalLocations,
    int TotalEvidence,
    int TotalDetails,
    int TotalQuestions,
    int TotalPuzzles,
    int TotalHints,
    int TotalObjectives,
    SolutionTicketPayload VerifiedScore,
    string OfficialCulpritEn,
    string OfficialCulpritAr,
    string OfficialMotiveEn,
    string OfficialMotiveAr,
    string OfficialExplanationEn,
    string OfficialExplanationAr,
    IReadOnlyList<DebriefProofItemDto> OfficialProof,
    IReadOnlyList<PublicRuleObjectiveDto> Objectives,
    string Ticket);

public enum DeductionRequestStatus
{
    Ok = 0,
    NotFound = 1,
    InvalidInput = 2,
    MissingSolution = 3
}

public sealed record EvaluateDeductionResult(
    DeductionRequestStatus Status,
    DeductionEvaluationOutcome? Outcome,
    string? Ticket);

/// <summary>
/// Strictly read-only (AsNoTracking) service for final deduction evaluation, ticket-gated ending
/// reconstruction, debrief report, and authorized private ending media streaming.
/// Never writes gameplay rows to PostgreSQL.
/// </summary>
public sealed class CaseResultsService(
    ApplicationDbContext db,
    SolutionAccessTicketService tickets)
{
    public Task<DeductionWorkspaceDto?> GetPublishedDeductionAsync(string slug, CancellationToken cancellationToken = default) =>
        GetDeductionInternalAsync(slug, caseId: null, allowDraft: false, cancellationToken);

    public Task<DeductionWorkspaceDto?> GetPlaytestDeductionAsync(Guid caseId, CancellationToken cancellationToken = default) =>
        GetDeductionInternalAsync(slug: null, caseId, allowDraft: true, cancellationToken);

    public Task<EvaluateDeductionResult> EvaluatePublishedDeductionAsync(
        string slug,
        string userId,
        Guid characterId,
        Guid motiveOptionId,
        Guid[]? evidenceIds,
        int revision,
        int hintCount,
        int hintCostUsed,
        CancellationToken cancellationToken = default) =>
        EvaluateInternalAsync(slug, caseId: null, allowDraft: false, userId, isAdminPlaytest: false,
            characterId, motiveOptionId, evidenceIds, revision, hintCount, hintCostUsed, cancellationToken);

    public Task<EvaluateDeductionResult> EvaluatePlaytestDeductionAsync(
        Guid caseId,
        string adminUserId,
        Guid characterId,
        Guid motiveOptionId,
        Guid[]? evidenceIds,
        int revision,
        int hintCount,
        int hintCostUsed,
        CancellationToken cancellationToken = default) =>
        EvaluateInternalAsync(slug: null, caseId, allowDraft: true, adminUserId, isAdminPlaytest: true,
            characterId, motiveOptionId, evidenceIds, revision, hintCount, hintCostUsed, cancellationToken);

    public Task<(CaseReconstructionDto? Data, bool Forbidden, bool OutOfRange)> GetPublishedReconstructionAsync(
        string slug, string userId, string? ticket, int chapterNumber, CancellationToken cancellationToken = default) =>
        GetReconstructionInternalAsync(slug, caseId: null, allowDraft: false, userId, isAdminPlaytest: false, ticket, chapterNumber, cancellationToken);

    public Task<(CaseReconstructionDto? Data, bool Forbidden, bool OutOfRange)> GetPlaytestReconstructionAsync(
        Guid caseId, string adminUserId, string? ticket, int chapterNumber, CancellationToken cancellationToken = default) =>
        GetReconstructionInternalAsync(slug: null, caseId, allowDraft: true, adminUserId, isAdminPlaytest: true, ticket, chapterNumber, cancellationToken);

    public Task<(CaseDebriefDto? Data, bool Forbidden)> GetPublishedDebriefAsync(
        string slug, string userId, string? ticket, CancellationToken cancellationToken = default) =>
        GetDebriefInternalAsync(slug, caseId: null, allowDraft: false, userId, isAdminPlaytest: false, ticket, cancellationToken);

    public Task<(CaseDebriefDto? Data, bool Forbidden)> GetPlaytestDebriefAsync(
        Guid caseId, string adminUserId, string? ticket, CancellationToken cancellationToken = default) =>
        GetDebriefInternalAsync(slug: null, caseId, allowDraft: true, adminUserId, isAdminPlaytest: true, ticket, cancellationToken);

    public async Task<bool> CanPlayPublishedCompletionAsync(
        string slug, string userId, string? ticket, CancellationToken cancellationToken)
    {
        var caseFile = await FindCaseAsync(slug, caseId: null, allowDraft: false, cancellationToken);
        return caseFile is not null
            && tickets.TryValidate(ticket, userId, caseFile.Id, caseFile.Revision, expectedAdminPlaytest: false, out _);
    }

    public Task<(PublicMediaFileDto? Media, bool Forbidden)> GetAuthorizedEndingMediaAsync(
        string? slug, Guid? caseId, bool allowDraft, string userId, bool isAdminPlaytest,
        Guid mediaId, string? ticket, CancellationToken cancellationToken = default) =>
        GetEndingMediaInternalAsync(slug, caseId, allowDraft, userId, isAdminPlaytest, mediaId, ticket, cancellationToken);

    private async Task<DeductionWorkspaceDto?> GetDeductionInternalAsync(
        string? slug, Guid? caseId, bool allowDraft, CancellationToken cancellationToken)
    {
        var caseFile = await FindCaseAsync(slug, caseId, allowDraft, cancellationToken);
        if (caseFile is null) return null;

        var header = await BuildHeaderAsync(caseFile, cancellationToken);
        var storyCount = await db.StoryChapters.AsNoTracking().CountAsync(x => x.CaseId == caseFile.Id, cancellationToken);
        var settings = await db.EvaluationSettings.AsNoTracking().SingleOrDefaultAsync(x => x.CaseId == caseFile.Id, cancellationToken);

        var portraits = await db.CaseMedia.AsNoTracking()
            .Where(m => m.CaseId == caseFile.Id && m.Role == MediaRole.Portrait && m.Access == MediaAccess.PublicCase)
            .ToDictionaryAsync(m => m.Id, cancellationToken);

        var characters = await db.Characters.AsNoTracking()
            .Where(x => x.CaseId == caseFile.Id)
            .OrderBy(x => x.Order)
            .ToListAsync(cancellationToken);

        var suspects = characters.Select(c =>
        {
            var p = c.PortraitMediaId is Guid pid && portraits.TryGetValue(pid, out var m) ? m : null;
            return new PublicSuspectProfileDto(
                c.Id, c.Key, c.Order, c.NameEn, c.NameAr, c.RoleEn, c.RoleAr,
                c.BackgroundEn, c.BackgroundAr, c.PotentialMotiveEn, c.PotentialMotiveAr,
                p?.Id, p?.AltEn ?? "", p?.AltAr ?? "", 0);
        }).ToList();

        var motives = await db.MotiveOptions.AsNoTracking()
            .Where(x => x.CaseId == caseFile.Id)
            .OrderBy(x => x.Order)
            .Select(x => new PublicMotiveOptionDto(x.Id, x.Key, x.Order, x.TextEn, x.TextAr))
            .ToListAsync(cancellationToken);

        var evidence = await db.Evidence.AsNoTracking()
            .Where(x => x.CaseId == caseFile.Id)
            .OrderBy(x => x.Order)
            .Select(x => new SceneEvidenceLinkDto(
                x.Id, x.Key, x.NameEn, x.NameAr, x.Kind, x.StartsAvailable, x.ConditionGroupId))
            .ToListAsync(cancellationToken);

        var groups = await LoadConditionGroupsAsync(caseFile.Id, cancellationToken);
        var effects = await LoadEffectsAsync(caseFile.Id, cancellationToken);
        var objectives = await LoadObjectivesAsync(caseFile.Id, cancellationToken);

        // Private CaseSolution / SolutionEvidence / EndingChapters are intentionally never queried here.
        return new DeductionWorkspaceDto(
            header,
            storyCount,
            settings?.SuspectWeight ?? 40,
            settings?.MotiveWeight ?? 20,
            settings?.EvidenceWeight ?? 30,
            settings?.HintsWeight ?? 10,
            suspects,
            motives,
            evidence,
            groups,
            effects,
            objectives);
    }

    private async Task<EvaluateDeductionResult> EvaluateInternalAsync(
        string? slug,
        Guid? caseId,
        bool allowDraft,
        string userId,
        bool isAdminPlaytest,
        Guid characterId,
        Guid motiveOptionId,
        Guid[]? evidenceIds,
        int revision,
        int hintCount,
        int hintCostUsed,
        CancellationToken cancellationToken)
    {
        var caseFile = await FindCaseAsync(slug, caseId, allowDraft, cancellationToken);
        if (caseFile is null)
        {
            return new EvaluateDeductionResult(DeductionRequestStatus.NotFound, null, null);
        }

        if (caseFile.Revision != revision
            || characterId == Guid.Empty
            || motiveOptionId == Guid.Empty
            || evidenceIds is null
            || evidenceIds.Length == 0
            || evidenceIds.Length > 100
            || evidenceIds.Any(id => id == Guid.Empty))
        {
            return new EvaluateDeductionResult(DeductionRequestStatus.InvalidInput, null, null);
        }

        // Reject duplicate evidence IDs explicitly (Q15).
        var distinctEvidence = evidenceIds.Distinct().ToArray();
        if (distinctEvidence.Length != evidenceIds.Length)
        {
            return new EvaluateDeductionResult(DeductionRequestStatus.InvalidInput, null, null);
        }

        // Strictly validate all submitted IDs belong to this exact case (reject foreign/cross-case IDs).
        var characterValid = await db.Characters.AsNoTracking()
            .AnyAsync(c => c.CaseId == caseFile.Id && c.Id == characterId, cancellationToken);
        var motiveValid = await db.MotiveOptions.AsNoTracking()
            .AnyAsync(m => m.CaseId == caseFile.Id && m.Id == motiveOptionId, cancellationToken);
        var validEvidenceCount = await db.Evidence.AsNoTracking()
            .CountAsync(e => e.CaseId == caseFile.Id && distinctEvidence.Contains(e.Id), cancellationToken);

        if (!characterValid || !motiveValid || validEvidenceCount != distinctEvidence.Length)
        {
            return new EvaluateDeductionResult(DeductionRequestStatus.InvalidInput, null, null);
        }

        var solution = await db.CaseSolutions.AsNoTracking()
            .SingleOrDefaultAsync(s => s.CaseId == caseFile.Id, cancellationToken);
        if (solution is null || !solution.CorrectCharacterId.HasValue || !solution.CorrectMotiveOptionId.HasValue)
        {
            return new EvaluateDeductionResult(DeductionRequestStatus.MissingSolution, null, null);
        }

        var solutionEvidence = await db.SolutionEvidence.AsNoTracking()
            .Where(se => se.CaseId == caseFile.Id && se.CaseSolutionId == solution.Id)
            .ToListAsync(cancellationToken);
        var settings = await db.EvaluationSettings.AsNoTracking()
            .SingleOrDefaultAsync(s => s.CaseId == caseFile.Id, cancellationToken);

        var outcome = DeductionEvaluator.Evaluate(
            solution,
            solutionEvidence,
            settings,
            characterId,
            motiveOptionId,
            distinctEvidence,
            hintCount,
            hintCostUsed);

        string? ticket = null;
        if (outcome.IsCorrect)
        {
            ticket = tickets.Issue(userId, caseFile.Id, caseFile.Revision, isAdminPlaytest, outcome.Scores);
        }

        return new EvaluateDeductionResult(DeductionRequestStatus.Ok, outcome, ticket);
    }

    private async Task<(CaseReconstructionDto? Data, bool Forbidden, bool OutOfRange)> GetReconstructionInternalAsync(
        string? slug,
        Guid? caseId,
        bool allowDraft,
        string userId,
        bool isAdminPlaytest,
        string? ticket,
        int chapterNumber,
        CancellationToken cancellationToken)
    {
        var caseFile = await FindCaseAsync(slug, caseId, allowDraft, cancellationToken);
        if (caseFile is null)
        {
            return (null, false, false);
        }

        if (!tickets.TryValidate(ticket, userId, caseFile.Id, caseFile.Revision, isAdminPlaytest, out _))
        {
            return (null, true, false);
        }

        var chapters = await db.EndingChapters.AsNoTracking()
            .Where(x => x.CaseId == caseFile.Id)
            .OrderBy(x => x.Order)
            .ToListAsync(cancellationToken);

        if (chapters.Count == 0 || chapterNumber < 1 || chapterNumber > chapters.Count)
        {
            return (null, false, true);
        }

        var current = chapters[chapterNumber - 1];
        CaseMedia? media = null;
        if (current.MediaId is Guid mid)
        {
            media = await db.CaseMedia.AsNoTracking()
                .SingleOrDefaultAsync(m =>
                    m.CaseId == caseFile.Id && m.Id == mid
                    && m.Role == MediaRole.Ending && m.Access == MediaAccess.Solution, cancellationToken);
        }

        var header = await BuildHeaderAsync(caseFile, cancellationToken);
        var storyCount = await db.StoryChapters.AsNoTracking().CountAsync(x => x.CaseId == caseFile.Id, cancellationToken);

        return (new CaseReconstructionDto(
            header,
            storyCount,
            new EndingChapterViewDto(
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
            ticket!), false, false);
    }

    private async Task<(CaseDebriefDto? Data, bool Forbidden)> GetDebriefInternalAsync(
        string? slug,
        Guid? caseId,
        bool allowDraft,
        string userId,
        bool isAdminPlaytest,
        string? ticket,
        CancellationToken cancellationToken)
    {
        var caseFile = await FindCaseAsync(slug, caseId, allowDraft, cancellationToken);
        if (caseFile is null)
        {
            return (null, false);
        }

        if (!tickets.TryValidate(ticket, userId, caseFile.Id, caseFile.Revision, isAdminPlaytest, out var verified) || verified is null)
        {
            return (null, true);
        }

        var solution = await db.CaseSolutions.AsNoTracking()
            .SingleOrDefaultAsync(s => s.CaseId == caseFile.Id, cancellationToken);
        if (solution is null)
        {
            return (null, false);
        }

        var culprit = solution.CorrectCharacterId is Guid cid
            ? await db.Characters.AsNoTracking().SingleOrDefaultAsync(c => c.CaseId == caseFile.Id && c.Id == cid, cancellationToken)
            : null;
        var motive = solution.CorrectMotiveOptionId is Guid mid
            ? await db.MotiveOptions.AsNoTracking().SingleOrDefaultAsync(m => m.CaseId == caseFile.Id && m.Id == mid, cancellationToken)
            : null;

        var proofRows = await (from se in db.SolutionEvidence.AsNoTracking()
                               join ev in db.Evidence.AsNoTracking() on new { se.CaseId, se.EvidenceId } equals new { ev.CaseId, EvidenceId = ev.Id }
                               where se.CaseId == caseFile.Id && se.CaseSolutionId == solution.Id
                               orderby se.IsRequired descending, ev.Order
                               select new DebriefProofItemDto(ev.Id, ev.NameEn, ev.NameAr, se.IsRequired))
            .ToListAsync(cancellationToken);

        var header = await BuildHeaderAsync(caseFile, cancellationToken);
        var objectives = await LoadObjectivesAsync(caseFile.Id, cancellationToken);

        return (new CaseDebriefDto(
            header,
            await db.StoryChapters.AsNoTracking().CountAsync(x => x.CaseId == caseFile.Id, cancellationToken),
            await db.EndingChapters.AsNoTracking().CountAsync(x => x.CaseId == caseFile.Id, cancellationToken),
            await db.Locations.AsNoTracking().CountAsync(x => x.CaseId == caseFile.Id, cancellationToken),
            await db.Evidence.AsNoTracking().CountAsync(x => x.CaseId == caseFile.Id, cancellationToken),
            await db.EvidenceDetails.AsNoTracking().CountAsync(x => x.CaseId == caseFile.Id, cancellationToken),
            await db.InterviewQuestions.AsNoTracking().CountAsync(x => x.CaseId == caseFile.Id, cancellationToken),
            await db.Puzzles.AsNoTracking().CountAsync(x => x.CaseId == caseFile.Id, cancellationToken),
            await db.Hints.AsNoTracking().CountAsync(x => x.CaseId == caseFile.Id, cancellationToken),
            objectives.Count,
            verified,
            culprit?.NameEn ?? "",
            culprit?.NameAr ?? "",
            motive?.TextEn ?? "",
            motive?.TextAr ?? "",
            solution.ExplanationEn,
            solution.ExplanationAr,
            proofRows,
            objectives,
            ticket!), false);
    }

    private async Task<(PublicMediaFileDto? Media, bool Forbidden)> GetEndingMediaInternalAsync(
        string? slug,
        Guid? caseId,
        bool allowDraft,
        string userId,
        bool isAdminPlaytest,
        Guid mediaId,
        string? ticket,
        CancellationToken cancellationToken)
    {
        var caseFile = await FindCaseAsync(slug, caseId, allowDraft, cancellationToken);
        if (caseFile is null)
        {
            return (null, false);
        }

        if (!tickets.TryValidate(ticket, userId, caseFile.Id, caseFile.Revision, isAdminPlaytest, out _))
        {
            return (null, true);
        }

        var media = await db.CaseMedia.AsNoTracking()
            .Where(m => m.CaseId == caseFile.Id
                && m.Id == mediaId
                && m.Role == MediaRole.Ending
                && m.Access == MediaAccess.Solution
                && db.EndingChapters.Any(ch => ch.CaseId == caseFile.Id && ch.MediaId == m.Id))
            .Select(m => new PublicMediaFileDto(m.CaseId, m.StorageName, m.ContentType))
            .SingleOrDefaultAsync(cancellationToken);

        return (media, false);
    }

    private async Task<CaseFile?> FindCaseAsync(string? slug, Guid? caseId, bool allowDraft, CancellationToken cancellationToken)
    {
        if (caseId is Guid id)
        {
            return await db.Cases.AsNoTracking()
                .SingleOrDefaultAsync(c => c.Id == id && (allowDraft || c.Status == CaseStatus.Published), cancellationToken);
        }

        if (string.IsNullOrWhiteSpace(slug)) return null;
        var normalized = slug.Trim().ToLowerInvariant();
        return await db.Cases.AsNoTracking()
            .SingleOrDefaultAsync(c => c.Slug == normalized && (allowDraft || c.Status == CaseStatus.Published), cancellationToken);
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

    private async Task<List<PublicConditionGroupDto>> LoadConditionGroupsAsync(Guid caseId, CancellationToken cancellationToken)
    {
        var groups = await db.ConditionGroups.AsNoTracking().Where(x => x.CaseId == caseId).ToListAsync(cancellationToken);
        var conditions = (await db.CaseConditions.AsNoTracking().Where(x => x.CaseId == caseId).OrderBy(x => x.Order).ToListAsync(cancellationToken))
            .ToLookup(c => c.ConditionGroupId);

        return groups.Select(g => new PublicConditionGroupDto(
            g.Id,
            g.Mode,
            conditions[g.Id].Select(c => new PublicConditionRowDto(
                c.Kind, c.EvidenceId, c.EvidenceDetailId, c.InterviewQuestionId,
                c.PuzzleId, c.ContradictionRuleId, c.LocationId, c.ObjectiveId,
                c.ComparisonRuleId, c.MinimumCount)).ToList())).ToList();
    }

    private Task<List<PublicEffectDto>> LoadEffectsAsync(Guid caseId, CancellationToken cancellationToken) =>
        db.CaseEffects.AsNoTracking()
            .Where(x => x.CaseId == caseId)
            .Select(x => new PublicEffectDto(
                x.Id, x.Trigger, x.SceneHotspotId, x.SourceDetailId, x.SourceQuestionId,
                x.PuzzleId, x.ComparisonRuleId, x.ContradictionRuleId, x.ConditionGroupId,
                x.Target, x.EvidenceId, x.EvidenceDetailId, x.InterviewQuestionId, x.LocationId, x.ObjectiveId))
            .ToListAsync(cancellationToken);

    private Task<List<PublicRuleObjectiveDto>> LoadObjectivesAsync(Guid caseId, CancellationToken cancellationToken) =>
        db.Objectives.AsNoTracking()
            .Where(x => x.CaseId == caseId)
            .OrderBy(x => x.Order)
            .Select(x => new PublicRuleObjectiveDto(x.Id, x.Key, x.LabelEn, x.LabelAr, x.IsRequired, x.ConditionGroupId))
            .ToListAsync(cancellationToken);
}
