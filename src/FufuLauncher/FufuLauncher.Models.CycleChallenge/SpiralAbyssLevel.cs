using System;
using System.Collections.Generic;
using System.Globalization;

namespace FufuLauncher.Models.CycleChallenge;

public sealed record SpiralAbyssLevel(int Index, int Star, int MaxStar, IReadOnlyList<SpiralAbyssBattle> Battles)
{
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

	public string IndexText => Index.ToString(CultureInfo.InvariantCulture);

	public SpiralAbyssBattle? UpperBattle => FindBattle(1);

	public SpiralAbyssBattle? LowerBattle => FindBattle(2);

	public IReadOnlyList<SpiralAbyssAvatar> UpperAvatars => UpperBattle?.Avatars ?? Array.Empty<SpiralAbyssAvatar>();

	public IReadOnlyList<SpiralAbyssAvatar> LowerAvatars => LowerBattle?.Avatars ?? Array.Empty<SpiralAbyssAvatar>();

	public string UpperTimeText => UpperBattle?.TimeText ?? "--";

	public string LowerTimeText => LowerBattle?.TimeText ?? "--";

	public bool HasUpperBattle => (object)UpperBattle != null;

	public bool HasLowerBattle => (object)LowerBattle != null;

	private SpiralAbyssBattle? FindBattle(int battleIndex)
	{
		foreach (SpiralAbyssBattle battle in Battles)
		{
			if (battle.Index == battleIndex)
			{
				return battle;
			}
		}
		return null;
	}
}
