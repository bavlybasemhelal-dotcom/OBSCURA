using Microsoft.EntityFrameworkCore;
using Obscura.Web.Data;
using Obscura.Web.Models.Cases;

namespace Obscura.Web.Services.Cases;

public sealed record PublicSuspectProfileDto(
    Guid Id,
    string Key,
    int Order,
    string NameEn,
    string NameAr,
    string RoleEn,
    string RoleAr,
    string? BackgroundEn,
    string? BackgroundAr,
    string? PotentialMotiveEn,
    string? PotentialMotiveAr,
    Guid? PortraitMediaId,
    string PortraitAltEn,
    string PortraitAltAr,
    int QuestionCount);

public sealed record PublicRelationshipDto(
    Guid Id,
    Guid FromCharacterId,
    Guid ToCharacterId,
    string LabelEn,
    string LabelAr,
    Guid? ConditionGroupId);

public sealed record SuspectsWorkspaceDto(
    PublicCaseHeaderDto Case,
    int StoryChapterCount,
    IReadOnlyList<PublicSuspectProfileDto> Suspects,
    IReadOnlyList<PublicRelationshipDto> Relationships,
    IReadOnlyList<SceneEvidenceLinkDto> EvidenceIndex,
    IReadOnlyList<PublicConditionGroupDto> ConditionGroups,
    IReadOnlyList<PublicEffectDto> Effects,
    IReadOnlyList<PublicRuleObjectiveDto> Objectives);

public sealed record PublicInterviewQuestionDto(
    Guid Id,
    Guid CharacterId,
    string Key,
    int Order,
    string QuestionEn,
    string QuestionAr,
    Guid? ConditionGroupId);

public sealed record InterrogationWorkspaceDto(
    PublicCaseHeaderDto Case,
    int StoryChapterCount,
    string? RequestedCharacterKey,
    IReadOnlyList<PublicSuspectProfileDto> Characters,
    IReadOnlyList<PublicInterviewQuestionDto> Questions,
    IReadOnlyList<SceneEvidenceLinkDto> EvidenceIndex,
    IReadOnlyList<PublicConditionGroupDto> ConditionGroups,
    IReadOnlyList<PublicEffectDto> Effects,
    IReadOnlyList<PublicRuleObjectiveDto> Objectives);

public sealed record PublicTimelineEventDto(
    Guid Id,
    string Key,
    int Order,
    string DisplayTimeEn,
    string DisplayTimeAr,
    string TitleEn,
    string TitleAr,
    string DetailsEn,
    string DetailsAr,
    Guid? EvidenceId,
    Guid? InterviewQuestionId);

public sealed record TimelineWorkspaceDto(
    PublicCaseHeaderDto Case,
    int StoryChapterCount,
    IReadOnlyList<PublicTimelineEventDto> Events,
    IReadOnlyList<SceneEvidenceLinkDto> EvidenceIndex,
    IReadOnlyList<PublicSuspectProfileDto> Characters,
    IReadOnlyList<PublicInterviewQuestionDto> Questions,
    IReadOnlyList<PublicConditionGroupDto> ConditionGroups,
    IReadOnlyList<PublicEffectDto> Effects,
    IReadOnlyList<PublicRuleObjectiveDto> Objectives);

public sealed record CompareEvidenceItemDto(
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
    IReadOnlyList<CompareEvidenceDetailDto> Details);

public sealed record CompareEvidenceDetailDto(
    Guid Id,
    string Key,
    string LabelEn,
    string LabelAr,
    string DescriptionEn,
    string DescriptionAr);

public sealed record CompareWorkspaceDto(
    PublicCaseHeaderDto Case,
    int StoryChapterCount,
    string? RequestedFirstKey,
    string? RequestedSecondKey,
    IReadOnlyList<CompareEvidenceItemDto> Evidence,
    IReadOnlyList<PublicConditionGroupDto> ConditionGroups,
    IReadOnlyList<PublicEffectDto> Effects,
    IReadOnlyList<PublicRuleObjectiveDto> Objectives);

public sealed record ContradictionWorkspaceDto(
    PublicCaseHeaderDto Case,
    int StoryChapterCount,
    Guid? RequestedQuestionId,
    IReadOnlyList<PublicSuspectProfileDto> Characters,
    IReadOnlyList<PublicInterviewQuestionDto> Questions,
    IReadOnlyList<CompareEvidenceItemDto> Evidence,
    IReadOnlyList<PublicConditionGroupDto> ConditionGroups,
    IReadOnlyList<PublicEffectDto> Effects,
    IReadOnlyList<PublicRuleObjectiveDto> Objectives);

public sealed record PublicPuzzleOptionDto(
    Guid Id,
    string Key,
    int Order,
    string TextEn,
    string TextAr);

public sealed record PublicPuzzleDto(
    Guid Id,
    string Key,
    int Order,
    PuzzleKind Kind,
    string PromptEn,
    string PromptAr,
    Guid? ConditionGroupId,
    bool RequiredForObjective,
    IReadOnlyList<PublicPuzzleOptionDto> Options);

public sealed record PuzzleLabWorkspaceDto(
    PublicCaseHeaderDto Case,
    int StoryChapterCount,
    IReadOnlyList<PublicPuzzleDto> Puzzles,
    IReadOnlyList<SceneEvidenceLinkDto> EvidenceIndex,
    IReadOnlyList<PublicConditionGroupDto> ConditionGroups,
    IReadOnlyList<PublicEffectDto> Effects,
    IReadOnlyList<PublicRuleObjectiveDto> Objectives);

public sealed record PublicHintShellDto(
    Guid Id,
    int Order,
    int Cost,
    Guid? ConditionGroupId);

public sealed record HintCenterWorkspaceDto(
    PublicCaseHeaderDto Case,
    int StoryChapterCount,
    IReadOnlyList<PublicHintShellDto> Hints,
    IReadOnlyList<SceneEvidenceLinkDto> EvidenceIndex,
    IReadOnlyList<PublicConditionGroupDto> ConditionGroups,
    IReadOnlyList<PublicEffectDto> Effects,
    IReadOnlyList<PublicRuleObjectiveDto> Objectives);

