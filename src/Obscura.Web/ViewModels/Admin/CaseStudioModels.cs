using System.ComponentModel.DataAnnotations;
using Obscura.Web.Models.Cases;
using Obscura.Web.Models.Cases.Private;
using Obscura.Web.Services.Cases;

namespace Obscura.Web.ViewModels.Admin;

public abstract class RevisionBoundInput
{
    public int ExpectedRevision { get; set; }
}

public sealed class CaseMetadataInput : RevisionBoundInput
{
    [Required(ErrorMessage = "AdminCodeRequired")]
    [RegularExpression(@"^[A-Z0-9]+(-[A-Z0-9]+)*$", ErrorMessage = "AdminCodeFormat")]
    [StringLength(40)]
    public string Code { get; set; } = "";

    [Required(ErrorMessage = "AdminSlugRequired")]
    [RegularExpression(@"^[a-z0-9]+(-[a-z0-9]+)*$", ErrorMessage = "AdminKeyFormat")]
    [StringLength(100)]
    public string Slug { get; set; } = "";

    public Guid? CategoryId { get; set; }
    public CaseDifficulty Difficulty { get; set; }

    [Required(ErrorMessage = "AdminTitleEnRequired")]
    [StringLength(200)]
    public string TitleEn { get; set; } = "";

    [StringLength(200)]
    public string? TitleAr { get; set; }

    [StringLength(2000)]
    public string? SummaryEn { get; set; }

    [StringLength(2000)]
    public string? SummaryAr { get; set; }

    [StringLength(8000)]
    public string? BriefingEn { get; set; }

    [StringLength(8000)]
    public string? BriefingAr { get; set; }

    public Guid? CoverMediaId { get; set; }
    public Guid? MapMediaId { get; set; }
}

public sealed class StoryChapterInput : RevisionBoundInput
{
    public Guid? Id { get; set; }
    [Range(0, 999)]
    public int Order { get; set; }
    [StringLength(200)]
    public string? TitleEn { get; set; }
    [StringLength(200)]
    public string? TitleAr { get; set; }
    [StringLength(12000)]
    public string? BodyEn { get; set; }
    [StringLength(12000)]
    public string? BodyAr { get; set; }
    public Guid? MediaId { get; set; }
    [StringLength(500)]
    public string? CaptionEn { get; set; }
    [StringLength(500)]
    public string? CaptionAr { get; set; }
}

public sealed class LocationInput : RevisionBoundInput
{
    public Guid? Id { get; set; }
    [Required(ErrorMessage = "AdminKeyRequired")]
    [RegularExpression(@"^[a-z0-9]+(-[a-z0-9]+)*$", ErrorMessage = "AdminKeyFormat")]
    [StringLength(80)]
    public string Key { get; set; } = "";
    [Range(0, 999)]
    public int Order { get; set; }
    [StringLength(200)]
    public string? TitleEn { get; set; }
    [StringLength(200)]
    public string? TitleAr { get; set; }
    [StringLength(4000)]
    public string? DescriptionEn { get; set; }
    [StringLength(4000)]
    public string? DescriptionAr { get; set; }
    public Guid? PanoramaMediaId { get; set; }
    public decimal? MapX { get; set; }
    public decimal? MapY { get; set; }
    public bool StartsAccessible { get; set; } = true;
    public Guid? ConditionGroupId { get; set; }
}

public sealed class SceneHotspotInput : RevisionBoundInput
{
    public Guid? Id { get; set; }
    [Required]
    public Guid LocationId { get; set; }
    [Required(ErrorMessage = "AdminKeyRequired")]
    [RegularExpression(@"^[a-z0-9]+(-[a-z0-9]+)*$", ErrorMessage = "AdminKeyFormat")]
    [StringLength(80)]
    public string Key { get; set; } = "";
    [Range(0, 1)]
    public decimal X { get; set; }
    [Range(0, 1)]
    public decimal Y { get; set; }
    [StringLength(200)]
    public string? LabelEn { get; set; }
    [StringLength(200)]
    public string? LabelAr { get; set; }
    [StringLength(4000)]
    public string? ObservationEn { get; set; }
    [StringLength(4000)]
    public string? ObservationAr { get; set; }
    public Guid? EvidenceId { get; set; }
    public Guid? ConditionGroupId { get; set; }
}

