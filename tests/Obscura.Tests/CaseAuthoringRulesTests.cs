using Obscura.Web.Models.Cases;
using Obscura.Web.Models.Cases.Private;
using Obscura.Web.Services.Cases;
using Xunit;

namespace Obscura.Tests;

public sealed class CaseAuthoringRulesTests
{
    [Theory]
    [InlineData("0", "1", true)]
    [InlineData("1.000000001", "0", false)]
    [InlineData("0", "-0.1", false)]
    public void CoordinatesMustBeInsideTheImage(string x, string y, bool expected)
    {
        var culture = System.Globalization.CultureInfo.InvariantCulture;
        Assert.Equal(expected, CaseAuthoringRules.IsNormalizedPoint(decimal.Parse(x, culture), decimal.Parse(y, culture)));
    }

    [Fact]
    public void AnOptionalCropMustBeACompleteRectangleInsideTheImage()
    {
        Assert.True(CaseAuthoringRules.IsOptionalCropInBounds(null, null, null, null));
        Assert.False(CaseAuthoringRules.IsOptionalCropInBounds(0.1m, 0.1m, null, 0.5m));
        Assert.False(CaseAuthoringRules.IsOptionalCropInBounds(0.9m, 0.1m, 0.100000001m, 0.5m));
    }

    [Fact]
    public void WeightsMustBeBoundedAndSumToOneHundred()
    {
        Assert.True(CaseAuthoringRules.HasValidWeights(new EvaluationSettings()));
        Assert.False(CaseAuthoringRules.HasValidWeights(new EvaluationSettings { SuspectWeight = -1, MotiveWeight = 61 }));
        Assert.False(CaseAuthoringRules.HasValidWeights(new EvaluationSettings { EvidenceWeight = 31 }));
    }

    [Fact]
    public void OrderAnswerUsesEachAuthoredOptionExactlyOnce()
    {
        PuzzleOption first = new();
        PuzzleOption second = new();

        Assert.True(CaseAuthoringRules.HasValidPuzzleAnswers(PuzzleKind.Order, [first, second],
            [new() { PuzzleOptionId = second.Id }, new() { PuzzleOptionId = first.Id }]));
        Assert.False(CaseAuthoringRules.HasValidPuzzleAnswers(PuzzleKind.Order, [first, second],
            [new() { PuzzleOptionId = first.Id }, new() { PuzzleOptionId = first.Id }]));
    }

    [Fact]
    public void TextAnswerNeedsBothLocalesAndNumericAnswerNeedsANumber()
    {
        Assert.False(CaseAuthoringRules.HasValidPuzzleAnswers(PuzzleKind.Text, [], [new() { TextEn = "Archive" }]));
        Assert.True(CaseAuthoringRules.HasValidPuzzleAnswers(PuzzleKind.Text, [],
            [new() { TextEn = "Archive", TextAr = "الأرشيف" }]));
        Assert.True(CaseAuthoringRules.HasValidPuzzleAnswers(PuzzleKind.Number, [], [new() { Number = 12.5m }]));
    }
}