public sealed record PublicMotiveOptionDto(
    Guid Id,
    string Key,
    int Order,
    string TextEn,
    string TextAr);

public sealed record TheoryBuilderWorkspaceDto(
    PublicCaseHeaderDto Case,
    int StoryChapterCount,
    IReadOnlyList<PublicSuspectProfileDto> Suspects,
    IReadOnlyList<PublicMotiveOptionDto> Motives,
    IReadOnlyList<SceneEvidenceLinkDto> EvidenceIndex,
    IReadOnlyList<PublicConditionGroupDto> ConditionGroups,
    IReadOnlyList<PublicEffectDto> Effects,
    IReadOnlyList<PublicRuleObjectiveDto> Objectives);

public sealed record NotebookWorkspaceDto(
    PublicCaseHeaderDto Case,
    int StoryChapterCount,
    IReadOnlyList<SceneEvidenceLinkDto> EvidenceIndex,
    IReadOnlyList<PublicConditionGroupDto> ConditionGroups,
    IReadOnlyList<PublicEffectDto> Effects,
    IReadOnlyList<PublicRuleObjectiveDto> Objectives);

public sealed record ObjectivesWorkspaceDto(
    PublicCaseHeaderDto Case,
    int StoryChapterCount,
    IReadOnlyList<PublicRuleObjectiveDto> Objectives,
    IReadOnlyList<SceneEvidenceLinkDto> EvidenceIndex,
    IReadOnlyList<PublicConditionGroupDto> ConditionGroups,
    IReadOnlyList<PublicEffectDto> Effects);

public enum CheckActionStatus
{
    Ok = 0,
    NotFound = 1,
    InvalidInput = 2,
    Locked = 3
}

public sealed record AskQuestionResult(
    CheckActionStatus Status,
    Guid QuestionId,
    Guid CharacterId,
    string AnswerEn,
    string AnswerAr,
    IReadOnlyList<PublicEffectDto> TriggeredEffects);

public sealed record CheckComparisonResult(
    CheckActionStatus Status,
    bool Matched,
    Guid? ComparisonRuleId,
    string ResultEn,
    string ResultAr,
    IReadOnlyList<PublicEffectDto> TriggeredEffects);

public sealed record CheckContradictionResult(
    CheckActionStatus Status,
    bool Matched,
    Guid? ContradictionRuleId,
    string ExplanationEn,
    string ExplanationAr,
    IReadOnlyList<PublicEffectDto> TriggeredEffects);

public sealed record CheckPuzzleResult(
    CheckActionStatus Status,
    bool Solved,
    Guid PuzzleId,
    string FeedbackEn,
    string FeedbackAr,
    IReadOnlyList<PublicEffectDto> TriggeredEffects);

public sealed record RevealHintResult(
    CheckActionStatus Status,
    Guid HintId,
    int Order,
    int Cost,
    string TextEn,
    string TextAr);

public sealed record ClientProgressSnapshotInput(
    Guid[]? DiscoveredEvidenceIds,
    Guid[]? InspectedDetailIds,
    Guid[]? AnsweredQuestionIds,
    Guid[]? SolvedPuzzleIds,
    Guid[]? ConfirmedContradictionIds,
    Guid[]? VisitedLocationIds,
    Guid[]? UnlockedLocationIds,
    Guid[]? UnlockedDetailIds,
    Guid[]? UnlockedQuestionIds,
    Guid[]? CompletedObjectiveIds,
    Guid[]? ComparedRuleIds,
    Guid[]? RevealedHintIds,
    int TheoryCount,
    bool DeductionSolved = false);

public sealed class AdvancedInvestigationReader(ApplicationDbContext db)
{
    private Guid? _adminPlaytestCaseId;

    internal void EnableAdminPlaytestForCase(Guid caseId) => _adminPlaytestCaseId = caseId;

    public async Task<SuspectsWorkspaceDto?> GetSuspectsAsync(string slug, CancellationToken cancellationToken = default)
    {
        var published = await FindPublishedCaseAsync(slug, cancellationToken);
        if (published is null) return null;

        var header = await BuildHeaderAsync(published, cancellationToken);
        var storyCount = await CountStoryChaptersAsync(published.Id, cancellationToken);
        var suspects = await LoadSuspectsAsync(published.Id, cancellationToken);
        var relationships = await db.CharacterRelationships.AsNoTracking()
            .Where(x => x.CaseId == published.Id)
            .OrderBy(x => x.Id)
            .Select(x => new PublicRelationshipDto(
                x.Id, x.FromCharacterId, x.ToCharacterId, x.LabelEn, x.LabelAr, x.ConditionGroupId))
            .ToListAsync(cancellationToken);

        return new SuspectsWorkspaceDto(
            header,
            storyCount,
            suspects,
            relationships,
            await LoadEvidenceIndexAsync(published.Id, cancellationToken),
            await LoadConditionGroupsAsync(published.Id, cancellationToken),
            await LoadEffectsAsync(published.Id, cancellationToken),
            await LoadObjectivesAsync(published.Id, cancellationToken));
    }

    public async Task<InterrogationWorkspaceDto?> GetInterrogationAsync(string slug, string? characterKey,
        CancellationToken cancellationToken = default)
    {
        var published = await FindPublishedCaseAsync(slug, cancellationToken);
        if (published is null) return null;

        var suspects = await LoadSuspectsAsync(published.Id, cancellationToken);
        var requested = characterKey?.Trim().ToLowerInvariant();
        if (!string.IsNullOrEmpty(requested) && !suspects.Any(s => s.Key == requested))
        {
            return null;
        }

        // InterviewAnswer rows are intentionally never loaded here; answers are fetched only via AskQuestionAsync.
        var questions = await LoadQuestionsAsync(published.Id, cancellationToken);

        return new InterrogationWorkspaceDto(
            await BuildHeaderAsync(published, cancellationToken),
            await CountStoryChaptersAsync(published.Id, cancellationToken),
            requested,
            suspects,
            questions,
            await LoadEvidenceIndexAsync(published.Id, cancellationToken),
            await LoadConditionGroupsAsync(published.Id, cancellationToken),
            await LoadEffectsAsync(published.Id, cancellationToken),
            await LoadObjectivesAsync(published.Id, cancellationToken));
    }

