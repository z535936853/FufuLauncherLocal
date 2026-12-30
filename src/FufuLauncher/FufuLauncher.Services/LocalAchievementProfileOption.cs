namespace FufuLauncher.Services;

public sealed class LocalAchievementProfileOption
{
	public string DisplayName { get; init; } = string.Empty;

	public string ProfileName { get; init; } = string.Empty;

	public string DbPath { get; init; } = string.Empty;

	public bool IsCurrentActive { get; init; }

	public bool IsNewProfileOption { get; init; }

	public override string ToString()
	{
		return DisplayName;
	}
}
