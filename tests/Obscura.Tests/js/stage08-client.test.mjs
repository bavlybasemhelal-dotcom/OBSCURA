import test from "node:test";
import assert from "node:assert/strict";
import {
  clampTransform,
  computeCropBox,
  focusNormalizedPoint,
  normalizedToViewport,
  viewportToNormalized,
  zoomAboutPoint
} from "../../../src/Obscura.Web/wwwroot/js/stage-transform.js";
import { createProgressStore, isSafeCaseRoute } from "../../../src/Obscura.Web/wwwroot/js/progress-store.js";
import {
  applyTriggeredEffects,
  isLocationAccessible,
  recomputeDerivedUnlocks
} from "../../../src/Obscura.Web/wwwroot/js/rule-evaluator.js";

function createFakeStorage(failWrites = false) {
  const map = new Map();
  return {
    get length() { return map.size; },
    key(index) { return [...map.keys()][index] ?? null; },
    getItem(k) { return map.has(k) ? map.get(k) : null; },
    setItem(k, v) {
      if (failWrites) throw new Error("QuotaExceededError");
      map.set(k, String(v));
    },
    removeItem(k) { map.delete(k); }
  };
}

test("normalized coordinates round-trip through 0/90/180/270 rotation and resize", () => {
  for (const rotation of [0, 90, 180, 270]) {
    const state = { scale: 2, tx: 35, ty: -20, rotation };
    const view = normalizedToViewport(0.3, 0.75, 800, 600, 600, 400, state);
    const back = viewportToNormalized(view.x, view.y, 800, 600, 600, 400, state);
    assert.ok(Math.abs(back.x - 0.3) < 1e-6);
    assert.ok(Math.abs(back.y - 0.75) < 1e-6);

    const focused = focusNormalizedPoint(0.6, 0.4, 2.5, 800, 600, 800, 600, rotation);
    const center = normalizedToViewport(0.6, 0.4, 800, 600, 800, 600, focused);
    assert.ok(Math.abs(center.x - 400) < 1e-6);
    assert.ok(Math.abs(center.y - 300) < 1e-6);
  }

  const zoomed = zoomAboutPoint({ scale: 1, tx: 0, ty: 0, rotation: 0 }, 2, 600, 400, 800, 600, 800, 600);
  assert.equal(zoomed.scale, 2);
  const clamped = clampTransform({ scale: 1, tx: 500, ty: -500, rotation: 0 }, 800, 600, 800, 600);
  assert.equal(clamped.tx, 0);
  assert.equal(clamped.ty, 0);
});

test("computeCropBox uses authored crop or safe centered fallback", () => {
  const explicit = computeCropBox({ x: 0.5, y: 0.5, cropX: 0.1, cropY: 0.2, cropWidth: 0.3, cropHeight: 0.4 });
  assert.deepEqual(explicit, { x: 0.1, y: 0.2, width: 0.3, height: 0.4 });

  const small = computeCropBox({ cropX: 0.92, cropY: 0.85, cropWidth: 0.01, cropHeight: 0.025 });
  assert.deepEqual(small, { x: 0.92, y: 0.85, width: 0.01, height: 0.025 });

  const fallback = computeCropBox({ x: 0.95, y: 0.05 });
  assert.ok(fallback.x >= 0 && fallback.x + fallback.width <= 1.0001);
  assert.ok(fallback.y >= 0 && fallback.y + fallback.height <= 1.0001);
});

test("authored unlock chains finish even when dependencies are processed in reverse order", () => {
  const evidence = [{ id: "first", startsAvailable: true }];
  const conditionGroups = [];
  for (let index = 1; index <= 40; index++) {
    const id = "evidence-" + index;
    const groupId = "group-" + index;
    conditionGroups.push({
      id: groupId, mode: 0, conditions: [{ kind: 0, evidenceId: evidence.at(-1).id }]
    });
    evidence.push({ id, conditionGroupId: groupId });
  }
  const progress = { discoveredEvidenceIds: [] };
  recomputeDerivedUnlocks(progress, { conditionGroups, evidence: evidence.reverse() });
  assert.equal(progress.discoveredEvidenceIds.at(-1), "evidence-40");
});

