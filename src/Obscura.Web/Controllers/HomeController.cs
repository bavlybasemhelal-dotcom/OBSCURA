using Microsoft.AspNetCore.Mvc;
using Obscura.Web.ViewModels;

namespace Obscura.Web.Controllers;

public sealed class HomeController : Controller
{
    private const string IntroCookie = "Obscura.Intro.v1";
    private static readonly (CinematicImage Image, string CopyKey)[] IntroChapters =
    [
        (new("welcome.webp", "IntroWelcomeAlt"), "IntroWelcome"),
        (new("clues.webp", "IntroCluesAlt"), "IntroClues"),
        (new("accounts.webp", "IntroAccountsAlt"), "IntroAccounts"),
        (new("truth.webp", "IntroTruthAlt"), "IntroTruth")
    ];

    [HttpGet]
    public IActionResult Index()
    {
        return View(new LandingPresentation(IntroChapters[0].Image, Request.Cookies[IntroCookie] == "seen"));
    }

    [HttpGet("/Onboarding/{chapter:int?}")]
    public IActionResult Onboarding(int chapter = 1)
    {
        if (chapter < 1 || chapter > IntroChapters.Length)
        {
            return NotFound();
        }

        var scene = IntroChapters[chapter - 1];
        return View(new OnboardingPresentation(chapter, IntroChapters.Length, scene.Image, scene.CopyKey));
    }

    [HttpPost("/Onboarding/Complete")]
    [ValidateAntiForgeryToken]
    public IActionResult CompleteOnboarding()
    {
        Response.Cookies.Append(IntroCookie, "seen", new CookieOptions
        {
            Path = Request.PathBase.HasValue ? Request.PathBase.Value : "/",
            HttpOnly = true,
            SameSite = SameSiteMode.Lax,
            Secure = Request.IsHttps,
            MaxAge = TimeSpan.FromDays(365)
        });

        return User.Identity?.IsAuthenticated == true
            ? RedirectToAction(nameof(Index))
            : RedirectToAction(nameof(AccountController.Register), "Account");
    }

    [HttpGet("/HowToPlay")]
    public IActionResult HowToPlay() => View();
}
