const revealAt = 2.45;
const archivistAt = 6;

export function showCaseCompletion(result, discoveredEvidence, totalEvidence, hintCount) {
  const scene = document.querySelector("[data-ob-case-completion]");
  if (!scene?.showModal || scene.open || !result.isCorrect || !result.completionMediaUrl || !result.debriefUrl) {
    return false;
  }

  const video = scene.querySelector("[data-ob-completion-video]");
  const summary = scene.querySelector("[data-ob-completion-result]");
  const skip = scene.querySelector("[data-ob-completion-skip]");
  const continueLink = scene.querySelector("[data-ob-completion-continue]");
  const message = scene.querySelector("[data-ob-completion-message]");
  const motion = window.matchMedia("(prefers-reduced-motion: reduce)");
  const needsTranslatedMessage = !document.documentElement.lang.toLowerCase().startsWith("ar");
  const events = new AbortController();
  const { signal } = events;
  const integer = new Intl.NumberFormat(document.documentElement.lang);
  const percent = new Intl.NumberFormat(document.documentElement.lang, { style: "percent", maximumFractionDigits: 0 });
  let leaving = false;
  const score = result.scores;
  const accuracyWeight = score.suspectWeight + score.motiveWeight + score.evidenceWeight;
  const accuracyPoints = score.suspectScore + score.motiveScore + score.evidenceScore;

  scene.querySelector("[data-ob-completion-score]").textContent = integer.format(score.totalScore) + " / " + integer.format(100);
  scene.querySelector("[data-ob-completion-accuracy]").textContent = accuracyWeight > 0
    ? percent.format(accuracyPoints / accuracyWeight) : "—";
  scene.querySelector("[data-ob-completion-evidence]").textContent =
    integer.format(discoveredEvidence) + " / " + integer.format(totalEvidence);
  scene.querySelector("[data-ob-completion-hints]").textContent = integer.format(hintCount);
  skip.href = continueLink.href = result.debriefUrl;

  function releaseVideo() {
    if (!video.hasAttribute("src")) return;
    video.pause();
    document.dispatchEvent(new CustomEvent("obscura:cinematic-audio-stop", { detail: video }));
    video.removeAttribute("src");
    video.load();
  }

  function cleanUp() {
    events.abort();
    releaseVideo();
  }

  function goToReport(event) {
    event?.preventDefault();
    if (leaving) return;
    leaving = true;
    cleanUp();
    window.location.assign(result.debriefUrl);
  }

  function showStillSummary() {
    releaseVideo();
    video.hidden = true;
    scene.setAttribute("data-completion-still", "");
    summary.hidden = false;
    message.hidden = false;
    continueLink.hidden = false;
  }

  async function startFilm() {
    video.hidden = false;
    video.src = result.completionMediaUrl;
    document.dispatchEvent(new CustomEvent("obscura:cinematic-audio-start", { detail: video }));
    try {
      await video.play();
    } catch (error) {
      if (leaving || !video.hasAttribute("src")) return;
      if (error.name === "NotAllowedError") {
        video.dataset.obAutoplayMuted = "true";
        video.muted = true;
        try {
          await video.play();
          return;
        } catch {
          if (leaving || !video.hasAttribute("src")) return;
        }
      }
      showStillSummary();
    }
  }

  skip.addEventListener("click", goToReport, { signal });
  continueLink.addEventListener("click", goToReport, { signal });
  scene.addEventListener("cancel", goToReport, { signal });
  video.addEventListener("ended", () => goToReport(), { signal });
  video.addEventListener("error", () => {
    if (video.hasAttribute("src")) showStillSummary();
  }, { signal });
  video.addEventListener("timeupdate", () => {
    if (video.currentTime >= revealAt) summary.hidden = false;
    if (needsTranslatedMessage && video.currentTime >= archivistAt) message.hidden = false;
  }, { signal });
  motion.addEventListener("change", event => { if (event.matches) showStillSummary(); }, { signal });
  window.addEventListener("pagehide", () => {
    leaving = true;
    cleanUp();
    scene.close();
  }, { signal });

  scene.showModal();
  if (motion.matches) showStillSummary();
  else void startFilm();
  return true;
}
