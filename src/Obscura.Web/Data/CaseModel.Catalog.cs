using Microsoft.EntityFrameworkCore;
using Obscura.Web.Models.Cases;
using Obscura.Web.Models.Cases.Private;

namespace Obscura.Web.Data;

internal static partial class CaseModel
{
    private static void ConfigureCaseMedia(ModelBuilder b)
    {
        var e = Scoped<CaseMedia>(b, "CaseMedia");
        e.HasIndex(x => new { x.CaseId, x.StorageName }).IsUnique();
        e.ToTable(t =>
        {
            t.HasCheckConstraint("CK_CaseMedia_access", "\"Access\" IN (0, 1, 2) AND (\"Role\" <> 7 OR \"Access\" = 2)");
            t.HasCheckConstraint("CK_CaseMedia_role", "\"Role\" BETWEEN 0 AND 7");
            t.HasCheckConstraint("CK_CaseMedia_file", "\"StorageName\" ~ '^[a-z0-9][a-z0-9_-]{0,119}[.](png|jpe?g|webp)$' AND ((\"ContentType\" = 'image/png' AND \"StorageName\" LIKE '%.png') OR (\"ContentType\" = 'image/jpeg' AND \"StorageName\" ~ '[.]jpe?g$') OR (\"ContentType\" = 'image/webp' AND \"StorageName\" LIKE '%.webp'))");
            t.HasCheckConstraint("CK_CaseMedia_dimensions", "\"SizeBytes\" > 0 AND \"Width\" > 0 AND \"Height\" > 0");
        });
    }

    private static void ConfigureStoryChapter(ModelBuilder b)
    {
        var e = Scoped<StoryChapter>(b, "StoryChapters");
        e.HasIndex(x => new { x.CaseId, x.Order }).IsUnique();
        Reference<StoryChapter, CaseMedia>(e, nameof(StoryChapter.MediaId));
        e.ToTable(t =>
        {
            t.HasCheckConstraint("CK_StoryChapters_order", "\"Order\" >= 0");
        });
    }

    private static void ConfigureEndingChapter(ModelBuilder b)
    {
        var e = Scoped<EndingChapter>(b, "EndingChapters");
        e.HasIndex(x => new { x.CaseId, x.Order }).IsUnique();
        Reference<EndingChapter, CaseMedia>(e, nameof(EndingChapter.MediaId));
        e.ToTable(t =>
        {
            t.HasCheckConstraint("CK_EndingChapters_order", "\"Order\" >= 0");
        });
    }

    private static void ConfigureLocation(ModelBuilder b)
    {
        var e = Scoped<Location>(b, "Locations");
        e.HasIndex(x => new { x.CaseId, x.Key }).IsUnique();
        e.HasIndex(x => new { x.CaseId, x.Order }).IsUnique();
        e.Property(x => x.MapX).HasPrecision(9, 8);
        e.Property(x => x.MapY).HasPrecision(9, 8);
        Reference<Location, CaseMedia>(e, nameof(Location.PanoramaMediaId));
        Reference<Location, ConditionGroup>(e, nameof(Location.ConditionGroupId));
        e.ToTable(t =>
        {
            t.HasCheckConstraint("CK_Locations_map_point", "(\"MapX\" IS NULL AND \"MapY\" IS NULL) OR (\"MapX\" IS NOT NULL AND \"MapY\" IS NOT NULL AND \"MapX\" BETWEEN 0 AND 1 AND \"MapY\" BETWEEN 0 AND 1)");
            t.HasCheckConstraint("CK_Locations_key", "\"Key\" ~ '^[a-z0-9]+(-[a-z0-9]+)*$'");
            t.HasCheckConstraint("CK_Locations_order", "\"Order\" >= 0");
        });
    }

    private static void ConfigureSceneHotspot(ModelBuilder b)
    {
        var e = Scoped<SceneHotspot>(b, "SceneHotspots");
        e.HasIndex(x => new { x.CaseId, x.LocationId, x.Key }).IsUnique();
        e.Property(x => x.X).HasPrecision(9, 8);
        e.Property(x => x.Y).HasPrecision(9, 8);
        Reference<SceneHotspot, Location>(e, nameof(SceneHotspot.LocationId));
        Reference<SceneHotspot, Evidence>(e, nameof(SceneHotspot.EvidenceId));
        Reference<SceneHotspot, ConditionGroup>(e, nameof(SceneHotspot.ConditionGroupId));
        e.ToTable(t =>
        {
            t.HasCheckConstraint("CK_SceneHotspots_point", "\"X\" BETWEEN 0 AND 1 AND \"Y\" BETWEEN 0 AND 1");
            t.HasCheckConstraint("CK_SceneHotspots_key", "\"Key\" ~ '^[a-z0-9]+(-[a-z0-9]+)*$'");
        });
    }

