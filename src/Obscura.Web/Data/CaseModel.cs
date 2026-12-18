using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Obscura.Web.Models.Cases;

namespace Obscura.Web.Data;

internal static partial class CaseModel
{
    public static void Configure(ModelBuilder b)
    {
        ConfigureCatalog(b);
        ConfigureCaseMedia(b);
        ConfigureStoryChapter(b);
        ConfigureEndingChapter(b);
        ConfigureLocation(b);
        ConfigureSceneHotspot(b);
        ConfigureEvidence(b);
        ConfigureEvidencePage(b);
        ConfigureEvidenceDetail(b);
        ConfigureCharacter(b);
        ConfigureCharacterRelationship(b);
        ConfigureMotiveOption(b);
        ConfigureInterviewQuestion(b);
        ConfigureInterviewAnswer(b);
        ConfigureTimelineEvent(b);
        ConfigureHint(b);
        ConfigureComparisonRule(b);
        ConfigureContradictionRule(b);
        ConfigurePuzzle(b);
        ConfigurePuzzleOption(b);
        ConfigurePuzzleAnswer(b);
        ConfigureConditionGroup(b);
        ConfigureCaseCondition(b);
        ConfigureCaseEffect(b);
        ConfigureObjective(b);
        ConfigureCaseSolution(b);
        ConfigureSolutionEvidence(b);
        ConfigureEvaluationSettings(b);
    }

    private static void ConfigureCatalog(ModelBuilder b)
    {
        var categories = b.Entity<Category>();
        categories.ToTable("Categories", t =>
            t.HasCheckConstraint("CK_Categories_slug", "\"Slug\" ~ '^[a-z0-9]+(-[a-z0-9]+)*$'"));
        categories.HasIndex(x => x.Slug).IsUnique();

        var cases = b.Entity<CaseFile>();
        cases.ToTable("Cases", t =>
        {
            t.HasCheckConstraint("CK_Cases_code", "\"Code\" ~ '^[A-Z0-9]+(-[A-Z0-9]+)*$'");
            t.HasCheckConstraint("CK_Cases_slug", "\"Slug\" ~ '^[a-z0-9]+(-[a-z0-9]+)*$'");
            t.HasCheckConstraint("CK_Cases_status", """
                "Status" = 0 OR ("Status" = 1 AND "CategoryId" IS NOT NULL
                    AND "CoverMediaId" IS NOT NULL AND "PublishedAt" IS NOT NULL)
                """);
            t.HasCheckConstraint("CK_Cases_difficulty", "\"Difficulty\" BETWEEN 0 AND 2");
            t.HasCheckConstraint("CK_Cases_revision", "\"Revision\" > 0 AND \"UpdatedAt\" >= \"CreatedAt\"");
            t.HasCheckConstraint("CK_Cases_publish_date", "\"PublishedAt\" IS NULL OR \"PublishedAt\" >= \"CreatedAt\"");
        });
        cases.HasIndex(x => x.Code).IsUnique();
        cases.HasIndex(x => x.Slug).IsUnique();
        cases.HasIndex(x => new { x.Status, x.Difficulty, x.CategoryId });
        cases.Property(x => x.Revision).IsConcurrencyToken();
        cases.HasOne<Category>().WithMany().HasForeignKey(x => x.CategoryId).OnDelete(DeleteBehavior.ClientNoAction);
        // The cover and map point back to media owned by this case.
        cases.HasOne<CaseMedia>().WithMany().HasForeignKey(x => new { x.Id, x.CoverMediaId })
            .OnDelete(DeleteBehavior.ClientNoAction);
        cases.HasOne<CaseMedia>().WithMany().HasForeignKey(x => new { x.Id, x.MapMediaId })
            .OnDelete(DeleteBehavior.ClientNoAction);
    }

    private static EntityTypeBuilder<TEntity> Scoped<TEntity>(ModelBuilder b, string table)
        where TEntity : class, ICaseEntity
    {
        var entity = b.Entity<TEntity>().ToTable(table);
        entity.HasKey(x => new { x.CaseId, x.Id });
        entity.HasOne<CaseFile>().WithMany().HasForeignKey(x => x.CaseId).OnDelete(DeleteBehavior.Cascade);
        return entity;
    }

    private static void Reference<TEntity, TTarget>(EntityTypeBuilder<TEntity> entity, string idProperty)
        where TEntity : class, ICaseEntity
        where TTarget : class, ICaseEntity
    {
        // Carry the owner key in direct links so an ID from another case cannot satisfy the FK.
        entity.HasOne<TTarget>().WithMany().HasForeignKey(nameof(ICaseEntity.CaseId), idProperty)
            .OnDelete(DeleteBehavior.ClientNoAction);
    }
}
