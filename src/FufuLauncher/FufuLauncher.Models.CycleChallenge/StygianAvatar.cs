using System.Globalization;

namespace FufuLauncher.Models.CycleChallenge;

public sealed record StygianAvatar(int AvatarId, string? IconUrl, int Level, int Rarity, string? Name, int Rank)
{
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

	public bool HasRank => Rank > 0;

	public string RankText
	{
		get
		{
			if (Rank <= 0)
			{
				return string.Empty;
			}
			return Rank.ToString(CultureInfo.InvariantCulture);
		}
	}
}
