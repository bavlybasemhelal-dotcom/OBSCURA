const {
  getProgressStorageMode,
  isSafeCaseRoute,
  listAccountProgressByCase,
  loadCaseProgress,
  resetCaseProgress,
  saveCaseProgress
} = await import(document.querySelector("[data-ob-progress-module]").href);

const pathBase = document.body?.dataset.obPathBase ?? "";

function parseCsvIds(value) {
  if (!value) return [];
  return value.split(",").map(item => item.trim()).filter(Boolean);
}

function renderStorageWarning() {
  const mode = getProgressStorageMode();
  for (const banner of document.querySelectorAll("[data-ob-storage-warning]")) {
    banner.textContent = mode === "tab" ? banner.dataset.tabMessage : banner.dataset.memoryMessage;
    banner.hidden = mode === "local";
  }
}

function showProgressNotice(root, text) {
  const notice = root.querySelector("[data-ob-case-notice]");
  if (!notice || !text) return;
  notice.textContent = text;
  notice.hidden = false;
}

function showRecoveryNotice(root, result) {
  if (result.hadOutdatedRevision) {
    showProgressNotice(root, root.dataset.revisionWarning);
  } else if (result.recoveredCorrupt) {
    showProgressNotice(root, root.dataset.corruptWarning);
  }
}

function hydrateLibraryCards(cards, progressMap) {
  for (const card of cards) {
    const cover = card.querySelector("[data-ob-card-cover]");
    if (cover) {
      cover.addEventListener("error", () => { cover.hidden = true; }, { once: true });
      if (cover.complete && cover.naturalWidth === 0) cover.hidden = true;
    }

    const caseId = card.dataset.caseId;
    const slug = card.dataset.caseSlug;
    const revision = Number(card.dataset.caseRevision || 1);
    const saved = progressMap.get(caseId);
    if (!saved || saved.revision !== revision) continue;

    const badge = card.querySelector("[data-ob-card-progress-badge]");
    if (badge) {
      if (saved.deductionSolved) badge.textContent = badge.dataset.solvedLabel;
      badge.hidden = false;
    }

    const primaryLink = card.querySelector("[data-ob-card-primary-link]");
    if (primaryLink) {
      if (isSafeCaseRoute(saved.lastRoute, slug, pathBase)) primaryLink.href = saved.lastRoute;
      const label = primaryLink.querySelector("[data-ob-card-primary-label]");
      if (label) label.textContent = saved.deductionSolved ? label.dataset.revisitLabel : label.dataset.continueLabel;
    }
  }
}

function setupInvestigatorDesk(desk, progressMap) {
  const list = desk.querySelector("[data-ob-desk-cases]");
  const empty = desk.querySelector("[data-ob-desk-empty]");
  const startAction = desk.querySelector("[data-ob-desk-start]");
  const resumeAction = desk.querySelector("[data-ob-desk-resume]");
  const entries = [];

  for (const template of desk.querySelectorAll("[data-ob-desk-case]")) {
    const { caseId, caseSlug, caseRevision } = template.dataset;
    const saved = progressMap.get(caseId);
    if (!saved || saved.deductionSolved) continue;

    const outdated = saved.revision !== Number(caseRevision);
    const resumeUrl = !outdated && isSafeCaseRoute(saved.lastRoute, caseSlug, pathBase)
      ? saved.lastRoute
      : null;
    entries.push({ template, outdated, resumeUrl, updatedAt: Date.parse(saved.updatedAt) || 0 });
  }

  entries.sort((first, second) => second.updatedAt - first.updatedAt);
  for (const { template, outdated, resumeUrl } of entries) {
    const file = template.content.cloneNode(true);
    if (outdated) file.querySelector("[data-ob-desk-revision-warning]").hidden = false;
    if (resumeUrl) {
      const resumeLink = file.querySelector("[data-ob-desk-continue]");
      resumeLink.href = resumeUrl;
      resumeLink.hidden = false;
      file.querySelector("[data-ob-desk-open]").hidden = true;
    }

    const cover = file.querySelector("[data-ob-desk-cover]");
    if (cover) {
      cover.addEventListener("error", () => { cover.hidden = true; }, { once: true });
      cover.src = cover.dataset.obDeskCover;
      cover.hidden = false;
    }
    list.append(file);
  }

  if (entries.length === 0) return;
  list.hidden = false;
  empty.hidden = true;
  startAction.hidden = true;
  resumeAction.href = entries.find(entry => entry.resumeUrl)?.resumeUrl ?? "#desk-investigations";
  resumeAction.hidden = false;

  document.addEventListener("obscura:signing-out", () => {
    list.replaceChildren();
    list.hidden = true;
    empty.hidden = false;
    startAction.hidden = false;
    resumeAction.href = "#desk-investigations";
    resumeAction.hidden = true;
  }, { once: true });
}

