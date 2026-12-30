namespace FufuLauncher.Models.CycleChallenge;

public sealed record StygianBling(int AvatarId, string? IconUrl, int Rarity, string? Name, bool IsPlus)
{
	public double IconOpacity
	{
		get
		{
			if (!IsPlus)
			{
				return 0.45;
			}
			return 1.0;
		}
	}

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
