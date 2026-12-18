using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Npgsql;
using Obscura.Web.Data;
using Obscura.Web.Models.Cases;
using Obscura.Web.Services;
using Obscura.Web.Services.Cases;
using Obscura.Web.ViewModels.Admin;

namespace Obscura.Web.Controllers;

[Authorize(Roles = AppRoles.Admin)]
[Route("Admin/Cases/{caseId:guid}/Media")]
[ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
public sealed class AdminMediaController(
    ApplicationDbContext db,
    CaseContentWriter writer,
    CasePublicationValidator validator,
    CaseMediaStorage storage,
    ILogger<AdminMediaController> logger,
    IStringLocalizer<SharedResource> text) : Controller
{
    [HttpGet("")]
    public async Task<IActionResult> Index([FromRoute] Guid caseId, MediaRole? role, CancellationToken cancellationToken)
    {
        var caseFile = await db.Cases.AsNoTracking().SingleOrDefaultAsync(c => c.Id == caseId, cancellationToken);
        if (caseFile is null)
        {
            return NotFound();
        }

        var query = db.CaseMedia.AsNoTracking().Where(m => m.CaseId == caseId);
        if (role.HasValue)
        {
            query = query.Where(m => m.Role == role.Value);
        }

        var report = await validator.ValidateForPublishAsync(caseId, cancellationToken);
        return View(new MediaLibraryViewModel
        {
            Case = caseFile,
            Items = await query.OrderBy(m => m.Role).ThenBy(m => m.OriginalName).ToListAsync(cancellationToken),
            FilterRole = role,
            StepReady = report.StepReady
        });
    }

    [HttpPost("Upload")]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(CaseMediaStorage.MaxFileBytes + 262_144)]
    public async Task<IActionResult> Upload([FromRoute] Guid caseId, MediaUploadInput input, int expectedRevision,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return UploadFailure(caseId, text["AdminSaveFailed"].Value);
        }

        var caseFile = await db.Cases.AsNoTracking().SingleOrDefaultAsync(c => c.Id == caseId, cancellationToken);
        if (caseFile is null)
        {
            return NotFound();
        }

        if (input.Role == MediaRole.Ending && input.Access != MediaAccess.Solution)
        {
            return UploadFailure(caseId, text["AdminEndingMediaAccessRule"].Value);
        }

        if (caseFile.Status == CaseStatus.Published &&
            !CaseAuthoringRules.HasBothLanguages(input.AltEn, input.AltAr))
        {
            return UploadFailure(caseId, text["AdminBilingualRequiredWhenPublished"].Value);
        }

        MediaSaveOutcome saveResult;
        try
        {
            saveResult = await storage.SaveUploadedImageAsync(caseId, input.Role, input.File, cancellationToken);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            logger.LogWarning(ex, "Could not store a local media upload for case {CaseId}.", caseId);
            return UploadFailure(caseId, text["AdminSaveFailed"].Value);
        }
        if (!saveResult.Succeeded || saveResult.Media is null)
        {
            return UploadFailure(caseId, text[saveResult.ErrorKey ?? "MediaInvalidSignature"].Value);
        }

        var stored = saveResult.Media;
        var entity = new CaseMedia
        {
            CaseId = caseId,
            StorageName = stored.StorageName,
            OriginalName = stored.OriginalName,
            ContentType = stored.ContentType,
            SizeBytes = stored.SizeBytes,
            Width = stored.Width,
            Height = stored.Height,
            Role = input.Role,
            Access = input.Access,
            AltEn = (input.AltEn ?? string.Empty).Trim(),
            AltAr = (input.AltAr ?? string.Empty).Trim()
        };

        db.CaseMedia.Add(entity);
        int newRevision;
        try
        {
            newRevision = await writer.SaveEditAsync(caseId, expectedRevision, validator, cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            storage.DeleteFile(caseId, stored.StorageName);
            return UploadFailure(caseId, text["AdminConcurrencyConflict"].Value, StatusCodes.Status409Conflict);
        }
        catch (CasePublishBlockedException)
        {
            storage.DeleteFile(caseId, stored.StorageName);
            return UploadFailure(caseId, text["AdminPublishedEditBlocked"].Value);
        }
        catch (Exception ex) when (ex is DbUpdateException or NpgsqlException or InvalidOperationException)
        {
            storage.DeleteFile(caseId, stored.StorageName);
            logger.LogWarning(ex, "Could not save upload metadata for case {CaseId}.", caseId);
            return UploadFailure(caseId, text["AdminSaveFailed"].Value);
        }

        if (IsAjax())
        {
            return Json(new
            {
                ok = true,
                revision = newRevision,
                media = new
                {
                    id = entity.Id,
                    entity.OriginalName,
                    entity.ContentType,
                    entity.Width,
                    entity.Height,
                    entity.SizeBytes,
                    role = entity.Role.ToString(),
                    access = entity.Access.ToString(),
                    entity.AltEn,
                    entity.AltAr,
                    url = Url.Action(nameof(File), new { caseId, mediaId = entity.Id })
                }
            });
        }

        TempData["AdminMessage"] = text["AdminMediaUploaded"].Value;
        return RedirectToAction(nameof(Index), new { caseId });
    }

    [HttpPost("{mediaId:guid}/Update")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update([FromRoute] Guid caseId, [FromRoute] Guid mediaId, MediaUpdateInput input, int expectedRevision,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return UploadFailure(caseId, text["AdminSaveFailed"].Value);
        }

        var media = await db.CaseMedia.SingleOrDefaultAsync(m => m.CaseId == caseId && m.Id == mediaId, cancellationToken);
        if (media is null)
        {
            return NotFound();
        }

        if (input.Role == MediaRole.Ending && input.Access != MediaAccess.Solution)
        {
            TempData["AdminError"] = text["AdminEndingMediaAccessRule"].Value;
            return RedirectToAction(nameof(Index), new { caseId });
        }

        media.Role = input.Role;
        media.Access = input.Access;
        media.AltEn = (input.AltEn ?? string.Empty).Trim();
        media.AltAr = (input.AltAr ?? string.Empty).Trim();

        try
        {
            await writer.SaveEditAsync(caseId, expectedRevision, validator, cancellationToken);
            TempData["AdminMessage"] = text["AdminMediaUpdated"].Value;
        }
        catch (DbUpdateConcurrencyException)
        {
            TempData["AdminError"] = text["AdminConcurrencyConflict"].Value;
        }
        catch (CasePublishBlockedException)
        {
            TempData["AdminError"] = text["AdminPublishedEditBlocked"].Value;
        }
        catch (InvalidOperationException)
        {
            TempData["AdminError"] = text["AdminSaveFailed"].Value;
        }

        return RedirectToAction(nameof(Index), new { caseId });
    }

    [HttpPost("{mediaId:guid}/Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete([FromRoute] Guid caseId, [FromRoute] Guid mediaId, int expectedRevision,
        CancellationToken cancellationToken)
    {
        var media = await db.CaseMedia.SingleOrDefaultAsync(m => m.CaseId == caseId && m.Id == mediaId, cancellationToken);
        if (media is null)
        {
            return NotFound();
        }

        if (await IsMediaReferencedAsync(caseId, mediaId, cancellationToken))
        {
            TempData["AdminError"] = text["AdminMediaInUse"].Value;
            return RedirectToAction(nameof(Index), new { caseId });
        }

        var storageName = media.StorageName;
        db.CaseMedia.Remove(media);

        try
        {
            await writer.SaveEditAsync(caseId, expectedRevision, validator, cancellationToken);
            storage.DeleteFile(caseId, storageName);
            TempData["AdminMessage"] = text["AdminMediaDeleted"].Value;
        }
        catch (DbUpdateConcurrencyException)
        {
            TempData["AdminError"] = text["AdminConcurrencyConflict"].Value;
        }
        catch (CasePublishBlockedException)
        {
            TempData["AdminError"] = text["AdminPublishedEditBlocked"].Value;
        }
        catch (DbUpdateException)
        {
            TempData["AdminError"] = text["AdminMediaInUse"].Value;
        }

        return RedirectToAction(nameof(Index), new { caseId });
    }

    [HttpGet("{mediaId:guid}/File")]
    public async Task<IActionResult> File([FromRoute] Guid caseId, [FromRoute] Guid mediaId, CancellationToken cancellationToken)
    {
        var media = await db.CaseMedia.AsNoTracking()
            .SingleOrDefaultAsync(m => m.CaseId == caseId && m.Id == mediaId, cancellationToken);
        if (media is null)
        {
            return NotFound();
        }

        var stream = storage.OpenRead(caseId, media.StorageName);
        if (stream is null)
        {
            return NotFound();
        }

        Response.Headers["X-Content-Type-Options"] = "nosniff";
        Response.Headers["Content-Security-Policy"] = "default-src 'none'";
        return File(stream, media.ContentType);
    }

    private async Task<bool> IsMediaReferencedAsync(Guid caseId, Guid mediaId, CancellationToken ct) =>
        await db.Cases.AnyAsync(c => c.Id == caseId && (c.CoverMediaId == mediaId || c.MapMediaId == mediaId), ct)
        || await db.StoryChapters.AnyAsync(x => x.CaseId == caseId && x.MediaId == mediaId, ct)
        || await db.EndingChapters.AnyAsync(x => x.CaseId == caseId && x.MediaId == mediaId, ct)
        || await db.Locations.AnyAsync(x => x.CaseId == caseId && x.PanoramaMediaId == mediaId, ct)
        || await db.EvidencePages.AnyAsync(x => x.CaseId == caseId && x.MediaId == mediaId, ct)
        || await db.EvidenceDetails.AnyAsync(x => x.CaseId == caseId && x.DetailMediaId == mediaId, ct)
        || await db.Characters.AnyAsync(x => x.CaseId == caseId && x.PortraitMediaId == mediaId, ct);

    private IActionResult UploadFailure(Guid caseId, string message, int statusCode = StatusCodes.Status400BadRequest)
    {
        if (IsAjax())
        {
            return StatusCode(statusCode, new { ok = false, error = message });
        }

        TempData["AdminError"] = message;
        return RedirectToAction(nameof(Index), new { caseId });
    }

    private bool IsAjax() =>
        string.Equals(Request.Headers.XRequestedWith, "XMLHttpRequest", StringComparison.OrdinalIgnoreCase);
}
