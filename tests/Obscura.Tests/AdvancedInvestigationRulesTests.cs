using Obscura.Web.Models.Cases;
using Obscura.Web.Models.Cases.Private;
using Obscura.Web.Services.Cases;
using Xunit;

namespace Obscura.Tests;

public sealed class AdvancedInvestigationRulesTests
{
    [Fact]
    public void ConditionGroupsEvaluateAllAnyPositiveNegativeAndUnknownKinds()
    {
        var evA = Guid.NewGuid();
        var evB = Guid.NewGuid();
        var q1 = Guid.NewGuid();
        var allGroupId = Guid.NewGuid();
        var anyGroupId = Guid.NewGuid();
        var unknownGroupId = Guid.NewGuid();
        var theoryGroupId = Guid.NewGuid();

        var groups = new Dictionary<Guid, PublicConditionGroupDto>
        {
            [allGroupId] = new(allGroupId, ConditionMode.All, [
                new(ConditionKind.DiscoveredEvidence, evA, null, null, null, null, null, null, null, null),
                new(ConditionKind.AnsweredQuestion, null, null, q1, null, null, null, null, null, null)
            ]),
            [anyGroupId] = new(anyGroupId, ConditionMode.Any, [
                new(ConditionKind.DiscoveredEvidence, evA, null, null, null, null, null, null, null, null),
                new(ConditionKind.DiscoveredEvidence, evB, null, null, null, null, null, null, null, null)
            ]),
            [unknownGroupId] = new(unknownGroupId, ConditionMode.All, [
                new((ConditionKind)999, evA, null, null, null, null, null, null, null, null)
            ]),
            [theoryGroupId] = new(theoryGroupId, ConditionMode.All, [
                new(ConditionKind.RecordedTheory, null, null, null, null, null, null, null, null, 2)
            ])
        };

        var progress = new ClientRuleProgress { TheoryCount = 1 };
        progress.DiscoveredEvidenceIds.Add(evA);

        // Negative: ALL group fails when one dependency is missing.
        Assert.False(CaseRuleEvaluator.IsConditionGroupSatisfied(allGroupId, groups, progress));
        // Positive: ANY group passes when one dependency is present.
        Assert.True(CaseRuleEvaluator.IsConditionGroupSatisfied(anyGroupId, groups, progress));
        // Negative: Unknown condition kind is strictly rejected.
        Assert.False(CaseRuleEvaluator.IsConditionGroupSatisfied(unknownGroupId, groups, progress));
        // Negative: RecordedTheory count threshold not reached yet.
        Assert.False(CaseRuleEvaluator.IsConditionGroupSatisfied(theoryGroupId, groups, progress));

        // Positive: Satisfy remaining dependencies.
        progress.AnsweredQuestionIds.Add(q1);
        progress.TheoryCount = 2;
        Assert.True(CaseRuleEvaluator.IsConditionGroupSatisfied(allGroupId, groups, progress));
        Assert.True(CaseRuleEvaluator.IsConditionGroupSatisfied(theoryGroupId, groups, progress));
    }

    [Fact]
    public void EffectsAndDerivedUnlocksAreIdempotentAndTerminateOnCycles()
    {
        var evA = Guid.NewGuid();
        var evB = Guid.NewGuid();
        var qLocked = Guid.NewGuid();
        var groupA = Guid.NewGuid();
        var groupB = Guid.NewGuid();

        var groups = new Dictionary<Guid, PublicConditionGroupDto>
        {
            [groupA] = new(groupA, ConditionMode.All, [
                new(ConditionKind.DiscoveredEvidence, evA, null, null, null, null, null, null, null, null)
            ]),
            [groupB] = new(groupB, ConditionMode.All, [
                new(ConditionKind.DiscoveredEvidence, evB, null, null, null, null, null, null, null, null)
            ])
        };

        PublicEffectDto[] effects =
        [
            new(Guid.NewGuid(), EffectTrigger.ConditionGroup, null, null, null, null, null, null, groupA,
                EffectTarget.Evidence, evB, null, null, null, null),
            new(Guid.NewGuid(), EffectTrigger.ConditionGroup, null, null, null, null, null, null, groupB,
                EffectTarget.InterviewQuestion, null, null, qLocked, null, null),
            // Cyclic back-edge to evA
            new(Guid.NewGuid(), EffectTrigger.ConditionGroup, null, null, null, null, null, null, groupB,
                EffectTarget.Evidence, evA, null, null, null, null)
        ];

        var progress = new ClientRuleProgress();
        progress.DiscoveredEvidenceIds.Add(evA);

        Assert.True(CaseRuleEvaluator.RecomputeDerivedUnlocks(progress, groups, effects));
        Assert.Contains(evB, progress.DiscoveredEvidenceIds);
        Assert.Contains(qLocked, progress.UnlockedQuestionIds);
        Assert.True(CaseRuleEvaluator.IsQuestionUnlocked(qLocked, groupB, groups, progress));

        // Second pass must be strictly idempotent (no new unlocks).
        Assert.False(CaseRuleEvaluator.RecomputeDerivedUnlocks(progress, groups, effects));
    }

