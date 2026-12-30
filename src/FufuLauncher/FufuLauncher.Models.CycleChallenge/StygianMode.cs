using System;
using System.Collections.Generic;
using FufuLauncher.Helpers;

namespace FufuLauncher.Models.CycleChallenge;

public sealed record StygianMode(bool HasData, string DifficultyName, string DifficultyIconPath, string BestTimeText, string ExtremeValueText, IReadOnlyList<StygianChallenge> Challenges)
{
	public bool HasDifficulty
	{
		get
		{
			if (DifficultyName.Length > 0)
			{
				return DifficultyName != "Stygian_Difficulty_Unknown".GetLocalized();
			}
			return false;
		}
	}

	public bool HasDifficultyIcon => DifficultyIconPath.Length > 0;

	public bool HasBestTime => BestTimeText.Length > 0;

	public bool HasExtremeValue => ExtremeValueText.Length > 0;

	public bool HasChallenges => Challenges.Count > 0;

	public string EmptyText
	{
		get
		{
			if (!HasData)
			{
				return "Stygian_NoCoopData".GetLocalized();
			}
			return string.Empty;
		}
	}

	public static StygianMode CreateEmpty(bool hasData = false)
	{
		return new StygianMode(hasData, string.Empty, string.Empty, string.Empty, string.Empty, Array.Empty<StygianChallenge>());
	}
}
