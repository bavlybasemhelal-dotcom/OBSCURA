import { updateProgressMeter } from "./motion.js";

const progressMod = document.querySelector("[data-ob-progress-module]")?.href;
const transformMod = document.querySelector("[data-ob-transform-module]")?.href;
const rulesMod = document.querySelector("[data-ob-rules-module]")?.href;

if (progressMod && transformMod && rulesMod) {
  const [
    { loadCaseProgress, saveCaseProgress },
    { clampTransform, computeCropBox, focusNormalizedPoint, getRotatedSize, normalizeRotation, zoomAboutPoint },
    { applyTriggeredEffects, isConditionGroupSatisfied, isDetailVisible, isLocationAccessible, recomputeDerivedUnlocks }
  ] = await Promise.all([import(progressMod), import(transformMod), import(rulesMod)]);

  const pathBase = document.body?.dataset.obPathBase ?? "";
  const reducedMotion = () => window.matchMedia?.("(prefers-reduced-motion: reduce)")?.matches === true;

  function showNotice(root, message) {
    const el = root.querySelector("[data-ob-case-notice]");
    if (!el || !message) return;
    el.textContent = message;
    el.hidden = false;
  }

  const feedbackTimers = new WeakMap();

  function showLive(root, message, discovered = false) {
    const el = root.querySelector("[data-ob-engine-live]");
    if (!el || !message) return;
    clearTimeout(feedbackTimers.get(el));
    const notice = document.createElement("span");
    notice.className = discovered ? "ob-stage-notice ob-stage-notice--discovery" : "ob-stage-notice";
    notice.textContent = message;
    el.replaceChildren(notice);
    if (discovered) document.dispatchEvent(new CustomEvent("obscura:sound", { detail: "clue" }));
    feedbackTimers.set(el, setTimeout(() => el.replaceChildren(), 4200));
  }

  function showRecovery(root, result) {
    if (result.hadOutdatedRevision) showNotice(root, root.dataset.revisionWarning);
    else if (result.recoveredCorrupt) showNotice(root, root.dataset.corruptWarning);
  }

  function keepButtonFocus(container, key) {
    if (key) container.querySelector(`[data-focus-key="${CSS.escape(key)}"]`)?.focus({ preventScroll: true });
  }

  function createInspectMarker(id, x, y, label, selected, collected, open) {
    const pin = document.createElement("button");
    pin.type = "button";
    pin.className = "ob-stage-pin";
    pin.dataset.focusKey = id;
    pin.style.left = `${Number(x) * 100}%`;
    pin.style.top = `${Number(y) * 100}%`;
    pin.setAttribute("aria-label", label);
    pin.setAttribute("aria-pressed", String(selected));
    pin.title = label;
    pin.classList.toggle("is-selected", selected);
    pin.classList.toggle("is-collected", collected);
    pin.addEventListener("click", open);
    return pin;
  }

  function createMarkerChoice(id, label, selected, doneLabel, open) {
    const button = document.createElement("button");
    button.type = "button";
    button.className = "engine-marker-choice";
    button.dataset.focusKey = id;
    button.setAttribute("aria-pressed", String(selected));
    button.classList.toggle("is-collected", Boolean(doneLabel));
    button.textContent = label;
    if (doneLabel) button.setAttribute("aria-label", `${label} — ${doneLabel}`);
    button.addEventListener("click", open);
    return button;
  }

  const imageRequests = new WeakMap();

  function releaseImage(image) {
    const request = imageRequests.get(image);
    if (!request) return;
    request.controller.abort();
    if (request.url) URL.revokeObjectURL(request.url);
    imageRequests.delete(image);
  }

  function showCaseImage(image, data, mediaId, alt, inspection, setStatus) {
    releaseImage(image);
    image.removeAttribute("src");
    image.alt = alt ?? "";
    if (!mediaId) {
      setStatus("error");
      return;
    }

    const controller = new AbortController();
    const request = { controller, url: null };
    imageRequests.set(image, request);
    const eventOptions = { once: true, signal: controller.signal };
    image.addEventListener("load", () => setStatus("ready"), eventOptions);
    image.addEventListener("error", () => setStatus("error"), eventOptions);
    setStatus("loading");

    const url = data.mediaUrlPrefix + mediaId;
    if (!inspection) {
      image.src = url;
      return;
    }

    fetch(url + "/Inspect", {
      method: "POST",
      headers: {
        "Content-Type": "application/json",
        RequestVerificationToken: document.querySelector("meta[name='ob-csrf-token']")?.content ?? ""
      },
      body: JSON.stringify({ ...inspection, revision: data.revision }),
      signal: controller.signal
    })
      .then(response => {
        if (!response.ok || !response.headers.get("Content-Type")?.startsWith("image/")) {
          throw new Error("Image unavailable.");
        }
        return response.blob();
      })
      .then(blob => {
        if (controller.signal.aborted) return;
        request.url = URL.createObjectURL(blob);
        image.src = request.url;
      })
      .catch(() => {
        if (!controller.signal.aborted) setStatus("error");
      });
  }

  function createInteractiveStage(container, options = {}) {
    const viewport = container.querySelector("[data-ob-stage-viewport]");
    const layer = container.querySelector("[data-ob-stage-layer]");
    const image = container.querySelector("[data-ob-stage-image]");
    const imageStatus = container.querySelector("[data-ob-stage-image-status]");
    const zoomReadout = container.querySelector("[data-ob-zoom-readout]");
    const zoomInBtn = container.querySelector("[data-ob-zoom-in]");
    const zoomOutBtn = container.querySelector("[data-ob-zoom-out]");
    const fitBtn = container.querySelector("[data-ob-fit]");
    const resetBtn = container.querySelector("[data-ob-reset]");
    const rotateBtn = container.querySelector("[data-ob-rotate]");
    const expandBtn = container.querySelector("[data-ob-expand]");

    let state = { scale: 1, tx: 0, ty: 0, rotation: 0 };
    const pointers = new Map();
    let dragStart = null;
    let pinchStart = null;

    function metrics() {
      const vw = viewport.clientWidth || 1;
      const vh = viewport.clientHeight || 1;
      const cw = layer.offsetWidth || vw;
      const ch = layer.offsetHeight || vh;
      const rotated = getRotatedSize(cw, ch, state.rotation);
      const fitScale = Math.min(1, vw / rotated.width, vh / rotated.height);
      return { vw, vh, cw: cw * fitScale, ch: ch * fitScale, fitScale };
    }

    function applyTransform() {
      const { vw, vh, cw, ch, fitScale } = metrics();
      state = clampTransform(state, vw, vh, cw, ch, 1, 4);
      const displayScale = state.scale * fitScale;
      layer.style.transform = `translate(${state.tx}px, ${state.ty}px) scale(${displayScale}) rotate(${state.rotation}deg)`;
      layer.style.setProperty("--ob-pin-angle", `${-state.rotation}deg`);
      layer.style.setProperty("--ob-pin-scale", String(1 / displayScale));
      if (zoomReadout) {
        zoomReadout.textContent = `${Math.round(state.scale * 100)}%`;
      }
      options.onTransform?.(state);
    }

    function setScale(nextScale, focalX, focalY) {
      const { vw, vh, cw, ch } = metrics();
      const fx = focalX ?? vw / 2;
      const fy = focalY ?? vh / 2;
      state = zoomAboutPoint(state, nextScale, fx, fy, vw, vh, cw, ch, 1, 4);
      applyTransform();
    }

    function fit() {
      state = { ...state, scale: 1, tx: 0, ty: 0 };
      applyTransform();
    }

    function reset() {
      state = { scale: 1, tx: 0, ty: 0, rotation: 0 };
      applyTransform();
    }

    function rotate90() {
      if (!options.allowRotate) return;
      state = { ...state, tx: 0, ty: 0, rotation: normalizeRotation(state.rotation + 90) };
      applyTransform();
    }

    function focusPoint(normX, normY, targetScale = 2.1) {
      const { vw, vh, cw, ch } = metrics();
      state = focusNormalizedPoint(normX, normY, Math.max(state.scale, targetScale), vw, vh, cw, ch, state.rotation, 1, 4);
      applyTransform();
    }

    function setImageStatus(status) {
      viewport.dataset.imageState = status;
      imageStatus.textContent = status === "loading" ? imageStatus.dataset.loading
        : status === "error" ? imageStatus.dataset.unavailable : "";
      imageStatus.hidden = status === "ready";
    }

    viewport.addEventListener("wheel", event => {
      event.preventDefault();
      const rect = viewport.getBoundingClientRect();
      if (event.deltaY === 0) return;
      const factor = event.deltaY < 0 ? 1.18 : 1 / 1.18;
      setScale(state.scale * factor, event.clientX - rect.left - viewport.clientLeft, event.clientY - rect.top - viewport.clientTop);
    }, { passive: false });

    viewport.addEventListener("pointerdown", event => {
      if (event.target.closest("button")) return;
      if (event.button !== 0 && event.pointerType === "mouse") return;
      if (pointers.size >= 2) return;
      viewport.setPointerCapture(event.pointerId);
      pointers.set(event.pointerId, { x: event.clientX, y: event.clientY });

      if (pointers.size === 1) {
        dragStart = { x: event.clientX, y: event.clientY, tx: state.tx, ty: state.ty };
        pinchStart = null;
      } else if (pointers.size === 2) {
        const [a, b] = [...pointers.values()];
        pinchStart = {
          dist: Math.hypot(b.x - a.x, b.y - a.y) || 1,
          x: (a.x + b.x) / 2,
          y: (a.y + b.y) / 2
        };
        dragStart = null;
      }
    });

    viewport.addEventListener("pointermove", event => {
      const rect = viewport.getBoundingClientRect();
      const localX = event.clientX - rect.left;
      const localY = event.clientY - rect.top;
      options.onPointerMove?.(localX, localY, rect.width, rect.height);

      if (pointers.has(event.pointerId)) {
        pointers.set(event.pointerId, { x: event.clientX, y: event.clientY });
        if (pointers.size === 2 && pinchStart) {
          const [a, b] = [...pointers.values()];
          const dist = Math.hypot(b.x - a.x, b.y - a.y) || 1;
          const x = (a.x + b.x) / 2;
          const y = (a.y + b.y) / 2;
          const { vw, vh, cw, ch } = metrics();
          state = zoomAboutPoint(state, state.scale * dist / pinchStart.dist,
            pinchStart.x - rect.left - viewport.clientLeft, pinchStart.y - rect.top - viewport.clientTop,
            vw, vh, cw, ch);
          state.tx += x - pinchStart.x;
          state.ty += y - pinchStart.y;
          pinchStart = { x, y, dist };
          applyTransform();
        } else if (pointers.size === 1 && dragStart) {
          const dx = event.clientX - dragStart.x;
          const dy = event.clientY - dragStart.y;
          state = { ...state, tx: dragStart.tx + dx, ty: dragStart.ty + dy };
          applyTransform();
        }
      } else if (options.enableParallax && state.scale === 1 && !reducedMotion() && event.pointerType === "mouse") {
        const px = ((localX / (rect.width || 1)) - 0.5) * -10;
        const py = ((localY / (rect.height || 1)) - 0.5) * -8;
        layer.style.transform = `translate(${px}px, ${py}px) scale(${metrics().fitScale * 1.02})`;
      }
    });

    function endPointer(event) {
      if (!pointers.delete(event.pointerId)) return;
      if (viewport.hasPointerCapture(event.pointerId)) viewport.releasePointerCapture(event.pointerId);
      if (pointers.size < 2) pinchStart = null;
      const remaining = pointers.values().next().value;
      dragStart = remaining ? { ...remaining, tx: state.tx, ty: state.ty } : null;
    }

    viewport.addEventListener("pointerup", endPointer);
    viewport.addEventListener("pointercancel", endPointer);
    viewport.addEventListener("lostpointercapture", endPointer);
    viewport.addEventListener("pointerleave", () => {
      if (options.enableParallax && state.scale === 1 && pointers.size === 0) {
        applyTransform();
      }
    });

    viewport.addEventListener("keydown", event => {
      const step = 48;
      switch (event.key) {
        case "ArrowLeft": state.tx += step; break;
        case "ArrowRight": state.tx -= step; break;
        case "ArrowUp": state.ty += step; break;
        case "ArrowDown": state.ty -= step; break;
        case "+":
        case "=": setScale(state.scale * 1.25); event.preventDefault(); return;
        case "-":
        case "_": setScale(state.scale / 1.25); event.preventDefault(); return;
        case "0": reset(); event.preventDefault(); return;
        case "r":
        case "R": if (options.allowRotate) { rotate90(); event.preventDefault(); } return;
        default: return;
      }
      event.preventDefault();
      applyTransform();
    });

    zoomInBtn?.addEventListener("click", () => setScale(state.scale * 1.25));
    zoomOutBtn?.addEventListener("click", () => setScale(state.scale / 1.25));
    fitBtn?.addEventListener("click", fit);
    resetBtn?.addEventListener("click", reset);
    rotateBtn?.addEventListener("click", rotate90);

    function setExpanded(expanded) {
      container.classList.toggle("is-expanded", expanded);
      expandBtn.textContent = expanded ? options.collapseLabel : options.expandLabel;
      expandBtn.setAttribute("aria-expanded", String(expanded));
      if (expanded) {
        container.setAttribute("role", "dialog");
        container.setAttribute("aria-modal", "true");
        container.setAttribute("aria-label", viewport.getAttribute("aria-label"));
      } else {
        container.removeAttribute("role");
        container.removeAttribute("aria-modal");
        container.removeAttribute("aria-label");
        expandBtn.focus();
      }
      requestAnimationFrame(applyTransform);
    }

    expandBtn?.addEventListener("click", () => {
      setExpanded(!container.classList.contains("is-expanded"));
    });

    document.addEventListener("keydown", event => {
      if (!container.classList.contains("is-expanded")) return;
      if (event.key === "Escape") {
        event.preventDefault();
        setExpanded(false);
      } else if (event.key === "Tab") {
        const focusable = [...container.querySelectorAll('button:not(:disabled), [tabindex="0"]')]
          .filter(element => getComputedStyle(element).visibility === "visible" && element.getClientRects().length > 0);
        const first = focusable[0];
        const last = focusable.at(-1);
        if (event.shiftKey && document.activeElement === first) {
          event.preventDefault();
          last?.focus();
        } else if (!event.shiftKey && document.activeElement === last) {
          event.preventDefault();
          first?.focus();
        }
      }
    });

    image.addEventListener("load", () => requestAnimationFrame(applyTransform));
    if (typeof ResizeObserver === "function") {
      new ResizeObserver(() => applyTransform()).observe(viewport);
    }

    return {
      image,
      setImageStatus,
      applyTransform,
      setScale,
      fit,
      reset,
      focusPoint,
      getState: () => state
    };
  }

  function setupSceneExplorer() {
    const root = document.querySelector("[data-ob-scene-explorer]");
    if (!root) return;

    const data = JSON.parse(root.dataset.obPayload);
    const startingEvidenceIds = data.evidenceIndex.filter(e => e.startsAvailable && !e.conditionGroupId).map(e => e.id);
    const loaded = loadCaseProgress(data.caseId, data.slug, data.revision, { startingEvidenceIds });
    const progress = loaded.progress;
    showRecovery(root, loaded);

    recomputeDerivedUnlocks(progress, {
      conditionGroups: data.conditionGroups,
      effects: data.effects,
      evidence: data.evidenceIndex,
      objectives: data.objectives
    });

    const tabsEl = root.querySelector("[data-ob-location-tabs]");
    const pinsEl = root.querySelector("[data-ob-stage-pins]");
    const markerMenu = root.querySelector("[data-ob-scene-marker-menu]");
    const markerList = root.querySelector("[data-ob-scene-marker-list]");
    const locTitleEl = root.querySelector("[data-ob-location-title]");
    const locDescEl = root.querySelector("[data-ob-location-desc]");
    const obsLabelEl = root.querySelector("[data-ob-obs-label]");
    const obsTextEl = root.querySelector("[data-ob-obs-text]");
    const obsEvEl = root.querySelector("[data-ob-obs-evidence]");
    const discBadge = root.querySelector("[data-ob-scene-discovery-badge]");
    const discoveryMeter = root.querySelector("[data-ob-discovery-meter]");

    const stageContainer = root.querySelector("[data-ob-stage-container]");
    const stage = createInteractiveStage(stageContainer, {
      allowRotate: false,
      enableParallax: true,
      expandLabel: root.dataset.expandLabel,
      collapseLabel: root.dataset.collapseLabel
    });

    const evidenceById = new Map(data.evidenceIndex.map(e => [e.id, e]));
    const requestedLocation = data.locations.find(l => l.key === data.requestedLocationKey);
    const canEnter = location => isLocationAccessible(location, data.conditionGroups, progress);
    let activeLocation = null;

    function updateDiscoveryBadge() {
      const discovered = progress.discoveredEvidenceIds.length;
      if (discBadge) {
        discBadge.textContent = `${discovered} / ${data.evidenceIndex.length}`;
      }
      updateProgressMeter(discoveryMeter, discovered);
    }

    function renderLocationTabs() {
      const focusKey = tabsEl.contains(document.activeElement) ? document.activeElement.dataset.focusKey : null;
      tabsEl.replaceChildren();
      for (const loc of data.locations) {
        const accessible = isLocationAccessible(loc, data.conditionGroups, progress);
        const visited = progress.visitedLocationIds.includes(loc.id);
        const btn = document.createElement("button");
        btn.type = "button";
        btn.className = "engine-location-tab";
        btn.dataset.focusKey = loc.id;
        btn.setAttribute("aria-pressed", String(activeLocation?.id === loc.id));
        btn.disabled = !accessible;
        const status = !accessible ? root.dataset.labelLocked : (visited ? root.dataset.labelVisited : root.dataset.labelAccessible);
        const title = document.createElement("strong");
        title.textContent = loc.title;
        const state = document.createElement("small");
        state.textContent = status;
        btn.append(title, state);
        btn.addEventListener("click", () => {
          selectLocation(loc);
        });
        tabsEl.appendChild(btn);
      }
      keepButtonFocus(tabsEl, focusKey);
    }

    let selectedHotspotId = null;

    function renderHotspots(discoveredAt = null) {
      const focusKey = pinsEl.contains(document.activeElement) ? document.activeElement.dataset.focusKey : null;
      const listFocus = markerList.contains(document.activeElement) ? document.activeElement.dataset.focusKey : null;
      pinsEl.replaceChildren();
      markerList.replaceChildren();
      markerMenu.hidden = true;
      if (!activeLocation) return;

      const spots = data.hotspots.filter(h =>
        h.locationId === activeLocation.id && isConditionGroupSatisfied(h.conditionGroupId, data.conditionGroups, progress));

      for (const spot of spots) {
        const selected = selectedHotspotId === spot.id;
        const collected = Boolean(spot.evidenceId && progress.discoveredEvidenceIds.includes(spot.evidenceId));
        const done = collected ? root.dataset.alreadyCollectedLabel : "";
        const open = () => activateHotspot(spot);
        const pin = createInspectMarker(spot.id, spot.x, spot.y,
          done ? `${spot.label} — ${done}` : spot.label, selected, collected, open);
        pin.classList.toggle("has-discovery-pulse", spot.id === discoveredAt);
        pinsEl.appendChild(pin);
        markerList.appendChild(createMarkerChoice(spot.id, spot.label, selected, done, open));
      }
      markerMenu.hidden = spots.length === 0;
      keepButtonFocus(pinsEl, focusKey);
      keepButtonFocus(markerList, listFocus);
    }

    function activateHotspot(spot) {
      selectedHotspotId = spot.id;
      stage.focusPoint(Number(spot.x), Number(spot.y), 1.85);
      obsLabelEl.textContent = spot.label;
      obsTextEl.textContent = spot.observation;
      obsEvEl.replaceChildren();
      obsEvEl.hidden = true;

      const previousEvidenceCount = progress.discoveredEvidenceIds.length;
      let newlyUnlocked = false;
      let discoveredName;
      if (spot.evidenceId) {
        const ev = evidenceById.get(spot.evidenceId);
        const already = progress.discoveredEvidenceIds.includes(spot.evidenceId);
        if (!already) {
          progress.discoveredEvidenceIds.push(spot.evidenceId);
          discoveredName = ev?.name;
          newlyUnlocked = true;
        }
        if (ev) {
          obsEvEl.hidden = false;
          const badge = document.createElement("span");
          badge.className = already ? "ob-badge ob-tone--success" : "ob-badge ob-tone--success ob-evidence-award";
          badge.textContent = already ? root.dataset.alreadyCollectedLabel : root.dataset.collectedLabel;
          const title = document.createElement("strong");
          title.textContent = ev.name;
          const link = document.createElement("a");
          link.className = "engine-action engine-action--primary";
          link.href = `${data.evidenceUrlPrefix}${encodeURIComponent(ev.key)}`;
          link.textContent = root.dataset.inspectLabel;
          obsEvEl.append(badge, title, link);
        }
      }

      if (applyTriggeredEffects(0, spot.id, data.effects, progress)) newlyUnlocked = true;
      if (recomputeDerivedUnlocks(progress, {
        conditionGroups: data.conditionGroups,
        effects: data.effects,
        evidence: data.evidenceIndex,
        objectives: data.objectives
      })) newlyUnlocked = true;

      saveCaseProgress(progress);
      const discovered = progress.discoveredEvidenceIds.length > previousEvidenceCount;
      updateDiscoveryBadge();
      renderLocationTabs();
      renderHotspots(discovered ? spot.id : null);
      if (newlyUnlocked || discovered) {
        const message = discoveredName
          ? `${root.dataset.collectedLabel} — ${discoveredName}`
          : root.dataset.unlockNotice;
        showLive(root, message, discovered);
      }
    }

    function selectLocation(loc) {
      if (!canEnter(loc)) return;
      const changedLocation = activeLocation && activeLocation.id !== loc.id;
      activeLocation = loc;
      stageContainer.hidden = false;
      selectedHotspotId = null;
      if (!progress.visitedLocationIds.includes(loc.id)) {
        progress.visitedLocationIds.push(loc.id);
      }
      recomputeDerivedUnlocks(progress, {
        conditionGroups: data.conditionGroups,
        effects: data.effects,
        evidence: data.evidenceIndex,
        objectives: data.objectives
      });
      progress.lastRoute = `${pathBase}/Cases/${data.slug}/Scenes/${loc.key}`;
      saveCaseProgress(progress);

      locTitleEl.textContent = loc.title;
      locDescEl.textContent = loc.description || "";
      obsLabelEl.textContent = root.dataset.observationHeading;
      obsTextEl.textContent = root.dataset.observationPrompt;
      obsEvEl.replaceChildren();
      obsEvEl.hidden = true;
      stage.reset();
      showCaseImage(stage.image, data, loc.mediaId, loc.alt || loc.title, null, stage.setImageStatus);
      renderLocationTabs();
      renderHotspots();
      updateDiscoveryBadge();
      if (changedLocation) document.dispatchEvent(new CustomEvent("obscura:sound", { detail: "door" }));
    }

    renderLocationTabs();
    updateDiscoveryBadge();
    if (requestedLocation && !canEnter(requestedLocation)) {
      showNotice(root, root.dataset.lockedMessage);
    } else {
      const firstLocation = requestedLocation ?? data.locations.find(canEnter);
      if (firstLocation) selectLocation(firstLocation);
      else showNotice(root, root.dataset.lockedMessage);
    }
  }

  function setupCaseMap() {
    const root = document.querySelector("[data-ob-case-map]");
    if (!root) return;

    const data = JSON.parse(root.dataset.obPayload);
    const loaded = loadCaseProgress(data.caseId, data.slug, data.revision);
    const progress = loaded.progress;
    showRecovery(root, loaded);
    recomputeDerivedUnlocks(progress, {
      conditionGroups: data.conditionGroups, effects: data.effects, evidence: data.evidence, objectives: data.objectives
    });
    progress.lastRoute = `${pathBase}/Cases/${data.slug}/Map`;
    saveCaseProgress(progress);

    const pinsEl = root.querySelector("[data-ob-map-pins]");
    const listEl = root.querySelector("[data-ob-map-list]");

    pinsEl?.replaceChildren();
    listEl?.replaceChildren();

    let mapNumber = 0;
    for (const loc of data.locations) {
      const accessible = isLocationAccessible(loc, data.conditionGroups, progress);
      const visited = progress.visitedLocationIds.includes(loc.id);
      const statusText = !accessible ? root.dataset.labelLocked : (visited ? root.dataset.labelVisited : root.dataset.labelAccessible);
      const tone = !accessible ? "ob-tone--danger" : (visited ? "ob-tone--success" : "ob-tone--info");
      const url = `${data.scenesUrlPrefix}${encodeURIComponent(loc.key)}`;

      const hasPin = pinsEl && loc.mapX != null && loc.mapY != null;
      const pinNumber = hasPin ? String(++mapNumber) : "";
      if (hasPin) {
        const pin = document.createElement(accessible ? "a" : "span");
        pin.className = `ob-stage-pin ob-stage-pin--map ${accessible ? "" : "is-locked"} ${visited ? "is-collected" : ""}`;
        pin.style.left = `${Number(loc.mapX) * 100}%`;
        pin.style.top = `${Number(loc.mapY) * 100}%`;
        pin.textContent = pinNumber;
        pin.setAttribute("aria-label", `${pinNumber} — ${loc.title} — ${statusText}`);
        pin.title = `${loc.title} — ${statusText}`;
        if (accessible) pin.setAttribute("href", url);
        else pin.setAttribute("role", "img");
        pinsEl.appendChild(pin);
      }

      if (listEl) {
        const card = document.createElement("article");
        card.className = `engine-map-location ${accessible ? "" : "is-locked"}`;
        if (accessible && loc.mediaId) {
          const image = document.createElement("img");
          image.className = "engine-map-location__image";
          image.alt = "";
          image.loading = "lazy";
          image.decoding = "async";
          image.src = data.mediaUrlPrefix + loc.mediaId;
          image.addEventListener("error", () => image.remove(), { once: true });
          card.appendChild(image);
        }
        const head = document.createElement("div");
        head.className = "engine-map-location__heading";
        const h3 = document.createElement("h3");
        h3.textContent = loc.title;
        if (hasPin) {
          const number = document.createElement("bdi");
          number.className = "engine-map-location__number";
          number.textContent = pinNumber;
          head.appendChild(number);
        }
        const badge = document.createElement("span");
        badge.className = `ob-badge ${tone}`;
        badge.textContent = statusText;
        head.append(h3, badge);

        const desc = document.createElement("p");
        desc.className = "ob-muted";
        desc.textContent = accessible ? loc.description || "" : "";
        card.appendChild(head);
        if (desc.textContent) card.appendChild(desc);

        if (accessible) {
          const link = document.createElement("a");
          link.className = "engine-action";
          link.href = url;
          link.textContent = root.dataset.enterLabel;
          link.setAttribute("aria-label", `${root.dataset.enterLabel} — ${loc.title}`);
          card.appendChild(link);
        }
        listEl.appendChild(card);
      }
    }
  }

  function setupEvidenceViewer() {
    const root = document.querySelector("[data-ob-evidence-viewer]");
    if (!root) return;

    const data = JSON.parse(root.dataset.obPayload);
    const startingEvidenceIds = data.evidence.filter(e => e.startsAvailable && !e.conditionGroupId).map(e => e.id);
    const loaded = loadCaseProgress(data.caseId, data.slug, data.revision, { startingEvidenceIds });
    const progress = loaded.progress;
    showRecovery(root, loaded);

    const evidenceRules = {
      conditionGroups: data.conditionGroups,
      effects: data.effects,
      evidence: data.evidence,
      objectives: data.objectives
    };
    recomputeDerivedUnlocks(progress, evidenceRules);

    const emptyEl = root.querySelector("[data-ob-ev-empty]");
    const mainEl = root.querySelector("[data-ob-ev-main]");
    const countBadge = root.querySelector("[data-ob-ev-count-badge]");
    const discoveryMeter = root.querySelector("[data-ob-discovery-meter]");
    const inventoryList = root.querySelector("[data-ob-inventory-list]");
    const titleEl = root.querySelector("[data-ob-ev-title]");
    const descEl = root.querySelector("[data-ob-ev-desc]");
    const pageTabsEl = root.querySelector("[data-ob-page-tabs]");
    const pageIndicatorEl = root.querySelector("[data-ob-page-indicator]");
    const prevPageBtn = root.querySelector("[data-ob-page-prev]");
    const nextPageBtn = root.querySelector("[data-ob-page-next]");
    const pinsEl = root.querySelector("[data-ob-stage-pins]");
    const markerMenu = root.querySelector("[data-ob-detail-marker-menu]");
    const markerList = root.querySelector("[data-ob-detail-marker-list]");
    const discoveryPanel = root.querySelector("[data-ob-linked-discoveries]");
    const discoveryList = root.querySelector("[data-ob-linked-discovery-list]");
    const flashlightMask = root.querySelector("[data-ob-flashlight-mask]");
    const uvOverlay = root.querySelector("[data-ob-uv-overlay]");
    const uvHint = root.querySelector("[data-ob-uv-hint]");
    const toolButtons = [...root.querySelectorAll("[data-ob-tool]")];
    const compareLink = root.querySelector("[data-ob-compare-link]");
    const detailLabelEl = root.querySelector("[data-ob-detail-label]");
    const detailTextEl = root.querySelector("[data-ob-detail-text]");
    const detailWarnEl = root.querySelector("[data-ob-detail-warning]");
    const cropPreviewEl = root.querySelector("[data-ob-crop-preview]");
    const transPanel = root.querySelector("[data-ob-transcription-panel]");
    const transBody = root.querySelector("[data-ob-transcription-body]");

    let activeEvidence = null;
    let activePageIndex = 0;
    let activeTool = 0;
    let activeDetail = null;
    let evidenceSigningOut = false;
    document.addEventListener("obscura:signing-out", () => {
      evidenceSigningOut = true;
      discoveryPanel.hidden = true;
      discoveryList.replaceChildren();
    });

    function syncEvidenceProgress() {
      Object.assign(progress, loadCaseProgress(data.caseId, data.slug, data.revision, { startingEvidenceIds }).progress);
      recomputeDerivedUnlocks(progress, evidenceRules);
    }

    // An All group binds multiple inspections to an authored, readable detail.
    const linkedGroups = new Set(data.conditionGroups.filter(group => group.mode === 0
      && new Set(group.conditions.filter(condition => condition.kind === 1 && condition.evidenceDetailId)
        .map(condition => condition.evidenceDetailId)).size >= 2).map(group => group.id));
    const linkedTargets = new Set(data.effects
      .filter(effect => effect.trigger === 6 && effect.target === 1 && linkedGroups.has(effect.conditionGroupId))
      .map(effect => effect.conditionGroupId + ":" + effect.evidenceDetailId));
    const linkedDiscoveries = data.evidence.flatMap(evidence => evidence.pages.flatMap(page => page.details
      .filter(detail => detail.requiredTool === 0 && detail.conditionGroupId
        && linkedTargets.has(detail.conditionGroupId + ":" + detail.id))
      .map(detail => ({ detail, evidenceId: evidence.id }))));

    function unlockedDiscoveries() {
      return linkedDiscoveries.filter(({ detail, evidenceId }) => progress.discoveredEvidenceIds.includes(evidenceId)
        && progress.unlockedDetailIds.includes(detail.id)
        && isConditionGroupSatisfied(detail.conditionGroupId, data.conditionGroups, progress));
    }

    function renderDiscoveries(discoveries = unlockedDiscoveries(), recentlyUnlocked = new Set()) {
      discoveryPanel.hidden = discoveries.length === 0;
      discoveryList.replaceChildren(...discoveries.map(({ detail }) => {
        const note = document.createElement("article");
        note.className = "engine-discovery-note";
        note.classList.toggle("is-revealed", recentlyUnlocked.has(detail.id));
        const heading = document.createElement("h4");
        heading.textContent = detail.label;
        const message = document.createElement("p");
        message.textContent = detail.description;
        note.append(heading, message);
        return note;
      }));
    }

    const toolNames = {
      0: root.dataset.toolNone,
      1: root.dataset.toolMagnifier,
      2: root.dataset.toolFlashlight,
      4: root.dataset.toolUltraviolet,
      8: root.dataset.toolScanner
    };

    const stage = createInteractiveStage(root.querySelector("[data-ob-stage-container]"), {
      allowRotate: true,
      enableParallax: false,
      expandLabel: root.dataset.expandLabel,
      collapseLabel: root.dataset.collapseLabel,
      onPointerMove: (x, y, w, h) => {
        if (activeTool === 2 && flashlightMask) {
          flashlightMask.style.setProperty("--fl-x", `${(x / (w || 1)) * 100}%`);
          flashlightMask.style.setProperty("--fl-y", `${(y / (h || 1)) * 100}%`);
        }
      }
    });

    function discoveredItems() {
      return data.evidence.filter(e => progress.discoveredEvidenceIds.includes(e.id));
    }

    function applyToolVisuals() {
      const page = activeEvidence?.pages?.[activePageIndex];
      const mask = page?.supportedTools ?? 0;

      for (const btn of toolButtons) {
        const bit = Number(btn.dataset.obTool);
        const supported = bit === 0 || (mask & bit) === bit;
        btn.disabled = !supported;
        btn.title = supported ? "" : root.dataset.toolUnsupported;
        if (!supported && activeTool === bit) activeTool = 0;
        btn.setAttribute("aria-pressed", String(activeTool === bit));
      }

      if (flashlightMask) flashlightMask.hidden = activeTool !== 2;
      if (uvOverlay) uvOverlay.hidden = activeTool !== 4;
      if (uvHint) uvHint.hidden = activeTool !== 4;

      if (transPanel && transBody) {
        transPanel.hidden = activeTool !== 8;
        if (activeTool === 8) {
          transBody.textContent = page?.transcription || root.dataset.transcriptionEmpty;
        }
      }

      if (activeTool === 1) {
        const detail = page?.details.find(item => item.requiredTool === 1
          && isDetailVisible(item, data.conditionGroups, progress));
        // Center a usable pin so enabling the magnifier doesn't move it outside the clipped image.
        if (detail) {
          stage.focusPoint(Number(detail.x), Number(detail.y), 2.25);
        } else if (stage.getState().scale < 2) {
          stage.setScale(2.25);
        }
      }

      if (activeDetail?.requiredTool && activeDetail.requiredTool !== activeTool) {
        clearDetail();
      }
      renderDetails();
    }

    function clearCropPreview() {
      const previousImage = cropPreviewEl.querySelector("img");
      if (previousImage) releaseImage(previousImage);
      cropPreviewEl.replaceChildren();
      cropPreviewEl.hidden = true;
    }

    function clearDetail() {
      activeDetail = null;
      detailLabelEl.textContent = activeEvidence?.name || "";
      detailTextEl.textContent = root.dataset.detailPrompt;
      detailWarnEl.hidden = true;
      clearCropPreview();
    }

    function showCropImageStatus(status) {
      if (status !== "error") return;
      clearCropPreview();
      detailWarnEl.textContent = root.dataset.imageUnavailable;
      detailWarnEl.hidden = false;
    }

    function renderCropPreview(detail, page) {
      clearCropPreview();
      if (detail.detailMediaId) {
        const img = document.createElement("img");
        cropPreviewEl.appendChild(img);
        cropPreviewEl.hidden = false;
        const inspection = detail.needsInspection
          ? { pageId: page.id, detailId: detail.id, tool: detail.requiredTool }
          : null;
        showCaseImage(img, data, detail.detailMediaId, detail.detailMediaAlt || detail.label, inspection, showCropImageStatus);
        return;
      }

      if (!page?.mediaId) {
        cropPreviewEl.hidden = true;
        return;
      }

      const crop = computeCropBox(detail);
      const wrap = document.createElement("div");
      wrap.className = "ob-crop-window";
      const img = document.createElement("img");
      img.style.width = `${(1 / crop.width) * 100}%`;
      img.style.height = `${(1 / crop.height) * 100}%`;
      img.style.transform = `translate(${-crop.x * 100}%, ${-crop.y * 100}%)`;
      img.addEventListener("load", () => {
        wrap.style.aspectRatio = `${img.naturalWidth * crop.width} / ${img.naturalHeight * crop.height}`;
      }, { once: true });
      wrap.appendChild(img);
      cropPreviewEl.appendChild(wrap);
      cropPreviewEl.hidden = false;
      const inspection = page.needsInspection ? { pageId: page.id, tool: 0 } : null;
      showCaseImage(img, data, page.mediaId, detail.label, inspection, showCropImageStatus);
    }

    function renderDetails(discoveredAt = null) {
      const focusKey = pinsEl.contains(document.activeElement) ? document.activeElement.dataset.focusKey : null;
      const listFocus = markerList.contains(document.activeElement) ? document.activeElement.dataset.focusKey : null;
      pinsEl.replaceChildren();
      markerList.replaceChildren();
      markerMenu.hidden = true;
      const page = activeEvidence?.pages?.[activePageIndex];
      if (!page) return;

      for (const detail of page.details) {
        if (!isDetailVisible(detail, data.conditionGroups, progress)) continue;
        // Author-configured UV details are revealed only when UV tool is active.
        if (detail.requiredTool === 4 && activeTool !== 4) continue;

        const selected = activeDetail?.id === detail.id;
        const collected = progress.inspectedDetailIds.includes(detail.id);
        const done = collected ? root.dataset.detailInspected : "";
        const open = () => inspectDetail(detail, page);
        const pin = createInspectMarker(detail.id, detail.x, detail.y,
          done ? `${detail.label} — ${done}` : detail.label, selected, collected, open);
        pin.classList.toggle("has-discovery-pulse", detail.id === discoveredAt);
        if (detail.requiredTool === 4) pin.classList.add("ob-stage-pin--uv");
        pinsEl.appendChild(pin);
        markerList.appendChild(createMarkerChoice(detail.id, detail.label, selected, done, open));
      }
      markerMenu.hidden = markerList.childElementCount === 0;
      keepButtonFocus(pinsEl, focusKey);
      keepButtonFocus(markerList, listFocus);
    }

    function inspectDetail(detail, page) {
      if (evidenceSigningOut) return;
      detailWarnEl.hidden = true;

      if (detail.requiredTool && detail.requiredTool !== 0 && activeTool !== detail.requiredTool) {
        const neededName = toolNames[detail.requiredTool] || "";
        detailWarnEl.textContent = (root.dataset.toolRequiredTemplate || "").replace("{tool}", neededName);
        detailWarnEl.hidden = false;
        return;
      }

      // Preserve the latest progress if the investigator uses the viewer in two tabs.
      syncEvidenceProgress();
      if (!progress.discoveredEvidenceIds.includes(activeEvidence?.id)
        || !isDetailVisible(detail, data.conditionGroups, progress)) return;
      const previousDiscoveries = new Set(unlockedDiscoveries().map(item => item.detail.id));

      stage.focusPoint(Number(detail.x), Number(detail.y), 2.1);
      activeDetail = detail;
      detailLabelEl.textContent = detail.label;
      detailTextEl.textContent = detail.description;
      renderCropPreview(detail, page);

      const previousEvidenceCount = progress.discoveredEvidenceIds.length;
      let newlyUnlocked = false;
      if (!progress.inspectedDetailIds.includes(detail.id)) {
        progress.inspectedDetailIds.push(detail.id);
      }
      if (detail.linkedEvidenceId && !progress.discoveredEvidenceIds.includes(detail.linkedEvidenceId)) {
        progress.discoveredEvidenceIds.push(detail.linkedEvidenceId);
        newlyUnlocked = true;
      }
      if (applyTriggeredEffects(1, detail.id, data.effects, progress)) newlyUnlocked = true;
      if (recomputeDerivedUnlocks(progress, evidenceRules)) newlyUnlocked = true;

      progress.lastRoute = `${pathBase}/Cases/${data.slug}/Evidence/${activeEvidence.key}`;
      if (!saveCaseProgress(progress)) {
        syncEvidenceProgress();
        showLive(root, root.dataset.progressSaveError);
        return;
      }
      const discovered = progress.discoveredEvidenceIds.length > previousEvidenceCount;
      renderInventory();
      renderDetails(discovered ? detail.id : null);
      const currentDiscoveries = unlockedDiscoveries();
      const newDiscoveries = currentDiscoveries.filter(item => !previousDiscoveries.has(item.detail.id));
      renderDiscoveries(currentDiscoveries, new Set(newDiscoveries.map(item => item.detail.id)));
      if (newDiscoveries.length) {
        showLive(root, root.dataset.discoveryNotice.replace("{title}", () => newDiscoveries[0].detail.label), true);
      } else {
        showLive(root, newlyUnlocked ? root.dataset.unlockNotice : root.dataset.detailInspected, discovered);
      }
    }

    function turnPage(index) {
      if (index === activePageIndex || index < 0 || index >= (activeEvidence?.pages?.length ?? 0)) return;
      activePageIndex = index;
      activeTool = 0;
      renderPage();
      document.dispatchEvent(new CustomEvent("obscura:sound", { detail: "paper" }));
    }

    function renderPage() {
      const pages = activeEvidence?.pages || [];
      if (activePageIndex < 0 || activePageIndex >= pages.length) activePageIndex = 0;
      const page = pages[activePageIndex];

      const focusKey = pageTabsEl.contains(document.activeElement) ? document.activeElement.dataset.focusKey : null;
      pageTabsEl.replaceChildren();
      pages.forEach((p, idx) => {
        const btn = document.createElement("button");
        btn.type = "button";
        btn.className = "engine-action";
        btn.dataset.focusKey = p.id;
        btn.setAttribute("aria-pressed", String(idx === activePageIndex));
        btn.textContent = `${idx + 1}. ${p.role}`;
        btn.addEventListener("click", () => turnPage(idx));
        pageTabsEl.appendChild(btn);
      });
      keepButtonFocus(pageTabsEl, focusKey);

      if (pageIndicatorEl) pageIndicatorEl.textContent = pages.length ? `${activePageIndex + 1} / ${pages.length}` : "0 / 0";
      if (prevPageBtn) prevPageBtn.disabled = activePageIndex <= 0;
      if (nextPageBtn) nextPageBtn.disabled = activePageIndex >= pages.length - 1;

      stage.reset();
      clearDetail();
      const inspection = page?.needsInspection ? { pageId: page.id, tool: 0 } : null;
      showCaseImage(stage.image, data, page?.mediaId, page?.alt || activeEvidence?.name, inspection, stage.setImageStatus);

      applyToolVisuals();
    }

    function selectEvidence(ev) {
      if (evidenceSigningOut) return;
      syncEvidenceProgress();
      if (!progress.discoveredEvidenceIds.includes(ev.id)) {
        renderInventory();
        renderDiscoveries();
        return;
      }
      activeEvidence = ev;
      activePageIndex = 0;
      activeTool = 0;
      titleEl.textContent = ev.name;
      descEl.textContent = ev.description || "";
      if (compareLink && data.compareUrl) {
        compareLink.setAttribute("href", `${data.compareUrl}?first=${encodeURIComponent(ev.key)}`);
      }
      progress.lastRoute = `${pathBase}/Cases/${data.slug}/Evidence/${ev.key}`;
      saveCaseProgress(progress);
      renderInventory();
      renderDiscoveries();
      renderPage();
    }

    function renderInventory() {
      const items = discoveredItems();
      if (countBadge) countBadge.textContent = `${items.length} / ${data.evidence.length}`;
      updateProgressMeter(discoveryMeter, items.length);

      if (items.length === 0) {
        emptyEl.hidden = false;
        mainEl.hidden = true;
        return;
      }

      emptyEl.hidden = true;
      mainEl.hidden = false;
      const focusKey = inventoryList.contains(document.activeElement) ? document.activeElement.dataset.focusKey : null;
      inventoryList.replaceChildren();

      for (const item of items) {
        const btn = document.createElement("button");
        btn.type = "button";
        btn.dataset.focusKey = item.id;
        btn.className = `ob-inventory-item ${activeEvidence?.id === item.id ? "is-active" : ""}`;
        btn.setAttribute("aria-pressed", String(activeEvidence?.id === item.id));
        if (item.thumbnailMediaId) {
          const img = document.createElement("img");
          img.alt = "";
          img.loading = "lazy";
          img.decoding = "async";
          img.src = data.mediaUrlPrefix + item.thumbnailMediaId;
          img.addEventListener("error", () => img.remove(), { once: true });
          btn.appendChild(img);
        }
        const copy = document.createElement("span");
        copy.className = "engine-inventory-copy";
        const strong = document.createElement("strong");
        strong.textContent = item.name;
        const meta = document.createElement("small");
        meta.className = "ob-muted";
        meta.textContent = item.kind;
        copy.append(strong, meta);
        btn.appendChild(copy);
        btn.addEventListener("click", () => selectEvidence(item));
        inventoryList.appendChild(btn);
      }
      keepButtonFocus(inventoryList, focusKey);
    }

    prevPageBtn?.addEventListener("click", () => turnPage(activePageIndex - 1));
    nextPageBtn?.addEventListener("click", () => turnPage(activePageIndex + 1));

    for (const btn of toolButtons) {
      btn.addEventListener("click", () => {
        const bit = Number(btn.dataset.obTool);
        activeTool = activeTool === bit && bit !== 0 ? 0 : bit;
        applyToolVisuals();
      });
    }

    renderInventory();
    renderDiscoveries();
    const items = discoveredItems();
    if (data.requestedEvidenceKey && !items.some(item => item.key === data.requestedEvidenceKey)) {
      showNotice(root, root.dataset.evidenceLocked);
    }
    if (items.length > 0) {
      const initial = items.find(i => i.key === data.requestedEvidenceKey) || items[0];
      selectEvidence(initial);
    } else {
      progress.lastRoute = `${pathBase}/Cases/${data.slug}/Evidence`;
      saveCaseProgress(progress);
    }
  }

  function setupEvidenceBoard() {
    const root = document.querySelector("[data-ob-evidence-board]");
    if (!root) return;

    const data = JSON.parse(root.dataset.obPayload);
    const startingEvidenceIds = data.evidence.filter(e => e.startsAvailable && !e.conditionGroupId).map(e => e.id);
    const loaded = loadCaseProgress(data.caseId, data.slug, data.revision, { startingEvidenceIds });
    const progress = loaded.progress;
    showRecovery(root, loaded);

    recomputeDerivedUnlocks(progress, {
      conditionGroups: data.conditionGroups,
      effects: data.effects,
      evidence: data.evidence,
      objectives: data.objectives
    });

    progress.lastRoute = `${pathBase}/Cases/${data.slug}/Board`;
    saveCaseProgress(progress);

    const emptyEl = root.querySelector("[data-ob-board-empty]");
    const mainEl = root.querySelector("[data-ob-board-main]");
    const errorEl = root.querySelector("[data-ob-board-error]");
    const viewport = root.querySelector("[data-ob-board-viewport]");
    const extent = root.querySelector("[data-ob-board-extent]");
    const stageEl = root.querySelector("[data-ob-board-stage]");
    const svgEl = root.querySelector("[data-ob-board-lines]");
    const cardsEl = root.querySelector("[data-ob-board-cards]");
    const linkForm = root.querySelector("[data-ob-board-link-form]");
    const fromSel = root.querySelector("[data-ob-board-from]");
    const toSel = root.querySelector("[data-ob-board-to]");
    const noteInput = root.querySelector("[data-ob-board-note]");
    const linksList = root.querySelector("[data-ob-board-links-list]");
    const zoomOut = root.querySelector("[data-ob-board-zoom-out]");
    const zoomIn = root.querySelector("[data-ob-board-zoom-in]");
    const zoomReadout = root.querySelector("[data-ob-board-zoom-readout]");
    const live = root.querySelector("[data-ob-board-selection-notice]");

    const discovered = new Set(progress.discoveredEvidenceIds);
    const items = data.evidence.filter(e => discovered.has(e.id));
    if (!items.length) {
      emptyEl.hidden = false;
      return;
    }

    mainEl.hidden = false;
    const board = progress.board;
    const byId = new Map(items.map(item => [item.id, item]));
    const starting = new Set(startingEvidenceIds);
    const seen = new Set(board.seenIds);
    const newIds = progress.discoveredEvidenceIds.filter(id => byId.has(id) && !seen.has(id) && !starting.has(id));
    const newSet = new Set(newIds);
    const confirmedRuleIds = new Set(progress.confirmedContradictionIds);
    const contradictions = new Map(progress.contradictionResults
      .filter(result => confirmedRuleIds.has(result.ruleId))
      .map(result => [result.evidenceId, result]));
    const cards = new Map();
    const svgNamespace = "http://www.w3.org/2000/svg";
    const inset = 24;
    let threads = [];
    let selectedCardId = null;
    let width = 0;
    let height = 0;
    let zoom = 1;
    let drag = null;
    let dragFrame = 0;
    let signingOut = false;

    function fitZoom() {
      return Math.min(1, viewport.clientWidth / width);
    }

    function resizeExtent() {
      stageEl.style.setProperty("--ob-board-zoom", zoom);
      extent.style.width = Math.ceil(width * zoom) + "px";
      extent.style.height = Math.ceil(height * zoom) + "px";
      zoomReadout.value = Math.round(zoom * 100) + "%";
      zoomOut.disabled = zoom <= Math.min(.55, fitZoom()) + .001;
      zoomIn.disabled = zoom >= 1.8;
    }

    function setZoom(next) {
      const halfWidth = viewport.clientWidth / 2;
      const halfHeight = viewport.clientHeight / 2;
      const centerX = (viewport.scrollLeft + halfWidth) / zoom;
      const centerY = (viewport.scrollTop + halfHeight) / zoom;
      zoom = Math.min(1.8, Math.max(Math.min(.55, fitZoom()), next));
      resizeExtent();
      viewport.scrollTo(centerX * zoom - halfWidth, centerY * zoom - halfHeight);
    }

    function showCard(entry, center = false) {
      const pos = board.positions[entry.card.dataset.boardCard];
      const x = pos.x * zoom;
      const y = pos.y * zoom;
      const cardWidth = entry.width * zoom;
      const cardHeight = entry.height * zoom;
      const left = center ? x - Math.max(0, viewport.clientWidth - cardWidth) / 2
        : Math.min(x, Math.max(viewport.scrollLeft, x + cardWidth - viewport.clientWidth));
      const top = center ? y - Math.max(0, viewport.clientHeight - cardHeight) / 2
        : Math.min(y, Math.max(viewport.scrollTop, y + cardHeight - viewport.clientHeight));
      viewport.scrollTo(left, top);
    }

    function placeCard(entry, x, y) {
      const pos = {
        x: Math.round(Math.max(8, Math.min(width - entry.width - 8, x))),
        y: Math.round(Math.max(8, Math.min(height - entry.height - 8, y)))
      };
      entry.card.style.left = pos.x + "px";
      entry.card.style.top = pos.y + "px";
      board.positions[entry.card.dataset.boardCard] = pos;
    }

    function layoutCards(arrange = false) {
      const entries = [...cards.values()];
      // Keep canvas coordinates stable across viewport sizes and when adding clues.
      const savedWidth = arrange ? 0 : Math.max(0, ...entries.map(entry => {
        const pos = board.positions[entry.card.dataset.boardCard];
        return pos ? pos.x + entry.card.offsetWidth + 8 : 0;
      }));
      width = (!arrange && board.layoutWidth) || Math.min(4096, Math.max(256, viewport.clientWidth, savedWidth));
      board.layoutWidth = width;
      stageEl.style.width = width + "px";
      for (const entry of entries) {
        entry.width = entry.card.offsetWidth;
        entry.height = entry.card.offsetHeight;
        entry.pinY = entry.grip.offsetTop + entry.grip.offsetHeight / 2;
      }

      const cellWidth = Math.max(...entries.map(entry => entry.width)) + 16;
      const cellHeight = Math.max(...entries.map(entry => entry.height)) + inset;
      const columns = Math.max(1, Math.floor((width - inset - 8 + 16) / cellWidth));
      const savedBottom = arrange ? 0 : Math.max(0, ...entries.map(entry => {
        const pos = board.positions[entry.card.dataset.boardCard];
        return pos ? Math.min(200000, Math.max(8, pos.y)) + entry.height : 0;
      }));
      let slot = 0;
      const firstRow = savedBottom + inset;
      for (const entry of entries) {
        const id = entry.card.dataset.boardCard;
        if (arrange || !board.positions[id]) {
          board.positions[id] = { x: inset + slot % columns * cellWidth, y: firstRow + Math.floor(slot / columns) * cellHeight };
          slot++;
        }
      }

      height = Math.max(448, firstRow + Math.ceil(slot / columns) * cellHeight + 100);
      stageEl.style.height = height + "px";
      svgEl.setAttribute("viewBox", "0 0 " + width + " " + height);
      for (const entry of entries) {
        const pos = board.positions[entry.card.dataset.boardCard];
        placeCard(entry, pos.x, Math.min(pos.y, 200000));
      }
      resizeExtent();
      updateThreads();
    }

    function updateThreads(cardId) {
      for (const { fromId, toId, path } of threads) {
        if (cardId && cardId !== fromId && cardId !== toId) continue;
        const from = cards.get(fromId);
        const to = cards.get(toId);
        const fromPos = board.positions[fromId];
        const toPos = board.positions[toId];
        const x1 = fromPos.x + from.width / 2;
        const x2 = toPos.x + to.width / 2;
        const y1 = fromPos.y + from.pinY;
        const y2 = toPos.y + to.pinY;
        const lift = Math.min(80, 36 + Math.abs(x2 - x1) * .18);
        const nearVertical = Math.abs(x2 - x1) < 48;
        const side = (x2 - x1) * .35;
        const bow = Math.min(156, Math.max(x1, width - x1)) * (x1 < width / 2 ? 1 : -1);
        const controlX1 = nearVertical ? x1 + bow : x1 + side;
        const controlX2 = nearVertical ? x2 + bow : x2 - side;
        path.setAttribute("d", ["M", x1, y1, "C",
          controlX1, Math.max(4, y1 - lift), controlX2, Math.max(4, y2 - lift), x2, y2].join(" "));
      }
    }

    function drawLines() {
      threads = board.links.filter(link => cards.has(link.fromId) && cards.has(link.toId)).map(link => {
        const path = document.createElementNS(svgNamespace, "path");
        path.setAttribute("class", "ob-board-line");
        return { fromId: link.fromId, toId: link.toId, path };
      });
      svgEl.replaceChildren(...threads.map(thread => thread.path));
      updateThreads();
    }

    function paintDrag() {
      dragFrame = 0;
      if (!drag) return;
      const bounds = viewport.getBoundingClientRect();
      const x = (drag.x - bounds.left + viewport.scrollLeft - viewport.clientLeft) / zoom;
      const y = (drag.y - bounds.top + viewport.scrollTop - viewport.clientTop) / zoom;
      placeCard(drag.entry, x - drag.offsetX, y - drag.offsetY);
      updateThreads(drag.entry.card.dataset.boardCard);
    }

    function bindCardMovement(entry) {
      const { card, grip } = entry;
      const id = card.dataset.boardCard;
      card.addEventListener("keydown", event => {
        if (event.target !== card || drag) return;
        const movement = { ArrowLeft: [-24, 0], ArrowRight: [24, 0], ArrowUp: [0, -24], ArrowDown: [0, 24] }[event.key];
        if (!Array.isArray(movement)) return;
        event.preventDefault();
        const { x, y } = board.positions[id];
        placeCard(entry, x + movement[0], y + movement[1]);
        updateThreads(id);
        showCard(entry);
        const position = board.positions[id];
        const saved = saveBoard();
        if (saved && (x !== position.x || y !== position.y)) {
          document.dispatchEvent(new CustomEvent("obscura:sound", { detail: "file" }));
        }
      });
      card.addEventListener("pointerdown", event => {
        if (drag || event.button !== 0 || event.target.closest("button, a")) return;
        // The grip reserves touch dragging. The rest of the card can scroll the board.
        if (event.pointerType !== "mouse" && !grip.contains(event.target)) return;
        const bounds = card.getBoundingClientRect();
        drag = {
          entry, id: event.pointerId, start: board.positions[id],
          x: event.clientX, y: event.clientY,
          offsetX: (event.clientX - bounds.left) / zoom,
          offsetY: (event.clientY - bounds.top) / zoom
        };
        card.setPointerCapture(event.pointerId);
        card.classList.add("is-dragging");
      });
      card.addEventListener("pointermove", event => {
        if (drag?.id !== event.pointerId) return;
        drag.x = event.clientX;
        drag.y = event.clientY;
        if (!dragFrame) dragFrame = requestAnimationFrame(paintDrag);
      });
      const finishDrag = event => {
        if (drag?.id !== event.pointerId) return;
        cancelAnimationFrame(dragFrame);
        const { start } = drag;
        if (event.type === "pointerup") {
          drag.x = event.clientX;
          drag.y = event.clientY;
        }
        paintDrag();
        drag = null;
        card.classList.remove("is-dragging");
        const pos = board.positions[id];
        if (start.x !== pos.x || start.y !== pos.y) {
          const saved = saveBoard();
          if (saved && event.type === "pointerup") document.dispatchEvent(new CustomEvent("obscura:sound", { detail: "file" }));
        }
      };
      card.addEventListener("pointerup", finishDrag);
      card.addEventListener("pointercancel", finishDrag);
      card.addEventListener("lostpointercapture", finishDrag);
    }

    function addOrUpdateLink(fromId, toId, noteText) {
      errorEl.hidden = true;
      if (!byId.has(fromId) || !byId.has(toId) || fromId === toId) {
        errorEl.textContent = root.dataset.distinctError;
        errorEl.hidden = false;
        return false;
      }

      const existing = board.links.find(l =>
        (l.fromId === fromId && l.toId === toId) || (l.fromId === toId && l.toId === fromId));
      if (existing) {
        if (noteText !== undefined) existing.note = noteText.trim().slice(0, 200);
      } else {
        if (board.links.length >= 120) {
          errorEl.textContent = root.dataset.linkLimit;
          errorEl.hidden = false;
          return false;
        }
        board.links.push({
          id: `${fromId}:${toId}`,
          fromId,
          toId,
          note: (noteText || "").trim().slice(0, 200)
        });
      }
      saveBoard();
      renderLinksList();
      drawLines();
      return true;
    }

    function saveBoard() {
      if (signingOut) return false;
      const { progress: latest } = loadCaseProgress(data.caseId, data.slug, data.revision, { startingEvidenceIds });
      latest.board = board;
      if (saveCaseProgress(latest)) {
        errorEl.hidden = true;
        return true;
      }
      errorEl.textContent = root.dataset.saveError;
      errorEl.hidden = false;
      return false;
    }

    function renderSelects() {
      fromSel.replaceChildren();
      toSel.replaceChildren();
      for (const item of items) {
        const o1 = document.createElement("option");
        o1.value = item.id;
        o1.textContent = item.name;
        const o2 = o1.cloneNode(true);
        fromSel.appendChild(o1);
        toSel.appendChild(o2);
      }
      if (items.length >= 2) toSel.selectedIndex = 1;
      linkForm.querySelector("button[type='submit']").disabled = items.length < 2;
    }

    function renderLinksList() {
      linksList.replaceChildren();
      const validLinks = board.links.filter(l => byId.has(l.fromId) && byId.has(l.toId));
      if (validLinks.length === 0) {
        const p = document.createElement("p");
        p.className = "ob-muted";
        p.textContent = root.dataset.noLinks;
        linksList.appendChild(p);
        return;
      }

      for (const link of validLinks) {
        const row = document.createElement("article");
        row.className = "ob-board-link-row";
        const title = document.createElement("strong");
        title.textContent = `${byId.get(link.fromId).name} ↔ ${byId.get(link.toId).name}`;

        const input = document.createElement("input");
        input.type = "text";
        input.maxLength = 200;
        input.value = link.note || "";
        input.placeholder = root.dataset.notePlaceholder;
        input.setAttribute("aria-label", `${root.dataset.notePlaceholder} — ${title.textContent}`);

        const actions = document.createElement("div");
        actions.className = "ob-actions";
        const saveBtn = document.createElement("button");
        saveBtn.type = "button";
        saveBtn.className = "engine-action";
        saveBtn.textContent = root.dataset.saveNoteLabel;
        saveBtn.addEventListener("click", () => {
          link.note = input.value.trim().slice(0, 200);
          saveBoard();
        });

        const delBtn = document.createElement("button");
        delBtn.type = "button";
        delBtn.className = "engine-action engine-action--remove";
        delBtn.textContent = root.dataset.unlinkLabel;
        delBtn.setAttribute('aria-label', root.dataset.unlinkLabel + ' — ' + title.textContent);
        delBtn.addEventListener("click", () => {
          board.links = board.links.filter(l => l.id !== link.id);
          saveBoard();
          renderLinksList();
          drawLines();
          fromSel.focus();
        });

        actions.append(saveBtn, delBtn);
        row.append(title, input, actions);
        linksList.appendChild(row);
      }
    }

    function updateCardControls() {
      for (const [id, { card, markBtn, selectBtn }] of cards) {
        const marked = board.markedIds.includes(id);
        const selected = selectedCardId === id;
        card.classList.toggle("is-important", marked);
        card.classList.toggle("is-selected", selected);
        markBtn.setAttribute("aria-pressed", String(marked));
        markBtn.setAttribute("aria-label", root.dataset.markLabel + " — " + byId.get(id).name);
        markBtn.textContent = marked ? root.dataset.unmarkLabel : root.dataset.markLabel;
        const label = selected ? root.dataset.selectedLabel : selectedCardId ? root.dataset.linkTargetLabel : root.dataset.selectLabel;
        selectBtn.setAttribute("aria-pressed", String(selected));
        selectBtn.setAttribute("aria-label", label + " — " + byId.get(id).name);
        selectBtn.textContent = label;
      }
    }

    function renderCards() {
      for (const item of items) {
        const card = document.createElement("article");
        card.className = "ob-board-card";
        card.dataset.boardCard = item.id;
        card.dir = document.documentElement.dir || "ltr";
        card.tabIndex = 0;
        card.setAttribute("aria-label", item.name + " — " + root.dataset.moveLabel);

        const grip = document.createElement("span");
        grip.className = "engine-board-grip";
        grip.setAttribute("aria-hidden", "true");
        card.appendChild(grip);

        if (item.thumbnailMediaId) {
          const img = document.createElement("img");
          img.src = data.mediaUrlPrefix + item.thumbnailMediaId;
          img.alt = item.thumbnailAlt || item.name;
          img.draggable = false;
          img.loading = "lazy";
          card.appendChild(img);
        }

        const heading = document.createElement("h3");
        heading.textContent = item.name;
        const kind = document.createElement("small");
        kind.className = "ob-muted";
        kind.textContent = item.kind;
        card.append(heading, kind);

        if (newSet.has(item.id)) {
          const badge = document.createElement("span");
          badge.className = "ob-board-badge ob-board-badge--new";
          badge.textContent = root.dataset.newLabel;
          card.appendChild(badge);
        }
        const status = document.createElement("div");
        status.className = "ob-board-card__status";
        const confirmed = contradictions.get(item.id);
        if (confirmed) {
          const badge = document.createElement("a");
          badge.className = "ob-board-badge ob-board-badge--contradiction";
          badge.textContent = root.dataset.contradictionLabel;
          const url = new URL(data.contradictionsUrl, location.href);
          url.searchParams.set("question", confirmed.questionId);
          badge.href = url.href;
          status.appendChild(badge);
          card.classList.add("has-contradiction");
        }
        card.appendChild(status);

        const actions = document.createElement("div");
        actions.className = "ob-actions";
        const markBtn = document.createElement("button");
        markBtn.type = "button";
        markBtn.className = "ob-board-mini-btn";
        markBtn.dataset.cardAction = "mark";
        markBtn.addEventListener("click", () => {
          board.markedIds = board.markedIds.includes(item.id)
            ? board.markedIds.filter(id => id !== item.id)
            : [...board.markedIds, item.id];
          updateCardControls();
          saveBoard();
        });

        const selectBtn = document.createElement("button");
        selectBtn.type = "button";
        selectBtn.disabled = items.length < 2;
        selectBtn.className = "ob-board-mini-btn";
        selectBtn.dataset.cardAction = "link";
        selectBtn.addEventListener("click", () => {
          if (!selectedCardId) {
            selectedCardId = item.id;
            live.textContent = root.dataset.selectedNotice.replace("{name}", () => item.name);
          } else if (selectedCardId === item.id) {
            selectedCardId = null;
            live.textContent = "";
          } else {
            if (addOrUpdateLink(selectedCardId, item.id)) live.textContent = root.dataset.linkedNotice;
            selectedCardId = null;
          }
          updateCardControls();
        });

        const openLink = document.createElement("a");
        openLink.className = "ob-board-mini-btn";
        openLink.dataset.cardAction = "open";
        openLink.href = data.evidenceUrlPrefix + encodeURIComponent(item.key);
        openLink.textContent = root.dataset.openViewerLabel;

        actions.append(markBtn, selectBtn, openLink);
        card.appendChild(actions);
        cardsEl.appendChild(card);
        const entry = { card, grip, markBtn, selectBtn };
        cards.set(item.id, entry);
        bindCardMovement(entry);
      }
      updateCardControls();
    }

    linkForm.addEventListener("submit", event => {
      event.preventDefault();
      if (!addOrUpdateLink(fromSel.value, toSel.value, noteInput.value)) return;
      noteInput.value = "";
      selectedCardId = null;
      live.textContent = root.dataset.linkedNotice;
      updateCardControls();
    });

    root.addEventListener("keydown", event => {
      if (event.key !== "Escape" || !selectedCardId) return;
      selectedCardId = null;
      live.textContent = "";
      updateCardControls();
    });
    zoomOut.addEventListener("click", () => setZoom(zoom / 1.2));
    zoomIn.addEventListener("click", () => setZoom(zoom * 1.2));
    root.querySelector("[data-ob-board-fit]").addEventListener("click", () => setZoom(fitZoom()));
    root.querySelector("[data-ob-board-arrange]").addEventListener("click", () => {
      layoutCards(true);
      setZoom(1);
      viewport.scrollTo(0, 0);
      saveBoard();
    });
    document.addEventListener("obscura:signing-out", () => {
      signingOut = true;
      drag = null;
      cancelAnimationFrame(dragFrame);
    }, { once: true });

    renderSelects();
    renderCards();
    layoutCards();
    drawLines();
    renderLinksList();

    if (typeof ResizeObserver === "function") {
      new ResizeObserver(resizeExtent).observe(viewport);
    }
    if (newIds.length) {
      const reveal = new IntersectionObserver(entries => {
        for (const entry of entries) {
          if (!entry.isIntersecting || !entry.intersectionRatio) continue;
          entry.target.classList.add("is-new-evidence");
          reveal.unobserve(entry.target);
        }
      }, { threshold: .15 });
      for (const id of newIds) reveal.observe(cards.get(id).card);
      const notice = root.querySelector("[data-ob-board-discovery]");
      root.querySelector("[data-ob-board-discovery-label]").textContent = root.dataset.newNotice.replace("{count}", newIds.length);
      notice.hidden = false;
      root.querySelector("[data-ob-board-show-new]").addEventListener("click", () => {
        const entry = cards.get(newIds.at(-1));
        entry.card.focus({ preventScroll: true });
        showCard(entry, true);
      });
    }
    board.seenIds = [...new Set([...board.seenIds, ...items.map(item => item.id)])];
    saveBoard();
  }


  setupSceneExplorer();
  setupCaseMap();
  setupEvidenceViewer();
  setupEvidenceBoard();
}
