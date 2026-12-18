const csrfToken = document.querySelector('meta[name="ob-csrf-token"]')?.getAttribute("content") ?? "";

function clamp01(value) {
  const num = Number(value);
  if (!Number.isFinite(num)) return 0;
  return Math.min(1, Math.max(0, Math.round(num * 10000) / 10000));
}

function updateRevisionAcrossPage(newRevision) {
  if (!newRevision) return;
  for (const el of document.querySelectorAll("[data-ob-revision-display]")) {
    el.textContent = String(newRevision);
  }
  for (const input of document.querySelectorAll("[data-ob-revision-input]")) {
    input.value = String(newRevision);
  }
}

function showLiveFeedback(message, isError = false) {
  const box = document.getElementById("ob-studio-live-feedback");
  if (!box) return;
  box.hidden = false;
  box.className = `ob-alert ${isError ? "ob-tone--danger" : "ob-tone--success"}`;
  box.setAttribute("role", isError ? "alert" : "status");
  box.textContent = message;
}

async function postAjaxForm(form) {
  const body = new FormData(form);
  const response = await fetch(form.action, {
    method: "POST",
    headers: {
      "X-Requested-With": "XMLHttpRequest",
      ...(csrfToken ? { RequestVerificationToken: csrfToken } : {})
    },
    body
  });
  const payload = await response.json().catch(() => null);
  if (!response.ok || !payload?.ok) {
    throw new Error(payload?.error || `HTTP ${response.status}`);
  }
  updateRevisionAcrossPage(payload.revision);
  return payload;
}

function setupConfirmDeleteDialogs() {
  const dialog = document.getElementById("ob-confirm-dialog");
  const messageEl = document.getElementById("ob-confirm-message");
  const acceptBtn = document.getElementById("ob-confirm-accept");
  const cancelBtn = document.getElementById("ob-confirm-cancel");
  let pendingForm = null;

  if (!dialog || typeof dialog.showModal !== "function") {
    document.addEventListener("submit", event => {
      const form = event.target;
      const msg = form?.dataset?.obConfirmMessage;
      if (msg && !window.confirm(msg)) {
        event.preventDefault();
        event.stopImmediatePropagation();
      }
    }, true);
    return;
  }

  cancelBtn?.addEventListener("click", () => {
    pendingForm = null;
    dialog.close();
  });

  acceptBtn?.addEventListener("click", () => {
    const form = pendingForm;
    pendingForm = null;
    dialog.close();
    if (form) {
      form.dataset.obConfirmed = "true";
      form.requestSubmit();
    }
  });

  document.addEventListener("submit", event => {
    const form = event.target;
    const msg = form?.dataset?.obConfirmMessage;
    if (!msg) return;
    if (form.dataset.obConfirmed === "true") {
      delete form.dataset.obConfirmed;
      return;
    }
    event.preventDefault();
    event.stopImmediatePropagation();
    pendingForm = form;
    if (messageEl) messageEl.textContent = msg;
    dialog.showModal();
  }, true);
}

function normalizedCoordsFromPointer(canvas, clientX, clientY) {
  const rect = canvas.getBoundingClientRect();
  if (rect.width <= 0 || rect.height <= 0) return { x: 0.5, y: 0.5 };
  return {
    x: clamp01((clientX - rect.left) / rect.width),
    y: clamp01((clientY - rect.top) / rect.height)
  };
}

function attachDrag(pin, canvas, onMove, onDrop) {
  let dragging = false;
  pin.addEventListener("pointerdown", event => {
    if (event.button !== 0 && event.pointerType === "mouse") return;
    event.stopPropagation();
    dragging = true;
    pin.setPointerCapture(event.pointerId);
  });
  pin.addEventListener("pointermove", event => {
    if (!dragging) return;
    const { x, y } = normalizedCoordsFromPointer(canvas, event.clientX, event.clientY);
    pin.style.left = `${x * 100}%`;
    pin.style.top = `${y * 100}%`;
    pin.dataset.x = x.toFixed(4);
    pin.dataset.y = y.toFixed(4);
    onMove(x, y);
  });
  pin.addEventListener("pointerup", event => {
    if (!dragging) return;
    dragging = false;
    pin.releasePointerCapture(event.pointerId);
    const { x, y } = normalizedCoordsFromPointer(canvas, event.clientX, event.clientY);
    onDrop?.(x, y);
  });
}

