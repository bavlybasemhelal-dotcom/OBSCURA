namespace Obscura.Web.ViewModels;

public sealed record CinematicImage(string File, string DescriptionKey);

public sealed record LandingPresentation(CinematicImage Image, bool HasSeenIntro);

public sealed record OnboardingPresentation(int Chapter, int Total, CinematicImage Image, string TextKey);
