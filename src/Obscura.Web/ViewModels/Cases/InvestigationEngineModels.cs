using Obscura.Web.Models.Cases;
using Obscura.Web.Services.Cases;

namespace Obscura.Web.ViewModels.Cases;

public sealed class SceneExplorerViewModel
{
    public required SceneExplorerDto Explorer { get; init; }
}

public sealed class CaseMapViewModel
{
    public required CaseMapDto Map { get; init; }
}

public sealed class EvidenceViewerViewModel
{
    public required EvidenceViewerDto Viewer { get; init; }
    public bool ShowStage09CompareNotice { get; init; }
}

public sealed class EvidenceBoardViewModel
{
    public required EvidenceBoardDto Board { get; init; }
}

public sealed record InspectionImageInput(Guid PageId, Guid? DetailId, int Revision, EvidenceTools Tool);