function setupMapEditor() {
  const root = document.querySelector("[data-ob-map-editor]");
  if (!root) return;

  const canvas = root.querySelector("[data-ob-map-canvas]");
  const form = root.querySelector("[data-ob-ajax-map]");
  const select = root.querySelector("[data-ob-map-location]");
  const xInput = root.querySelector("[data-ob-map-x]");
  const yInput = root.querySelector("[data-ob-map-y]");
  const clearBtn = root.querySelector("[data-ob-clear-map]");
  if (!canvas || !form || !select || !xInput || !yInput) return;

  const pendingPositions = new Map();

  function syncInputsFromSelected() {
    const opt = select.selectedOptions[0];
    const pending = pendingPositions.get(select.value);
    xInput.value = pending?.x ?? opt?.dataset.mapX ?? "";
    yInput.value = pending?.y ?? opt?.dataset.mapY ?? "";
    for (const pin of canvas.querySelectorAll("[data-ob-map-pin]")) {
      pin.classList.toggle("is-selected", pin.dataset.obMapPin === select.value);
    }
  }

  function ensurePin(locId, labelText, x, y) {
    let pin = canvas.querySelector(`[data-ob-map-pin="${CSS.escape(locId)}"]`);
    if (!pin) {
      pin = document.createElement("button");
      pin.type = "button";
      pin.className = "ob-pin";
      pin.dataset.obMapPin = locId;
      pin.textContent = labelText;
      bindMapPin(pin);
      canvas.appendChild(pin);
    }
    pin.style.left = `${x * 100}%`;
    pin.style.top = `${y * 100}%`;
    pin.dataset.x = x.toFixed(4);
    pin.dataset.y = y.toFixed(4);
  }

  function bindMapPin(pin) {
    pin.addEventListener("click", event => {
      event.stopPropagation();
      select.value = pin.dataset.obMapPin;
      syncInputsFromSelected();
    });
    attachDrag(pin, canvas, (x, y) => {
      select.value = pin.dataset.obMapPin;
      pendingPositions.set(select.value, { x: x.toFixed(4), y: y.toFixed(4) });
      syncInputsFromSelected();
    });
  }

  canvas.querySelectorAll("[data-ob-map-pin]").forEach(bindMapPin);
  select.addEventListener("change", syncInputsFromSelected);

  canvas.addEventListener("click", event => {
    if (!select.value) return;
    const { x, y } = normalizedCoordsFromPointer(canvas, event.clientX, event.clientY);
    pendingPositions.set(select.value, { x: x.toFixed(4), y: y.toFixed(4) });
    const label = select.selectedOptions[0].dataset.mapKey;
    ensurePin(select.value, label, x, y);
    syncInputsFromSelected();
  });

  clearBtn?.addEventListener("click", () => {
    if (!select.value) return;
    pendingPositions.set(select.value, { x: "", y: "" });
    canvas.querySelector(`[data-ob-map-pin="${CSS.escape(select.value)}"]`)?.remove();
    syncInputsFromSelected();
  });

  for (const input of [xInput, yInput]) {
    input.addEventListener("input", () => {
      if (select.value) pendingPositions.set(select.value, { x: xInput.value, y: yInput.value });
    });
  }

  form.addEventListener("submit", async event => {
    event.preventDefault();
    const locationId = select.value;
    const submittedPosition = pendingPositions.get(locationId);
    const submit = form.querySelector("button[type=submit]");
    submit.disabled = true;
    try {
      const payload = await postAjaxForm(form);
      const opt = Array.from(select.options).find(option => option.value === payload.data.id);
      opt.dataset.mapX = payload.data.mapX ?? "";
      opt.dataset.mapY = payload.data.mapY ?? "";
      const locationForm = document.querySelector(`[data-ob-location-form="${CSS.escape(payload.data.id)}"]`);
      if (locationForm) {
        locationForm.elements.namedItem("MapX").value = payload.data.mapX ?? "";
        locationForm.elements.namedItem("MapY").value = payload.data.mapY ?? "";
      }
      if (pendingPositions.get(locationId) === submittedPosition) {
        pendingPositions.delete(locationId);
        if (payload.data.mapX != null && payload.data.mapY != null) {
          ensurePin(payload.data.id, payload.data.key, Number(payload.data.mapX), Number(payload.data.mapY));
        } else {
          canvas.querySelector(`[data-ob-map-pin="${CSS.escape(payload.data.id)}"]`)?.remove();
        }
      }
      syncInputsFromSelected();
      showLiveFeedback(payload.message);
    } catch (err) {
      showLiveFeedback(err.message, true);
    } finally {
      submit.disabled = false;
    }
  });
}

