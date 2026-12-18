namespace Obscura.Web.Models.Cases;

public enum CaseDifficulty
{
    Easy = 0,
    Medium = 1,
    Hard = 2
}

public enum CaseStatus
{
    Draft = 0,
    Published = 1
}

public enum MediaRole
{
    Cover = 0,
    Story = 1,
    Panorama = 2,
    Map = 3,
    Portrait = 4,
    Evidence = 5,
    Detail = 6,
    Ending = 7
}

public enum MediaAccess
{
    PublicCase = 0,
    LockedDetail = 1,
    Solution = 2
}

public enum EvidenceKind
{
    Document = 0,
    Photograph = 1,
    Object = 2,
    Record = 3,
    Other = 4
}

public enum EvidencePageRole
{
    Page = 0,
    Front = 1,
    Back = 2
}

[Flags]
public enum EvidenceTools
{
    None = 0,
    Magnifier = 1,
    Flashlight = 2,
    Ultraviolet = 4,
    Scanner = 8,
    Compare = 16
}

public enum PuzzleKind
{
    Choice = 0,
    Text = 1,
    Number = 2,
    Order = 3
}

public enum ConditionMode
{
    All = 0,
    Any = 1
}

public enum ConditionKind
{
    DiscoveredEvidence = 0,
    InspectedDetail = 1,
    AnsweredQuestion = 2,
    SolvedPuzzle = 3,
    ConfirmedContradiction = 4,
    ExploredLocation = 5,
    CompletedObjective = 6,
    MadeComparison = 7,
    RecordedTheory = 8,
    CorrectDeduction = 9
}

public enum EffectTrigger
{
    SceneHotspot = 0,
    EvidenceDetail = 1,
    InterviewQuestion = 2,
    Puzzle = 3,
    Comparison = 4,
    Contradiction = 5,
    ConditionGroup = 6
}

public enum EffectTarget
{
    Evidence = 0,
    EvidenceDetail = 1,
    InterviewQuestion = 2,
    Location = 3,
    Objective = 4
}
