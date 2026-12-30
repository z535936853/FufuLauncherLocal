using System.Collections.Generic;

namespace FufuLauncher.Models.CycleChallenge;

public sealed record TheaterRound(int RoundId, bool IsGetMedal, bool IsTarot, string Title, string MedalIconPath, string FinishTimeText, string DurationText, string TarotIconPath, IReadOnlyList<TheaterAvatar> Avatars, IReadOnlyList<TheaterEnemy> Enemies, IReadOnlyList<TheaterBuff> ChoiceCards, string SplendourSummary, IReadOnlyList<TheaterSplendourBuff> SplendourBuffs)
{
	public bool HasMedal => IsGetMedal;

	public bool HasNoMedal => !IsGetMedal;

	public bool HasMedalIcon => !string.IsNullOrWhiteSpace(MedalIconPath);

	public bool HasTarotIcon => !string.IsNullOrWhiteSpace(TarotIconPath);

	public bool HasAvatars => Avatars.Count > 0;

	public bool HasEnemies => Enemies.Count > 0;

	public bool HasFinishTime => FinishTimeText.Length > 0;

	public bool HasDuration => DurationText.Length > 0;

	public bool HasChoiceCards => ChoiceCards.Count > 0;

	public bool HasSplendour
	{
		get
		{
			if (!HasSplendourSummary)
			{
				return SplendourBuffs.Count > 0;
			}
			return true;
		}
	}

	public bool HasSplendourSummary => !string.IsNullOrWhiteSpace(SplendourSummary);
}