    public async Task<TimelineWorkspaceDto?> GetTimelineAsync(string slug, CancellationToken cancellationToken = default)
    {
        var published = await FindPublishedCaseAsync(slug, cancellationToken);
        if (published is null) return null;

        var events = await db.TimelineEvents.AsNoTracking()
            .Where(x => x.CaseId == published.Id)
            .OrderBy(x => x.Order)
            .Select(x => new PublicTimelineEventDto(
                x.Id, x.Key, x.Order, x.DisplayTimeEn, x.DisplayTimeAr,
                x.TitleEn, x.TitleAr, x.DetailsEn, x.DetailsAr,
                x.EvidenceId, x.InterviewQuestionId))
            .ToListAsync(cancellationToken);

        return new TimelineWorkspaceDto(
            await BuildHeaderAsync(published, cancellationToken),
            await CountStoryChaptersAsync(published.Id, cancellationToken),
            events,
            await LoadEvidenceIndexAsync(published.Id, cancellationToken),
            await LoadSuspectsAsync(published.Id, cancellationToken),
            await LoadQuestionsAsync(published.Id, cancellationToken),
            await LoadConditionGroupsAsync(published.Id, cancellationToken),
            await LoadEffectsAsync(published.Id, cancellationToken),
            await LoadObjectivesAsync(published.Id, cancellationToken));
    }

    public async Task<CompareWorkspaceDto?> GetCompareAsync(string slug, string? firstKey, string? secondKey,
        CancellationToken cancellationToken = default)
    {
        var published = await FindPublishedCaseAsync(slug, cancellationToken);
        if (published is null) return null;

        var evidence = await LoadCompareEvidenceAsync(published.Id, cancellationToken);
        var normalizedFirst = firstKey?.Trim().ToLowerInvariant();
        var normalizedSecond = secondKey?.Trim().ToLowerInvariant();
        if (!string.IsNullOrEmpty(normalizedFirst) && !evidence.Any(e => e.Key == normalizedFirst))
        {
            normalizedFirst = null;
        }
        if (!string.IsNullOrEmpty(normalizedSecond) && !evidence.Any(e => e.Key == normalizedSecond))
        {
            normalizedSecond = null;
        }

        // ComparisonRule rows are intentionally never serialized on GET; matches are checked server-side via POST.
        return new CompareWorkspaceDto(
            await BuildHeaderAsync(published, cancellationToken),
            await CountStoryChaptersAsync(published.Id, cancellationToken),
            normalizedFirst,
            normalizedSecond,
            evidence,
            await LoadConditionGroupsAsync(published.Id, cancellationToken),
            await LoadEffectsAsync(published.Id, cancellationToken),
            await LoadObjectivesAsync(published.Id, cancellationToken));
    }

    public async Task<ContradictionWorkspaceDto?> GetContradictionsAsync(string slug, Guid? questionId,
        CancellationToken cancellationToken = default)
    {
        var published = await FindPublishedCaseAsync(slug, cancellationToken);
        if (published is null) return null;

        var questions = await LoadQuestionsAsync(published.Id, cancellationToken);
        var validQuestion = questionId is Guid qid && questions.Any(q => q.Id == qid) ? qid : (Guid?)null;

        // ContradictionRule rows are intentionally never serialized on GET; checks run server-side via POST.
        return new ContradictionWorkspaceDto(
            await BuildHeaderAsync(published, cancellationToken),
            await CountStoryChaptersAsync(published.Id, cancellationToken),
            validQuestion,
            await LoadSuspectsAsync(published.Id, cancellationToken),
            questions,
            await LoadCompareEvidenceAsync(published.Id, cancellationToken),
            await LoadConditionGroupsAsync(published.Id, cancellationToken),
            await LoadEffectsAsync(published.Id, cancellationToken),
            await LoadObjectivesAsync(published.Id, cancellationToken));
    }

    public async Task<PuzzleLabWorkspaceDto?> GetPuzzlesAsync(string slug, CancellationToken cancellationToken = default)
    {
        var published = await FindPublishedCaseAsync(slug, cancellationToken);
        if (published is null) return null;

        var puzzles = await db.Puzzles.AsNoTracking()
            .Where(x => x.CaseId == published.Id)
            .OrderBy(x => x.Order)
            .ToListAsync(cancellationToken);

        var options = (await db.PuzzleOptions.AsNoTracking()
            .Where(x => x.CaseId == published.Id)
            .OrderBy(x => x.Order)
            .ToListAsync(cancellationToken))
            .ToLookup(o => o.PuzzleId);

        var groups = await LoadConditionGroupsAsync(published.Id, cancellationToken);
        var objectives = await LoadObjectivesAsync(published.Id, cancellationToken);

        var requiredGroupIds = objectives
            .Where(o => o.IsRequired && o.ConditionGroupId.HasValue)
            .Select(o => o.ConditionGroupId!.Value)
            .ToHashSet();

        var requiredPuzzleIds = groups
            .Where(g => requiredGroupIds.Contains(g.Id))
            .SelectMany(g => g.Conditions)
            .Where(c => c.Kind == ConditionKind.SolvedPuzzle && c.PuzzleId.HasValue)
            .Select(c => c.PuzzleId!.Value)
            .ToHashSet();

        // PuzzleAnswer rows and SuccessEn/Ar are intentionally never serialized on GET.
        var publicPuzzles = puzzles.Select(p => new PublicPuzzleDto(
            p.Id, p.Key, p.Order, p.Kind, p.PromptEn, p.PromptAr, p.ConditionGroupId,
            requiredPuzzleIds.Contains(p.Id),
            options[p.Id].Select(o => new PublicPuzzleOptionDto(o.Id, o.Key, o.Order, o.TextEn, o.TextAr)).ToList()))
            .ToList();

        return new PuzzleLabWorkspaceDto(
            await BuildHeaderAsync(published, cancellationToken),
            await CountStoryChaptersAsync(published.Id, cancellationToken),
            publicPuzzles,
            await LoadEvidenceIndexAsync(published.Id, cancellationToken),
            groups,
            await LoadEffectsAsync(published.Id, cancellationToken),
            objectives);
    }

