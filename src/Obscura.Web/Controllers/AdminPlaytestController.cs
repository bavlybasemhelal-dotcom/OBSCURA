using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Obscura.Web.Models.Cases;
using Obscura.Web.Services;
using Obscura.Web.Services.Cases;
using Obscura.Web.ViewModels.Cases;

namespace Obscura.Web.Controllers;

/// <summary>
/// Admin-only interactive playtest over the exact same real investigation engine and Razor views.
/// Works on both Draft and Published cases, uses the isolated obscura.playtest.v1 localStorage prefix,
/// and never mutates gameplay rows in PostgreSQL.
/// </summary>
[Authorize(Roles = AppRoles.Admin)]
[Route("Admin/Cases/{caseId:guid}/Playtest")]
[ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
public sealed class AdminPlaytestController(
    InvestigatorCaseReader reader,
    InvestigationEngineReader engineReader,
    AdvancedInvestigationReader advancedReader,
    CaseResultsService resultsService,
    CasePublicationValidator validator,
    CaseMediaStorage storage) : Controller
{
    [HttpGet("")]
    public IActionResult Index([FromRoute] Guid caseId) => RedirectToAction(nameof(Room), new { caseId });

    [HttpGet("Room")]
    public async Task<IActionResult> Room([FromRoute] Guid caseId, CancellationToken cancellationToken)
    {
        EnablePlaytest(caseId);
        var room = await reader.GetRoomAsync("", cancellationToken);
        if (room is null) return NotFound();
        ViewData["PlaytestValidation"] = await validator.ValidateForPublishAsync(caseId, cancellationToken);
        return View("~/Views/Cases/Room.cshtml", new InvestigationRoomViewModel
        {
            Room = room,
            ShowDevelopmentUpcomingTools = false
        });
    }

    [HttpGet("Story/{chapter:int?}")]
    public async Task<IActionResult> Story([FromRoute] Guid caseId, [FromRoute] int chapter = 1, CancellationToken cancellationToken = default)
    {
        EnablePlaytest(caseId);
        var result = await reader.GetStoryAsync("", chapter, cancellationToken);
        if (result is null || result.ChapterOutOfRange) return NotFound();
        if (result.Chapter is null) return RedirectToAction(nameof(Briefing), new { caseId });
        return View("~/Views/Cases/Story.cshtml", new CaseStoryViewModel { Case = result.Case, Chapter = result.Chapter });
    }

    [HttpGet("Briefing")]
    public async Task<IActionResult> Briefing([FromRoute] Guid caseId, CancellationToken cancellationToken)
    {
        EnablePlaytest(caseId);
        var briefing = await reader.GetBriefingAsync("", cancellationToken);
        return briefing is null ? NotFound() : View("~/Views/Cases/Briefing.cshtml", new CaseBriefingViewModel { Briefing = briefing });
    }

    [HttpGet("Scenes/{locationKey?}")]
    public async Task<IActionResult> Scenes([FromRoute] Guid caseId, [FromRoute] string? locationKey, CancellationToken cancellationToken)
    {
        EnablePlaytest(caseId);
        var explorer = await engineReader.GetSceneExplorerAsync("", locationKey, cancellationToken);
        return explorer is null ? NotFound() : View("~/Views/Cases/Scenes.cshtml", new SceneExplorerViewModel { Explorer = explorer });
    }

    [HttpGet("Map")]
    public async Task<IActionResult> Map([FromRoute] Guid caseId, CancellationToken cancellationToken)
    {
        EnablePlaytest(caseId);
        var map = await engineReader.GetCaseMapAsync("", cancellationToken);
        return map is null ? NotFound() : View("~/Views/Cases/Map.cshtml", new CaseMapViewModel { Map = map });
    }

    [HttpGet("Evidence/{evidenceKey?}")]
    public async Task<IActionResult> Evidence([FromRoute] Guid caseId, [FromRoute] string? evidenceKey, CancellationToken cancellationToken)
    {
        EnablePlaytest(caseId);
        var viewer = await engineReader.GetEvidenceViewerAsync("", evidenceKey, cancellationToken);
        return viewer is null ? NotFound() : View("~/Views/Cases/Evidence.cshtml", new EvidenceViewerViewModel { Viewer = viewer });
    }

    [HttpGet("Board")]
    public async Task<IActionResult> Board([FromRoute] Guid caseId, CancellationToken cancellationToken)
    {
        EnablePlaytest(caseId);
        var board = await engineReader.GetEvidenceBoardAsync("", cancellationToken);
        return board is null ? NotFound() : View("~/Views/Cases/Board.cshtml", new EvidenceBoardViewModel { Board = board });
    }

    [HttpGet("Suspects")]
    public async Task<IActionResult> Suspects([FromRoute] Guid caseId, CancellationToken cancellationToken)
    {
        EnablePlaytest(caseId);
        var ws = await advancedReader.GetSuspectsAsync("", cancellationToken);
        return ws is null ? NotFound() : View("~/Views/Cases/Suspects.cshtml", new SuspectsWorkspaceViewModel { Workspace = ws });
    }

    [HttpGet("Interrogation/{characterKey?}")]
    public async Task<IActionResult> Interrogation([FromRoute] Guid caseId, [FromRoute] string? characterKey, CancellationToken cancellationToken)
    {
        EnablePlaytest(caseId);
        var ws = await advancedReader.GetInterrogationAsync("", characterKey, cancellationToken);
        return ws is null ? NotFound() : View("~/Views/Cases/Interrogation.cshtml", new InterrogationWorkspaceViewModel { Workspace = ws });
    }

    [HttpPost("Interrogation/Ask")]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(16384)]
    public async Task<IActionResult> AskQuestion([FromRoute] Guid caseId, [FromBody] AskQuestionInput? input, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid || input is null || input.QuestionId == Guid.Empty || input.Revision < 1) return BadRequest();
        EnablePlaytest(caseId);
        var result = await advancedReader.AskQuestionAsync("", input.QuestionId, input.Revision, input.Progress, cancellationToken);
        return result.Status switch
        {
            CheckActionStatus.NotFound => NotFound(),
            CheckActionStatus.InvalidInput => BadRequest(),
            CheckActionStatus.Locked => Conflict(new { locked = true }),
            _ => Ok(new
            {
                questionId = result.QuestionId,
                characterId = result.CharacterId,
                answerEn = result.AnswerEn,
                answerAr = result.AnswerAr,
                triggeredEffects = CasePayloadHelper.ProjectEffects(result.TriggeredEffects)
            })
        };
    }

    [HttpGet("Timeline")]
    public async Task<IActionResult> Timeline([FromRoute] Guid caseId, CancellationToken cancellationToken)
    {
        EnablePlaytest(caseId);
        var ws = await advancedReader.GetTimelineAsync("", cancellationToken);
        return ws is null ? NotFound() : View("~/Views/Cases/Timeline.cshtml", new TimelineWorkspaceViewModel { Workspace = ws });
    }

    [HttpGet("Compare")]
    public async Task<IActionResult> Compare([FromRoute] Guid caseId, [FromQuery] string? first, [FromQuery] string? second, CancellationToken cancellationToken)
    {
        EnablePlaytest(caseId);
        var ws = await advancedReader.GetCompareAsync("", first, second, cancellationToken);
        return ws is null ? NotFound() : View("~/Views/Cases/Compare.cshtml", new CompareWorkspaceViewModel { Workspace = ws });
    }

    [HttpPost("Compare/Check")]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(16384)]
    public async Task<IActionResult> CheckComparison([FromRoute] Guid caseId, [FromBody] CheckComparisonInput? input, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid || input is null || input.FirstEvidenceId == Guid.Empty
            || input.SecondEvidenceId == Guid.Empty || input.FirstEvidenceId == input.SecondEvidenceId
            || input.Revision < 1)
        {
            return BadRequest();
        }
        EnablePlaytest(caseId);
        var result = await advancedReader.CheckComparisonAsync("", input.FirstEvidenceId, input.SecondEvidenceId, input.Revision, input.Progress, cancellationToken);
        return result.Status switch
        {
            CheckActionStatus.NotFound => NotFound(),
            CheckActionStatus.InvalidInput => BadRequest(),
            CheckActionStatus.Locked => Conflict(new { locked = true }),
            _ => Ok(new
            {
                matched = result.Matched,
                comparisonRuleId = result.ComparisonRuleId,
                resultEn = result.ResultEn,
                resultAr = result.ResultAr,
                triggeredEffects = CasePayloadHelper.ProjectEffects(result.TriggeredEffects)
            })
        };
    }

    [HttpGet("Contradictions")]
    public async Task<IActionResult> Contradictions([FromRoute] Guid caseId, [FromQuery] Guid? question, CancellationToken cancellationToken)
    {
        EnablePlaytest(caseId);
        var ws = await advancedReader.GetContradictionsAsync("", question, cancellationToken);
        return ws is null ? NotFound() : View("~/Views/Cases/Contradictions.cshtml", new ContradictionWorkspaceViewModel { Workspace = ws });
    }

    [HttpPost("Contradictions/Check")]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(16384)]
    public async Task<IActionResult> CheckContradiction([FromRoute] Guid caseId, [FromBody] CheckContradictionInput? input, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid || input is null || input.InterviewQuestionId == Guid.Empty
            || input.EvidenceId == Guid.Empty || input.Revision < 1)
        {
            return BadRequest();
        }
        EnablePlaytest(caseId);
        var result = await advancedReader.CheckContradictionAsync(
            "", input.InterviewQuestionId, input.EvidenceId, input.EvidenceDetailId, input.Revision, input.Progress, cancellationToken);
        return result.Status switch
        {
            CheckActionStatus.NotFound => NotFound(),
            CheckActionStatus.InvalidInput => BadRequest(),
            CheckActionStatus.Locked => Conflict(new { locked = true }),
            _ => Ok(new
            {
                matched = result.Matched,
                contradictionRuleId = result.ContradictionRuleId,
                explanationEn = result.ExplanationEn,
                explanationAr = result.ExplanationAr,
                triggeredEffects = CasePayloadHelper.ProjectEffects(result.TriggeredEffects)
            })
        };
    }

    [HttpGet("Puzzles")]
    public async Task<IActionResult> Puzzles([FromRoute] Guid caseId, CancellationToken cancellationToken)
    {
        EnablePlaytest(caseId);
        var ws = await advancedReader.GetPuzzlesAsync("", cancellationToken);
        return ws is null ? NotFound() : View("~/Views/Cases/Puzzles.cshtml", new PuzzleLabWorkspaceViewModel { Workspace = ws });
    }

    [HttpPost("Puzzles/Check")]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(16384)]
    public async Task<IActionResult> CheckPuzzle([FromRoute] Guid caseId, [FromBody] CheckPuzzleInput? input, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid || input is null || input.PuzzleId == Guid.Empty || input.Revision < 1) return BadRequest();
        EnablePlaytest(caseId);
        var result = await advancedReader.CheckPuzzleAsync(
            "", input.PuzzleId, input.Revision, input.SelectedOptionId, input.TextAnswer,
            input.NumberAnswer, input.OrderedOptionIds, input.Progress, cancellationToken);
        return result.Status switch
        {
            CheckActionStatus.NotFound => NotFound(),
            CheckActionStatus.InvalidInput => BadRequest(),
            CheckActionStatus.Locked => Conflict(new { locked = true }),
            _ => Ok(new
            {
                solved = result.Solved,
                puzzleId = result.PuzzleId,
                feedbackEn = result.FeedbackEn,
                feedbackAr = result.FeedbackAr,
                triggeredEffects = CasePayloadHelper.ProjectEffects(result.TriggeredEffects)
            })
        };
    }

    [HttpGet("Notebook")]
    public async Task<IActionResult> Notebook([FromRoute] Guid caseId, CancellationToken cancellationToken)
    {
        EnablePlaytest(caseId);
        var ws = await advancedReader.GetNotebookAsync("", cancellationToken);
        return ws is null ? NotFound() : View("~/Views/Cases/Notebook.cshtml", new NotebookWorkspaceViewModel { Workspace = ws });
    }

    [HttpGet("Hints")]
    public async Task<IActionResult> Hints([FromRoute] Guid caseId, CancellationToken cancellationToken)
    {
        EnablePlaytest(caseId);
        var ws = await advancedReader.GetHintsAsync("", cancellationToken);
        return ws is null ? NotFound() : View("~/Views/Cases/Hints.cshtml", new HintCenterWorkspaceViewModel { Workspace = ws });
    }

    [HttpPost("Hints/Reveal")]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(16384)]
    public async Task<IActionResult> RevealHint([FromRoute] Guid caseId, [FromBody] RevealHintInput? input, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid || input is null || input.HintId == Guid.Empty || input.Revision < 1) return BadRequest();
        EnablePlaytest(caseId);
        var result = await advancedReader.RevealHintAsync("", input.HintId, input.Revision, input.Progress, cancellationToken);
        return result.Status switch
        {
            CheckActionStatus.NotFound => NotFound(),
            CheckActionStatus.InvalidInput => BadRequest(),
            CheckActionStatus.Locked => Conflict(new { locked = true }),
            _ => Ok(new
            {
                hintId = result.HintId,
                order = result.Order,
                cost = result.Cost,
                textEn = result.TextEn,
                textAr = result.TextAr
            })
        };
    }

    [HttpGet("Theories")]
    public async Task<IActionResult> Theories([FromRoute] Guid caseId, CancellationToken cancellationToken)
    {
        EnablePlaytest(caseId);
        var ws = await advancedReader.GetTheoriesAsync("", cancellationToken);
        return ws is null ? NotFound() : View("~/Views/Cases/Theories.cshtml", new TheoryBuilderWorkspaceViewModel { Workspace = ws });
    }

    [HttpGet("Objectives")]
    public async Task<IActionResult> Objectives([FromRoute] Guid caseId, CancellationToken cancellationToken)
    {
        EnablePlaytest(caseId);
        var ws = await advancedReader.GetObjectivesAsync("", cancellationToken);
        return ws is null ? NotFound() : View("~/Views/Cases/Objectives.cshtml", new ObjectivesWorkspaceViewModel { Workspace = ws });
    }

    [HttpGet("Deduction")]
    public async Task<IActionResult> Deduction([FromRoute] Guid caseId, CancellationToken cancellationToken)
    {
        EnablePlaytest(caseId);
        var ws = await resultsService.GetPlaytestDeductionAsync(caseId, cancellationToken);
        return ws is null ? NotFound() : View("~/Views/Cases/Deduction.cshtml", new DeductionWorkspaceViewModel { Workspace = ws });
    }

    [HttpPost("Deduction/Evaluate")]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(16384)]
    public async Task<IActionResult> EvaluateDeduction([FromRoute] Guid caseId, [FromBody] EvaluateDeductionInput? input, CancellationToken cancellationToken)
    {
        var adminUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(adminUserId) || !ModelState.IsValid || input is null || input.Revision < 1)
        {
            return BadRequest();
        }

        var result = await resultsService.EvaluatePlaytestDeductionAsync(
            caseId, adminUserId, input.CharacterId, input.MotiveOptionId, input.EvidenceIds,
            input.Revision, input.HintCount, input.HintCostUsed, cancellationToken);

        if (result.Status == DeductionRequestStatus.NotFound) return NotFound();
        if (result.Status == DeductionRequestStatus.InvalidInput) return BadRequest();
        if (result.Status == DeductionRequestStatus.MissingSolution) return StatusCode(StatusCodes.Status409Conflict);

        var o = result.Outcome!;
        return Ok(new
        {
            isCorrect = o.IsCorrect,
            suspectCorrect = o.SuspectCorrect,
            motiveCorrect = o.MotiveCorrect,
            evidenceComplete = o.EvidenceComplete,
            hasIrrelevantEvidence = o.HasIrrelevantEvidence,
            matchedRequiredCount = o.MatchedRequiredCount,
            totalRequiredCount = o.TotalRequiredCount,
            matchedOptionalCount = o.MatchedOptionalCount,
            irrelevantCount = o.IrrelevantCount,
            scores = new
            {
                suspectScore = o.Scores.SuspectScore,
                suspectWeight = o.Scores.SuspectWeight,
                motiveScore = o.Scores.MotiveScore,
                motiveWeight = o.Scores.MotiveWeight,
                evidenceScore = o.Scores.EvidenceScore,
                evidenceWeight = o.Scores.EvidenceWeight,
                hintsScore = o.Scores.HintsScore,
                hintsWeight = o.Scores.HintsWeight,
                totalScore = o.Scores.TotalScore
            },
            ticket = o.IsCorrect ? result.Ticket : null,
            reconstructionUrl = o.IsCorrect && result.Ticket is not null
                ? Url.Action(nameof(Reconstruction), new { caseId, chapter = 1, ticket = result.Ticket })
                : null,
            debriefUrl = o.IsCorrect && result.Ticket is not null
                ? Url.Action(nameof(Debrief), new { caseId, ticket = result.Ticket })
                : null
        });
    }

    [HttpGet("Reconstruction/{chapter:int?}")]
    public async Task<IActionResult> Reconstruction([FromRoute] Guid caseId, [FromRoute] int chapter = 1,
        [FromQuery] string? ticket = null, CancellationToken cancellationToken = default)
    {
        EnablePlaytest(caseId);
        var adminUserId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";
        var (data, forbidden, outOfRange) = await resultsService.GetPlaytestReconstructionAsync(
            caseId, adminUserId, ticket, chapter, cancellationToken);

        if (forbidden)
        {
            Response.StatusCode = StatusCodes.Status403Forbidden;
            return View("~/Views/Cases/SolutionLocked.cshtml", new SolutionLockedViewModel { CaseSlug = "", PlaytestCaseId = caseId });
        }

        if (data is null || outOfRange) return NotFound();
        Response.Headers["Referrer-Policy"] = "no-referrer";
        return View("~/Views/Cases/Reconstruction.cshtml", new CaseReconstructionViewModel { Reconstruction = data });
    }

    [HttpGet("Debrief")]
    public async Task<IActionResult> Debrief([FromRoute] Guid caseId, [FromQuery] string? ticket = null, CancellationToken cancellationToken = default)
    {
        EnablePlaytest(caseId);
        var adminUserId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";
        var (data, forbidden) = await resultsService.GetPlaytestDebriefAsync(caseId, adminUserId, ticket, cancellationToken);

        if (forbidden)
        {
            Response.StatusCode = StatusCodes.Status403Forbidden;
            return View("~/Views/Cases/SolutionLocked.cshtml", new SolutionLockedViewModel { CaseSlug = "", PlaytestCaseId = caseId });
        }

        if (data is null) return NotFound();
        Response.Headers["Referrer-Policy"] = "no-referrer";
        return View("~/Views/Cases/Debrief.cshtml", new CaseDebriefViewModel { Debrief = data });
    }

    [HttpGet("Media/{mediaId:guid}")]
    public async Task<IActionResult> Media([FromRoute] Guid caseId, [FromRoute] Guid mediaId, CancellationToken cancellationToken)
    {
        EnablePlaytest(caseId);
        var media = await reader.GetAuthorizedPublicMediaAsync("", mediaId, cancellationToken);
        return OpenMedia(media);
    }

    [HttpPost("Media/{mediaId:guid}/Inspect")]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(2048)]
    public async Task<IActionResult> InspectImage([FromRoute] Guid caseId, [FromRoute] Guid mediaId,
        [FromBody] InspectionImageInput? input, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid || input is null || input.PageId == Guid.Empty || input.Revision < 1
            || input.Tool is not (EvidenceTools.None or EvidenceTools.Magnifier or EvidenceTools.Flashlight
                or EvidenceTools.Ultraviolet or EvidenceTools.Scanner))
        {
            return BadRequest();
        }
        EnablePlaytest(caseId);
        var media = await reader.GetInspectionMediaAsync("", mediaId, input.PageId, input.DetailId, input.Revision, input.Tool, cancellationToken);
        return OpenMedia(media);
    }

    [HttpGet("EndingMedia/{mediaId:guid}")]
    public async Task<IActionResult> EndingMedia([FromRoute] Guid caseId, [FromRoute] Guid mediaId,
        [FromQuery] string? ticket = null, CancellationToken cancellationToken = default)
    {
        var adminUserId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";
        var (media, forbidden) = await resultsService.GetAuthorizedEndingMediaAsync(
            slug: null, caseId, allowDraft: true, adminUserId, isAdminPlaytest: true, mediaId, ticket, cancellationToken);

        if (forbidden) return StatusCode(StatusCodes.Status403Forbidden);
        return OpenMedia(media);
    }

    private void EnablePlaytest(Guid caseId)
    {
        reader.EnableAdminPlaytestForCase(caseId);
        engineReader.EnableAdminPlaytestForCase(caseId);
        advancedReader.EnableAdminPlaytestForCase(caseId);
        ViewData["IsPlaytest"] = true;
        ViewData["PlaytestCaseId"] = caseId;
    }

    private IActionResult OpenMedia(PublicMediaFileDto? media)
    {
        if (media is null) return NotFound();
        var stream = storage.OpenRead(media.CaseId, media.StorageName);
        if (stream is null) return NotFound();
        Response.Headers["X-Content-Type-Options"] = "nosniff";
        Response.Headers["Content-Security-Policy"] = "default-src 'none'";
        return File(stream, media.ContentType);
    }
}
