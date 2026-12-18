// Constrained declarative condition and effect evaluator (no eval, no case hardcoding).
// ConditionKind enum: 0=DiscoveredEvidence, 1=InspectedDetail, 2=AnsweredQuestion, 3=SolvedPuzzle,
// 4=ConfirmedContradiction, 5=ExploredLocation, 6=CompletedObjective, 7=MadeComparison, 8=RecordedTheory, 9=CorrectDeduction.
// EffectTrigger enum: 0=SceneHotspot, 1=EvidenceDetail, 2=InterviewQuestion, 3=Puzzle, 4=Comparison, 5=Contradiction, 6=ConditionGroup.
// EffectTarget enum: 0=Evidence, 1=EvidenceDetail, 2=InterviewQuestion, 3=Location, 4=Objective.

export function isConditionSatisfied(condition, progress) {
  switch (condition.kind) {
    case 0: return Boolean(condition.evidenceId && progress.discoveredEvidenceIds.includes(condition.evidenceId));
    case 1: return Boolean(condition.evidenceDetailId && progress.inspectedDetailIds.includes(condition.evidenceDetailId));
    case 2: return Boolean(condition.interviewQuestionId && progress.answeredQuestionIds.includes(condition.interviewQuestionId));
    case 3: return Boolean(condition.puzzleId && progress.solvedPuzzleIds.includes(condition.puzzleId));
    case 4: return Boolean(condition.contradictionRuleId && progress.confirmedContradictionIds.includes(condition.contradictionRuleId));
    case 5: return Boolean(condition.locationId && progress.visitedLocationIds.includes(condition.locationId));
    case 6: return Boolean(condition.objectiveId && progress.completedObjectiveIds.includes(condition.objectiveId));
    case 7: return Boolean(condition.comparisonRuleId && progress.comparedPairs.includes(condition.comparisonRuleId));
    case 8: return (progress.theories?.length ?? 0) >= (condition.minimumCount || 1);
    case 9: return false;
    default: return false;
  }
}

export function isConditionGroupSatisfied(groupId, conditionGroups, progress) {
  if (!groupId) return true;
  const group = conditionGroups.find(g => g.id === groupId);
  if (!group || !Array.isArray(group.conditions) || group.conditions.length === 0) return false;
  return group.mode === 0
    ? group.conditions.every(c => isConditionSatisfied(c, progress))
    : group.conditions.some(c => isConditionSatisfied(c, progress));
}

function addUnique(list, value) {
  if (!value || list.includes(value)) return false;
  list.push(value);
  return true;
}

export function applyEffect(effect, progress) {
  switch (effect.target) {
    case 0: return addUnique(progress.discoveredEvidenceIds, effect.evidenceId);
    case 1: return addUnique(progress.unlockedDetailIds, effect.evidenceDetailId);
    case 3: return addUnique(progress.unlockedLocationIds, effect.locationId);
    case 4: return addUnique(progress.completedObjectiveIds, effect.objectiveId);
    default: return false;
  }
}

export function applyTriggeredEffects(triggerType, sourceId, effects, progress) {
  let unlockedAnything = false;
  for (const effect of effects || []) {
    if (effect.trigger !== triggerType) continue;
    const matches = (triggerType === 0 && effect.sceneHotspotId === sourceId)
      || (triggerType === 1 && effect.sourceDetailId === sourceId)
      || (triggerType === 6 && effect.conditionGroupId === sourceId);
    if (matches && applyEffect(effect, progress)) {
      unlockedAnything = true;
    }
  }
  return unlockedAnything;
}

export function recomputeDerivedUnlocks(progress, { conditionGroups = [], effects = [], evidence = [], objectives = [] } = {}) {
  let changed = true;
  let anyUnlock = false;
  // Each iteration can only add authored IDs, so cyclic rules cannot keep it running.
  while (changed) {
    changed = false;

    for (const ev of evidence) {
      if (ev.startsAvailable && !ev.conditionGroupId && addUnique(progress.discoveredEvidenceIds, ev.id)) {
        changed = true;
      } else if (ev.conditionGroupId && isConditionGroupSatisfied(ev.conditionGroupId, conditionGroups, progress)) {
        if (addUnique(progress.discoveredEvidenceIds, ev.id)) {
          changed = true;
          anyUnlock = true;
        }
      }
    }

    for (const group of conditionGroups) {
      if (isConditionGroupSatisfied(group.id, conditionGroups, progress)) {
        if (applyTriggeredEffects(6, group.id, effects, progress)) {
          changed = true;
          anyUnlock = true;
        }
      }
    }

    for (const obj of objectives) {
      if (obj.conditionGroupId && isConditionGroupSatisfied(obj.conditionGroupId, conditionGroups, progress)) {
        if (addUnique(progress.completedObjectiveIds, obj.id)) {
          changed = true;
          anyUnlock = true;
        }
      }
    }
  }

  return anyUnlock;
}

export function isLocationAccessible(location, conditionGroups, progress) {
  if (location.startsAccessible && !location.conditionGroupId) return true;
  if (progress.unlockedLocationIds?.includes(location.id)) return true;
  if (location.conditionGroupId && isConditionGroupSatisfied(location.conditionGroupId, conditionGroups, progress)) return true;
  return false;
}

export function isDetailVisible(detail, conditionGroups, progress) {
  if (!detail.conditionGroupId) return true;
  if (progress.unlockedDetailIds?.includes(detail.id)) return true;
  return isConditionGroupSatisfied(detail.conditionGroupId, conditionGroups, progress);
}
