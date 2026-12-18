using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Npgsql;
using Obscura.Web.Data;
using Obscura.Web.Models.Cases;
using Obscura.Web.Models.Cases.Private;
using Obscura.Web.Services;
using Obscura.Web.Services.Cases;
using Obscura.Web.ViewModels.Admin;

namespace Obscura.Web.Controllers;

[Authorize(Roles = AppRoles.Admin)]
[Route("Admin/Cases")]
[ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
public sealed class AdminCasesController(
    ApplicationDbContext db,
    CaseContentWriter writer,
    CasePublicationValidator validator,
    CaseMediaStorage mediaStorage,
    IStringLocalizer<SharedResource> text) : Controller
{
    [HttpGet("")]
    public async Task<IActionResult> Index(
        string? search,
        CaseStatus? status,
        CaseDifficulty? difficulty,
        Guid? categoryId,
        CancellationToken cancellationToken)
    {
        var categoryCounts = await db.Cases.AsNoTracking()
            .Where(c => c.CategoryId != null)
            .GroupBy(c => c.CategoryId!.Value)
            .Select(g => new { CategoryId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.CategoryId, x => x.Count, cancellationToken);

        var categories = await db.Categories.AsNoTracking()
            .OrderBy(c => c.NameEn)
            .ToListAsync(cancellationToken);
        var categoryMap = categories.ToDictionary(c => c.Id);

        var query = db.Cases.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLowerInvariant();
            query = query.Where(c =>
                c.Code.ToLower().Contains(term) ||
                c.Slug.ToLower().Contains(term) ||
                c.TitleEn.ToLower().Contains(term) ||
                c.TitleAr.ToLower().Contains(term));
        }

        if (status.HasValue)
        {
            query = query.Where(c => c.Status == status.Value);
        }

        if (difficulty.HasValue)
        {
            query = query.Where(c => c.Difficulty == difficulty.Value);
        }

        if (categoryId.HasValue)
        {
            query = query.Where(c => c.CategoryId == categoryId.Value);
        }

        var rows = await query.OrderByDescending(c => c.UpdatedAt).ToListAsync(cancellationToken);
        var cases = rows.Select(c =>
        {
            var cat = c.CategoryId is Guid cid && categoryMap.TryGetValue(cid, out var found) ? found : null;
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

        return View(new CaseListViewModel
        {
            Search = search,
            Status = status,
            Difficulty = difficulty,
            CategoryId = categoryId,
            Categories = categories.Select(c => new CategoryRowViewModel(
                c.Id, c.Slug, c.NameEn, c.NameAr, c.DescriptionEn, c.DescriptionAr,
                categoryCounts.GetValueOrDefault(c.Id, 0))).ToList(),
            Cases = cases
        });
    }

    [HttpGet("Create")]
    public async Task<IActionResult> Create(CancellationToken cancellationToken)
    {
        ViewData["Categories"] = await db.Categories.AsNoTracking().OrderBy(c => c.NameEn).ToListAsync(cancellationToken);
        return View(new CreateCaseInput());
    }

    [HttpPost("Create")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateCaseInput input, CancellationToken cancellationToken)
    {
        input.Code = (input.Code ?? string.Empty).Trim().ToUpperInvariant();
        input.Slug = (input.Slug ?? string.Empty).Trim().ToLowerInvariant();
        input.TitleEn = (input.TitleEn ?? string.Empty).Trim();
        input.TitleAr = (input.TitleAr ?? string.Empty).Trim();

        ViewData["Categories"] = await db.Categories.AsNoTracking().OrderBy(c => c.NameEn).ToListAsync(cancellationToken);

        if (input.TitleEn.Length == 0 && input.TitleAr.Length == 0)
        {
            ModelState.AddModelError(nameof(input.TitleEn), text["AdminDraftTitleRequired"]);
        }

        if (!ModelState.IsValid)
        {
            return View(input);
        }

        if (input.CategoryId is Guid cid && !await db.Categories.AnyAsync(c => c.Id == cid, cancellationToken))
        {
            ModelState.AddModelError(nameof(input.CategoryId), text["AdminInvalidReference"]);
            return View(input);
        }

        if (await db.Cases.AnyAsync(c => c.Code == input.Code, cancellationToken))
        {
            ModelState.AddModelError(nameof(input.Code), text["AdminDuplicateCode"]);
            return View(input);
        }

        if (await db.Cases.AnyAsync(c => c.Slug == input.Slug, cancellationToken))
        {
            ModelState.AddModelError(nameof(input.Slug), text["AdminDuplicateSlug"]);
            return View(input);
        }

        var draft = new CaseFile
        {
            Code = input.Code,
            Slug = input.Slug,
            CategoryId = input.CategoryId,
            Difficulty = input.Difficulty,
            TitleEn = input.TitleEn,
            TitleAr = input.TitleAr,
            Status = CaseStatus.Draft
        };

        db.Cases.Add(draft);
        db.EvaluationSettings.Add(new EvaluationSettings
        {
            CaseId = draft.Id,
            SuspectWeight = 40,
            MotiveWeight = 20,
            EvidenceWeight = 30,
            HintsWeight = 10
        });

        try
        {
            await writer.SaveDraftAsync(draft.Id, 0, cancellationToken);
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            ModelState.AddModelError(string.Empty, text["AdminDuplicateCodeOrSlug"]);
            return View(input);
        }

        TempData["AdminMessage"] = text["AdminCaseCreated"].Value;
        return RedirectToAction("Step", "AdminStudio", new { caseId = draft.Id, step = "metadata" });
    }

    [HttpPost("{caseId:guid}/Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete([FromRoute] Guid caseId, int expectedRevision, CancellationToken cancellationToken)
    {
        var deleted = await db.Cases
            .Where(c => c.Id == caseId && c.Revision == expectedRevision)
            .ExecuteDeleteAsync(cancellationToken);
        if (deleted == 0)
        {
            if (!await db.Cases.AnyAsync(c => c.Id == caseId, cancellationToken))
            {
                return NotFound();
            }

            TempData["AdminError"] = text["AdminConcurrencyConflict"].Value;
            return RedirectToAction(nameof(Index));
        }

        mediaStorage.DeleteCaseDirectory(caseId);
        TempData["AdminMessage"] = text["AdminCaseDeleted"].Value;
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("{caseId:guid}/Publish")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Publish([FromRoute] Guid caseId, int expectedRevision, CancellationToken cancellationToken)
    {
        var draft = await db.Cases.FindAsync([caseId], cancellationToken);
        if (draft is null)
        {
            return NotFound();
        }

        if (draft.Revision != expectedRevision)
        {
            TempData["AdminError"] = text["AdminConcurrencyConflict"].Value;
            return RedirectToAction("Step", "AdminStudio", new { caseId, step = "validate" });
        }

        var report = await validator.ValidateForPublishAsync(caseId, cancellationToken);
        if (!report.IsValid)
        {
            TempData["AdminError"] = text["AdminPublishBlocked"].Value;
            return RedirectToAction("Step", "AdminStudio", new { caseId, step = "validate" });
        }

        var now = DateTimeOffset.UtcNow;
        draft.Status = CaseStatus.Published;
        draft.UpdatedAt = now;
        draft.PublishedAt ??= now;
        draft.Revision = checked(expectedRevision + 1);

        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            TempData["AdminError"] = text["AdminConcurrencyConflict"].Value;
            return RedirectToAction("Step", "AdminStudio", new { caseId, step = "validate" });
        }

        TempData["AdminMessage"] = text["AdminCasePublished"].Value;
        return RedirectToAction("Step", "AdminStudio", new { caseId, step = "validate" });
    }

    [HttpPost("{caseId:guid}/Unpublish")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Unpublish([FromRoute] Guid caseId, int expectedRevision, CancellationToken cancellationToken)
    {
        var draft = await db.Cases.FindAsync([caseId], cancellationToken);
        if (draft is null)
        {
            return NotFound();
        }

        if (draft.Revision != expectedRevision)
        {
            TempData["AdminError"] = text["AdminConcurrencyConflict"].Value;
            return RedirectToAction("Step", "AdminStudio", new { caseId, step = "validate" });
        }

        if (draft.Status == CaseStatus.Published)
        {
            draft.Status = CaseStatus.Draft;
            draft.UpdatedAt = DateTimeOffset.UtcNow;
            draft.Revision = checked(expectedRevision + 1);
            try
            {
                await db.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateConcurrencyException)
            {
                TempData["AdminError"] = text["AdminConcurrencyConflict"].Value;
                return RedirectToAction("Step", "AdminStudio", new { caseId, step = "validate" });
            }
        }

        TempData["AdminMessage"] = text["AdminCaseUnpublished"].Value;
        return RedirectToAction("Step", "AdminStudio", new { caseId, step = "validate" });
    }

    [HttpGet("{caseId:guid}/Preview")]
    public async Task<IActionResult> Preview([FromRoute] Guid caseId, CancellationToken cancellationToken)
    {
        var caseFile = await db.Cases.AsNoTracking().SingleOrDefaultAsync(c => c.Id == caseId, cancellationToken);
        if (caseFile is null)
        {
            return NotFound();
        }

        var category = caseFile.CategoryId is Guid cid
            ? await db.Categories.AsNoTracking().SingleOrDefaultAsync(c => c.Id == cid, cancellationToken)
            : null;

        var report = await validator.ValidateForPublishAsync(caseId, cancellationToken);

        return View(new CasePreviewViewModel
        {
            Case = caseFile,
            Category = category,
            Validation = report,
            Media = await db.CaseMedia.AsNoTracking().Where(x => x.CaseId == caseId).ToListAsync(cancellationToken),
            StoryChapters = await db.StoryChapters.AsNoTracking().Where(x => x.CaseId == caseId).OrderBy(x => x.Order).ToListAsync(cancellationToken),
            Locations = await db.Locations.AsNoTracking().Where(x => x.CaseId == caseId).OrderBy(x => x.Order).ToListAsync(cancellationToken),
            Hotspots = await db.SceneHotspots.AsNoTracking().Where(x => x.CaseId == caseId).ToListAsync(cancellationToken),
            Evidence = await db.Evidence.AsNoTracking().Where(x => x.CaseId == caseId).OrderBy(x => x.Order).ToListAsync(cancellationToken),
            Characters = await db.Characters.AsNoTracking().Where(x => x.CaseId == caseId).OrderBy(x => x.Order).ToListAsync(cancellationToken),
            Objectives = await db.Objectives.AsNoTracking().Where(x => x.CaseId == caseId).OrderBy(x => x.Order).ToListAsync(cancellationToken),
            EndingChapters = await db.EndingChapters.AsNoTracking().Where(x => x.CaseId == caseId).OrderBy(x => x.Order).ToListAsync(cancellationToken),
            Solution = await db.CaseSolutions.AsNoTracking().SingleOrDefaultAsync(x => x.CaseId == caseId, cancellationToken)
        });
    }

    [HttpGet("{caseId:guid}/Playtest")]
    public async Task<IActionResult> Playtest([FromRoute] Guid caseId, CancellationToken cancellationToken)
    {
        var caseFile = await db.Cases.AsNoTracking().SingleOrDefaultAsync(c => c.Id == caseId, cancellationToken);
        if (caseFile is null)
        {
            return NotFound();
        }

        ViewData["ValidationReport"] = await validator.ValidateForPublishAsync(caseId, cancellationToken);
        return View(caseFile);
    }
}
