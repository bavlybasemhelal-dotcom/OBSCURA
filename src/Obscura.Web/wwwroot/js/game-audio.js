const preferencesKey = "obscura.audio.preferences.v1";
const sessionKey = "obscura.audio.enabled-tab.v1";
const positionKey = "obscura.audio.position.v1";
const caseKey = "obscura.audio.case.v1";
const defaults = { enabled: false, muted: false, master: 100, music: 30, effects: 60 };
const effectLevels = {
  clock: .55, drawer: .72, paper: .57, file: .66, stamp: .72, clue: .76,
  transition: .55, door: .65, unlock: .72, archivist: .29
};
const musicTracks = new Set(["archive", "investigation", "suspense", "tension"]);

function readStorage(store, key) {
  try { return window[store].getItem(key); } catch { return null; }
}

function writeStorage(store, key, value) {
  try {
    if (value === null) window[store].removeItem(key);
    else window[store].setItem(key, value);
    return true;
  } catch { return false; }
}

function numberInRange(value, fallback) {
  return Number.isFinite(value) ? Math.round(Math.min(100, Math.max(0, value))) : fallback;
}

function readPreferences(raw) {
  let saved;
  try { saved = JSON.parse(raw); } catch { return { ...defaults }; }
  return {
    enabled: saved?.enabled === true,
    muted: saved?.muted === true,
    master: numberInRange(saved?.master, defaults.master),
    music: numberInRange(saved?.music, defaults.music),
    effects: numberInRange(saved?.effects, defaults.effects)
  };
}

