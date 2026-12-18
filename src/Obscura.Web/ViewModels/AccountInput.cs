using System.ComponentModel.DataAnnotations;

namespace Obscura.Web.ViewModels;

public class LoginInput
{
    [Required(ErrorMessage = "EmailRequired")]
    [EmailAddress(ErrorMessage = "EmailInvalid")]
    [StringLength(256, ErrorMessage = "EmailInvalid")]
    public string? Email { get; set; }

    [Required(ErrorMessage = "PasswordRequired")]
    [StringLength(128, ErrorMessage = "PasswordMaximum")]
    [DataType(DataType.Password)]
    public string? Password { get; set; }

    public string? ReturnUrl { get; set; }
}

public sealed class RegisterInput : LoginInput
{
    [Required(ErrorMessage = "ConfirmationRequired")]
    [StringLength(128, ErrorMessage = "PasswordMaximum")]
    [Compare(nameof(Password), ErrorMessage = "PasswordsDoNotMatch")]
    [DataType(DataType.Password)]
    public string? ConfirmPassword { get; set; }
}
