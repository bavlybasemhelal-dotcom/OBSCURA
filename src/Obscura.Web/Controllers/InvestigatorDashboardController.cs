using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Obscura.Web.Services;

namespace Obscura.Web.Controllers;

[Authorize(Roles = AppRoles.User)]
[ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
public sealed class InvestigatorDashboardController : Controller
{
    [HttpGet("/Investigator")]
    public IActionResult Index() => View();
}
