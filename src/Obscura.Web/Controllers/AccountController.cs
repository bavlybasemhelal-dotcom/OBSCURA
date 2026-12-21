using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Localization;
using Npgsql;
using Microsoft.EntityFrameworkCore;
using Obscura.Web.Data;
using Obscura.Web.Models;
using Obscura.Web.Services;
using Obscura.Web.ViewModels;

namespace Obscura.Web.Controllers;

[ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
public sealed class AccountController(
    UserManager<ApplicationUser> users,
    SignInManager<ApplicationUser> signIn,
    RoleManager<IdentityRole> roles,
    ApplicationDbContext db,
    IStringLocalizer<SharedResource> text,
    IWebHostEnvironment environment,
    ILogger<AccountController> logger) : Controller
{
    [HttpGet("/Login")]
    public IActionResult Login(string? returnUrl) => LoginPage(AppRoles.User, returnUrl);

    [HttpGet("/Admin/Login")]
    public IActionResult AdminLogin(string? returnUrl) => LoginPage(AppRoles.Admin, returnUrl);

    [HttpPost("/Login")]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting(AccountConfiguration.AttemptsPolicy)]
    public Task<IActionResult> Login(LoginInput input) => SignInAsync(input, AppRoles.User);

    [HttpPost("/Admin/Login")]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting(AccountConfiguration.AttemptsPolicy)]
    public Task<IActionResult> AdminLogin(LoginInput input) => SignInAsync(input, AppRoles.Admin);

    [HttpGet("/Register")]
    public IActionResult Register(string? returnUrl)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return DashboardForCurrentUser();
        }

        return RegistrationView(new RegisterInput { ReturnUrl = returnUrl });
    }

    [HttpPost("/Register")]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting(AccountConfiguration.AttemptsPolicy)]
    public async Task<IActionResult> Register(RegisterInput input)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return DashboardForCurrentUser();
        }

        if (!ModelState.IsValid)
        {
            return RegistrationView(input);
        }

        if (input.Password!.Length < users.Options.Password.RequiredLength)
        {
            ModelState.AddModelError(nameof(input.Password), text["PasswordPolicy"]);
            return RegistrationView(input);
        }

        if (!await roles.RoleExistsAsync(AppRoles.User))
        {
            logger.LogWarning("Registration blocked because the User role is missing from the configured database.");
            ModelState.AddModelError(string.Empty,
                text[environment.IsDevelopment() ? "RegistrationSetupRequired" : "RegistrationUnavailable"]);
            return RegistrationView(input);
        }

        var email = input.Email!.Trim();
        var account = new ApplicationUser { UserName = email, Email = email };
        await using var transaction = await db.Database.BeginTransactionAsync();
        try
        {
            var created = await users.CreateAsync(account, input.Password);
            if (!created.Succeeded)
            {
                foreach (var code in created.Errors.Select(error => RegistrationError(error.Code)).Distinct())
                {
                    if (code == "RegistrationUnavailable")
                    {
                        logger.LogWarning("Identity rejected account creation with codes {Codes}.",
                            string.Join(", ", created.Errors.Select(error => error.Code)));
                    }
                    ModelState.AddModelError(code == "PasswordPolicy" ? nameof(input.Password) : string.Empty, text[code]);
                }
                return RegistrationView(input);
            }

            var assigned = await users.AddToRoleAsync(account, AppRoles.User);
            if (!assigned.Succeeded)
            {
                logger.LogWarning("Identity could not assign the User role during registration. Codes: {Codes}.",
                    string.Join(", ", assigned.Errors.Select(error => error.Code)));
                ModelState.AddModelError(string.Empty, text["RegistrationUnavailable"]);
                return RegistrationView(input);
            }

            await transaction.CommitAsync();
        }
        catch (DbUpdateException exception) when (
            exception.InnerException is PostgresException
            {
                SqlState: PostgresErrorCodes.UniqueViolation,
                ConstraintName: "UserNameIndex"
            })
        {
            ModelState.AddModelError(string.Empty, text["AccountAlreadyExists"]);
            return RegistrationView(input);
        }

        await signIn.SignInAsync(account, isPersistent: false);
        return RedirectAfterLogin(AppRoles.User, input.ReturnUrl);
    }

    [HttpPost("/Logout")]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await signIn.SignOutAsync();
        return RedirectToAction(nameof(HomeController.Index), "Home");
    }

    [HttpGet("/AccessDenied")]
    public IActionResult AccessDenied()
    {
        Response.StatusCode = StatusCodes.Status403Forbidden;
        return View();
    }

    private IActionResult LoginPage(string role, string? returnUrl)
    {
        return User.Identity?.IsAuthenticated == true
            ? DashboardForCurrentUser()
            : LoginView(new LoginInput { ReturnUrl = returnUrl }, role);
    }

    private async Task<IActionResult> SignInAsync(LoginInput input, string role)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return DashboardForCurrentUser();
        }

        if (!ModelState.IsValid)
        {
            return LoginView(input, role);
        }

        var account = await users.FindByEmailAsync(input.Email!.Trim());
        if (account is not null)
        {
            var assignedRoles = await users.GetRolesAsync(account);
            if (assignedRoles.Count == 1 && assignedRoles.Contains(role) && !account.TwoFactorEnabled)
            {
                var result = await signIn.PasswordSignInAsync(account, input.Password!, isPersistent: false, lockoutOnFailure: true);
                if (result.Succeeded)
                {
                    if (role == AppRoles.User)
                    {
                        return RedirectToAction(nameof(InvestigatorDashboardController.Opening), "InvestigatorDashboard",
                            new { returnUrl = Url.IsLocalUrl(input.ReturnUrl) ? input.ReturnUrl : null });
                    }
                    return RedirectAfterLogin(role, input.ReturnUrl);
                }
            }
        }

        ModelState.AddModelError(string.Empty, text["LoginFailed"]);
        return LoginView(input, role);
    }

    private IActionResult LoginView(LoginInput input, string role)
    {
        ViewData["IsAdminLogin"] = role == AppRoles.Admin;
        ViewData["AdminShortcut"] = role == AppRoles.User;
        return View("Login", input);
    }

    private IActionResult RegistrationView(RegisterInput input)
    {
        ViewData["AdminShortcut"] = true;
        return View("Register", input);
    }

    private IActionResult DashboardForCurrentUser() =>
        RedirectAfterLogin(User.IsInRole(AppRoles.Admin) ? AppRoles.Admin : AppRoles.User, null);

    private IActionResult RedirectAfterLogin(string role, string? returnUrl) =>
        Url.IsLocalUrl(returnUrl)
            ? LocalRedirect(returnUrl)
            : RedirectToAction("Index", role == AppRoles.Admin ? "AdminDashboard" : "InvestigatorDashboard");

    private static string RegistrationError(string code) => code switch
    {
        "DuplicateEmail" or "DuplicateUserName" => "AccountAlreadyExists",
        "InvalidEmail" or "InvalidUserName" => "EmailInvalid",
        _ when code.StartsWith("Password", StringComparison.Ordinal) => "PasswordPolicy",
        _ => "RegistrationUnavailable"
    };
}
