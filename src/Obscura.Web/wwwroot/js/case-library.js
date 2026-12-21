function setCardState(card, saved, isSafeCaseRoute) {
  const { caseSlug, caseRevision, caseStartUrl, caseRoomUrl } = card.dataset;
  const sameRevision = saved?.revision === Number(caseRevision);
  const state = !sameRevision ? "new" : saved.deductionSolved ? "completed" : "progress";
  const badge = card.querySelector("[data-ob-card-progress-badge]");
  const primary = card.querySelector("[data-ob-card-primary-link]");
  const label = primary.querySelector("[data-ob-card-primary-label]");

  card.dataset.caseState = state;

  switch (state) {
    case "completed":
      badge.textContent = badge.dataset.solvedLabel;
      primary.href = caseRoomUrl;
      label.textContent = label.dataset.revisitLabel;
      break;
    case "progress":
      badge.textContent = badge.dataset.progressLabel;
      primary.href = isSafeCaseRoute(saved.lastRoute, caseSlug, document.body.dataset.obPathBase ?? "")
        ? saved.lastRoute
        : caseRoomUrl;
      label.textContent = label.dataset.continueLabel;
      break;
    default:
      badge.textContent = badge.dataset.newLabel;
      primary.href = caseStartUrl;
      label.textContent = label.dataset.startLabel;
      break;
  }
}

function measureLift(dialog, source) {
  const tray = dialog.querySelector(".archive-dossier__tray").getBoundingClientRect();
  if (!tray.width || !tray.height) return;
  const x = source.left + source.width / 2 - tray.left - tray.width / 2;
  const y = source.top + source.height / 2 - tray.top - tray.height / 2;
  const clamp = (value, min, max) => Math.min(max, Math.max(min, value));

  dialog.style.setProperty("--archive-lift-x", `${clamp(x * .34, -150, 150)}px`);
  dialog.style.setProperty("--archive-lift-y", `${clamp(y * .26 + 35, 22, 104)}px`);
  dialog.style.setProperty("--archive-lift-scale", String(clamp(source.width / tray.width, .66, .88)));
}

function setupArchivePreview(dialog, cards) {
  if (!dialog || typeof dialog.showModal !== "function") return;
  const motion = window.matchMedia("(prefers-reduced-motion: no-preference)");
  const image = dialog.querySelector("[data-ob-dossier-image]");
  const title = dialog.querySelector("[data-ob-dossier-title]");
  const summary = dialog.querySelector("[data-ob-dossier-summary]");
  const code = dialog.querySelector("[data-ob-dossier-code]");
  const coverCode = dialog.querySelector("[data-ob-dossier-cover-code]");
  const meta = dialog.querySelector("[data-ob-dossier-meta]");
  const action = dialog.querySelector("[data-ob-dossier-action]");
  const actionLabel = dialog.querySelector("[data-ob-dossier-action-label]");
  const briefing = dialog.querySelector("[data-ob-dossier-briefing]");
  let opener;

  function openDossier(card, trigger, focusNote) {
    const cover = card.querySelector("[data-ob-card-cover]");
    const coverSource = cover && !cover.hidden ? cover.getAttribute("src") : null;
    const primary = card.querySelector("[data-ob-card-primary-link]");
    const source = motion.matches ? card.querySelector(".case-file__media").getBoundingClientRect() : null;

    code.textContent = card.querySelector("[data-ob-card-code]").textContent.trim();
    coverCode.textContent = code.textContent;
    title.textContent = card.querySelector("[data-ob-card-title]").textContent.trim();
    summary.textContent = card.querySelector("[data-ob-card-summary]")?.textContent.trim() ?? "";
    summary.hidden = !summary.textContent;
    meta.replaceChildren(
      card.querySelector("[data-ob-card-progress-badge]").cloneNode(true),
      card.querySelector("[data-ob-card-difficulty]").cloneNode(true)
    );

    if (coverSource) {
      image.alt = cover.alt;
      image.src = coverSource;
    } else {
      image.removeAttribute("src");
      image.alt = "";
    }
    image.hidden = !coverSource;

    action.href = primary.href;
    actionLabel.textContent = primary.querySelector("[data-ob-card-primary-label]").textContent.trim();
    briefing.href = card.dataset.caseBriefingUrl;
    dialog.dataset.caseState = card.dataset.caseState;
    dialog.dataset.caseId = card.dataset.caseId;

    opener = trigger;
    dialog.removeAttribute("data-ob-dossier-opening");
    dialog.showModal();
    document.dispatchEvent(new CustomEvent("obscura:sound", { detail: "drawer" }));
    if (source) {
      measureLift(dialog, source);
      dialog.setAttribute("data-ob-dossier-opening", "");
    }
    document.dispatchEvent(new CustomEvent("obscura:archivist-moment", { detail: {
      moment: "file",
      caseId: card.dataset.caseId,
      revision: Number(card.dataset.caseRevision),
      dossier: dialog,
      focusNote
    } }));
  }

  image.addEventListener("error", () => { image.hidden = true; });
  dialog.addEventListener("close", () => {
    if (dialog.open) return;
    dialog.removeAttribute("data-ob-dossier-opening");
    image.removeAttribute("src");
    image.hidden = true;
    delete dialog.dataset.caseId;
    const note = dialog.querySelector("[data-ob-dossier-archivist]");
    note.replaceChildren();
    note.hidden = true;
    dialog.querySelector("[data-ob-dossier-archivist-status]").textContent = "";
    opener?.focus({ preventScroll: true });
    opener = null;
  });

  for (const card of cards) {
    const trigger = card.querySelector("[data-ob-archive-open]");
    trigger.setAttribute("aria-haspopup", "dialog");
    trigger.setAttribute("aria-controls", dialog.id);
    trigger.addEventListener("click", event => {
      if (event.defaultPrevented || event.button !== 0 || event.ctrlKey || event.metaKey || event.shiftKey || event.altKey) return;
      event.preventDefault();
      if (!dialog.open) openDossier(card, trigger, event.detail === 0);
    });
  }

  document.addEventListener("obscura:signing-out", () => {
    if (dialog.open) dialog.close();
  }, { once: true });
}

const cards = [...document.querySelectorAll("[data-ob-case-card]")];
if (cards.length) {
  let signingOut = false;
  document.addEventListener("obscura:signing-out", () => {
    signingOut = true;
    for (const card of cards) setCardState(card, null);
  }, { once: true });

  const progressModule = document.querySelector("[data-ob-progress-module]");
  if (progressModule) {
    const { isSafeCaseRoute, listAccountProgressByCase } = await import(progressModule.href);
    if (!signingOut) {
      const progress = listAccountProgressByCase();
      for (const card of cards) setCardState(card, progress.get(card.dataset.caseId), isSafeCaseRoute);
    }
  }

  if (!signingOut) setupArchivePreview(document.querySelector("[data-ob-archive-dossier]"), cards);
  for (const card of cards) {
    const cover = card.querySelector("[data-ob-card-cover]");
    if (!cover) continue;
    cover.addEventListener("error", () => { cover.hidden = true; }, { once: true });
    if (cover.complete && cover.naturalWidth === 0) cover.hidden = true;
  }
}
