using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Npgsql;
using Obscura.Web.Data;
using Obscura.Web.Models.Cases;
using Obscura.Web.Services;
using Obscura.Web.ViewModels.Admin;

namespace Obscura.Web.Controllers;

[Authorize(Roles = AppRoles.Admin)]
[Route("Admin/Categories")]
[ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
public sealed class AdminCategoriesController(
    ApplicationDbContext db,
    IStringLocalizer<SharedResource> text) : Controller
{
    [HttpGet("")]
    public async Task<IActionResult> Index(Guid? editId, CancellationToken cancellationToken)
    {
        var model = await BuildViewModelAsync(new CategoryInput(), editId, cancellationToken);
        return View(model);
    }

    [HttpPost("Create")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CategoryInput input, CancellationToken cancellationToken)
    {
        input.Slug = (input.Slug ?? string.Empty).Trim().ToLowerInvariant();
        input.NameEn = (input.NameEn ?? string.Empty).Trim();
        input.NameAr = (input.NameAr ?? string.Empty).Trim();

        if (!ModelState.IsValid)
        {
            return View("Index", await BuildViewModelAsync(input, null, cancellationToken));
        }

        if (await db.Categories.AnyAsync(c => c.Slug == input.Slug, cancellationToken))
        {
            ModelState.AddModelError(nameof(input.Slug), text["AdminDuplicateSlug"]);
            return View("Index", await BuildViewModelAsync(input, null, cancellationToken));
        }

        db.Categories.Add(new Category
        {
            Slug = input.Slug,
            NameEn = input.NameEn,
            NameAr = input.NameAr,
            DescriptionEn = NullIfBlank(input.DescriptionEn),
            DescriptionAr = NullIfBlank(input.DescriptionAr)
        });

        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            ModelState.AddModelError(nameof(input.Slug), text["AdminDuplicateSlug"]);
            return View("Index", await BuildViewModelAsync(input, null, cancellationToken));
        }

        TempData["AdminMessage"] = text["AdminCategoryCreated"].Value;
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("Edit")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(CategoryInput input, CancellationToken cancellationToken)
    {
        if (input.Id is not Guid id)
        {
            return NotFound();
        }

        input.Slug = (input.Slug ?? string.Empty).Trim().ToLowerInvariant();
        input.NameEn = (input.NameEn ?? string.Empty).Trim();
        input.NameAr = (input.NameAr ?? string.Empty).Trim();

        var existing = await db.Categories.FindAsync([id], cancellationToken);
        if (existing is null)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            var vm = await BuildViewModelAsync(new CategoryInput(), null, cancellationToken);
            return View("Index", new CategoryManagementViewModel
            {
                Categories = vm.Categories,
                CreateInput = vm.CreateInput,
                EditInput = input
            });
        }

        if (await db.Categories.AnyAsync(c => c.Id != id && c.Slug == input.Slug, cancellationToken))
        {
            ModelState.AddModelError(nameof(input.Slug), text["AdminDuplicateSlug"]);
            var vm = await BuildViewModelAsync(new CategoryInput(), null, cancellationToken);
            return View("Index", new CategoryManagementViewModel
            {
                Categories = vm.Categories,
                CreateInput = vm.CreateInput,
                EditInput = input
            });
        }

        existing.Slug = input.Slug;
        existing.NameEn = input.NameEn;
        existing.NameAr = input.NameAr;
        existing.DescriptionEn = NullIfBlank(input.DescriptionEn);
        existing.DescriptionAr = NullIfBlank(input.DescriptionAr);

        await db.SaveChangesAsync(cancellationToken);
        TempData["AdminMessage"] = text["AdminCategoryUpdated"].Value;
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var category = await db.Categories.FindAsync([id], cancellationToken);
        if (category is null)
        {
            return NotFound();
        }

        if (await db.Cases.AnyAsync(c => c.CategoryId == id, cancellationToken))
        {
            TempData["AdminError"] = text["AdminCategoryInUse"].Value;
            return RedirectToAction(nameof(Index));
        }

        db.Categories.Remove(category);
        await db.SaveChangesAsync(cancellationToken);
        TempData["AdminMessage"] = text["AdminCategoryDeleted"].Value;
        return RedirectToAction(nameof(Index));
    }

    private async Task<CategoryManagementViewModel> BuildViewModelAsync(CategoryInput createInput, Guid? editId,
        CancellationToken cancellationToken)
    {
        var counts = await db.Cases.AsNoTracking()
            .Where(c => c.CategoryId != null)
            .GroupBy(c => c.CategoryId!.Value)
            .Select(g => new { CategoryId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.CategoryId, x => x.Count, cancellationToken);

        var rows = await db.Categories.AsNoTracking()
            .OrderBy(c => c.NameEn)
            .Select(c => new CategoryRowViewModel(
                c.Id,
                c.Slug,
                c.NameEn,
                c.NameAr,
                c.DescriptionEn,
                c.DescriptionAr,
                counts.GetValueOrDefault(c.Id, 0)))
            .ToListAsync(cancellationToken);

        CategoryInput? editInput = null;
        if (editId is Guid id)
        {
            var target = rows.FirstOrDefault(r => r.Id == id);
            if (target is not null)
            {
                editInput = new CategoryInput
                {
                    Id = target.Id,
                    Slug = target.Slug,
                    NameEn = target.NameEn,
                    NameAr = target.NameAr,
                    DescriptionEn = target.DescriptionEn,
                    DescriptionAr = target.DescriptionAr
                };
            }
        }

        return new CategoryManagementViewModel
        {
            Categories = rows,
            CreateInput = createInput,
            EditInput = editInput
        };
    }

    private static string? NullIfBlank(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