public sealed class MapPositionInput : RevisionBoundInput
{
    [Required]
    public Guid LocationId { get; set; }
    public decimal? MapX { get; set; }
    public decimal? MapY { get; set; }
}

public sealed class CharacterInput : RevisionBoundInput
{
    public Guid? Id { get; set; }
    [Required(ErrorMessage = "AdminKeyRequired")]
    [RegularExpression(@"^[a-z0-9]+(-[a-z0-9]+)*$", ErrorMessage = "AdminKeyFormat")]
    [StringLength(80)]
    public string Key { get; set; } = "";
    [Range(0, 999)]
    public int Order { get; set; }
    [StringLength(160)]
    public string? NameEn { get; set; }
    [StringLength(160)]
    public string? NameAr { get; set; }
    [StringLength(160)]
    public string? RoleEn { get; set; }
    [StringLength(160)]
    public string? RoleAr { get; set; }
    [StringLength(4000)]
    public string? BackgroundEn { get; set; }
    [StringLength(4000)]
    public string? BackgroundAr { get; set; }
    [StringLength(2000)]
    public string? PotentialMotiveEn { get; set; }
    [StringLength(2000)]
    public string? PotentialMotiveAr { get; set; }
    public Guid? PortraitMediaId { get; set; }
}

public sealed class RelationshipInput : RevisionBoundInput
{
    public Guid? Id { get; set; }
    [Required]
    public Guid FromCharacterId { get; set; }
    [Required]
    public Guid ToCharacterId { get; set; }
    [StringLength(200)]
    public string? LabelEn { get; set; }
    [StringLength(200)]
    public string? LabelAr { get; set; }
    public Guid? ConditionGroupId { get; set; }
}

public sealed class MotiveOptionInput : RevisionBoundInput
{
    public Guid? Id { get; set; }
    [Required(ErrorMessage = "AdminKeyRequired")]
    [RegularExpression(@"^[a-z0-9]+(-[a-z0-9]+)*$", ErrorMessage = "AdminKeyFormat")]
    [StringLength(80)]
    public string Key { get; set; } = "";
    [Range(0, 999)]
    public int Order { get; set; }
    [StringLength(500)]
    public string? TextEn { get; set; }
    [StringLength(500)]
    public string? TextAr { get; set; }
}

public sealed class EvidenceInput : RevisionBoundInput
{
    public Guid? Id { get; set; }
    [Required(ErrorMessage = "AdminKeyRequired")]
    [RegularExpression(@"^[a-z0-9]+(-[a-z0-9]+)*$", ErrorMessage = "AdminKeyFormat")]
    [StringLength(80)]
    public string Key { get; set; } = "";
    [Range(0, 999)]
    public int Order { get; set; }
    public EvidenceKind Kind { get; set; }
    [StringLength(200)]
    public string? NameEn { get; set; }
    [StringLength(200)]
    public string? NameAr { get; set; }
    [StringLength(4000)]
    public string? DescriptionEn { get; set; }
    [StringLength(4000)]
    public string? DescriptionAr { get; set; }
    public Guid? LocationId { get; set; }
    public bool StartsAvailable { get; set; }
    public Guid? ConditionGroupId { get; set; }
}