function setupSceneHotspotEditor() {
  const root = document.querySelector("[data-ob-scene-editor]");
  if (!root) return;

  const canvas = root.querySelector("[data-ob-scene-canvas]");
  const form = root.querySelector("[data-ob-hotspot-form]");
  const list = root.querySelector("[data-ob-hotspot-list]");
  const countEl = root.querySelector("[data-ob-hotspot-count]");
  if (!form || !list) return;

  const idInput = form.querySelector("[data-ob-hs-id]");
  const keyInput = form.querySelector("[data-ob-hs-key]");
  const xInput = form.querySelector("[data-ob-hs-x]");
  const yInput = form.querySelector("[data-ob-hs-y]");
  const labelEn = form.querySelector("[data-ob-hs-label-en]");
  const labelAr = form.querySelector("[data-ob-hs-label-ar]");
  const obsEn = form.querySelector("[data-ob-hs-obs-en]");
  const obsAr = form.querySelector("[data-ob-hs-obs-ar]");
  const evSelect = form.querySelector("[data-ob-hs-evidence]");
  const cgSelect = form.querySelector("[data-ob-hs-condition]");
  const resetBtn = form.querySelector("[data-ob-hs-reset]");
  const draftPin = canvas?.querySelector("[data-ob-draft-pin]");

  function updateDraftPin() {
    if (!draftPin) return;
    const x = clamp01(xInput.value);
    const y = clamp01(yInput.value);
    draftPin.hidden = Boolean(idInput.value);
    draftPin.style.left = `${x * 100}%`;
    draftPin.style.top = `${y * 100}%`;
  }

  function loadHotspotIntoForm(pin) {
    idInput.value = pin.dataset.obHotspotPin || "";
    keyInput.value = pin.dataset.key || "";
    xInput.value = Number(pin.dataset.x || 0.5).toFixed(4);
    yInput.value = Number(pin.dataset.y || 0.5).toFixed(4);
    labelEn.value = pin.dataset.labelEn || "";
    labelAr.value = pin.dataset.labelAr || "";
    obsEn.value = pin.dataset.obsEn || "";
    obsAr.value = pin.dataset.obsAr || "";
    evSelect.value = pin.dataset.evidenceId || "";
    cgSelect.value = pin.dataset.conditionId || "";

    for (const p of canvas?.querySelectorAll("[data-ob-hotspot-pin]") ?? []) {
      p.classList.toggle("is-selected", p === pin);
    }
    updateDraftPin();
  }

  function resetForm() {
    idInput.value = "";
    keyInput.value = "";
    labelEn.value = "";
    labelAr.value = "";
    obsEn.value = "";
    obsAr.value = "";
    evSelect.value = "";
    cgSelect.value = "";
    for (const p of canvas?.querySelectorAll("[data-ob-hotspot-pin]") ?? []) {
      p.classList.remove("is-selected");
    }
    updateDraftPin();
  }

  function bindPin(pin) {
    pin.addEventListener("click", event => {
      event.stopPropagation();
      loadHotspotIntoForm(pin);
    });
    if (canvas) {
      attachDrag(pin, canvas, (x, y) => {
        loadHotspotIntoForm(pin);
        xInput.value = x.toFixed(4);
        yInput.value = y.toFixed(4);
      });
    }
  }

  function syncDomRow(data) {
    if (canvas) {
      let pin = canvas.querySelector(`[data-ob-hotspot-pin="${CSS.escape(data.id)}"]`);
      if (!pin) {
        pin = document.createElement("button");
        pin.type = "button";
        pin.className = "ob-pin";
        pin.dataset.obHotspotPin = data.id;
        bindPin(pin);
        canvas.appendChild(pin);
      }
      pin.textContent = data.key;
      pin.style.left = `${Number(data.x) * 100}%`;
      pin.style.top = `${Number(data.y) * 100}%`;
      pin.dataset.key = data.key;
      pin.dataset.x = Number(data.x).toFixed(4);
      pin.dataset.y = Number(data.y).toFixed(4);
      pin.dataset.labelEn = data.labelEn ?? "";
      pin.dataset.labelAr = data.labelAr ?? "";
      pin.dataset.obsEn = data.observationEn ?? "";
      pin.dataset.obsAr = data.observationAr ?? "";
      pin.dataset.evidenceId = data.evidenceId ?? "";
      pin.dataset.conditionId = data.conditionGroupId ?? "";
    }

    let row = list.querySelector(`[data-hotspot-row="${CSS.escape(data.id)}"]`);
    if (!row) {
      row = document.createElement("article");
      row.className = "ob-subcard ob-admin-head";
      row.dataset.hotspotRow = data.id;
      list.appendChild(row);
    }
    row.replaceChildren();

    const info = document.createElement("div");
    const strong = document.createElement("strong");
    const code = document.createElement("code");
    code.textContent = data.key;
    strong.appendChild(code);
    info.appendChild(strong);
    info.append(` — ${data.labelEn || data.labelAr || ""}`);
    const coords = document.createElement("p");
    coords.className = "ob-muted";
    const small = document.createElement("small");
    small.textContent = `(${Number(data.x).toFixed(4)}, ${Number(data.y).toFixed(4)})`;
    coords.appendChild(small);
    info.appendChild(coords);

    const actions = document.createElement("div");
    actions.className = "ob-actions";
    const editBtn = document.createElement("button");
    editBtn.type = "button";
    editBtn.className = "ob-button ob-button--secondary";
    editBtn.textContent = list.dataset.editLabel || "Edit";
    editBtn.addEventListener("click", () => {
      const pin = canvas?.querySelector(`[data-ob-hotspot-pin="${CSS.escape(data.id)}"]`);
      if (pin) loadHotspotIntoForm(pin);
    });

    const delForm = document.createElement("form");
    delForm.method = "post";
    delForm.action = list.dataset.deleteUrl;
    delForm.dataset.obHotspotDelete = "";
    if (list.dataset.confirmMessage) delForm.dataset.obConfirmMessage = list.dataset.confirmMessage;
    const revField = document.createElement("input");
    revField.type = "hidden";
    revField.name = "expectedRevision";
    revField.dataset.obRevisionInput = "";
    revField.value = document.querySelector("[data-ob-revision-display]")?.textContent || "1";
    const idField = document.createElement("input");
    idField.type = "hidden";
    idField.name = "id";
    idField.value = data.id;
    const locField = document.createElement("input");
    locField.type = "hidden";
    locField.name = "locationId";
    locField.value = list.dataset.locationId;
    const delBtn = document.createElement("button");
    delBtn.type = "submit";
    delBtn.className = "ob-button ob-button--danger";
    delBtn.textContent = list.dataset.deleteLabel || "Delete";
    delForm.append(revField, idField, locField, delBtn);
    bindHotspotDelete(delForm);

    actions.append(editBtn, delForm);
    row.append(info, actions);
    if (countEl) countEl.textContent = String(list.querySelectorAll("[data-hotspot-row]").length);
  }

  function bindHotspotDelete(delForm) {
    delForm.addEventListener("submit", async event => {
      event.preventDefault();
      try {
        const payload = await postAjaxForm(delForm);
        const deletedId = payload.data.deletedId;
        canvas?.querySelector(`[data-ob-hotspot-pin="${CSS.escape(deletedId)}"]`)?.remove();
        list.querySelector(`[data-hotspot-row="${CSS.escape(deletedId)}"]`)?.remove();
        if (idInput.value === deletedId) resetForm();
        if (countEl) countEl.textContent = String(list.querySelectorAll("[data-hotspot-row]").length);
        showLiveFeedback(payload.message);
      } catch (err) {
        showLiveFeedback(err.message, true);
      }
    });
  }

  canvas?.querySelectorAll("[data-ob-hotspot-pin]").forEach(bindPin);
  list.querySelectorAll("[data-ob-hotspot-delete]").forEach(bindHotspotDelete);
  list.querySelectorAll("[data-ob-edit-hotspot]").forEach(btn => {
    btn.addEventListener("click", () => {
      const pin = canvas?.querySelector(`[data-ob-hotspot-pin="${CSS.escape(btn.dataset.obEditHotspot)}"]`);
      if (pin) loadHotspotIntoForm(pin);
    });
  });

  canvas?.addEventListener("click", event => {
    const { x, y } = normalizedCoordsFromPointer(canvas, event.clientX, event.clientY);
    xInput.value = x.toFixed(4);
    yInput.value = y.toFixed(4);
    if (idInput.value) {
      const activePin = canvas.querySelector(`[data-ob-hotspot-pin="${CSS.escape(idInput.value)}"]`);
      if (activePin) {
        activePin.style.left = `${x * 100}%`;
        activePin.style.top = `${y * 100}%`;
        activePin.dataset.x = x.toFixed(4);
        activePin.dataset.y = y.toFixed(4);
      }
    }
    updateDraftPin();
  });

  xInput.addEventListener("input", updateDraftPin);
  yInput.addEventListener("input", updateDraftPin);
  resetBtn?.addEventListener("click", resetForm);

  form.addEventListener("submit", async event => {
    if (!form.checkValidity()) return;
    event.preventDefault();
    try {
      const payload = await postAjaxForm(form);
      syncDomRow(payload.data);
      resetForm();
      showLiveFeedback(payload.message);
    } catch (err) {
      showLiveFeedback(err.message, true);
    }
  });
}

