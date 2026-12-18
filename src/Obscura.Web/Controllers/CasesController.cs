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
    CaseMediaStorage storage,
    IWebHostEnvironment environment) : Controller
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

        return View(new InvestigationRoomViewModel
        {
            Room = room,
            ShowDevelopmentUpcomingTools = environment.IsDevelopment()
        });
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

        return View(new EvidenceViewerViewModel
        {
            Viewer = viewer,
            ShowStage09CompareNotice = environment.IsDevelopment()
        });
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

    private IActionResult UnavailableCase()
    {
        Response.StatusCode = StatusCodes.Status404NotFound;
        return View("Unavailable");
    }
}
