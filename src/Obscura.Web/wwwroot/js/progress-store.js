// Client progress is browser-only UX state (never security proof and never written to PostgreSQL).
const PROGRESS_PREFIX = "obscura.progress.v1:";
const PLAYTEST_PREFIX = "obscura.playtest.v1:";
const ARCHIVIST_PREFIX = "obscura.archivist.v1:";
const MAX_PAYLOAD_CHARS = 65536;
export const MAX_NOTES = 100;
export const MAX_THEORIES = 40;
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
    markedIds: uniqueIds(rawBoard?.markedIds),
    layoutWidth: Number.isInteger(rawBoard?.layoutWidth) && rawBoard.layoutWidth >= 256 && rawBoard.layoutWidth <= 4096
      ? rawBoard.layoutWidth
      : null,
    seenIds: uniqueIds(Array.isArray(rawBoard?.seenIds) ? rawBoard.seenIds : Object.keys(positions))
  };
}

const NOTE_CATEGORIES = new Set(["observation", "question", "theory"]);

function safeText(value, maxLen) {
  return typeof value === "string" ? value.slice(0, maxLen) : "";
}

function sanitizeTranscript(rawList) {
  if (!Array.isArray(rawList)) return [];
  const seen = new Set();
  const out = [];
  for (const item of rawList.slice(0, 120)) {
    if (!item || typeof item !== "object") continue;
    if (!CASE_ID_PATTERN.test(item.questionId) || !CASE_ID_PATTERN.test(item.characterId)) continue;
    if (seen.has(item.questionId)) continue;
    seen.add(item.questionId);
    out.push({
      questionId: item.questionId,
      characterId: item.characterId,
      answerEn: safeText(item.answerEn, 1500),
      answerAr: safeText(item.answerAr, 1500)
    });
  }
  return out;
}

function sanitizeComparisonResults(rawList) {
  if (!Array.isArray(rawList)) return [];
  const seen = new Set();
  const out = [];
  for (const item of rawList.slice(0, 80)) {
    if (!item || typeof item !== "object" || !CASE_ID_PATTERN.test(item.ruleId)) continue;
    if (!CASE_ID_PATTERN.test(item.firstEvidenceId) || !CASE_ID_PATTERN.test(item.secondEvidenceId)) continue;
    if (seen.has(item.ruleId)) continue;
    seen.add(item.ruleId);
    out.push({
      ruleId: item.ruleId,
      firstEvidenceId: item.firstEvidenceId,
      secondEvidenceId: item.secondEvidenceId,
      resultEn: safeText(item.resultEn, 1200),
      resultAr: safeText(item.resultAr, 1200)
    });
  }
  return out;
}

function sanitizeContradictionResults(rawList) {
  if (!Array.isArray(rawList)) return [];
  const seen = new Set();
  const out = [];
  for (const item of rawList.slice(0, 80)) {
    if (!item || typeof item !== "object" || !CASE_ID_PATTERN.test(item.ruleId)) continue;
    if (!CASE_ID_PATTERN.test(item.questionId) || !CASE_ID_PATTERN.test(item.evidenceId)) continue;
    if (seen.has(item.ruleId)) continue;
    seen.add(item.ruleId);
    out.push({
      ruleId: item.ruleId,
      questionId: item.questionId,
      evidenceId: item.evidenceId,
      detailId: CASE_ID_PATTERN.test(item.detailId) ? item.detailId : null,
      explanationEn: safeText(item.explanationEn, 1200),
      explanationAr: safeText(item.explanationAr, 1200)
    });
  }
  return out;
}

function sanitizePuzzleFeedback(rawMap) {
  const out = {};
  if (!rawMap || typeof rawMap !== "object") return out;
  for (const [id, entry] of Object.entries(rawMap).slice(0, 60)) {
    if (!CASE_ID_PATTERN.test(id) || !entry || typeof entry !== "object") continue;
    out[id] = {
      feedbackEn: safeText(entry.feedbackEn, 1000),
      feedbackAr: safeText(entry.feedbackAr, 1000)
    };
  }
  return out;
}

function sanitizeRevealedHints(rawList) {
  if (!Array.isArray(rawList)) return [];
  const seen = new Set();
  const out = [];
  for (const item of rawList.slice(0, 60)) {
    if (!item || typeof item !== "object" || !CASE_ID_PATTERN.test(item.id)) continue;
    if (seen.has(item.id)) continue;
    seen.add(item.id);
    out.push({
      id: item.id,
      order: Number.isSafeInteger(item.order) && item.order >= 0 ? item.order : 0,
      cost: Number.isSafeInteger(item.cost) && item.cost >= 0 ? item.cost : 0,
      textEn: safeText(item.textEn, 1000),
      textAr: safeText(item.textAr, 1000)
    });
  }
  return out;
}

