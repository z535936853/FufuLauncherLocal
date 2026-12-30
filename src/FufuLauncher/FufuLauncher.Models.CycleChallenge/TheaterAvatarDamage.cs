using System.Globalization;

namespace FufuLauncher.Models.CycleChallenge;

public sealed record TheaterAvatarDamage(int AvatarId, string? IconUrl, int Rarity, long Value)
{
	public string ValueText
	{
		get
		{
			if (Value <= 0)
			{
				return "--";
			}
			return Value.ToString("N0", CultureInfo.InvariantCulture);
		}
	}
}