function setupEvidenceDetailEditor() {
  const root = document.querySelector("[data-ob-detail-editor]");
  if (!root) return;

  const canvas = root.querySelector("[data-ob-detail-canvas]");
  const form = root.querySelector("[data-ob-detail-form]");
  const list = root.querySelector("[data-ob-detail-list]");
  if (!form || !list) return;

  const idInput = form.querySelector("[data-ob-dt-id]");
  const keyInput = form.querySelector("[data-ob-dt-key]");
  const xInput = form.querySelector("[data-ob-dt-x]");
  const yInput = form.querySelector("[data-ob-dt-y]");
  const labelEn = form.querySelector("[data-ob-dt-label-en]");
  const labelAr = form.querySelector("[data-ob-dt-label-ar]");
  const descEn = form.querySelector("[data-ob-dt-desc-en]");
  const descAr = form.querySelector("[data-ob-dt-desc-ar]");
  const toolSelect = form.querySelector("[data-ob-dt-tool]");
  const condSelect = form.querySelector("[data-ob-dt-cond]");
  const linkedSelect = form.querySelector("[data-ob-dt-linked]");
  const mediaSelect = form.querySelector("[data-ob-dt-media]");
  const cxInput = form.querySelector("[data-ob-dt-cx]");
  const cyInput = form.querySelector("[data-ob-dt-cy]");
  const cwInput = form.querySelector("[data-ob-dt-cw]");
  const chInput = form.querySelector("[data-ob-dt-ch]");
  const cropBox = canvas?.querySelector("[data-ob-crop-box]");
  const draftPin = canvas?.querySelector("[data-ob-detail-draft-pin]");

  function updateVisuals() {
    if (draftPin) {
      draftPin.hidden = Boolean(idInput.value);
      draftPin.style.left = `${clamp01(xInput.value) * 100}%`;
      draftPin.style.top = `${clamp01(yInput.value) * 100}%`;
    }
    if (cropBox) {
      const cx = parseFloat(cxInput.value);
      const cy = parseFloat(cyInput.value);
      const cw = parseFloat(cwInput.value);
      const ch = parseFloat(chInput.value);
      if ([cx, cy, cw, ch].every(Number.isFinite) && cw > 0 && ch > 0) {
        cropBox.hidden = false;
        cropBox.style.left = `${clamp01(cx) * 100}%`;
        cropBox.style.top = `${clamp01(cy) * 100}%`;
        cropBox.style.width = `${clamp01(cw) * 100}%`;
        cropBox.style.height = `${clamp01(ch) * 100}%`;
      } else {
        cropBox.hidden = true;
      }
    }
  }

  function loadDetail(pin) {
    idInput.value = pin.dataset.obDetailPin || "";
    keyInput.value = pin.dataset.key || "";
    xInput.value = Number(pin.dataset.x || 0.5).toFixed(4);
    yInput.value = Number(pin.dataset.y || 0.5).toFixed(4);
    labelEn.value = pin.dataset.labelEn || "";
    labelAr.value = pin.dataset.labelAr || "";
    descEn.value = pin.dataset.descEn || "";
    descAr.value = pin.dataset.descAr || "";
    toolSelect.value = pin.dataset.tool || "0";
    condSelect.value = pin.dataset.conditionId || "";
    linkedSelect.value = pin.dataset.linkedId || "";
    mediaSelect.value = pin.dataset.detailMediaId || "";
    cxInput.value = pin.dataset.cropX || "";
    cyInput.value = pin.dataset.cropY || "";
    cwInput.value = pin.dataset.cropW || "";
    chInput.value = pin.dataset.cropH || "";
    for (const p of canvas?.querySelectorAll("[data-ob-detail-pin]") ?? []) {
      p.classList.toggle("is-selected", p === pin);
    }
    updateVisuals();
  }

  function resetForm() {
    idInput.value = "";
    keyInput.value = "";
    labelEn.value = "";
    labelAr.value = "";
    descEn.value = "";
    descAr.value = "";
    toolSelect.value = "0";
    condSelect.value = "";
    linkedSelect.value = "";
    mediaSelect.value = "";
    cxInput.value = "";
    cyInput.value = "";
    cwInput.value = "";
    chInput.value = "";
    for (const p of canvas?.querySelectorAll("[data-ob-detail-pin]") ?? []) {
      p.classList.remove("is-selected");
    }
    updateVisuals();
  }

  function bindPin(pin) {
    pin.addEventListener("click", event => {
      event.stopPropagation();
      loadDetail(pin);
    });
    if (canvas) {
      attachDrag(pin, canvas, (x, y) => {
        loadDetail(pin);
        xInput.value = x.toFixed(4);
        yInput.value = y.toFixed(4);
      });
    }
  }

  function syncDetailDomRow(data) {
    if (canvas) {
      let pin = canvas.querySelector(`[data-ob-detail-pin="${CSS.escape(data.id)}"]`);
      if (!pin) {
        pin = document.createElement("button");
        pin.type = "button";
        pin.className = "ob-pin";
        pin.dataset.obDetailPin = data.id;
        bindPin(pin);
        canvas.appendChild(pin);
      }
      pin.textContent = data.key;
      pin.style.left = `${Number(data.x) * 100}%`;
      pin.style.top = `${Number(data.y) * 100}%`;
      pin.dataset.key = data.key;
      pin.dataset.x = Number(data.x).toFixed(4);
      pin.dataset.y = Number(data.y).toFixed(4);
      pin.dataset.labelEn = data.labelEn ?? "";
      pin.dataset.labelAr = data.labelAr ?? "";
      pin.dataset.descEn = data.descriptionEn ?? "";
      pin.dataset.descAr = data.descriptionAr ?? "";
      pin.dataset.tool = String(data.requiredTool ?? 0);
      pin.dataset.conditionId = data.conditionGroupId ?? "";
      pin.dataset.linkedId = data.linkedEvidenceId ?? "";
      pin.dataset.detailMediaId = data.detailMediaId ?? "";
      pin.dataset.cropX = data.cropX ?? "";
      pin.dataset.cropY = data.cropY ?? "";
      pin.dataset.cropW = data.cropWidth ?? "";
      pin.dataset.cropH = data.cropHeight ?? "";
    }

    let row = list.querySelector(`[data-detail-row="${CSS.escape(data.id)}"]`);
    if (!row) {
      row = document.createElement("article");
      row.className = "ob-subcard ob-admin-head";
      row.dataset.detailRow = data.id;
      list.appendChild(row);
    }
    row.replaceChildren();

    const info = document.createElement("div");
    const strong = document.createElement("strong");
    const code = document.createElement("code");
    code.textContent = data.key;
    strong.appendChild(code);
    info.appendChild(strong);
    info.append(` — ${data.labelEn || data.labelAr || ""}`);
    const coords = document.createElement("p");
    coords.className = "ob-muted";
    const small = document.createElement("small");
    small.textContent = `(${Number(data.x).toFixed(4)}, ${Number(data.y).toFixed(4)})`;
    coords.appendChild(small);
    info.appendChild(coords);

    const actions = document.createElement("div");
    actions.className = "ob-actions";
    const editBtn = document.createElement("button");
    editBtn.type = "button";
    editBtn.className = "ob-button ob-button--secondary";
    editBtn.textContent = list.dataset.editLabel || "Edit";
    editBtn.addEventListener("click", () => {
      const pin = canvas?.querySelector(`[data-ob-detail-pin="${CSS.escape(data.id)}"]`);
      if (pin) loadDetail(pin);
    });

    const delForm = document.createElement("form");
    delForm.method = "post";
    delForm.action = list.dataset.deleteUrl;
    delForm.dataset.obDetailDelete = "";
    if (list.dataset.confirmMessage) delForm.dataset.obConfirmMessage = list.dataset.confirmMessage;
    const revField = document.createElement("input");
    revField.type = "hidden";
    revField.name = "expectedRevision";
    revField.dataset.obRevisionInput = "";
    revField.value = document.querySelector("[data-ob-revision-display]")?.textContent || "1";
    const idField = document.createElement("input");
    idField.type = "hidden";
    idField.name = "id";
    idField.value = data.id;
    const evField = document.createElement("input");
    evField.type = "hidden";
    evField.name = "evidenceId";
    evField.value = list.dataset.evidenceId;
    const pgField = document.createElement("input");
    pgField.type = "hidden";
    pgField.name = "pageId";
    pgField.value = list.dataset.pageId;
    const delBtn = document.createElement("button");
    delBtn.type = "submit";
    delBtn.className = "ob-button ob-button--danger";
    delBtn.textContent = list.dataset.deleteLabel || "Delete";
    delForm.append(revField, idField, evField, pgField, delBtn);
    bindDetailDelete(delForm);

    actions.append(editBtn, delForm);
    row.append(info, actions);
  }

  function bindDetailDelete(delForm) {
    delForm.addEventListener("submit", async event => {
      event.preventDefault();
      try {
        const payload = await postAjaxForm(delForm);
        const deletedId = payload.data.deletedId;
        canvas?.querySelector(`[data-ob-detail-pin="${CSS.escape(deletedId)}"]`)?.remove();
        list.querySelector(`[data-detail-row="${CSS.escape(deletedId)}"]`)?.remove();
        if (idInput.value === deletedId) resetForm();
        showLiveFeedback(payload.message);
      } catch (err) {
        showLiveFeedback(err.message, true);
      }
    });
  }

  canvas?.querySelectorAll("[data-ob-detail-pin]").forEach(bindPin);
  list.querySelectorAll("[data-ob-detail-delete]").forEach(bindDetailDelete);
  list.querySelectorAll("[data-ob-edit-detail]").forEach(btn => {
    btn.addEventListener("click", () => {
      const pin = canvas?.querySelector(`[data-ob-detail-pin="${CSS.escape(btn.dataset.obEditDetail)}"]`);
      if (pin) loadDetail(pin);
    });
  });

  form.addEventListener("submit", async event => {
    if (!form.checkValidity()) return;
    event.preventDefault();
    try {
      const payload = await postAjaxForm(form);
      syncDetailDomRow(payload.data);
      resetForm();
      showLiveFeedback(payload.message);
    } catch (err) {
      showLiveFeedback(err.message, true);
    }
  });

  canvas?.addEventListener("click", event => {
    const { x, y } = normalizedCoordsFromPointer(canvas, event.clientX, event.clientY);
    xInput.value = x.toFixed(4);
    yInput.value = y.toFixed(4);
    updateVisuals();
  });

  form.querySelector("[data-ob-dt-crop-pin]")?.addEventListener("click", () => {
    const x = clamp01(xInput.value);
    const y = clamp01(yInput.value);
    const w = 0.24;
    const h = 0.24;
    const cx = clamp01(Math.min(1 - w, Math.max(0, x - w / 2)));
    const cy = clamp01(Math.min(1 - h, Math.max(0, y - h / 2)));
    cxInput.value = cx.toFixed(4);
    cyInput.value = cy.toFixed(4);
    cwInput.value = w.toFixed(4);
    chInput.value = h.toFixed(4);
    updateVisuals();
  });

  form.querySelector("[data-ob-dt-crop-clear]")?.addEventListener("click", () => {
    cxInput.value = "";
    cyInput.value = "";
    cwInput.value = "";
    chInput.value = "";
    updateVisuals();
  });

  form.querySelector("[data-ob-dt-reset]")?.addEventListener("click", resetForm);
  [xInput, yInput, cxInput, cyInput, cwInput, chInput].forEach(el => el.addEventListener("input", updateVisuals));
}

