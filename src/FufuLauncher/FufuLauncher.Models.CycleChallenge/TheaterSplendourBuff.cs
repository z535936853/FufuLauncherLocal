using System.Collections.Generic;

namespace FufuLauncher.Models.CycleChallenge;

public sealed record TheaterSplendourBuff(string? IconUrl, string Name, int Level, IReadOnlyList<string> Effects)
{
	public bool HasIcon => !string.IsNullOrWhiteSpace(IconUrl);

	public bool HasName => !string.IsNullOrWhiteSpace(Name);

	public bool HasLevel => Level > 0;

	public string LevelText
	{
		get
		{
			if (Level <= 0)
			{
				return string.Empty;
			}
			return $"Lv.{Level}";
		}
	}

	public bool HasEffects => Effects.Count > 0;
}
