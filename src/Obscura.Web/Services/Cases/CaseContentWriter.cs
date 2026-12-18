using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Obscura.Web.Data;
using Obscura.Web.Models.Cases;

namespace Obscura.Web.Services.Cases;

public sealed class CasePublishBlockedException(IReadOnlyList<string> issues)
    : InvalidOperationException("Published case edit failed validation.")
{
    public IReadOnlyList<string> Issues { get; } = issues;
}

public sealed class CaseContentWriter(ApplicationDbContext db)
{
    public Task<int> SaveDraftAsync(Guid caseId, int expectedRevision, CancellationToken cancellationToken = default) =>
        SaveInternalAsync(caseId, expectedRevision, allowPublished: false, validator: null, cancellationToken);

    public Task<int> SaveEditAsync(Guid caseId, int expectedRevision, CasePublicationValidator? validator,
        CancellationToken cancellationToken = default) =>
        SaveInternalAsync(caseId, expectedRevision, allowPublished: true, validator, cancellationToken);

    private async Task<int> SaveInternalAsync(Guid caseId, int expectedRevision, bool allowPublished,
        CasePublicationValidator? validator, CancellationToken cancellationToken)
    {
        var draft = await db.Cases.FindAsync([caseId], cancellationToken)
            ?? throw new InvalidOperationException("Case not found.");

        var root = db.Entry(draft);
        var adding = root.State == EntityState.Added;
        var revision = root.Property(x => x.Revision);

        if (root.State == EntityState.Deleted)
        {
            throw new InvalidOperationException("This writer cannot save a deleted case.");
        }

        if (!allowPublished && (draft.Status != CaseStatus.Draft || root.Property(x => x.Status).OriginalValue != CaseStatus.Draft))
        {
            throw new InvalidOperationException("This writer saves drafts.");
        }

        if ((adding ? 0 : revision.OriginalValue) != expectedRevision)
        {
            throw new DbUpdateConcurrencyException("The draft revision has changed.");
        }

        var changes = db.ChangeTracker.Entries()
            .Where(entry => entry.State is EntityState.Added or EntityState.Modified or EntityState.Deleted)
            .ToArray();
        if (changes.Any(entry => entry.Entity != draft && (entry.Entity is not ICaseEntity child || child.CaseId != caseId)))
        {
            throw new InvalidOperationException("A draft save must be scoped to one case.");
        }

        await CheckReferencesAsync(changes.Append(root).DistinctBy(entry => entry.Entity), cancellationToken);

        draft.UpdatedAt = DateTimeOffset.UtcNow;
        if (adding)
        {
            draft.CreatedAt = draft.UpdatedAt;
        }

        draft.Revision = checked(expectedRevision + 1);

        var ownsTransaction = allowPublished && draft.Status == CaseStatus.Published && validator is not null && db.Database.CurrentTransaction is null;
        await using var transaction = ownsTransaction ? await db.Database.BeginTransactionAsync(cancellationToken) : null;

        // EF commits the revision compare-and-update and all child writes together.
        await db.SaveChangesAsync(cancellationToken);

        if (draft.Status == CaseStatus.Published && validator is not null)
        {
            var report = await validator.ValidateForPublishAsync(caseId, cancellationToken);
            if (!report.IsValid)
            {
                if (transaction is not null)
                {
                    await transaction.RollbackAsync(cancellationToken);
                }
                throw new CasePublishBlockedException(report.Issues);
            }
        }

        if (transaction is not null)
        {
            await transaction.CommitAsync(cancellationToken);
        }

        return draft.Revision;
    }

    private async Task CheckReferencesAsync(IEnumerable<EntityEntry> changes, CancellationToken cancellationToken)
    {
        foreach (var entry in changes.Where(entry => entry.State != EntityState.Deleted))
        {
            var valid = entry.Entity switch
            {
                Location location => (location.MapX, location.MapY) switch
                {
                    (null, null) => true,
                    (decimal x, decimal y) => CaseAuthoringRules.IsNormalizedPoint(x, y),
                    _ => false
                },
                SceneHotspot spot => CaseAuthoringRules.IsNormalizedPoint(spot.X, spot.Y),
                EvidenceDetail detail => CaseAuthoringRules.IsNormalizedPoint(detail.X, detail.Y)
                    && CaseAuthoringRules.IsOptionalCropInBounds(detail.CropX, detail.CropY, detail.CropWidth, detail.CropHeight),
                _ => true
            };
            if (!valid)
            {
                throw new InvalidOperationException("Coordinates must be within the normalized image bounds.");
            }

            foreach (var reference in entry.Metadata.GetForeignKeys())
            {
                var values = reference.Properties.Select(property => entry.Property(property.Name).CurrentValue).ToArray();
                if (values.Any(value => value is null))
                {
                    continue;
                }

                // Composite alternate keys also constrain the parent chain in PostgreSQL.
                var principalKey = reference.PrincipalKey;
                var principalPrimaryKey = reference.PrincipalEntityType.FindPrimaryKey()!;
                var keyValues = principalKey.Properties.Zip(values)
                    .ToDictionary(pair => pair.First.Name, pair => pair.Second);
                var primaryValues = principalPrimaryKey.Properties
                    .Select(property => keyValues[property.Name]).ToArray();
                var target = await db.FindAsync(reference.PrincipalEntityType.ClrType, primaryValues, cancellationToken);
                if (target is null || db.Entry(target).State == EntityState.Deleted ||
                    principalKey.Properties.Where((property, index) =>
                        !Equals(db.Entry(target).Property(property.Name).CurrentValue, values[index])).Any())
                {
                    throw new InvalidOperationException($"Invalid case reference: {reference.Properties[^1].Name}.");
                }
            }
        }
    }
}
