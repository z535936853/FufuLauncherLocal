namespace FufuLauncher.Models.CycleChallenge;

public sealed record TheaterBuff(string? IconUrl, string Name, string Description, bool IsEnhanced)
{
	public bool HasIcon => !string.IsNullOrWhiteSpace(IconUrl);

	public bool HasName => !string.IsNullOrWhiteSpace(Name);

	public bool HasDescription => !string.IsNullOrWhiteSpace(Description);
}
