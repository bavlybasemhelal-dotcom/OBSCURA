const REVIEW_AT_MS = 5 * 60 * 1000;

function restoreSession(key) {
  try {
    const saved = JSON.parse(sessionStorage.getItem(key));
    if (Number.isFinite(saved?.elapsedMs) && saved.elapsedMs >= 0) {
      return { elapsedMs: saved.elapsedMs, reviewShown: saved.reviewShown === true };
    }
  } catch {
    // A fresh session can still run when the browser blocks storage.
  }
  return null;
}

function setupInvestigationClock(accountKey, isCasePage) {
  const key = `obscura:investigation-session:v1:${accountKey}`;
  const saved = restoreSession(key);
  const session = saved ?? (isCasePage ? { elapsedMs: 0, reviewShown: false } : null);
  const clock = document.querySelector("[data-ob-desk-clock]");
  const readout = clock?.querySelector("[data-ob-desk-clock-time]");
  const waiting = clock?.querySelector("[data-ob-desk-clock-idle]");
  const review = document.querySelector("[data-ob-desk-review]");
  const reviewStatus = document.querySelector("[data-ob-desk-review-status]");
  const digits = clock ? new Intl.NumberFormat(document.documentElement.lang, {
    minimumIntegerDigits: 2,
    useGrouping: false
  }) : null;

  let visibleSince = null;
  let updateTimer;
  let lastRenderedSecond = -1;
  let ended = false;

  function save(elapsedMs) {
    try {
      sessionStorage.setItem(key, JSON.stringify({ elapsedMs, reviewShown: session.reviewShown }));
    } catch {
      // The current page keeps counting even without storage.
    }
  }

  function elapsedNow() {
    const visibleElapsed = visibleSince === null ? 0 : performance.now() - visibleSince;
    return session.elapsedMs + visibleElapsed;
  }

  function renderTime(totalSeconds) {
    if (!clock || totalSeconds === lastRenderedSecond) return;
    lastRenderedSecond = totalSeconds;
    const hours = Math.floor(totalSeconds / 3600);
    const minutes = Math.floor(totalSeconds / 60) % 60;
    const seconds = totalSeconds % 60;

    readout.textContent = [hours, minutes, seconds].map(part => digits.format(part)).join(":");
    readout.dateTime = `PT${hours}H${minutes}M${seconds}S`;
    clock.style.setProperty("--desk-clock-hour", `${totalSeconds / 120}deg`);
    clock.style.setProperty("--desk-clock-minute", `${totalSeconds / 10}deg`);
    clock.style.setProperty("--desk-clock-second", `${totalSeconds * 6}deg`);
  }

  function refreshClock() {
    if (visibleSince === null || document.hidden) return;
    const elapsed = elapsedNow();
    renderTime(Math.floor(elapsed / 1000));

    if (review && !session.reviewShown && elapsed >= REVIEW_AT_MS) {
      session.reviewShown = true;
      save(elapsed);
      review.hidden = false;
      reviewStatus.textContent = review.querySelector("p").textContent;
      document.dispatchEvent(new CustomEvent("obscura:sound", { detail: "clock" }));
    }
  }

  function resume() {
    if (ended || document.hidden || visibleSince !== null) return;
    visibleSince = performance.now();
    if (clock) {
      refreshClock();
      updateTimer = window.setInterval(refreshClock, 1000);
    }
  }

  function pause() {
    window.clearInterval(updateTimer);
    if (visibleSince === null) return;
    session.elapsedMs = elapsedNow();
    visibleSince = null;
    if (!ended) save(session.elapsedMs);
  }

  renderTime(Math.floor((session?.elapsedMs ?? 0) / 1000));
  if (!session) return;
  if (waiting) waiting.hidden = true;

  review?.querySelector("[data-ob-desk-review-dismiss]").addEventListener("click", () => {
    review.hidden = true;
    reviewStatus.textContent = "";
    readout.focus({ preventScroll: true });
  });

  document.addEventListener("visibilitychange", () => {
    if (document.hidden) pause();
    else resume();
  });

  window.addEventListener("pagehide", () => {
    pause();
    ended = true;
  });

  document.addEventListener("obscura:signing-out", () => {
    ended = true;
    pause();
    if (review) review.hidden = true;
    if (reviewStatus) reviewStatus.textContent = "";
    session.elapsedMs = 0;
    session.reviewShown = false;
    renderTime(0);
    if (waiting) waiting.hidden = false;
    try {
      sessionStorage.removeItem(key);
    } catch {
      // There may be no accessible session store to clear.
    }
  }, { once: true });

  resume();
}

const accountKey = document.body.dataset.obAccountKey;
if (accountKey) {
  setupInvestigationClock(accountKey, document.body.dataset.obClockCase === "true");
}
