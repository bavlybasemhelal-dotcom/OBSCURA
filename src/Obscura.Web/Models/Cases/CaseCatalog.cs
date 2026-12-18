using System.ComponentModel.DataAnnotations;

namespace Obscura.Web.Models.Cases;

public sealed class Category
{
    public Guid Id { get; set; } = Guid.NewGuid();
    [MaxLength(80)]
    public string Slug { get; set; } = "";
    [MaxLength(160)]
    public string NameEn { get; set; } = "";
    [MaxLength(160)]
    public string NameAr { get; set; } = "";
    public string? DescriptionEn { get; set; }
    public string? DescriptionAr { get; set; }
}

public sealed class CaseFile
{
    public Guid Id { get; set; } = Guid.NewGuid();
    [MaxLength(40)]
    public string Code { get; set; } = "";
    [MaxLength(100)]
    public string Slug { get; set; } = "";
    public Guid? CategoryId { get; set; }
    [MaxLength(200)]
    public string TitleEn { get; set; } = "";
    [MaxLength(200)]
    public string TitleAr { get; set; } = "";
    public string? SummaryEn { get; set; }
    public string? SummaryAr { get; set; }
    public string? BriefingEn { get; set; }
    public string? BriefingAr { get; set; }
    public CaseDifficulty Difficulty { get; set; }
    public CaseStatus Status { get; set; }
    public Guid? CoverMediaId { get; set; }
    public Guid? MapMediaId { get; set; }
    public int Revision { get; set; } = 1;
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? PublishedAt { get; set; }
}

public sealed class CaseMedia : ICaseEntity
{
    public Guid CaseId { get; set; }
    public Guid Id { get; set; } = Guid.NewGuid();
    [MaxLength(125)]
    public string StorageName { get; set; } = "";
    [MaxLength(255)]
    public string OriginalName { get; set; } = "";
    [MaxLength(30)]
    public string ContentType { get; set; } = "";
    public long SizeBytes { get; set; }
    public int Width { get; set; }
    public int Height { get; set; }
    public MediaRole Role { get; set; }
    public MediaAccess Access { get; set; }
    [MaxLength(240)]
    public string AltEn { get; set; } = "";
    [MaxLength(240)]
    public string AltAr { get; set; } = "";
}

public sealed class StoryChapter : ICaseEntity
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
