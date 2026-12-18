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
[Route("Admin/Cases/{caseId:guid}/Studio")]
[ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
public sealed partial class AdminStudioController(
    ApplicationDbContext db,
    CaseContentWriter writer,
    CasePublicationValidator validator,
    IStringLocalizer<SharedResource> text) : Controller
{
    private static readonly HashSet<string> ValidSteps = new(StringComparer.OrdinalIgnoreCase)
    {
        "metadata", "story", "locations", "characters", "evidence", "interrogation", "rules", "solution", "validate"
    };

    [HttpGet("")]
    public IActionResult Index([FromRoute] Guid caseId) => RedirectToAction(nameof(Step), new { caseId, step = "metadata" });

    [HttpGet("{step}")]
    public async Task<IActionResult> Step(
        [FromRoute] Guid caseId,
        [FromRoute] string step,
        Guid? locationId,
        Guid? evidenceId,
        Guid? pageId,
        CancellationToken cancellationToken)
    {
        var normalizedStep = step.Trim().ToLowerInvariant();
        if (!ValidSteps.Contains(normalizedStep))
        {
            return NotFound();
        }

        var vm = await BuildShellViewModelAsync(caseId, normalizedStep, locationId, evidenceId, pageId, cancellationToken);
        if (vm is null)
        {
            return NotFound();
        }

        var viewName = char.ToUpperInvariant(normalizedStep[0]) + normalizedStep[1..];
        return View(viewName, vm);
    }

    private async Task<CaseStudioShellViewModel?> BuildShellViewModelAsync(
        Guid caseId,
        string step,
        Guid? locationId,
        Guid? evidenceId,
        Guid? pageId,
        CancellationToken cancellationToken)
    {
        var caseFile = await db.Cases.AsNoTracking().SingleOrDefaultAsync(c => c.Id == caseId, cancellationToken);
        if (caseFile is null)
        {
            return null;
        }

        var categories = await db.Categories.AsNoTracking().OrderBy(c => c.NameEn).ToListAsync(cancellationToken);
        var category = caseFile.CategoryId is Guid cid ? categories.FirstOrDefault(c => c.Id == cid) : null;
        var validation = await validator.ValidateForPublishAsync(caseId, cancellationToken);

        var locations = await db.Locations.AsNoTracking().Where(x => x.CaseId == caseId).OrderBy(x => x.Order).ToListAsync(cancellationToken);
        var evidence = await db.Evidence.AsNoTracking().Where(x => x.CaseId == caseId).OrderBy(x => x.Order).ToListAsync(cancellationToken);
        var pages = await db.EvidencePages.AsNoTracking().Where(x => x.CaseId == caseId).OrderBy(x => x.Order).ToListAsync(cancellationToken);

        var selectedLocId = locationId is Guid lid && locations.Any(l => l.Id == lid)
            ? lid
            : locations.FirstOrDefault()?.Id;
        var selectedEvId = evidenceId is Guid eid && evidence.Any(e => e.Id == eid)
            ? eid
            : evidence.FirstOrDefault()?.Id;
        var selectedPgId = pageId is Guid pid && pages.Any(p => p.Id == pid && (!selectedEvId.HasValue || p.EvidenceId == selectedEvId.Value))
            ? pid
            : pages.FirstOrDefault(p => !selectedEvId.HasValue || p.EvidenceId == selectedEvId.Value)?.Id;

        return new CaseStudioShellViewModel
        {
            Case = caseFile,
            ActiveStep = step,
            CategoryLabel = category is null ? null : $"{category.NameEn} / {category.NameAr}",
            StepReady = validation.StepReady,
            Categories = categories,
            Media = await db.CaseMedia.AsNoTracking().Where(x => x.CaseId == caseId).OrderBy(x => x.Role).ThenBy(x => x.OriginalName).ToListAsync(cancellationToken),
            ConditionGroups = await db.ConditionGroups.AsNoTracking().Where(x => x.CaseId == caseId).OrderBy(x => x.Key).ToListAsync(cancellationToken),
            StoryChapters = await db.StoryChapters.AsNoTracking().Where(x => x.CaseId == caseId).OrderBy(x => x.Order).ToListAsync(cancellationToken),
            Locations = locations,
            Hotspots = await db.SceneHotspots.AsNoTracking().Where(x => x.CaseId == caseId).OrderBy(x => x.Key).ToListAsync(cancellationToken),
            Evidence = evidence,
            EvidencePages = pages,
            EvidenceDetails = await db.EvidenceDetails.AsNoTracking().Where(x => x.CaseId == caseId).OrderBy(x => x.Key).ToListAsync(cancellationToken),
            Characters = await db.Characters.AsNoTracking().Where(x => x.CaseId == caseId).OrderBy(x => x.Order).ToListAsync(cancellationToken),
            Relationships = await db.CharacterRelationships.AsNoTracking().Where(x => x.CaseId == caseId).ToListAsync(cancellationToken),
            Motives = await db.MotiveOptions.AsNoTracking().Where(x => x.CaseId == caseId).OrderBy(x => x.Order).ToListAsync(cancellationToken),
            Questions = await db.InterviewQuestions.AsNoTracking().Where(x => x.CaseId == caseId).OrderBy(x => x.CharacterId).ThenBy(x => x.Order).ToListAsync(cancellationToken),
            Answers = await db.InterviewAnswers.AsNoTracking().Where(x => x.CaseId == caseId).ToListAsync(cancellationToken),
            Timeline = await db.TimelineEvents.AsNoTracking().Where(x => x.CaseId == caseId).OrderBy(x => x.Order).ToListAsync(cancellationToken),
            Hints = await db.Hints.AsNoTracking().Where(x => x.CaseId == caseId).OrderBy(x => x.Order).ToListAsync(cancellationToken),
            Comparisons = await db.ComparisonRules.AsNoTracking().Where(x => x.CaseId == caseId).ToListAsync(cancellationToken),
            Contradictions = await db.ContradictionRules.AsNoTracking().Where(x => x.CaseId == caseId).ToListAsync(cancellationToken),
            Puzzles = await db.Puzzles.AsNoTracking().Where(x => x.CaseId == caseId).OrderBy(x => x.Order).ToListAsync(cancellationToken),
            PuzzleOptions = await db.PuzzleOptions.AsNoTracking().Where(x => x.CaseId == caseId).OrderBy(x => x.Order).ToListAsync(cancellationToken),
            PuzzleAnswers = await db.PuzzleAnswers.AsNoTracking().Where(x => x.CaseId == caseId).OrderBy(x => x.Order).ToListAsync(cancellationToken),
            Conditions = await db.CaseConditions.AsNoTracking().Where(x => x.CaseId == caseId).OrderBy(x => x.Order).ToListAsync(cancellationToken),
            Effects = await db.CaseEffects.AsNoTracking().Where(x => x.CaseId == caseId).ToListAsync(cancellationToken),
            Objectives = await db.Objectives.AsNoTracking().Where(x => x.CaseId == caseId).OrderBy(x => x.Order).ToListAsync(cancellationToken),
            Solution = await db.CaseSolutions.AsNoTracking().SingleOrDefaultAsync(x => x.CaseId == caseId, cancellationToken),
            SolutionEvidence = await db.SolutionEvidence.AsNoTracking().Where(x => x.CaseId == caseId).ToListAsync(cancellationToken),
            EvaluationSettings = await db.EvaluationSettings.AsNoTracking().SingleOrDefaultAsync(x => x.CaseId == caseId, cancellationToken),
            EndingChapters = await db.EndingChapters.AsNoTracking().Where(x => x.CaseId == caseId).OrderBy(x => x.Order).ToListAsync(cancellationToken),
            Validation = validation,
            SelectedLocationId = selectedLocId,
            SelectedEvidenceId = selectedEvId,
            SelectedPageId = selectedPgId
        };
    }

    private async Task<IActionResult> CommitAsync(
        Guid caseId,
        int expectedRevision,
        string step,
        string successKey,
        CancellationToken cancellationToken,
        object? routeValues = null,
        object? ajaxPayload = null)
    {
        try
        {
            var newRevision = await writer.SaveEditAsync(caseId, expectedRevision, validator, cancellationToken);
            var message = text[successKey].Value;
            if (IsAjax())
            {
                return Json(new { ok = true, revision = newRevision, message, data = ajaxPayload });
            }

            TempData["AdminMessage"] = message;
            return RedirectToStep(caseId, step, routeValues);
        }
        catch (DbUpdateConcurrencyException)
        {
            return Failure(caseId, step, text["AdminConcurrencyConflict"].Value, StatusCodes.Status409Conflict, routeValues);
        }
        catch (CasePublishBlockedException)
        {
            return Failure(caseId, step, text["AdminPublishedEditBlocked"].Value, StatusCodes.Status400BadRequest, routeValues);
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException pg)
        {
            var key = pg.SqlState switch
            {
                PostgresErrorCodes.UniqueViolation => "AdminDuplicateKeyOrOrder",
                PostgresErrorCodes.ForeignKeyViolation => "AdminInvalidOrReferencedId",
                PostgresErrorCodes.CheckViolation => "AdminConstraintViolation",
                _ => "AdminSaveFailed"
            };
            return Failure(caseId, step, text[key].Value, StatusCodes.Status400BadRequest, routeValues);
        }
        catch (InvalidOperationException ex)
        {
            var key = ex.Message.Contains("reference", StringComparison.OrdinalIgnoreCase)
                ? "AdminInvalidReference"
                : ex.Message.Contains("Coordinates", StringComparison.OrdinalIgnoreCase)
                    ? "AdminInvalidCoordinates"
                    : "AdminSaveFailed";
            return Failure(caseId, step, text[key].Value, StatusCodes.Status400BadRequest, routeValues);
        }
    }

    private IActionResult Failure(Guid caseId, string step, string message, int statusCode = StatusCodes.Status400BadRequest, object? routeValues = null)
    {
        if (IsAjax())
        {
            return StatusCode(statusCode, new { ok = false, error = message });
        }

        TempData["AdminError"] = message;
        return RedirectToStep(caseId, step, routeValues);
    }

    private IActionResult FirstModelError(Guid caseId, string step, object? routeValues = null)
    {
        var error = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).FirstOrDefault()
            ?? text["AdminInvalidInput"].Value;
        return Failure(caseId, step, error, StatusCodes.Status400BadRequest, routeValues);
    }

    private IActionResult RedirectToStep(Guid caseId, string step, object? extra = null)
    {
        var dict = new RouteValueDictionary(extra) { ["caseId"] = caseId, ["step"] = step };
        return RedirectToAction(nameof(Step), dict);
    }

    private bool IsAjax() =>
        string.Equals(Request.Headers.XRequestedWith, "XMLHttpRequest", StringComparison.OrdinalIgnoreCase);

    private static string Clean(string? value) => (value ?? string.Empty).Trim();
    private static string? CleanNullable(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    private static string CleanKey(string? value) => (value ?? string.Empty).Trim().ToLowerInvariant();
}
