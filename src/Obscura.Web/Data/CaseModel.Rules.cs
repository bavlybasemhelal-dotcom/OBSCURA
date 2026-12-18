using Microsoft.EntityFrameworkCore;
using Obscura.Web.Models.Cases;
using Obscura.Web.Models.Cases.Private;

namespace Obscura.Web.Data;

internal static partial class CaseModel
{
    private static void ConfigureComparisonRule(ModelBuilder b)
    {
        var e = Scoped<ComparisonRule>(b, "ComparisonRules");
        e.HasIndex(x => new { x.CaseId, x.FirstEvidenceId, x.SecondEvidenceId }).IsUnique();
        Reference<ComparisonRule, Evidence>(e, nameof(ComparisonRule.FirstEvidenceId));
        Reference<ComparisonRule, Evidence>(e, nameof(ComparisonRule.SecondEvidenceId));
        Reference<ComparisonRule, ConditionGroup>(e, nameof(ComparisonRule.ConditionGroupId));
        e.ToTable(t =>
        {
            t.HasCheckConstraint("CK_ComparisonRules_ordered_pair", "\"FirstEvidenceId\" < \"SecondEvidenceId\"");
        });
    }

    private static void ConfigureContradictionRule(ModelBuilder b)
    {
        var e = Scoped<ContradictionRule>(b, "ContradictionRules");
        e.HasIndex(x => new { x.CaseId, x.InterviewQuestionId, x.EvidenceId, x.EvidenceDetailId }).IsUnique();
        Reference<ContradictionRule, InterviewQuestion>(e, nameof(ContradictionRule.InterviewQuestionId));
        Reference<ContradictionRule, Evidence>(e, nameof(ContradictionRule.EvidenceId));
        e.HasIndex(x => new { x.CaseId, x.InterviewQuestionId, x.EvidenceId }).IsUnique()
            .HasFilter("\"EvidenceDetailId\" IS NULL");
        e.HasOne<EvidenceDetail>().WithMany()
            .HasForeignKey(x => new { x.CaseId, x.EvidenceId, x.EvidenceDetailId })
            .HasPrincipalKey(x => new { x.CaseId, x.EvidenceId, x.Id })
            .OnDelete(DeleteBehavior.ClientNoAction);
    }

    private static void ConfigurePuzzle(ModelBuilder b)
    {
        var e = Scoped<Puzzle>(b, "Puzzles");
        e.HasIndex(x => new { x.CaseId, x.Key }).IsUnique();
        e.HasIndex(x => new { x.CaseId, x.Order }).IsUnique();
        Reference<Puzzle, ConditionGroup>(e, nameof(Puzzle.ConditionGroupId));
        e.ToTable(t =>
        {
            t.HasCheckConstraint("CK_Puzzles_kind", "\"Kind\" BETWEEN 0 AND 3");
            t.HasCheckConstraint("CK_Puzzles_key", "\"Key\" ~ '^[a-z0-9]+(-[a-z0-9]+)*$'");
            t.HasCheckConstraint("CK_Puzzles_order", "\"Order\" >= 0");
        });
    }

    private static void ConfigurePuzzleOption(ModelBuilder b)
    {
        var e = Scoped<PuzzleOption>(b, "PuzzleOptions");
        e.HasIndex(x => new { x.CaseId, x.PuzzleId, x.Key }).IsUnique();
        e.HasIndex(x => new { x.CaseId, x.PuzzleId, x.Order }).IsUnique();
        Reference<PuzzleOption, Puzzle>(e, nameof(PuzzleOption.PuzzleId));
        e.ToTable(t =>
        {
            t.HasCheckConstraint("CK_PuzzleOptions_key", "\"Key\" ~ '^[a-z0-9]+(-[a-z0-9]+)*$'");
            t.HasCheckConstraint("CK_PuzzleOptions_order", "\"Order\" >= 0");
        });
    }

    private static void ConfigurePuzzleAnswer(ModelBuilder b)
    {
        var e = Scoped<PuzzleAnswer>(b, "PuzzleAnswers");
        e.HasIndex(x => new { x.CaseId, x.PuzzleId, x.Order }).IsUnique();
        Reference<PuzzleAnswer, Puzzle>(e, nameof(PuzzleAnswer.PuzzleId));
        e.Property(x => x.Number).HasPrecision(18, 6);
        e.HasOne<PuzzleOption>().WithMany()
            .HasForeignKey(x => new { x.CaseId, x.PuzzleId, x.PuzzleOptionId })
            .HasPrincipalKey(x => new { x.CaseId, x.PuzzleId, x.Id })
            .OnDelete(DeleteBehavior.ClientNoAction);
        e.ToTable(t =>
        {
            t.HasCheckConstraint("CK_PuzzleAnswers_one_value", "num_nonnulls(\"PuzzleOptionId\", \"TextEn\", \"Number\") = 1 AND (\"TextEn\" IS NULL) = (\"TextAr\" IS NULL)");
            t.HasCheckConstraint("CK_PuzzleAnswers_order", "\"Order\" >= 0");
        });
    }

