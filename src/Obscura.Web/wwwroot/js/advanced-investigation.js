import { updateProgressMeter } from "./motion.js";

const progressUrl = document.querySelector("[data-ob-progress-module]")?.href;
const rulesUrl = document.querySelector("[data-ob-rules-module]")?.href;

if (progressUrl && rulesUrl) {
  const { getProgressStorageMode, loadCaseProgress, saveCaseProgress, MAX_NOTES, MAX_THEORIES } = await import(progressUrl);
  const {
    applyEffect,
    evaluateObjectiveStatus,
    isHintUnlocked,
    isPuzzleUnlocked,
    isQuestionUnlocked,
    isRelationshipVisible,
    recomputeDerivedUnlocks
  } = await import(rulesUrl);

  const pathBase = document.body?.dataset.obPathBase ?? "";
  let requestPending = false;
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

  function showRecoveryNotice(root, loaded) {
    const notice = root.querySelector("[data-ob-case-notice]");
    if (loaded.hadOutdatedRevision) showBanner(notice, root.dataset.revisionWarning);
    else if (loaded.recoveredCorrupt) showBanner(notice, root.dataset.corruptWarning);
  }

  function getCsrfToken() {
    return document.querySelector('meta[name="ob-csrf-token"]')?.content || "";
  }

  function pickText(isAr, en, ar) {
    return isAr && ar && ar.trim().length > 0 ? ar : (en || "");
  }

  function buildProgressSnapshot(progress) {
    return {
      discoveredEvidenceIds: progress.discoveredEvidenceIds || [],
      inspectedDetailIds: progress.inspectedDetailIds || [],
      answeredQuestionIds: progress.answeredQuestionIds || [],
      solvedPuzzleIds: progress.solvedPuzzleIds || [],
      confirmedContradictionIds: progress.confirmedContradictionIds || [],
      visitedLocationIds: progress.visitedLocationIds || [],
      unlockedLocationIds: progress.unlockedLocationIds || [],
      unlockedDetailIds: progress.unlockedDetailIds || [],
      unlockedQuestionIds: progress.unlockedQuestionIds || [],
      completedObjectiveIds: progress.completedObjectiveIds || [],
      comparedRuleIds: progress.comparedPairs || [],
      revealedHintIds: progress.revealedHintIds || [],
      theoryCount: Array.isArray(progress.theories) ? progress.theories.length : 0,
      deductionSolved: progress.deductionSolved === true
    };
  }

  async function postJson(url, body) {
    if (requestPending || signingOut) return null;
    requestPending = true;
    try {
      const response = await fetch(url, {
        method: "POST",
        credentials: "same-origin",
        headers: {
          "Content-Type": "application/json",
          "RequestVerificationToken": getCsrfToken()
        },
        body: JSON.stringify(body)
      });
      const data = await response.json().catch(() => null);
      return signingOut ? null : { status: response.status, ok: response.ok, data };
    } catch {
      return signingOut ? null : { status: 0, ok: false, data: null };
    } finally {
      requestPending = false;
    }
  }

  function initCaseState(root, data, routeTail) {
    const startingEvidenceIds = (data.evidence || [])
      .filter(e => e.startsAvailable && !e.conditionGroupId)
      .map(e => e.id);
    const loaded = loadCaseProgress(data.caseId, data.slug, data.revision, { startingEvidenceIds });
    const progress = loaded.progress;
    recomputeDerivedUnlocks(progress, {
      conditionGroups: data.conditionGroups || [],
      effects: data.effects || [],
      evidence: data.evidence || [],
      objectives: data.objectives || []
    });
    if (routeTail) {
      progress.lastRoute = `${pathBase}/Cases/${data.slug}/${routeTail}`;
    }
    saveCaseProgress(progress);
    showRecoveryNotice(root, loaded);
    return progress;
  }

  function applyServerEffectsAndRecompute(progress, data, triggeredEffects) {
    let unlocked = false;
    for (const ef of triggeredEffects || []) {
      if (applyEffect(ef, progress)) unlocked = true;
    }
    if (recomputeDerivedUnlocks(progress, {
      conditionGroups: data.conditionGroups || [],
      effects: data.effects || [],
      evidence: data.evidence || [],
      objectives: data.objectives || []
    })) {
      unlocked = true;
    }
    return unlocked;
  }

  function createEl(tag, className, text) {
    const el = document.createElement(tag);
    if (className) el.className = className;
    if (text !== undefined) el.textContent = text;
    return el;
  }

  function makeLocalId(prefix) {
    return `${prefix}-${Date.now().toString(36)}-${Math.random().toString(36).slice(2, 8)}`;
  }

  // 1. Suspect Profiles & Relationship Board
  function setupSuspects() {
    const root = document.querySelector("[data-ob-suspects-root]");
    if (!root) return;
    const data = parsePayload(root);
    if (!data) return;

    const progress = initCaseState(root, data, "Suspects");
    const grid = root.querySelector("[data-ob-suspect-grid]");
    const relList = document.querySelector("[data-ob-rel-list]");
    const lockedBadge = document.querySelector("[data-ob-rel-locked-badge]");

    const suspectsById = new Map((data.suspects || []).map(s => [s.id, s]));

    if (grid) {
      grid.replaceChildren();
      for (const s of data.suspects || []) {
        const card = createEl("article", "ob-suspect-card");
        const head = createEl("div", "ob-suspect-head");
        if (s.portraitMediaId) {
          const img = document.createElement("img");
          img.className = "ob-suspect-portrait";
          img.src = data.mediaUrlPrefix + s.portraitMediaId;
          img.alt = s.portraitAlt || s.name;
          img.loading = "lazy";
          img.decoding = "async";
          img.addEventListener("error", () => img.remove(), { once: true });
          head.appendChild(img);
        }
        const titles = createEl("div", "analysis-suspect-title");
        titles.append(createEl("h2", "", s.name), createEl("p", "ob-muted", s.role));
        head.appendChild(titles);
        card.appendChild(head);

        if (s.background) card.appendChild(createEl("p", "analysis-suspect-background", s.background));
        if (s.motive) {
          const motiveP = createEl("p", "analysis-suspect-motive");
          motiveP.append(createEl("strong", "", `${root.dataset.motiveLabel}: `), document.createTextNode(s.motive));
          card.appendChild(motiveP);
        }

        const footer = createEl("div", "ob-actions analysis-card-actions");
        footer.appendChild(createEl("span", "ob-badge ob-tone--info", `${root.dataset.questionsLabel}: ${s.questionCount}`));
        const link = createEl("a", "engine-action", root.dataset.interrogateLabel);
        link.href = data.interrogationUrlPrefix + encodeURIComponent(s.key);
        footer.appendChild(link);
        card.appendChild(footer);
        grid.appendChild(card);
      }
    }

    function renderRelationships() {
      if (!relList) return;
      relList.replaceChildren();
      let lockedCount = 0;
      let visibleCount = 0;

      for (const rel of data.relationships || []) {
        if (!isRelationshipVisible(rel, data.conditionGroups, progress)) {
          lockedCount++;
          continue;
        }
        visibleCount++;
        const from = suspectsById.get(rel.fromCharacterId);
        const to = suspectsById.get(rel.toCharacterId);
        const card = createEl("article", "ob-rel-card");
        const endpoints = createEl("div", "ob-rel-endpoints");
        endpoints.append(
          createEl("span", "", from ? from.name : "?"),
          createEl("span", "ob-muted", "↔"),
          createEl("span", "", to ? to.name : "?")
        );
        const label = createEl("span", "ob-badge ob-tone--info", rel.label);
        card.append(endpoints, label);
        relList.appendChild(card);
      }

      if (visibleCount === 0) {
        relList.appendChild(createEl("p", "ob-muted", root.dataset.noRelLabel));
      }
      if (lockedBadge) {
        if (lockedCount > 0) {
          lockedBadge.textContent = (root.dataset.lockedRelTemplate || "{count}").replace("{count}", String(lockedCount));
          lockedBadge.hidden = false;
        } else {
          lockedBadge.hidden = true;
        }
      }
    }

    renderRelationships();
  }

  // 2. Interrogation Room
  function setupInterrogation() {
    const root = document.querySelector("[data-ob-interrogation-root]");
    if (!root) return;
    const data = parsePayload(root);
    if (!data || !data.characters?.length) return;

    const initialChar = (data.requestedCharacterKey
      && data.characters.find(c => c.key === data.requestedCharacterKey))
      || data.characters[0];

    const progress = initCaseState(root, data, `Interrogation/${initialChar.key}`);
    const tabsEl = root.querySelector("[data-ob-char-tabs]");
    const activeNameEl = root.querySelector("[data-ob-active-char-name]");
    const panelEl = activeNameEl?.closest("section");
    const activeRoleEl = root.querySelector("[data-ob-active-char-role]");
    const activePortrait = root.querySelector("[data-ob-active-char-portrait]");
    const questionListEl = root.querySelector("[data-ob-question-list]");
    const transcriptListEl = root.querySelector("[data-ob-transcript-list]");
    const showAllCheck = root.querySelector("[data-ob-transcript-all]");
    const countBadge = root.querySelector("[data-ob-asked-count-badge]");
    const liveEl = root.querySelector("[data-ob-adv-live]");
    const errorEl = root.querySelector("[data-ob-adv-error]");

    let activeChar = initialChar;
    let displayedCharacterId;
    const charsById = new Map(data.characters.map(c => [c.id, c]));
    const questionsById = new Map((data.questions || []).map(q => [q.id, q]));

    if (panelEl) {
      panelEl.id = "interrogation-questions";
      panelEl.setAttribute("role", "tabpanel");
      panelEl.tabIndex = 0;
    }

    function selectCharacter(index, moveFocus = false) {
      activeChar = data.characters[index];
      progress.lastRoute = `${pathBase}/Cases/${data.slug}/Interrogation/${activeChar.key}`;
      saveCaseProgress(progress);
      renderAll();
      if (moveFocus) tabs[index].focus();
    }

    const tabs = data.characters.map((character, index) => {
      const tab = createEl("button", "engine-action", character.name);
      tab.type = "button";
      tab.id = `interrogation-tab-${character.id}`;
      tab.role = "tab";
      if (panelEl) tab.setAttribute("aria-controls", panelEl.id);
      tab.addEventListener("click", () => selectCharacter(index));
      tab.addEventListener("keydown", event => {
        const right = getComputedStyle(tab).direction === "rtl" ? -1 : 1;
        let next;
        switch (event.key) {
          case "Home": next = 0; break;
          case "End": next = tabs.length - 1; break;
          case "ArrowRight": next = index + right; break;
          case "ArrowLeft": next = index - right; break;
          default: return;
        }
        event.preventDefault();
        selectCharacter((next + tabs.length) % tabs.length, true);
      });
      return tab;
    });
    tabsEl?.append(...tabs);

    function renderTabs() {
      for (const [index, tab] of tabs.entries()) {
        const selected = data.characters[index].id === activeChar.id;
        tab.setAttribute("aria-selected", String(selected));
        tab.tabIndex = selected ? 0 : -1;
        if (selected) panelEl?.setAttribute("aria-labelledby", tab.id);
      }
    }

    async function askQuestion(question) {
      showBanner(errorEl, "");
      showBanner(liveEl, "");
      const res = await postJson(data.askUrl, {
        questionId: question.id,
        revision: data.revision,
        progress: buildProgressSnapshot(progress)
      });

      if (!res) return;
      if (res.status === 409) {
        showBanner(errorEl, root.dataset.lockedError);
        return;
      }
      if (!res.ok || !res.data) {
        showBanner(errorEl, root.dataset.requestError);
        return;
      }

      if (!progress.answeredQuestionIds.includes(question.id)) {
        progress.answeredQuestionIds.push(question.id);
      }
      const existing = progress.interviewTranscript.find(t => t.questionId === question.id);
      if (existing) {
        existing.answerEn = res.data.answerEn || "";
        existing.answerAr = res.data.answerAr || "";
      } else {
        progress.interviewTranscript.push({
          questionId: question.id,
          characterId: question.characterId,
          answerEn: res.data.answerEn || "",
          answerAr: res.data.answerAr || ""
        });
      }

      const unlocked = applyServerEffectsAndRecompute(progress, data, res.data.triggeredEffects);
      saveCaseProgress(progress);
      if (unlocked) {
        showBanner(liveEl, root.dataset.unlockNotice);
      }
      renderAll();
    }

    activePortrait?.addEventListener("error", () => { activePortrait.hidden = true; });

    function renderQuestions() {
      if (!questionListEl) return;
      if (activeNameEl) activeNameEl.textContent = activeChar.name;
      if (activeRoleEl) activeRoleEl.textContent = activeChar.role;
      if (activePortrait && displayedCharacterId !== activeChar.id) {
        displayedCharacterId = activeChar.id;
        activePortrait.hidden = !activeChar.portraitMediaId;
        if (activeChar.portraitMediaId) {
          activePortrait.alt = activeChar.portraitAlt || activeChar.name;
          activePortrait.src = data.mediaUrlPrefix + activeChar.portraitMediaId;
        } else {
          activePortrait.removeAttribute("src");
        }
      }

      const list = (data.questions || []).filter(q => q.characterId === activeChar.id);
      questionListEl.replaceChildren();
      if (list.length === 0) {
        questionListEl.appendChild(createEl("p", "ob-muted", root.dataset.noQuestions));
        return;
      }

      for (const q of list) {
        const unlocked = isQuestionUnlocked(q, data.conditionGroups, progress);
        const asked = progress.answeredQuestionIds.includes(q.id);
        const row = createEl("article", `ob-question-item${unlocked ? "" : " is-locked"}`);

        if (!unlocked) {
          row.appendChild(createEl("span", "ob-muted", root.dataset.lockedLabel));
        } else {
          row.appendChild(createEl("span", "", q.text));
          const actionWrap = createEl("div", "ob-actions");
          if (asked) {
            actionWrap.appendChild(createEl("span", "ob-badge ob-tone--success", root.dataset.askedLabel));
          }
          const askBtn = createEl("button", asked ? "engine-action" : "engine-action engine-action--primary", root.dataset.askLabel);
          askBtn.type = "button";
          askBtn.addEventListener("click", () => { void askQuestion(q); });
          actionWrap.appendChild(askBtn);
          row.appendChild(actionWrap);
        }
        questionListEl.appendChild(row);
      }
    }

    function renderTranscript() {
      if (!transcriptListEl) return;
      transcriptListEl.replaceChildren();
      const showAll = Boolean(showAllCheck?.checked);
      const entries = (progress.interviewTranscript || []).filter(item =>
        showAll || item.characterId === activeChar.id);

      if (entries.length === 0) {
        transcriptListEl.appendChild(createEl("p", "ob-muted", root.dataset.transcriptEmpty));
        return;
      }

      for (const entry of entries) {
        const ch = charsById.get(entry.characterId);
        const q = questionsById.get(entry.questionId);
        const card = createEl("article", "ob-transcript-entry");
        card.id = "statement-" + entry.questionId;
        const header = createEl("div", "ob-journey-head");
        header.appendChild(createEl("strong", "", ch ? ch.name : ""));
        const contraLink = createEl("a", "engine-action", root.dataset.testContradiction);
        contraLink.href = `${data.contradictionsUrl}?question=${encodeURIComponent(entry.questionId)}`;
        header.appendChild(contraLink);
        card.appendChild(header);

        if (q) card.appendChild(createEl("p", "ob-muted", q.text));
        card.appendChild(createEl("blockquote", "analysis-statement-preview", pickText(data.isAr, entry.answerEn, entry.answerAr)));
        transcriptListEl.appendChild(card);
      }
    }

    function renderAll() {
      if (countBadge) {
        countBadge.textContent = `${progress.answeredQuestionIds.length} / ${(data.questions || []).length}`;
      }
      renderTabs();
      renderQuestions();
      renderTranscript();
    }

    showAllCheck?.addEventListener("change", renderTranscript);
    renderAll();
    if (location.hash.startsWith("#statement-")) {
      requestAnimationFrame(() => document.getElementById(location.hash.slice(1))?.scrollIntoView({ block: "start" }));
    }
  }

  // 3. Timeline
  function setupTimeline() {
    const root = document.querySelector("[data-ob-timeline-root]");
    if (!root) return;
    const data = parsePayload(root);
    if (!data || !data.events?.length) return;

    const progress = initCaseState(root, data, "Timeline");
    const list = root.querySelector("[data-ob-timeline-list]");
    const viewport = root.querySelector("[data-ob-tl-viewport]");
    const buttons = [...list.querySelectorAll("[data-ob-tl-event]")];
    const position = root.querySelector("[data-ob-tl-position]");
    const previous = root.querySelector("[data-ob-tl-previous]");
    const next = root.querySelector("[data-ob-tl-next]");
    const detail = root.querySelector("[data-ob-tl-detail]");
    const time = root.querySelector("[data-ob-tl-time]");
    const title = root.querySelector("[data-ob-tl-title]");
    const body = root.querySelector("[data-ob-tl-body]");
    const links = root.querySelector("[data-ob-tl-links]");
    const linksEmpty = root.querySelector("[data-ob-tl-no-links]");
    const announcement = root.querySelector("[data-ob-tl-announcement]");
    const statementSelect = root.querySelector("[data-ob-tl-stmt-select]");
    const statementPreview = root.querySelector("[data-ob-tl-stmt-preview]");

    const evidenceById = new Map(data.evidence.map(item => [item.id, item]));
    const discovered = new Set(progress.discoveredEvidenceIds);
    const charactersById = new Map(data.characters.map(item => [item.id, item]));
    const questionsById = new Map(data.questions.map(item => [item.id, item]));
    const transcriptByQuestion = new Map(progress.interviewTranscript.map(item => [item.questionId, item]));
    const numbers = new Intl.NumberFormat(data.isAr ? "ar" : "en");
    const reducedMotion = window.matchMedia("(prefers-reduced-motion: reduce)");

    let selectedIndex = 0;
    let movement;

    function updateNeighbor(button, event) {
      button.setAttribute("aria-disabled", String(!event));
      button.querySelector("bdi").textContent = event?.displayTime || "";
      button.querySelector(".timeline-neighbor__event > span").textContent = event?.title || "";
    }

    function renderEvidence(evidenceId) {
      const card = createEl("div", "timeline-source");
      card.appendChild(createEl("p", "timeline-source__type", root.dataset.linkedEvLabel));
      const evidence = evidenceById.get(evidenceId);
      if (evidence && discovered.has(evidenceId)) {
        const link = createEl("a", "timeline-source__link");
        link.href = evidence.url;
        link.append(createEl("strong", "", evidence.name), createEl("small", "", evidence.kind),
          createEl("span", "timeline-source__action", root.dataset.inspectEvLabel));
        card.appendChild(link);
      } else {
        card.appendChild(createEl("p", "ob-muted", root.dataset.evUndiscovered));
      }
      return card;
    }

    function renderStatement(questionId) {
      const card = createEl("div", "timeline-source");
      const question = questionsById.get(questionId);
      const character = question ? charactersById.get(question.characterId) : null;
      const transcript = transcriptByQuestion.get(questionId);
      const actions = createEl("div", "timeline-source__actions");
      card.appendChild(createEl("p", "timeline-source__type", root.dataset.linkedStmtLabel));
      if (question && transcript) {
        if (character) card.appendChild(createEl("strong", "", character.name));
        card.append(createEl("p", "ob-muted", question.text),
          createEl("blockquote", "analysis-statement-preview", pickText(data.isAr, transcript.answerEn, transcript.answerAr)));
        const contradiction = createEl("a", "engine-action", root.dataset.testContradiction);
        const url = new URL(data.contradictionsUrl, location.href);
        url.searchParams.set("question", questionId);
        contradiction.href = url.href;
        actions.appendChild(contradiction);
      } else {
        card.appendChild(createEl("p", "ob-muted", root.dataset.stmtUnasked));
      }
      if (character) {
        const label = transcript ? root.dataset.openStatement : root.dataset.openInterrogation;
        const link = createEl("a", "engine-action engine-action--primary", label);
        link.href = character.url + (transcript ? "#statement-" + encodeURIComponent(questionId) : "");
        actions.prepend(link);
      }
      if (actions.childElementCount) card.appendChild(actions);
      return card;
    }

    function renderEvent() {
      const event = data.events[selectedIndex];
      time.textContent = event.displayTime;
      title.textContent = event.title;
      body.textContent = event.details;
      body.hidden = !event.details;
      position.textContent = root.dataset.positionLabel
        .replace("{current}", numbers.format(selectedIndex + 1)).replace("{total}", numbers.format(data.events.length));

      const sources = [];
      if (event.evidenceId) sources.push(renderEvidence(event.evidenceId));
      if (event.interviewQuestionId) sources.push(renderStatement(event.interviewQuestionId));
      links.replaceChildren(...sources);
      linksEmpty.hidden = sources.length > 0;
      updateNeighbor(previous, data.events[selectedIndex - 1]);
      updateNeighbor(next, data.events[selectedIndex + 1]);
    }

    function revealOnRail(button, animate) {
      // Scroll only the rail so using the adjacent-event buttons keeps the detail in view.
      const windowRect = viewport.getBoundingClientRect();
      const eventRect = button.getBoundingClientRect();
      const gutter = 8;
      const delta = eventRect.left < windowRect.left + gutter ? eventRect.left - windowRect.left - gutter
        : Math.max(0, eventRect.right - windowRect.right + gutter);
      if (delta) viewport.scrollBy({ left: delta, behavior: animate ? "smooth" : "instant" });
    }

    function selectEvent(index, focus = false) {
      if (index < 0 || index >= buttons.length || index === selectedIndex) return;
      const direction = Math.sign(index - selectedIndex) * (data.isAr ? -1 : 1);
      buttons[selectedIndex].setAttribute("aria-current", "false");
      buttons[selectedIndex].tabIndex = -1;
      selectedIndex = index;
      const button = buttons[index];
      button.setAttribute("aria-current", "step");
      button.tabIndex = 0;
      renderEvent();

      const event = data.events[index];
      if (focus) button.focus({ preventScroll: true });
      else announcement.textContent = event.displayTime + " · " + event.title + " · " + position.textContent;
      revealOnRail(button, !focus && !reducedMotion.matches);

      movement?.cancel();
      if (!reducedMotion.matches) {
        movement = detail.animate(
          [{ opacity: .6, transform: "translateX(" + (direction * 11) + "px)" },
            { opacity: 1, transform: "none" }],
          { duration: 245, easing: "cubic-bezier(.2,.7,.25,1)" }
        );
      }
    }

    buttons.forEach((button, index) => {
      button.addEventListener("click", () => selectEvent(index));
    });
    previous.addEventListener("click", () => selectEvent(selectedIndex - 1));
    next.addEventListener("click", () => selectEvent(selectedIndex + 1));
    list.addEventListener("keydown", event => {
      if (event.altKey || event.ctrlKey || event.metaKey || event.shiftKey) return;
      const forward = data.isAr ? "ArrowLeft" : "ArrowRight";
      const back = data.isAr ? "ArrowRight" : "ArrowLeft";
      let index;
      if (event.key === forward || event.key === "ArrowDown") index = selectedIndex + 1;
      else if (event.key === back || event.key === "ArrowUp") index = selectedIndex - 1;
      else if (event.key === "Home") index = 0;
      else if (event.key === "End") index = buttons.length - 1;
      else return;
      event.preventDefault();
      selectEvent(index, true);
    });

    if (!transcriptByQuestion.size) {
      statementSelect.disabled = true;
      statementPreview.appendChild(createEl("p", "ob-muted", root.dataset.compareStmtEmpty));
    } else {
      for (const entry of transcriptByQuestion.values()) {
        const question = questionsById.get(entry.questionId);
        const character = charactersById.get(entry.characterId);
        const option = createEl("option", "", [character?.name, question?.text].filter(Boolean).join(" — "));
        option.value = entry.questionId;
        if (option.textContent) statementSelect.appendChild(option);
      }
      const updatePreview = () => {
        const entry = transcriptByQuestion.get(statementSelect.value);
        statementPreview.textContent = entry ? pickText(data.isAr, entry.answerEn, entry.answerAr) : "";
      };
      statementSelect.disabled = !statementSelect.options.length;
      statementSelect.addEventListener("change", updatePreview);
      updatePreview();
    }

    renderEvent();
  }

  // 4. Evidence Comparison
  function setupCompare() {
    const root = document.querySelector("[data-ob-compare-root]");
    if (!root) return;
    const data = parsePayload(root);
    if (!data) return;

    const progress = initCaseState(root, data, "Compare");
    const needTwoEl = root.querySelector("[data-ob-compare-need-two]");
    const mainEl = root.querySelector("[data-ob-compare-main]");
    const firstSelect = root.querySelector("[data-ob-compare-first]");
    const secondSelect = root.querySelector("[data-ob-compare-second]");
    const paneA = root.querySelector("[data-ob-compare-pane-a]");
    const paneB = root.querySelector("[data-ob-compare-pane-b]");
    const form = root.querySelector("[data-ob-compare-form]");
    const confirmedEl = root.querySelector("[data-ob-compare-confirmed]");
    const liveEl = root.querySelector("[data-ob-adv-live]");
    const errorEl = root.querySelector("[data-ob-adv-error]");

    const discovered = (data.evidence || []).filter(e => progress.discoveredEvidenceIds.includes(e.id));
    const evidenceById = new Map((data.evidence || []).map(e => [e.id, e]));

    if (discovered.length < 2) {
      if (needTwoEl) needTwoEl.hidden = false;
      if (mainEl) mainEl.hidden = true;
      return;
    }

    if (needTwoEl) needTwoEl.hidden = true;
    if (mainEl) mainEl.hidden = false;

    function populateSelect(select, selectedId) {
      select.replaceChildren();
      for (const item of discovered) {
        const opt = document.createElement("option");
        opt.value = item.id;
        opt.textContent = item.name;
        if (item.id === selectedId) opt.selected = true;
        select.appendChild(opt);
      }
    }

    const reqFirst = data.requestedFirstKey && discovered.find(e => e.key === data.requestedFirstKey);
    const reqSecond = data.requestedSecondKey && discovered.find(e => e.key === data.requestedSecondKey);
    const initialFirst = reqFirst ? reqFirst.id : discovered[0].id;
    const initialSecond = reqSecond && reqSecond.id !== initialFirst
      ? reqSecond.id
      : (discovered.find(e => e.id !== initialFirst)?.id || discovered[0].id);

    populateSelect(firstSelect, initialFirst);
    populateSelect(secondSelect, initialSecond);

    function renderPane(container, evId) {
      if (!container) return;
      container.replaceChildren();
      const item = evidenceById.get(evId);
      if (!item) return;

      container.appendChild(createEl("h2", "", item.name));
      if (item.description) container.appendChild(createEl("p", "ob-muted", item.description));
      if (item.thumbnailMediaId) {
        const img = document.createElement("img");
        img.className = "ob-compare-thumb";
        img.src = data.mediaUrlPrefix + item.thumbnailMediaId;
        img.alt = item.thumbnailAlt || item.name;
        img.decoding = "async";
        img.addEventListener("error", () => img.remove(), { once: true });
        container.appendChild(img);
      }

      const inspectedDetails = (item.details || []).filter(d => progress.inspectedDetailIds.includes(d.id));
      container.appendChild(createEl("h3", "analysis-detail-title", root.dataset.inspectedDetailsHeading));
      if (inspectedDetails.length === 0) {
        container.appendChild(createEl("p", "ob-muted", root.dataset.noDetails));
      } else {
        const ul = document.createElement("ul");
        for (const d of inspectedDetails) {
          const li = document.createElement("li");
          li.append(createEl("strong", "", `${d.label}: `), document.createTextNode(d.description || ""));
          ul.appendChild(li);
        }
        container.appendChild(ul);
      }
    }

    function renderConfirmed() {
      if (!confirmedEl) return;
      confirmedEl.replaceChildren();
      const items = progress.comparisonResults || [];
      if (items.length === 0) {
        confirmedEl.appendChild(createEl("p", "ob-muted", root.dataset.noConfirmed));
        return;
      }

      for (const entry of items) {
        const first = evidenceById.get(entry.firstEvidenceId);
        const second = evidenceById.get(entry.secondEvidenceId);
        const card = createEl("article", "ob-confirmed-item");
        const head = createEl("div", "ob-journey-head");
        head.append(
          createEl("strong", "", `${first?.name || "?"} ↔ ${second?.name || "?"}`),
          createEl("span", "ob-badge ob-tone--success", root.dataset.matchBadge)
        );
        card.append(head, createEl("p", "", pickText(data.isAr, entry.resultEn, entry.resultAr)));
        confirmedEl.appendChild(card);
      }
    }

    function syncPanes() {
      renderPane(paneA, firstSelect.value);
      renderPane(paneB, secondSelect.value);
    }

    firstSelect.addEventListener("change", syncPanes);
    secondSelect.addEventListener("change", syncPanes);

    form?.addEventListener("submit", async event => {
      event.preventDefault();
      showBanner(errorEl, "");
      showBanner(liveEl, "");

      if (!firstSelect.value || !secondSelect.value || firstSelect.value === secondSelect.value) {
        showBanner(errorEl, root.dataset.sameError);
        return;
      }

      const firstEvidenceId = firstSelect.value;
      const secondEvidenceId = secondSelect.value;
      const res = await postJson(data.checkUrl, {
        firstEvidenceId,
        secondEvidenceId,
        revision: data.revision,
        progress: buildProgressSnapshot(progress)
      });

      if (!res) return;
      if (res.status === 409) {
        showBanner(errorEl, root.dataset.lockedError);
        return;
      }
      if (!res.ok || !res.data) {
        showBanner(errorEl, root.dataset.requestError);
        return;
      }

      if (!res.data.matched) {
        showBanner(errorEl, root.dataset.noMatch);
        return;
      }

      const ruleId = res.data.comparisonRuleId;
      if (ruleId && !progress.comparedPairs.includes(ruleId)) {
        progress.comparedPairs.push(ruleId);
      }
      if (ruleId && !progress.comparisonResults.some(r => r.ruleId === ruleId)) {
        progress.comparisonResults.push({
          ruleId,
          firstEvidenceId,
          secondEvidenceId,
          resultEn: res.data.resultEn || "",
          resultAr: res.data.resultAr || ""
        });
      }

      const unlocked = applyServerEffectsAndRecompute(progress, data, res.data.triggeredEffects);
      saveCaseProgress(progress);
      showBanner(liveEl, unlocked
        ? `${pickText(data.isAr, res.data.resultEn, res.data.resultAr)} — ${root.dataset.unlockNotice}`
        : pickText(data.isAr, res.data.resultEn, res.data.resultAr));
      renderConfirmed();
    });

    syncPanes();
    renderConfirmed();
  }

  // 5. Contradiction Detector
  function setupContradictions() {
    const root = document.querySelector("[data-ob-contradictions-root]");
    if (!root) return;
    const data = parsePayload(root);
    if (!data) return;

    const progress = initCaseState(root, data, "Contradictions");
    const emptyEl = root.querySelector("[data-ob-contra-empty]");
    const mainEl = root.querySelector("[data-ob-contra-main]");
    const qSelect = root.querySelector("[data-ob-contra-question]");
    const evSelect = root.querySelector("[data-ob-contra-evidence]");
    const detailSelect = root.querySelector("[data-ob-contra-detail]");
    const stmtPreview = root.querySelector("[data-ob-contra-stmt-preview]");
    const form = root.querySelector("[data-ob-contra-form]");
    const confirmedEl = root.querySelector("[data-ob-contra-confirmed]");
    const liveEl = root.querySelector("[data-ob-adv-live]");
    const errorEl = root.querySelector("[data-ob-adv-error]");

    const charsById = new Map((data.characters || []).map(c => [c.id, c]));
    const questionsById = new Map((data.questions || []).map(q => [q.id, q]));
    const evidenceById = new Map((data.evidence || []).map(e => [e.id, e]));
    const transcriptByQ = new Map((progress.interviewTranscript || []).map(t => [t.questionId, t]));

    const askedQuestions = (data.questions || []).filter(q => progress.answeredQuestionIds.includes(q.id));
    const discoveredEvidence = (data.evidence || []).filter(e => progress.discoveredEvidenceIds.includes(e.id));

    if (askedQuestions.length === 0 || discoveredEvidence.length === 0) {
      if (emptyEl) emptyEl.hidden = false;
      if (mainEl) mainEl.hidden = true;
      return;
    }

    if (emptyEl) emptyEl.hidden = true;
    if (mainEl) mainEl.hidden = false;

    qSelect.replaceChildren();
    for (const q of askedQuestions) {
      const ch = charsById.get(q.characterId);
      const opt = document.createElement("option");
      opt.value = q.id;
      opt.textContent = `${ch ? ch.name + " — " : ""}${q.text}`;
      if (data.requestedQuestionId && q.id === data.requestedQuestionId) opt.selected = true;
      qSelect.appendChild(opt);
    }

    evSelect.replaceChildren();
    for (const ev of discoveredEvidence) {
      const opt = document.createElement("option");
      opt.value = ev.id;
      opt.textContent = ev.name;
      evSelect.appendChild(opt);
    }

    function updateStatementPreview() {
      if (!stmtPreview) return;
      const entry = transcriptByQ.get(qSelect.value);
      stmtPreview.textContent = entry ? pickText(data.isAr, entry.answerEn, entry.answerAr) : "";
    }

    function updateDetailOptions() {
      if (!detailSelect) return;
      detailSelect.replaceChildren();
      const noneOpt = document.createElement("option");
      noneOpt.value = "";
      noneOpt.textContent = root.dataset.detailOptional || "";
      detailSelect.appendChild(noneOpt);

      const ev = evidenceById.get(evSelect.value);
      const inspected = (ev?.details || []).filter(d => progress.inspectedDetailIds.includes(d.id));
      for (const d of inspected) {
        const opt = document.createElement("option");
        opt.value = d.id;
        opt.textContent = d.label;
        detailSelect.appendChild(opt);
      }
    }

    function renderConfirmed() {
      if (!confirmedEl) return;
      confirmedEl.replaceChildren();
      const items = progress.contradictionResults || [];
      if (items.length === 0) {
        confirmedEl.appendChild(createEl("p", "ob-muted", root.dataset.noConfirmed));
        return;
      }

      for (const entry of items) {
        const q = questionsById.get(entry.questionId);
        const ev = evidenceById.get(entry.evidenceId);
        const card = createEl("article", "ob-confirmed-item");
        const head = createEl("div", "ob-journey-head");
        head.append(
          createEl("strong", "", `${q?.text || "?"} × ${ev?.name || "?"}`),
          createEl("span", "ob-badge ob-tone--success", root.dataset.confirmedBadge)
        );
        card.append(head, createEl("p", "", pickText(data.isAr, entry.explanationEn, entry.explanationAr)));
        confirmedEl.appendChild(card);
      }
    }

    qSelect.addEventListener("change", updateStatementPreview);
    evSelect.addEventListener("change", updateDetailOptions);

    form?.addEventListener("submit", async event => {
      event.preventDefault();
      showBanner(errorEl, "");
      showBanner(liveEl, "");

      if (!qSelect.value || !evSelect.value) {
        showBanner(errorEl, root.dataset.missingInputs);
        return;
      }

      const questionId = qSelect.value;
      const evidenceId = evSelect.value;
      const detailId = detailSelect.value || null;
      const res = await postJson(data.checkUrl, {
        interviewQuestionId: questionId,
        evidenceId,
        evidenceDetailId: detailId,
        revision: data.revision,
        progress: buildProgressSnapshot(progress)
      });

      if (!res) return;
      if (res.status === 409) {
        showBanner(errorEl, root.dataset.lockedError);
        return;
      }
      if (!res.ok || !res.data) {
        showBanner(errorEl, root.dataset.requestError);
        return;
      }

      if (!res.data.matched) {
        showBanner(errorEl, root.dataset.noMatch);
        return;
      }

      const ruleId = res.data.contradictionRuleId;
      const newlyConfirmed = ruleId && !progress.confirmedContradictionIds.includes(ruleId);
      if (newlyConfirmed) {
        progress.confirmedContradictionIds.push(ruleId);
      }
      if (ruleId && !progress.contradictionResults.some(r => r.ruleId === ruleId)) {
        progress.contradictionResults.push({
          ruleId,
          questionId,
          evidenceId,
          detailId,
          explanationEn: res.data.explanationEn || "",
          explanationAr: res.data.explanationAr || ""
        });
      }

      const unlocked = applyServerEffectsAndRecompute(progress, data, res.data.triggeredEffects);
      saveCaseProgress(progress);
      const explanation = pickText(data.isAr, res.data.explanationEn, res.data.explanationAr);
      showBanner(liveEl, unlocked ? `${explanation} — ${root.dataset.unlockNotice}` : explanation);
      renderConfirmed();
      if (newlyConfirmed) {
        document.dispatchEvent(new CustomEvent("obscura:archivist-moment", { detail: {
          moment: "contradiction", caseId: data.caseId, revision: data.revision
        } }));
      }
    });

    updateStatementPreview();
    updateDetailOptions();
    renderConfirmed();
  }

  // 6. Puzzle Lab (Choice, Text, Number, Order)
  function setupPuzzles() {
    const root = document.querySelector("[data-ob-puzzles-root]");
    if (!root) return;
    const data = parsePayload(root);
    if (!data) return;

    const progress = initCaseState(root, data, "Puzzles");
    const listEl = root.querySelector("[data-ob-puzzle-list]");
    const countBadge = root.querySelector("[data-ob-puzzles-count-badge]");
    const lockedBadge = root.querySelector("[data-ob-puzzles-locked-badge]");
    const liveEl = root.querySelector("[data-ob-adv-live]");

    const orderDrafts = new Map();

    function renderPuzzles() {
      if (!listEl) return;
      listEl.replaceChildren();
      let lockedCount = 0;

      for (const p of data.puzzles || []) {
        if (!isPuzzleUnlocked(p, data.conditionGroups, progress)) {
          lockedCount++;
          continue;
        }

        const solved = progress.solvedPuzzleIds.includes(p.id);
        const card = createEl("article", `ob-puzzle-card${solved ? " is-solved" : ""}`);
        card.dataset.obPuzzleId = p.id;

        const head = createEl("div", "analysis-puzzle-heading");
        const tags = createEl("div", "ob-tag-row");
        tags.append(
          createEl("span", "ob-badge ob-tone--info", p.kindLabel),
          createEl("span", `ob-badge ${p.requiredForObjective ? "ob-tone--warning" : "ob-tone--info"}`,
            p.requiredForObjective ? root.dataset.requiredBadge : root.dataset.optionalBadge),
          createEl("span", `ob-badge ${solved ? "ob-tone--success" : "ob-tone--info"}`,
            solved ? root.dataset.solvedBadge : root.dataset.unsolvedBadge)
        );
        head.append(tags, createEl("h2", "", p.prompt));
        card.appendChild(head);

        const feedbackEl = createEl("p", "ob-alert");
        feedbackEl.setAttribute("role", "status");
        const savedFb = progress.puzzleFeedback?.[p.id];
        if (solved && savedFb) {
          feedbackEl.classList.add("ob-tone--success");
          feedbackEl.textContent = pickText(data.isAr, savedFb.feedbackEn, savedFb.feedbackAr);
          feedbackEl.hidden = false;
        } else {
          feedbackEl.hidden = true;
        }

        const form = createEl("form", "ob-form");
        let getAnswerPayload = () => null;

        if (p.kind === 0) {
          // Choice (uses option IDs)
          const group = createEl("div", "ob-puzzle-choices");
          const name = `puzzle-choice-${p.id}`;
          for (const opt of p.options || []) {
            const label = createEl("label", "ob-choice-option");
            const input = document.createElement("input");
            input.type = "radio";
            input.name = name;
            input.value = opt.id;
            label.append(input, createEl("span", "", opt.text));
            group.appendChild(label);
          }
          form.appendChild(group);
          getAnswerPayload = () => {
            const checked = form.querySelector(`input[name="${name}"]:checked`);
            if (!checked) return { error: root.dataset.choiceRequired };
            return { selectedOptionId: checked.value };
          };
        } else if (p.kind === 1 || p.kind === 2) {
          // Text or Number
          const input = document.createElement("input");
          input.type = "text";
          input.inputMode = p.kind === 2 ? "decimal" : "text";
          input.maxLength = p.kind === 2 ? 60 : 200;
          input.placeholder = p.kind === 2 ? root.dataset.numberPlaceholder : root.dataset.textPlaceholder;
          input.setAttribute("aria-label", p.prompt);
          form.appendChild(input);
          getAnswerPayload = () => {
            const val = input.value.trim();
            if (!val) return { error: p.kind === 2 ? root.dataset.numberRequired : root.dataset.textRequired };
            return p.kind === 2 ? { numberAnswer: val } : { textAnswer: val };
          };
        } else if (p.kind === 3) {
          // Ordered sequence (uses option IDs)
          const initialOrder = (p.options || []).map(o => o.id);
          if (!orderDrafts.has(p.id)) orderDrafts.set(p.id, [...initialOrder]);
          const optionsById = new Map((p.options || []).map(o => [o.id, o]));
          const ol = createEl("ol", "ob-order-list");

          function renderOrderRows() {
            const current = orderDrafts.get(p.id);
            ol.replaceChildren();
            current.forEach((optId, idx) => {
              const opt = optionsById.get(optId);
              const li = createEl("li", "ob-order-row");
              li.appendChild(createEl("span", "", `${idx + 1}. ${opt ? opt.text : ""}`));
              const btns = createEl("div", "ob-actions");

              const upBtn = createEl("button", "engine-action", root.dataset.moveUp);
              upBtn.type = "button";
              upBtn.disabled = idx === 0;
              upBtn.setAttribute("aria-label", `${root.dataset.moveUp} — ${opt?.text || ""}`);
              upBtn.addEventListener("click", () => {
                [current[idx - 1], current[idx]] = [current[idx], current[idx - 1]];
                renderOrderRows();
                ol.children[idx - 1]?.querySelector("button:not(:disabled)")?.focus();
              });

              const downBtn = createEl("button", "engine-action", root.dataset.moveDown);
              downBtn.type = "button";
              downBtn.disabled = idx === current.length - 1;
              downBtn.setAttribute("aria-label", `${root.dataset.moveDown} — ${opt?.text || ""}`);
              downBtn.addEventListener("click", () => {
                [current[idx + 1], current[idx]] = [current[idx], current[idx + 1]];
                renderOrderRows();
                const controls = ol.children[idx + 1]?.querySelectorAll("button:not(:disabled)");
                controls?.[controls.length - 1]?.focus();
              });

              btns.append(upBtn, downBtn);
              li.appendChild(btns);
              ol.appendChild(li);
            });
          }

          renderOrderRows();
          const resetBtn = createEl("button", "engine-action", root.dataset.resetOrder);
          resetBtn.type = "button";
          resetBtn.addEventListener("click", () => {
            orderDrafts.set(p.id, [...initialOrder]);
            renderOrderRows();
          });

          form.append(ol, resetBtn);
          getAnswerPayload = () => ({ orderedOptionIds: [...orderDrafts.get(p.id)] });
        }

        const submitBtn = createEl("button", "engine-action engine-action--primary", root.dataset.submitLabel);
        submitBtn.type = "submit";
        form.appendChild(submitBtn);

        form.addEventListener("submit", async event => {
          event.preventDefault();
          showBanner(liveEl, "");
          const answer = getAnswerPayload();
          if (!answer || answer.error) {
            feedbackEl.className = "ob-alert ob-tone--danger";
            feedbackEl.textContent = answer?.error || root.dataset.requestError;
            feedbackEl.hidden = false;
            return;
          }

          const res = await postJson(data.checkUrl, {
            puzzleId: p.id,
            revision: data.revision,
            selectedOptionId: answer.selectedOptionId ?? null,
            textAnswer: answer.textAnswer ?? null,
            numberAnswer: answer.numberAnswer ?? null,
            orderedOptionIds: answer.orderedOptionIds ?? null,
            progress: buildProgressSnapshot(progress)
          });

          if (!res) return;
          if (res.status === 409) {
            feedbackEl.className = "ob-alert ob-tone--danger";
            feedbackEl.textContent = root.dataset.lockedError;
            feedbackEl.hidden = false;
            return;
          }
          if (!res.ok || !res.data) {
            feedbackEl.className = "ob-alert ob-tone--danger";
            feedbackEl.textContent = res.status === 400 && p.kind === 2 ? root.dataset.numberRequired : root.dataset.requestError;
            feedbackEl.hidden = false;
            return;
          }

          if (!res.data.solved) {
            feedbackEl.className = "ob-alert ob-tone--warning";
            feedbackEl.textContent = root.dataset.retryLabel;
            feedbackEl.hidden = false;
            return;
          }

          const newlySolved = !progress.solvedPuzzleIds.includes(p.id);
          if (newlySolved) {
            progress.solvedPuzzleIds.push(p.id);
          }
          progress.puzzleFeedback = progress.puzzleFeedback || {};
          progress.puzzleFeedback[p.id] = {
            feedbackEn: res.data.feedbackEn || "",
            feedbackAr: res.data.feedbackAr || ""
          };

          const unlocked = applyServerEffectsAndRecompute(progress, data, res.data.triggeredEffects);
          const saved = saveCaseProgress(progress);
          if (saved && newlySolved) document.dispatchEvent(new CustomEvent("obscura:sound", { detail: "unlock" }));
          if (unlocked) {
            showBanner(liveEl, root.dataset.unlockNotice);
          }
          renderPuzzles();
        });

        card.append(form, feedbackEl);
        listEl.appendChild(card);
      }

      if (countBadge) {
        countBadge.textContent = `${progress.solvedPuzzleIds.length} / ${(data.puzzles || []).length}`;
      }
      if (lockedBadge) {
        if (lockedCount > 0) {
          lockedBadge.textContent = (root.dataset.lockedTemplate || "{count}").replace("{count}", String(lockedCount));
          lockedBadge.hidden = false;
        } else {
          lockedBadge.hidden = true;
        }
      }
    }

    renderPuzzles();
  }

  // 7. Detective Notebook (categorized + autosave + clear confirmation)
  function setupNotebook() {
    const root = document.querySelector("[data-ob-notebook-root]");
    if (!root) return;
    const data = parsePayload(root);
    if (!data) return;

    const progress = initCaseState(root, data, "Notebook");
    const startingEvidenceIds = data.evidence.filter(item => item.startsAvailable && !item.conditionGroupId).map(item => item.id);
    const evidence = new Map(data.evidence.filter(item => progress.discoveredEvidenceIds.includes(item.id)).map(item => [item.id, item]));
    const catLabels = {
      observation: root.dataset.catObservation,
      question: root.dataset.catQuestion,
      theory: root.dataset.catTheory
    };
    const paper = root.querySelector("[data-ob-note-paper]");
    const form = root.querySelector("[data-ob-note-form]");
    const formHeading = root.querySelector("[data-ob-note-form-heading]");
    const catSelect = root.querySelector("[data-ob-note-category]");
    const titleInput = root.querySelector("[data-ob-note-title]");
    const bodyInput = root.querySelector("[data-ob-note-body]");
    const picker = root.querySelector("[data-ob-note-picker]");
    const choices = root.querySelector("[data-ob-note-choices]");
    const count = root.querySelector("[data-ob-note-link-count]");
    const reader = root.querySelector("[data-ob-note-reader]");
    const readTitle = root.querySelector("[data-ob-note-read-title]");
    const readBody = root.querySelector("[data-ob-note-read-body]");
    const readCategory = root.querySelector("[data-ob-note-read-category]");
    const readLinks = root.querySelector("[data-ob-note-links]");
    const readLinksEmpty = root.querySelector("[data-ob-note-links-empty]");
    const empty = root.querySelector("[data-ob-note-empty]");
    const newButton = root.querySelector("[data-ob-note-new]");
    const editButton = root.querySelector("[data-ob-note-edit]");
    const deleteButton = root.querySelector("[data-ob-note-delete]");
    const cancelButton = root.querySelector("[data-ob-note-cancel]");
    const status = root.querySelector("[data-ob-notebook-status]");
    const list = root.querySelector("[data-ob-note-list]");
    const listEmpty = root.querySelector("[data-ob-note-list-empty]");
    const filter = root.querySelector("[data-ob-note-filter]");
    const error = root.querySelector("[data-ob-adv-error]");
    const clearDialog = document.getElementById("ob-clear-notebook-dialog");
    const clearButton = root.querySelector('[data-ob-dialog="ob-clear-notebook-dialog"]');
    const deleteDialog = document.getElementById("ob-delete-note-dialog");

    let selectedId = null;
    let editing = false;
    let dirty = false;
    let saveTimer = 0;
    let pageTurn;

    function noteName(note) {
      // Older entries could be saved with only a body.
      return note.title || note.body.split("\n")[0];
    }

    function turnPage(leaf) {
      pageTurn?.cancel();
      if (window.matchMedia("(prefers-reduced-motion: reduce)").matches) return;
      pageTurn = leaf.animate(
        [{ opacity: .62, transform: "translateX(" + (data.isAr ? "-9px" : "9px") + ") rotateY(" + (data.isAr ? "4deg" : "-4deg") + ")" },
          { opacity: 1, transform: "none" }],
        { duration: 265, easing: "cubic-bezier(.2,.7,.25,1)" }
      );
    }

    function renderIndex() {
      const focusedId = list.contains(document.activeElement) ? document.activeElement.dataset.noteEntry : null;
      const visible = progress.notes.filter(note => filter.value === "all" || note.category === filter.value);
      listEmpty.hidden = visible.length > 0;
      clearButton.disabled = !progress.notes.length;
      let focusTarget = null;
      list.replaceChildren(...visible.map(note => {
        const row = createEl("li");
        const button = createEl("button", "notebook-index__entry");
        button.type = "button";
        button.dataset.noteEntry = note.id;
        if (note.id === selectedId) button.setAttribute("aria-current", "true");
        const title = createEl("span", "notebook-index__name", noteName(note));
        title.dir = "auto";
        button.append(title, createEl("span", "notebook-index__category", catLabels[note.category]));
        button.addEventListener("click", () => {
          if (note.id === selectedId && !editing) {
            readTitle.focus();
          } else if (canSwitchPage()) {
            openNote(progress.notes.find(item => item.id === note.id), true);
          }
        });
        if (note.id === focusedId) focusTarget = button;
        row.appendChild(button);
        return row;
      }));
      focusTarget?.focus({ preventScroll: true });
    }

    function renderLinkedEvidence(note) {
      const items = (note.evidenceIds || []).map(id => evidence.get(id)).filter(Boolean);
      readLinksEmpty.hidden = items.length > 0;
      readLinks.replaceChildren(...items.map(item => {
        const row = createEl("li");
        const link = createEl("a", "notebook-evidence__link");
        link.href = item.url;
        const title = createEl("span", "notebook-evidence__name", item.name);
        title.dir = "auto";
        link.append(title, createEl("small", "", item.kind));
        row.appendChild(link);
        return row;
      }));
    }

    function openNote(note, focus = false) {
      selectedId = note?.id ?? null;
      editing = false;
      dirty = false;
      form.hidden = true;
      reader.hidden = !note;
      empty.hidden = Boolean(note);
      status.textContent = "";
      showBanner(error, "");
      if (note) {
        readTitle.textContent = noteName(note);
        readCategory.textContent = catLabels[note.category];
        readBody.textContent = note.body;
        renderLinkedEvidence(note);
        if (focus) {
          turnPage(reader);
          readTitle.focus();
        }
      } else if (focus) {
        newButton.focus();
      }
      renderIndex();
    }

    function selectedEvidenceIds() {
      return [...choices.querySelectorAll("input:checked")].map(input => input.value);
    }

    function updateLinkCount() {
      count.textContent = root.dataset.linkCount.replace("{count}", selectedEvidenceIds().length);
    }

    function openEditor(note, focus = true) {
      selectedId = note?.id ?? null;
      editing = true;
      dirty = false;
      reader.hidden = true;
      empty.hidden = true;
      form.hidden = false;
      status.textContent = "";
      showBanner(error, "");
      formHeading.textContent = note ? root.dataset.editHeading : root.dataset.newHeading;
      form.reset();
      catSelect.value = note?.category ?? "observation";
      titleInput.value = note?.title ?? "";
      bodyInput.value = note?.body ?? "";
      const checkedIds = new Set(note?.evidenceIds ?? []);
      choices.replaceChildren(...[...evidence.values()].map(item => {
        const label = createEl("label", "notebook-evidence__choice");
        const input = createEl("input");
        input.type = "checkbox";
        input.value = item.id;
        input.checked = checkedIds.has(item.id);
        const caption = createEl("span");
        const title = createEl("span", "notebook-evidence__name", item.name);
        title.dir = "auto";
        caption.append(title, createEl("small", "", item.kind));
        label.append(input, caption);
        return label;
      }));
      picker.hidden = evidence.size === 0;
      picker.open = checkedIds.size > 0;
      root.querySelector("[data-ob-note-picker-empty]").hidden = evidence.size > 0;
      updateLinkCount();
      renderIndex();
      if (focus) {
        turnPage(form);
        titleInput.focus();
      }
    }

    function latestProgress() {
      return loadCaseProgress(data.caseId, data.slug, data.revision, { startingEvidenceIds }).progress;
    }

    function writeNotes(latest, notes) {
      if (signingOut) return false;
      if (!saveCaseProgress({ ...latest, notes })) {
        status.textContent = "";
        showBanner(error, root.dataset.saveError);
        return false;
      }
      progress.notes = notes;
      showBanner(error, "");
      status.textContent = getProgressStorageMode() === "local" ? root.dataset.savedLabel : "";
      return true;
    }

    function flushEdit(explicit = false) {
      clearTimeout(saveTimer);
      if (!editing || signingOut || (!dirty && selectedId)) return true;
      const title = titleInput.value.trim();
      const body = bodyInput.value.trim();
      if (!title || !body) {
        status.textContent = "";
        if (!explicit) return false;
        showBanner(error, root.dataset.validationError);
        (!title ? titleInput : bodyInput).focus();
        return false;
      }

      const latest = latestProgress();
      const replacing = latest.notes.some(note => note.id === selectedId);
      if (selectedId && !replacing) {
        status.textContent = "";
        showBanner(error, root.dataset.saveError);
        return false;
      }
      if (!replacing && latest.notes.length >= MAX_NOTES) {
        status.textContent = "";
        showBanner(error, root.dataset.limitLabel);
        return false;
      }

      const discovered = new Set(latest.discoveredEvidenceIds);
      const note = {
        id: selectedId ?? makeLocalId("note"),
        category: catSelect.value,
        title,
        body,
        evidenceIds: selectedEvidenceIds().filter(id => evidence.has(id) && discovered.has(id)),
        updatedAt: new Date().toISOString()
      };
      const notes = replacing ? latest.notes.map(item => item.id === note.id ? note : item) : [note, ...latest.notes];
      if (!writeNotes(latest, notes)) return false;
      selectedId = note.id;
      dirty = false;
      formHeading.textContent = root.dataset.editHeading;
      renderIndex();
      return true;
    }

    function canSwitchPage() {
      if (!editing || !dirty) return true;
      return flushEdit(true);
    }

    function scheduleSave() {
      dirty = true;
      clearTimeout(saveTimer);
      showBanner(error, "");
      const ready = titleInput.value.trim() && bodyInput.value.trim();
      status.textContent = ready ? root.dataset.savingLabel : "";
      if (ready) saveTimer = setTimeout(flushEdit, 450);
    }

    newButton.addEventListener("click", () => {
      if (!canSwitchPage()) return;
      if (progress.notes.length >= MAX_NOTES) {
        showBanner(error, root.dataset.limitLabel);
        return;
      }
      openEditor();
    });
    editButton.addEventListener("click", () => openEditor(progress.notes.find(note => note.id === selectedId)));
    form.addEventListener("submit", event => {
      event.preventDefault();
      if (!flushEdit(true)) return;
      const note = progress.notes.find(item => item.id === selectedId);
      if (filter.value !== "all" && filter.value !== note.category) filter.value = "all";
      openNote(note, true);
      if (getProgressStorageMode() === "local") status.textContent = root.dataset.savedLabel;
    });
    titleInput.addEventListener("input", scheduleSave);
    bodyInput.addEventListener("input", scheduleSave);
    catSelect.addEventListener("change", scheduleSave);
    choices.addEventListener("change", () => {
      updateLinkCount();
      scheduleSave();
    });
    cancelButton.addEventListener("click", () => {
      if (dirty && titleInput.value.trim() && bodyInput.value.trim() && !flushEdit()) return;
      clearTimeout(saveTimer);
      openNote(progress.notes.find(note => note.id === selectedId) ?? progress.notes[0], true);
    });
    filter.addEventListener("change", renderIndex);
    document.addEventListener("visibilitychange", () => {
      if (document.visibilityState === "hidden" && dirty) flushEdit();
    });
    window.addEventListener("pagehide", () => {
      if (dirty) flushEdit();
    }, { capture: true });

    deleteButton.addEventListener("click", () => {
      if (!selectedId) return;
      deleteDialog.querySelector("[data-ob-note-delete-title]").textContent = readTitle.textContent;
      deleteDialog.showModal();
    });
    deleteDialog.querySelector("[data-ob-note-delete-confirm]").addEventListener("click", () => {
      const latest = latestProgress();
      const removed = writeNotes(latest, latest.notes.filter(note => note.id !== selectedId));
      deleteDialog.close();
      if (removed) {
        openNote(progress.notes.find(note => filter.value === "all" || note.category === filter.value), true);
        status.textContent = root.dataset.deletedLabel;
      }
    });

    document.getElementById("ob-clear-notebook-confirm").addEventListener("click", () => {
      const latest = latestProgress();
      if (writeNotes(latest, [])) {
        clearTimeout(saveTimer);
        openEditor(undefined, false);
        showBanner(root.querySelector("[data-ob-case-notice]"), root.dataset.clearedLabel);
      }
      clearDialog.close();
      if (!progress.notes.length) newButton.focus();
    });

    paper.hidden = false;
    if (progress.notes.length) openNote(progress.notes[0]);
    else openEditor(undefined, false);
  }

  // 8. Hint Center (gradual ordered reveal with cost & count)
  function setupHints() {
    const root = document.querySelector("[data-ob-hints-root]");
    if (!root) return;
    const data = parsePayload(root);
    if (!data) return;

    const progress = initCaseState(root, data, "Hints");
    const listEl = root.querySelector("[data-ob-hint-list]");
    const usedBadge = root.querySelector("[data-ob-hints-used-badge]");
    const costBadge = root.querySelector("[data-ob-hints-cost-badge]");
    const errorEl = root.querySelector("[data-ob-adv-error]");

    async function revealHint(hint) {
      showBanner(errorEl, "");
      const res = await postJson(data.revealUrl, {
        hintId: hint.id,
        revision: data.revision,
        progress: buildProgressSnapshot(progress)
      });

      if (!res) return;
      if (res.status === 409) {
        showBanner(errorEl, root.dataset.lockedError);
        return;
      }
      if (!res.ok || !res.data) {
        showBanner(errorEl, root.dataset.requestError);
        return;
      }

      if (!progress.revealedHintIds.includes(hint.id)) {
        progress.revealedHintIds.push(hint.id);
      }
      if (!progress.revealedHints.some(h => h.id === hint.id)) {
        progress.revealedHints.push({
          id: hint.id,
          order: res.data.order,
          cost: res.data.cost,
          textEn: res.data.textEn || "",
          textAr: res.data.textAr || ""
        });
      }
      progress.hintCount = progress.revealedHintIds.length;
      progress.hintCostTotal = progress.revealedHints.reduce((sum, h) => sum + (Number(h.cost) || 0), 0);
      saveCaseProgress(progress);
      renderHints();
    }

    function renderHints() {
      if (!listEl) return;
      listEl.replaceChildren();
      const revealedMap = new Map((progress.revealedHints || []).map(h => [h.id, h]));
      let nextRevealOffered = false;

      (data.hints || []).forEach((hint, index) => {
        const unlocked = isHintUnlocked(hint, data.conditionGroups, progress);
        const revealed = revealedMap.get(hint.id);

        const li = createEl("li", "ob-hint-card");
        const head = createEl("div", "ob-journey-head");
        const title = (root.dataset.hintLabelTemplate || "#{number}").replace("{number}", String(index + 1));
        const costText = (root.dataset.costTemplate || "{cost}").replace("{cost}", String(hint.cost));
        head.append(createEl("h2", "", title), createEl("span", "ob-badge ob-tone--warning", costText));
        li.appendChild(head);

        if (revealed) {
          li.classList.add("is-revealed");
          li.append(
            createEl("p", "", pickText(data.isAr, revealed.textEn, revealed.textAr)),
            createEl("span", "ob-badge ob-tone--success", root.dataset.revealedBadge)
          );
        } else if (!unlocked) {
          li.classList.add("is-locked");
          li.appendChild(createEl("span", "ob-badge ob-tone--info", root.dataset.lockedBadge));
        } else if (!nextRevealOffered) {
          nextRevealOffered = true;
          li.classList.add("is-available");
          const btn = createEl("button", "engine-action engine-action--primary", root.dataset.revealAction);
          btn.type = "button";
          btn.addEventListener("click", () => { void revealHint(hint); });
          li.appendChild(btn);
        } else {
          li.appendChild(createEl("p", "ob-muted", root.dataset.waitingBadge));
        }
        listEl.appendChild(li);
      });

      if (usedBadge) usedBadge.textContent = `${progress.revealedHintIds.length} / ${(data.hints || []).length}`;
      if (costBadge) {
        const totalCost = progress.revealedHints.reduce((sum, h) => sum + (Number(h.cost) || 0), 0);
        costBadge.textContent = costBadge.textContent.replace(/\d+/, String(totalCost));
      }
    }

    renderHints();
  }

  // 9. Theory Builder (multiple editable hypotheses + prepare for deduction without asserting truth)
  function setupTheories() {
    const root = document.querySelector("[data-ob-theories-root]");
    if (!root) return;
    const data = parsePayload(root);
    if (!data) return;

    const progress = initCaseState(root, data, "Theories");
    const form = root.querySelector("[data-ob-theory-form]");
    const idInput = root.querySelector("[data-ob-theory-id]");
    const titleInput = root.querySelector("[data-ob-theory-title]");
    const suspectSelect = root.querySelector("[data-ob-theory-suspect]");
    const motiveSelect = root.querySelector("[data-ob-theory-motive]");
    const supportChecksEl = root.querySelector("[data-ob-theory-support-checks]");
    const supportText = root.querySelector("[data-ob-theory-support-text]");
    const opposeChecksEl = root.querySelector("[data-ob-theory-oppose-checks]");
    const opposeText = root.querySelector("[data-ob-theory-oppose-text]");
    const cancelBtn = root.querySelector("[data-ob-theory-cancel]");
    const listEl = root.querySelector("[data-ob-theory-list]");
    const countBadge = root.querySelector("[data-ob-theories-count-badge]");
    const liveEl = root.querySelector("[data-ob-adv-live]");
    const errorEl = root.querySelector("[data-ob-adv-error]");

    const suspectsById = new Map((data.suspects || []).map(s => [s.id, s]));
    const motivesById = new Map((data.motives || []).map(m => [m.id, m]));
    const evidenceById = new Map((data.evidence || []).map(e => [e.id, e]));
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

    function renderEvidenceChecks(container, prefix, checkedIds = []) {
      if (!container) return;
      container.replaceChildren();
      if (discoveredEvidence.length === 0) {
        container.appendChild(createEl("p", "ob-muted", root.dataset.noEvidence));
        return;
      }
      for (const ev of discoveredEvidence) {
        const label = createEl("label", "ob-inline-check");
        const input = document.createElement("input");
        input.type = "checkbox";
        input.value = ev.id;
        input.name = prefix;
        input.checked = checkedIds.includes(ev.id);
        label.append(input, createEl("span", "", ev.name));
        container.appendChild(label);
      }
    }

    function selectedCheckIds(container) {
      return [...(container?.querySelectorAll('input[type="checkbox"]:checked') || [])].map(i => i.value);
    }

    function clearForm() {
      idInput.value = "";
      titleInput.value = "";
      suspectSelect.value = "";
      motiveSelect.value = "";
      supportText.value = "";
      opposeText.value = "";
      renderEvidenceChecks(supportChecksEl, "support-ev", []);
      renderEvidenceChecks(opposeChecksEl, "oppose-ev", []);
      if (cancelBtn) cancelBtn.hidden = true;
    }

    function deductionDraftFor(theory) {
      return {
        theoryId: theory.id,
        characterId: theory.characterId,
        motiveOptionId: theory.motiveOptionId,
        evidenceIds: [...theory.supportingEvidenceIds]
      };
    }

    function saveTheoryProgress(next) {
      if (!saveCaseProgress(next)) {
        showBanner(errorEl, root.dataset.saveError);
        return false;
      }
      Object.assign(progress, next);
      showBanner(errorEl, "");
      return true;
    }

    function renderTheories() {
      if (countBadge) countBadge.textContent = String((progress.theories || []).length);
      if (!listEl) return;
      listEl.replaceChildren();
      if (!progress.theories || progress.theories.length === 0) {
        listEl.appendChild(createEl("p", "ob-muted", root.dataset.emptyLabel));
        return;
      }

      for (const t of progress.theories) {
        const isSelected = progress.selectedTheoryId === t.id;
        const card = createEl("article", `ob-theory-card${isSelected ? " is-selected" : ""}`);
        const head = createEl("div", "ob-journey-head");
        head.appendChild(createEl("h3", "", t.title));
        if (isSelected) {
          head.appendChild(createEl("span", "ob-badge ob-tone--success", root.dataset.selectedDeductionBadge));
        }
        card.appendChild(head);

        const suspect = suspectsById.get(t.characterId);
        const motive = motivesById.get(t.motiveOptionId);
        card.appendChild(createEl("p", "", `${root.dataset.suspectLabel}: ${suspect?.name || "—"}`));
        card.appendChild(createEl("p", "", `${root.dataset.motiveLabel}: ${motive?.text || "—"}`));

        const supNames = (t.supportingEvidenceIds || []).map(id => evidenceById.get(id)?.name).filter(Boolean);
        if (supNames.length > 0 || t.supportingReasoning) {
          const text = [supNames.join(", "), t.supportingReasoning].filter(Boolean).join(" — ");
          card.appendChild(createEl("p", "ob-muted", `${root.dataset.supportLabel}: ${text}`));
        }
        const oppNames = (t.opposingEvidenceIds || []).map(id => evidenceById.get(id)?.name).filter(Boolean);
        if (oppNames.length > 0 || t.opposingReasoning) {
          const text = [oppNames.join(", "), t.opposingReasoning].filter(Boolean).join(" — ");
          card.appendChild(createEl("p", "ob-muted", `${root.dataset.opposeLabel}: ${text}`));
        }

        const actions = createEl("div", "ob-actions");
        const selectBtn = createEl("button", isSelected ? "engine-action" : "engine-action engine-action--primary", root.dataset.sendDeductionLabel);
        selectBtn.type = "button";
        selectBtn.addEventListener("click", () => {
          if (!saveTheoryProgress({ ...progress, selectedTheoryId: t.id, deductionDraft: deductionDraftFor(t) })) return;
          showBanner(liveEl, root.dataset.selectedNotice);
          renderTheories();
        });

        const editBtn = createEl("button", "engine-action", root.dataset.editLabel);
        editBtn.type = "button";
        editBtn.addEventListener("click", () => {
          idInput.value = t.id;
          titleInput.value = t.title;
          suspectSelect.value = t.characterId || "";
          motiveSelect.value = t.motiveOptionId || "";
          supportText.value = t.supportingReasoning || "";
          opposeText.value = t.opposingReasoning || "";
          renderEvidenceChecks(supportChecksEl, "support-ev", t.supportingEvidenceIds || []);
          renderEvidenceChecks(opposeChecksEl, "oppose-ev", t.opposingEvidenceIds || []);
          if (cancelBtn) cancelBtn.hidden = false;
          titleInput.focus();
        });

        const delBtn = createEl("button", "engine-action engine-action--remove", root.dataset.deleteLabel);
        delBtn.type = "button";
        delBtn.addEventListener("click", () => {
          const next = { ...progress, theories: progress.theories.filter(item => item.id !== t.id) };
          if (progress.selectedTheoryId === t.id) {
            next.selectedTheoryId = "";
            next.deductionDraft = null;
          }
          if (!saveTheoryProgress(next)) return;
          if (idInput.value === t.id) clearForm();
          renderTheories();
        });

        actions.append(selectBtn, editBtn, delBtn);
        card.appendChild(actions);
        listEl.appendChild(card);
      }
    }

    populateSelect(suspectSelect, data.suspects || [], s => `${s.name} (${s.role})`);
    populateSelect(motiveSelect, data.motives || [], m => m.text);
    renderEvidenceChecks(supportChecksEl, "support-ev", []);
    renderEvidenceChecks(opposeChecksEl, "oppose-ev", []);

    form?.addEventListener("submit", event => {
      event.preventDefault();
      showBanner(errorEl, "");
      showBanner(liveEl, "");

      const title = titleInput.value.trim();
      const characterId = suspectSelect.value;
      const motiveOptionId = motiveSelect.value;
      if (!title || !characterId || !motiveOptionId) {
        showBanner(errorEl, root.dataset.validationError);
        return;
      }
      if (!idInput.value && progress.theories.length >= MAX_THEORIES) {
        showBanner(errorEl, root.dataset.saveError);
        return;
      }

      const record = {
        id: idInput.value || makeLocalId("theory"),
        title,
        characterId,
        motiveOptionId,
        supportingEvidenceIds: selectedCheckIds(supportChecksEl),
        opposingEvidenceIds: selectedCheckIds(opposeChecksEl),
        supportingReasoning: supportText.value.trim(),
        opposingReasoning: opposeText.value.trim(),
        updatedAt: new Date().toISOString()
      };

      const next = structuredClone(progress);
      const existingIdx = next.theories.findIndex(t => t.id === record.id);
      if (existingIdx >= 0) next.theories[existingIdx] = record;
      else next.theories.unshift(record);
      if (next.selectedTheoryId === record.id) next.deductionDraft = deductionDraftFor(record);

      const unlocked = recomputeDerivedUnlocks(next, {
        conditionGroups: data.conditionGroups || [],
        effects: data.effects || [],
        evidence: data.evidence || [],
        objectives: data.objectives || []
      });
      if (!saveTheoryProgress(next)) return;
      if (unlocked) {
        showBanner(liveEl, root.dataset.unlockNotice);
      }
      clearForm();
      renderTheories();
    });

    cancelBtn?.addEventListener("click", clearForm);
    renderTheories();
  }

  // 10. Dynamic Case Objectives
  function setupObjectives() {
    const root = document.querySelector("[data-ob-objectives-root]");
    if (!root) return;
    const data = parsePayload(root);
    if (!data) return;

    const progress = initCaseState(root, data, "Objectives");
    const scoreboard = root.querySelector("[data-ob-objective-meters]");
    const meters = [...root.querySelectorAll("[data-ob-objective-meter]")].map(el => ({
      category: el.dataset.obObjectiveMeter,
      count: el.querySelector("[data-ob-obj-count]"),
      meter: el.querySelector("progress")
    }));
    const cards = new Map([...root.querySelectorAll("[data-ob-objective-card]")].map(card => [
      card.dataset.obObjectiveCard,
      { card, badge: card.querySelector("[data-ob-objective-status]"), detail: card.querySelector("[data-ob-objective-detail]") }
    ]));

    function renderObjectives(activeProgress) {
      const done = { required: 0, optional: 0, total: 0 };
      for (const obj of data.objectives || []) {
        const status = evaluateObjectiveStatus(obj, data.conditionGroups, activeProgress);
        if (status.completed) {
          done[obj.isRequired ? "required" : "optional"]++;
          done.total++;
        }

        const { card, badge, detail } = cards.get(obj.id);
        card.classList.toggle("is-completed", status.completed);
        badge.textContent = status.completed ? root.dataset.completeBadge : root.dataset.pendingBadge;
        badge.hidden = false;
        detail.hidden = status.completed || status.totalConditions < 2;
        if (!detail.hidden) {
          detail.querySelector("span").textContent = status.mode === 1 ? root.dataset.modeAny : root.dataset.modeAll;
          detail.querySelector("bdi").textContent = `${status.satisfiedCount} / ${status.totalConditions}`;
        }
      }

      for (const { category, count, meter } of meters) {
        updateProgressMeter(meter, done[category]);
        count.textContent = `${meter.value} / ${meter.max}`;
      }
      if (scoreboard) scoreboard.hidden = false;
    }

    document.addEventListener("obscura:progress-changed", ({ detail }) => {
      if (detail.caseId === data.caseId && detail.revision === data.revision) {
        renderObjectives(detail.progress);
      }
    });

    renderObjectives(progress);
  }

  setupSuspects();
  setupInterrogation();
  setupTimeline();
  setupCompare();
  setupContradictions();
  setupPuzzles();
  setupNotebook();
  setupHints();
  setupTheories();
  setupObjectives();
}