function setupItemEditors() {
  const editButtons = document.querySelectorAll("[data-ob-item-edit]");
  const activeEdits = new WeakMap();

  function resetEditor(form) {
    const revision = form.elements.namedItem("ExpectedRevision");
    const currentRevision = revision.value;
    form.reset();
    revision.value = currentRevision;
    for (const select of form.querySelectorAll("select")) {
      select.dispatchEvent(new Event("change"));
    }
  }

  for (const button of editButtons) {
    button.addEventListener("click", () => {
      const form = document.getElementById(button.dataset.obItemEdit);
      resetEditor(form);
      for (const [name, value] of Object.entries(JSON.parse(button.dataset.obItemValues))) {
        const field = form.elements.namedItem(name);
        if (!field) continue;
        if (field.type === "checkbox") {
          field.checked = value === true;
        } else {
          field.value = value ?? "";
        }
      }
      for (const select of form.querySelectorAll("select")) {
        select.dispatchEvent(new Event("change"));
      }
      const submit = form.querySelector("[data-ob-item-submit]");
      activeEdits.set(form, { button, addLabel: submit.dataset.addLabel ?? submit.textContent });
      submit.dataset.addLabel = activeEdits.get(form).addLabel;
      submit.textContent = submit.dataset.saveLabel;
      form.querySelector("[data-ob-item-cancel]").hidden = false;
      const firstField = Array.from(form.elements).find(field => (
        ["INPUT", "SELECT", "TEXTAREA"].includes(field.tagName)
        && field.type !== "hidden" && !field.closest("[hidden]")
      ));
      firstField?.focus();
    });
  }

  for (const form of document.querySelectorAll("[data-ob-item-form]")) {
    const cancel = form.querySelector("[data-ob-item-cancel]");
    cancel.addEventListener("click", () => {
      const edit = activeEdits.get(form);
      resetEditor(form);
      form.querySelector("[data-ob-item-submit]").textContent = edit.addLabel;
      cancel.hidden = true;
      activeEdits.delete(form);
      edit.button.focus();
    });
  }
}

