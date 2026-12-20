function nearestDeskTool(tools, x, y) {
  let nearest = null;
  let nearestDistance = 46 ** 2;
  for (const tool of tools) {
    const bounds = tool.getBoundingClientRect();
    const dx = Math.max(bounds.left - x, x - bounds.right, 0);
    const dy = Math.max(bounds.top - y, y - bounds.bottom, 0);
    const distance = dx ** 2 + dy ** 2;
    if (distance < nearestDistance) {
      nearest = tool;
      nearestDistance = distance;
    }
  }
  return nearest;
}

function setupDeskLighting(desk) {
  const motion = window.matchMedia("(prefers-reduced-motion: no-preference) and (hover: hover) and (pointer: fine) and (min-width: 48rem)");
  const scene = desk.querySelector("[data-ob-desk-scene]");
  const picture = scene.querySelector(".desk-scene__picture");
  const image = picture.querySelector("img");
  const lens = picture.querySelector("[data-ob-desk-lens]");
  const tools = [...scene.querySelectorAll(".desk-tool")];
  const toggle = desk.querySelector("[data-ob-desk-lens-toggle]");
  const accountKey = document.body.dataset.obAccountKey;
  const preferenceKey = accountKey && `obscura:desk-lens:v1:${accountKey}`;
  let frame = 0;
  let pointer;
  let litTool = null;
  let lensEnabled = true;

  function setLitTool(next) {
    if (next === litTool) return;
    litTool?.classList.remove("has-lens-glow");
    litTool = next;
    litTool?.classList.add("has-lens-glow");
  }

  function hideLens() {
    scene.removeAttribute("data-ob-desk-lens-visible");
    setLitTool(null);
  }

  function reset() {
    cancelAnimationFrame(frame);
    frame = 0;
    pointer = undefined;
    hideLens();
    scene.style.removeProperty("--desk-image-x");
    scene.style.removeProperty("--desk-image-y");
    scene.style.removeProperty("--desk-light-x");
    scene.style.removeProperty("--desk-light-y");
  }

  function syncToggle() {
    const unavailable = !motion.matches || (image.complete && !image.naturalWidth);
    if (unavailable && document.activeElement === toggle) tools[0]?.focus({ preventScroll: true });
    toggle.hidden = unavailable;
    toggle.setAttribute("aria-pressed", String(lensEnabled));
  }

  try {
    if (preferenceKey) lensEnabled = localStorage.getItem(preferenceKey) !== "off";
  } catch {
    // Keep the control usable when browser storage is unavailable.
  }

  toggle.addEventListener("click", () => {
    lensEnabled = !lensEnabled;
    if (!lensEnabled) hideLens();
    syncToggle();
    try {
      if (preferenceKey) localStorage.setItem(preferenceKey, lensEnabled ? "on" : "off");
    } catch {
      // The current page still uses the selected setting.
    }
  });

  function followPointer(event) {
    if (!motion.matches) return;
    if (event.pointerType !== "mouse") {
      reset();
      return;
    }
    pointer = { x: event.clientX, y: event.clientY, pressing: event.buttons !== 0 };
    if (pointer.pressing) hideLens();
    if (frame) return;

    frame = requestAnimationFrame(() => {
      frame = 0;
      const bounds = picture.getBoundingClientRect();
      const localX = pointer.x - bounds.left;
      const localY = pointer.y - bounds.top;
      if (localX < 0 || localY < 0 || localX >= bounds.width || localY >= bounds.height) {
        reset();
        return;
      }

      const showLens = lensEnabled && !pointer.pressing && image.naturalWidth > 0;
      const nearbyTool = showLens ? nearestDeskTool(tools, pointer.x, pointer.y) : null;
      const x = localX / bounds.width - .5;
      const y = localY / bounds.height - .5;
      scene.style.setProperty("--desk-image-x", `${x * -16}px`);
      scene.style.setProperty("--desk-image-y", `${y * -12}px`);
      scene.style.setProperty("--desk-light-x", `${x * 39}px`);
      scene.style.setProperty("--desk-light-y", `${y * 29}px`);

      if (showLens) {
        lens.style.translate = `${localX}px ${localY}px`;
        scene.setAttribute("data-ob-desk-lens-visible", "");
        setLitTool(nearbyTool);
      } else {
        hideLens();
      }
    });
  }

  scene.addEventListener("pointermove", followPointer, { passive: true });
  scene.addEventListener("pointerdown", followPointer, { passive: true });
  scene.addEventListener("pointerup", followPointer, { passive: true });
  scene.addEventListener("pointercancel", reset, { passive: true });
  scene.addEventListener("pointerleave", reset, { passive: true });
  window.addEventListener("blur", reset);
  motion.addEventListener("change", () => {
    reset();
    syncToggle();
  });
  image.addEventListener("load", syncToggle);
  image.addEventListener("error", syncToggle);
  syncToggle();
}

function findNewCases(catalogue, accountKey) {
  if (!accountKey) return [];
  const key = `obscura:desk-catalogue:v1:${accountKey}`;

  try {
    const saved = JSON.parse(localStorage.getItem(key));
    const hasBaseline = Array.isArray(saved) && saved.every(id => typeof id === "string");
    const seen = new Set(hasBaseline ? saved : []);
    const additions = catalogue.filter(entry => !seen.has(entry.caseId));

    if (!hasBaseline || additions.length > 0) {
      for (const entry of additions) seen.add(entry.caseId);
      localStorage.setItem(key, JSON.stringify([...seen]));
    }

    return hasBaseline ? additions : [];
  } catch {
    return [];
  }
}

