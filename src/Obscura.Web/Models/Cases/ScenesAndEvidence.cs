using System.ComponentModel.DataAnnotations;

namespace Obscura.Web.Models.Cases;

public sealed class Location : ICaseEntity
{
    public Guid CaseId { get; set; }
    public Guid Id { get; set; } = Guid.NewGuid();
    [MaxLength(80)]
    public string Key { get; set; } = "";
    public int Order { get; set; }
    [MaxLength(200)]
    public string TitleEn { get; set; } = "";
    [MaxLength(200)]
    public string TitleAr { get; set; } = "";
    public string? DescriptionEn { get; set; }
    public string? DescriptionAr { get; set; }
    public Guid? PanoramaMediaId { get; set; }
    public decimal? MapX { get; set; }
    public decimal? MapY { get; set; }
    public bool StartsAccessible { get; set; }
    public Guid? ConditionGroupId { get; set; }
}

public sealed class SceneHotspot : ICaseEntity
{
    public Guid CaseId { get; set; }
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid LocationId { get; set; }
    [MaxLength(80)]
    public string Key { get; set; } = "";
    public decimal X { get; set; }
    public decimal Y { get; set; }
    [MaxLength(200)]
    public string LabelEn { get; set; } = "";
    [MaxLength(200)]
    public string LabelAr { get; set; } = "";
    public string ObservationEn { get; set; } = "";
    public string ObservationAr { get; set; } = "";
    public Guid? EvidenceId { get; set; }
    public Guid? ConditionGroupId { get; set; }
}

public sealed class Evidence : ICaseEntity
{
    public Guid CaseId { get; set; }
    public Guid Id { get; set; } = Guid.NewGuid();
    [MaxLength(80)]
    public string Key { get; set; } = "";
    public int Order { get; set; }
    public EvidenceKind Kind { get; set; }
    [MaxLength(200)]
    public string NameEn { get; set; } = "";
    [MaxLength(200)]
    public string NameAr { get; set; } = "";
    public string? DescriptionEn { get; set; }
    public string? DescriptionAr { get; set; }
    public Guid? LocationId { get; set; }
    public bool StartsAvailable { get; set; }
    public Guid? ConditionGroupId { get; set; }
}

public sealed class EvidencePage : ICaseEntity
{
    public Guid CaseId { get; set; }
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid EvidenceId { get; set; }
    public int Order { get; set; }
    public EvidencePageRole Role { get; set; }
    public Guid? MediaId { get; set; }
    public string? TranscriptionEn { get; set; }
    public string? TranscriptionAr { get; set; }
    public EvidenceTools SupportedTools { get; set; }
}

public sealed class EvidenceDetail : ICaseEntity
{
    public Guid CaseId { get; set; }
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid EvidenceId { get; set; }
    public Guid EvidencePageId { get; set; }
    [MaxLength(80)]
    public string Key { get; set; } = "";
    public decimal X { get; set; }
    public decimal Y { get; set; }
    [MaxLength(200)]
    public string LabelEn { get; set; } = "";
    [MaxLength(200)]
    public string LabelAr { get; set; } = "";
    public string DescriptionEn { get; set; } = "";
    public string DescriptionAr { get; set; } = "";
    public EvidenceTools RequiredTool { get; set; }
    public Guid? ConditionGroupId { get; set; }
    public Guid? LinkedEvidenceId { get; set; }
    public Guid? DetailMediaId { get; set; }
    public decimal? CropX { get; set; }
    public decimal? CropY { get; set; }
    public decimal? CropWidth { get; set; }
    public decimal? CropHeight { get; set; }
}
