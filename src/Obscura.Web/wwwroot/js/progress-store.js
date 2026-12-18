// Client progress is browser-only UX state (never security proof and never written to PostgreSQL).
const PROGRESS_PREFIX = "obscura.progress.v1:";
const PLAYTEST_PREFIX = "obscura.playtest.v1:";
const MAX_PAYLOAD_CHARS = 65536;
const CASE_ID_PATTERN = /^[0-9a-f]{8}(?:-[0-9a-f]{4}){3}-[0-9a-f]{12}$/;
const ACCOUNT_KEY_PATTERN = /^[0-9a-f]{24}$/;
const SLUG_PATTERN = /^[a-z0-9]+(?:-[a-z0-9]+)*$/;

function uniqueIds(values) {
  if (!Array.isArray(values)) return [];
  return [...new Set(values.filter(value => typeof value === "string" && CASE_ID_PATTERN.test(value)))];
}

function sanitizeBoard(rawBoard) {
  const positions = {};
  if (rawBoard?.positions && typeof rawBoard.positions === "object") {
    for (const [id, point] of Object.entries(rawBoard.positions)) {
      if (!CASE_ID_PATTERN.test(id)) continue;
      const x = Number(point?.x);
      const y = Number(point?.y);
      if (Number.isFinite(x) && Number.isFinite(y)) {
        positions[id] = { x: Math.round(x), y: Math.round(y) };
      }
    }
  }

  const links = [];
  if (Array.isArray(rawBoard?.links)) {
    for (const link of rawBoard.links.slice(0, 120)) {
      if (!link || typeof link !== "object") continue;
      if (!CASE_ID_PATTERN.test(link.fromId) || !CASE_ID_PATTERN.test(link.toId) || link.fromId === link.toId) continue;
      const note = typeof link.note === "string" ? link.note.slice(0, 200) : "";
      const id = typeof link.id === "string" && link.id.length > 0 && link.id.length <= 80
        ? link.id
        : `${link.fromId}:${link.toId}`;
      links.push({ id, fromId: link.fromId, toId: link.toId, note });
    }
  }

  return {
    positions,
    links,
    markedIds: uniqueIds(rawBoard?.markedIds)
  };
}

function validRevision(revision) {
  return Number.isSafeInteger(revision) && revision > 0;
}

