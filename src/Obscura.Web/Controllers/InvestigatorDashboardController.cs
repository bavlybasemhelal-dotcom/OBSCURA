using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Obscura.Web.Services;
using Obscura.Web.Services.Cases;
using Obscura.Web.ViewModels.Cases;

namespace Obscura.Web.Controllers;

[Authorize(Roles = AppRoles.User)]
[ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
public sealed class InvestigatorDashboardController(InvestigatorCaseReader reader) : Controller
{
    [HttpGet("/Investigator/Guide")]
    public IActionResult Guide() => View();

    [HttpGet("/Investigator")]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var published = await reader.GetPublishedCasesAsync(cancellationToken: cancellationToken);
        var categories = await reader.GetCategoriesAsync(cancellationToken);

        return View(new InvestigatorDashboardViewModel
        {
            PublishedCount = published.Count,
            CategoryCount = categories.Count,
            FeaturedCases = published
        });
    }
}
