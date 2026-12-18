using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Obscura.Web.Data;
using Obscura.Web.Models.Cases;
using Obscura.Web.Services;
using Obscura.Web.ViewModels.Admin;

namespace Obscura.Web.Controllers;

[Authorize(Roles = AppRoles.Admin)]
[Route("Admin")]
[ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
public sealed class AdminDashboardController(ApplicationDbContext db) : Controller
{
    [HttpGet("")]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var totalCases = await db.Cases.CountAsync(cancellationToken);
        var draftCases = await db.Cases.CountAsync(c => c.Status == CaseStatus.Draft, cancellationToken);
        var publishedCases = await db.Cases.CountAsync(c => c.Status == CaseStatus.Published, cancellationToken);
        var categoryCount = await db.Categories.CountAsync(cancellationToken);
        var mediaCount = await db.CaseMedia.CountAsync(cancellationToken);

        var categories = await db.Categories.AsNoTracking()
            .ToDictionaryAsync(c => c.Id, cancellationToken);

        var recentRaw = await db.Cases.AsNoTracking()
            .OrderByDescending(c => c.UpdatedAt)
            .Take(8)
            .ToListAsync(cancellationToken);

        var recent = recentRaw.Select(c =>
        {
            var cat = c.CategoryId is Guid cid && categories.TryGetValue(cid, out var found) ? found : null;
            return new AdminDashboardCaseRow(
                c.Id,
                c.Code,
                c.Slug,
                c.TitleEn,
                c.TitleAr,
                cat?.NameEn ?? "",
                cat?.NameAr ?? "",
                c.Difficulty,
                c.Status,
                c.Revision,
                c.UpdatedAt);
        }).ToList();

        return View(new AdminDashboardViewModel
        {
            TotalCases = totalCases,
            DraftCases = draftCases,
            PublishedCases = publishedCases,
            CategoryCount = categoryCount,
            MediaCount = mediaCount,
            RecentCases = recent
        });
    }

    [HttpPost("CheckAccess")]
    [ValidateAntiForgeryToken]
    public IActionResult CheckAccess()
    {
        TempData["AdminAccessConfirmed"] = true;
        return RedirectToAction(nameof(Index));
    }
}