    public async Task<NotebookWorkspaceDto?> GetNotebookAsync(string slug, CancellationToken cancellationToken = default)
    {
        var published = await FindPublishedCaseAsync(slug, cancellationToken);
        if (published is null) return null;

        return new NotebookWorkspaceDto(
            await BuildHeaderAsync(published, cancellationToken),
            await CountStoryChaptersAsync(published.Id, cancellationToken),
            await LoadEvidenceIndexAsync(published.Id, cancellationToken),
            await LoadConditionGroupsAsync(published.Id, cancellationToken),
            await LoadEffectsAsync(published.Id, cancellationToken),
            await LoadObjectivesAsync(published.Id, cancellationToken));
    }

    public async Task<HintCenterWorkspaceDto?> GetHintsAsync(string slug, CancellationToken cancellationToken = default)
    {
        var published = await FindPublishedCaseAsync(slug, cancellationToken);
        if (published is null) return null;

        // Hint text is intentionally withheld on GET and released gradually one hint at a time via RevealHintAsync.
        var hints = await db.Hints.AsNoTracking()
            .Where(x => x.CaseId == published.Id)
            .OrderBy(x => x.Order)
            .Select(x => new PublicHintShellDto(x.Id, x.Order, x.Cost, x.ConditionGroupId))
            .ToListAsync(cancellationToken);

        return new HintCenterWorkspaceDto(
            await BuildHeaderAsync(published, cancellationToken),
            await CountStoryChaptersAsync(published.Id, cancellationToken),
            hints,
            await LoadEvidenceIndexAsync(published.Id, cancellationToken),
            await LoadConditionGroupsAsync(published.Id, cancellationToken),
            await LoadEffectsAsync(published.Id, cancellationToken),
            await LoadObjectivesAsync(published.Id, cancellationToken));
    }

    public async Task<TheoryBuilderWorkspaceDto?> GetTheoriesAsync(string slug, CancellationToken cancellationToken = default)
    {
        var published = await FindPublishedCaseAsync(slug, cancellationToken);
        if (published is null) return null;

        var motives = await db.MotiveOptions.AsNoTracking()
            .Where(x => x.CaseId == published.Id)
            .OrderBy(x => x.Order)
            .Select(x => new PublicMotiveOptionDto(x.Id, x.Key, x.Order, x.TextEn, x.TextAr))
            .ToListAsync(cancellationToken);

        return new TheoryBuilderWorkspaceDto(
            await BuildHeaderAsync(published, cancellationToken),
            await CountStoryChaptersAsync(published.Id, cancellationToken),
            await LoadSuspectsAsync(published.Id, cancellationToken),
            motives,
            await LoadEvidenceIndexAsync(published.Id, cancellationToken),
            await LoadConditionGroupsAsync(published.Id, cancellationToken),
            await LoadEffectsAsync(published.Id, cancellationToken),
            await LoadObjectivesAsync(published.Id, cancellationToken));
    }

    public async Task<ObjectivesWorkspaceDto?> GetObjectivesAsync(string slug, CancellationToken cancellationToken = default)
    {
        var published = await FindPublishedCaseAsync(slug, cancellationToken);
        if (published is null) return null;

        return new ObjectivesWorkspaceDto(
            await BuildHeaderAsync(published, cancellationToken),
            await CountStoryChaptersAsync(published.Id, cancellationToken),
            await LoadObjectivesAsync(published.Id, cancellationToken),
            await LoadEvidenceIndexAsync(published.Id, cancellationToken),
            await LoadConditionGroupsAsync(published.Id, cancellationToken),
            await LoadEffectsAsync(published.Id, cancellationToken));
    }

    // --- Stateless, read-only server check/reveal endpoints (ZERO DB writes) ---

    public async Task<AskQuestionResult> AskQuestionAsync(
        string slug,
        Guid questionId,
        int revision,
        ClientProgressSnapshotInput? snapshot,
        CancellationToken cancellationToken = default)
    {
        var published = await FindPublishedCaseAsync(slug, cancellationToken);
        if (published is null)
        {
            return new AskQuestionResult(CheckActionStatus.NotFound, Guid.Empty, Guid.Empty, "", "", []);
        }

        if (published.Revision != revision || questionId == Guid.Empty)
        {
            return new AskQuestionResult(CheckActionStatus.InvalidInput, Guid.Empty, Guid.Empty, "", "", []);
        }

        var question = await db.InterviewQuestions.AsNoTracking()
            .SingleOrDefaultAsync(q => q.CaseId == published.Id && q.Id == questionId, cancellationToken);
        if (question is null)
        {
            return new AskQuestionResult(CheckActionStatus.InvalidInput, Guid.Empty, Guid.Empty, "", "", []);
        }

        var groups = await LoadConditionGroupsAsync(published.Id, cancellationToken);
        var effects = await LoadEffectsAsync(published.Id, cancellationToken);
        var groupsById = groups.ToDictionary(g => g.Id);
        var progress = await BuildEvaluatedProgressAsync(published.Id, snapshot, groupsById, effects, cancellationToken);

        if (!CaseRuleEvaluator.IsQuestionUnlocked(question.Id, question.ConditionGroupId, groupsById, progress))
        {
            return new AskQuestionResult(CheckActionStatus.Locked, question.Id, question.CharacterId, "", "", []);
        }

        var answer = await db.InterviewAnswers.AsNoTracking()
            .SingleOrDefaultAsync(a => a.CaseId == published.Id && a.InterviewQuestionId == question.Id, cancellationToken);
        if (answer is null)
        {
            return new AskQuestionResult(CheckActionStatus.NotFound, question.Id, question.CharacterId, "", "", []);
        }

        var triggered = effects
            .Where(ef => ef.Trigger == EffectTrigger.InterviewQuestion && ef.SourceQuestionId == question.Id)
            .ToList();

        return new AskQuestionResult(
            CheckActionStatus.Ok,
            question.Id,
            question.CharacterId,
            answer.AnswerEn,
            answer.AnswerAr,
            triggered);
    }

