using Microsoft.EntityFrameworkCore;
using Obscura.Web.Data;
using Obscura.Web.Models.Cases;
using Obscura.Web.Models.Cases.Private;
using static Obscura.Web.Services.Cases.CaseAuthoringRules;

namespace Obscura.Web.Services.Cases;

public sealed record CaseValidationReport(
    bool IsValid,
    IReadOnlyList<string> Issues,
    ReachabilitySummary Reachability,
    IReadOnlyDictionary<string, bool> StepReady);

public sealed class CasePublicationValidator(ApplicationDbContext db, CaseMediaStorage? mediaStorage = null)
{
    // Check saved structure first. Publication also requires gameplay reachability and asset inspection.
    public async Task<IReadOnlyList<string>> GetStructuralIssuesAsync(Guid caseId,
        CancellationToken cancellationToken = default)
    {
        var report = await InspectInternalAsync(caseId, includeReachabilityAndAssets: false, cancellationToken);
        return report.Issues;
    }

    public Task<CaseValidationReport> ValidateForPublishAsync(Guid caseId,
        CancellationToken cancellationToken = default) =>
        InspectInternalAsync(caseId, includeReachabilityAndAssets: true, cancellationToken);

    private async Task<CaseValidationReport> InspectInternalAsync(Guid caseId, bool includeReachabilityAndAssets,
        CancellationToken cancellationToken)
    {
        var draft = await db.Cases.AsNoTracking().SingleOrDefaultAsync(row => row.Id == caseId, cancellationToken);
        if (draft is null)
        {
            var emptyReach = new ReachabilitySummary(0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, []);
            return new CaseValidationReport(false, ["Case.NotFound"], emptyReach, new Dictionary<string, bool>());
        }

        var category = draft.CategoryId is Guid categoryId
            ? await db.Categories.AsNoTracking().SingleOrDefaultAsync(row => row.Id == categoryId, cancellationToken)
            : null;
        return await InspectAsync(draft, category, includeReachabilityAndAssets, null, cancellationToken);
    }

    internal Task<CaseValidationReport> ValidatePackAsync(CaseFile draft, Category category,
        IReadOnlyCollection<ICaseEntity> source) =>
        InspectAsync(draft, category, true, source, CancellationToken.None);