function sanitizeNotes(rawNotes) {
  if (!Array.isArray(rawNotes)) return [];
  const out = [];
  for (const note of rawNotes.slice(0, MAX_NOTES)) {
    if (!note || typeof note !== "object") continue;
    const id = safeText(note.id, 64);
    const category = NOTE_CATEGORIES.has(note.category) ? note.category : "observation";
    const title = safeText(note.title, 120).trim();
    const body = safeText(note.body, 1000).trim();
    if (!id || (!title && !body)) continue;
    out.push({ id, category, title, body, updatedAt: safeText(note.updatedAt, 40), evidenceIds: uniqueIds(note.evidenceIds) });
  }
  return out;
}

function sanitizeTheories(rawTheories) {
  if (!Array.isArray(rawTheories)) return [];
  const out = [];
  for (const t of rawTheories.slice(0, MAX_THEORIES)) {
    if (!t || typeof t !== "object") continue;
    const id = safeText(t.id, 64);
    const title = safeText(t.title, 120).trim();
    if (!id || !title) continue;
    out.push({
      id,
      title,
      characterId: CASE_ID_PATTERN.test(t.characterId) ? t.characterId : "",
      motiveOptionId: CASE_ID_PATTERN.test(t.motiveOptionId) ? t.motiveOptionId : "",
      supportingEvidenceIds: uniqueIds(t.supportingEvidenceIds),
      opposingEvidenceIds: uniqueIds(t.opposingEvidenceIds),
      supportingReasoning: safeText(t.supportingReasoning, 500),
      opposingReasoning: safeText(t.opposingReasoning, 500),
      updatedAt: safeText(t.updatedAt, 40)
    });
  }
  return out;
}

