const STORAGE_PREFIX = "obscura.progress.v1:";
const MAX_PAYLOAD_CHARS = 65536;
const memoryStore = new Map();

function getAccountKey() {
  return document.body?.dataset?.obAccountKey?.trim() || "";
}

function makeKey(accountKey, caseId, revision) {
  return `${STORAGE_PREFIX}${accountKey}:${caseId}:${revision}`;
}

function makeCasePrefix(accountKey, caseId) {
  return `${STORAGE_PREFIX}${accountKey}:${caseId}:`;
}

function makeAccountPrefix(accountKey) {
  return `${STORAGE_PREFIX}${accountKey}:`;
}

export function isStorageAvailable() {
  try {
    const probe = `${STORAGE_PREFIX}__probe__`;
    window.localStorage.setItem(probe, "1");
    window.localStorage.removeItem(probe);
    return true;
  } catch {
    return false;
  }
}

function readRaw(key) {
  if (isStorageAvailable()) {
    return window.localStorage.getItem(key);
  }
  return memoryStore.get(key) ?? null;
}

function writeRaw(key, value) {
  if (value.length > MAX_PAYLOAD_CHARS) {
    return false;
  }
  if (isStorageAvailable()) {
    try {
      window.localStorage.setItem(key, value);
      return true;
    } catch {
      memoryStore.set(key, value);
      return false;
    }
  }
  memoryStore.set(key, value);
  return true;
}

function removeRaw(key) {
  memoryStore.delete(key);
  if (isStorageAvailable()) {
    try {
      window.localStorage.removeItem(key);
    } catch {
      // Ignore storage removal errors in restricted environments.
    }
  }
}

function listAllKeys() {
  const keys = new Set(memoryStore.keys());
  if (isStorageAvailable()) {
    try {
      for (let i = 0; i < window.localStorage.length; i++) {
        const k = window.localStorage.key(i);
        if (k) keys.add(k);
      }
    } catch {
      // Ignore storage enumeration errors.
    }
  }
  return [...keys];
}

function createDefaultProgress(caseId, slug, revision, starting = {}) {
  return {
    version: 1,
    caseId,
    slug,
    revision: Number(revision) || 1,
    storyChapter: 0,
    storyCompleted: false,
    briefingRead: false,
    lastRoute: "",
    discoveredEvidenceIds: uniqueStrings(starting.startingEvidenceIds || []),
    inspectedDetailIds: [],
    visitedLocationIds: uniqueStrings(starting.startingLocationIds || []),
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

function uniqueStrings(list) {
  if (!Array.isArray(list)) return [];
  return [...new Set(list.filter(item => typeof item === "string" && item.trim().length > 0))];
}

function validateProgress(raw, expectedCaseId, expectedRevision) {
  if (!raw || typeof raw !== "object") return null;
  if (raw.version !== 1) return null;
  if (raw.caseId !== expectedCaseId || Number(raw.revision) !== Number(expectedRevision)) return null;
  if (!Array.isArray(raw.discoveredEvidenceIds) || !Array.isArray(raw.visitedLocationIds)) return null;
  if (!Array.isArray(raw.completedObjectiveIds) || typeof raw.storyCompleted !== "boolean") return null;
  return raw;
}

export function isSafeCaseRoute(route, slug) {
  if (typeof route !== "string" || !slug) return false;
  const expectedPrefix = `/Cases/${slug}/`;
  return route.startsWith(expectedPrefix) && !route.includes("..") && !route.includes("://");
}

export function loadCaseProgress(caseId, slug, revision, starting = {}) {
  const accountKey = getAccountKey();
  const storageAvailable = isStorageAvailable();
  const defaults = createDefaultProgress(caseId, slug, revision, starting);
  if (!accountKey || !caseId) {
    return { progress: defaults, storageAvailable, hadOutdatedRevision: false, recoveredCorrupt: false, existed: false };
  }

  const currentKey = makeKey(accountKey, caseId, revision);
  const casePrefix = makeCasePrefix(accountKey, caseId);
  let hadOutdatedRevision = false;

  for (const key of listAllKeys()) {
    if (key.startsWith(casePrefix) && key !== currentKey) {
      removeRaw(key);
      hadOutdatedRevision = true;
    }
  }

  const storedText = readRaw(currentKey);
  if (!storedText) {
    return { progress: defaults, storageAvailable, hadOutdatedRevision, recoveredCorrupt: false, existed: false };
  }

  try {
    const parsed = JSON.parse(storedText);
    const valid = validateProgress(parsed, caseId, revision);
    if (!valid) {
      removeRaw(currentKey);
      return { progress: defaults, storageAvailable, hadOutdatedRevision, recoveredCorrupt: true, existed: false };
    }

    valid.slug = slug;
    valid.visitedLocationIds = uniqueStrings([...(starting.startingLocationIds || []), ...valid.visitedLocationIds]);
    valid.discoveredEvidenceIds = uniqueStrings([...(starting.startingEvidenceIds || []), ...valid.discoveredEvidenceIds]);
    return { progress: valid, storageAvailable, hadOutdatedRevision, recoveredCorrupt: false, existed: true };
  } catch {
    removeRaw(currentKey);
    return { progress: defaults, storageAvailable, hadOutdatedRevision, recoveredCorrupt: true, existed: false };
  }
}

export function saveCaseProgress(progress) {
  const accountKey = getAccountKey();
  if (!accountKey || !progress?.caseId) return false;
  progress.updatedAt = new Date().toISOString();
  const key = makeKey(accountKey, progress.caseId, progress.revision);
  return writeRaw(key, JSON.stringify(progress));
}

export function resetCaseProgress(caseId, slug, revision, starting = {}) {
  const accountKey = getAccountKey();
  if (accountKey && caseId) {
    const casePrefix = makeCasePrefix(accountKey, caseId);
    for (const key of listAllKeys()) {
      if (key.startsWith(casePrefix)) {
        removeRaw(key);
      }
    }
  }
  const fresh = createDefaultProgress(caseId, slug, revision, starting);
  saveCaseProgress(fresh);
  return fresh;
}

export function listAccountProgressByCase() {
  const accountKey = getAccountKey();
  const map = new Map();
  if (!accountKey) return map;

  const prefix = makeAccountPrefix(accountKey);
  for (const key of listAllKeys()) {
    if (!key.startsWith(prefix)) continue;
    const rawText = readRaw(key);
    if (!rawText) continue;
    try {
      const parsed = JSON.parse(rawText);
      if (parsed && parsed.version === 1 && typeof parsed.caseId === "string") {
        map.set(parsed.caseId, parsed);
      }
    } catch {
      // Ignore corrupt entry during summary scan; room view recovers it cleanly.
    }
  }
  return map;
}

export function clearInMemoryProgress() {
  memoryStore.clear();
}

document.addEventListener("obscura:signing-out", clearInMemoryProgress);
