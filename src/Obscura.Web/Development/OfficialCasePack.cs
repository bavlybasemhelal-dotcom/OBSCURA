using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using Obscura.Web.Data;
using Obscura.Web.Models.Cases;
using Obscura.Web.Models.Cases.Private;
using Obscura.Web.Services.Cases;

namespace Obscura.Web.Development;

internal sealed record OfficialCasePack(
    CaseFile Case, Category Category, Guid Cover, IReadOnlyList<ICaseEntity> Rows,
    IReadOnlyDictionary<Guid, byte[]> Images, IReadOnlySet<Guid> RedesignedMediaIds)
{
    private static readonly Type[] InvestigationTypes =
    [
        typeof(CaseMedia), typeof(StoryChapter), typeof(Location), typeof(SceneHotspot),
        typeof(Evidence), typeof(EvidencePage), typeof(EvidenceDetail), typeof(Character),
        typeof(CharacterRelationship), typeof(MotiveOption), typeof(InterviewQuestion),
        typeof(InterviewAnswer), typeof(TimelineEvent), typeof(Hint), typeof(ComparisonRule),
        typeof(ContradictionRule), typeof(Puzzle), typeof(PuzzleOption), typeof(ConditionGroup),
        typeof(CaseCondition), typeof(CaseEffect), typeof(Objective)
    ];

    private static readonly Type[] PrivateTypes =
    [
        typeof(PuzzleAnswer), typeof(CaseSolution), typeof(SolutionEvidence),
        typeof(EvaluationSettings), typeof(EndingChapter)
    ];

    private static readonly JsonSerializerOptions Json = new()
    {
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        Converters = { new JsonStringEnumConverter(allowIntegerValues: false) }
    };

    public static OfficialCasePack Read(ApplicationDbContext db, string root, string code, CaseDifficulty difficulty)
    {
        var directory = Path.Combine(root, code);
        var document = JsonNode.Parse(File.ReadAllText(Path.Combine(directory, "case.json")))!.AsObject();
        Need(document["Version"]?.GetValue<int>() == 1, "Unsupported package version.");
        var metadata = document["Case"]!.DeepClone().AsObject();
        var coverKey = metadata["CoverMediaId"]!.GetValue<string>();
        metadata.Remove("CoverMediaId");
        Need(!metadata.Any(field => field.Key is nameof(CaseFile.Id) or nameof(CaseFile.CategoryId)
            or nameof(CaseFile.MapMediaId) or nameof(CaseFile.Status) or nameof(CaseFile.Revision)
            or nameof(CaseFile.CreatedAt) or nameof(CaseFile.UpdatedAt) or nameof(CaseFile.PublishedAt)), "System-owned case field.");
        var entry = metadata.Deserialize<CaseFile>(Json)!;
        Need(entry.Code == code && entry.Difficulty == difficulty && entry.Slug == code.ToLowerInvariant(),
            "Case code, difficulty or slug differs from the roster.");
        var categoryNode = document["Category"]!;
        Need(categoryNode["Id"] is null, "System-owned category ID.");
        var category = categoryNode.Deserialize<Category>(Json)!;
        Need(CaseAuthoringRules.IsValidKeyOrSlug(category.Slug)
            && CaseAuthoringRules.HasBothLanguages(category.NameEn, category.NameAr), "Invalid category or missing translations.");

        var sourceRows = ReadSection("Investigation", InvestigationTypes)
            .Concat(ReadSection("Private", PrivateTypes)).ToArray();
        var ids = sourceRows.ToDictionary(row => row.Key, _ => Guid.NewGuid());
        var rows = new List<ICaseEntity>();
        foreach (var row in sourceRows)
        {
            var properties = row.Data.DeepClone().AsObject();
            Need(!properties.Any(field => field.Key is "Id" or "CaseId"), "System-owned row ID.");
            var model = db.Model.FindEntityType(row.Key.Type)!;
            // Resolve typed references using the same composite keys that EF writes to PostgreSQL.
            foreach (var foreignKey in model.GetForeignKeys().Where(fk => fk.PrincipalEntityType.ClrType != typeof(CaseFile)))
            {
                for (var index = 0; index < foreignKey.Properties.Count; index++)
                {
                    var property = foreignKey.Properties[index];
                    if (foreignKey.PrincipalKey.Properties[index].Name == nameof(ICaseEntity.Id)
                        && properties[property.Name] is JsonNode value)
                    {
                        properties[property.Name] = JsonValue.Create(Resolve(foreignKey.PrincipalEntityType.ClrType, value.GetValue<string>()));
                    }
                }
            }
            if (row.Key.Type == typeof(EvidenceDetail))
            {
                properties[nameof(EvidenceDetail.EvidenceId)] = JsonValue.Create(
                    Resolve(typeof(Evidence), row.Data[nameof(EvidenceDetail.EvidenceId)]!.GetValue<string>()));
            }
            var entity = (ICaseEntity)properties.Deserialize(row.Key.Type, Json)!;
            entity.Id = ids[row.Key];
            entity.CaseId = entry.Id;
            if (entity is ComparisonRule comparison)
            {
                Need(comparison.FirstEvidenceId != comparison.SecondEvidenceId, "A comparison requires two different items.");
                (comparison.FirstEvidenceId, comparison.SecondEvidenceId) = CaseAuthoringRules.CanonicalEvidencePair(
                    comparison.FirstEvidenceId, comparison.SecondEvidenceId);
            }
            rows.Add(entity);
        }
        foreach (var entity in rows)
        {
            var model = db.Model.FindEntityType(entity.GetType())!;
            foreach (var link in model.GetForeignKeys().Where(fk => fk.PrincipalEntityType.ClrType != typeof(CaseFile)))
            {
                var values = link.Properties.Select(property => property.PropertyInfo!.GetValue(entity)).ToArray();
                Need(values.Contains(null) || rows.Any(target => target.GetType() == link.PrincipalEntityType.ClrType
                    && link.PrincipalKey.Properties.Select(property => property.PropertyInfo!.GetValue(target)).SequenceEqual(values)),
                    $"Invalid composite reference on {entity.GetType().Name}.");
            }
        }

        var manifest = JsonSerializer.Deserialize<Asset[]>(File.ReadAllText(Path.Combine(directory, "assets-manifest.json")), Json)!;
        var byKey = manifest.ToDictionary(asset => asset.Key, StringComparer.Ordinal);
        var files = new Dictionary<Guid, byte[]>();
        var redesignedMediaIds = new HashSet<Guid>();
        foreach (var row in sourceRows.Where(r => r.Key.Type == typeof(CaseMedia)))
        {
            Need(byKey.Remove(row.Key.Alias, out var asset) && asset is not null, $"No manifest entry for {row.Key.Alias}.");
            var media = rows.OfType<CaseMedia>().Single(m => m.Id == ids[row.Key]);
            Need(asset!.Status is "generated" or "authored" && asset.File == media.OriginalName
                && Path.GetFileName(asset.File) == asset.File && Path.GetExtension(asset.File) == ".jpg"
                && asset.Role == media.Role && asset.Width == media.Width && asset.Height == media.Height
                && asset.AltEn == media.AltEn && asset.AltAr == media.AltAr
                && CaseAuthoringRules.HasBothLanguages(asset.AltEn, asset.AltAr),
                $"Invalid or unfinished media entry {row.Key.Alias}.");
            var path = Path.Combine(directory, "images", asset.File);
            Need(new FileInfo(path).Length is > 0 and <= CaseMediaStorage.MaxFileBytes, $"Invalid media size for {asset.File}.");
            var bytes = File.ReadAllBytes(path);
            Need(bytes.LongLength == media.SizeBytes
                && Convert.ToHexString(SHA256.HashData(bytes)).Equals(asset.Sha256, StringComparison.OrdinalIgnoreCase)
                && CaseMediaStorage.TryInspectImage(bytes, out var mime, out var width, out var height)
                && mime == "image/jpeg" && width == asset.Width && height == asset.Height
                && width <= CaseMediaStorage.MaxDimension && height <= CaseMediaStorage.MaxDimension,
                $"Image bytes differ from the manifest for {asset.File}.");
            Need(media.Role != MediaRole.Ending || media.Access == MediaAccess.Solution, "Ending media must be private.");
            foreach (var pin in asset.Pins)
            {
                var point = pin.Kind switch
                {
                    "Scene" => rows.OfType<SceneHotspot>().Where(h => h.Id == Resolve(typeof(SceneHotspot), pin.Key)
                        && rows.OfType<Location>().Any(l => l.Id == h.LocationId && l.PanoramaMediaId == media.Id))
                        .Select(h => (h.X, h.Y)).Single(),
                    "Detail" => rows.OfType<EvidenceDetail>().Where(d => d.Id == Resolve(typeof(EvidenceDetail), pin.Key)
                        && rows.OfType<EvidencePage>().Any(p => p.Id == d.EvidencePageId && p.MediaId == media.Id))
                        .Select(d => (d.X, d.Y)).Single(),
                    _ => throw new InvalidDataException($"Unknown manifest pin kind {pin.Kind}.")
                };
                Need(point == (pin.X, pin.Y) && CaseAuthoringRules.IsNormalizedPoint(pin.X, pin.Y), "Manifest pin mismatch.");
            }
            files.Add(media.Id, bytes);
            if (asset.Source.StartsWith("OBSCURA case redesign / ", StringComparison.Ordinal))
            {
                redesignedMediaIds.Add(media.Id);
            }
        }
        Need(byKey.Count == 0, "Unmapped assets in manifest.");
        Need(manifest.SelectMany(a => a.Pins).DistinctBy(p => (p.Kind, p.Key)).Count()
            == rows.Count(r => r is SceneHotspot or EvidenceDetail), "Missing scene or detail pin.");
        var cover = Resolve(typeof(CaseMedia), coverKey);
        return new OfficialCasePack(entry, category, cover, rows, files, redesignedMediaIds);

        Guid Resolve(Type type, string alias) =>
            ids.TryGetValue((type, alias), out var id) ? id
                : throw new InvalidDataException($"Unknown {type.Name} reference '{alias}'.");

        IEnumerable<((Type Type, string Alias) Key, JsonObject Data)> ReadSection(string name, Type[] allowed)
        {
            foreach (var table in document[name]!.AsObject())
            {
                var type = allowed.SingleOrDefault(t => t.Name == table.Key)
                    ?? throw new InvalidDataException($"Unexpected section {name}/{table.Key}.");
                foreach (var item in table.Value!.AsObject())
                {
                    Need(CaseAuthoringRules.IsValidKeyOrSlug(item.Key), $"Invalid stable key {item.Key}.");
                    yield return ((type, item.Key), item.Value!.AsObject());
                }
            }
        }
    }

    private static void Need(bool condition, string message)
    {
        if (!condition)
        {
            throw new InvalidDataException(message);
        }
    }

    private sealed record Asset(string Key, string File, MediaRole Role, int Width, int Height,
        string AltEn, string AltAr, string Status, string Source, string Sha256, Pin[] Pins);

    private sealed record Pin(string Kind, string Key, decimal X, decimal Y);
}