function hydrateCaseNavigation() {
  const desk = document.querySelector("[data-ob-investigator-desk]");
  const cards = document.querySelectorAll("[data-ob-case-card]");
  if (!desk && cards.length === 0) return;

  const progressMap = listAccountProgressByCase();
  if (desk) setupInvestigatorDesk(desk, progressMap);
  hydrateLibraryCards(cards, progressMap);
}

function trackStoryPage() {
  const root = document.querySelector("[data-ob-story-tracker]");
  if (!root) return;

  const caseId = root.dataset.caseId;
  const slug = root.dataset.caseSlug;
  const revision = Number(root.dataset.caseRevision || 1);
  const chapter = Number(root.dataset.chapter || 1);
  const totalChapters = Number(root.dataset.totalChapters || 1);

  const result = loadCaseProgress(caseId, slug, revision);
  const { progress } = result;
  progress.storyChapter = Math.max(progress.storyChapter || 0, chapter);
  if (chapter >= totalChapters) {
    progress.storyCompleted = true;
  }
  progress.lastRoute = `${pathBase}/Cases/${slug}/Story/${chapter}`;
  saveCaseProgress(progress);
  showRecoveryNotice(root, result);
}

function trackBriefingPage() {
  const root = document.querySelector("[data-ob-briefing-tracker]");
  if (!root) return;

  const caseId = root.dataset.caseId;
  const slug = root.dataset.caseSlug;
  const revision = Number(root.dataset.caseRevision || 1);

  const result = loadCaseProgress(caseId, slug, revision);
  const { progress } = result;
  progress.briefingRead = true;
  progress.lastRoute = `${pathBase}/Cases/${slug}/Briefing`;
  saveCaseProgress(progress);
  showRecoveryNotice(root, result);
}

function setupInvestigationRoom() {
  const root = document.querySelector("[data-ob-room-root]");
  if (!root) return;

  const caseId = root.dataset.caseId;
  const slug = root.dataset.caseSlug;
  const revision = Number(root.dataset.caseRevision || 1);
  const starting = {
    startingEvidenceIds: parseCsvIds(root.dataset.startingEvidence)
  };
  const totals = {
    locations: Number(root.dataset.totalLocations || 0),
    evidence: Number(root.dataset.totalEvidence || 0),
    objectives: Number(root.dataset.totalObjectives || 0)
  };

  const storyStatusEl = root.querySelector("[data-ob-room-story-status]");
  const briefingStatusEl = root.querySelector("[data-ob-room-briefing-status]");
  const locCountEl = root.querySelector("[data-ob-room-locations-count]");
  const evCountEl = root.querySelector("[data-ob-room-evidence-count]");
  const objCountEl = root.querySelector("[data-ob-room-objectives-count]");

  function render(progress) {
    const doneLabel = root.dataset.statusDone || "Reviewed";
    const pendingLabel = root.dataset.statusPending || "Pending";
    if (storyStatusEl) storyStatusEl.textContent = progress.storyCompleted ? doneLabel : pendingLabel;
    if (briefingStatusEl) briefingStatusEl.textContent = progress.briefingRead ? doneLabel : pendingLabel;
    if (locCountEl) locCountEl.textContent = `${Math.min(progress.visitedLocationIds.length, totals.locations)} / ${totals.locations}`;
    if (evCountEl) evCountEl.textContent = `${Math.min(progress.discoveredEvidenceIds.length, totals.evidence)} / ${totals.evidence}`;
    if (objCountEl) objCountEl.textContent = `${Math.min(progress.completedObjectiveIds.length, totals.objectives)} / ${totals.objectives}`;
    for (const item of document.querySelectorAll("[data-ob-objective-id]")) {
      const done = progress.completedObjectiveIds.includes(item.dataset.obObjectiveId);
      item.classList.toggle("is-completed", done);
    }
  }

  const loaded = loadCaseProgress(caseId, slug, revision, starting);
  document.addEventListener("obscura:progress-changed", ({ detail }) => {
    if (detail.caseId === caseId && detail.revision === revision) render(detail.progress);
  });
  loaded.progress.lastRoute = `${pathBase}/Cases/${slug}/Room`;
  if (!saveCaseProgress(loaded.progress)) render(loaded.progress);

  showRecoveryNotice(root, loaded);

  const resetDialog = document.getElementById("ob-reset-progress-dialog");
  const confirmResetBtn = document.getElementById("ob-reset-progress-confirm");
  confirmResetBtn?.addEventListener("click", () => {
    resetCaseProgress(caseId, slug, revision, starting);
    showProgressNotice(root, root.dataset.resetDone);
    if (resetDialog && resetDialog.open) {
      resetDialog.close();
    }
  });
}

document.addEventListener("obscura:progress-changed", renderStorageWarning);

// Request authorization again if the browser restores a page from history.
window.addEventListener("pageshow", event => {
  if (event.persisted) window.location.reload();
});

hydrateCaseNavigation();
trackStoryPage();
trackBriefingPage();
setupInvestigationRoom();
renderStorageWarning();
