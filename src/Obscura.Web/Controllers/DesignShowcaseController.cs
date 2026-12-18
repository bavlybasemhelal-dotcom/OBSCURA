using Microsoft.AspNetCore.Mvc;
using Obscura.Web.ViewModels;

namespace Obscura.Web.Controllers;

[Route("_dev/components")]
public sealed class DesignShowcaseController : Controller
{
    [HttpGet]
    public IActionResult Index() => View(new DesignShowcaseInput());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Index(DesignShowcaseInput input)
    {
        ViewData["FormAccepted"] = ModelState.IsValid;
        return View(input);
    }
}
