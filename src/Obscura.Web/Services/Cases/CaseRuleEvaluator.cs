using System.Globalization;
using System.Text;
using Obscura.Web.Models.Cases;
using Obscura.Web.Models.Cases.Private;

namespace Obscura.Web.Services.Cases;

/// <summary>
/// Non-sensitive client progress snapshot submitted for UX gate checks.
/// Client progress is UX state only and is never treated as security proof or persisted to PostgreSQL.
/// </summary>
public sealed class ClientRuleProgress
{
    public HashSet<Guid> DiscoveredEvidenceIds { get; init; } = [];
    public HashSet<Guid> InspectedDetailIds { get; init; } = [];
    public HashSet<Guid> AnsweredQuestionIds { get; init; } = [];
    public HashSet<Guid> SolvedPuzzleIds { get; init; } = [];
    public HashSet<Guid> ConfirmedContradictionIds { get; init; } = [];
    public HashSet<Guid> VisitedLocationIds { get; init; } = [];
    public HashSet<Guid> UnlockedLocationIds { get; init; } = [];
    public HashSet<Guid> UnlockedDetailIds { get; init; } = [];
    public HashSet<Guid> UnlockedQuestionIds { get; init; } = [];
    public HashSet<Guid> CompletedObjectiveIds { get; init; } = [];
    public HashSet<Guid> ComparedRuleIds { get; init; } = [];
    public int TheoryCount { get; set; }
}

/// <summary>
/// Central declarative rule evaluator and puzzle answer checker (no dynamic scripts, no case hardcoding).
/// </summary>
public static class CaseRuleEvaluator
{
    public static bool IsConditionSatisfied(PublicConditionRowDto condition, ClientRuleProgress progress) =>
        condition.Kind switch
        {
            ConditionKind.DiscoveredEvidence => condition.EvidenceId is Guid eid && progress.DiscoveredEvidenceIds.Contains(eid),
            ConditionKind.InspectedDetail => condition.EvidenceDetailId is Guid did && progress.InspectedDetailIds.Contains(did),
            ConditionKind.AnsweredQuestion => condition.InterviewQuestionId is Guid qid && progress.AnsweredQuestionIds.Contains(qid),
            ConditionKind.SolvedPuzzle => condition.PuzzleId is Guid pid && progress.SolvedPuzzleIds.Contains(pid),
            ConditionKind.ConfirmedContradiction => condition.ContradictionRuleId is Guid cid && progress.ConfirmedContradictionIds.Contains(cid),
            ConditionKind.ExploredLocation => condition.LocationId is Guid lid && progress.VisitedLocationIds.Contains(lid),
            ConditionKind.CompletedObjective => condition.ObjectiveId is Guid oid && progress.CompletedObjectiveIds.Contains(oid),
            ConditionKind.MadeComparison => condition.ComparisonRuleId is Guid rid && progress.ComparedRuleIds.Contains(rid),
            ConditionKind.RecordedTheory => progress.TheoryCount >= Math.Max(1, condition.MinimumCount ?? 1),
            ConditionKind.CorrectDeduction => false,
            _ => false
        };

    public static bool IsConditionGroupSatisfied(
        Guid? groupId,
        IReadOnlyDictionary<Guid, PublicConditionGroupDto> groupsById,
        ClientRuleProgress progress)
    {
        if (groupId is not Guid id)
        {
            return true;
        }

        if (!groupsById.TryGetValue(id, out var group) || group.Conditions.Count == 0)
        {
            return false;
        }

        return group.Mode switch
        {
            ConditionMode.All => group.Conditions.All(c => IsConditionSatisfied(c, progress)),
            ConditionMode.Any => group.Conditions.Any(c => IsConditionSatisfied(c, progress)),
            _ => false
        };
    }

    public static bool ApplyEffect(PublicEffectDto effect, ClientRuleProgress progress) =>
        effect.Target switch
        {
            EffectTarget.Evidence => effect.EvidenceId is Guid eid && progress.DiscoveredEvidenceIds.Add(eid),
            EffectTarget.EvidenceDetail => effect.EvidenceDetailId is Guid did && progress.UnlockedDetailIds.Add(did),
            EffectTarget.InterviewQuestion => effect.InterviewQuestionId is Guid qid && progress.UnlockedQuestionIds.Add(qid),
            EffectTarget.Location => effect.LocationId is Guid lid && progress.UnlockedLocationIds.Add(lid),
            EffectTarget.Objective => effect.ObjectiveId is Guid oid && progress.CompletedObjectiveIds.Add(oid),
            _ => false
        };

