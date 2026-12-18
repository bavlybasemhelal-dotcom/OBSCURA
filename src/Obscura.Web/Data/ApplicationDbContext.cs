using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Obscura.Web.Models;
using Obscura.Web.Models.Cases;
using Obscura.Web.Models.Cases.Private;

namespace Obscura.Web.Data;

public sealed class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<CaseFile> Cases => Set<CaseFile>();
    public DbSet<CaseMedia> CaseMedia => Set<CaseMedia>();
    public DbSet<StoryChapter> StoryChapters => Set<StoryChapter>();
    public DbSet<Location> Locations => Set<Location>();
    public DbSet<SceneHotspot> SceneHotspots => Set<SceneHotspot>();
    public DbSet<Evidence> Evidence => Set<Evidence>();
    public DbSet<EvidencePage> EvidencePages => Set<EvidencePage>();
    public DbSet<EvidenceDetail> EvidenceDetails => Set<EvidenceDetail>();
    public DbSet<Character> Characters => Set<Character>();
    public DbSet<CharacterRelationship> CharacterRelationships => Set<CharacterRelationship>();
    public DbSet<MotiveOption> MotiveOptions => Set<MotiveOption>();
    public DbSet<InterviewQuestion> InterviewQuestions => Set<InterviewQuestion>();
    public DbSet<TimelineEvent> TimelineEvents => Set<TimelineEvent>();
    public DbSet<Hint> Hints => Set<Hint>();
    public DbSet<ComparisonRule> ComparisonRules => Set<ComparisonRule>();
    public DbSet<ContradictionRule> ContradictionRules => Set<ContradictionRule>();
    public DbSet<Puzzle> Puzzles => Set<Puzzle>();
    public DbSet<PuzzleOption> PuzzleOptions => Set<PuzzleOption>();
    public DbSet<ConditionGroup> ConditionGroups => Set<ConditionGroup>();
    public DbSet<CaseCondition> CaseConditions => Set<CaseCondition>();
    public DbSet<CaseEffect> CaseEffects => Set<CaseEffect>();
    public DbSet<Objective> Objectives => Set<Objective>();
    public DbSet<EndingChapter> EndingChapters => Set<EndingChapter>();
    public DbSet<InterviewAnswer> InterviewAnswers => Set<InterviewAnswer>();
    public DbSet<PuzzleAnswer> PuzzleAnswers => Set<PuzzleAnswer>();
    public DbSet<CaseSolution> CaseSolutions => Set<CaseSolution>();
    public DbSet<SolutionEvidence> SolutionEvidence => Set<SolutionEvidence>();
    public DbSet<EvaluationSettings> EvaluationSettings => Set<EvaluationSettings>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        CaseModel.Configure(builder);
    }
}
