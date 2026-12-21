using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Obscura.Web.Services;
using Obscura.Web.Services.Cases;

namespace Obscura.Web.Controllers;

[Authorize(Roles = AppRoles.User)]
[ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
public sealed class InvestigatorDashboardController(InvestigatorCaseReader reader) : Controller
{
    [HttpGet("/Investigator/Opening")]
    public IActionResult Opening(string? returnUrl)
    {
        var destination = Url.Action(nameof(Index))!;
        if (Url.IsLocalUrl(returnUrl))
        {
            var requestedUrl = Url.Content(returnUrl);
            var requestedPath = Uri.UnescapeDataString(requestedUrl!.Split('?', '#')[0]).TrimEnd('/');
            var openingPath = Request.PathBase.Add(Request.Path).Value?.TrimEnd('/');
            if (!string.Equals(requestedPath, openingPath, StringComparison.OrdinalIgnoreCase))
            {
                destination = requestedUrl;
            }
        }

        Response.Headers["Referrer-Policy"] = "no-referrer";
        return View(model: destination);
    }

    [HttpGet("/Investigator/Guide")]
    public IActionResult Guide() => View();

    [HttpGet("/Investigator")]
    public async Task<IActionResult> Index(CancellationToken cancellationToken) =>
        View(await reader.GetPublishedCasesAsync(cancellationToken: cancellationToken));
}
