const STORAGE_PREFIX = "obscura.progress.v1:";
const MAX_PAYLOAD_CHARS = 65536;
const CASE_ID_PATTERN = /^[0-9a-f]{8}(?:-[0-9a-f]{4}){3}-[0-9a-f]{12}$/;
const ACCOUNT_KEY_PATTERN = /^[0-9a-f]{24}$/;
const memoryStore = new Map();
const localStore = { mode: "local", storage: getBrowserStore("localStorage") };
const tabStore = { mode: "tab", storage: getBrowserStore("sessionStorage") };
const browserStores = [localStore, tabStore];
let storageMode;

function getBrowserStore(name) {
  try {
    return window[name];
  } catch {
    return null;
  }
}

function getAccountPrefix() {
  const key = document.body?.dataset.obAccountKey ?? "";
  return ACCOUNT_KEY_PATTERN.test(key) ? STORAGE_PREFIX + key + ":" : "";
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
    // The document may have lost access to this storage.
  }
}

export function getProgressStorageMode() {
  if (!storageMode) {
    const probe = STORAGE_PREFIX + "__probe__";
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
      // Continue to the other store.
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
    // Storage access can fail even when the object exists.
  }
  return keys;
}

function listAllKeys() {
  return new Set([...memoryStore.keys(), ...browserStores.flatMap(({ storage }) => listKeys(storage))]);
}

function validRevision(revision) {
  return Number.isSafeInteger(revision) && revision > 0;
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

function uniqueIds(values) {
  if (!Array.isArray(values)) return [];
  return [...new Set(values.filter(value => typeof value === "string" && CASE_ID_PATTERN.test(value)))];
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
      ...raw,
      discoveredEvidenceIds: uniqueIds(raw.discoveredEvidenceIds),
      visitedLocationIds: uniqueIds(raw.visitedLocationIds),
      completedObjectiveIds: uniqueIds(raw.completedObjectiveIds)
    };
  } catch {
    return null;
  }
}

export function isSafeCaseRoute(route, slug, parentUrl = "") {
  if (typeof route !== "string" || !/^[a-z0-9]+(?:-[a-z0-9]+)*$/.test(slug)) return false;
  const prefix = parentUrl + "/Cases/" + slug + "/";
  if (!route.startsWith(prefix)) return false;
  return /^(?:Story\/[1-9]\d*|Briefing|Room)$/.test(route.slice(prefix.length));
}

export function loadCaseProgress(caseId, slug, revision, starting = {}) {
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

export function saveCaseProgress(progress) {
  const prefix = casePrefixFor(progress?.caseId);
  if (!prefix || !validRevision(progress.revision)) return false;

  // A page left open on an older revision must not replace a newer attempt.
  for (const key of listAllKeys()) {
    if (key.startsWith(prefix) && Number(key.slice(prefix.length)) > progress.revision) return false;
  }
  progress.updatedAt = new Date().toISOString();
  return writeRaw(prefix + progress.revision, JSON.stringify(progress));
}

export function resetCaseProgress(caseId, slug, revision, starting = {}) {
  const prefix = casePrefixFor(caseId);
  if (prefix && validRevision(revision)) {
    for (const key of listAllKeys()) {
      if (key.startsWith(prefix) && Number(key.slice(prefix.length)) <= revision) removeRaw(key);
    }
  }
  return createDefaultProgress(caseId, slug, revision, starting);
}

export function listAccountProgressByCase() {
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

export function clearInMemoryProgress() {
  memoryStore.clear();
}

document.addEventListener("obscura:signing-out", () => {
  clearInMemoryProgress();
  const prefix = getAccountPrefix();
  if (!prefix) return;

  const { storage } = tabStore;
  for (const key of listKeys(storage)) {
    if (key.startsWith(prefix)) removeFromStore(storage, key);
  }
});

window.addEventListener("pagehide", clearInMemoryProgress);
