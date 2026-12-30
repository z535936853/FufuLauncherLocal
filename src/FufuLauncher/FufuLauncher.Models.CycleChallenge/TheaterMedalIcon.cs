namespace FufuLauncher.Models.CycleChallenge;

public sealed record TheaterMedalIcon(string IconPath)
{
	public bool HasIcon => !string.IsNullOrWhiteSpace(IconPath);
}
