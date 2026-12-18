export function normalizeRotation(degrees) {
  const snapped = ((Math.round(Number(degrees) || 0) % 360) + 360) % 360;
  if (snapped === 90 || snapped === 180 || snapped === 270) return snapped;
  return 0;
}

export function getRotatedSize(contentWidth, contentHeight, rotationDegrees) {
  return normalizeRotation(rotationDegrees) === 90 || normalizeRotation(rotationDegrees) === 270
    ? { width: contentHeight, height: contentWidth }
    : { width: contentWidth, height: contentHeight };
}

export function clampTransform(state, viewportWidth, viewportHeight, contentWidth, contentHeight, minScale = 1, maxScale = 4) {
  const rotation = normalizeRotation(state.rotation);
  const scale = Math.min(maxScale, Math.max(minScale, Number(state.scale) || minScale));
  const eff = getRotatedSize(contentWidth, contentHeight, rotation);
  const maxTx = Math.max(0, (eff.width * scale - viewportWidth) / 2);
  const maxTy = Math.max(0, (eff.height * scale - viewportHeight) / 2);

  const tx = Math.min(maxTx, Math.max(-maxTx, Number(state.tx) || 0));
  const ty = Math.min(maxTy, Math.max(-maxTy, Number(state.ty) || 0));

  return { scale, tx, ty, rotation };
}

export function zoomAboutPoint(state, nextScale, focalX, focalY, viewportWidth, viewportHeight, contentWidth, contentHeight, minScale = 1, maxScale = 4) {
  const clampedScale = Math.min(maxScale, Math.max(minScale, Number(nextScale) || minScale));
  const ratio = state.scale > 0 ? clampedScale / state.scale : 1;
  const cx = viewportWidth / 2;
  const cy = viewportHeight / 2;
  const relX = focalX - cx - state.tx;
  const relY = focalY - cy - state.ty;
  const tx = state.tx - relX * (ratio - 1);
  const ty = state.ty - relY * (ratio - 1);

  return clampTransform(
    { scale: clampedScale, tx, ty, rotation: state.rotation },
    viewportWidth, viewportHeight, contentWidth, contentHeight, minScale, maxScale
  );
}

export function normalizedToViewport(normX, normY, viewportWidth, viewportHeight, contentWidth, contentHeight, state) {
  const dx = (normX - 0.5) * contentWidth;
  const dy = (normY - 0.5) * contentHeight;
  const rot = normalizeRotation(state.rotation);

  let rx = dx;
  let ry = dy;
  if (rot === 90) { rx = -dy; ry = dx; }
  else if (rot === 180) { rx = -dx; ry = -dy; }
  else if (rot === 270) { rx = dy; ry = -dx; }

  return {
    x: viewportWidth / 2 + state.tx + rx * state.scale,
    y: viewportHeight / 2 + state.ty + ry * state.scale
  };
}

export function viewportToNormalized(viewX, viewY, viewportWidth, viewportHeight, contentWidth, contentHeight, state) {
  if (contentWidth <= 0 || contentHeight <= 0 || state.scale <= 0) {
    return { x: 0.5, y: 0.5 };
  }

  const sx = (viewX - viewportWidth / 2 - state.tx) / state.scale;
  const sy = (viewY - viewportHeight / 2 - state.ty) / state.scale;
  const rot = normalizeRotation(state.rotation);

  let dx = sx;
  let dy = sy;
  if (rot === 90) { dx = sy; dy = -sx; }
  else if (rot === 180) { dx = -sx; dy = -sy; }
  else if (rot === 270) { dx = -sy; dy = sx; }

  return {
    x: Math.min(1, Math.max(0, 0.5 + dx / contentWidth)),
    y: Math.min(1, Math.max(0, 0.5 + dy / contentHeight))
  };
}

export function focusNormalizedPoint(normX, normY, targetScale, viewportWidth, viewportHeight, contentWidth, contentHeight, rotation, minScale = 1, maxScale = 4) {
  const rot = normalizeRotation(rotation);
  const scale = Math.min(maxScale, Math.max(minScale, Number(targetScale) || 2));
  const dx = (normX - 0.5) * contentWidth;
  const dy = (normY - 0.5) * contentHeight;

  let rx = dx;
  let ry = dy;
  if (rot === 90) { rx = -dy; ry = dx; }
  else if (rot === 180) { rx = -dx; ry = -dy; }
  else if (rot === 270) { rx = dy; ry = -dx; }

  return clampTransform(
    { scale, tx: -rx * scale, ty: -ry * scale, rotation: rot },
    viewportWidth, viewportHeight, contentWidth, contentHeight, minScale, maxScale
  );
}

export function computeCropBox(detail) {
  const hasExplicit = detail.cropX != null && detail.cropY != null
    && detail.cropWidth != null && detail.cropHeight != null
    && Number(detail.cropWidth) > 0 && Number(detail.cropHeight) > 0;

  if (hasExplicit) {
    const x = Math.min(1, Math.max(0, Number(detail.cropX)));
    const y = Math.min(1, Math.max(0, Number(detail.cropY)));
    return {
      x,
      y,
      width: Math.min(1 - x, Number(detail.cropWidth)),
      height: Math.min(1 - y, Number(detail.cropHeight))
    };
  }

  const size = 0.28;
  const cx = Math.min(1 - size, Math.max(0, Number(detail.x) - size / 2));
  const cy = Math.min(1 - size, Math.max(0, Number(detail.y) - size / 2));
  return { x: cx, y: cy, width: size, height: size };
}