    private static void ConfigureConditionGroup(ModelBuilder b)
    {
        var e = Scoped<ConditionGroup>(b, "ConditionGroups");
        e.HasIndex(x => new { x.CaseId, x.Key }).IsUnique();
        e.ToTable(t =>
        {
            t.HasCheckConstraint("CK_ConditionGroups_mode", "\"Mode\" IN (0, 1)");
            t.HasCheckConstraint("CK_ConditionGroups_key", "\"Key\" ~ '^[a-z0-9]+(-[a-z0-9]+)*$'");
        });
    }

    private static void ConfigureCaseCondition(ModelBuilder b)
    {
        var e = Scoped<CaseCondition>(b, "CaseConditions");
        e.HasIndex(x => new { x.CaseId, x.ConditionGroupId, x.Order }).IsUnique();
        Reference<CaseCondition, ConditionGroup>(e, nameof(CaseCondition.ConditionGroupId));
        Reference<CaseCondition, Evidence>(e, nameof(CaseCondition.EvidenceId));
        Reference<CaseCondition, EvidenceDetail>(e, nameof(CaseCondition.EvidenceDetailId));
        Reference<CaseCondition, InterviewQuestion>(e, nameof(CaseCondition.InterviewQuestionId));
        Reference<CaseCondition, Puzzle>(e, nameof(CaseCondition.PuzzleId));
        Reference<CaseCondition, ContradictionRule>(e, nameof(CaseCondition.ContradictionRuleId));
        Reference<CaseCondition, Location>(e, nameof(CaseCondition.LocationId));
        Reference<CaseCondition, Objective>(e, nameof(CaseCondition.ObjectiveId));
        Reference<CaseCondition, ComparisonRule>(e, nameof(CaseCondition.ComparisonRuleId));
        e.ToTable(t =>
        {
            t.HasCheckConstraint("CK_CaseConditions_typed_source", """
                num_nonnulls("EvidenceId", "EvidenceDetailId", "InterviewQuestionId", "PuzzleId", "ContradictionRuleId", "LocationId", "ObjectiveId", "ComparisonRuleId") = CASE WHEN "Kind" BETWEEN 0 AND 7 THEN 1 ELSE 0 END
                AND (("Kind" = 0 AND "EvidenceId" IS NOT NULL AND "MinimumCount" IS NULL)
                     OR ("Kind" = 1 AND "EvidenceDetailId" IS NOT NULL AND "MinimumCount" IS NULL)
                     OR ("Kind" = 2 AND "InterviewQuestionId" IS NOT NULL AND "MinimumCount" IS NULL)
                     OR ("Kind" = 3 AND "PuzzleId" IS NOT NULL AND "MinimumCount" IS NULL)
                     OR ("Kind" = 4 AND "ContradictionRuleId" IS NOT NULL AND "MinimumCount" IS NULL)
                     OR ("Kind" = 5 AND "LocationId" IS NOT NULL AND "MinimumCount" IS NULL)
                     OR ("Kind" = 6 AND "ObjectiveId" IS NOT NULL AND "MinimumCount" IS NULL)
                     OR ("Kind" = 7 AND "ComparisonRuleId" IS NOT NULL AND "MinimumCount" IS NULL)
                     OR ("Kind" = 8 AND "MinimumCount" IS NOT NULL AND "MinimumCount" > 0)
                     OR ("Kind" = 9 AND "MinimumCount" IS NULL))
                """);
            t.HasCheckConstraint("CK_CaseConditions_order", "\"Order\" >= 0");
        });
    }

