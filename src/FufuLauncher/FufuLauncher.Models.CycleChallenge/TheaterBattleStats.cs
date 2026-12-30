using System.Collections.Generic;

namespace FufuLauncher.Models.CycleChallenge;

public sealed record TheaterBattleStats(string TotalTimeText, TheaterAvatarDamage? MaxDefeat, TheaterAvatarDamage? MaxDamage, TheaterAvatarDamage? MaxTakeDamage, IReadOnlyList<TheaterAvatarDamage> ShortestClear)
{
	public bool HasTotalTime => TotalTimeText.Length > 0;

	public bool HasMaxDefeat => (object)MaxDefeat != null;

	public bool HasMaxDamage => (object)MaxDamage != null;

	public bool HasMaxTakeDamage => (object)MaxTakeDamage != null;

	public bool HasShortestClear => ShortestClear.Count > 0;
}
