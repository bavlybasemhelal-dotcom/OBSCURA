import { updateProgressMeter } from "./motion.js";

const {
  getProgressStorageMode,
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

function notifyFileOpened(caseId, revision) {
  document.dispatchEvent(new CustomEvent("obscura:archivist-moment", { detail: { moment: "file", caseId, revision } }));
}

function setupStoryImage(root) {
  const image = root.querySelector("[data-ob-story-image]");
  if (!image) return;

  const warning = root.querySelector("[data-ob-story-image-warning]");
  const fullImage = root.querySelector("[data-ob-story-full-image]");
  function showImageFallback() {
    image.hidden = true;
    warning.hidden = false;
    fullImage.hidden = true;
  }

  image.addEventListener("error", showImageFallback, { once: true });
  if (image.complete && image.naturalWidth === 0) showImageFallback();
}

function trackStoryPage() {
  const root = document.querySelector("[data-ob-story-tracker]");
  if (!root) return;

  setupStoryImage(root);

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
  notifyFileOpened(caseId, revision);
}

function trackBriefingPage() {
  const root = document.querySelector("[data-ob-briefing-tracker]");
  if (!root) return;

  for (const image of root.querySelectorAll("[data-ob-briefing-image]")) {
    const hideUnavailableImage = () => { image.hidden = true; };
    image.addEventListener("error", hideUnavailableImage, { once: true });
    if (image.complete && image.naturalWidth === 0) hideUnavailableImage();
  }

  const caseId = root.dataset.caseId;
  const slug = root.dataset.caseSlug;
  const revision = Number(root.dataset.caseRevision || 1);

  const result = loadCaseProgress(caseId, slug, revision);
  const { progress } = result;
  progress.briefingRead = true;
  progress.lastRoute = `${pathBase}/Cases/${slug}/Briefing`;
  saveCaseProgress(progress);
  showRecoveryNotice(root, result);
  notifyFileOpened(caseId, revision);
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
  const storyStatusEl = root.querySelector("[data-ob-room-story-status]");
  const briefingStatusEl = root.querySelector("[data-ob-room-briefing-status]");
  const metrics = [
    ["locations", "visitedLocationIds", root.dataset.totalLocations],
    ["evidence", "discoveredEvidenceIds", root.dataset.totalEvidence],
    ["objectives", "completedObjectiveIds", root.dataset.totalObjectives]
  ].map(([name, field, total]) => ({
    field,
    total: Number(total),
    count: root.querySelector(`[data-ob-room-${name}-count]`),
    meter: root.querySelector(`[data-ob-room-${name}-meter]`)
  }));
  const objectives = [...root.querySelectorAll("[data-ob-objective-id]")].map(item => ({
    item,
    status: item.querySelector("[data-ob-room-objective-status]")
  }));

  function render(progress) {
    const doneLabel = root.dataset.statusDone || "Reviewed";
    const pendingLabel = root.dataset.statusPending || "Pending";
    if (storyStatusEl) storyStatusEl.textContent = progress.storyCompleted ? doneLabel : pendingLabel;
    if (briefingStatusEl) briefingStatusEl.textContent = progress.briefingRead ? doneLabel : pendingLabel;
    for (const { field, total, count, meter } of metrics) {
      const value = Math.min(progress[field].length, total);
      count.textContent = `${value} / ${total}`;
      updateProgressMeter(meter, value);
    }
    for (const { item, status } of objectives) {
      const done = progress.completedObjectiveIds.includes(item.dataset.obObjectiveId);
      item.classList.toggle("is-completed", done);
      status.textContent = done ? root.dataset.objectiveDone : root.dataset.objectivePending;
    }
  }

  const loaded = loadCaseProgress(caseId, slug, revision, starting);
  document.addEventListener("obscura:progress-changed", ({ detail }) => {
    if (detail.caseId === caseId && detail.revision === revision) render(detail.progress);
  });
  loaded.progress.lastRoute = `${pathBase}/Cases/${slug}/Room`;
  if (!saveCaseProgress(loaded.progress)) render(loaded.progress);

  showRecoveryNotice(root, loaded);
  notifyFileOpened(caseId, revision);

  const resetDialog = document.getElementById("ob-reset-progress-dialog");
  const confirmResetBtn = document.getElementById("ob-reset-progress-confirm");
  const resetNotice = root.querySelector("[data-ob-room-reset-notice]");
  confirmResetBtn?.addEventListener("click", () => {
    resetCaseProgress(caseId, slug, revision, starting);
    resetNotice.textContent = root.dataset.resetDone;
    resetNotice.hidden = false;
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

trackStoryPage();
trackBriefingPage();
setupInvestigationRoom();
renderStorageWarning();