    private static void ConfigureCaseEffect(ModelBuilder b)
    {
        var e = Scoped<CaseEffect>(b, "CaseEffects");
        Reference<CaseEffect, SceneHotspot>(e, nameof(CaseEffect.SceneHotspotId));
        Reference<CaseEffect, EvidenceDetail>(e, nameof(CaseEffect.SourceDetailId));
        Reference<CaseEffect, InterviewQuestion>(e, nameof(CaseEffect.SourceQuestionId));
        Reference<CaseEffect, Puzzle>(e, nameof(CaseEffect.PuzzleId));
        Reference<CaseEffect, ComparisonRule>(e, nameof(CaseEffect.ComparisonRuleId));
        Reference<CaseEffect, ContradictionRule>(e, nameof(CaseEffect.ContradictionRuleId));
        Reference<CaseEffect, ConditionGroup>(e, nameof(CaseEffect.ConditionGroupId));
        Reference<CaseEffect, Evidence>(e, nameof(CaseEffect.EvidenceId));
        Reference<CaseEffect, EvidenceDetail>(e, nameof(CaseEffect.EvidenceDetailId));
        Reference<CaseEffect, InterviewQuestion>(e, nameof(CaseEffect.InterviewQuestionId));
        Reference<CaseEffect, Location>(e, nameof(CaseEffect.LocationId));
        Reference<CaseEffect, Objective>(e, nameof(CaseEffect.ObjectiveId));
        e.ToTable(t =>
        {
            t.HasCheckConstraint("CK_CaseEffects_typed_trigger", """
                num_nonnulls("SceneHotspotId", "SourceDetailId", "SourceQuestionId", "PuzzleId", "ComparisonRuleId", "ContradictionRuleId", "ConditionGroupId") = CASE WHEN "Trigger" BETWEEN 0 AND 6 THEN 1 ELSE 0 END
                AND (("Trigger" = 0 AND "SceneHotspotId" IS NOT NULL)
                     OR ("Trigger" = 1 AND "SourceDetailId" IS NOT NULL)
                     OR ("Trigger" = 2 AND "SourceQuestionId" IS NOT NULL)
                     OR ("Trigger" = 3 AND "PuzzleId" IS NOT NULL)
                     OR ("Trigger" = 4 AND "ComparisonRuleId" IS NOT NULL)
                     OR ("Trigger" = 5 AND "ContradictionRuleId" IS NOT NULL)
                     OR ("Trigger" = 6 AND "ConditionGroupId" IS NOT NULL))
                """);
            t.HasCheckConstraint("CK_CaseEffects_typed_target", """
                num_nonnulls("EvidenceId", "EvidenceDetailId", "InterviewQuestionId", "LocationId", "ObjectiveId") = CASE WHEN "Target" BETWEEN 0 AND 4 THEN 1 ELSE 0 END
                AND (("Target" = 0 AND "EvidenceId" IS NOT NULL)
                     OR ("Target" = 1 AND "EvidenceDetailId" IS NOT NULL)
                     OR ("Target" = 2 AND "InterviewQuestionId" IS NOT NULL)
                     OR ("Target" = 3 AND "LocationId" IS NOT NULL)
                     OR ("Target" = 4 AND "ObjectiveId" IS NOT NULL))
                """);
        });
    }

    private static void ConfigureObjective(ModelBuilder b)
    {
        var e = Scoped<Objective>(b, "Objectives");
        e.HasIndex(x => new { x.CaseId, x.Key }).IsUnique();
        e.HasIndex(x => new { x.CaseId, x.Order }).IsUnique();
        Reference<Objective, ConditionGroup>(e, nameof(Objective.ConditionGroupId));
        e.ToTable(t =>
        {
            t.HasCheckConstraint("CK_Objectives_key", "\"Key\" ~ '^[a-z0-9]+(-[a-z0-9]+)*$'");
            t.HasCheckConstraint("CK_Objectives_order", "\"Order\" >= 0");
        });
    }

    private static void ConfigureCaseSolution(ModelBuilder b)
    {
        var e = Scoped<CaseSolution>(b, "CaseSolutions");
        e.HasIndex(x => x.CaseId).IsUnique();
        Reference<CaseSolution, Character>(e, nameof(CaseSolution.CorrectCharacterId));
        Reference<CaseSolution, MotiveOption>(e, nameof(CaseSolution.CorrectMotiveOptionId));
    }

    private static void ConfigureSolutionEvidence(ModelBuilder b)
    {
        var e = Scoped<SolutionEvidence>(b, "SolutionEvidence");
        e.HasIndex(x => new { x.CaseId, x.CaseSolutionId, x.EvidenceId }).IsUnique();
        Reference<SolutionEvidence, CaseSolution>(e, nameof(SolutionEvidence.CaseSolutionId));
        Reference<SolutionEvidence, Evidence>(e, nameof(SolutionEvidence.EvidenceId));
        e.ToTable(t =>
        {
            t.HasCheckConstraint("CK_SolutionEvidence_weight", "\"Weight\" BETWEEN 0 AND 100 AND (\"IsRequired\" OR \"Weight\" > 0)");
        });
    }

    private static void ConfigureEvaluationSettings(ModelBuilder b)
    {
        var e = Scoped<EvaluationSettings>(b, "EvaluationSettings");
        e.HasIndex(x => x.CaseId).IsUnique();
        e.ToTable(t =>
        {
            t.HasCheckConstraint("CK_EvaluationSettings_weights", "\"SuspectWeight\" BETWEEN 0 AND 100 AND \"MotiveWeight\" BETWEEN 0 AND 100 AND \"EvidenceWeight\" BETWEEN 0 AND 100 AND \"HintsWeight\" BETWEEN 0 AND 100 AND \"SuspectWeight\" + \"MotiveWeight\" + \"EvidenceWeight\" + \"HintsWeight\" = 100");
        });
    }
}
