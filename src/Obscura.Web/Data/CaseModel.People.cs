using Microsoft.EntityFrameworkCore;
using Obscura.Web.Models.Cases;
using Obscura.Web.Models.Cases.Private;

namespace Obscura.Web.Data;

internal static partial class CaseModel
{
    private static void ConfigureCharacter(ModelBuilder b)
    {
        var e = Scoped<Character>(b, "Characters");
        e.HasIndex(x => new { x.CaseId, x.Key }).IsUnique();
        e.HasIndex(x => new { x.CaseId, x.Order }).IsUnique();
        Reference<Character, CaseMedia>(e, nameof(Character.PortraitMediaId));
        e.ToTable(t =>
        {
            t.HasCheckConstraint("CK_Characters_key", "\"Key\" ~ '^[a-z0-9]+(-[a-z0-9]+)*$'");
            t.HasCheckConstraint("CK_Characters_order", "\"Order\" >= 0");
        });
    }

    private static void ConfigureCharacterRelationship(ModelBuilder b)
    {
        var e = Scoped<CharacterRelationship>(b, "CharacterRelationships");
        e.HasIndex(x => new { x.CaseId, x.FromCharacterId, x.ToCharacterId }).IsUnique();
        Reference<CharacterRelationship, Character>(e, nameof(CharacterRelationship.FromCharacterId));
        Reference<CharacterRelationship, Character>(e, nameof(CharacterRelationship.ToCharacterId));
        Reference<CharacterRelationship, ConditionGroup>(e, nameof(CharacterRelationship.ConditionGroupId));
        e.ToTable(t =>
        {
            t.HasCheckConstraint("CK_CharacterRelationships_distinct", "\"FromCharacterId\" <> \"ToCharacterId\"");
        });
    }

    private static void ConfigureMotiveOption(ModelBuilder b)
    {
        var e = Scoped<MotiveOption>(b, "MotiveOptions");
        e.HasIndex(x => new { x.CaseId, x.Key }).IsUnique();
        e.HasIndex(x => new { x.CaseId, x.Order }).IsUnique();
        e.ToTable(t =>
        {
            t.HasCheckConstraint("CK_MotiveOptions_key", "\"Key\" ~ '^[a-z0-9]+(-[a-z0-9]+)*$'");
            t.HasCheckConstraint("CK_MotiveOptions_order", "\"Order\" >= 0");
        });
    }

    private static void ConfigureInterviewQuestion(ModelBuilder b)
    {
        var e = Scoped<InterviewQuestion>(b, "InterviewQuestions");
        e.HasIndex(x => new { x.CaseId, x.CharacterId, x.Key }).IsUnique();
        e.HasIndex(x => new { x.CaseId, x.CharacterId, x.Order }).IsUnique();
        Reference<InterviewQuestion, Character>(e, nameof(InterviewQuestion.CharacterId));
        Reference<InterviewQuestion, ConditionGroup>(e, nameof(InterviewQuestion.ConditionGroupId));
        e.ToTable(t =>
        {
            t.HasCheckConstraint("CK_InterviewQuestions_key", "\"Key\" ~ '^[a-z0-9]+(-[a-z0-9]+)*$'");
            t.HasCheckConstraint("CK_InterviewQuestions_order", "\"Order\" >= 0");
        });
    }

    private static void ConfigureInterviewAnswer(ModelBuilder b)
    {
        var e = Scoped<InterviewAnswer>(b, "InterviewAnswers");
        e.HasIndex(x => new { x.CaseId, x.InterviewQuestionId }).IsUnique();
        Reference<InterviewAnswer, InterviewQuestion>(e, nameof(InterviewAnswer.InterviewQuestionId));
    }

    private static void ConfigureTimelineEvent(ModelBuilder b)
    {
        var e = Scoped<TimelineEvent>(b, "TimelineEvents");
        e.HasIndex(x => new { x.CaseId, x.Key }).IsUnique();
        e.HasIndex(x => new { x.CaseId, x.Order }).IsUnique();
        Reference<TimelineEvent, Evidence>(e, nameof(TimelineEvent.EvidenceId));
        Reference<TimelineEvent, InterviewQuestion>(e, nameof(TimelineEvent.InterviewQuestionId));
        e.ToTable(t =>
        {
            t.HasCheckConstraint("CK_TimelineEvents_key", "\"Key\" ~ '^[a-z0-9]+(-[a-z0-9]+)*$'");
            t.HasCheckConstraint("CK_TimelineEvents_order", "\"Order\" >= 0");
        });
    }

    private static void ConfigureHint(ModelBuilder b)
    {
        var e = Scoped<Hint>(b, "Hints");
        e.HasIndex(x => new { x.CaseId, x.Order }).IsUnique();
        Reference<Hint, ConditionGroup>(e, nameof(Hint.ConditionGroupId));
        e.ToTable(t =>
        {
            t.HasCheckConstraint("CK_Hints_cost", "\"Cost\" >= 0");
            t.HasCheckConstraint("CK_Hints_order", "\"Order\" >= 0");
        });
    }
}