    public async Task<CheckComparisonResult> CheckComparisonAsync(
        string slug,
        Guid firstEvidenceId,
        Guid secondEvidenceId,
        int revision,
        ClientProgressSnapshotInput? snapshot,
        CancellationToken cancellationToken = default)
    {
        var published = await FindPublishedCaseAsync(slug, cancellationToken);
        if (published is null)
        {
            return new CheckComparisonResult(CheckActionStatus.NotFound, false, null, "", "", []);
        }

        if (published.Revision != revision
            || firstEvidenceId == Guid.Empty
            || secondEvidenceId == Guid.Empty
            || firstEvidenceId == secondEvidenceId)
        {
            return new CheckComparisonResult(CheckActionStatus.InvalidInput, false, null, "", "", []);
        }

        var sameCaseCount = await db.Evidence.AsNoTracking()
            .CountAsync(e => e.CaseId == published.Id && (e.Id == firstEvidenceId || e.Id == secondEvidenceId), cancellationToken);
        if (sameCaseCount != 2)
        {
            return new CheckComparisonResult(CheckActionStatus.InvalidInput, false, null, "", "", []);
        }

        var groups = await LoadConditionGroupsAsync(published.Id, cancellationToken);
        var effects = await LoadEffectsAsync(published.Id, cancellationToken);
        var groupsById = groups.ToDictionary(g => g.Id);
        var progress = await BuildEvaluatedProgressAsync(published.Id, snapshot, groupsById, effects, cancellationToken);
        if (!progress.DiscoveredEvidenceIds.Contains(firstEvidenceId) || !progress.DiscoveredEvidenceIds.Contains(secondEvidenceId))
        {
            return new CheckComparisonResult(CheckActionStatus.Locked, false, null, "", "", []);
        }

        var (canonicalFirst, canonicalSecond) = CaseAuthoringRules.CanonicalEvidencePair(firstEvidenceId, secondEvidenceId);
        var rule = await db.ComparisonRules.AsNoTracking()
            .SingleOrDefaultAsync(r =>
                r.CaseId == published.Id &&
                ((r.FirstEvidenceId == canonicalFirst && r.SecondEvidenceId == canonicalSecond)
                 || (r.FirstEvidenceId == canonicalSecond && r.SecondEvidenceId == canonicalFirst)),
                cancellationToken);

        if (rule is null)
        {
            return new CheckComparisonResult(CheckActionStatus.Ok, false, null, "", "", []);
        }

        if (!CaseRuleEvaluator.IsConditionGroupSatisfied(rule.ConditionGroupId, groupsById, progress))
        {
            return new CheckComparisonResult(CheckActionStatus.Locked, false, null, "", "", []);
        }

        var triggered = effects
            .Where(ef => ef.Trigger == EffectTrigger.Comparison && ef.ComparisonRuleId == rule.Id)
            .ToList();

        return new CheckComparisonResult(
            CheckActionStatus.Ok,
            true,
            rule.Id,
            rule.ResultEn,
            rule.ResultAr,
            triggered);
    }

    public async Task<CheckContradictionResult> CheckContradictionAsync(
        string slug,
        Guid interviewQuestionId,
        Guid evidenceId,
        Guid? evidenceDetailId,
        int revision,
        ClientProgressSnapshotInput? snapshot,
        CancellationToken cancellationToken = default)
    {
        var published = await FindPublishedCaseAsync(slug, cancellationToken);
        if (published is null)
        {
            return new CheckContradictionResult(CheckActionStatus.NotFound, false, null, "", "", []);
        }

        if (published.Revision != revision || interviewQuestionId == Guid.Empty || evidenceId == Guid.Empty)
        {
            return new CheckContradictionResult(CheckActionStatus.InvalidInput, false, null, "", "", []);
        }

        var question = await db.InterviewQuestions.AsNoTracking()
            .SingleOrDefaultAsync(q => q.CaseId == published.Id && q.Id == interviewQuestionId, cancellationToken);
        var evidenceExists = await db.Evidence.AsNoTracking()
            .AnyAsync(e => e.CaseId == published.Id && e.Id == evidenceId, cancellationToken);

        if (question is null || !evidenceExists)
        {
            return new CheckContradictionResult(CheckActionStatus.InvalidInput, false, null, "", "", []);
        }

        if (evidenceDetailId is Guid detailId)
        {
            var detailExists = await db.EvidenceDetails.AsNoTracking()
                .AnyAsync(d => d.CaseId == published.Id && d.EvidenceId == evidenceId && d.Id == detailId, cancellationToken);
            if (!detailExists)
            {
                return new CheckContradictionResult(CheckActionStatus.InvalidInput, false, null, "", "", []);
            }
        }

        var groups = await LoadConditionGroupsAsync(published.Id, cancellationToken);
        var effects = await LoadEffectsAsync(published.Id, cancellationToken);
        var groupsById = groups.ToDictionary(g => g.Id);
        var progress = await BuildEvaluatedProgressAsync(published.Id, snapshot, groupsById, effects, cancellationToken);
        if (!progress.AnsweredQuestionIds.Contains(interviewQuestionId)
            || !CaseRuleEvaluator.IsQuestionUnlocked(question.Id, question.ConditionGroupId, groupsById, progress)
            || !progress.DiscoveredEvidenceIds.Contains(evidenceId)
            || (evidenceDetailId is Guid selectedDetail && !progress.InspectedDetailIds.Contains(selectedDetail)))
        {
            return new CheckContradictionResult(CheckActionStatus.Locked, false, null, "", "", []);
        }

        var rules = await db.ContradictionRules.AsNoTracking()
            .Where(r => r.CaseId == published.Id
                && r.InterviewQuestionId == interviewQuestionId
                && r.EvidenceId == evidenceId)
            .ToListAsync(cancellationToken);

        // Prefer an exact detail-scoped rule when a detail is provided; fall back to an evidence-level rule (EvidenceDetailId == null).
        var matched = rules.FirstOrDefault(r => r.EvidenceDetailId.HasValue && r.EvidenceDetailId == evidenceDetailId)
            ?? rules.FirstOrDefault(r => r.EvidenceDetailId is null);

        if (matched is null)
        {
            return new CheckContradictionResult(CheckActionStatus.Ok, false, null, "", "", []);
        }

        var triggered = effects
            .Where(ef => ef.Trigger == EffectTrigger.Contradiction && ef.ContradictionRuleId == matched.Id)
            .ToList();

        return new CheckContradictionResult(
            CheckActionStatus.Ok,
            true,
            matched.Id,
            matched.ExplanationEn,
            matched.ExplanationAr,
            triggered);
    }