    private static void ConfigureEvidence(ModelBuilder b)
    {
        var e = Scoped<Evidence>(b, "Evidence");
        e.HasIndex(x => new { x.CaseId, x.Key }).IsUnique();
        e.HasIndex(x => new { x.CaseId, x.Order }).IsUnique();
        Reference<Evidence, Location>(e, nameof(Evidence.LocationId));
        Reference<Evidence, ConditionGroup>(e, nameof(Evidence.ConditionGroupId));
        e.ToTable(t =>
        {
            t.HasCheckConstraint("CK_Evidence_kind", "\"Kind\" BETWEEN 0 AND 4");
            t.HasCheckConstraint("CK_Evidence_key", "\"Key\" ~ '^[a-z0-9]+(-[a-z0-9]+)*$'");
            t.HasCheckConstraint("CK_Evidence_order", "\"Order\" >= 0");
        });
    }

    private static void ConfigureEvidencePage(ModelBuilder b)
    {
        var e = Scoped<EvidencePage>(b, "EvidencePages");
        e.HasIndex(x => new { x.CaseId, x.EvidenceId, x.Order }).IsUnique();
        Reference<EvidencePage, Evidence>(e, nameof(EvidencePage.EvidenceId));
        Reference<EvidencePage, CaseMedia>(e, nameof(EvidencePage.MediaId));
        e.HasIndex(x => new { x.CaseId, x.EvidenceId, x.Role }).IsUnique()
            .HasFilter("\"Role\" IN (1, 2)");
        e.ToTable(t =>
        {
            t.HasCheckConstraint("CK_EvidencePages_role", "\"Role\" BETWEEN 0 AND 2");
            t.HasCheckConstraint("CK_EvidencePages_tools", "\"SupportedTools\" BETWEEN 0 AND 31");
            t.HasCheckConstraint("CK_EvidencePages_order", "\"Order\" >= 0");
        });
    }

    private static void ConfigureEvidenceDetail(ModelBuilder b)
    {
        var e = Scoped<EvidenceDetail>(b, "EvidenceDetails");
        e.HasIndex(x => new { x.CaseId, x.EvidencePageId, x.Key }).IsUnique();
        e.Property(x => x.X).HasPrecision(9, 8);
        e.Property(x => x.Y).HasPrecision(9, 8);
        e.Property(x => x.CropX).HasPrecision(9, 8);
        e.Property(x => x.CropY).HasPrecision(9, 8);
        e.Property(x => x.CropWidth).HasPrecision(9, 8);
        e.Property(x => x.CropHeight).HasPrecision(9, 8);
        Reference<EvidenceDetail, ConditionGroup>(e, nameof(EvidenceDetail.ConditionGroupId));
        Reference<EvidenceDetail, Evidence>(e, nameof(EvidenceDetail.LinkedEvidenceId));
        Reference<EvidenceDetail, CaseMedia>(e, nameof(EvidenceDetail.DetailMediaId));
        e.HasOne<EvidencePage>().WithMany()
            .HasForeignKey(x => new { x.CaseId, x.EvidenceId, x.EvidencePageId })
            .HasPrincipalKey(x => new { x.CaseId, x.EvidenceId, x.Id })
            .OnDelete(DeleteBehavior.ClientNoAction);
        e.ToTable(t =>
        {
            t.HasCheckConstraint("CK_EvidenceDetails_point", "\"X\" BETWEEN 0 AND 1 AND \"Y\" BETWEEN 0 AND 1");
            t.HasCheckConstraint("CK_EvidenceDetails_tool", "\"RequiredTool\" IN (0, 1, 2, 4, 8, 16)");
            t.HasCheckConstraint("CK_EvidenceDetails_crop", "num_nonnulls(\"CropX\", \"CropY\", \"CropWidth\", \"CropHeight\") = 0 OR (num_nonnulls(\"CropX\", \"CropY\", \"CropWidth\", \"CropHeight\") = 4 AND \"CropX\" >= 0 AND \"CropY\" >= 0 AND \"CropWidth\" > 0 AND \"CropHeight\" > 0 AND \"CropX\" + \"CropWidth\" <= 1 AND \"CropY\" + \"CropHeight\" <= 1)");
            t.HasCheckConstraint("CK_EvidenceDetails_key", "\"Key\" ~ '^[a-z0-9]+(-[a-z0-9]+)*$'");
        });
    }
}
