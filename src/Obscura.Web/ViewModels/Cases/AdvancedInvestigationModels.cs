using Obscura.Web.Services.Cases;

namespace Obscura.Web.ViewModels.Cases;

public sealed class SuspectsWorkspaceViewModel
{
    public required SuspectsWorkspaceDto Workspace { get; init; }
}

public sealed class InterrogationWorkspaceViewModel
{
    public required InterrogationWorkspaceDto Workspace { get; init; }
}

public sealed class TimelineWorkspaceViewModel
{
    public required TimelineWorkspaceDto Workspace { get; init; }
}

public sealed class CompareWorkspaceViewModel
{
    public required CompareWorkspaceDto Workspace { get; init; }
}

public sealed class ContradictionWorkspaceViewModel
{
    public required ContradictionWorkspaceDto Workspace { get; init; }
}

public sealed class PuzzleLabWorkspaceViewModel
{
    public required PuzzleLabWorkspaceDto Workspace { get; init; }
}

public sealed class NotebookWorkspaceViewModel
{
    public required NotebookWorkspaceDto Workspace { get; init; }
}

public sealed class HintCenterWorkspaceViewModel
{
    public required HintCenterWorkspaceDto Workspace { get; init; }
}

public sealed class TheoryBuilderWorkspaceViewModel
{
    public required TheoryBuilderWorkspaceDto Workspace { get; init; }
}

public sealed class ObjectivesWorkspaceViewModel
{
    public required ObjectivesWorkspaceDto Workspace { get; init; }
}

public sealed record AskQuestionInput(
    Guid QuestionId,
    int Revision,
    ClientProgressSnapshotInput? Progress);

public sealed record CheckComparisonInput(
    Guid FirstEvidenceId,
    Guid SecondEvidenceId,
    int Revision,
    ClientProgressSnapshotInput? Progress);

public sealed record CheckContradictionInput(
    Guid InterviewQuestionId,
    Guid EvidenceId,
    Guid? EvidenceDetailId,
    int Revision,
    ClientProgressSnapshotInput? Progress);

public sealed record CheckPuzzleInput(
    Guid PuzzleId,
    int Revision,
    Guid? SelectedOptionId,
    string? TextAnswer,
    string? NumberAnswer,
    Guid[]? OrderedOptionIds,
    ClientProgressSnapshotInput? Progress);

public sealed record RevealHintInput(
    Guid HintId,
    int Revision,
    ClientProgressSnapshotInput? Progress);
