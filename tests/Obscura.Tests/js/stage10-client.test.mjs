import test from "node:test";
import assert from "node:assert/strict";
import { createProgressStore } from "../../../src/Obscura.Web/wwwroot/js/progress-store.js";
import { recomputeDerivedUnlocks } from "../../../src/Obscura.Web/wwwroot/js/rule-evaluator.js";

test("elapsed time survives a stale screen save and the deduction goal survives a retry until reset", () => {
  const store = createProgressStore({
    localStorage: null,
    sessionStorage: null,
    getAccountKey: () => "0123456789abcdef01234567",
    isPlaytest: () => false,
    dispatch: () => {}
  });
  const caseId = "10000000-0000-4000-8000-000000000001";
  const slug = "st10-test-verdict";
  const objectiveId = "10000000-0000-4000-8000-000000000002";
  const groupId = "10000000-0000-4000-8000-000000000003";
  const rules = {
    conditionGroups: [{ id: groupId, mode: 0, conditions: [{ kind: 9 }] }],
    objectives: [{ id: objectiveId, conditionGroupId: groupId }]
  };

  const currentScreen = store.loadCaseProgress(caseId, slug, 2).progress;
  assert.equal(recomputeDerivedUnlocks(currentScreen, rules), false);

  const checkpoint = store.loadCaseProgress(caseId, slug, 2).progress;
  checkpoint.elapsedSeconds = 12;
  store.saveCaseProgress(checkpoint);

  currentScreen.deductionSolved = true;
  assert.equal(recomputeDerivedUnlocks(currentScreen, rules), true);
  store.saveCaseProgress(currentScreen);

  const retried = store.loadCaseProgress(caseId, slug, 2).progress;
  retried.lastDeductionSummary = { solved: false, totalScore: 55 };
  store.saveCaseProgress(retried);
  const resumed = store.loadCaseProgress(caseId, slug, 2).progress;
  assert.equal(resumed.elapsedSeconds, 12);
  assert.equal(resumed.deductionSolved, true);
  assert.equal(resumed.lastDeductionSummary.solved, false);
  assert.deepEqual(resumed.completedObjectiveIds, [objectiveId]);

  store.resetCaseProgress(caseId, slug, 2);
  const reset = store.loadCaseProgress(caseId, slug, 2).progress;
  assert.equal(reset.elapsedSeconds, 0);
  assert.equal(reset.deductionSolved, false);
  assert.deepEqual(reset.completedObjectiveIds, []);
});
