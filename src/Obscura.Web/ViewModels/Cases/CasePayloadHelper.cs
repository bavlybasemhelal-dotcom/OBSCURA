using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Routing;
using Obscura.Web.Services.Cases;

namespace Obscura.Web.ViewModels.Cases;

public sealed class CaseWorkspaceLinks(IUrlHelper url, ViewDataDictionary viewData, string slug)
{
    public Guid? PlaytestCaseId { get; } = viewData["PlaytestCaseId"] is Guid id ? id : null;
    public bool IsPlaytest => PlaytestCaseId.HasValue;
    public string ControllerName => IsPlaytest ? "AdminPlaytest" : "Cases";

    public string Action(string action, object? extra = null)
    {
        var values = new RouteValueDictionary(extra);
        if (PlaytestCaseId is Guid caseId)
        {
            values["caseId"] = caseId;
        }
        else
        {
            values["slug"] = slug;
        }

        return url.Action(action, ControllerName, values) ?? "#";
    }

    public string MediaPrefix() =>
        Action("Media", new { mediaId = Guid.Empty })[..^36];

    public string MediaUrl(Guid mediaId) =>
        Action("Media", new { mediaId });

    public string EndingMediaUrl(Guid mediaId, string ticket) =>
        Action("EndingMedia", new { mediaId, ticket });
}

public static class CasePayloadHelper
{
    public static object ProjectConditionGroups(IReadOnlyList<PublicConditionGroupDto> groups) =>
        groups.Select(g => new
        {
            id = g.Id,
            mode = (int)g.Mode,
            conditions = g.Conditions.Select(c => new
            {
                kind = (int)c.Kind,
                evidenceId = c.EvidenceId,
                evidenceDetailId = c.EvidenceDetailId,
                interviewQuestionId = c.InterviewQuestionId,
                puzzleId = c.PuzzleId,
                contradictionRuleId = c.ContradictionRuleId,
                locationId = c.LocationId,
                objectiveId = c.ObjectiveId,
                comparisonRuleId = c.ComparisonRuleId,
                minimumCount = c.MinimumCount
            })
        });

    public static object ProjectEffects(IReadOnlyList<PublicEffectDto> effects) =>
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

    public static object ProjectObjectives(IReadOnlyList<PublicRuleObjectiveDto> objectives) =>
        objectives.Select(o => new
        {
            id = o.Id,
            conditionGroupId = o.ConditionGroupId
        });
}