    [Fact]
    public void PuzzleValidationSupportsChoiceTextNumberAndOrderWithLocaleNormalization()
    {
        var opt1 = Guid.NewGuid();
        var opt2 = Guid.NewGuid();
        var opt3 = Guid.NewGuid();

        // Choice
        PuzzleAnswer[] choiceAnswers = [new() { PuzzleOptionId = opt2 }];
        Assert.True(CaseRuleEvaluator.CheckPuzzleAnswer(PuzzleKind.Choice, choiceAnswers, opt2, null, null, null));
        Assert.False(CaseRuleEvaluator.CheckPuzzleAnswer(PuzzleKind.Choice, choiceAnswers, opt1, null, null, null));

        // Text (case, whitespace, Arabic Alef/Teh Marbuta/diacritics normalization)
        PuzzleAnswer[] textAnswers = [new() { TextEn = "Transfer Log", TextAr = "إدارة النقل" }];
        Assert.True(CaseRuleEvaluator.CheckPuzzleAnswer(PuzzleKind.Text, textAnswers, null, "  transfer   log ", null, null));
        Assert.True(CaseRuleEvaluator.CheckPuzzleAnswer(PuzzleKind.Text, textAnswers, null, "اداره النقل", null, null));
        Assert.False(CaseRuleEvaluator.CheckPuzzleAnswer(PuzzleKind.Text, textAnswers, null, "Wrong Value", null, null));

        // Number (ASCII and Arabic-Indic digits)
        PuzzleAnswer[] numberAnswers = [new() { Number = 402m }];
        Assert.True(CaseRuleEvaluator.CheckPuzzleAnswer(PuzzleKind.Number, numberAnswers, null, null, "402", null));
        Assert.True(CaseRuleEvaluator.CheckPuzzleAnswer(PuzzleKind.Number, numberAnswers, null, null, "٤٠٢", null));
        Assert.False(CaseRuleEvaluator.CheckPuzzleAnswer(PuzzleKind.Number, numberAnswers, null, null, "403", null));
        Assert.False(CaseRuleEvaluator.CheckPuzzleAnswer(PuzzleKind.Number, numberAnswers, null, null, "abc", null));
        Assert.False(CaseRuleEvaluator.CheckPuzzleAnswer(PuzzleKind.Number, numberAnswers, null, null, "4 02", null));

        // Order (exact option ID sequence)
        PuzzleAnswer[] orderAnswers =
        [
            new() { Order = 0, PuzzleOptionId = opt1 },
            new() { Order = 1, PuzzleOptionId = opt2 },
            new() { Order = 2, PuzzleOptionId = opt3 }
        ];
        Assert.True(CaseRuleEvaluator.CheckPuzzleAnswer(PuzzleKind.Order, orderAnswers, null, null, null, [opt1, opt2, opt3]));
        Assert.False(CaseRuleEvaluator.CheckPuzzleAnswer(PuzzleKind.Order, orderAnswers, null, null, null, [opt2, opt1, opt3]));
        Assert.False(CaseRuleEvaluator.CheckPuzzleAnswer(PuzzleKind.Order, orderAnswers, null, null, null, [opt1, opt2]));
    }
}