    public async Task<CheckPuzzleResult> CheckPuzzleAsync(
        string slug,
        Guid puzzleId,
        int revision,
        Guid? selectedOptionId,
        string? textAnswer,
        string? numberAnswer,
        Guid[]? orderedOptionIds,
        ClientProgressSnapshotInput? snapshot,
        CancellationToken cancellationToken = default)
    {
        var published = await FindPublishedCaseAsync(slug, cancellationToken);
        if (published is null)
        {
            return new CheckPuzzleResult(CheckActionStatus.NotFound, false, Guid.Empty, "", "", []);
        }

        if (published.Revision != revision || puzzleId == Guid.Empty)
        {
            return new CheckPuzzleResult(CheckActionStatus.InvalidInput, false, Guid.Empty, "", "", []);
        }

        var puzzle = await db.Puzzles.AsNoTracking()
            .SingleOrDefaultAsync(p => p.CaseId == published.Id && p.Id == puzzleId, cancellationToken);
        if (puzzle is null)
        {
            return new CheckPuzzleResult(CheckActionStatus.InvalidInput, false, Guid.Empty, "", "", []);
        }

        var groups = await LoadConditionGroupsAsync(published.Id, cancellationToken);
        var effects = await LoadEffectsAsync(published.Id, cancellationToken);
        var groupsById = groups.ToDictionary(g => g.Id);
        var progress = await BuildEvaluatedProgressAsync(published.Id, snapshot, groupsById, effects, cancellationToken);

        if (!CaseRuleEvaluator.IsPuzzleUnlocked(puzzle.ConditionGroupId, groupsById, progress))
        {
            return new CheckPuzzleResult(CheckActionStatus.Locked, false, puzzle.Id, "", "", []);
        }

        // Validate submitted option IDs belong strictly to this puzzle in this case.
        if (puzzle.Kind is PuzzleKind.Choice or PuzzleKind.Order)
        {
            var validOptionIds = (await db.PuzzleOptions.AsNoTracking()
                .Where(o => o.CaseId == published.Id && o.PuzzleId == puzzle.Id)
                .Select(o => o.Id)
                .ToListAsync(cancellationToken))
                .ToHashSet();

            if (puzzle.Kind == PuzzleKind.Choice)
            {
                if (selectedOptionId is not Guid chosen || !validOptionIds.Contains(chosen))
                {
                    return new CheckPuzzleResult(CheckActionStatus.InvalidInput, false, puzzle.Id, "", "", []);
                }
            }
            else if (puzzle.Kind == PuzzleKind.Order)
            {
                if (orderedOptionIds is null
                    || orderedOptionIds.Length != validOptionIds.Count
                    || !validOptionIds.SetEquals(orderedOptionIds))
                {
                    return new CheckPuzzleResult(CheckActionStatus.InvalidInput, false, puzzle.Id, "", "", []);
                }
            }
        }
        else if (puzzle.Kind == PuzzleKind.Text)
        {
            if (string.IsNullOrWhiteSpace(textAnswer) || textAnswer.Length > 200)
            {
                return new CheckPuzzleResult(CheckActionStatus.InvalidInput, false, puzzle.Id, "", "", []);
            }
        }
        else if (puzzle.Kind == PuzzleKind.Number)
        {
            if (string.IsNullOrWhiteSpace(numberAnswer) || numberAnswer.Length > 60
                || !CaseRuleEvaluator.TryParseNumberAnswer(numberAnswer, out _))
            {
                return new CheckPuzzleResult(CheckActionStatus.InvalidInput, false, puzzle.Id, "", "", []);
            }
        }

        var accepted = await db.PuzzleAnswers.AsNoTracking()
            .Where(a => a.CaseId == published.Id && a.PuzzleId == puzzle.Id)
            .OrderBy(a => a.Order)
            .ToListAsync(cancellationToken);

        var solved = CaseRuleEvaluator.CheckPuzzleAnswer(
            puzzle.Kind, accepted, selectedOptionId, textAnswer, numberAnswer, orderedOptionIds);

        if (!solved)
        {
            return new CheckPuzzleResult(CheckActionStatus.Ok, false, puzzle.Id, "", "", []);
        }

        var triggered = effects
            .Where(ef => ef.Trigger == EffectTrigger.Puzzle && ef.PuzzleId == puzzle.Id)
            .ToList();

        return new CheckPuzzleResult(
            CheckActionStatus.Ok,
            true,
            puzzle.Id,
            puzzle.SuccessEn ?? "",
            puzzle.SuccessAr ?? "",
            triggered);
    }