export function createProgressStore(env = {}) {
  const getAccountKey = env.getAccountKey ?? (() => document.body?.dataset.obAccountKey ?? "");
  const isPlaytest = env.isPlaytest ?? (() => document.body?.dataset.obPlaytest === "true");
  const dispatch = env.dispatch ?? (detail => {
    if (typeof document !== "undefined" && typeof CustomEvent === "function") {
      document.dispatchEvent(new CustomEvent("obscura:progress-changed", { detail }));
    }
  });

  const memoryStore = new Map();
  const localStore = { mode: "local", storage: env.localStorage !== undefined ? env.localStorage : getBrowserStore("localStorage") };
  const tabStore = { mode: "tab", storage: env.sessionStorage !== undefined ? env.sessionStorage : getBrowserStore("sessionStorage") };
  const browserStores = [localStore, tabStore];
  let storageMode;

  function getBrowserStore(name) {
    try {
      return typeof window !== "undefined" ? window[name] : null;
    } catch {
      return null;
    }
  }

  function activePrefix() {
    return isPlaytest() ? PLAYTEST_PREFIX : PROGRESS_PREFIX;
  }

  function getAccountPrefix() {
    const key = getAccountKey();
    return ACCOUNT_KEY_PATTERN.test(key) ? activePrefix() + key + ":" : "";
  }

  function tryStore(storage, key, value) {
    if (!storage) return false;
    try {
      storage.setItem(key, value);
      return true;
    } catch {
      return false;
    }
  }

  function removeFromStore(storage, key) {
    try {
      storage?.removeItem(key);
    } catch {
      // Ignore storage access errors in restricted environments.
    }
  }

  function getProgressStorageMode() {
    if (!storageMode) {
      const probe = activePrefix() + "__probe__";
      storageMode = "memory";
      for (const { mode, storage } of browserStores) {
        if (tryStore(storage, probe, "1")) {
          removeFromStore(storage, probe);
          storageMode = mode;
          break;
        }
      }
    }
    return storageMode;
  }

  function readRaw(key) {
    const inMemory = memoryStore.get(key);
    if (inMemory !== undefined) return inMemory;
    for (const { storage } of [tabStore, localStore]) {
      try {
        const value = storage?.getItem(key);
        if (value !== null && value !== undefined) return value;
      } catch {
        // Continue to the next fallback store.
      }
    }
    return null;
  }

  function writeRaw(key, text) {
    if (text.length > MAX_PAYLOAD_CHARS) return false;
    for (const { mode, storage } of browserStores) {
      if (tryStore(storage, key, text)) {
        memoryStore.delete(key);
        if (mode === "local") removeFromStore(tabStore.storage, key);
        storageMode = mode;
        return true;
      }
    }
    memoryStore.set(key, text);
    storageMode = "memory";
    return true;
  }

  function removeRaw(key) {
    memoryStore.delete(key);
    for (const { storage } of browserStores) removeFromStore(storage, key);
  }

  function listKeys(storage) {
    const keys = [];
    try {
      for (let i = 0; i < (storage?.length ?? 0); i++) {
        const key = storage.key(i);
        if (key) keys.push(key);
      }
    } catch {
      // Ignore storage enumeration failure.
    }
    return keys;
  }

  function listAllKeys() {
    return new Set([...memoryStore.keys(), ...browserStores.flatMap(({ storage }) => listKeys(storage))]);
  }

  function casePrefixFor(caseId) {
    const accountPrefix = getAccountPrefix();
    return accountPrefix && CASE_ID_PATTERN.test(caseId) ? accountPrefix + caseId + ":" : "";
  }

  function createDefaultProgress(caseId, slug, revision, starting = {}) {
    return {
      version: 1,
      caseId,
      slug,
      revision,
      storyChapter: 0,
      storyCompleted: false,
      briefingRead: false,
      lastRoute: "",
      discoveredEvidenceIds: uniqueIds(starting.startingEvidenceIds),
      inspectedDetailIds: [],
      visitedLocationIds: [],
      unlockedLocationIds: [],
      unlockedDetailIds: [],
      answeredQuestionIds: [],
      comparedPairs: [],
      confirmedContradictionIds: [],
      solvedPuzzleIds: [],
      completedObjectiveIds: [],
      hintCount: 0,
      attempts: 0,
      board: { positions: {}, links: [], markedIds: [] },
      notes: [],
      theories: [],
      updatedAt: new Date().toISOString()
    };
  }

  function parseProgress(text, caseId, revision) {
    if (!text || text.length > MAX_PAYLOAD_CHARS) return null;
    try {
      const raw = JSON.parse(text);
      if (raw?.version !== 1 || raw.caseId !== caseId || raw.revision !== revision) return null;
      if (!Number.isSafeInteger(raw.storyChapter) || raw.storyChapter < 0
          || typeof raw.storyCompleted !== "boolean" || typeof raw.briefingRead !== "boolean"
          || typeof raw.lastRoute !== "string"
          || !Array.isArray(raw.discoveredEvidenceIds) || !Array.isArray(raw.visitedLocationIds)
          || !Array.isArray(raw.completedObjectiveIds)) return null;

      return {
        ...createDefaultProgress(caseId, typeof raw.slug === "string" ? raw.slug : "", revision),
        ...raw,
        discoveredEvidenceIds: uniqueIds(raw.discoveredEvidenceIds),
        inspectedDetailIds: uniqueIds(raw.inspectedDetailIds),
        visitedLocationIds: uniqueIds(raw.visitedLocationIds),
        unlockedLocationIds: uniqueIds(raw.unlockedLocationIds),
        unlockedDetailIds: uniqueIds(raw.unlockedDetailIds),
        answeredQuestionIds: uniqueIds(raw.answeredQuestionIds),
        confirmedContradictionIds: uniqueIds(raw.confirmedContradictionIds),
        solvedPuzzleIds: uniqueIds(raw.solvedPuzzleIds),
        completedObjectiveIds: uniqueIds(raw.completedObjectiveIds),
        comparedPairs: Array.isArray(raw.comparedPairs) ? raw.comparedPairs.filter(v => typeof v === "string").slice(0, 100) : [],
        board: sanitizeBoard(raw.board)
      };
    } catch {
      return null;
    }
  }

  function loadCaseProgress(caseId, slug, revision, starting = {}) {
    const defaults = createDefaultProgress(caseId, slug, revision, starting);
    const prefix = casePrefixFor(caseId);
    if (!prefix || !validRevision(revision)) {
      return { progress: defaults, hadOutdatedRevision: false, recoveredCorrupt: false };
    }

    const key = prefix + revision;
    let hadOutdatedRevision = false;
    for (const candidate of listAllKeys()) {
      if (!candidate.startsWith(prefix)) continue;
      const otherRevision = Number(candidate.slice(prefix.length));
      if (validRevision(otherRevision) && otherRevision < revision) {
        removeRaw(candidate);
        hadOutdatedRevision = true;
      }
    }

    const text = readRaw(key);
    if (text === null) return { progress: defaults, hadOutdatedRevision, recoveredCorrupt: false };
    const progress = parseProgress(text, caseId, revision);
    if (!progress) {
      removeRaw(key);
      return { progress: defaults, hadOutdatedRevision, recoveredCorrupt: true };
    }

    progress.slug = slug;
    progress.discoveredEvidenceIds = uniqueIds([...defaults.discoveredEvidenceIds, ...progress.discoveredEvidenceIds]);
    return { progress, hadOutdatedRevision, recoveredCorrupt: false };
  }

  function saveCaseProgress(progress) {
    const prefix = casePrefixFor(progress?.caseId);
    if (!prefix || !validRevision(progress.revision)) return false;

    for (const key of listAllKeys()) {
      if (key.startsWith(prefix) && Number(key.slice(prefix.length)) > progress.revision) return false;
    }
    progress.updatedAt = new Date().toISOString();
    const ok = writeRaw(prefix + progress.revision, JSON.stringify(progress));
    if (ok) dispatch({ caseId: progress.caseId, revision: progress.revision, progress });
    return ok;
  }

  function resetCaseProgress(caseId, slug, revision, starting = {}) {
    const prefix = casePrefixFor(caseId);
    if (prefix && validRevision(revision)) {
      for (const key of listAllKeys()) {
        if (key.startsWith(prefix) && Number(key.slice(prefix.length)) <= revision) removeRaw(key);
      }
    }
    const fresh = createDefaultProgress(caseId, slug, revision, starting);
    dispatch({ caseId, revision, progress: fresh, reset: true });
    return fresh;
  }

  function listAccountProgressByCase() {
    const prefix = getAccountPrefix();
    const progressByCase = new Map();
    if (!prefix) return progressByCase;

    for (const key of listAllKeys()) {
      if (!key.startsWith(prefix)) continue;
      const [caseId, revisionText, extra] = key.slice(prefix.length).split(":");
      const revision = Number(revisionText);
      if (extra !== undefined || !CASE_ID_PATTERN.test(caseId) || !validRevision(revision)) continue;
      if ((progressByCase.get(caseId)?.revision ?? 0) > revision) continue;
      const progress = parseProgress(readRaw(key), caseId, revision);
      if (progress) progressByCase.set(caseId, progress);
    }
    return progressByCase;
  }

  function clearInMemoryProgress() {
    memoryStore.clear();
  }

  function clearTabProgressForCurrentAccount() {
    const prefix = getAccountPrefix();
    if (!prefix) return;
    for (const key of listKeys(tabStore.storage)) {
      if (key.startsWith(prefix)) removeFromStore(tabStore.storage, key);
    }
  }

  return {
    getProgressStorageMode,
    loadCaseProgress,
    saveCaseProgress,
    resetCaseProgress,
    listAccountProgressByCase,
    clearInMemoryProgress,
    clearTabProgressForCurrentAccount
  };
}

