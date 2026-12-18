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

function hydrateCaseCardsAndContinueList() {
  const cards = [...document.querySelectorAll("[data-ob-case-card]")];
  if (cards.length === 0) return;

  const progressMap = listAccountProgressByCase();
  const continueSection = document.querySelector("[data-ob-continue-section]");
  const continueList = document.querySelector("[data-ob-continue-list]");
  const activeCountEl = document.querySelector("[data-ob-active-case-count]");
  let activeCount = 0;

  if (continueList) {
    continueList.replaceChildren();
  }

  for (const card of cards) {
    const caseId = card.dataset.caseId;
    const slug = card.dataset.caseSlug;
    const revision = Number(card.dataset.caseRevision || 1);
    const title = card.dataset.caseTitle || slug;
    const saved = progressMap.get(caseId);
    if (!saved) continue;

    const isSameRevision = Number(saved.revision) === revision;
    const safeResume = isSameRevision && isSafeCaseRoute(saved.lastRoute, slug, pathBase);
    if (isSameRevision) {
      activeCount++;
      const badge = card.querySelector("[data-ob-card-progress-badge]");
      if (badge) badge.hidden = false;

      const primaryLink = card.querySelector("[data-ob-card-primary-link]");
      if (primaryLink) {
        const resumeUrl = safeResume
          ? saved.lastRoute
          : card.dataset.defaultUrl;
        primaryLink.setAttribute("href", resumeUrl);
        if (primaryLink.dataset.continueLabel) {
          primaryLink.textContent = primaryLink.dataset.continueLabel;
        }
      }
    }

    if (continueList && continueSection) {
      const row = document.createElement("article");
      row.className = "ob-continue-row";

      const info = document.createElement("div");
      const heading = document.createElement("h3");
      heading.textContent = title;
      info.appendChild(heading);

      if (!isSameRevision && continueSection.dataset.revisionWarning) {
        const warn = document.createElement("p");
        warn.className = "ob-warning";
        warn.textContent = continueSection.dataset.revisionWarning;
        info.appendChild(warn);
      }

      const link = document.createElement("a");
      link.className = "ob-button";
      link.setAttribute("href", safeResume ? saved.lastRoute : card.dataset.defaultUrl);
      link.textContent = safeResume ? continueSection.dataset.continueLabel : continueSection.dataset.openLabel;

      row.append(info, link);
      continueList.appendChild(row);
    }
  }

  if (activeCountEl) {
    activeCountEl.textContent = String(activeCount);
  }
  if (continueSection && continueList && continueList.childElementCount > 0) {
    continueSection.hidden = false;
  }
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

document.addEventListener("obscura:signing-out", () => {
  const continueSection = document.querySelector("[data-ob-continue-section]");
  if (continueSection) continueSection.hidden = true;
});

document.addEventListener("obscura:progress-changed", renderStorageWarning);

// Request authorization again if the browser restores a page from history.
window.addEventListener("pageshow", event => {
  if (event.persisted) window.location.reload();
});

hydrateCaseCardsAndContinueList();
trackStoryPage();
trackBriefingPage();
setupInvestigationRoom();
renderStorageWarning();