    public static bool ApplyTriggeredEffects(
        EffectTrigger trigger,
        Guid sourceId,
        IEnumerable<PublicEffectDto> effects,
        ClientRuleProgress progress)
    {
        var changed = false;
        foreach (var effect in effects)
        {
            if (effect.Trigger != trigger)
            {
                continue;
            }

            var matches = trigger switch
            {
                EffectTrigger.SceneHotspot => effect.SceneHotspotId == sourceId,
                EffectTrigger.EvidenceDetail => effect.SourceDetailId == sourceId,
                EffectTrigger.InterviewQuestion => effect.SourceQuestionId == sourceId,
                EffectTrigger.Puzzle => effect.PuzzleId == sourceId,
                EffectTrigger.Comparison => effect.ComparisonRuleId == sourceId,
                EffectTrigger.Contradiction => effect.ContradictionRuleId == sourceId,
                EffectTrigger.ConditionGroup => effect.ConditionGroupId == sourceId,
                _ => false
            };

            if (matches && ApplyEffect(effect, progress))
            {
                changed = true;
            }
        }

        return changed;
    }

    public static bool RecomputeDerivedUnlocks(
        ClientRuleProgress progress,
        IReadOnlyDictionary<Guid, PublicConditionGroupDto> groupsById,
        IReadOnlyList<PublicEffectDto> effects,
        IReadOnlyList<(Guid Id, bool StartsAvailable, Guid? ConditionGroupId)>? evidence = null,
        IReadOnlyList<(Guid Id, Guid? ConditionGroupId)>? objectives = null)
    {
        var anyUnlock = false;
        var changed = true;

        // Monotonic fixed-point iteration: can only add existing same-case IDs, so cycles always terminate.
        while (changed)
        {
            changed = false;

            if (evidence is not null)
            {
                foreach (var ev in evidence)
                {
                    if (ev.StartsAvailable && ev.ConditionGroupId is null)
                    {
                        if (progress.DiscoveredEvidenceIds.Add(ev.Id))
                        {
                            changed = true;
                        }
                    }
                    else if (ev.ConditionGroupId is Guid gid && IsConditionGroupSatisfied(gid, groupsById, progress))
                    {
                        if (progress.DiscoveredEvidenceIds.Add(ev.Id))
                        {
                            changed = true;
                            anyUnlock = true;
                        }
                    }
                }
            }

            foreach (var group in groupsById.Values)
            {
                if (IsConditionGroupSatisfied(group.Id, groupsById, progress)
                    && ApplyTriggeredEffects(EffectTrigger.ConditionGroup, group.Id, effects, progress))
                {
                    changed = true;
                    anyUnlock = true;
                }
            }

            if (objectives is not null)
            {
                foreach (var objective in objectives)
                {
                    if (objective.ConditionGroupId is Guid gid && IsConditionGroupSatisfied(gid, groupsById, progress))
                    {
                        if (progress.CompletedObjectiveIds.Add(objective.Id))
                        {
                            changed = true;
                            anyUnlock = true;
                        }
                    }
                }
            }
        }

        return anyUnlock;
    }

    public static bool IsQuestionUnlocked(
        Guid questionId,
        Guid? conditionGroupId,
        IReadOnlyDictionary<Guid, PublicConditionGroupDto> groupsById,
        ClientRuleProgress progress) =>
        conditionGroupId is null
        || progress.UnlockedQuestionIds.Contains(questionId)
        || IsConditionGroupSatisfied(conditionGroupId, groupsById, progress);

    public static bool IsPuzzleUnlocked(
        Guid? conditionGroupId,
        IReadOnlyDictionary<Guid, PublicConditionGroupDto> groupsById,
        ClientRuleProgress progress) =>
        IsConditionGroupSatisfied(conditionGroupId, groupsById, progress);