export function isSafeCaseRoute(route, slug, parentUrl = "") {
  if (typeof route !== "string" || !SLUG_PATTERN.test(slug)) return false;
  const prefix = parentUrl + "/Cases/" + slug + "/";
  if (!route.startsWith(prefix)) return false;
  const tail = route.slice(prefix.length);
  return /^(?:Story\/[1-9]\d*|Briefing|Room|Map|Board|Scenes(?:\/[a-z0-9]+(?:-[a-z0-9]+)*)?|Evidence(?:\/[a-z0-9]+(?:-[a-z0-9]+)*)?)$/.test(tail);
}

const defaultStore = createProgressStore();

export const getProgressStorageMode = defaultStore.getProgressStorageMode;
export const loadCaseProgress = defaultStore.loadCaseProgress;
export const saveCaseProgress = defaultStore.saveCaseProgress;
export const resetCaseProgress = defaultStore.resetCaseProgress;
export const listAccountProgressByCase = defaultStore.listAccountProgressByCase;
export const clearInMemoryProgress = defaultStore.clearInMemoryProgress;

if (typeof document !== "undefined") {
  document.addEventListener("obscura:signing-out", () => {
    defaultStore.clearInMemoryProgress();
    defaultStore.clearTabProgressForCurrentAccount();
  });
}

if (typeof window !== "undefined") {
  window.addEventListener("pagehide", defaultStore.clearInMemoryProgress);
}