public sealed class EvidencePageInput : RevisionBoundInput
{
    public Guid? Id { get; set; }
    [Required]
    public Guid EvidenceId { get; set; }
    [Range(0, 999)]
    public int Order { get; set; }
    public EvidencePageRole Role { get; set; } = EvidencePageRole.Page;
    public Guid? MediaId { get; set; }
    [StringLength(8000)]
    public string? TranscriptionEn { get; set; }
    [StringLength(8000)]
    public string? TranscriptionAr { get; set; }
    public bool ToolMagnifier { get; set; }
    public bool ToolFlashlight { get; set; }
    public bool ToolUltraviolet { get; set; }
    public bool ToolScanner { get; set; }
    public bool ToolCompare { get; set; }

    public EvidenceTools ToFlags()
    {
        var flags = EvidenceTools.None;
        if (ToolMagnifier) flags |= EvidenceTools.Magnifier;
        if (ToolFlashlight) flags |= EvidenceTools.Flashlight;
        if (ToolUltraviolet) flags |= EvidenceTools.Ultraviolet;
        if (ToolScanner) flags |= EvidenceTools.Scanner;
        if (ToolCompare) flags |= EvidenceTools.Compare;
        return flags;
    }
}

public sealed class EvidenceDetailInput : RevisionBoundInput
{
    public Guid? Id { get; set; }
    [Required]
    public Guid EvidencePageId { get; set; }
    [Required(ErrorMessage = "AdminKeyRequired")]
    [RegularExpression(@"^[a-z0-9]+(-[a-z0-9]+)*$", ErrorMessage = "AdminKeyFormat")]
    [StringLength(80)]
    public string Key { get; set; } = "";
    [Range(0, 1)]
    public decimal X { get; set; }
    [Range(0, 1)]
    public decimal Y { get; set; }
    [StringLength(200)]
    public string? LabelEn { get; set; }
    [StringLength(200)]
    public string? LabelAr { get; set; }
    [StringLength(4000)]
    public string? DescriptionEn { get; set; }
    [StringLength(4000)]
    public string? DescriptionAr { get; set; }
    public EvidenceTools RequiredTool { get; set; } = EvidenceTools.None;
    public Guid? ConditionGroupId { get; set; }
    public Guid? LinkedEvidenceId { get; set; }
    public Guid? DetailMediaId { get; set; }
    public decimal? CropX { get; set; }
    public decimal? CropY { get; set; }
    public decimal? CropWidth { get; set; }
    public decimal? CropHeight { get; set; }
}

public sealed class InterviewQuestionInput : RevisionBoundInput
{
    public Guid? Id { get; set; }
    [Required]
    public Guid CharacterId { get; set; }
    [Required(ErrorMessage = "AdminKeyRequired")]
    [RegularExpression(@"^[a-z0-9]+(-[a-z0-9]+)*$", ErrorMessage = "AdminKeyFormat")]
    [StringLength(80)]
    public string Key { get; set; } = "";
    [Range(0, 999)]
    public int Order { get; set; }
    [StringLength(2000)]
    public string? QuestionEn { get; set; }
    [StringLength(2000)]
    public string? QuestionAr { get; set; }
    [StringLength(6000)]
    public string? AnswerEn { get; set; }
    [StringLength(6000)]
    public string? AnswerAr { get; set; }
    public Guid? ConditionGroupId { get; set; }
}

public sealed class TimelineEventInput : RevisionBoundInput
{
    public Guid? Id { get; set; }
    [Required(ErrorMessage = "AdminKeyRequired")]
    [RegularExpression(@"^[a-z0-9]+(-[a-z0-9]+)*$", ErrorMessage = "AdminKeyFormat")]
    [StringLength(80)]
    public string Key { get; set; } = "";
    [Range(0, 999)]
    public int Order { get; set; }
    [StringLength(100)]
    public string? DisplayTimeEn { get; set; }
    [StringLength(100)]
    public string? DisplayTimeAr { get; set; }
    [StringLength(200)]
    public string? TitleEn { get; set; }
    [StringLength(200)]
    public string? TitleAr { get; set; }
    [StringLength(4000)]
    public string? DetailsEn { get; set; }
    [StringLength(4000)]
    public string? DetailsAr { get; set; }
    public Guid? EvidenceId { get; set; }
    public Guid? InterviewQuestionId { get; set; }
}