function sanitizeDeductionDraft(rawDraft) {
  if (!rawDraft || typeof rawDraft !== "object") return null;
  const characterId = CASE_ID_PATTERN.test(rawDraft.characterId) ? rawDraft.characterId : "";
  const motiveOptionId = CASE_ID_PATTERN.test(rawDraft.motiveOptionId) ? rawDraft.motiveOptionId : "";
  if (!characterId && !motiveOptionId) return null;
  return {
    theoryId: safeText(rawDraft.theoryId, 64),
    characterId,
    motiveOptionId,
    evidenceIds: uniqueIds(rawDraft.evidenceIds)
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

  function archivistAccountPrefix() {
    const account = getAccountKey();
    return !isPlaytest() && ACCOUNT_KEY_PATTERN.test(account) ? ARCHIVIST_PREFIX + account + ":" : "";
  }

  function archivistMomentKey(moment, caseId, revision) {
    const prefix = archivistAccountPrefix();
    if (!prefix) return "";
    if (moment === "desk") return prefix + "desk";
    if (!["file", "contradiction", "debrief"].includes(moment)
      || !CASE_ID_PATTERN.test(caseId) || !validRevision(revision)) return "";
    return prefix + caseId + ":" + revision + ":" + moment;
  }

  function hasSeenArchivistMoment(moment, caseId, revision) {
    const key = archivistMomentKey(moment, caseId, revision);
    return !key || readRaw(key) === "1";
  }

  function claimArchivistMoment(moment, caseId, revision) {
    const key = archivistMomentKey(moment, caseId, revision);
    return Boolean(key && readRaw(key) !== "1" && writeRaw(key, "1"));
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
      unlockedQuestionIds: [],
      answeredQuestionIds: [],
      interviewTranscript: [],
      comparedPairs: [],
      comparisonResults: [],
      confirmedContradictionIds: [],
      contradictionResults: [],
      solvedPuzzleIds: [],
      puzzleFeedback: {},
      completedObjectiveIds: [],
      revealedHintIds: [],
      revealedHints: [],
      hintCount: 0,
      hintCostTotal: 0,
      attempts: 0,
      elapsedSeconds: 0,
      deductionSolved: false,
      lastDeductionSummary: null,
      board: { positions: {}, links: [], markedIds: [], layoutWidth: null, seenIds: [] },
      notes: [],
      theories: [],
      selectedTheoryId: "",
      deductionDraft: null,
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
        unlockedQuestionIds: uniqueIds(raw.unlockedQuestionIds),
        answeredQuestionIds: uniqueIds(raw.answeredQuestionIds),
        interviewTranscript: sanitizeTranscript(raw.interviewTranscript),
        confirmedContradictionIds: uniqueIds(raw.confirmedContradictionIds),
        contradictionResults: sanitizeContradictionResults(raw.contradictionResults),
        solvedPuzzleIds: uniqueIds(raw.solvedPuzzleIds),
        puzzleFeedback: sanitizePuzzleFeedback(raw.puzzleFeedback),
        completedObjectiveIds: uniqueIds(raw.completedObjectiveIds),
        comparedPairs: Array.isArray(raw.comparedPairs) ? raw.comparedPairs.filter(v => typeof v === "string").slice(0, 100) : [],
        comparisonResults: sanitizeComparisonResults(raw.comparisonResults),
        revealedHintIds: uniqueIds(raw.revealedHintIds),
        revealedHints: sanitizeRevealedHints(raw.revealedHints),
        hintCount: Number.isSafeInteger(raw.hintCount) && raw.hintCount >= 0 ? raw.hintCount : 0,
        hintCostTotal: Number.isSafeInteger(raw.hintCostTotal) && raw.hintCostTotal >= 0 ? raw.hintCostTotal : 0,
        attempts: Number.isSafeInteger(raw.attempts) && raw.attempts >= 0 ? Math.min(raw.attempts, 1000) : 0,
        elapsedSeconds: Number.isSafeInteger(raw.elapsedSeconds) && raw.elapsedSeconds >= 0 ? Math.min(raw.elapsedSeconds, 864000) : 0,
        deductionSolved: raw.deductionSolved === true || raw.lastDeductionSummary?.solved === true,
        lastDeductionSummary: raw.lastDeductionSummary && typeof raw.lastDeductionSummary === "object"
          ? {
              solved: Boolean(raw.lastDeductionSummary.solved),
              totalScore: Number.isSafeInteger(raw.lastDeductionSummary.totalScore) ? Math.min(Math.max(raw.lastDeductionSummary.totalScore, 0), 100) : 0
            }
          : null,
        board: sanitizeBoard(raw.board),
        notes: sanitizeNotes(raw.notes),
        theories: sanitizeTheories(raw.theories),
        selectedTheoryId: safeText(raw.selectedTheoryId, 64),
        deductionDraft: sanitizeDeductionDraft(raw.deductionDraft)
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
    const key = prefix + progress.revision;
    const previous = parseProgress(readRaw(key), progress.caseId, progress.revision);
    // A page's cached gameplay state can predate the timer's last checkpoint.
    progress.elapsedSeconds = Math.min(864000, Math.max(progress.elapsedSeconds || 0, previous?.elapsedSeconds || 0));
    progress.deductionSolved = progress.deductionSolved === true || previous?.deductionSolved === true;
    progress.updatedAt = new Date().toISOString();
    const ok = writeRaw(key, JSON.stringify(progress));
    if (ok) dispatch({ caseId: progress.caseId, revision: progress.revision, progress });
    return ok;
  }

  function resetCaseProgress(caseId, slug, revision, starting = {}) {
    const prefix = casePrefixFor(caseId);
    if (prefix && validRevision(revision)) {
      const archivistPrefix = archivistAccountPrefix();
      const notesPrefix = archivistPrefix ? archivistPrefix + caseId + ":" : "";
      for (const key of listAllKeys()) {
        if (key.startsWith(prefix) && Number(key.slice(prefix.length)) <= revision) removeRaw(key);
        if (notesPrefix && key.startsWith(notesPrefix) && Number(key.slice(notesPrefix.length).split(":")[0]) <= revision) {
          removeRaw(key);
        }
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
    const archivistPrefix = archivistAccountPrefix();
    for (const key of listKeys(tabStore.storage)) {
      if (key.startsWith(prefix) || (archivistPrefix && key.startsWith(archivistPrefix))) removeFromStore(tabStore.storage, key);
    }
  }

  return {
    getProgressStorageMode,
    hasSeenArchivistMoment,
    claimArchivistMoment,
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
  return /^(?:Story\/[1-9]\d*|Briefing|Room|Map|Board|Suspects|Timeline|Compare|Contradictions|Puzzles|Notebook|Hints|Theories|Objectives|Deduction|Interrogation(?:\/[a-z0-9]+(?:-[a-z0-9]+)*)?|Scenes(?:\/[a-z0-9]+(?:-[a-z0-9]+)*)?|Evidence(?:\/[a-z0-9]+(?:-[a-z0-9]+)*)?)$/.test(tail);
}

const defaultStore = createProgressStore();

export const getProgressStorageMode = defaultStore.getProgressStorageMode;
export const hasSeenArchivistMoment = defaultStore.hasSeenArchivistMoment;
export const claimArchivistMoment = defaultStore.claimArchivistMoment;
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