    public async Task<RevealHintResult> RevealHintAsync(
        string slug,
        Guid hintId,
        int revision,
        ClientProgressSnapshotInput? snapshot,
        CancellationToken cancellationToken = default)
    {
        var published = await FindPublishedCaseAsync(slug, cancellationToken);
        if (published is null)
        {
            return new RevealHintResult(CheckActionStatus.NotFound, Guid.Empty, 0, 0, "", "");
        }

        if (published.Revision != revision || hintId == Guid.Empty)
        {
            return new RevealHintResult(CheckActionStatus.InvalidInput, Guid.Empty, 0, 0, "", "");
        }

        var hints = await db.Hints.AsNoTracking()
            .Where(h => h.CaseId == published.Id)
            .OrderBy(h => h.Order)
            .ToListAsync(cancellationToken);

        var target = hints.SingleOrDefault(h => h.Id == hintId);
        if (target is null)
        {
            return new RevealHintResult(CheckActionStatus.InvalidInput, Guid.Empty, 0, 0, "", "");
        }

        var groups = await LoadConditionGroupsAsync(published.Id, cancellationToken);
        var effects = await LoadEffectsAsync(published.Id, cancellationToken);
        var groupsById = groups.ToDictionary(g => g.Id);
        var progress = await BuildEvaluatedProgressAsync(published.Id, snapshot, groupsById, effects, cancellationToken);

        if (!CaseRuleEvaluator.IsConditionGroupSatisfied(target.ConditionGroupId, groupsById, progress))
        {
            return new RevealHintResult(CheckActionStatus.Locked, target.Id, target.Order, target.Cost, "", "");
        }

        // Enforce gradual ordered reveal: any earlier unlocked hint must already be revealed.
        var revealedSet = new HashSet<Guid>(snapshot?.RevealedHintIds ?? []);
        var earlierUnrevealed = hints.Any(h =>
            h.Order < target.Order
            && CaseRuleEvaluator.IsConditionGroupSatisfied(h.ConditionGroupId, groupsById, progress)
            && !revealedSet.Contains(h.Id));

        if (earlierUnrevealed)
        {
            return new RevealHintResult(CheckActionStatus.Locked, target.Id, target.Order, target.Cost, "", "");
        }

        return new RevealHintResult(
            CheckActionStatus.Ok,
            target.Id,
            target.Order,
            target.Cost,
            target.TextEn,
            target.TextAr);
    }

    // --- Shared scoped read helpers ---

    private async Task<ClientRuleProgress> BuildEvaluatedProgressAsync(
        Guid caseId,
        ClientProgressSnapshotInput? snapshot,
        IReadOnlyDictionary<Guid, PublicConditionGroupDto> groupsById,
        IReadOnlyList<PublicEffectDto> effects,
        CancellationToken cancellationToken)
    {
        var evidenceRows = await db.Evidence.AsNoTracking()
            .Where(x => x.CaseId == caseId)
            .Select(x => new { x.Id, x.StartsAvailable, x.ConditionGroupId })
            .ToListAsync(cancellationToken);

        var objectiveRows = await db.Objectives.AsNoTracking()
            .Where(x => x.CaseId == caseId)
            .Select(x => new { x.Id, x.ConditionGroupId })
            .ToListAsync(cancellationToken);

        var detailIds = await ReadCaseIdsAsync<EvidenceDetail>(caseId, cancellationToken, snapshot?.InspectedDetailIds, snapshot?.UnlockedDetailIds);
        var questionIds = await ReadCaseIdsAsync<InterviewQuestion>(caseId, cancellationToken, snapshot?.AnsweredQuestionIds, snapshot?.UnlockedQuestionIds);
        var locationIds = await ReadCaseIdsAsync<Location>(caseId, cancellationToken, snapshot?.VisitedLocationIds, snapshot?.UnlockedLocationIds);
        var progress = new ClientRuleProgress
        {
            DiscoveredEvidenceIds = (snapshot?.DiscoveredEvidenceIds ?? []).Intersect(evidenceRows.Select(e => e.Id)).ToHashSet(),
            InspectedDetailIds = (snapshot?.InspectedDetailIds ?? []).Where(detailIds.Contains).ToHashSet(),
            AnsweredQuestionIds = (snapshot?.AnsweredQuestionIds ?? []).Where(questionIds.Contains).ToHashSet(),
            SolvedPuzzleIds = await ReadCaseIdsAsync<Puzzle>(caseId, cancellationToken, snapshot?.SolvedPuzzleIds),
            ConfirmedContradictionIds = await ReadCaseIdsAsync<ContradictionRule>(caseId, cancellationToken, snapshot?.ConfirmedContradictionIds),
            VisitedLocationIds = (snapshot?.VisitedLocationIds ?? []).Where(locationIds.Contains).ToHashSet(),
            UnlockedLocationIds = (snapshot?.UnlockedLocationIds ?? []).Where(locationIds.Contains).ToHashSet(),
            UnlockedDetailIds = (snapshot?.UnlockedDetailIds ?? []).Where(detailIds.Contains).ToHashSet(),
            UnlockedQuestionIds = (snapshot?.UnlockedQuestionIds ?? []).Where(questionIds.Contains).ToHashSet(),
            CompletedObjectiveIds = (snapshot?.CompletedObjectiveIds ?? []).Intersect(objectiveRows.Select(o => o.Id)).ToHashSet(),
            ComparedRuleIds = await ReadCaseIdsAsync<ComparisonRule>(caseId, cancellationToken, snapshot?.ComparedRuleIds),
            TheoryCount = Math.Clamp(snapshot?.TheoryCount ?? 0, 0, 40),
            DeductionSolved = snapshot?.DeductionSolved == true
        };

        CaseRuleEvaluator.RecomputeDerivedUnlocks(
            progress,
            groupsById,
            effects,
            evidenceRows.Select(e => (e.Id, e.StartsAvailable, e.ConditionGroupId)).ToList(),
            objectiveRows.Select(o => (o.Id, o.ConditionGroupId)).ToList());

        return progress;
    }