const { obSoundBase: base, obSoundscape: zone, obSoundCase: currentCase, obSoundRain: rain } = document.body.dataset;
if (base) {
  const openButton = document.querySelector("[data-ob-audio-open]");
  const panel = document.querySelector("[data-ob-audio-settings]");
  const enable = panel?.querySelector("[data-ob-audio-enabled]");
  const mute = panel?.querySelector("[data-ob-audio-mute]");
  const sliders = [...(panel?.querySelectorAll("[data-ob-audio-level]") ?? [])];
  const percentage = new Intl.NumberFormat(document.documentElement.lang, { style: "percent" });
  const music = musicTracks.has(zone) ? zone : null;
  const AudioContextType = window.AudioContext || window.webkitAudioContext;
  const sounds = new Map();
  const cinematics = new Map();
  const effectBuffers = new Map();
  const activeEffects = new Map();
  let preferences = readPreferences(readStorage("localStorage", preferencesKey) ?? readStorage("sessionStorage", preferencesKey));
  let unlocked = readStorage("sessionStorage", sessionKey) === "1";
  let pageActive = true;
  let signingOut = false;
  let context;
  let transitionPending = Boolean(currentCase && preferences.enabled && unlocked && !preferences.muted
    && preferences.master > 0 && preferences.effects > 0
    && currentCase !== readStorage("sessionStorage", caseKey));
  if (zone) writeStorage("sessionStorage", caseKey, currentCase ?? null);

  function canPlayGameAudio() {
    return preferences.enabled && unlocked && !preferences.muted && !signingOut && pageActive && !document.hidden;
  }

  function volumeFor(entry) {
    if (preferences.muted) return 0;
    const master = preferences.master / 100;
    if (entry.channel === "voice") return master;
    const playingCinematics = [...cinematics.keys()].filter(video => !video.paused && !video.ended);
    if (playingCinematics.some(video => video.hasAttribute("data-ob-completion-video"))) return 0;
    const speaking = playingCinematics.some(video => !video.muted);
    const duck = speaking ? (entry.loop ? .22 : .4) : 1;
    return master * (preferences[entry.channel] / 100) * entry.level * duck;
  }

  function setVolume(entry) {
    const { audio } = entry;
    const volume = volumeFor(entry);
    if (context?.state === "running" && !entry.source) {
      entry.source = context.createMediaElementSource(audio);
      entry.gain = context.createGain();
      entry.gain.gain.value = volume;
      entry.source.connect(entry.gain);
      entry.gain.connect(context.destination);
    }
    if (entry.gain) {
      // A Web Audio gain is needed where a mobile browser ignores the element's volume property.
      entry.gain.gain.setTargetAtTime(volume, context.currentTime, .045);
      audio.volume = 1;
    } else {
      audio.volume = volume;
    }
    audio.muted = volume === 0 || audio.dataset.obAutoplayMuted === "true";
  }

  function applyVolumes() {
    for (const entry of cinematics.values()) setVolume(entry);
    for (const entry of sounds.values()) setVolume(entry);
    for (const entry of activeEffects.values()) {
      entry.gain?.gain.setTargetAtTime(volumeFor(entry), context.currentTime, .045);
    }
  }

  function activateMixer() {
    if (!context && AudioContextType) {
      try { context = new AudioContextType(); } catch { /* The element handles playback on its own. */ }
      context?.addEventListener("statechange", applyVolumes);
    }
    if (context && context.state !== "running") void context.resume().catch(() => {});
  }

  function activateAudio() {
    unlocked = true;
    writeStorage("sessionStorage", sessionKey, "1");
    activateMixer();
    syncLoops();
  }

  function savedMusicPosition() {
    try {
      const saved = JSON.parse(readStorage("sessionStorage", positionKey));
      return saved?.track === music && Number.isFinite(saved.position) && saved.position >= 0 ? saved.position : 0;
    } catch { return 0; }
  }

  function getSound(name, channel, level, loop = false) {
    if (sounds.has(name)) return sounds.get(name);
    const audio = new Audio();
    audio.preload = "none";
    audio.loop = loop;
    const entry = { audio, channel, level, loop, pending: false, failed: false };
    audio.addEventListener("error", () => { entry.failed = true; });
    if (name === music) {
      const saved = savedMusicPosition();
      if (saved > 0) {
        audio.addEventListener("loadedmetadata", () => {
          if (saved < audio.duration && audio.currentTime < 1) audio.currentTime = saved;
        }, { once: true });
      }
    }
    audio.src = base + name + ".mp3";
    sounds.set(name, entry);
    return entry;
  }

  function start(entry) {
    if (entry.pending || entry.failed || !entry.audio.paused) return;
    entry.pending = true;
    setVolume(entry);
    void entry.audio.play().catch(() => {}).finally(() => { entry.pending = false; });
  }

  function canPlayEffects() {
    return canPlayGameAudio() && preferences.master > 0 && preferences.effects > 0;
  }

  function loadEffect(name) {
    if (!effectBuffers.has(name)) {
      const buffer = fetch(base + name + ".mp3").then(async response => {
        if (!response.ok) throw new Error("Sound file unavailable");
        return context.decodeAudioData(await response.arrayBuffer());
      });
      effectBuffers.set(name, buffer);
    }
    return effectBuffers.get(name);
  }

  async function playBufferedEffect(name) {
    const entry = { channel: "effects", level: effectLevels[name] };
    activeEffects.set(name, entry);
    const finish = () => {
      if (activeEffects.get(name) === entry) activeEffects.delete(name);
      entry.source?.disconnect();
      entry.gain?.disconnect();
    };

    try {
      const buffer = await loadEffect(name);
      if (activeEffects.get(name) !== entry || !canPlayEffects() || context.state !== "running") {
        finish();
        return;
      }
      entry.source = context.createBufferSource();
      entry.source.buffer = buffer;
      entry.gain = context.createGain();
      entry.gain.gain.value = volumeFor(entry);
      entry.source.connect(entry.gain);
      entry.gain.connect(context.destination);
      entry.source.addEventListener("ended", finish, { once: true });
      entry.source.start();
    } catch {
      const stillRequested = activeEffects.get(name) === entry;
      finish();
      if (stillRequested && canPlayEffects()) start(getSound(name, "effects", effectLevels[name]));
    }
  }

  function playEffect(name) {
    if (!Object.hasOwn(effectLevels, name) || !canPlayEffects()) return;
    if (context?.state === "running") {
      if (activeEffects.size < 3 && !activeEffects.has(name)) void playBufferedEffect(name);
    } else {
      start(getSound(name, "effects", effectLevels[name]));
    }
  }

  function syncLoops() {
    const allowed = canPlayGameAudio() && preferences.master > 0;
    if (music) {
      if (allowed && preferences.music > 0) start(getSound(music, "music", 1, true));
      else sounds.get(music)?.audio.pause();
    }
    if (rain === "true") {
      if (allowed && preferences.effects > 0) start(getSound("rain", "effects", .34, true));
      else sounds.get("rain")?.audio.pause();
    }
    if (!allowed || !preferences.effects) {
      for (const { audio } of sounds.values()) if (!audio.loop) audio.pause();
      for (const entry of activeEffects.values()) entry.source?.stop();
      activeEffects.clear();
    }
    if (transitionPending && allowed && preferences.effects > 0) {
      transitionPending = false;
      playEffect("transition");
    }
    applyVolumes();
  }

  function registerCinematic(video) {
    if (!(video instanceof HTMLMediaElement) || cinematics.has(video)) return;
    const controller = new AbortController();
    const entry = { audio: video, channel: "voice", level: 1, controller };
    cinematics.set(video, entry);
    for (const event of ["play", "pause", "ended"]) {
      video.addEventListener(event, applyVolumes, { signal: controller.signal });
    }
    setVolume(entry);
  }

  function unregisterCinematic(video) {
    const entry = cinematics.get(video);
    if (!entry) return;
    cinematics.delete(video);
    entry.controller.abort();
    entry.source?.disconnect();
    entry.gain?.disconnect();
    applyVolumes();
  }

  function renderSettings() {
    openButton?.toggleAttribute("data-muted", preferences.muted || preferences.master === 0);
    if (enable) enable.checked = preferences.enabled;
    if (mute) mute.checked = preferences.muted;
    for (const slider of sliders) {
      const value = preferences[slider.dataset.obAudioLevel];
      slider.value = String(value);
      slider.parentElement.querySelector("output").textContent = percentage.format(value / 100);
    }
  }

  function savePreferences() {
    const value = JSON.stringify(preferences);
    if (!writeStorage("localStorage", preferencesKey, value)) writeStorage("sessionStorage", preferencesKey, value);
    renderSettings();
    syncLoops();
  }

  if (openButton && panel?.showModal) {
    openButton.hidden = false;
    openButton.addEventListener("click", () => panel.showModal());
    panel.addEventListener("close", () => openButton.focus({ preventScroll: true }));
    enable.addEventListener("change", () => {
      preferences.enabled = enable.checked;
      if (preferences.enabled) activateAudio();
      savePreferences();
    });
    mute.addEventListener("change", () => {
      preferences.muted = mute.checked;
      savePreferences();
    });
    for (const slider of sliders) {
      slider.addEventListener("input", () => {
        activateMixer();
        preferences[slider.dataset.obAudioLevel] = slider.valueAsNumber;
        savePreferences();
      });
    }
  }

  document.addEventListener("click", event => {
    if (!event.isTrusted) return;
    if (preferences.enabled && (!unlocked || (AudioContextType && context?.state !== "running"))) activateAudio();
    else {
      if (preferences.master !== 100 && cinematics.size) activateMixer();
      if (canPlayGameAudio()) syncLoops();
    }
  }, { capture: true });
  document.addEventListener("obscura:sound", event => playEffect(event.detail));
  document.addEventListener("obscura:cinematic-audio-start", event => registerCinematic(event.detail));
  document.addEventListener("obscura:cinematic-audio-stop", event => unregisterCinematic(event.detail));
  document.addEventListener("visibilitychange", syncLoops);
  window.addEventListener("storage", event => {
    if (event.key !== preferencesKey) return;
    preferences = readPreferences(event.newValue);
    renderSettings();
    syncLoops();
  });
  window.addEventListener("pagehide", () => {
    pageActive = false;
    const position = sounds.get(music)?.audio.currentTime;
    if (position > 0 && !signingOut) writeStorage("sessionStorage", positionKey, JSON.stringify({ track: music, position }));
    syncLoops();
  });
  window.addEventListener("pageshow", () => {
    pageActive = true;
    syncLoops();
  });
  document.addEventListener("obscura:signing-out", () => {
    signingOut = true;
    unlocked = false;
    for (const key of [sessionKey, positionKey, caseKey]) writeStorage("sessionStorage", key, null);
    for (const video of cinematics.keys()) video.pause();
    syncLoops();
  }, { once: true });

  renderSettings();
  syncLoops();
}