public sealed class HintInput : RevisionBoundInput
{
    public Guid? Id { get; set; }
    [Range(0, 999)]
    public int Order { get; set; }
    [Range(0, 100)]
    public int Cost { get; set; }
    [StringLength(2000)]
    public string? TextEn { get; set; }
    [StringLength(2000)]
    public string? TextAr { get; set; }
    public Guid? ConditionGroupId { get; set; }
}

public sealed class ComparisonRuleInput : RevisionBoundInput
{
    public Guid? Id { get; set; }
    [Required]
    public Guid FirstEvidenceId { get; set; }
    [Required]
    public Guid SecondEvidenceId { get; set; }
    [StringLength(4000)]
    public string? ResultEn { get; set; }
    [StringLength(4000)]
    public string? ResultAr { get; set; }
    public Guid? ConditionGroupId { get; set; }
}

public sealed class ContradictionRuleInput : RevisionBoundInput
{
    public Guid? Id { get; set; }
    [Required]
    public Guid InterviewQuestionId { get; set; }
    [Required]
    public Guid EvidenceId { get; set; }
    public Guid? EvidenceDetailId { get; set; }
    [StringLength(4000)]
    public string? ExplanationEn { get; set; }
    [StringLength(4000)]
    public string? ExplanationAr { get; set; }
}

public sealed class PuzzleInput : RevisionBoundInput
{
    public Guid? Id { get; set; }
    [Required(ErrorMessage = "AdminKeyRequired")]
    [RegularExpression(@"^[a-z0-9]+(-[a-z0-9]+)*$", ErrorMessage = "AdminKeyFormat")]
    [StringLength(80)]
    public string Key { get; set; } = "";
    [Range(0, 999)]
    public int Order { get; set; }
    public PuzzleKind Kind { get; set; }
    [StringLength(4000)]
    public string? PromptEn { get; set; }
    [StringLength(4000)]
    public string? PromptAr { get; set; }
    [StringLength(2000)]
    public string? SuccessEn { get; set; }
    [StringLength(2000)]
    public string? SuccessAr { get; set; }
    public Guid? ConditionGroupId { get; set; }
}

public sealed class PuzzleOptionInput : RevisionBoundInput
{
    public Guid? Id { get; set; }
    [Required]
    public Guid PuzzleId { get; set; }
    [Required(ErrorMessage = "AdminKeyRequired")]
    [RegularExpression(@"^[a-z0-9]+(-[a-z0-9]+)*$", ErrorMessage = "AdminKeyFormat")]
    [StringLength(80)]
    public string Key { get; set; } = "";
    [Range(0, 999)]
    public int Order { get; set; }
    [StringLength(1000)]
    public string? TextEn { get; set; }
    [StringLength(1000)]
    public string? TextAr { get; set; }
}

public sealed class PuzzleAnswerInput : RevisionBoundInput
{
    public Guid? Id { get; set; }
    [Required]
    public Guid PuzzleId { get; set; }
    [Range(0, 999)]
    public int Order { get; set; }
    public Guid? PuzzleOptionId { get; set; }
    [StringLength(1000)]
    public string? TextEn { get; set; }
    [StringLength(1000)]
    public string? TextAr { get; set; }
    public decimal? Number { get; set; }
}

public sealed class ConditionGroupInput : RevisionBoundInput
{
    public Guid? Id { get; set; }
    [Required(ErrorMessage = "AdminKeyRequired")]
    [RegularExpression(@"^[a-z0-9]+(-[a-z0-9]+)*$", ErrorMessage = "AdminKeyFormat")]
    [StringLength(80)]
    public string Key { get; set; } = "";
    public ConditionMode Mode { get; set; } = ConditionMode.All;
}

