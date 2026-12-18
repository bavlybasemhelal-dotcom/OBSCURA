using System.ComponentModel.DataAnnotations;
using Obscura.Web.Models.Cases;

namespace Obscura.Web.ViewModels.Admin;

public sealed record AdminDashboardCaseRow(
    Guid Id,
    string Code,
    string Slug,
    string TitleEn,
    string TitleAr,
    string CategoryEn,
    string CategoryAr,
    CaseDifficulty Difficulty,
    CaseStatus Status,
    int Revision,
    DateTimeOffset UpdatedAt);

public sealed class AdminDashboardViewModel
{
    public int TotalCases { get; init; }
    public int DraftCases { get; init; }
    public int PublishedCases { get; init; }
    public int CategoryCount { get; init; }
    public int MediaCount { get; init; }
    public IReadOnlyList<AdminDashboardCaseRow> RecentCases { get; init; } = [];
}

public sealed record CategoryRowViewModel(
    Guid Id,
    string Slug,
    string NameEn,
    string NameAr,
    string? DescriptionEn,
    string? DescriptionAr,
    int CaseCount);

public sealed class CategoryInput
{
    public Guid? Id { get; set; }

    [Required(ErrorMessage = "AdminSlugRequired")]
    [RegularExpression(@"^[a-z0-9]+(-[a-z0-9]+)*$", ErrorMessage = "AdminKeyFormat")]
    [StringLength(80)]
    public string Slug { get; set; } = "";

    [Required(ErrorMessage = "AdminNameEnRequired")]
    [StringLength(160)]
    public string NameEn { get; set; } = "";

    [Required(ErrorMessage = "AdminNameArRequired")]
    [StringLength(160)]
    public string NameAr { get; set; } = "";

    [StringLength(1000)]
    public string? DescriptionEn { get; set; }

    [StringLength(1000)]
    public string? DescriptionAr { get; set; }
}

public sealed class CategoryManagementViewModel
{
    public IReadOnlyList<CategoryRowViewModel> Categories { get; init; } = [];
    public CategoryInput CreateInput { get; init; } = new();
    public CategoryInput? EditInput { get; init; }
}

public sealed class CreateCaseInput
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

    public CaseDifficulty Difficulty { get; set; } = CaseDifficulty.Easy;

    [Required(ErrorMessage = "AdminTitleEnRequired")]
    [StringLength(200)]
    public string TitleEn { get; set; } = "";

    [StringLength(200)]
    public string? TitleAr { get; set; }
}

public sealed class CaseListViewModel
{
    public string? Search { get; init; }
    public CaseStatus? Status { get; init; }
    public CaseDifficulty? Difficulty { get; init; }
    public Guid? CategoryId { get; init; }
    public IReadOnlyList<CategoryRowViewModel> Categories { get; init; } = [];
    public IReadOnlyList<AdminDashboardCaseRow> Cases { get; init; } = [];
}

public sealed class MediaLibraryViewModel
{
    public required CaseFile Case { get; init; }
    public IReadOnlyList<CaseMedia> Items { get; init; } = [];
    public MediaRole? FilterRole { get; init; }
    public IReadOnlyDictionary<string, bool> StepReady { get; init; } = new Dictionary<string, bool>();
}

public sealed class MediaUploadInput
{
    public MediaRole Role { get; set; } = MediaRole.Cover;
    public MediaAccess Access { get; set; } = MediaAccess.PublicCase;

    [StringLength(240)]
    public string? AltEn { get; set; }

    [StringLength(240)]
    public string? AltAr { get; set; }

    public IFormFile? File { get; set; }
}

public sealed class MediaUpdateInput
{
    [Required]
    public Guid MediaId { get; set; }

    public MediaRole Role { get; set; }
    public MediaAccess Access { get; set; }

    [StringLength(240)]
    public string? AltEn { get; set; }

    [StringLength(240)]
    public string? AltAr { get; set; }
}
