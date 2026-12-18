using System.ComponentModel.DataAnnotations;

namespace Obscura.Web.Models.Cases;

public sealed class Character : ICaseEntity
{
    public Guid CaseId { get; set; }
    public Guid Id { get; set; } = Guid.NewGuid();
    [MaxLength(80)]
    public string Key { get; set; } = "";
    public int Order { get; set; }
    [MaxLength(160)]
    public string NameEn { get; set; } = "";
    [MaxLength(160)]
    public string NameAr { get; set; } = "";
    [MaxLength(160)]
    public string RoleEn { get; set; } = "";
    [MaxLength(160)]
    public string RoleAr { get; set; } = "";
    public string? BackgroundEn { get; set; }
    public string? BackgroundAr { get; set; }
    public string? PotentialMotiveEn { get; set; }
    public string? PotentialMotiveAr { get; set; }
    public Guid? PortraitMediaId { get; set; }
}

public sealed class CharacterRelationship : ICaseEntity
{
    public Guid CaseId { get; set; }
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid FromCharacterId { get; set; }
    public Guid ToCharacterId { get; set; }
    [MaxLength(200)]
    public string LabelEn { get; set; } = "";
    [MaxLength(200)]
    public string LabelAr { get; set; } = "";
    public Guid? ConditionGroupId { get; set; }
}

public sealed class MotiveOption : ICaseEntity
{
    public Guid CaseId { get; set; }
    public Guid Id { get; set; } = Guid.NewGuid();
    [MaxLength(80)]
    public string Key { get; set; } = "";
    public int Order { get; set; }
    public string TextEn { get; set; } = "";
    public string TextAr { get; set; } = "";
}

public sealed class InterviewQuestion : ICaseEntity
{
    public Guid CaseId { get; set; }
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid CharacterId { get; set; }
    [MaxLength(80)]
    public string Key { get; set; } = "";
    public int Order { get; set; }
    public string QuestionEn { get; set; } = "";
    public string QuestionAr { get; set; } = "";
    public Guid? ConditionGroupId { get; set; }
}

public sealed class TimelineEvent : ICaseEntity
{
    public Guid CaseId { get; set; }
    public Guid Id { get; set; } = Guid.NewGuid();
    [MaxLength(80)]
    public string Key { get; set; } = "";
    public int Order { get; set; }
    [MaxLength(100)]
    public string DisplayTimeEn { get; set; } = "";
    [MaxLength(100)]
    public string DisplayTimeAr { get; set; } = "";
    [MaxLength(200)]
    public string TitleEn { get; set; } = "";
    [MaxLength(200)]
    public string TitleAr { get; set; } = "";
    public string DetailsEn { get; set; } = "";
    public string DetailsAr { get; set; } = "";
    public Guid? EvidenceId { get; set; }
    public Guid? InterviewQuestionId { get; set; }
}

public sealed class Hint : ICaseEntity
{
    public Guid CaseId { get; set; }
    public Guid Id { get; set; } = Guid.NewGuid();
    public int Order { get; set; }
    public string TextEn { get; set; } = "";
    public string TextAr { get; set; } = "";
    public int Cost { get; set; }
    public Guid? ConditionGroupId { get; set; }
}
