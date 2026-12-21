const template = document.querySelector("[data-ob-archivist-paper]");
const dialog = document.querySelector("[data-ob-archivist-dialog]");
const progressModule = document.querySelector("[data-ob-progress-module]");

if (template && dialog && progressModule) {
  const storeReady = import(progressModule.href);
  const reducedMotion = window.matchMedia("(prefers-reduced-motion: reduce)");
  let signingOut = false;
  let returnFocus;

  function makeNote(moment) {
    const note = template.content.firstElementChild.cloneNode(true);
    note.querySelector("[data-ob-archivist-title]").textContent = template.dataset[moment + "Title"];
    note.querySelector("[data-ob-archivist-copy]").textContent = template.dataset[moment + "Copy"];
    return note;
  }

  function showScene(note, moment) {
    const video = note.querySelector("[data-ob-archivist-video]");
    const source = template.dataset[moment + "Video"];
    if (!source || video.hasAttribute("src")) return;

    const portrait = note.querySelector(".archivist-note__portrait img");
    const listen = note.querySelector("[data-ob-archivist-listen]");
    const listenLabel = listen.querySelector("[data-ob-archivist-listen-label]");
    const isPlaying = () => !video.paused && !video.ended;

    function syncListenButton() {
      listen.toggleAttribute("data-playing", isPlaying());
      if (video.ended) listenLabel.textContent = listen.dataset.replayLabel;
      else if (isPlaying()) listenLabel.textContent = listen.dataset.pauseLabel;
      else listenLabel.textContent = video.currentTime > 0 ? listen.dataset.resumeLabel : listen.dataset.playLabel;
    }

    function usePortrait() {
      if (!note.isConnected || !video.hasAttribute("src")) return;
      if (document.activeElement === listen) note.querySelector("[data-ob-archivist-dismiss]").focus();
      stopScene(note);
      listen.hidden = true;
      video.hidden = true;
      portrait.hidden = false;
      note.classList.remove("archivist-note--scene");
    }

    function playMessage() {
      video.play().catch(error => {
        // A browser may require the listener to press the button before it allows sound.
        if (error.name === "NotAllowedError") syncListenButton();
        else if (error.name !== "AbortError") usePortrait();
      });
    }

    for (const event of ["play", "pause", "ended"]) video.addEventListener(event, syncListenButton);
    video.addEventListener("playing", () => {
      document.dispatchEvent(new CustomEvent("obscura:sound", { detail: "archivist" }));
    }, { once: true });
    video.addEventListener("error", usePortrait, { once: true });
    listen.addEventListener("click", () => {
      if (isPlaying()) video.pause();
      else playMessage();
    });

    note.classList.add("archivist-note--scene");
    portrait.hidden = true;
    video.hidden = false;
    video.src = source;
    document.dispatchEvent(new CustomEvent("obscura:cinematic-audio-start", { detail: video }));
    listen.hidden = false;
    if (!reducedMotion.matches) playMessage();
  }

  function stopScene(note) {
    const video = note?.querySelector("[data-ob-archivist-video]");
    if (!video?.hasAttribute("src")) return;
    video.pause();
    document.dispatchEvent(new CustomEvent("obscura:cinematic-audio-stop", { detail: video }));
    video.removeAttribute("src");
    video.load();
  }

  function showInFile(dossier, note, moment, markSeen, focusNote) {
    const slot = dossier.querySelector("[data-ob-dossier-archivist]");
    const announcement = dossier.querySelector("[data-ob-dossier-archivist-status]");
    const action = dossier.querySelector("[data-ob-dossier-action]");
    if (slot.firstElementChild) return;

    slot.replaceChildren(note);
    slot.hidden = false;
    announcement.textContent = note.querySelector("[data-ob-archivist-title]").textContent;

    // A small screen can hide the bottom of the dossier until the reader scrolls.
    let observer;
    const recordAppearance = () => {
      observer?.disconnect();
      if (!signingOut && dossier.open && slot.contains(note)) {
        markSeen();
        showScene(note, moment);
      }
    };
    dossier.addEventListener("close", () => {
      observer?.disconnect();
      stopScene(note);
    }, { once: true });
    if (typeof IntersectionObserver === "function") {
      observer = new IntersectionObserver(entries => {
        if (entries.some(entry => entry.intersectionRatio >= .25)) recordAppearance();
      }, { threshold: .25 });
      observer.observe(note);
    } else {
      recordAppearance();
    }

    const fold = () => {
      observer?.disconnect();
      if (!signingOut && dossier.open) markSeen();
      slot.hidden = true;
      slot.replaceChildren();
      stopScene(note);
      announcement.textContent = "";
      action.focus({ preventScroll: true });
    };
    note.addEventListener("focusin", recordAppearance, { once: true });
    const dismiss = note.querySelector("[data-ob-archivist-dismiss]");
    dismiss.addEventListener("click", fold);
    note.addEventListener("keydown", event => {
      if (event.key !== "Escape") return;
      event.preventDefault();
      event.stopPropagation();
      fold();
    });
    if (focusNote) dismiss.focus();
  }

  async function deliver({ moment, caseId, revision, dossier, focusNote }) {
    const { hasSeenArchivistMoment, claimArchivistMoment } = await storeReady;
    if (signingOut || !template.dataset[moment + "Title"] || hasSeenArchivistMoment(moment, caseId, revision)) return;
    const markSeen = () => claimArchivistMoment(moment, caseId, revision);
    if (dossier) {
      if (dossier.open && dossier.dataset.caseId === caseId) showInFile(dossier, makeNote(moment), moment, markSeen, focusNote);
      return;
    }

    const openDialog = document.querySelector("dialog[open]");
    if (openDialog) {
      openDialog.addEventListener("close", () => { void deliver({ moment, caseId, revision }); }, { once: true });
      return;
    }
    returnFocus = document.activeElement === document.body ? document.getElementById("main-content") : document.activeElement;
    const note = makeNote(moment);
    note.querySelector("[data-ob-archivist-title]").id = "archivist-title";
    note.querySelector("[data-ob-archivist-copy]").id = "archivist-copy";
    note.querySelector("[data-ob-archivist-dismiss]").addEventListener("click", () => dialog.close());
    dialog.replaceChildren(note);
    dialog.showModal();
    showScene(note, moment);
    markSeen();
  }

  dialog.addEventListener("close", () => {
    if (dialog.open) return;
    const note = dialog.firstElementChild;
    dialog.replaceChildren();
    stopScene(note);
    if (!signingOut && returnFocus?.isConnected) returnFocus.focus({ preventScroll: true });
    returnFocus = null;
  });
  document.addEventListener("obscura:archivist-moment", event => { void deliver(event.detail); });
  const arrival = document.querySelector("[data-ob-investigator-desk]")
    ? setTimeout(() => { void deliver({ moment: "desk" }); }, reducedMotion.matches ? 0 : 470)
    : 0;
  document.addEventListener("obscura:signing-out", () => {
    signingOut = true;
    clearTimeout(arrival);
    if (dialog.open) dialog.close();
  }, { once: true });
}
