import {
  clearInMemoryProgress,
  isSafeCaseRoute,
  isStorageAvailable,
  listAccountProgressByCase,
  loadCaseProgress,
  resetCaseProgress,
  saveCaseProgress
} from "./progress-store.js";

function parseCsvIds(value) {
  if (!value) return [];
  return value.split(",").map(item => item.trim()).filter(Boolean);
}

function showStorageWarningIfNeeded() {
  if (isStorageAvailable()) return;
  for (const banner of document.querySelectorAll("[data-ob-storage-warning]")) {
    banner.hidden = false;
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
    if (isSameRevision) {
      activeCount++;
      const badge = card.querySelector("[data-ob-card-progress-badge]");
      if (badge) badge.hidden = false;

      const primaryLink = card.querySelector("[data-ob-card-primary-link]");
      if (primaryLink) {
        const resumeUrl = isSafeCaseRoute(saved.lastRoute, slug)
          ? saved.lastRoute
          : card.dataset.roomUrl || card.dataset.defaultUrl;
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

      if (!isSameRevision && continueSection.dataset.revisionWarningTemplate) {
        const warn = document.createElement("p");
        warn.className = "ob-warning";
        warn.textContent = continueSection.dataset.revisionWarningTemplate.replace("{rev}", String(revision));
        info.appendChild(warn);
      }

      const link = document.createElement("a");
      link.className = "ob-button";
      const targetUrl = isSameRevision && isSafeCaseRoute(saved.lastRoute, slug)
        ? saved.lastRoute
        : card.dataset.defaultUrl;
      link.setAttribute("href", targetUrl);
      link.textContent = continueSection.dataset.continueLabel || "Continue";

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

  const { progress } = loadCaseProgress(caseId, slug, revision);
  progress.storyChapter = Math.max(progress.storyChapter || 0, chapter);
  if (chapter >= totalChapters) {
    progress.storyCompleted = true;
  }
  progress.lastRoute = `/Cases/${slug}/Story/${chapter}`;
  saveCaseProgress(progress);
}

function trackBriefingPage() {
  const root = document.querySelector("[data-ob-briefing-tracker]");
  if (!root) return;

  const caseId = root.dataset.caseId;
  const slug = root.dataset.caseSlug;
  const revision = Number(root.dataset.caseRevision || 1);

  const { progress } = loadCaseProgress(caseId, slug, revision);
  progress.briefingRead = true;
  progress.lastRoute = `/Cases/${slug}/Briefing`;
  saveCaseProgress(progress);
}

function setupInvestigationRoom() {
  const root = document.querySelector("[data-ob-room-root]");
  if (!root) return;

  const caseId = root.dataset.caseId;
  const slug = root.dataset.caseSlug;
  const revision = Number(root.dataset.caseRevision || 1);
  const starting = {
    startingLocationIds: parseCsvIds(root.dataset.startingLocations),
    startingEvidenceIds: parseCsvIds(root.dataset.startingEvidence)
  };
  const totals = {
    locations: Number(root.dataset.totalLocations || 0),
    evidence: Number(root.dataset.totalEvidence || 0),
    objectives: Number(root.dataset.totalObjectives || 0)
  };

  const noticeEl = root.querySelector("[data-ob-room-notice]");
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
    if (locCountEl) locCountEl.textContent = `${progress.visitedLocationIds.length} / ${totals.locations}`;
    if (evCountEl) evCountEl.textContent = `${progress.discoveredEvidenceIds.length} / ${totals.evidence}`;
    if (objCountEl) objCountEl.textContent = `${progress.completedObjectiveIds.length} / ${totals.objectives}`;
  }

  function showNotice(text) {
    if (!noticeEl || !text) return;
    noticeEl.textContent = text;
    noticeEl.hidden = false;
  }

  const loaded = loadCaseProgress(caseId, slug, revision, starting);
  loaded.progress.lastRoute = `/Cases/${slug}/Room`;
  saveCaseProgress(loaded.progress);
  render(loaded.progress);

  if (loaded.hadOutdatedRevision) {
    showNotice(root.dataset.revisionWarning);
  } else if (loaded.recoveredCorrupt) {
    showNotice(root.dataset.corruptWarning);
  }

  const resetDialog = document.getElementById("ob-reset-progress-dialog");
  const confirmResetBtn = document.getElementById("ob-reset-progress-confirm");
  confirmResetBtn?.addEventListener("click", () => {
    const fresh = resetCaseProgress(caseId, slug, revision, starting);
    fresh.lastRoute = `/Cases/${slug}/Room`;
    saveCaseProgress(fresh);
    render(fresh);
    showNotice(root.dataset.resetDone);
    if (resetDialog && resetDialog.open) {
      resetDialog.close();
    }
  });
}

document.addEventListener("obscura:signing-out", () => {
  clearInMemoryProgress();
  const continueSection = document.querySelector("[data-ob-continue-section]");
  if (continueSection) continueSection.hidden = true;
});

showStorageWarningIfNeeded();
hydrateCaseCardsAndContinueList();
trackStoryPage();
trackBriefingPage();
setupInvestigationRoom();
