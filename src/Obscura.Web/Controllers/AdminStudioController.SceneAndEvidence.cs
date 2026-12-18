using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Obscura.Web.Models.Cases;
using Obscura.Web.Services.Cases;
using Obscura.Web.ViewModels.Admin;

namespace Obscura.Web.Controllers;

public sealed partial class AdminStudioController
{
    [HttpPost("Metadata")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveMetadata([FromRoute] Guid caseId, CaseMetadataInput input, CancellationToken cancellationToken)
    {
        input.Code = Clean(input.Code).ToUpperInvariant();
        input.Slug = CleanKey(input.Slug);

        if (!ModelState.IsValid)
        {
            return FirstModelError(caseId, "metadata");
        }

        var draft = await db.Cases.FindAsync([caseId], cancellationToken);
        if (draft is null)
        {
            return NotFound();
        }

        if (input.CategoryId is Guid cid && !await db.Categories.AnyAsync(c => c.Id == cid, cancellationToken))
        {
            return Failure(caseId, "metadata", text["AdminInvalidReference"].Value);
        }

        if (await db.Cases.AnyAsync(c => c.Id != caseId && c.Code == input.Code, cancellationToken))
        {
            return Failure(caseId, "metadata", text["AdminDuplicateCode"].Value);
        }

        if (await db.Cases.AnyAsync(c => c.Id != caseId && c.Slug == input.Slug, cancellationToken))
        {
            return Failure(caseId, "metadata", text["AdminDuplicateSlug"].Value);
        }

        if (input.CoverMediaId is Guid coverId && !await db.CaseMedia.AnyAsync(m => m.CaseId == caseId && m.Id == coverId && m.Role == MediaRole.Cover && m.Access == MediaAccess.PublicCase, cancellationToken))
        {
            return Failure(caseId, "metadata", text["AdminInvalidMediaRole"].Value);
        }

        if (input.MapMediaId is Guid mapId && !await db.CaseMedia.AnyAsync(m => m.CaseId == caseId && m.Id == mapId && m.Role == MediaRole.Map && m.Access == MediaAccess.PublicCase, cancellationToken))
        {
            return Failure(caseId, "metadata", text["AdminInvalidMediaRole"].Value);
        }

        draft.Code = input.Code;
        draft.Slug = input.Slug;
        draft.CategoryId = input.CategoryId;
        draft.Difficulty = input.Difficulty;
        draft.TitleEn = Clean(input.TitleEn);
        draft.TitleAr = Clean(input.TitleAr);
        draft.SummaryEn = CleanNullable(input.SummaryEn);
        draft.SummaryAr = CleanNullable(input.SummaryAr);
        draft.BriefingEn = CleanNullable(input.BriefingEn);
        draft.BriefingAr = CleanNullable(input.BriefingAr);
        draft.CoverMediaId = input.CoverMediaId;
        draft.MapMediaId = input.MapMediaId;

        return await CommitAsync(caseId, input.ExpectedRevision, "metadata", "AdminDraftSaved", cancellationToken);
    }

    [HttpPost("Story/Save")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveStoryChapter([FromRoute] Guid caseId, StoryChapterInput input, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return FirstModelError(caseId, "story");
        }

        StoryChapter entity;
        if (input.Id is Guid id)
        {
            var found = await db.StoryChapters.SingleOrDefaultAsync(x => x.CaseId == caseId && x.Id == id, cancellationToken);
            if (found is null) return NotFound();
            entity = found;
        }
        else
        {
            entity = new StoryChapter { CaseId = caseId };
            db.StoryChapters.Add(entity);
        }

        entity.Order = input.Order;
        entity.TitleEn = Clean(input.TitleEn);
        entity.TitleAr = Clean(input.TitleAr);
        entity.BodyEn = Clean(input.BodyEn);
        entity.BodyAr = Clean(input.BodyAr);
        entity.MediaId = input.MediaId;
        entity.CaptionEn = CleanNullable(input.CaptionEn);
        entity.CaptionAr = CleanNullable(input.CaptionAr);

        return await CommitAsync(caseId, input.ExpectedRevision, "story", "AdminDraftSaved", cancellationToken);
    }

    [HttpPost("Story/Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteStoryChapter([FromRoute] Guid caseId, Guid id, int expectedRevision, CancellationToken cancellationToken)
    {
        var entity = await db.StoryChapters.SingleOrDefaultAsync(x => x.CaseId == caseId && x.Id == id, cancellationToken);
        if (entity is null)
        {
            return NotFound();
        }

        db.StoryChapters.Remove(entity);
        return await CommitAsync(caseId, expectedRevision, "story", "AdminItemDeleted", cancellationToken);
    }

    [HttpPost("Locations/Save")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveLocation([FromRoute] Guid caseId, LocationInput input, CancellationToken cancellationToken)
    {
        input.Key = CleanKey(input.Key);
        if (!ModelState.IsValid)
        {
            return FirstModelError(caseId, "locations");
        }

        if ((input.MapX.HasValue != input.MapY.HasValue)
            || (input.MapX.HasValue && !CaseAuthoringRules.IsNormalizedPoint(input.MapX.Value, input.MapY!.Value)))
        {
            return Failure(caseId, "locations", text["AdminInvalidCoordinates"].Value);
        }

        Location entity;
        if (input.Id is Guid id)
        {
            var found = await db.Locations.SingleOrDefaultAsync(x => x.CaseId == caseId && x.Id == id, cancellationToken);
            if (found is null) return NotFound();
            entity = found;
        }
        else
        {
            entity = new Location { CaseId = caseId };
            db.Locations.Add(entity);
        }

        entity.Key = input.Key;
        entity.Order = input.Order;
        entity.TitleEn = Clean(input.TitleEn);
        entity.TitleAr = Clean(input.TitleAr);
        entity.DescriptionEn = CleanNullable(input.DescriptionEn);
        entity.DescriptionAr = CleanNullable(input.DescriptionAr);
        entity.PanoramaMediaId = input.PanoramaMediaId;
        entity.MapX = input.MapX;
        entity.MapY = input.MapY;
        entity.StartsAccessible = input.StartsAccessible;
        entity.ConditionGroupId = input.ConditionGroupId;

        return await CommitAsync(caseId, input.ExpectedRevision, "locations", "AdminDraftSaved", cancellationToken,
            routeValues: new { locationId = entity.Id });
    }

    [HttpPost("Locations/Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteLocation([FromRoute] Guid caseId, Guid id, int expectedRevision, CancellationToken cancellationToken)
    {
        var entity = await db.Locations.SingleOrDefaultAsync(x => x.CaseId == caseId && x.Id == id, cancellationToken);
        if (entity is null) return NotFound();

        if (await db.SceneHotspots.AnyAsync(x => x.CaseId == caseId && x.LocationId == id, cancellationToken)
            || await db.Evidence.AnyAsync(x => x.CaseId == caseId && x.LocationId == id, cancellationToken)
            || await db.CaseConditions.AnyAsync(x => x.CaseId == caseId && x.LocationId == id, cancellationToken)
            || await db.CaseEffects.AnyAsync(x => x.CaseId == caseId && x.LocationId == id, cancellationToken))
        {
            return Failure(caseId, "locations", text["AdminItemInUse"].Value);
        }

        db.Locations.Remove(entity);
        return await CommitAsync(caseId, expectedRevision, "locations", "AdminItemDeleted", cancellationToken);
    }

    [HttpPost("Locations/MapPosition")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveMapPosition([FromRoute] Guid caseId, MapPositionInput input, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return FirstModelError(caseId, "locations");
        }

        var entity = await db.Locations.SingleOrDefaultAsync(x => x.CaseId == caseId && x.Id == input.LocationId, cancellationToken);
        if (entity is null)
        {
            return Failure(caseId, "locations", text["AdminInvalidReference"].Value, StatusCodes.Status404NotFound);
        }

        if ((input.MapX.HasValue != input.MapY.HasValue)
            || (input.MapX.HasValue && !CaseAuthoringRules.IsNormalizedPoint(input.MapX.Value, input.MapY!.Value)))
        {
            return Failure(caseId, "locations", text["AdminInvalidCoordinates"].Value);
        }

        entity.MapX = input.MapX;
        entity.MapY = input.MapY;

        return await CommitAsync(caseId, input.ExpectedRevision, "locations", "AdminDraftSaved", cancellationToken,
            routeValues: new { locationId = entity.Id },
            ajaxPayload: new { entity.Id, entity.Key, entity.TitleEn, entity.TitleAr, entity.MapX, entity.MapY });
    }

    [HttpPost("Hotspots/Save")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveHotspot([FromRoute] Guid caseId, SceneHotspotInput input, CancellationToken cancellationToken)
    {
        input.Key = CleanKey(input.Key);
        if (!ModelState.IsValid)
        {
            return FirstModelError(caseId, "locations", new { locationId = input.LocationId });
        }

        if (!CaseAuthoringRules.IsNormalizedPoint(input.X, input.Y))
        {
            return Failure(caseId, "locations", text["AdminInvalidCoordinates"].Value, routeValues: new { locationId = input.LocationId });
        }

        if (!await db.Locations.AnyAsync(x => x.CaseId == caseId && x.Id == input.LocationId, cancellationToken))
        {
            return Failure(caseId, "locations", text["AdminInvalidReference"].Value);
        }

        SceneHotspot entity;
        if (input.Id is Guid id)
        {
            var found = await db.SceneHotspots.SingleOrDefaultAsync(x => x.CaseId == caseId && x.Id == id, cancellationToken);
            if (found is null) return NotFound();
            entity = found;
        }
        else
        {
            entity = new SceneHotspot { CaseId = caseId };
            db.SceneHotspots.Add(entity);
        }

        entity.LocationId = input.LocationId;
        entity.Key = input.Key;
        entity.X = Math.Round(input.X, 4);
        entity.Y = Math.Round(input.Y, 4);
        entity.LabelEn = Clean(input.LabelEn);
        entity.LabelAr = Clean(input.LabelAr);
        entity.ObservationEn = Clean(input.ObservationEn);
        entity.ObservationAr = Clean(input.ObservationAr);
        entity.EvidenceId = input.EvidenceId;
        entity.ConditionGroupId = input.ConditionGroupId;

        return await CommitAsync(caseId, input.ExpectedRevision, "locations", "AdminDraftSaved", cancellationToken,
            routeValues: new { locationId = entity.LocationId },
            ajaxPayload: new
            {
                entity.Id,
                entity.LocationId,
                entity.Key,
                entity.X,
                entity.Y,
                entity.LabelEn,
                entity.LabelAr,
                entity.ObservationEn,
                entity.ObservationAr,
                entity.EvidenceId,
                entity.ConditionGroupId
            });
    }

    [HttpPost("Hotspots/Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteHotspot([FromRoute] Guid caseId, Guid id, Guid locationId, int expectedRevision, CancellationToken cancellationToken)
    {
        var entity = await db.SceneHotspots.SingleOrDefaultAsync(x => x.CaseId == caseId && x.Id == id, cancellationToken);
        if (entity is null) return NotFound();

        if (await db.CaseEffects.AnyAsync(x => x.CaseId == caseId && x.SceneHotspotId == id, cancellationToken))
        {
            return Failure(caseId, "locations", text["AdminItemInUse"].Value, routeValues: new { locationId });
        }

        db.SceneHotspots.Remove(entity);
        return await CommitAsync(caseId, expectedRevision, "locations", "AdminItemDeleted", cancellationToken,
            routeValues: new { locationId },
            ajaxPayload: new { deletedId = id });
    }

    [HttpPost("Evidence/Save")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveEvidence([FromRoute] Guid caseId, EvidenceInput input, CancellationToken cancellationToken)
    {
        input.Key = CleanKey(input.Key);
        if (!ModelState.IsValid)
        {
            return FirstModelError(caseId, "evidence");
        }

        Evidence entity;
        if (input.Id is Guid id)
        {
            var found = await db.Evidence.SingleOrDefaultAsync(x => x.CaseId == caseId && x.Id == id, cancellationToken);
            if (found is null) return NotFound();
            entity = found;
        }
        else
        {
            entity = new Evidence { CaseId = caseId };
            db.Evidence.Add(entity);
        }

        entity.Key = input.Key;
        entity.Order = input.Order;
        entity.Kind = input.Kind;
        entity.NameEn = Clean(input.NameEn);
        entity.NameAr = Clean(input.NameAr);
        entity.DescriptionEn = CleanNullable(input.DescriptionEn);
        entity.DescriptionAr = CleanNullable(input.DescriptionAr);
        entity.LocationId = input.LocationId;
        entity.StartsAvailable = input.StartsAvailable;
        entity.ConditionGroupId = input.ConditionGroupId;

        return await CommitAsync(caseId, input.ExpectedRevision, "evidence", "AdminDraftSaved", cancellationToken,
            routeValues: new { evidenceId = entity.Id });
    }

    [HttpPost("Evidence/Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteEvidence([FromRoute] Guid caseId, Guid id, int expectedRevision, CancellationToken cancellationToken)
    {
        var entity = await db.Evidence.SingleOrDefaultAsync(x => x.CaseId == caseId && x.Id == id, cancellationToken);
        if (entity is null) return NotFound();

        if (await db.SceneHotspots.AnyAsync(x => x.CaseId == caseId && x.EvidenceId == id, cancellationToken)
            || await db.EvidencePages.AnyAsync(x => x.CaseId == caseId && x.EvidenceId == id, cancellationToken)
            || await db.EvidenceDetails.AnyAsync(x => x.CaseId == caseId && (x.EvidenceId == id || x.LinkedEvidenceId == id), cancellationToken)
            || await db.TimelineEvents.AnyAsync(x => x.CaseId == caseId && x.EvidenceId == id, cancellationToken)
            || await db.ComparisonRules.AnyAsync(x => x.CaseId == caseId && (x.FirstEvidenceId == id || x.SecondEvidenceId == id), cancellationToken)
            || await db.ContradictionRules.AnyAsync(x => x.CaseId == caseId && x.EvidenceId == id, cancellationToken)
            || await db.CaseConditions.AnyAsync(x => x.CaseId == caseId && x.EvidenceId == id, cancellationToken)
            || await db.CaseEffects.AnyAsync(x => x.CaseId == caseId && x.EvidenceId == id, cancellationToken)
            || await db.SolutionEvidence.AnyAsync(x => x.CaseId == caseId && x.EvidenceId == id, cancellationToken))
        {
            return Failure(caseId, "evidence", text["AdminItemInUse"].Value, routeValues: new { evidenceId = id });
        }

        db.Evidence.Remove(entity);
        return await CommitAsync(caseId, expectedRevision, "evidence", "AdminItemDeleted", cancellationToken);
    }

    [HttpPost("EvidencePages/Save")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveEvidencePage([FromRoute] Guid caseId, EvidencePageInput input, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return FirstModelError(caseId, "evidence", new { evidenceId = input.EvidenceId });
        }

        if (!await db.Evidence.AnyAsync(x => x.CaseId == caseId && x.Id == input.EvidenceId, cancellationToken))
        {
            return Failure(caseId, "evidence", text["AdminInvalidReference"].Value);
        }

        EvidencePage entity;
        if (input.Id is Guid id)
        {
            var found = await db.EvidencePages.SingleOrDefaultAsync(x => x.CaseId == caseId && x.Id == id, cancellationToken);
            if (found is null) return NotFound();
            entity = found;
        }
        else
        {
            entity = new EvidencePage { CaseId = caseId, EvidenceId = input.EvidenceId };
            db.EvidencePages.Add(entity);
        }

        entity.Order = input.Order;
        entity.Role = input.Role;
        entity.MediaId = input.MediaId;
        entity.TranscriptionEn = CleanNullable(input.TranscriptionEn);
        entity.TranscriptionAr = CleanNullable(input.TranscriptionAr);
        entity.SupportedTools = input.ToFlags();

        return await CommitAsync(caseId, input.ExpectedRevision, "evidence", "AdminDraftSaved", cancellationToken,
            routeValues: new { evidenceId = entity.EvidenceId, pageId = entity.Id });
    }

    [HttpPost("EvidencePages/Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteEvidencePage([FromRoute] Guid caseId, Guid id, Guid evidenceId, int expectedRevision, CancellationToken cancellationToken)
    {
        var entity = await db.EvidencePages.SingleOrDefaultAsync(x => x.CaseId == caseId && x.Id == id, cancellationToken);
        if (entity is null) return NotFound();

        if (await db.EvidenceDetails.AnyAsync(x => x.CaseId == caseId && x.EvidencePageId == id, cancellationToken))
        {
            return Failure(caseId, "evidence", text["AdminItemInUse"].Value, routeValues: new { evidenceId, pageId = id });
        }

        db.EvidencePages.Remove(entity);
        return await CommitAsync(caseId, expectedRevision, "evidence", "AdminItemDeleted", cancellationToken,
            routeValues: new { evidenceId });
    }

    [HttpPost("EvidenceDetails/Save")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveEvidenceDetail([FromRoute] Guid caseId, EvidenceDetailInput input, CancellationToken cancellationToken)
    {
        input.Key = CleanKey(input.Key);
        if (!ModelState.IsValid)
        {
            return FirstModelError(caseId, "evidence", new { pageId = input.EvidencePageId });
        }

        var page = await db.EvidencePages.AsNoTracking()
            .SingleOrDefaultAsync(x => x.CaseId == caseId && x.Id == input.EvidencePageId, cancellationToken);
        if (page is null)
        {
            return Failure(caseId, "evidence", text["AdminInvalidReference"].Value);
        }

        if (!CaseAuthoringRules.IsNormalizedPoint(input.X, input.Y)
            || !CaseAuthoringRules.IsOptionalCropInBounds(input.CropX, input.CropY, input.CropWidth, input.CropHeight))
        {
            return Failure(caseId, "evidence", text["AdminInvalidCoordinates"].Value,
                routeValues: new { evidenceId = page.EvidenceId, pageId = page.Id });
        }

        if (!CaseAuthoringRules.IsSingleToolFlag(input.RequiredTool))
        {
            return Failure(caseId, "evidence", text["AdminConstraintViolation"].Value,
                routeValues: new { evidenceId = page.EvidenceId, pageId = page.Id });
        }

        EvidenceDetail entity;
        if (input.Id is Guid id)
        {
            var found = await db.EvidenceDetails.SingleOrDefaultAsync(x => x.CaseId == caseId && x.Id == id, cancellationToken);
            if (found is null) return NotFound();
            entity = found;
        }
        else
        {
            entity = new EvidenceDetail { CaseId = caseId, EvidenceId = page.EvidenceId, EvidencePageId = page.Id };
            db.EvidenceDetails.Add(entity);
        }

        entity.EvidenceId = page.EvidenceId;
        entity.EvidencePageId = page.Id;
        entity.Key = input.Key;
        entity.X = Math.Round(input.X, 4);
        entity.Y = Math.Round(input.Y, 4);
        entity.LabelEn = Clean(input.LabelEn);
        entity.LabelAr = Clean(input.LabelAr);
        entity.DescriptionEn = Clean(input.DescriptionEn);
        entity.DescriptionAr = Clean(input.DescriptionAr);
        entity.RequiredTool = input.RequiredTool;
        entity.ConditionGroupId = input.ConditionGroupId;
        entity.LinkedEvidenceId = input.LinkedEvidenceId;
        entity.DetailMediaId = input.DetailMediaId;
        entity.CropX = input.CropX.HasValue ? Math.Round(input.CropX.Value, 4) : null;
        entity.CropY = input.CropY.HasValue ? Math.Round(input.CropY.Value, 4) : null;
        entity.CropWidth = input.CropWidth.HasValue ? Math.Round(input.CropWidth.Value, 4) : null;
        entity.CropHeight = input.CropHeight.HasValue ? Math.Round(input.CropHeight.Value, 4) : null;

        return await CommitAsync(caseId, input.ExpectedRevision, "evidence", "AdminDraftSaved", cancellationToken,
            routeValues: new { evidenceId = page.EvidenceId, pageId = page.Id },
            ajaxPayload: new
            {
                entity.Id,
                entity.EvidenceId,
                entity.EvidencePageId,
                entity.Key,
                entity.X,
                entity.Y,
                entity.LabelEn,
                entity.LabelAr,
                entity.DescriptionEn,
                entity.DescriptionAr,
                requiredTool = (int)entity.RequiredTool,
                entity.ConditionGroupId,
                entity.LinkedEvidenceId,
                entity.DetailMediaId,
                entity.CropX,
                entity.CropY,
                entity.CropWidth,
                entity.CropHeight
            });
    }

    [HttpPost("EvidenceDetails/Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteEvidenceDetail([FromRoute] Guid caseId, Guid id, Guid evidenceId, Guid pageId, int expectedRevision, CancellationToken cancellationToken)
    {
        var entity = await db.EvidenceDetails.SingleOrDefaultAsync(x => x.CaseId == caseId && x.Id == id, cancellationToken);
        if (entity is null) return NotFound();

        if (await db.ContradictionRules.AnyAsync(x => x.CaseId == caseId && x.EvidenceDetailId == id, cancellationToken)
            || await db.CaseConditions.AnyAsync(x => x.CaseId == caseId && x.EvidenceDetailId == id, cancellationToken)
            || await db.CaseEffects.AnyAsync(x => x.CaseId == caseId && (x.SourceDetailId == id || x.EvidenceDetailId == id), cancellationToken))
        {
            return Failure(caseId, "evidence", text["AdminItemInUse"].Value, routeValues: new { evidenceId, pageId });
        }

        db.EvidenceDetails.Remove(entity);
        return await CommitAsync(caseId, expectedRevision, "evidence", "AdminItemDeleted", cancellationToken,
            routeValues: new { evidenceId, pageId },
            ajaxPayload: new { deletedId = id });
    }
}
