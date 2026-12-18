using Obscura.Web.Models.Cases;
using Obscura.Web.Models.Cases.Private;

namespace Obscura.Web.Services.Cases;

public sealed record ReachabilitySummary(
    int ReachableLocations,
    int TotalLocations,
    int ReachableEvidence,
    int TotalEvidence,
    int ReachableDetails,
    int TotalDetails,
    int ReachableQuestions,
    int TotalQuestions,
    int ReachablePuzzles,
    int TotalPuzzles,
    int ReachableObjectives,
    int TotalObjectives,
    IReadOnlyList<string> Issues);

public static class CaseReachabilityValidator
{
    public static ReachabilitySummary Analyze(
        IReadOnlyCollection<Location> locations,
        IReadOnlyCollection<SceneHotspot> hotspots,
        IReadOnlyCollection<Evidence> evidence,
        IReadOnlyCollection<EvidenceDetail> details,
        IReadOnlyCollection<InterviewQuestion> questions,
        IReadOnlyCollection<Puzzle> puzzles,
        IReadOnlyCollection<ComparisonRule> comparisons,
        IReadOnlyCollection<ContradictionRule> contradictions,
        IReadOnlyCollection<ConditionGroup> conditionGroups,
        IReadOnlyCollection<CaseCondition> conditions,
        IReadOnlyCollection<CaseEffect> effects,
        IReadOnlyCollection<Objective> objectives,
        IReadOnlyCollection<SolutionEvidence> solutionEvidence,
        IEnumerable<Guid>? additionalGateIds = null)
    {
        var conditionsByGroup = conditions.ToLookup(c => c.ConditionGroupId);
        var hotspotsByLocation = hotspots.ToLookup(h => h.LocationId);
        var detailsByEvidence = details.ToLookup(d => d.EvidenceId);

        var accessibleLocations = new HashSet<Guid>(
            locations.Where(l => l.StartsAccessible && l.ConditionGroupId is null).Select(l => l.Id));
        var discoveredEvidence = new HashSet<Guid>(
            evidence.Where(e => e.StartsAvailable && e.ConditionGroupId is null).Select(e => e.Id));
        var unlockedDetails = new HashSet<Guid>();
        var inspectedDetails = new HashSet<Guid>();
        var unlockedQuestions = new HashSet<Guid>(
            questions.Where(q => q.ConditionGroupId is null).Select(q => q.Id));
        var answeredQuestions = new HashSet<Guid>();
        var unlockedPuzzles = new HashSet<Guid>(
            puzzles.Where(p => p.ConditionGroupId is null).Select(p => p.Id));
        var solvedPuzzles = new HashSet<Guid>();
        var madeComparisons = new HashSet<Guid>();
        var confirmedContradictions = new HashSet<Guid>();
        var completedObjectives = new HashSet<Guid>();
        var satisfiedGroups = new HashSet<Guid>();
        var firedEffects = new HashSet<Guid>();
        var deductionSolved = false;

        bool IsGroupSatisfied(Guid? groupId) =>
            groupId is not Guid id || satisfiedGroups.Contains(id);

        bool IsConditionSatisfied(CaseCondition condition) => condition.Kind switch
        {
            ConditionKind.DiscoveredEvidence => condition.EvidenceId is Guid eid && discoveredEvidence.Contains(eid),
            ConditionKind.InspectedDetail => condition.EvidenceDetailId is Guid did && inspectedDetails.Contains(did),
            ConditionKind.AnsweredQuestion => condition.InterviewQuestionId is Guid qid && answeredQuestions.Contains(qid),
            ConditionKind.SolvedPuzzle => condition.PuzzleId is Guid pid && solvedPuzzles.Contains(pid),
            ConditionKind.ConfirmedContradiction => condition.ContradictionRuleId is Guid cid && confirmedContradictions.Contains(cid),
            ConditionKind.ExploredLocation => condition.LocationId is Guid lid && accessibleLocations.Contains(lid),
            ConditionKind.CompletedObjective => condition.ObjectiveId is Guid oid && completedObjectives.Contains(oid),
            ConditionKind.MadeComparison => condition.ComparisonRuleId is Guid rid && madeComparisons.Contains(rid),
            ConditionKind.RecordedTheory => true,
            ConditionKind.CorrectDeduction => deductionSolved,
            _ => false
        };

        void ApplyEffect(CaseEffect effect)
        {
            if (!firedEffects.Add(effect.Id))
            {
                return;
            }

            switch (effect.Target)
            {
                case EffectTarget.Evidence when effect.EvidenceId is Guid eid:
                    discoveredEvidence.Add(eid);
                    break;
                case EffectTarget.EvidenceDetail when effect.EvidenceDetailId is Guid did:
                    unlockedDetails.Add(did);
                    break;
                case EffectTarget.InterviewQuestion when effect.InterviewQuestionId is Guid qid:
                    unlockedQuestions.Add(qid);
                    break;
                case EffectTarget.Location when effect.LocationId is Guid lid:
                    accessibleLocations.Add(lid);
                    break;
                case EffectTarget.Objective when effect.ObjectiveId is Guid oid:
                    completedObjectives.Add(oid);
                    break;
            }
        }

        void FireEffectsForTrigger(EffectTrigger trigger, Guid sourceId)
        {
            foreach (var effect in effects)
            {
                if (effect.Trigger != trigger)
                {
                    continue;
                }

                var matches = trigger switch
                {
                    EffectTrigger.SceneHotspot => effect.SceneHotspotId == sourceId,
                    EffectTrigger.EvidenceDetail => effect.SourceDetailId == sourceId,
                    EffectTrigger.InterviewQuestion => effect.SourceQuestionId == sourceId,
                    EffectTrigger.Puzzle => effect.PuzzleId == sourceId,
                    EffectTrigger.Comparison => effect.ComparisonRuleId == sourceId,
                    EffectTrigger.Contradiction => effect.ContradictionRuleId == sourceId,
                    EffectTrigger.ConditionGroup => effect.ConditionGroupId == sourceId,
                    _ => false
                };

                if (matches)
                {
                    ApplyEffect(effect);
                }
            }
        }

        void DiscoverReachableContent()
        {
            var changed = true;
            while (changed)
            {
                changed = false;

                foreach (var group in conditionGroups)
                {
                    if (satisfiedGroups.Contains(group.Id))
                    {
                        continue;
                    }

                    var rows = conditionsByGroup[group.Id].ToArray();
                    if (rows.Length == 0)
                    {
                        continue;
                    }

                    var ok = group.Mode == ConditionMode.All
                        ? rows.All(IsConditionSatisfied)
                        : rows.Any(IsConditionSatisfied);

                    if (ok)
                    {
                        satisfiedGroups.Add(group.Id);
                        FireEffectsForTrigger(EffectTrigger.ConditionGroup, group.Id);
                        changed = true;
                    }
                }

                foreach (var location in locations)
                {
                    if (!accessibleLocations.Contains(location.Id) && location.ConditionGroupId is Guid gid && satisfiedGroups.Contains(gid))
                    {
                        accessibleLocations.Add(location.Id);
                        changed = true;
                    }

                    if (!accessibleLocations.Contains(location.Id))
                    {
                        continue;
                    }

                    foreach (var spot in hotspotsByLocation[location.Id])
                    {
                        if (!IsGroupSatisfied(spot.ConditionGroupId))
                        {
                            continue;
                        }

                        if (spot.EvidenceId is Guid eid && discoveredEvidence.Add(eid))
                        {
                            changed = true;
                        }

                        var beforeEffects = firedEffects.Count;
                        FireEffectsForTrigger(EffectTrigger.SceneHotspot, spot.Id);
                        if (firedEffects.Count != beforeEffects)
                        {
                            changed = true;
                        }
                    }
                }

                foreach (var item in evidence)
                {
                    if (!discoveredEvidence.Contains(item.Id) && item.ConditionGroupId is Guid gid && satisfiedGroups.Contains(gid))
                    {
                        discoveredEvidence.Add(item.Id);
                        changed = true;
                    }

                    if (!discoveredEvidence.Contains(item.Id))
                    {
                        continue;
                    }

                    foreach (var detail in detailsByEvidence[item.Id])
                    {
                        if (detail.ConditionGroupId is null || satisfiedGroups.Contains(detail.ConditionGroupId.Value) || unlockedDetails.Contains(detail.Id))
                        {
                            if (inspectedDetails.Add(detail.Id))
                            {
                                changed = true;
                            }

                            if (detail.LinkedEvidenceId is Guid linkedId && discoveredEvidence.Add(linkedId))
                            {
                                changed = true;
                            }

                            var beforeEffects = firedEffects.Count;
                            FireEffectsForTrigger(EffectTrigger.EvidenceDetail, detail.Id);
                            if (firedEffects.Count != beforeEffects)
                            {
                                changed = true;
                            }
                        }
                    }
                }

                foreach (var question in questions)
                {
                    if (!unlockedQuestions.Contains(question.Id) && question.ConditionGroupId is Guid gid && satisfiedGroups.Contains(gid))
                    {
                        unlockedQuestions.Add(question.Id);
                        changed = true;
                    }

                    if (unlockedQuestions.Contains(question.Id) && answeredQuestions.Add(question.Id))
                    {
                        FireEffectsForTrigger(EffectTrigger.InterviewQuestion, question.Id);
                        changed = true;
                    }
                }

                foreach (var puzzle in puzzles)
                {
                    if (!unlockedPuzzles.Contains(puzzle.Id) && puzzle.ConditionGroupId is Guid gid && satisfiedGroups.Contains(gid))
                    {
                        unlockedPuzzles.Add(puzzle.Id);
                        changed = true;
                    }

                    if (unlockedPuzzles.Contains(puzzle.Id) && solvedPuzzles.Add(puzzle.Id))
                    {
                        FireEffectsForTrigger(EffectTrigger.Puzzle, puzzle.Id);
                        changed = true;
                    }
                }

                foreach (var comparison in comparisons)
                {
                    if (discoveredEvidence.Contains(comparison.FirstEvidenceId)
                        && discoveredEvidence.Contains(comparison.SecondEvidenceId)
                        && IsGroupSatisfied(comparison.ConditionGroupId)
                        && madeComparisons.Add(comparison.Id))
                    {
                        FireEffectsForTrigger(EffectTrigger.Comparison, comparison.Id);
                        changed = true;
                    }
                }

                foreach (var contradiction in contradictions)
                {
                    var hasDetail = contradiction.EvidenceDetailId is not Guid did || inspectedDetails.Contains(did);
                    if (answeredQuestions.Contains(contradiction.InterviewQuestionId)
                        && discoveredEvidence.Contains(contradiction.EvidenceId)
                        && hasDetail
                        && confirmedContradictions.Add(contradiction.Id))
                    {
                        FireEffectsForTrigger(EffectTrigger.Contradiction, contradiction.Id);
                        changed = true;
                    }
                }

                foreach (var objective in objectives)
                {
                    if (!completedObjectives.Contains(objective.Id)
                        && objective.ConditionGroupId is Guid gid
                        && satisfiedGroups.Contains(gid))
                    {
                        completedObjectives.Add(objective.Id);
                        changed = true;
                    }
                }
            }
        }

        DiscoverReachableContent();

        var issues = new List<string>();

        if (solutionEvidence.Any(se => se.IsRequired && !discoveredEvidence.Contains(se.EvidenceId)))
        {
            issues.Add("Reachability.RequiredEvidence");
        }

        if (objectives.Any(obj => obj.IsRequired && !completedObjectives.Contains(obj.Id)))
        {
            issues.Add("Reachability.RequiredObjective");
        }

        // Required proof and objectives must be achievable before the official solution.
        if (issues.Count == 0)
        {
            deductionSolved = true;
            DiscoverReachableContent();
        }

        // Any condition group actively gating an item/objective/effect that can never become satisfied indicates an impossible/circular chain.
        var usedGroupIds = new HashSet<Guid>(additionalGateIds ?? []);
        foreach (var id in locations.Where(x => x.ConditionGroupId.HasValue).Select(x => x.ConditionGroupId!.Value)) usedGroupIds.Add(id);
        foreach (var id in hotspots.Where(x => x.ConditionGroupId.HasValue).Select(x => x.ConditionGroupId!.Value)) usedGroupIds.Add(id);
        foreach (var id in evidence.Where(x => x.ConditionGroupId.HasValue).Select(x => x.ConditionGroupId!.Value)) usedGroupIds.Add(id);
        foreach (var id in details.Where(x => x.ConditionGroupId.HasValue).Select(x => x.ConditionGroupId!.Value)) usedGroupIds.Add(id);
        foreach (var id in questions.Where(x => x.ConditionGroupId.HasValue).Select(x => x.ConditionGroupId!.Value)) usedGroupIds.Add(id);
        foreach (var id in puzzles.Where(x => x.ConditionGroupId.HasValue).Select(x => x.ConditionGroupId!.Value)) usedGroupIds.Add(id);
        foreach (var id in comparisons.Where(x => x.ConditionGroupId.HasValue).Select(x => x.ConditionGroupId!.Value)) usedGroupIds.Add(id);
        foreach (var id in objectives.Where(x => x.ConditionGroupId.HasValue).Select(x => x.ConditionGroupId!.Value)) usedGroupIds.Add(id);
        foreach (var id in effects.Where(x => x.Trigger == EffectTrigger.ConditionGroup && x.ConditionGroupId.HasValue).Select(x => x.ConditionGroupId!.Value)) usedGroupIds.Add(id);

        if (usedGroupIds.Any(gid => !satisfiedGroups.Contains(gid)))
        {
            issues.Add("Reachability.UnreachableGate");
        }

        return new ReachabilitySummary(
            accessibleLocations.Count,
            locations.Count,
            discoveredEvidence.Count,
            evidence.Count,
            inspectedDetails.Count,
            details.Count,
            unlockedQuestions.Count,
            questions.Count,
            unlockedPuzzles.Count,
            puzzles.Count,
            completedObjectives.Count,
            objectives.Count,
            issues);
    }
}
