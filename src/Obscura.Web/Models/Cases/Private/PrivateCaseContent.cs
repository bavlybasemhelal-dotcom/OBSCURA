using System.ComponentModel.DataAnnotations;

namespace Obscura.Web.Models.Cases.Private;

public sealed class EndingChapter : ICaseEntity
{
    public Guid CaseId { get; set; }
    public Guid Id { get; set; } = Guid.NewGuid();
    public int Order { get; set; }
    [MaxLength(200)]
    public string TitleEn { get; set; } = "";
    [MaxLength(200)]
    public string TitleAr { get; set; } = "";
    public string BodyEn { get; set; } = "";
    public string BodyAr { get; set; } = "";
    public Guid? MediaId { get; set; }
    public string? CaptionEn { get; set; }
    public string? CaptionAr { get; set; }
}

public sealed class InterviewAnswer : ICaseEntity
{
    public Guid CaseId { get; set; }
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid InterviewQuestionId { get; set; }
    public string AnswerEn { get; set; } = "";
    public string AnswerAr { get; set; } = "";
}

public sealed class PuzzleAnswer : ICaseEntity
{
    public Guid CaseId { get; set; }
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid PuzzleId { get; set; }
    public int Order { get; set; }
    public Guid? PuzzleOptionId { get; set; }
    public string? TextEn { get; set; }
    public string? TextAr { get; set; }
    public decimal? Number { get; set; }
}

public sealed class CaseSolution : ICaseEntity
{
    public Guid CaseId { get; set; }
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid? CorrectCharacterId { get; set; }
    public Guid? CorrectMotiveOptionId { get; set; }
    public string ExplanationEn { get; set; } = "";
    public string ExplanationAr { get; set; } = "";
}

public sealed class SolutionEvidence : ICaseEntity
{
    public Guid CaseId { get; set; }
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid CaseSolutionId { get; set; }
    public Guid EvidenceId { get; set; }
    public bool IsRequired { get; set; }
    public int Weight { get; set; }
}

public sealed class EvaluationSettings : ICaseEntity
{
    public Guid CaseId { get; set; }
    public Guid Id { get; set; } = Guid.NewGuid();
    public int SuspectWeight { get; set; } = 40;
    public int MotiveWeight { get; set; } = 20;
    public int EvidenceWeight { get; set; } = 30;
    public int HintsWeight { get; set; } = 10;
}
