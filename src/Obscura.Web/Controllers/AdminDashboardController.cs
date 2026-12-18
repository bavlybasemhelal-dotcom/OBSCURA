using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Obscura.Web.Services;

namespace Obscura.Web.Controllers;

[Authorize(Roles = AppRoles.Admin)]
[Route("Admin")]
[ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
public sealed class AdminDashboardController : Controller
{
    [HttpGet("")]
    public IActionResult Index() => View();

    [HttpPost("CheckAccess")]
    [ValidateAntiForgeryToken]
    public IActionResult CheckAccess()
    {
        TempData["AdminAccessConfirmed"] = true;
        return RedirectToAction(nameof(Index));
    }
}
