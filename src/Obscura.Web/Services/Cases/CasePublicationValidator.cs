using Microsoft.EntityFrameworkCore;
using Obscura.Web.Data;
using Obscura.Web.Models.Cases;
using Obscura.Web.Models.Cases.Private;
using static Obscura.Web.Services.Cases.CaseAuthoringRules;

namespace Obscura.Web.Services.Cases;

public sealed class CasePublicationValidator(ApplicationDbContext db)
{
    // Check saved structure first. Publication also requires gameplay reachability and asset inspection.
    public async Task<IReadOnlyList<string>> GetStructuralIssuesAsync(Guid caseId,
        CancellationToken cancellationToken = default)
    {
        var draft = await db.Cases.AsNoTracking().SingleOrDefaultAsync(row => row.Id == caseId, cancellationToken);
        if (draft is null)
        {
            return ["Case.NotFound"];
        }

        var issues = new List<string>();
        var media = (await Rows<CaseMedia>()).ToDictionary(row => row.Id);
        var locations = await Rows<Location>();
        var evidence = await Rows<Evidence>();
        var pages = await Rows<EvidencePage>();
        var pagesById = pages.ToDictionary(row => row.Id);
        var suspects = await Rows<Character>();
        var motives = await Rows<MotiveOption>();
        var chapters = await Rows<StoryChapter>();
        var ending = await Rows<EndingChapter>();
        var solution = (await Rows<CaseSolution>()).SingleOrDefault();
        var settings = (await Rows<EvaluationSettings>()).SingleOrDefault();
        var proof = await Rows<SolutionEvidence>();
        var questions = await Rows<InterviewQuestion>();
        var interviewAnswers = (await Rows<InterviewAnswer>()).ToDictionary(answer => answer.InterviewQuestionId);
        var puzzles = await Rows<Puzzle>();
        var puzzleOptions = (await Rows<PuzzleOption>()).ToLookup(row => row.PuzzleId);
        var puzzleAnswers = (await Rows<PuzzleAnswer>()).ToLookup(row => row.PuzzleId);
        var conditionGroups = await Rows<ConditionGroup>();
        var conditions = (await Rows<CaseCondition>()).ToLookup(row => row.ConditionGroupId);
        var category = draft.CategoryId is Guid categoryId
            ? await db.Categories.AsNoTracking().SingleOrDefaultAsync(row => row.Id == categoryId, cancellationToken)
            : null;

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

        var evidenceWithPages = pages.Select(row => row.EvidenceId).ToHashSet();
        Check(evidence.Count > 0 && evidence.All(row => HasBothLanguages(row.NameEn, row.NameAr)
            && HasBothLanguages(row.DescriptionEn, row.DescriptionAr) && evidenceWithPages.Contains(row.Id)),
            "Evidence.Content");
        Check(pages.All(row => InvestigationMedia(row.MediaId, MediaRole.Evidence)
            && OptionalTranslation(row.TranscriptionEn, row.TranscriptionAr)
            && (!row.SupportedTools.HasFlag(EvidenceTools.Scanner)
                || HasBothLanguages(row.TranscriptionEn, row.TranscriptionAr))), "Evidence.PageContent");
        Check((await Rows<EvidenceDetail>()).All(row => HasBothLanguages(row.LabelEn, row.LabelAr)
            && HasBothLanguages(row.DescriptionEn, row.DescriptionAr)
            && pagesById.TryGetValue(row.EvidencePageId, out var page) && page.SupportedTools.HasFlag(row.RequiredTool)
            && (row.DetailMediaId is null || InvestigationMedia(row.DetailMediaId, MediaRole.Detail))), "Evidence.DetailContent");
        Check((await Rows<SceneHotspot>()).All(row => HasBothLanguages(row.LabelEn, row.LabelAr)
            && HasBothLanguages(row.ObservationEn, row.ObservationAr)), "Location.HotspotContent");

        Check(suspects.Count > 0 && suspects.All(row => HasBothLanguages(row.NameEn, row.NameAr)
            && HasBothLanguages(row.RoleEn, row.RoleAr) && HasBothLanguages(row.BackgroundEn, row.BackgroundAr)
            && OptionalTranslation(row.PotentialMotiveEn, row.PotentialMotiveAr)
            && PublicMedia(row.PortraitMediaId, MediaRole.Portrait)), "Character.Content");
        Check(motives.Count > 0 && motives.All(row => HasBothLanguages(row.TextEn, row.TextAr)), "Motive.Content");
        Check((await Rows<CharacterRelationship>()).All(row => HasBothLanguages(row.LabelEn, row.LabelAr)), "Relationship.Content");
        Check(questions.All(row => HasBothLanguages(row.QuestionEn, row.QuestionAr)
            && interviewAnswers.TryGetValue(row.Id, out var answer) && HasBothLanguages(answer.AnswerEn, answer.AnswerAr)),
            "Interview.Content");
        Check((await Rows<TimelineEvent>()).All(row => HasBothLanguages(row.DisplayTimeEn, row.DisplayTimeAr)
            && HasBothLanguages(row.TitleEn, row.TitleAr) && HasBothLanguages(row.DetailsEn, row.DetailsAr)), "Timeline.Content");
        Check((await Rows<Hint>()).All(row => HasBothLanguages(row.TextEn, row.TextAr)), "Hint.Content");
        Check((await Rows<ComparisonRule>()).All(row => HasBothLanguages(row.ResultEn, row.ResultAr)), "Comparison.Content");
        Check((await Rows<ContradictionRule>()).All(row => HasBothLanguages(row.ExplanationEn, row.ExplanationAr)), "Contradiction.Content");
        Check(puzzles.All(row => HasBothLanguages(row.PromptEn, row.PromptAr)
            && HasBothLanguages(row.SuccessEn, row.SuccessAr)
            && puzzleOptions[row.Id].All(option => HasBothLanguages(option.TextEn, option.TextAr))
            && HasValidPuzzleAnswers(row.Kind, puzzleOptions[row.Id].ToArray(), puzzleAnswers[row.Id].ToArray())),
            "Puzzle.Content");
        Check(conditionGroups.All(row => conditions[row.Id].Any()), "Condition.EmptyGroup");
        Check((await Rows<Objective>()).All(row => row.ConditionGroupId.HasValue
            && HasBothLanguages(row.LabelEn, row.LabelAr)), "Objective.Content");
        Check(solution is not null && solution.CorrectCharacterId.HasValue && solution.CorrectMotiveOptionId.HasValue
            && HasBothLanguages(solution.ExplanationEn, solution.ExplanationAr) && proof.Any(row => row.IsRequired),
            "Solution.Content");
        Check(settings is not null && HasValidWeights(settings), "Solution.Weights");

        return issues;

        Task<List<T>> Rows<T>() where T : class, ICaseEntity => db.Set<T>().AsNoTracking()
            .Where(row => row.CaseId == caseId).ToListAsync(cancellationToken);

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
