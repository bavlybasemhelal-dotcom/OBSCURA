using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Obscura.Web.Services;
using Obscura.Web.Services.Cases;

namespace Obscura.Web.Controllers;

[Authorize(Roles = AppRoles.User)]
[ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
public sealed class InvestigatorDashboardController(InvestigatorCaseReader reader) : Controller
{
    [HttpGet("/Investigator/Guide")]
    public IActionResult Guide() => View();

    [HttpGet("/Investigator")]
    public async Task<IActionResult> Index(CancellationToken cancellationToken) =>
        View(await reader.GetPublishedCasesAsync(cancellationToken: cancellationToken));
}