public sealed class CaseConditionInput : RevisionBoundInput
{
    public Guid? Id { get; set; }
    [Required]
    public Guid ConditionGroupId { get; set; }
    [Range(0, 999)]
    public int Order { get; set; }
    public ConditionKind Kind { get; set; }
    public Guid? EvidenceId { get; set; }
    public Guid? EvidenceDetailId { get; set; }
    public Guid? InterviewQuestionId { get; set; }
    public Guid? PuzzleId { get; set; }
    public Guid? ContradictionRuleId { get; set; }
    public Guid? LocationId { get; set; }
    public Guid? ObjectiveId { get; set; }
    public Guid? ComparisonRuleId { get; set; }
    [Range(1, 100)]
    public int? MinimumCount { get; set; }
}

public sealed class CaseEffectInput : RevisionBoundInput
{
    public Guid? Id { get; set; }
    public EffectTrigger Trigger { get; set; }
    public Guid? SceneHotspotId { get; set; }
    public Guid? SourceDetailId { get; set; }
    public Guid? SourceQuestionId { get; set; }
    public Guid? PuzzleId { get; set; }
    public Guid? ComparisonRuleId { get; set; }
    public Guid? ContradictionRuleId { get; set; }
    public Guid? ConditionGroupId { get; set; }
    public EffectTarget Target { get; set; }
    public Guid? EvidenceId { get; set; }
    public Guid? EvidenceDetailId { get; set; }
    public Guid? InterviewQuestionId { get; set; }
    public Guid? LocationId { get; set; }
    public Guid? ObjectiveId { get; set; }
}

public sealed class ObjectiveInput : RevisionBoundInput
{
    public Guid? Id { get; set; }
    [Required(ErrorMessage = "AdminKeyRequired")]
    [RegularExpression(@"^[a-z0-9]+(-[a-z0-9]+)*$", ErrorMessage = "AdminKeyFormat")]
    [StringLength(80)]
    public string Key { get; set; } = "";
    [Range(0, 999)]
    public int Order { get; set; }
    [StringLength(200)]
    public string? LabelEn { get; set; }
    [StringLength(200)]
    public string? LabelAr { get; set; }
    public Guid? ConditionGroupId { get; set; }
    public bool IsRequired { get; set; } = true;
}

public sealed class SolutionInput : RevisionBoundInput
{
    public Guid? CorrectCharacterId { get; set; }
    public Guid? CorrectMotiveOptionId { get; set; }
    [StringLength(8000)]
    public string? ExplanationEn { get; set; }
    [StringLength(8000)]
    public string? ExplanationAr { get; set; }
}

public sealed class SolutionEvidenceInput : RevisionBoundInput
{
    public Guid? Id { get; set; }
    [Required]
    public Guid EvidenceId { get; set; }
    public bool IsRequired { get; set; }
    [Range(0, 100)]
    public int Weight { get; set; }
}

public sealed class EvaluationSettingsInput : RevisionBoundInput
{
    [Range(0, 100)]
    public int SuspectWeight { get; set; } = 40;
    [Range(0, 100)]
    public int MotiveWeight { get; set; } = 20;
    [Range(0, 100)]
    public int EvidenceWeight { get; set; } = 30;
    [Range(0, 100)]
    public int HintsWeight { get; set; } = 10;
}

public sealed class EndingChapterInput : RevisionBoundInput
{
    public Guid? Id { get; set; }
    [Range(0, 999)]
    public int Order { get; set; }
    [StringLength(200)]
    public string? TitleEn { get; set; }
    [StringLength(200)]
    public string? TitleAr { get; set; }
    [StringLength(12000)]
    public string? BodyEn { get; set; }
    [StringLength(12000)]
    public string? BodyAr { get; set; }
    public Guid? MediaId { get; set; }
    [StringLength(500)]
    public string? CaptionEn { get; set; }
    [StringLength(500)]
    public string? CaptionAr { get; set; }
}

