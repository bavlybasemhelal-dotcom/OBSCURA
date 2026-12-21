using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Obscura.Web.Models.Cases;
using Obscura.Web.Services;
using Obscura.Web.Services.Cases;
using Obscura.Web.ViewModels.Cases;

namespace Obscura.Web.Controllers;

[Authorize(Roles = AppRoles.User)]
[Route("Cases")]
[ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
public sealed class CasesController(
    InvestigatorCaseReader reader,
    InvestigationEngineReader engineReader,
    AdvancedInvestigationReader advancedReader,
    CaseResultsService resultsService,
    CaseMediaStorage storage) : Controller
{
    [HttpGet("")]
    public async Task<IActionResult> Index(
        string? search,
        string? category,
        CaseDifficulty? difficulty,
        CancellationToken cancellationToken)
    {
        var categories = await reader.GetCategoriesAsync(cancellationToken);
        var cases = await reader.GetPublishedCasesAsync(search, category, difficulty, cancellationToken: cancellationToken);

        return View(new CaseLibraryViewModel
        {
            Search = search?.Trim(),
            Category = category?.Trim().ToLowerInvariant(),
            Difficulty = difficulty,
            Categories = categories,
            Cases = cases
        });
    }

    [HttpGet("{slug}")]
    public async Task<IActionResult> Open([FromRoute] string slug, CancellationToken cancellationToken)
    {
        var story = await reader.GetStoryAsync(slug, 1, cancellationToken);
        if (story is null)
        {
            return UnavailableCase();
        }

        return story.Chapter is not null
            ? RedirectToAction(nameof(Story), new { slug = story.Case.Slug, chapter = 1 })
            : RedirectToAction(nameof(Briefing), new { slug = story.Case.Slug });
    }

    [HttpGet("{slug}/Story/{chapter:int?}")]
    public async Task<IActionResult> Story([FromRoute] string slug, [FromRoute] int chapter = 1, CancellationToken cancellationToken = default)
    {
        var result = await reader.GetStoryAsync(slug, chapter, cancellationToken);
        if (result is null)
        {
            return UnavailableCase();
        }

        if (result.ChapterOutOfRange)
        {
            return UnavailableCase();
        }

        if (result.Chapter is null)
        {
            return RedirectToAction(nameof(Briefing), new { slug = result.Case.Slug });
        }

        return View(new CaseStoryViewModel
        {
            Case = result.Case,
            Chapter = result.Chapter
        });
    }

    [HttpGet("{slug}/Briefing")]
    public async Task<IActionResult> Briefing([FromRoute] string slug, CancellationToken cancellationToken)
    {
        var briefing = await reader.GetBriefingAsync(slug, cancellationToken);
        if (briefing is null)
        {
            return UnavailableCase();
        }

        return View(new CaseBriefingViewModel
        {
            Briefing = briefing
        });
    }

    [HttpGet("{slug}/Room")]
    public async Task<IActionResult> Room([FromRoute] string slug, CancellationToken cancellationToken)
    {
        var room = await reader.GetRoomAsync(slug, cancellationToken);
        if (room is null)
        {
            return UnavailableCase();
        }

        return View(new InvestigationRoomViewModel { Room = room });
    }

    [HttpGet("{slug}/Scenes/{locationKey?}")]
    public async Task<IActionResult> Scenes([FromRoute] string slug, [FromRoute] string? locationKey,
        CancellationToken cancellationToken)
    {
        var explorer = await engineReader.GetSceneExplorerAsync(slug, locationKey, cancellationToken);
        if (explorer is null)
        {
            return UnavailableCase();
        }

        return View(new SceneExplorerViewModel { Explorer = explorer });
    }

    [HttpGet("{slug}/Map")]
    public async Task<IActionResult> Map([FromRoute] string slug, CancellationToken cancellationToken)
    {
        var map = await engineReader.GetCaseMapAsync(slug, cancellationToken);
        if (map is null)
        {
            return UnavailableCase();
        }

        return View(new CaseMapViewModel { Map = map });
    }

    [HttpGet("{slug}/Evidence/{evidenceKey?}")]
    public async Task<IActionResult> Evidence([FromRoute] string slug, [FromRoute] string? evidenceKey,
        CancellationToken cancellationToken)
    {
        var viewer = await engineReader.GetEvidenceViewerAsync(slug, evidenceKey, cancellationToken);
        if (viewer is null)
        {
            return UnavailableCase();
        }

        return View(new EvidenceViewerViewModel { Viewer = viewer });
    }

    [HttpGet("{slug}/Board")]
    public async Task<IActionResult> Board([FromRoute] string slug, CancellationToken cancellationToken)
    {
        var board = await engineReader.GetEvidenceBoardAsync(slug, cancellationToken);
        if (board is null)
        {
            return UnavailableCase();
        }

        return View(new EvidenceBoardViewModel { Board = board });
    }

    [HttpGet("{slug}/Suspects")]
    public async Task<IActionResult> Suspects([FromRoute] string slug, CancellationToken cancellationToken)
    {
        var workspace = await advancedReader.GetSuspectsAsync(slug, cancellationToken);
        return workspace is null
            ? UnavailableCase()
            : View(new SuspectsWorkspaceViewModel { Workspace = workspace });
    }

    [HttpGet("{slug}/Interrogation/{characterKey?}")]
    public async Task<IActionResult> Interrogation([FromRoute] string slug, [FromRoute] string? characterKey,
        CancellationToken cancellationToken)
    {
        var workspace = await advancedReader.GetInterrogationAsync(slug, characterKey, cancellationToken);
        return workspace is null
            ? UnavailableCase()
            : View(new InterrogationWorkspaceViewModel { Workspace = workspace });
    }

    [HttpPost("{slug}/Interrogation/Ask")]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(16384)]
    public async Task<IActionResult> AskQuestion([FromRoute] string slug, [FromBody] AskQuestionInput? input,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid || input is null || input.QuestionId == Guid.Empty || input.Revision < 1)
        {
            return BadRequest();
        }

        var result = await advancedReader.AskQuestionAsync(slug, input.QuestionId, input.Revision, input.Progress, cancellationToken);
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
                triggeredEffects = ProjectEffects(result.TriggeredEffects)
            })
        };
    }

    [HttpGet("{slug}/Timeline")]
    public async Task<IActionResult> Timeline([FromRoute] string slug, CancellationToken cancellationToken)
    {
        var workspace = await advancedReader.GetTimelineAsync(slug, cancellationToken);
        return workspace is null
            ? UnavailableCase()
            : View(new TimelineWorkspaceViewModel { Workspace = workspace });
    }

    [HttpGet("{slug}/Compare")]
    public async Task<IActionResult> Compare([FromRoute] string slug, [FromQuery] string? first, [FromQuery] string? second,
        CancellationToken cancellationToken)
    {
        var workspace = await advancedReader.GetCompareAsync(slug, first, second, cancellationToken);
        return workspace is null
            ? UnavailableCase()
            : View(new CompareWorkspaceViewModel { Workspace = workspace });
    }

    [HttpPost("{slug}/Compare/Check")]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(16384)]
    public async Task<IActionResult> CheckComparison([FromRoute] string slug, [FromBody] CheckComparisonInput? input,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid || input is null || input.FirstEvidenceId == Guid.Empty
            || input.SecondEvidenceId == Guid.Empty || input.FirstEvidenceId == input.SecondEvidenceId
            || input.Revision < 1)
        {
            return BadRequest();
        }

        var result = await advancedReader.CheckComparisonAsync(
            slug, input.FirstEvidenceId, input.SecondEvidenceId, input.Revision, input.Progress, cancellationToken);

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
                triggeredEffects = ProjectEffects(result.TriggeredEffects)
            })
        };
    }

    [HttpGet("{slug}/Contradictions")]
    public async Task<IActionResult> Contradictions([FromRoute] string slug, [FromQuery] Guid? question,
        CancellationToken cancellationToken)
    {
        var workspace = await advancedReader.GetContradictionsAsync(slug, question, cancellationToken);
        return workspace is null
            ? UnavailableCase()
            : View(new ContradictionWorkspaceViewModel { Workspace = workspace });
    }

    [HttpPost("{slug}/Contradictions/Check")]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(16384)]
    public async Task<IActionResult> CheckContradiction([FromRoute] string slug, [FromBody] CheckContradictionInput? input,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid || input is null || input.InterviewQuestionId == Guid.Empty
            || input.EvidenceId == Guid.Empty || input.Revision < 1)
        {
            return BadRequest();
        }

        var result = await advancedReader.CheckContradictionAsync(
            slug, input.InterviewQuestionId, input.EvidenceId, input.EvidenceDetailId, input.Revision, input.Progress, cancellationToken);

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
                triggeredEffects = ProjectEffects(result.TriggeredEffects)
            })
        };
    }

    [HttpGet("{slug}/Puzzles")]
    public async Task<IActionResult> Puzzles([FromRoute] string slug, CancellationToken cancellationToken)
    {
        var workspace = await advancedReader.GetPuzzlesAsync(slug, cancellationToken);
        return workspace is null
            ? UnavailableCase()
            : View(new PuzzleLabWorkspaceViewModel { Workspace = workspace });
    }

    [HttpPost("{slug}/Puzzles/Check")]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(16384)]
    public async Task<IActionResult> CheckPuzzle([FromRoute] string slug, [FromBody] CheckPuzzleInput? input,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid || input is null || input.PuzzleId == Guid.Empty || input.Revision < 1)
        {
            return BadRequest();
        }

        var result = await advancedReader.CheckPuzzleAsync(
            slug, input.PuzzleId, input.Revision, input.SelectedOptionId, input.TextAnswer,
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
                triggeredEffects = ProjectEffects(result.TriggeredEffects)
            })
        };
    }

    [HttpGet("{slug}/Notebook")]
    public async Task<IActionResult> Notebook([FromRoute] string slug, CancellationToken cancellationToken)
    {
        var workspace = await advancedReader.GetNotebookAsync(slug, cancellationToken);
        return workspace is null
            ? UnavailableCase()
            : View(new NotebookWorkspaceViewModel { Workspace = workspace });
    }

    [HttpGet("{slug}/Hints")]
    public async Task<IActionResult> Hints([FromRoute] string slug, CancellationToken cancellationToken)
    {
        var workspace = await advancedReader.GetHintsAsync(slug, cancellationToken);
        return workspace is null
            ? UnavailableCase()
            : View(new HintCenterWorkspaceViewModel { Workspace = workspace });
    }

    [HttpPost("{slug}/Hints/Reveal")]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(16384)]
    public async Task<IActionResult> RevealHint([FromRoute] string slug, [FromBody] RevealHintInput? input,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid || input is null || input.HintId == Guid.Empty || input.Revision < 1)
        {
            return BadRequest();
        }

        var result = await advancedReader.RevealHintAsync(slug, input.HintId, input.Revision, input.Progress, cancellationToken);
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

    [HttpGet("{slug}/Theories")]
    public async Task<IActionResult> Theories([FromRoute] string slug, CancellationToken cancellationToken)
    {
        var workspace = await advancedReader.GetTheoriesAsync(slug, cancellationToken);
        return workspace is null
            ? UnavailableCase()
            : View(new TheoryBuilderWorkspaceViewModel { Workspace = workspace });
    }

    [HttpGet("{slug}/Objectives")]
    public async Task<IActionResult> Objectives([FromRoute] string slug, CancellationToken cancellationToken)
    {
        var workspace = await advancedReader.GetObjectivesAsync(slug, cancellationToken);
        return workspace is null
            ? UnavailableCase()
            : View(new ObjectivesWorkspaceViewModel { Workspace = workspace });
    }

    [HttpGet("{slug}/Media/{mediaId:guid}")]
    public async Task<IActionResult> Media([FromRoute] string slug, [FromRoute] Guid mediaId, CancellationToken cancellationToken)
    {
        var media = await reader.GetAuthorizedPublicMediaAsync(slug, mediaId, cancellationToken);
        return OpenMedia(media);
    }

    [HttpPost("{slug}/Media/{mediaId:guid}/Inspect")]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(2048)]
    public async Task<IActionResult> InspectImage([FromRoute] string slug, [FromRoute] Guid mediaId,
        [FromBody] InspectionImageInput? input, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid || input is null || input.PageId == Guid.Empty || input.Revision < 1
            || input.Tool is not (EvidenceTools.None or EvidenceTools.Magnifier or EvidenceTools.Flashlight
                or EvidenceTools.Ultraviolet or EvidenceTools.Scanner))
        {
            return BadRequest();
        }

        var media = await reader.GetInspectionMediaAsync(slug, mediaId, input.PageId, input.DetailId,
            input.Revision, input.Tool, cancellationToken);
        return OpenMedia(media);
    }

    [HttpGet("{slug}/Deduction")]
    public async Task<IActionResult> Deduction([FromRoute] string slug, CancellationToken cancellationToken)
    {
        var workspace = await resultsService.GetPublishedDeductionAsync(slug, cancellationToken);
        return workspace is null
            ? UnavailableCase()
            : View(new DeductionWorkspaceViewModel { Workspace = workspace });
    }

    [HttpPost("{slug}/Deduction/Evaluate")]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(16384)]
    public async Task<IActionResult> EvaluateDeduction([FromRoute] string slug, [FromBody] EvaluateDeductionInput? input,
        CancellationToken cancellationToken)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userId) || !ModelState.IsValid || input is null || input.Revision < 1)
        {
            return BadRequest();
        }

        var result = await resultsService.EvaluatePublishedDeductionAsync(
            slug, userId, input.CharacterId, input.MotiveOptionId, input.EvidenceIds,
            input.Revision, input.HintCount, input.HintCostUsed, cancellationToken);

        return result.Status switch
        {
            DeductionRequestStatus.NotFound => NotFound(),
            DeductionRequestStatus.InvalidInput => BadRequest(),
            DeductionRequestStatus.MissingSolution => StatusCode(StatusCodes.Status409Conflict),
            _ => Ok(BuildEvaluationPayload(slug, playtestCaseId: null, result))
        };
    }

    [HttpGet("{slug}/Reconstruction/{chapter:int?}")]
    public async Task<IActionResult> Reconstruction([FromRoute] string slug, [FromRoute] int chapter = 1,
        [FromQuery] string? ticket = null, CancellationToken cancellationToken = default)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";
        var (data, forbidden, outOfRange) = await resultsService.GetPublishedReconstructionAsync(
            slug, userId, ticket, chapter, cancellationToken);

        if (forbidden) return SolutionLocked(slug);
        if (data is null || outOfRange) return UnavailableCase();
        Response.Headers["Referrer-Policy"] = "no-referrer";
        return View(new CaseReconstructionViewModel { Reconstruction = data });
    }

    [HttpGet("{slug}/Debrief")]
    public async Task<IActionResult> Debrief([FromRoute] string slug, [FromQuery] string? ticket = null,
        CancellationToken cancellationToken = default)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";
        var (data, forbidden) = await resultsService.GetPublishedDebriefAsync(slug, userId, ticket, cancellationToken);

        if (forbidden) return SolutionLocked(slug);
        if (data is null) return UnavailableCase();
        Response.Headers["Referrer-Policy"] = "no-referrer";
        return View(new CaseDebriefViewModel { Debrief = data });
    }

    [HttpGet("{slug}/CompletionMedia")]
    public async Task<IActionResult> CompletionMedia(
        [FromRoute] string slug, [FromQuery] string? ticket, [FromServices] IWebHostEnvironment environment,
        CancellationToken cancellationToken)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";
        if (!await resultsService.CanPlayPublishedCompletionAsync(slug, userId, ticket, cancellationToken))
        {
            return StatusCode(StatusCodes.Status403Forbidden);
        }

        var path = Path.Combine(environment.ContentRootPath, "CaseCinematics", "closure.mp4");
        if (!System.IO.File.Exists(path)) return NotFound();

        Response.Headers["Referrer-Policy"] = "no-referrer";
        Response.Headers["X-Content-Type-Options"] = "nosniff";
        return PhysicalFile(path, "video/mp4", enableRangeProcessing: true);
    }

    [HttpGet("{slug}/EndingMedia/{mediaId:guid}")]
    public async Task<IActionResult> EndingMedia([FromRoute] string slug, [FromRoute] Guid mediaId,
        [FromQuery] string? ticket = null, CancellationToken cancellationToken = default)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";
        var (media, forbidden) = await resultsService.GetAuthorizedEndingMediaAsync(
            slug, caseId: null, allowDraft: false, userId, isAdminPlaytest: false, mediaId, ticket, cancellationToken);

        if (forbidden) return StatusCode(StatusCodes.Status403Forbidden);
        return OpenMedia(media);
    }

    private object BuildEvaluationPayload(string slug, Guid? playtestCaseId, EvaluateDeductionResult result)
    {
        var o = result.Outcome!;
        return new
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
            completionMediaUrl = o.IsCorrect && result.Ticket is not null && playtestCaseId is null
                ? Url.Action(nameof(CompletionMedia), new { slug, ticket = result.Ticket }) : null,
            reconstructionUrl = o.IsCorrect && result.Ticket is not null
                ? (playtestCaseId is Guid pid
                    ? Url.Action("Reconstruction", "AdminPlaytest", new { caseId = pid, chapter = 1, ticket = result.Ticket })
                    : Url.Action(nameof(Reconstruction), new { slug, chapter = 1, ticket = result.Ticket }))
                : null,
            debriefUrl = o.IsCorrect && result.Ticket is not null
                ? (playtestCaseId is Guid pid2
                    ? Url.Action("Debrief", "AdminPlaytest", new { caseId = pid2, ticket = result.Ticket })
                    : Url.Action(nameof(Debrief), new { slug, ticket = result.Ticket }))
                : null
        };
    }

    private IActionResult SolutionLocked(string slug)
    {
        Response.StatusCode = StatusCodes.Status403Forbidden;
        return View("SolutionLocked", new SolutionLockedViewModel { CaseSlug = slug });
    }

    private IActionResult OpenMedia(PublicMediaFileDto? media)
    {
        if (media is null)
        {
            return NotFound();
        }

        var stream = storage.OpenRead(media.CaseId, media.StorageName);
        if (stream is null)
        {
            return NotFound();
        }

        Response.Headers["X-Content-Type-Options"] = "nosniff";
        Response.Headers["Content-Security-Policy"] = "default-src 'none'";
        return File(stream, media.ContentType);
    }

    private static object ProjectEffects(IReadOnlyList<PublicEffectDto> effects) =>
        effects.Select(ef => new
        {
            id = ef.Id,
            trigger = (int)ef.Trigger,
            sceneHotspotId = ef.SceneHotspotId,
            sourceDetailId = ef.SourceDetailId,
            sourceQuestionId = ef.SourceQuestionId,
            puzzleId = ef.PuzzleId,
            comparisonRuleId = ef.ComparisonRuleId,
            contradictionRuleId = ef.ContradictionRuleId,
            conditionGroupId = ef.ConditionGroupId,
            target = (int)ef.Target,
            evidenceId = ef.EvidenceId,
            evidenceDetailId = ef.EvidenceDetailId,
            interviewQuestionId = ef.InterviewQuestionId,
            locationId = ef.LocationId,
            objectiveId = ef.ObjectiveId
        });

    private IActionResult UnavailableCase()
    {
        Response.StatusCode = StatusCodes.Status404NotFound;
        return View("Unavailable");
    }
}
