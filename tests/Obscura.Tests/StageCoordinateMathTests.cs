using Obscura.Web.Services.Cases;
using Xunit;

namespace Obscura.Tests;

public sealed class StageCoordinateMathTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(90)]
    [InlineData(180)]
    [InlineData(270)]
    public void NormalizedAndViewportRoundTripAcrossAllRotations(int rotation)
    {
        var state = new StageTransformState(Scale: 2.0, TranslateX: 40, TranslateY: -25, RotationDegrees: rotation);
        var view = StageCoordinateMath.NormalizedToViewport(0.25, 0.70, 800, 600, 600, 400, state);
        var back = StageCoordinateMath.ViewportToNormalized(view.X, view.Y, 800, 600, 600, 400, state);

        Assert.InRange(Math.Abs(back.X - 0.25), 0, 1e-6);
        Assert.InRange(Math.Abs(back.Y - 0.70), 0, 1e-6);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(90)]
    [InlineData(180)]
    [InlineData(270)]
    public void FocusNormalizedPointCentersTargetInsideViewportEvenWhenRotated(int rotation)
    {
        var focused = StageCoordinateMath.FocusNormalizedPoint(0.65, 0.40, 2.5, 800, 600, 800, 600, rotation);
        var projected = StageCoordinateMath.NormalizedToViewport(0.65, 0.40, 800, 600, 800, 600, focused);

        Assert.InRange(Math.Abs(projected.X - 400), 0, 1e-6);
        Assert.InRange(Math.Abs(projected.Y - 300), 0, 1e-6);
    }

    [Fact]
    public void ClampAdaptsToViewportResizeAndRotationBounds()
    {
        var wide = StageCoordinateMath.Clamp(new StageTransformState(2.0, 9999, -9999, 90), 800, 600, 600, 400);
        // Rotated 90 deg -> effective width = 400*2 = 800 (maxTx = 0), effective height = 600*2 = 1200 (maxTy = 300).
        Assert.Equal(0, wide.TranslateX);
        Assert.Equal(-300, wide.TranslateY);

        var resized = StageCoordinateMath.Clamp(wide, 400, 600, 600, 400);
        // Narrower viewport (400px) -> maxTx = (800 - 400)/2 = 200.
        Assert.Equal(0, resized.TranslateX);
        Assert.Equal(-300, resized.TranslateY);
    }
}
