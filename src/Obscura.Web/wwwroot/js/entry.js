const reducedMotion = window.matchMedia("(prefers-reduced-motion: reduce)");

function showImageState(frame) {
    const image = frame.querySelector(".cinematic-visual img");
    const loading = frame.querySelector("[data-image-loading]");
    const unavailable = frame.querySelector("[data-image-error]");
    if (!image || !loading || !unavailable) return null;

    function update() {
        loading.hidden = image.complete;
        const failed = image.complete && image.naturalWidth === 0;
        unavailable.hidden = !failed;
        image.classList.toggle("cinematic-image-failed", failed);
    }

    image.addEventListener("load", update);
    image.addEventListener("error", update);
    update();
    return image;
}

function setupParallax(frame, image) {
    let pendingFrame;
    let offsetX = 0;
    let offsetY = 0;

    function draw() {
        if (pendingFrame !== undefined) return;
        pendingFrame = window.requestAnimationFrame(() => {
            pendingFrame = undefined;
            image.style.setProperty("--entry-offset-x", offsetX + "px");
            image.style.setProperty("--entry-offset-y", offsetY + "px");
        });
    }

    function reset() {
        offsetX = 0;
        offsetY = 0;
        draw();
    }

    function move(event) {
        if (reducedMotion.matches || image.classList.contains("cinematic-image-failed")) return;
        const bounds = image.parentElement.getBoundingClientRect();
        const limit = event.pointerType === "touch" ? 12 : 20;
        const relativeX = Math.min(1, Math.max(0, (event.clientX - bounds.left) / bounds.width));
        const relativeY = Math.min(1, Math.max(0, (event.clientY - bounds.top) / bounds.height));
        offsetX = (0.5 - relativeX) * limit;
        offsetY = (0.5 - relativeY) * limit;
        draw();
    }

    frame.addEventListener("pointermove", move, { passive: true });
    frame.addEventListener("pointerdown", event => {
        if (event.pointerType === "touch") move(event);
    }, { passive: true });
    for (const event of ["pointerleave", "pointerup", "pointercancel"]) {
        frame.addEventListener(event, reset, { passive: true });
    }
    reducedMotion.addEventListener("change", reset);
}

for (const frame of document.querySelectorAll("[data-cinematic-frame]")) {
    const image = showImageState(frame);
    if (image) setupParallax(frame, image);
}
