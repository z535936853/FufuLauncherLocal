using System;
using System.Collections.Generic;
using System.Globalization;
using FufuLauncher.Services.CycleChallenge;

namespace FufuLauncher.Models.CycleChallenge;

public sealed record SpiralAbyssFloor(int Index, bool IsUnlocked, int Star, int MaxStar, IReadOnlyList<string> LeyLineDisorder, IReadOnlyList<string> LeyLineDisorderUpper, IReadOnlyList<string> LeyLineDisorderLower, IReadOnlyList<SpiralAbyssLevel> Levels)
{
	public string IndexText => Index.ToString(CultureInfo.InvariantCulture);

	public string StarText
	{
		get
		{
			if (MaxStar <= 0)
			{
				return Star.ToString(CultureInfo.InvariantCulture);
			}
			return Star.ToString(CultureInfo.InvariantCulture) + "/" + MaxStar.ToString(CultureInfo.InvariantCulture);
		}
	}

	public string AbyssStar => CycleChallengeIcons.AbyssStar();

	public bool HasCommonLeyLine => LeyLineDisorder.Count > 0;

	public bool HasUpperLeyLine => LeyLineDisorderUpper.Count > 0;

	public bool HasLowerLeyLine => LeyLineDisorderLower.Count > 0;

	public bool ShowSplitLeyLine
	{
		get
		{
			if (!HasUpperLeyLine)
			{
				return HasLowerLeyLine;
			}
			return true;
		}
	}

	public bool ShowCommonLeyLine
	{
		get
		{
			if (!ShowSplitLeyLine)
			{
				return HasCommonLeyLine;
			}
			return false;
		}
	}

	public bool HasLeyLineDisorder
	{
		get
		{
			if (!ShowSplitLeyLine)
			{
				return ShowCommonLeyLine;
			}
			return true;
		}
	}

	public string LeyLineText => string.Join(Environment.NewLine, LeyLineDisorder);

	public string UpperLeyLineText => string.Join(Environment.NewLine, LeyLineDisorderUpper);

	public string LowerLeyLineText => string.Join(Environment.NewLine, LeyLineDisorderLower);

	public bool HasLevels => Levels.Count > 0;

	public bool IsLocked => !IsUnlocked;
}