function setupRulesDynamicControls() {
  for (const form of document.querySelectorAll("[data-ob-condition-form]")) {
    const kindSelect = form.querySelector("[data-ob-cond-kind]");
    const fields = [...form.querySelectorAll("[data-ob-cond-field]")];
    const sync = () => {
      const val = kindSelect.value;
      for (const f of fields) {
        f.hidden = f.dataset.obCondField !== val;
      }
    };
    kindSelect?.addEventListener("change", sync);
    sync();
  }

  for (const form of document.querySelectorAll("[data-ob-effect-form]")) {
    const triggerSelect = form.querySelector("[data-ob-eff-trigger]");
    const targetSelect = form.querySelector("[data-ob-eff-target]");
    const sources = [...form.querySelectorAll("[data-ob-eff-source]")];
    const dests = [...form.querySelectorAll("[data-ob-eff-dest]")];
    const sync = () => {
      for (const s of sources) s.hidden = s.dataset.obEffSource !== triggerSelect.value;
      for (const d of dests) d.hidden = d.dataset.obEffDest !== targetSelect.value;
    };
    triggerSelect?.addEventListener("change", sync);
    targetSelect?.addEventListener("change", sync);
    sync();
  }

  for (const form of document.querySelectorAll("[data-ob-contradiction-form]")) {
    const evSelect = form.querySelector("[data-ob-contra-evidence]");
    const dtSelect = form.querySelector("[data-ob-contra-detail]");
    const sync = () => {
      const evId = evSelect.value;
      for (const opt of dtSelect.options) {
        if (!opt.value) continue;
        opt.hidden = Boolean(evId && opt.dataset.evidenceId !== evId);
      }
      if (dtSelect.selectedOptions[0]?.hidden) dtSelect.value = "";
    };
    evSelect?.addEventListener("change", sync);
    sync();
  }

  for (const form of document.querySelectorAll("[data-ob-weights-form]")) {
    const inputs = [...form.querySelectorAll("[data-ob-weight]")];
    const totalEl = form.querySelector("[data-ob-weight-total]");
    const sync = () => {
      const sum = inputs.reduce((acc, el) => acc + (Number(el.value) || 0), 0);
      if (totalEl) totalEl.textContent = String(sum);
    };
    inputs.forEach(i => i.addEventListener("input", sync));
    sync();
  }

  const roleSelect = document.querySelector("[data-ob-media-role]");
  const accessSelect = document.querySelector("[data-ob-media-access]");
  if (roleSelect && accessSelect) {
    roleSelect.addEventListener("change", () => {
      if (roleSelect.value === "Ending") {
        accessSelect.value = "Solution";
      }
    });
  }
}

setupConfirmDeleteDialogs();
setupMapEditor();
setupSceneHotspotEditor();
setupEvidenceDetailEditor();
setupRulesDynamicControls();
setupItemEditors();
