using System.ComponentModel.DataAnnotations;

namespace Obscura.Web.Models.Cases;

public sealed class ComparisonRule : ICaseEntity
{
    public Guid CaseId { get; set; }
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid FirstEvidenceId { get; set; }
    public Guid SecondEvidenceId { get; set; }
    public string ResultEn { get; set; } = "";
    public string ResultAr { get; set; } = "";
    public Guid? ConditionGroupId { get; set; }
}

public sealed class ContradictionRule : ICaseEntity
{
    public Guid CaseId { get; set; }
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid InterviewQuestionId { get; set; }
    public Guid EvidenceId { get; set; }
    public Guid? EvidenceDetailId { get; set; }
    public string ExplanationEn { get; set; } = "";
    public string ExplanationAr { get; set; } = "";
}

public sealed class Puzzle : ICaseEntity
{
    public Guid CaseId { get; set; }
    public Guid Id { get; set; } = Guid.NewGuid();
    [MaxLength(80)]
    public string Key { get; set; } = "";
    public int Order { get; set; }
    public PuzzleKind Kind { get; set; }
    public string PromptEn { get; set; } = "";
    public string PromptAr { get; set; } = "";
    public string? SuccessEn { get; set; }
    public string? SuccessAr { get; set; }
    public Guid? ConditionGroupId { get; set; }
}

public sealed class PuzzleOption : ICaseEntity
{
    public Guid CaseId { get; set; }
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid PuzzleId { get; set; }
    [MaxLength(80)]
    public string Key { get; set; } = "";
    public int Order { get; set; }
    public string TextEn { get; set; } = "";
    public string TextAr { get; set; } = "";
}

public sealed class ConditionGroup : ICaseEntity
{
    public Guid CaseId { get; set; }
    public Guid Id { get; set; } = Guid.NewGuid();
    [MaxLength(80)]
    public string Key { get; set; } = "";
    public ConditionMode Mode { get; set; }
}

public sealed class CaseCondition : ICaseEntity
{
    public Guid CaseId { get; set; }
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ConditionGroupId { get; set; }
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
    public int? MinimumCount { get; set; }
}

public sealed class CaseEffect : ICaseEntity
{
    public Guid CaseId { get; set; }
    public Guid Id { get; set; } = Guid.NewGuid();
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

public sealed class Objective : ICaseEntity
{
    public Guid CaseId { get; set; }
    public Guid Id { get; set; } = Guid.NewGuid();
    [MaxLength(80)]
    public string Key { get; set; } = "";
    public int Order { get; set; }
    [MaxLength(200)]
    public string LabelEn { get; set; } = "";
    [MaxLength(200)]
    public string LabelAr { get; set; } = "";
    public Guid? ConditionGroupId { get; set; }
    public bool IsRequired { get; set; }
}
