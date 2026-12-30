using FufuLauncher.Helpers;

namespace FufuLauncher.Models.CycleChallenge;

public sealed record TheaterAvatar(int AvatarId, string? IconUrl, int Level, int Rarity, string? Name, int AvatarType)
{
	public bool IsTrial => AvatarType == 2;

	public bool IsSupport => AvatarType == 3;

	public string TypeText => AvatarType switch
	{
		2 => "Theater_AvatarTrial".GetLocalized(), 
		3 => "Theater_AvatarSupport".GetLocalized(), 
		_ => string.Empty, 
	};

	public bool HasTypeText => TypeText.Length > 0;

	public bool HasIcon => !string.IsNullOrWhiteSpace(IconUrl);

	public string DisplayName
	{
		get
		{
			if (!string.IsNullOrWhiteSpace(Name))
			{
				return Name;
			}
			return "?";
		}
	}
}
