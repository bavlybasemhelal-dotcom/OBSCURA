const progressUrl = document.querySelector("[data-ob-progress-module]")?.href;
const completionUrl = document.querySelector("[data-ob-completion-module]")?.href;
const rulesUrl = document.querySelector("[data-ob-rules-module]")?.href;

if (progressUrl && rulesUrl) {
  const { loadCaseProgress, resetCaseProgress, saveCaseProgress } = await import(progressUrl);
  const { recomputeDerivedUnlocks } = await import(rulesUrl);

  const pathBase = document.body?.dataset.obPathBase ?? "";
  let signingOut = false;
  document.addEventListener("obscura:signing-out", () => { signingOut = true; });

  function parsePayload(root) {
    try {
      return JSON.parse(root.dataset.obPayload || "{}");
    } catch {
      return null;
    }
  }

  function showBanner(el, text) {
    if (!el) return;
    if (!text) {
      el.hidden = true;
      el.textContent = "";
      return;
    }
    el.textContent = text;
    el.hidden = false;
  }

  function getCsrfToken() {
    return document.querySelector('meta[name="ob-csrf-token"]')?.content || "";
  }

  function createEl(tag, className, text) {
    const el = document.createElement(tag);
    if (className) el.className = className;
    if (text !== undefined) el.textContent = text;
    return el;
  }

  function formatDuration(totalSeconds) {
    const safe = Math.max(0, Math.floor(Number(totalSeconds) || 0));
    const hours = Math.floor(safe / 3600);
    const mins = Math.floor((safe % 3600) / 60);
    const secs = safe % 60;
    const pad = n => String(n).padStart(2, "0");
    return hours > 0 ? `${pad(hours)}:${pad(mins)}:${pad(secs)}` : `${pad(mins)}:${pad(secs)}`;
  }

  // Lightweight browser-only investigation timer (no audio, no DB writes, pauses when tab hidden).
  function startLocalCaseTimer() {
    const caseEl = document.querySelector("[data-ob-story-tracker], [data-ob-briefing-tracker], [data-ob-room-root], [data-ob-scene-explorer], [data-ob-case-map], [data-ob-evidence-viewer], [data-ob-evidence-board], [data-ob-suspects-root], [data-ob-interrogation-root], [data-ob-timeline-root], [data-ob-compare-root], [data-ob-contradictions-root], [data-ob-puzzles-root], [data-ob-notebook-root], [data-ob-hints-root], [data-ob-theories-root], [data-ob-objectives-root], [data-ob-deduction-root]");
    if (!caseEl) return;

    let caseId = caseEl.dataset.caseId;
    let slug = caseEl.dataset.caseSlug;
    let revision = Number(caseEl.dataset.caseRevision || 0);
    if (!caseId && caseEl.dataset.obPayload) {
      const p = parsePayload(caseEl);
      if (p) {
        caseId = p.caseId;
        slug = p.slug;
        revision = Number(p.revision || 0);
      }
    }
    if (!caseId || !slug || !revision) return;

    let visibleSince = document.hidden ? null : performance.now();
    function checkpoint() {
      if (signingOut || visibleSince === null) return;
      const seconds = Math.floor((performance.now() - visibleSince) / 1000);
      if (seconds < 1) return;
      visibleSince += seconds * 1000;
      const { progress } = loadCaseProgress(caseId, slug, revision);
      progress.elapsedSeconds += seconds;
      saveCaseProgress(progress);
    }

    const timerId = window.setInterval(checkpoint, 5000);
    document.addEventListener("visibilitychange", () => {
      if (document.hidden) {
        checkpoint();
        visibleSince = null;
      } else {
        visibleSince = performance.now();
      }
    });
    document.addEventListener("obscura:progress-changed", ({ detail }) => {
      if (detail.reset && detail.caseId === caseId && detail.revision === revision && visibleSince !== null) {
        visibleSince = performance.now();
      }
    });
    window.addEventListener("pagehide", () => {
      checkpoint();
      window.clearInterval(timerId);
    }, { once: true, capture: true });
  }

  function setupDeduction() {
    const root = document.querySelector("[data-ob-deduction-root]");
    if (!root) return;
    const data = parsePayload(root);
    if (!data) return;

    const startingEvidenceIds = (data.evidence || [])
      .filter(e => e.startsAvailable && !e.conditionGroupId)
      .map(e => e.id);
    const loaded = loadCaseProgress(data.caseId, data.slug, data.revision, { startingEvidenceIds });
    const progress = loaded.progress;
    const rules = {
      conditionGroups: data.conditionGroups || [],
      effects: data.effects || [],
      evidence: data.evidence || [],
      objectives: data.objectives || []
    };
    recomputeDerivedUnlocks(progress, rules);
    if (!data.isPlaytest) {
      progress.lastRoute = `${pathBase}/Cases/${data.slug}/Deduction`;
    }
    saveCaseProgress(progress);

    const noticeEl = root.querySelector("[data-ob-case-notice]");
    if (loaded.hadOutdatedRevision) showBanner(noticeEl, root.dataset.revisionWarning);
    else if (loaded.recoveredCorrupt) showBanner(noticeEl, root.dataset.corruptWarning);

    const infoEl = root.querySelector("[data-ob-deduction-info]");
    const errorEl = root.querySelector("[data-ob-deduction-error]");
    const loadTheoryBtn = root.querySelector("[data-ob-load-theory]");
    const form = root.querySelector("[data-ob-deduction-form]");
    const suspectSelect = root.querySelector("[data-ob-deduct-suspect]");
    const motiveSelect = root.querySelector("[data-ob-deduct-motive]");
    const checksContainer = root.querySelector("[data-ob-deduct-evidence-checks]");
    const submitBtn = root.querySelector("[data-ob-deduct-submit]");
    const resultPanel = root.querySelector("[data-ob-result-panel]");
    const resultHeading = root.querySelector("[data-ob-result-heading]");
    const scoreGrid = root.querySelector("[data-ob-score-grid]");
    const guidanceList = root.querySelector("[data-ob-guidance-list]");
    const retryNote = root.querySelector("[data-ob-retry-note]");
    const resultActions = root.querySelector("[data-ob-result-actions]");

    const discoveredEvidence = (data.evidence || []).filter(e => progress.discoveredEvidenceIds.includes(e.id));

    function populateSelect(select, items, labelFn) {
      select.replaceChildren();
      const emptyOpt = document.createElement("option");
      emptyOpt.value = "";
      emptyOpt.textContent = root.dataset.selectPlaceholder || "";
      select.appendChild(emptyOpt);
      for (const item of items) {
        const opt = document.createElement("option");
        opt.value = item.id;
        opt.textContent = labelFn(item);
        select.appendChild(opt);
      }
    }

    function renderEvidenceChecks(checkedIds = []) {
      checksContainer.replaceChildren();
      if (discoveredEvidence.length === 0) {
        checksContainer.appendChild(createEl("p", "ob-muted", root.dataset.noEvidence));
        return;
      }
      for (const ev of discoveredEvidence) {
        const label = createEl("label", "ob-inline-check");
        const input = document.createElement("input");
        input.type = "checkbox";
        input.name = "deduction-evidence";
        input.value = ev.id;
        input.checked = checkedIds.includes(ev.id);
        label.append(input, createEl("span", "", ev.name));
        checksContainer.appendChild(label);
      }
    }

    function applyDraft(draft, announce) {
      if (!draft) return;
      if (draft.characterId && [...suspectSelect.options].some(o => o.value === draft.characterId)) {
        suspectSelect.value = draft.characterId;
      }
      if (draft.motiveOptionId && [...motiveSelect.options].some(o => o.value === draft.motiveOptionId)) {
        motiveSelect.value = draft.motiveOptionId;
      }
      const validIds = (draft.evidenceIds || []).filter(id => discoveredEvidence.some(e => e.id === id));
      renderEvidenceChecks(validIds);
      if (announce) showBanner(infoEl, root.dataset.theoryLoaded);
    }

    populateSelect(suspectSelect, data.suspects || [], s => `${s.name} (${s.role})`);
    populateSelect(motiveSelect, data.motives || [], m => m.text);
    renderEvidenceChecks([]);

    if (progress.deductionDraft) {
      if (loadTheoryBtn) loadTheoryBtn.hidden = false;
      applyDraft(progress.deductionDraft, false);
    }

    loadTheoryBtn?.addEventListener("click", () => applyDraft(progress.deductionDraft, true));

    function renderOutcome(resData) {
      resultPanel.hidden = false;
      resultPanel.classList.toggle("is-correct", Boolean(resData.isCorrect));
      resultPanel.classList.toggle("is-incorrect", !resData.isCorrect);

      resultHeading.textContent = resData.isCorrect
        ? root.dataset.correctHeading
        : root.dataset.incorrectHeading;

      const s = resData.scores;
      scoreGrid.replaceChildren();
      const cards = [
        [root.dataset.labelTotal, `${s.totalScore} / 100`, true],
        [root.dataset.labelSuspect, `${s.suspectScore} / ${s.suspectWeight}`, false],
        [root.dataset.labelMotive, `${s.motiveScore} / ${s.motiveWeight}`, false],
        [root.dataset.labelEvidence, `${s.evidenceScore} / ${s.evidenceWeight}`, false],
        [root.dataset.labelHints, `${s.hintsScore} / ${s.hintsWeight}`, false]
      ];
      for (const [label, value, isTotal] of cards) {
        const card = createEl("article", isTotal ? "ob-journey-stat ob-score-total" : "ob-journey-stat");
        card.append(createEl("span", "ob-muted", label));
        const val = createEl("strong", "", value);
        val.dir = "ltr";
        card.appendChild(val);
        scoreGrid.appendChild(card);
      }

      guidanceList.replaceChildren();
      const notes = [
        [resData.suspectCorrect, resData.suspectCorrect ? root.dataset.guidanceSuspectOk : root.dataset.guidanceSuspectBad],
        [resData.motiveCorrect, resData.motiveCorrect ? root.dataset.guidanceMotiveOk : root.dataset.guidanceMotiveBad]
      ];
      if (resData.evidenceComplete && !resData.hasIrrelevantEvidence) {
        notes.push([true, root.dataset.guidanceEvidenceOk]);
      } else {
        if (!resData.evidenceComplete) notes.push([false, root.dataset.guidanceEvidenceMissing]);
        if (resData.hasIrrelevantEvidence) notes.push([false, root.dataset.guidanceEvidenceIrrelevant]);
      }

      for (const [ok, text] of notes) {
        const li = createEl("li", ok ? "is-ok" : "is-warn", text);
        guidanceList.appendChild(li);
      }

      resultActions.replaceChildren();
      if (resData.isCorrect && resData.reconstructionUrl && resData.debriefUrl) {
        retryNote.hidden = true;
        const reconLink = createEl("a", "engine-action engine-action--primary", root.dataset.openReconstruction);
        reconLink.href = resData.reconstructionUrl;
        const debriefLink = createEl("a", "engine-action", root.dataset.openDebrief);
        debriefLink.href = resData.debriefUrl;
        resultActions.append(reconLink, debriefLink);
      } else {
        retryNote.textContent = root.dataset.retryHint || "";
        retryNote.hidden = false;
      }

      resultPanel.scrollIntoView({ behavior: window.matchMedia("(prefers-reduced-motion: reduce)").matches ? "auto" : "smooth", block: "nearest" });
    }

    let pending = false;
    form?.addEventListener("submit", async event => {
      event.preventDefault();
      if (pending || signingOut) return;
      showBanner(errorEl, "");
      showBanner(infoEl, "");

      const characterId = suspectSelect.value;
      const motiveOptionId = motiveSelect.value;
      const evidenceIds = [...checksContainer.querySelectorAll('input[type="checkbox"]:checked')].map(i => i.value);

      if (!characterId || !motiveOptionId || evidenceIds.length === 0) {
        showBanner(errorEl, root.dataset.validationError);
        return;
      }

      pending = true;
      if (submitBtn) submitBtn.disabled = true;
      const hintCount = Number(progress.hintCount || 0);
      try {
        const response = await fetch(data.evaluateUrl, {
          method: "POST",
          credentials: "same-origin",
          headers: {
            "Content-Type": "application/json",
            "RequestVerificationToken": getCsrfToken()
          },
          body: JSON.stringify({
            characterId,
            motiveOptionId,
            evidenceIds,
            revision: data.revision,
            hintCount,
            hintCostUsed: Number(progress.hintCostTotal || 0)
          })
        });

        if (signingOut) return;
        if (response.status === 409) {
          showBanner(errorEl, root.dataset.missingSolution);
          return;
        }
        if (!response.ok) {
          showBanner(errorEl, root.dataset.requestError);
          return;
        }

        const resData = await response.json();
        if (signingOut) return;
        progress.attempts = (Number(progress.attempts) || 0) + 1;
        progress.lastDeductionSummary = {
          solved: Boolean(resData.isCorrect),
          totalScore: Number(resData.scores?.totalScore || 0)
        };
        const justSolved = resData.isCorrect && !progress.deductionSolved;
        if (resData.isCorrect) {
          progress.deductionSolved = true;
          recomputeDerivedUnlocks(progress, rules);
        }
        const saved = saveCaseProgress(progress);
        if (resData.isCorrect && resData.completionMediaUrl && completionUrl) {
          const scene = await import(completionUrl).catch(() => null);
          if (signingOut) return;
          const collected = data.evidence.filter(ev => progress.discoveredEvidenceIds.includes(ev.id)).length;
          if (scene?.showCaseCompletion(resData, collected, data.evidence.length, Math.min(100, hintCount))) return;
        }
        if (saved && justSolved) document.dispatchEvent(new CustomEvent("obscura:sound", { detail: "stamp" }));
        renderOutcome(resData);
      } catch {
        showBanner(errorEl, root.dataset.requestError);
      } finally {
        pending = false;
        if (submitBtn) submitBtn.disabled = false;
      }
    });
  }

  function setupDebrief() {
    const root = document.querySelector("[data-ob-debrief-root]");
    if (!root) return;
    const data = parsePayload(root);
    if (!data) return;

    const loaded = loadCaseProgress(data.caseId, data.slug, data.revision);
    const p = loaded.progress;

    const setText = (sel, val) => {
      const el = root.querySelector(sel);
      if (el) el.textContent = val;
    };

    setText("[data-ob-metric-time]", formatDuration(p.elapsedSeconds));
    setText("[data-ob-metric-attempts]", String(p.attempts));
    setText("[data-ob-metric-evidence]", `${Math.min(p.discoveredEvidenceIds.length, data.totals.evidence)} / ${data.totals.evidence}`);
    setText("[data-ob-metric-details]", `${Math.min(p.inspectedDetailIds.length, data.totals.details)} / ${data.totals.details}`);
    setText("[data-ob-metric-questions]", `${Math.min(p.answeredQuestionIds.length, data.totals.questions)} / ${data.totals.questions}`);
    setText("[data-ob-metric-hints]", `${Math.min(p.revealedHintIds.length, data.totals.hints)} / ${data.totals.hints}`);
    setText("[data-ob-metric-objectives]", `${Math.min(p.completedObjectiveIds.length, data.totals.objectives)} / ${data.totals.objectives}`);

    const objList = root.querySelector("[data-ob-debrief-objectives]");
    if (objList) {
      objList.replaceChildren();
      for (const obj of data.objectives || []) {
        const done = p.completedObjectiveIds.includes(obj.id);
        const li = createEl("li", done ? "is-completed" : "");
        li.append(
          createEl("span", "", obj.label),
          createEl("span", `ob-badge ${done ? "ob-tone--success" : "ob-tone--info"}`,
            done ? root.dataset.statusDone : root.dataset.statusPending)
        );
        objList.appendChild(li);
      }
    }

    const resetDialog = document.getElementById("ob-debrief-reset-dialog");
    const resetConfirm = document.getElementById("ob-debrief-reset-confirm");
    resetConfirm?.addEventListener("click", () => {
      resetCaseProgress(data.caseId, data.slug, data.revision);
      if (resetDialog?.open) resetDialog.close();
      const target = resetConfirm.dataset.redirectUrl;
      if (target) window.location.assign(target);
    });
    document.dispatchEvent(new CustomEvent("obscura:archivist-moment", { detail: {
      moment: "debrief", caseId: data.caseId, revision: data.revision
    } }));
  }

  startLocalCaseTimer();
  setupDeduction();
  setupDebrief();
}