public sealed record CaseStudioNavigation(Guid CaseId, string ActiveStep, IReadOnlyDictionary<string, bool> StepReady);

public sealed class CaseStudioShellViewModel
{
    public required CaseFile Case { get; init; }
    public required string ActiveStep { get; init; }
    public string? CategoryLabel { get; init; }
    public IReadOnlyDictionary<string, bool> StepReady { get; init; } = new Dictionary<string, bool>();
    public IReadOnlyList<Category> Categories { get; init; } = [];
    public IReadOnlyList<CaseMedia> Media { get; init; } = [];
    public IReadOnlyList<ConditionGroup> ConditionGroups { get; init; } = [];
    public IReadOnlyList<StoryChapter> StoryChapters { get; init; } = [];
    public IReadOnlyList<Location> Locations { get; init; } = [];
    public IReadOnlyList<SceneHotspot> Hotspots { get; init; } = [];
    public IReadOnlyList<Evidence> Evidence { get; init; } = [];
    public IReadOnlyList<EvidencePage> EvidencePages { get; init; } = [];
    public IReadOnlyList<EvidenceDetail> EvidenceDetails { get; init; } = [];
    public IReadOnlyList<Character> Characters { get; init; } = [];
    public IReadOnlyList<CharacterRelationship> Relationships { get; init; } = [];
    public IReadOnlyList<MotiveOption> Motives { get; init; } = [];
    public IReadOnlyList<InterviewQuestion> Questions { get; init; } = [];
    public IReadOnlyList<InterviewAnswer> Answers { get; init; } = [];
    public IReadOnlyList<TimelineEvent> Timeline { get; init; } = [];
    public IReadOnlyList<Hint> Hints { get; init; } = [];
    public IReadOnlyList<ComparisonRule> Comparisons { get; init; } = [];
    public IReadOnlyList<ContradictionRule> Contradictions { get; init; } = [];
    public IReadOnlyList<Puzzle> Puzzles { get; init; } = [];
    public IReadOnlyList<PuzzleOption> PuzzleOptions { get; init; } = [];
    public IReadOnlyList<PuzzleAnswer> PuzzleAnswers { get; init; } = [];
    public IReadOnlyList<CaseCondition> Conditions { get; init; } = [];
    public IReadOnlyList<CaseEffect> Effects { get; init; } = [];
    public IReadOnlyList<Objective> Objectives { get; init; } = [];
    public CaseSolution? Solution { get; init; }
    public IReadOnlyList<SolutionEvidence> SolutionEvidence { get; init; } = [];
    public EvaluationSettings? EvaluationSettings { get; init; }
    public IReadOnlyList<EndingChapter> EndingChapters { get; init; } = [];
    public CaseValidationReport? Validation { get; init; }

    public Guid? SelectedLocationId { get; init; }
    public Guid? SelectedEvidenceId { get; init; }
    public Guid? SelectedPageId { get; init; }
}

public sealed class CasePreviewViewModel
{
    public required CaseFile Case { get; init; }
    public Category? Category { get; init; }
    public CaseValidationReport Validation { get; init; } = null!;
    public IReadOnlyList<CaseMedia> Media { get; init; } = [];
    public IReadOnlyList<StoryChapter> StoryChapters { get; init; } = [];
    public IReadOnlyList<Location> Locations { get; init; } = [];
    public IReadOnlyList<SceneHotspot> Hotspots { get; init; } = [];
    public IReadOnlyList<Evidence> Evidence { get; init; } = [];
    public IReadOnlyList<Character> Characters { get; init; } = [];
    public IReadOnlyList<Objective> Objectives { get; init; } = [];
    public IReadOnlyList<EndingChapter> EndingChapters { get; init; } = [];
    public CaseSolution? Solution { get; init; }
}
