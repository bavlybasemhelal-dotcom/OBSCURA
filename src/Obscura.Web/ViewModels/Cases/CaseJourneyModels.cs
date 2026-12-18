using Obscura.Web.Models.Cases;
using Obscura.Web.Services.Cases;

namespace Obscura.Web.ViewModels.Cases;

public sealed class InvestigatorDashboardViewModel
{
    public int PublishedCount { get; init; }
    public int CategoryCount { get; init; }
    public IReadOnlyList<PublicCaseCardDto> FeaturedCases { get; init; } = [];
}

public sealed class CaseLibraryViewModel
{
    public string? Search { get; init; }
    public string? Category { get; init; }
    public CaseDifficulty? Difficulty { get; init; }
    public bool HasActiveFilters =>
        !string.IsNullOrWhiteSpace(Search) || !string.IsNullOrWhiteSpace(Category) || Difficulty.HasValue;
    public IReadOnlyList<PublicCategoryDto> Categories { get; init; } = [];
    public IReadOnlyList<PublicCaseCardDto> Cases { get; init; } = [];
}

public sealed class CaseStoryViewModel
{
    public required PublicCaseHeaderDto Case { get; init; }
    public required StoryChapterViewDto Chapter { get; init; }
}

public sealed class CaseBriefingViewModel
{
    public required CaseBriefingDto Briefing { get; init; }
}

public sealed class InvestigationRoomViewModel
{
    public required InvestigationRoomDto Room { get; init; }
    public bool ShowDevelopmentUpcomingTools { get; init; }
}
