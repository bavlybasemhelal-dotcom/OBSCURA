using System.ComponentModel.DataAnnotations;

namespace Obscura.Web.ViewModels;

public sealed class DesignShowcaseInput
{
    [Required(ErrorMessage = "ReferenceRequired")]
    [StringLength(48, MinimumLength = 4, ErrorMessage = "ReferenceLength")]
    public string? Reference { get; set; }
}
