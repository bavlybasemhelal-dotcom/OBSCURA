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

  function showInFile(dossier, note, markSeen, focusNote) {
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
      if (!signingOut && dossier.open && slot.contains(note)) markSeen();
    };
    if (typeof IntersectionObserver === "function") {
      observer = new IntersectionObserver(entries => {
        if (entries.some(entry => entry.intersectionRatio >= .25)) recordAppearance();
      }, { threshold: .25 });
      observer.observe(note);
      dossier.addEventListener("close", () => observer.disconnect(), { once: true });
    } else {
      recordAppearance();
    }

    const fold = () => {
      recordAppearance();
      slot.hidden = true;
      slot.replaceChildren();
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
      if (dossier.open && dossier.dataset.caseId === caseId) showInFile(dossier, makeNote(moment), markSeen, focusNote);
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
    markSeen();
  }

  dialog.addEventListener("close", () => {
    if (dialog.open) return;
    dialog.replaceChildren();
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
