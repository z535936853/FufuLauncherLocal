namespace FufuLauncher.Models.CycleChallenge;

public sealed record StygianBestAvatar(int AvatarId, string? IconUrl, string ValueText, string TypeText, int Type)
{
	public bool HasTypeText => TypeText.Length > 0;

	public bool HasValue => ValueText.Length > 0;
}
