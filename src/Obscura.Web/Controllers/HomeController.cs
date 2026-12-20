using Microsoft.AspNetCore.Mvc;
using Obscura.Web.ViewModels;

namespace Obscura.Web.Controllers;

public sealed class HomeController : Controller
{
    private static readonly (CinematicImage Image, string CopyKey)[] IntroChapters =
    [
        (new("welcome-cinema.webp", "IntroWelcomeAlt"), "IntroWelcome"),
        (new("clues-cinema.webp", "IntroCluesAlt"), "IntroClues"),
        (new("accounts-cinema.webp", "IntroAccountsAlt"), "IntroAccounts"),
        (new("truth-cinema.webp", "IntroTruthAlt"), "IntroTruth")
    ];

    [HttpGet]
    public IActionResult Index() => Onboarding();

    [HttpGet("/Onboarding/{chapter:int?}")]
    public IActionResult Onboarding(int chapter = 1)
    {
        if (chapter < 1 || chapter > IntroChapters.Length)
        {
            return NotFound();
        }

        var scene = IntroChapters[chapter - 1];
        return View(nameof(Onboarding), new OnboardingPresentation(chapter, IntroChapters.Length, scene.Image, scene.CopyKey));
    }

    [HttpGet("/HowToPlay")]
    public IActionResult HowToPlay() => View();
}
