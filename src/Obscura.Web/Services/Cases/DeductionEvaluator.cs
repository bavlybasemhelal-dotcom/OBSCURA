using Obscura.Web.Models.Cases.Private;

namespace Obscura.Web.Services.Cases;

public sealed record DeductionScoreBreakdown(
    int SuspectScore,
    int SuspectWeight,
    int MotiveScore,
    int MotiveWeight,
    int EvidenceScore,
    int EvidenceWeight,
    int HintsScore,
    int HintsWeight,
    int TotalScore);

public sealed record DeductionEvaluationOutcome(
    bool IsCorrect,
    bool SuspectCorrect,
    bool MotiveCorrect,
    bool EvidenceComplete,
    bool HasIrrelevantEvidence,
    int MatchedRequiredCount,
    int TotalRequiredCount,
    int MatchedOptionalCount,
    int IrrelevantCount,
    DeductionScoreBreakdown Scores);

/// <summary>
/// Deterministic server-side final deduction evaluator.
/// Formula (default weights 40 / 20 / 30 / 10; configured non-negative weights summing to 100):
/// - SuspectScore  = SuspectCorrect ? SuspectWeight : 0
/// - MotiveScore   = MotiveCorrect ? MotiveWeight : 0
/// - EvidenceScore = Clamp(RoundAwayFromZero(EvidenceWeight * (MatchedRequired / TotalRequired)
///                     - IrrelevantCount * (EvidenceWeight / Max(2, TotalRequired + 1))), 0, EvidenceWeight)
///                   (Authored optional SolutionEvidence items with IsRequired=false carry zero penalty;
///                    non-solution evidence items incur a clear penalty so select-all cannot maximize score.)
/// - HintsScore    = Clamp(HintsWeight - EffectiveHintPenalty, 0, HintsWeight)
///                   where EffectiveHintPenalty = HintCostUsed > 0 ? HintCostUsed : HintCount * 2 (bounded UX metric).
/// - TotalScore    = Clamp(SuspectScore + MotiveScore + EvidenceScore + HintsScore, 0, 100).
/// - IsCorrect     = SuspectCorrect &amp;&amp; MotiveCorrect &amp;&amp; MatchedRequired == TotalRequired &amp;&amp; IrrelevantCount == 0.
/// </summary>
public static class DeductionEvaluator
{
    public static DeductionEvaluationOutcome Evaluate(
        CaseSolution solution,
        IReadOnlyCollection<SolutionEvidence> solutionEvidence,
        EvaluationSettings? settings,
        Guid submittedCharacterId,
        Guid submittedMotiveOptionId,
        IReadOnlyCollection<Guid> submittedEvidenceIds,
        int hintCount,
        int hintCostUsed)
    {
        var suspectWeight = settings?.SuspectWeight ?? 40;
        var motiveWeight = settings?.MotiveWeight ?? 20;
        var evidenceWeight = settings?.EvidenceWeight ?? 30;
        var hintsWeight = settings?.HintsWeight ?? 10;

        var suspectCorrect = solution.CorrectCharacterId.HasValue
            && submittedCharacterId == solution.CorrectCharacterId.Value;
        var motiveCorrect = solution.CorrectMotiveOptionId.HasValue
            && submittedMotiveOptionId == solution.CorrectMotiveOptionId.Value;

        var requiredIds = solutionEvidence
            .Where(se => se.IsRequired)
            .Select(se => se.EvidenceId)
            .ToHashSet();
        var optionalIds = solutionEvidence
            .Where(se => !se.IsRequired)
            .Select(se => se.EvidenceId)
            .ToHashSet();

        var distinctSubmitted = submittedEvidenceIds.ToHashSet();
        var matchedRequiredCount = distinctSubmitted.Count(id => requiredIds.Contains(id));
        var matchedOptionalCount = distinctSubmitted.Count(id => !requiredIds.Contains(id) && optionalIds.Contains(id));
        var irrelevantCount = distinctSubmitted.Count(id => !requiredIds.Contains(id) && !optionalIds.Contains(id));

        var suspectScore = suspectCorrect ? suspectWeight : 0;
        var motiveScore = motiveCorrect ? motiveWeight : 0;

        var evidenceScore = 0;
        if (requiredIds.Count > 0 && evidenceWeight > 0)
        {
            var requiredFraction = (double)matchedRequiredCount / requiredIds.Count;
            var rawEvidence = evidenceWeight * requiredFraction;
            var penaltyPerIrrelevant = evidenceWeight / Math.Max(2.0, requiredIds.Count + 1.0);
            var adjusted = rawEvidence - (irrelevantCount * penaltyPerIrrelevant);
            evidenceScore = Math.Clamp((int)Math.Round(adjusted, MidpointRounding.AwayFromZero), 0, evidenceWeight);
        }

        // Client hint counters are non-competitive UX metrics, bounded to avoid overflow.
        var boundedHintCount = Math.Clamp(hintCount, 0, 100);
        var boundedHintCost = Math.Clamp(hintCostUsed, 0, 10000);
        var effectiveHintPenalty = boundedHintCost > 0 ? boundedHintCost : boundedHintCount * 2;
        var hintsScore = Math.Clamp(hintsWeight - Math.Min(hintsWeight, effectiveHintPenalty), 0, hintsWeight);

        var totalScore = Math.Clamp(suspectScore + motiveScore + evidenceScore + hintsScore, 0, 100);
        var evidenceComplete = requiredIds.Count > 0 && matchedRequiredCount == requiredIds.Count;
        var hasIrrelevant = irrelevantCount > 0;
        var isCorrect = suspectCorrect && motiveCorrect && evidenceComplete && !hasIrrelevant;

        return new DeductionEvaluationOutcome(
            isCorrect,
            suspectCorrect,
            motiveCorrect,
            evidenceComplete,
            hasIrrelevant,
            matchedRequiredCount,
            requiredIds.Count,
            matchedOptionalCount,
            irrelevantCount,
            new DeductionScoreBreakdown(
                suspectScore, suspectWeight,
                motiveScore, motiveWeight,
                evidenceScore, evidenceWeight,
                hintsScore, hintsWeight,
                totalScore));
    }
}
