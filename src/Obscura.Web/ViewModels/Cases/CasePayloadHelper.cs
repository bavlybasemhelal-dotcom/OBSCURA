using Obscura.Web.Services.Cases;

namespace Obscura.Web.ViewModels.Cases;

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
