const opening = document.querySelector("[data-ob-opening]");

if (opening) {
  const account = document.body.dataset.obAccountKey;
  const seenKey = /^[a-f0-9]{24}$/.test(account) ? "obscura.opening.v1:" + account : "";
  const skip = opening.querySelector("[data-ob-opening-skip]");
  const reducedMotion = window.matchMedia("(prefers-reduced-motion: reduce)");

  function readWatched() {
    if (!seenKey) return false;
    for (const name of ["localStorage", "sessionStorage"]) {
      try {
        if (window[name].getItem(seenKey) === "1") return true;
      } catch {
        // A restricted browser can still use the skip link.
      }
    }
    return false;
  }

  function rememberWatched() {
    if (!seenKey) return;
    for (const name of ["localStorage", "sessionStorage"]) {
      try {
        window[name].setItem(seenKey, "1");
        return;
      } catch {
        // Use the next storage option when available.
      }
    }
  }

  if (readWatched() || reducedMotion.matches) {
    window.location.replace(skip.href);
  } else {
    const video = opening.querySelector("[data-ob-opening-video]");
    let leaving = false;

    function enterArchive(remember = false) {
      if (leaving) return;
      leaving = true;
      if (remember) rememberWatched();
      video.pause();
      window.location.replace(skip.href);
    }

    async function start() {
      video.hidden = false;
      video.src = window.matchMedia("(orientation: portrait)").matches ? video.dataset.portraitSrc : video.dataset.src;
      document.dispatchEvent(new CustomEvent("obscura:cinematic-audio-start", { detail: video }));
      try {
        await video.play();
      } catch (error) {
        if (leaving) return;
        if (error.name === "NotAllowedError") {
          video.dataset.obAutoplayMuted = "true";
          video.muted = true;
          try {
            await video.play();
            return;
          } catch {
            // Continue if this browser also prevents muted playback.
          }
        }
        enterArchive();
      }
    }

    video.addEventListener("ended", () => enterArchive(true));
    video.addEventListener("error", () => enterArchive());
    skip.addEventListener("click", event => {
      if (event.ctrlKey || event.metaKey || event.shiftKey || event.altKey) return;
      event.preventDefault();
      enterArchive(true);
    });
    document.addEventListener("keydown", event => {
      if (event.key === "Escape") enterArchive(true);
    });
    reducedMotion.addEventListener("change", event => {
      if (event.matches) enterArchive();
    });
    window.addEventListener("pagehide", () => video.pause());
    window.addEventListener("pageshow", event => {
      if (event.persisted) window.location.replace(skip.href);
    });
    void start();
  }
}