function showArchiveDispatch(desk, catalogue) {
  const dispatch = desk.querySelector("[data-ob-desk-dispatch]");
  const newCases = findNewCases(catalogue, document.body.dataset.obAccountKey);
  if (newCases.length === 0) return;

  const heading = dispatch.querySelector("[data-ob-desk-dispatch-heading]");
  const detail = dispatch.querySelector("[data-ob-desk-dispatch-detail]");
  if (newCases.length === 1) {
    heading.textContent = desk.dataset.newCase;
    detail.textContent = newCases[0].title;
    detail.hidden = false;
    dispatch.querySelector("[data-ob-desk-dispatch-link]").href = newCases[0].openUrl;
    dispatch.querySelector("[data-ob-desk-dispatch-action]").textContent = desk.dataset.openLabel;
  } else {
    heading.textContent = desk.dataset.newCases.replace("{count}", String(newCases.length));
  }

  dispatch.hidden = false;
  dispatch.querySelector("[data-ob-desk-dispatch-close]").addEventListener("click", () => {
    dispatch.hidden = true;
    desk.querySelector("[data-ob-desk-archive]").focus({ preventScroll: true });
  });
}

function renderActiveFiles(desk, catalogue, progressByCase, isSafeCaseRoute) {
  const list = desk.querySelector("[data-ob-desk-cases]");
  const empty = desk.querySelector("[data-ob-desk-empty]");
  const fileTool = desk.querySelector("[data-ob-desk-resume]");
  const fileLabel = desk.querySelector("[data-ob-desk-file-label]");
  const fileCaption = desk.querySelector("[data-ob-desk-file-caption]");
  const notebook = desk.querySelector("[data-ob-desk-notebook]");
  const notebookCaption = desk.querySelector("[data-ob-desk-notebook-caption]");
  const guide = desk.querySelector("[data-ob-desk-guide]");
  const pathBase = document.body.dataset.obPathBase ?? "";
  const active = [];

  for (const entry of catalogue) {
    const progress = progressByCase.get(entry.caseId);
    if (!progress || progress.deductionSolved) continue;

    const outdated = progress.revision !== entry.revision;
    const resumeUrl = !outdated && isSafeCaseRoute(progress.lastRoute, entry.slug, pathBase)
      ? progress.lastRoute
      : null;
    active.push({ ...entry, outdated, resumeUrl, updatedAt: Date.parse(progress.updatedAt) || 0 });
  }

  active.sort((a, b) => b.updatedAt - a.updatedAt);
  const cards = document.createDocumentFragment();
  for (const { template, outdated, resumeUrl } of active) {
    const card = template.content.cloneNode(true);
    const open = card.querySelector("[data-ob-desk-open]");
    if (outdated) card.querySelector("[data-ob-desk-revision-warning]").hidden = false;
    if (resumeUrl) {
      open.href = resumeUrl;
      open.querySelector("[data-ob-desk-open-label]").textContent = desk.dataset.continueLabel;
    }

    const cover = card.querySelector("[data-ob-desk-cover]");
    if (cover) {
      cover.addEventListener("error", () => { cover.hidden = true; }, { once: true });
      cover.src = cover.dataset.obDeskCover;
      cover.hidden = false;
    }
    cards.append(card);
  }

  const current = active.find(entry => entry.resumeUrl) ?? active[0];
  if (!current) return;

  const initialFileLabel = fileLabel.textContent;
  const initialFileCaption = fileCaption.textContent;
  const initialNotebookCaption = notebookCaption.textContent;

  fileTool.href = current.resumeUrl ?? current.openUrl;
  fileLabel.textContent = current.resumeUrl ? desk.dataset.resumeLabel : desk.dataset.openLabel;
  fileCaption.textContent = current.title;
  notebook.href = current.notebookUrl;
  notebookCaption.textContent = current.title;
  guide.hidden = false;
  empty.hidden = true;
  list.append(cards);
  list.hidden = false;

  document.addEventListener("obscura:signing-out", () => {
    list.replaceChildren();
    list.hidden = true;
    empty.hidden = false;
    guide.hidden = true;
    fileTool.href = desk.querySelector("[data-ob-desk-archive]").href;
    fileLabel.textContent = initialFileLabel;
    fileCaption.textContent = initialFileCaption;
    notebook.href = guide.href;
    notebookCaption.textContent = initialNotebookCaption;
  }, { once: true });
}

const desk = document.querySelector("[data-ob-investigator-desk]");
if (desk) {
  let signingOut = false;
  setupDeskLighting(desk);

  const catalogue = [...desk.querySelectorAll("[data-ob-desk-case]")].map(template => ({
    template,
    caseId: template.dataset.caseId,
    slug: template.dataset.caseSlug,
    revision: Number(template.dataset.caseRevision),
    notebookUrl: template.dataset.notebookUrl,
    openUrl: template.content.querySelector("[data-ob-desk-open]").getAttribute("href"),
    title: template.content.querySelector("[data-ob-desk-case-title]").textContent.trim()
  }));

  showArchiveDispatch(desk, catalogue);
  document.addEventListener("obscura:signing-out", () => {
    signingOut = true;
    const dispatch = desk.querySelector("[data-ob-desk-dispatch]");
    dispatch.hidden = true;
    dispatch.querySelector("[data-ob-desk-dispatch-detail]").textContent = "";
  }, { once: true });

  const progressModule = document.querySelector("[data-ob-progress-module]");
  if (progressModule) {
    const { listAccountProgressByCase, isSafeCaseRoute } = await import(progressModule.href);
    if (!signingOut) renderActiveFiles(desk, catalogue, listAccountProgressByCase(), isSafeCaseRoute);
  }
}
