using Microsoft.AspNetCore.DataProtection;
using Obscura.Web.Models.Cases.Private;
using Obscura.Web.Services.Cases;
using Xunit;

namespace Obscura.Tests;

public sealed class DeductionAndTicketTests
{
    [Fact]
    public void DeductionEvaluatorComputesExactAndWrongScoresDeterministically()
    {
        var culpritId = Guid.NewGuid();
        var innocentId = Guid.NewGuid();
        var correctMotiveId = Guid.NewGuid();
        var wrongMotiveId = Guid.NewGuid();
        var req1 = Guid.NewGuid();
        var req2 = Guid.NewGuid();
        var opt1 = Guid.NewGuid();
        var irrelevant1 = Guid.NewGuid();
        var irrelevant2 = Guid.NewGuid();

        var solution = new CaseSolution
        {
            CorrectCharacterId = culpritId,
            CorrectMotiveOptionId = correctMotiveId,
            ExplanationEn = "Official explanation.",
            ExplanationAr = "التفسير الرسمي."
        };
        SolutionEvidence[] proof =
        [
            new() { EvidenceId = req1, IsRequired = true, Weight = 50 },
            new() { EvidenceId = req2, IsRequired = true, Weight = 50 },
            new() { EvidenceId = opt1, IsRequired = false, Weight = 1 }
        ];
        var settings = new EvaluationSettings
        {
            SuspectWeight = 40,
            MotiveWeight = 20,
            EvidenceWeight = 30,
            HintsWeight = 10
        };

        // 1. Exact required proof, 0 hints -> 100/100 and IsCorrect == true.
        var perfect = DeductionEvaluator.Evaluate(solution, proof, settings, culpritId, correctMotiveId, [req1, req2], 0, 0);
        Assert.True(perfect.IsCorrect);
        Assert.Equal(40, perfect.Scores.SuspectScore);
        Assert.Equal(20, perfect.Scores.MotiveScore);
        Assert.Equal(30, perfect.Scores.EvidenceScore);
        Assert.Equal(10, perfect.Scores.HintsScore);
        Assert.Equal(100, perfect.Scores.TotalScore);

        // 2. Authored optional accepted proof + all required proof -> accepted without penalty.
        var withOptional = DeductionEvaluator.Evaluate(solution, proof, settings, culpritId, correctMotiveId, [req1, req2, opt1], 1, 5);
        Assert.True(withOptional.IsCorrect);
        Assert.Equal(30, withOptional.Scores.EvidenceScore);
        Assert.Equal(5, withOptional.Scores.HintsScore);
        Assert.Equal(95, withOptional.Scores.TotalScore);

        // 3. Select-all (includes irrelevant proof) -> penalized AND IsCorrect == false!
        var selectAll = DeductionEvaluator.Evaluate(solution, proof, settings, culpritId, correctMotiveId, [req1, req2, opt1, irrelevant1, irrelevant2], 0, 0);
        Assert.False(selectAll.IsCorrect);
        Assert.True(selectAll.HasIrrelevantEvidence);
        Assert.Equal(2, selectAll.IrrelevantCount);
        Assert.Equal(10, selectAll.Scores.EvidenceScore); // 30 - 2*(30/3) = 10
        Assert.Equal(80, selectAll.Scores.TotalScore);

        // 4. Wrong culprit, wrong motive, 1/2 required proof, high hint cost clamped to 0.
        var wrong = DeductionEvaluator.Evaluate(solution, proof, settings, innocentId, wrongMotiveId, [req1], 3, 25);
        Assert.False(wrong.IsCorrect);
        Assert.False(wrong.SuspectCorrect);
        Assert.False(wrong.MotiveCorrect);
        Assert.False(wrong.EvidenceComplete);
        Assert.Equal(0, wrong.Scores.SuspectScore);
        Assert.Equal(0, wrong.Scores.MotiveScore);
        Assert.Equal(15, wrong.Scores.EvidenceScore); // 30 * (1/2) = 15
        Assert.Equal(0, wrong.Scores.HintsScore);      // clamped to 0
        Assert.Equal(15, wrong.Scores.TotalScore);

        // 5. Custom non-default weights summing to 100.
        var customSettings = new EvaluationSettings { SuspectWeight = 50, MotiveWeight = 15, EvidenceWeight = 25, HintsWeight = 10 };
        var custom = DeductionEvaluator.Evaluate(solution, proof, customSettings, culpritId, wrongMotiveId, [req1, req2], 0, 0);
        Assert.False(custom.IsCorrect);
        Assert.Equal(50, custom.Scores.SuspectScore);
        Assert.Equal(0, custom.Scores.MotiveScore);
        Assert.Equal(25, custom.Scores.EvidenceScore);
        Assert.Equal(10, custom.Scores.HintsScore);
        Assert.Equal(85, custom.Scores.TotalScore);
    }

    [Fact]
    public void SolutionTicketEnforcesUserCaseRevisionPlaytestScopeAndExpiry()
    {
        var provider = new EphemeralDataProtectionProvider();
        var service = new SolutionAccessTicketService(provider);
        var caseA = Guid.NewGuid();
        var caseB = Guid.NewGuid();
        var scores = new DeductionScoreBreakdown(40, 40, 20, 20, 30, 30, 10, 10, 100);

        var ticket = service.Issue("user-a", caseA, revision: 2, isAdminPlaytest: false, scores, TimeSpan.FromMinutes(10));

        // Valid verification succeeds.
        Assert.True(service.TryValidate(ticket, "user-a", caseA, 2, false, out var payload));
        Assert.NotNull(payload);
        Assert.Equal(100, payload!.TotalScore);

        // Wrong user rejected.
        Assert.False(service.TryValidate(ticket, "user-b", caseA, 2, false, out _));
        // Wrong case rejected.
        Assert.False(service.TryValidate(ticket, "user-a", caseB, 2, false, out _));
        // Wrong revision rejected.
        Assert.False(service.TryValidate(ticket, "user-a", caseA, 3, false, out _));
        // Playtest scope mismatch rejected.
        Assert.False(service.TryValidate(ticket, "user-a", caseA, 2, true, out _));
        // Tampered ticket rejected.
        Assert.False(service.TryValidate(ticket + "X", "user-a", caseA, 2, false, out _));

        // Expired ticket rejected.
        var expired = service.Issue("user-a", caseA, 2, false, scores, TimeSpan.FromMilliseconds(-10));
        Assert.False(service.TryValidate(expired, "user-a", caseA, 2, false, out _));
    }
}