test("progress store isolates accounts, recovers corrupt state, handles revision updates, reset, fallback, and playtest namespace", () => {
  const local = createFakeStorage();
  const session = createFakeStorage();
  const caseId = "11111111-2222-4333-8444-555555555555";
  const evId = "aaaaaaaa-bbbb-4ccc-8ddd-eeeeeeeeeeee";
  let currentAccount = "0123456789abcdef01234567";
  let playtest = false;

  const store = createProgressStore({
    localStorage: local,
    sessionStorage: session,
    getAccountKey: () => currentAccount,
    isPlaytest: () => playtest,
    dispatch: () => {}
  });

  // Save for Account A
  const loadedA = store.loadCaseProgress(caseId, "amber", 1);
  loadedA.progress.discoveredEvidenceIds.push(evId);
  assert.equal(store.saveCaseProgress(loadedA.progress), true);

  // Account B cannot read Account A's progress
  currentAccount = "fedcba9876543210fedcba98";
  const loadedB = store.loadCaseProgress(caseId, "amber", 1);
  assert.deepEqual(loadedB.progress.discoveredEvidenceIds, []);

  // Admin playtest uses separate namespace
  currentAccount = "0123456789abcdef01234567";
  playtest = true;
  const loadedPlaytest = store.loadCaseProgress(caseId, "amber", 1);
  assert.deepEqual(loadedPlaytest.progress.discoveredEvidenceIds, []);

  // Revision bump clears older revision and sets hadOutdatedRevision
  playtest = false;
  const rev2 = store.loadCaseProgress(caseId, "amber", 2);
  assert.equal(rev2.hadOutdatedRevision, true);
  assert.deepEqual(rev2.progress.discoveredEvidenceIds, []);

  // Corrupt JSON recovery
  local.setItem(`obscura.progress.v1:${currentAccount}:${caseId}:2`, "{not-valid-json");
  const recovered = store.loadCaseProgress(caseId, "amber", 2);
  assert.equal(recovered.recoveredCorrupt, true);

  // Reset clears entry
  recovered.progress.discoveredEvidenceIds.push(evId);
  store.saveCaseProgress(recovered.progress);
  const reset = store.resetCaseProgress(caseId, "amber", 2);
  assert.deepEqual(reset.discoveredEvidenceIds, []);

  // Storage-denied fallback uses memory mode cleanly
  const memStore = createProgressStore({
    localStorage: createFakeStorage(true),
    sessionStorage: createFakeStorage(true),
    getAccountKey: () => currentAccount,
    isPlaytest: () => false,
    dispatch: () => {}
  });
  assert.equal(memStore.getProgressStorageMode(), "memory");
  const m = memStore.loadCaseProgress(caseId, "amber", 2);
  m.progress.discoveredEvidenceIds.push(evId);
  assert.equal(memStore.saveCaseProgress(m.progress), true);
  assert.deepEqual(memStore.loadCaseProgress(caseId, "amber", 2).progress.discoveredEvidenceIds, [evId]);
});

test("safe case routes allow Stage 08 screens and reject external/traversal routes", () => {
  assert.equal(isSafeCaseRoute("/Cases/amber/Scenes/archive", "amber"), true);
  assert.equal(isSafeCaseRoute("/Cases/amber/Map", "amber"), true);
  assert.equal(isSafeCaseRoute("/Cases/amber/Evidence/ledger", "amber"), true);
  assert.equal(isSafeCaseRoute("/Cases/amber/Board", "amber"), true);
  assert.equal(isSafeCaseRoute("/Cases/other/Board", "amber"), false);
  assert.equal(isSafeCaseRoute("https://evil.invalid/Cases/amber/Board", "amber"), false);
});

test("declarative rule evaluator unlocks locked location via hotspot effect", () => {
  const locId = "10000000-0000-4000-8000-000000000001";
  const spotId = "20000000-0000-4000-8000-000000000001";
  const evId = "30000000-0000-4000-8000-000000000001";
  const progress = {
    discoveredEvidenceIds: [],
    inspectedDetailIds: [],
    visitedLocationIds: [],
    unlockedLocationIds: [],
    unlockedDetailIds: [],
    answeredQuestionIds: [],
    comparedPairs: [],
    confirmedContradictionIds: [],
    solvedPuzzleIds: [],
    completedObjectiveIds: [],
    theories: []
  };

  const lockedLoc = { id: locId, startsAccessible: false, conditionGroupId: null };
  assert.equal(isLocationAccessible(lockedLoc, [], progress), false);

  const effects = [
    { id: "e1", trigger: 0, sceneHotspotId: spotId, target: 3, locationId: locId },
    { id: "e2", trigger: 0, sceneHotspotId: spotId, target: 0, evidenceId: evId }
  ];
  assert.equal(applyTriggeredEffects(0, spotId, effects, progress), true);
  recomputeDerivedUnlocks(progress, { effects });
  assert.equal(isLocationAccessible(lockedLoc, [], progress), true);
  assert.deepEqual(progress.discoveredEvidenceIds, [evId]);
});