    private async Task<CaseValidationReport> InspectAsync(CaseFile draft, Category? category,
        bool includeReachabilityAndAssets, IReadOnlyCollection<ICaseEntity>? source, CancellationToken cancellationToken)
    {
        var caseId = draft.Id;
        var issues = new List<string>();
        var mediaList = await Rows<CaseMedia>();
        var media = mediaList.ToDictionary(row => row.Id);
        var locations = await Rows<Location>();
        var hotspots = await Rows<SceneHotspot>();
        var evidence = await Rows<Evidence>();
        var pages = await Rows<EvidencePage>();
        var pagesById = pages.ToDictionary(row => row.Id);
        var details = await Rows<EvidenceDetail>();
        var suspects = await Rows<Character>();
        var relationships = await Rows<CharacterRelationship>();
        var motives = await Rows<MotiveOption>();
        var chapters = await Rows<StoryChapter>();
        var ending = await Rows<EndingChapter>();
        var solution = (await Rows<CaseSolution>()).SingleOrDefault();
        var settings = (await Rows<EvaluationSettings>()).SingleOrDefault();
        var proof = await Rows<SolutionEvidence>();
        var questions = await Rows<InterviewQuestion>();
        var interviewAnswers = (await Rows<InterviewAnswer>()).ToDictionary(answer => answer.InterviewQuestionId);
        var timeline = await Rows<TimelineEvent>();
        var hints = await Rows<Hint>();
        var comparisons = await Rows<ComparisonRule>();
        var contradictions = await Rows<ContradictionRule>();
        var puzzles = await Rows<Puzzle>();
        var puzzleOptions = (await Rows<PuzzleOption>()).ToLookup(row => row.PuzzleId);
        var puzzleAnswers = (await Rows<PuzzleAnswer>()).ToLookup(row => row.PuzzleId);
        var conditionGroups = await Rows<ConditionGroup>();
        var conditionsList = await Rows<CaseCondition>();
        var conditions = conditionsList.ToLookup(row => row.ConditionGroupId);
        var effects = await Rows<CaseEffect>();
        var objectives = await Rows<Objective>();
        Check(category is not null && HasBothLanguages(category.NameEn, category.NameAr)
            && HasBothLanguages(draft.TitleEn, draft.TitleAr)
            && HasBothLanguages(draft.SummaryEn, draft.SummaryAr) && HasBothLanguages(draft.BriefingEn, draft.BriefingAr),
            "Case.Metadata");
        Check(PublicMedia(draft.CoverMediaId, MediaRole.Cover)
            && (draft.MapMediaId is null || PublicMedia(draft.MapMediaId, MediaRole.Map)), "Case.Media");
        Check(chapters.Count > 0 && chapters.All(row => HasBothLanguages(row.TitleEn, row.TitleAr)
            && HasBothLanguages(row.BodyEn, row.BodyAr) && OptionalTranslation(row.CaptionEn, row.CaptionAr)
            && PublicMedia(row.MediaId, MediaRole.Story)), "Story.Content");
        Check(ending.Count > 0 && ending.All(row => HasBothLanguages(row.TitleEn, row.TitleAr)
            && HasBothLanguages(row.BodyEn, row.BodyAr) && OptionalTranslation(row.CaptionEn, row.CaptionAr)
            && HasMedia(row.MediaId, MediaRole.Ending, MediaAccess.Solution)),
            "Ending.Content");
        Check(locations.Any(row => row.StartsAccessible) && locations.All(row =>
            HasBothLanguages(row.TitleEn, row.TitleAr) && HasBothLanguages(row.DescriptionEn, row.DescriptionAr)
            && PublicMedia(row.PanoramaMediaId, MediaRole.Panorama)
            && (row.MapX is null || draft.MapMediaId.HasValue)), "Location.Content");
        Check(locations.All(row =>
                (row.MapX is null && row.MapY is null)
                || (row.MapX is decimal mx && row.MapY is decimal my && IsNormalizedPoint(mx, my)))
            && hotspots.All(row => IsNormalizedPoint(row.X, row.Y)), "Location.Coordinates");

        var evidenceWithPages = pages.Select(row => row.EvidenceId).ToHashSet();
        Check(evidence.Count > 0 && evidence.All(row => HasBothLanguages(row.NameEn, row.NameAr)
            && HasBothLanguages(row.DescriptionEn, row.DescriptionAr) && evidenceWithPages.Contains(row.Id)),
            "Evidence.Content");
        Check(pages.All(row => InvestigationMedia(row.MediaId, MediaRole.Evidence)
            && OptionalTranslation(row.TranscriptionEn, row.TranscriptionAr)
            && (!row.SupportedTools.HasFlag(EvidenceTools.Scanner)
                || HasBothLanguages(row.TranscriptionEn, row.TranscriptionAr))), "Evidence.PageContent");
        Check(details.All(row => HasBothLanguages(row.LabelEn, row.LabelAr)
            && HasBothLanguages(row.DescriptionEn, row.DescriptionAr)
            && pagesById.TryGetValue(row.EvidencePageId, out var page) && page.SupportedTools.HasFlag(row.RequiredTool)
            && (row.DetailMediaId is null || InvestigationMedia(row.DetailMediaId, MediaRole.Detail))), "Evidence.DetailContent");
        Check(details.All(row => IsNormalizedPoint(row.X, row.Y)
            && IsOptionalCropInBounds(row.CropX, row.CropY, row.CropWidth, row.CropHeight)), "Evidence.DetailCoordinates");
        Check(hotspots.All(row => HasBothLanguages(row.LabelEn, row.LabelAr)
            && HasBothLanguages(row.ObservationEn, row.ObservationAr)), "Location.HotspotContent");

        Check(suspects.Count > 0 && suspects.All(row => HasBothLanguages(row.NameEn, row.NameAr)
            && HasBothLanguages(row.RoleEn, row.RoleAr) && HasBothLanguages(row.BackgroundEn, row.BackgroundAr)
            && OptionalTranslation(row.PotentialMotiveEn, row.PotentialMotiveAr)
            && PublicMedia(row.PortraitMediaId, MediaRole.Portrait)), "Character.Content");
        Check(motives.Count > 0 && motives.All(row => HasBothLanguages(row.TextEn, row.TextAr)), "Motive.Content");
        Check(relationships.All(row => HasBothLanguages(row.LabelEn, row.LabelAr)), "Relationship.Content");
        Check(questions.All(row => HasBothLanguages(row.QuestionEn, row.QuestionAr)
            && interviewAnswers.TryGetValue(row.Id, out var answer) && HasBothLanguages(answer.AnswerEn, answer.AnswerAr)),
            "Interview.Content");
        Check(timeline.All(row => HasBothLanguages(row.DisplayTimeEn, row.DisplayTimeAr)
            && HasBothLanguages(row.TitleEn, row.TitleAr) && HasBothLanguages(row.DetailsEn, row.DetailsAr)), "Timeline.Content");
        Check(hints.All(row => HasBothLanguages(row.TextEn, row.TextAr)), "Hint.Content");
        Check(comparisons.All(row => HasBothLanguages(row.ResultEn, row.ResultAr)), "Comparison.Content");
        Check(contradictions.All(row => HasBothLanguages(row.ExplanationEn, row.ExplanationAr)), "Contradiction.Content");
        Check(puzzles.All(row => HasBothLanguages(row.PromptEn, row.PromptAr)
            && HasBothLanguages(row.SuccessEn, row.SuccessAr)
            && puzzleOptions[row.Id].All(option => HasBothLanguages(option.TextEn, option.TextAr))
            && HasValidPuzzleAnswers(row.Kind, puzzleOptions[row.Id].ToArray(), puzzleAnswers[row.Id].ToArray())),
            "Puzzle.Content");
        Check(conditionGroups.All(row => conditions[row.Id].Any()), "Condition.EmptyGroup");
        Check(objectives.All(row => row.ConditionGroupId.HasValue
            && HasBothLanguages(row.LabelEn, row.LabelAr)), "Objective.Content");
        var suspectIds = suspects.Select(s => s.Id).ToHashSet();
        var motiveIds = motives.Select(m => m.Id).ToHashSet();
        var evidenceIds = evidence.Select(e => e.Id).ToHashSet();
        Check(solution is not null
            && solution.CorrectCharacterId is Guid culpritId && suspectIds.Contains(culpritId)
            && solution.CorrectMotiveOptionId is Guid motiveId && motiveIds.Contains(motiveId)
            && HasBothLanguages(solution.ExplanationEn, solution.ExplanationAr)
            && proof.Any(row => row.IsRequired)
            && proof.All(row => evidenceIds.Contains(row.EvidenceId)),
            "Solution.Content");
        Check(settings is not null && HasValidWeights(settings), "Solution.Weights");

        // Guard against accidental verbatim solution spoilers in public case text or mislabeled ending media.
        var hasSpoiler = mediaList.Any(m => m.Role == MediaRole.Ending && m.Access != MediaAccess.Solution);
        if (!hasSpoiler && solution is not null)
        {
            var publicTexts = new List<string?> { draft.SummaryEn, draft.SummaryAr, draft.BriefingEn, draft.BriefingAr };
            foreach (var ch in chapters)
            {
                publicTexts.Add(ch.BodyEn);
                publicTexts.Add(ch.BodyAr);
            }

            var expEn = solution.ExplanationEn?.Trim() ?? "";
            var expAr = solution.ExplanationAr?.Trim() ?? "";
            if (expEn.Length >= 20 && publicTexts.Any(t => !string.IsNullOrWhiteSpace(t) && t.Contains(expEn, StringComparison.OrdinalIgnoreCase)))
            {
                hasSpoiler = true;
            }
            if (expAr.Length >= 20 && publicTexts.Any(t => !string.IsNullOrWhiteSpace(t) && t.Contains(expAr, StringComparison.OrdinalIgnoreCase)))
            {
                hasSpoiler = true;
            }
        }
        Check(!hasSpoiler, "Case.SpoilerExposure");

        var reachability = CaseReachabilityValidator.Analyze(
            locations, hotspots, evidence, details, questions, puzzles,
            comparisons, contradictions, conditionGroups, conditionsList,
            effects, objectives, proof,
            hints.Select(hint => hint.ConditionGroupId)
                .Concat(relationships.Select(relationship => relationship.ConditionGroupId))
                .OfType<Guid>());

        if (includeReachabilityAndAssets)
        {
            if (mediaStorage is not null && source is null)
            {
                var allMediaValid = mediaList.All(m => HasBothLanguages(m.AltEn, m.AltAr)
                    && mediaStorage.FileExists(caseId, m.StorageName));
                Check(allMediaValid, "Media.Files");
            }

            foreach (var issue in reachability.Issues)
            {
                issues.Add(issue);
            }
        }

        var issueSet = issues.ToHashSet(StringComparer.Ordinal);
        var stepReady = new Dictionary<string, bool>(StringComparer.Ordinal)
        {
            ["metadata"] = !issueSet.Contains("Case.Metadata") && !issueSet.Contains("Case.Media"),
            ["story"] = !issueSet.Contains("Story.Content"),
            ["media"] = mediaList.Count > 0 && !issueSet.Contains("Media.Files") && mediaList.All(m => HasBothLanguages(m.AltEn, m.AltAr)),
            ["locations"] = !issueSet.Contains("Location.Content") && !issueSet.Contains("Location.HotspotContent") && !issueSet.Contains("Location.Coordinates"),
            ["characters"] = !issueSet.Contains("Character.Content") && !issueSet.Contains("Motive.Content") && !issueSet.Contains("Relationship.Content"),
            ["evidence"] = !issueSet.Contains("Evidence.Content") && !issueSet.Contains("Evidence.PageContent") && !issueSet.Contains("Evidence.DetailContent") && !issueSet.Contains("Evidence.DetailCoordinates"),
            ["interrogation"] = !issueSet.Contains("Interview.Content") && !issueSet.Contains("Timeline.Content"),
            ["rules"] = !issueSet.Contains("Hint.Content") && !issueSet.Contains("Comparison.Content") && !issueSet.Contains("Contradiction.Content")
                && !issueSet.Contains("Puzzle.Content") && !issueSet.Contains("Condition.EmptyGroup") && !issueSet.Contains("Objective.Content")
                && !issueSet.Contains("Reachability.UnreachableGate") && !issueSet.Contains("Reachability.RequiredObjective"),
            ["solution"] = !issueSet.Contains("Solution.Content") && !issueSet.Contains("Solution.Weights")
                && !issueSet.Contains("Ending.Content") && !issueSet.Contains("Reachability.RequiredEvidence") && !issueSet.Contains("Case.SpoilerExposure")
        };

        return new CaseValidationReport(issues.Count == 0, issues, reachability, stepReady);

        Task<List<T>> Rows<T>() where T : class, ICaseEntity => source is null
            ? db.Set<T>().AsNoTracking().Where(row => row.CaseId == caseId).ToListAsync(cancellationToken)
            : Task.FromResult(source.OfType<T>().ToList());

        bool HasMedia(Guid? id, MediaRole role, MediaAccess access) =>
            id is Guid mediaId && media.TryGetValue(mediaId, out var row)
            && row.Role == role && row.Access == access && HasBothLanguages(row.AltEn, row.AltAr);

        bool PublicMedia(Guid? id, MediaRole role) => HasMedia(id, role, MediaAccess.PublicCase);
        bool InvestigationMedia(Guid? id, MediaRole role) =>
            PublicMedia(id, role) || HasMedia(id, role, MediaAccess.LockedDetail);

        static bool OptionalTranslation(string? english, string? arabic) =>
            (string.IsNullOrWhiteSpace(english) && string.IsNullOrWhiteSpace(arabic))
            || HasBothLanguages(english, arabic);

        void Check(bool valid, string issue)
        {
            if (!valid)
            {
                issues.Add(issue);
            }
        }
    }
}
