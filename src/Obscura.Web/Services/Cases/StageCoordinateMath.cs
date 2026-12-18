namespace Obscura.Web.Services.Cases;

public readonly record struct StageTransformState(
    double Scale,
    double TranslateX,
    double TranslateY,
    int RotationDegrees);

public readonly record struct StagePoint(double X, double Y);

public static class StageCoordinateMath
{
    public static int NormalizeRotation(int degrees)
    {
        var snapped = ((degrees % 360) + 360) % 360;
        return snapped switch
        {
            90 => 90,
            180 => 180,
            270 => 270,
            _ => 0
        };
    }

    public static (double Width, double Height) GetRotatedSize(double contentWidth, double contentHeight, int rotationDegrees) =>
        NormalizeRotation(rotationDegrees) is 90 or 270
            ? (contentHeight, contentWidth)
            : (contentWidth, contentHeight);

    public static StageTransformState Clamp(
        StageTransformState state,
        double viewportWidth,
        double viewportHeight,
        double contentWidth,
        double contentHeight,
        double minScale = 1.0,
        double maxScale = 4.0)
    {
        var rot = NormalizeRotation(state.RotationDegrees);
        var scale = Math.Clamp(state.Scale, minScale, maxScale);
        var (effW, effH) = GetRotatedSize(contentWidth, contentHeight, rot);
        var scaledW = effW * scale;
        var scaledH = effH * scale;

        var maxTx = Math.Max(0, (scaledW - viewportWidth) / 2.0);
        var maxTy = Math.Max(0, (scaledH - viewportHeight) / 2.0);

        return new StageTransformState(
            scale,
            Math.Clamp(state.TranslateX, -maxTx, maxTx),
            Math.Clamp(state.TranslateY, -maxTy, maxTy),
            rot);
    }

    public static StagePoint NormalizedToViewport(
        double normX,
        double normY,
        double viewportWidth,
        double viewportHeight,
        double contentWidth,
        double contentHeight,
        StageTransformState state)
    {
        var dx = (normX - 0.5) * contentWidth;
        var dy = (normY - 0.5) * contentHeight;
        var rot = NormalizeRotation(state.RotationDegrees);

        var (rx, ry) = rot switch
        {
            90 => (-dy, dx),
            180 => (-dx, -dy),
            270 => (dy, -dx),
            _ => (dx, dy)
        };

        return new StagePoint(
            (viewportWidth / 2.0) + state.TranslateX + (rx * state.Scale),
            (viewportHeight / 2.0) + state.TranslateY + (ry * state.Scale));
    }

    public static StagePoint ViewportToNormalized(
        double viewX,
        double viewY,
        double viewportWidth,
        double viewportHeight,
        double contentWidth,
        double contentHeight,
        StageTransformState state)
    {
        if (contentWidth <= 0 || contentHeight <= 0 || state.Scale <= 0)
        {
            return new StagePoint(0.5, 0.5);
        }

        var sx = (viewX - (viewportWidth / 2.0) - state.TranslateX) / state.Scale;
        var sy = (viewY - (viewportHeight / 2.0) - state.TranslateY) / state.Scale;
        var rot = NormalizeRotation(state.RotationDegrees);

        var (dx, dy) = rot switch
        {
            90 => (sy, -sx),
            180 => (-sx, -sy),
            270 => (-sy, sx),
            _ => (sx, sy)
        };

        return new StagePoint(
            Math.Clamp(0.5 + (dx / contentWidth), 0.0, 1.0),
            Math.Clamp(0.5 + (dy / contentHeight), 0.0, 1.0));
    }

    public static StageTransformState FocusNormalizedPoint(
        double normX,
        double normY,
        double targetScale,
        double viewportWidth,
        double viewportHeight,
        double contentWidth,
        double contentHeight,
        int rotationDegrees,
        double minScale = 1.0,
        double maxScale = 4.0)
    {
        var rot = NormalizeRotation(rotationDegrees);
        var scale = Math.Clamp(targetScale, minScale, maxScale);
        var dx = (normX - 0.5) * contentWidth;
        var dy = (normY - 0.5) * contentHeight;

        var (rx, ry) = rot switch
        {
            90 => (-dy, dx),
            180 => (-dx, -dy),
            270 => (dy, -dx),
            _ => (dx, dy)
        };

        var desired = new StageTransformState(scale, -rx * scale, -ry * scale, rot);
        return Clamp(desired, viewportWidth, viewportHeight, contentWidth, contentHeight, minScale, maxScale);
    }
}
