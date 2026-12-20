const meterTracks = new WeakMap();

export function updateProgressMeter(meter, value) {
  if (!meter) return;

  const previousValue = meter.value;
  meter.value = value;
  let track = meterTracks.get(meter);

  if (!track) {
    track = document.createElement("span");
    track.className = "ob-progress-track";
    track.setAttribute("aria-hidden", "true");
    const fill = document.createElement("span");
    fill.className = "ob-progress-fill";
    track.appendChild(fill);
    meter.after(track);
    meter.classList.add("ob-progress-native");
    meterTracks.set(meter, track);
  } else {
    if (previousValue === meter.value) return;
    track.toggleAttribute("data-advancing", meter.value > previousValue);
  }

  track.style.setProperty("--ob-progress-fill", String(meter.value / meter.max));
}