    public static string NormalizeTextAnswer(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
        {
            return "";
        }

        var normalized = raw.Trim().Normalize(NormalizationForm.FormKC);
        var builder = new StringBuilder(normalized.Length);
        var previousSpace = false;

        foreach (var ch in normalized)
        {
            if (char.IsWhiteSpace(ch))
            {
                if (!previousSpace && builder.Length > 0)
                {
                    builder.Append(' ');
                    previousSpace = true;
                }
                continue;
            }

            // Strip Arabic tatweel and combining diacritical marks so bilingual answers match naturally.
            if (ch == '\u0640' || CharUnicodeInfo.GetUnicodeCategory(ch) == UnicodeCategory.NonSpacingMark)
            {
                continue;
            }

            var mapped = ch switch
            {
                '\u0622' or '\u0623' or '\u0625' or '\u0671' => '\u0627', // Alef variants -> Alef
                '\u0629' => '\u0647', // Teh Marbuta -> Heh
                '\u0649' => '\u064A', // Alef Maksura -> Yeh
                >= '\u0660' and <= '\u0669' => (char)('0' + (ch - '\u0660')), // Arabic-Indic digits
                >= '\u06F0' and <= '\u06F9' => (char)('0' + (ch - '\u06F0')), // Extended Arabic-Indic digits
                _ => char.ToLowerInvariant(ch)
            };

            builder.Append(mapped);
            previousSpace = false;
        }

        return builder.ToString().Trim();
    }

    public static bool TryParseNumberAnswer(string? raw, out decimal value)
    {
        value = 0;
        if (string.IsNullOrWhiteSpace(raw))
        {
            return false;
        }

        var builder = new StringBuilder(raw.Length);
        foreach (var ch in raw.Trim())
        {
            if (char.IsWhiteSpace(ch))
            {
                continue;
            }

            var mapped = ch switch
            {
                >= '\u0660' and <= '\u0669' => (char)('0' + (ch - '\u0660')),
                >= '\u06F0' and <= '\u06F9' => (char)('0' + (ch - '\u06F0')),
                '\u066B' => '.', // Arabic decimal separator
                '\u2212' => '-', // Unicode minus
                _ => ch
            };
            builder.Append(mapped);
        }

        return decimal.TryParse(
            builder.ToString(),
            NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,
            CultureInfo.InvariantCulture,
            out value);
    }

    public static bool CheckPuzzleAnswer(
        PuzzleKind kind,
        IReadOnlyList<PuzzleAnswer> acceptedAnswers,
        Guid? selectedOptionId,
        string? textAnswer,
        string? numberAnswer,
        IReadOnlyList<Guid>? orderedOptionIds)
    {
        if (acceptedAnswers.Count == 0)
        {
            return false;
        }

        return kind switch
        {
            PuzzleKind.Choice => selectedOptionId is Guid chosen
                && acceptedAnswers.Any(a => a.PuzzleOptionId == chosen),

            PuzzleKind.Text => !string.IsNullOrWhiteSpace(textAnswer)
                && MatchText(acceptedAnswers, textAnswer),

            PuzzleKind.Number => TryParseNumberAnswer(numberAnswer, out var parsed)
                && acceptedAnswers.Any(a => a.Number.HasValue && a.Number.Value == parsed),

            PuzzleKind.Order => orderedOptionIds is { Count: > 0 }
                && MatchOrder(acceptedAnswers, orderedOptionIds),

            _ => false
        };
    }

    private static bool MatchText(IReadOnlyList<PuzzleAnswer> acceptedAnswers, string input)
    {
        var normalizedInput = NormalizeTextAnswer(input);
        if (normalizedInput.Length == 0)
        {
            return false;
        }

        foreach (var answer in acceptedAnswers)
        {
            var en = NormalizeTextAnswer(answer.TextEn);
            var ar = NormalizeTextAnswer(answer.TextAr);
            if ((en.Length > 0 && string.Equals(normalizedInput, en, StringComparison.Ordinal))
                || (ar.Length > 0 && string.Equals(normalizedInput, ar, StringComparison.Ordinal)))
            {
                return true;
            }
        }

        return false;
    }

    private static bool MatchOrder(IReadOnlyList<PuzzleAnswer> acceptedAnswers, IReadOnlyList<Guid> submitted)
    {
        var expected = acceptedAnswers
            .OrderBy(a => a.Order)
            .Select(a => a.PuzzleOptionId)
            .ToArray();

        if (expected.Length != submitted.Count || expected.Any(id => id is null))
        {
            return false;
        }

        for (var i = 0; i < expected.Length; i++)
        {
            if (expected[i] != submitted[i])
            {
                return false;
            }
        }

        return true;
    }
}
