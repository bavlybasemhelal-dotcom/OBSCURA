using System.Text.RegularExpressions;
using Obscura.Web.Models.Cases;
using Obscura.Web.Models.Cases.Private;

namespace Obscura.Web.Services.Cases;

public static class CaseAuthoringRules
{
    private static readonly Regex KeyOrSlugRegex = new(@"^[a-z0-9]+(-[a-z0-9]+)*$", RegexOptions.Compiled | RegexOptions.CultureInvariant);
    private static readonly Regex CaseCodeRegex = new(@"^[A-Z0-9]+(-[A-Z0-9]+)*$", RegexOptions.Compiled | RegexOptions.CultureInvariant);

    public static bool HasBothLanguages(string? english, string? arabic) =>
        !string.IsNullOrWhiteSpace(english) && !string.IsNullOrWhiteSpace(arabic);

    public static bool IsValidKeyOrSlug(string? value) =>
        !string.IsNullOrWhiteSpace(value) && KeyOrSlugRegex.IsMatch(value);

    public static bool IsValidCaseCode(string? value) =>
        !string.IsNullOrWhiteSpace(value) && CaseCodeRegex.IsMatch(value);

    public static bool IsNormalizedPoint(decimal x, decimal y) =>
        x is >= 0 and <= 1 && y is >= 0 and <= 1;

    public static bool IsOptionalCropInBounds(decimal? x, decimal? y, decimal? width, decimal? height) =>
        (x, y, width, height) switch
        {
            (null, null, null, null) => true,
            (decimal left, decimal top, decimal w, decimal h) =>
                IsNormalizedPoint(left, top) && w is > 0 and <= 1 && h is > 0 and <= 1
                && left + w <= 1 && top + h <= 1,
            _ => false
        };

    public static bool IsSingleToolFlag(EvidenceTools tool) =>
        tool == EvidenceTools.None || tool is EvidenceTools.Magnifier or EvidenceTools.Flashlight
            or EvidenceTools.Ultraviolet or EvidenceTools.Scanner or EvidenceTools.Compare;

    public static (Guid First, Guid Second) CanonicalEvidencePair(Guid a, Guid b) =>
        string.Compare(a.ToString("D"), b.ToString("D"), StringComparison.Ordinal) <= 0
            ? (a, b)
            : (b, a);

    public static bool HasValidWeights(EvaluationSettings settings)
    {
        int[] weights = [settings.SuspectWeight, settings.MotiveWeight, settings.EvidenceWeight, settings.HintsWeight];
        return weights.All(weight => weight is >= 0 and <= 100) && weights.Sum() == 100;
    }

    public static bool HasValidPuzzleAnswers(PuzzleKind kind, IReadOnlyCollection<PuzzleOption> options,
        IReadOnlyCollection<PuzzleAnswer> answers)
    {
        var optionIds = options.Select(option => option.Id).ToHashSet();
        bool UsesOption(PuzzleAnswer answer) => answer.PuzzleOptionId is Guid id && optionIds.Contains(id)
            && answer.TextEn is null && answer.TextAr is null && answer.Number is null;

        return kind switch
        {
            PuzzleKind.Choice => options.Count >= 2 && answers.Count == 1 && answers.All(UsesOption),
            PuzzleKind.Text => options.Count == 0 && answers.Count > 0 && answers.All(answer =>
                answer.PuzzleOptionId is null && answer.Number is null && HasBothLanguages(answer.TextEn, answer.TextAr)),
            PuzzleKind.Number => options.Count == 0 && answers.Count > 0 && answers.All(answer =>
                answer.PuzzleOptionId is null && answer.TextEn is null && answer.TextAr is null && answer.Number.HasValue),
            PuzzleKind.Order => options.Count >= 2 && answers.Count == optionIds.Count && answers.All(UsesOption)
                && optionIds.SetEquals(answers.Select(answer => answer.PuzzleOptionId!.Value)),
            _ => false
        };
    }
}
