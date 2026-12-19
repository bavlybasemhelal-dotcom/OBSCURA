using Obscura.Web.Services.Cases;

namespace Obscura.Web.ViewModels.Cases;

public sealed class DeductionWorkspaceViewModel
{
    public required DeductionWorkspaceDto Workspace { get; init; }
}

public sealed class CaseReconstructionViewModel
{
    public required CaseReconstructionDto Reconstruction { get; init; }
}

public sealed class CaseDebriefViewModel
{
    public required CaseDebriefDto Debrief { get; init; }
}

public sealed class SolutionLockedViewModel
{
    public required string CaseSlug { get; init; }
    public Guid? PlaytestCaseId { get; init; }
}

public sealed record EvaluateDeductionInput(
    Guid CharacterId,
    Guid MotiveOptionId,
    Guid[]? EvidenceIds,
    int Revision,
    int HintCount,
    int HintCostUsed);
