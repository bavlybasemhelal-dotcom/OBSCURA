import test from "node:test";
import assert from "node:assert/strict";
import { createProgressStore, isSafeCaseRoute } from "../../../src/Obscura.Web/wwwroot/js/progress-store.js";
import {
  applyTriggeredEffects,
  evaluateObjectiveStatus,
  isConditionSatisfied,
  isQuestionUnlocked,
  isRelationshipVisible,
  recomputeDerivedUnlocks
} from "../../../src/Obscura.Web/wwwroot/js/rule-evaluator.js";

function makeMemoryStorage() {
  const map = new Map();
  return {
    get length() { return map.size; },
    key(i) { return [...map.keys()][i] ?? null; },
    getItem(k) { return map.has(k) ? map.get(k) : null; },
    setItem(k, v) { map.set(k, String(v)); },
    removeItem(k) { map.delete(k); }
  };
}

test("gated question unlocks after required evidence and unknown condition kinds are rejected", () => {
  const evId = "11111111-1111-4111-8111-111111111111";
  const qId = "22222222-2222-4222-8222-222222222222";
  const groupId = "33333333-3333-4333-8333-333333333333";

  const groups = [{ id: groupId, mode: 0, conditions: [{ kind: 0, evidenceId: evId }] }];
  const question = { id: qId, conditionGroupId: groupId };
  const progress = { discoveredEvidenceIds: [], unlockedQuestionIds: [] };

  assert.equal(isQuestionUnlocked(question, groups, progress), false);
  assert.equal(isConditionSatisfied({ kind: 77, evidenceId: evId }, progress), false);

  progress.discoveredEvidenceIds.push(evId);
  assert.equal(isQuestionUnlocked(question, groups, progress), true);
});

test("Stage 09 triggers and idempotent derived unlocks update relationships and objectives", () => {
  const puzzleId = "44444444-4444-4444-8444-444444444444";
  const qUnlocked = "55555555-5555-4555-8555-555555555555";
  const contraId = "66666666-6666-4666-8666-666666666666";
  const objTheories = "77777777-7777-4777-8777-777777777777";
  const grpContra = "88888888-8888-4888-8888-888888888888";
  const grpTheories = "99999999-9999-4999-8999-999999999999";

  const groups = [
    { id: grpContra, mode: 0, conditions: [{ kind: 4, contradictionRuleId: contraId }] },
    { id: grpTheories, mode: 0, conditions: [{ kind: 8, minimumCount: 2 }] }
  ];
  const effects = [
    { id: "e1", trigger: 3, puzzleId, target: 2, interviewQuestionId: qUnlocked }
  ];
  const objectives = [{ id: objTheories, conditionGroupId: grpTheories }];
  const rel = { id: "r1", conditionGroupId: grpContra };

  const progress = {
    discoveredEvidenceIds: [],
    unlockedQuestionIds: [],
    confirmedContradictionIds: [],
    completedObjectiveIds: [],
    theories: [{ id: "t1", title: "First" }]
  };

  // Puzzle trigger unlocks question once (idempotent on second call).
  assert.equal(applyTriggeredEffects(3, puzzleId, effects, progress), true);
  assert.equal(applyTriggeredEffects(3, puzzleId, effects, progress), false);
  assert.deepEqual(progress.unlockedQuestionIds, [qUnlocked]);

  // Relationship locked until contradiction confirmed.
  assert.equal(isRelationshipVisible(rel, groups, progress), false);
  progress.confirmedContradictionIds.push(contraId);
  assert.equal(isRelationshipVisible(rel, groups, progress), true);

  // Theory objective completes only at >= 2 hypotheses.
  assert.equal(evaluateObjectiveStatus(objectives[0], groups, progress).completed, false);
  progress.theories.push({ id: "t2", title: "Second" });
  assert.equal(recomputeDerivedUnlocks(progress, { conditionGroups: groups, effects, objectives }), true);
  assert.equal(evaluateObjectiveStatus(objectives[0], groups, progress).completed, true);
});

test("Stage 09 progress persists notebook, theories, hints, and isolates accounts", () => {
  const local = makeMemoryStorage();
  const caseId = "aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa";
  let account = "0123456789abcdef01234567";
  const store = createProgressStore({
    localStorage: local,
    sessionStorage: null,
    getAccountKey: () => account,
    isPlaytest: () => false,
    dispatch: () => {}
  });

  const loaded = store.loadCaseProgress(caseId, "st09-test-ledger", 2);
  loaded.progress.notes.push({ id: "n1", category: "observation", title: "Time", body: "20:15", updatedAt: "2026-01-01" });
  loaded.progress.theories.push({
    id: "t1",
    title: "Hypothesis A",
    characterId: "bbbbbbbb-bbbb-4bbb-8bbb-bbbbbbbbbbbb",
    motiveOptionId: "cccccccc-cccc-4ccc-8ccc-cccccccccccc",
    supportingEvidenceIds: [],
    opposingEvidenceIds: [],
    supportingReasoning: "Log",
    opposingReasoning: "",
    updatedAt: "2026-01-01"
  });
  loaded.progress.hintCount = 1;
  loaded.progress.hintCostTotal = 5;
  assert.equal(store.saveCaseProgress(loaded.progress), true);

  // Reload same account restores notes, theories, and hint counters.
  const resumed = store.loadCaseProgress(caseId, "st09-test-ledger", 2).progress;
  assert.equal(resumed.notes.length, 1);
  assert.equal(resumed.theories.length, 1);
  assert.equal(resumed.hintCostTotal, 5);

  // Different account gets clean isolated state.
  account = "fedcba9876543210fedcba98";
  const other = store.loadCaseProgress(caseId, "st09-test-ledger", 2).progress;
  assert.equal(other.notes.length, 0);
  assert.equal(other.theories.length, 0);

  // Stage 09 routes accepted by isSafeCaseRoute.
  for (const route of ["Suspects", "Interrogation", "Interrogation/archivist", "Timeline", "Compare", "Contradictions", "Puzzles", "Notebook", "Hints", "Theories", "Objectives"]) {
    assert.equal(isSafeCaseRoute(`/Cases/st09-test-ledger/${route}`, "st09-test-ledger"), true);
  }
  assert.equal(isSafeCaseRoute("/Cases/st09-test-ledger/../../Admin", "st09-test-ledger"), false);
});