    private async Task<HashSet<Guid>> ReadCaseIdsAsync<TEntity>(
        Guid caseId, CancellationToken cancellationToken, params Guid[]?[] submittedLists)
        where TEntity : class, ICaseEntity
    {
        var ids = submittedLists.SelectMany(list => list ?? []).Distinct().ToArray();
        if (ids.Length == 0) return [];

        return await db.Set<TEntity>().AsNoTracking()
            .Where(row => row.CaseId == caseId && ids.Contains(row.Id))
            .Select(row => row.Id)
            .ToHashSetAsync(cancellationToken);
    }

    private async Task<List<PublicSuspectProfileDto>> LoadSuspectsAsync(Guid caseId, CancellationToken cancellationToken)
    {
        var portraits = await db.CaseMedia.AsNoTracking()
            .Where(m => m.CaseId == caseId && m.Role == MediaRole.Portrait && m.Access == MediaAccess.PublicCase)
            .ToDictionaryAsync(m => m.Id, cancellationToken);

        var questionCounts = (await db.InterviewQuestions.AsNoTracking()
            .Where(q => q.CaseId == caseId)
            .GroupBy(q => q.CharacterId)
            .Select(g => new { g.Key, Count = g.Count() })
            .ToListAsync(cancellationToken))
            .ToDictionary(x => x.Key, x => x.Count);

        var rows = await db.Characters.AsNoTracking()
            .Where(x => x.CaseId == caseId)
            .OrderBy(x => x.Order)
            .ToListAsync(cancellationToken);

        return rows.Select(c =>
        {
            var portrait = c.PortraitMediaId is Guid pid && portraits.TryGetValue(pid, out var m) ? m : null;
            return new PublicSuspectProfileDto(
                c.Id, c.Key, c.Order, c.NameEn, c.NameAr, c.RoleEn, c.RoleAr,
                c.BackgroundEn, c.BackgroundAr, c.PotentialMotiveEn, c.PotentialMotiveAr,
                portrait?.Id, portrait?.AltEn ?? "", portrait?.AltAr ?? "",
                questionCounts.GetValueOrDefault(c.Id));
        }).ToList();
    }

    private Task<List<PublicInterviewQuestionDto>> LoadQuestionsAsync(Guid caseId, CancellationToken cancellationToken) =>
        db.InterviewQuestions.AsNoTracking()
            .Where(x => x.CaseId == caseId)
            .OrderBy(x => x.Order)
            .Select(x => new PublicInterviewQuestionDto(
                x.Id, x.CharacterId, x.Key, x.Order, x.QuestionEn, x.QuestionAr, x.ConditionGroupId))
            .ToListAsync(cancellationToken);

    private async Task<List<CompareEvidenceItemDto>> LoadCompareEvidenceAsync(Guid caseId, CancellationToken cancellationToken)
    {
        var publicMedia = await db.CaseMedia.AsNoTracking()
            .Where(m => m.CaseId == caseId && m.Role == MediaRole.Evidence && m.Access == MediaAccess.PublicCase)
            .ToDictionaryAsync(m => m.Id, cancellationToken);

        var firstPageByEvidence = (await db.EvidencePages.AsNoTracking()
            .Where(p => p.CaseId == caseId && p.MediaId != null)
            .OrderBy(p => p.Order)
            .Select(p => new { p.EvidenceId, p.MediaId })
            .ToListAsync(cancellationToken))
            .Where(p => p.MediaId is Guid id && publicMedia.ContainsKey(id))
            .GroupBy(p => p.EvidenceId)
            .ToDictionary(g => g.Key, g => g.First().MediaId);

        var detailsByEvidence = (await db.EvidenceDetails.AsNoTracking()
            .Where(d => d.CaseId == caseId)
            .OrderBy(d => d.Key)
            .Select(d => new
            {
                d.EvidenceId,
                Dto = new CompareEvidenceDetailDto(d.Id, d.Key, d.LabelEn, d.LabelAr, d.DescriptionEn, d.DescriptionAr)
            })
            .ToListAsync(cancellationToken))
            .ToLookup(x => x.EvidenceId, x => x.Dto);

        var rows = await db.Evidence.AsNoTracking()
            .Where(x => x.CaseId == caseId)
            .OrderBy(x => x.Order)
            .ToListAsync(cancellationToken);

        return rows.Select(ev =>
        {
            var thumb = firstPageByEvidence.TryGetValue(ev.Id, out var mid) && mid is Guid id && publicMedia.TryGetValue(id, out var found)
                ? found : null;
            return new CompareEvidenceItemDto(
                ev.Id, ev.Key, ev.Order, ev.Kind,
                ev.NameEn, ev.NameAr, ev.DescriptionEn, ev.DescriptionAr,
                ev.StartsAvailable, ev.ConditionGroupId,
                thumb?.Id, thumb?.AltEn ?? "", thumb?.AltAr ?? "",
                detailsByEvidence[ev.Id].ToList());
        }).ToList();
    }

    private Task<List<SceneEvidenceLinkDto>> LoadEvidenceIndexAsync(Guid caseId, CancellationToken cancellationToken) =>
        db.Evidence.AsNoTracking()
            .Where(x => x.CaseId == caseId)
            .OrderBy(x => x.Order)
            .Select(x => new SceneEvidenceLinkDto(
                x.Id, x.Key, x.NameEn, x.NameAr, x.Kind, x.StartsAvailable, x.ConditionGroupId))
            .ToListAsync(cancellationToken);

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

    private Task<int> CountStoryChaptersAsync(Guid caseId, CancellationToken cancellationToken) =>
        db.StoryChapters.AsNoTracking().CountAsync(x => x.CaseId == caseId, cancellationToken);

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
