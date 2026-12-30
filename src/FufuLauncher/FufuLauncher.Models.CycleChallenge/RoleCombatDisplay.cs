using System;
using System.Collections.Generic;
using FufuLauncher.Helpers;

namespace FufuLauncher.Models.CycleChallenge;

public sealed record RoleCombatDisplay
{
	public TheaterDisplayState State { get; init; } = TheaterDisplayState.NotParticipated;

	public string ErrorMessage { get; init; } = string.Empty;

	public string PeriodText { get; init; } = string.Empty;

	public string DifficultyName { get; init; } = string.Empty;

	public string HeraldryIconPath { get; init; } = string.Empty;

	public string MaxRoundText { get; init; } = "--";

	public IReadOnlyList<TheaterMedalIcon> MedalIcons { get; init; } = Array.Empty<TheaterMedalIcon>();

	public string CoinText { get; init; } = "--";

	public string AvatarBonusText { get; init; } = "--";

	public string RentText { get; init; } = "--";

	public IReadOnlyList<TheaterRound> Rounds { get; init; } = Array.Empty<TheaterRound>();

	public IReadOnlyList<TheaterAvatar> BackupAvatars { get; init; } = Array.Empty<TheaterAvatar>();

	public TheaterBattleStats? BattleStats { get; init; }

	public bool ShowContent => State == TheaterDisplayState.Content;

	public bool HasState => State != TheaterDisplayState.Content;

	public string StateTitle => State switch
	{
		TheaterDisplayState.NotUnlocked => "CycleChallenge_NotUnlocked".GetLocalized(), 
		TheaterDisplayState.NotParticipated => "CycleChallenge_NotParticipated".GetLocalized(), 
		TheaterDisplayState.NoDetail => "Theater_NoDetail".GetLocalized(), 
		TheaterDisplayState.Error => "CycleChallenge_LoadFailed".GetLocalized(), 
		_ => string.Empty, 
	};

	public string StateDetail
	{
		get
		{
			if (State != TheaterDisplayState.Error)
			{
				return string.Empty;
			}
			return ErrorMessage;
		}
	}

	public bool HasStateDetail => StateDetail.Length > 0;

	public bool HasPeriod => PeriodText.Length > 0;

	public bool HasHeraldryIcon => HeraldryIconPath.Length > 0;

	public bool HasRounds => Rounds.Count > 0;

	public bool HasNoRounds => Rounds.Count == 0;

	public bool HasMedalIcons => MedalIcons.Count > 0;

	public bool HasBackupAvatars => BackupAvatars.Count > 0;

	public bool ShowBattleStats => (object)BattleStats != null;

	public string BattleTotalTimeText => BattleStats?.TotalTimeText ?? string.Empty;

	public bool HasBattleTotalTime => BattleTotalTimeText.Length > 0;

	public TheaterAvatarDamage? MaxDefeat => BattleStats?.MaxDefeat;

	public string MaxDefeatValueText => MaxDefeat?.ValueText ?? "--";

	public string? MaxDefeatIconUrl => MaxDefeat?.IconUrl;

	public int MaxDefeatAvatarId => MaxDefeat?.AvatarId ?? 0;

	public int MaxDefeatRarity => MaxDefeat?.Rarity ?? 0;

	public bool HasMaxDefeat => (object)MaxDefeat != null;

	public TheaterAvatarDamage? MaxDamage => BattleStats?.MaxDamage;

	public string MaxDamageValueText => MaxDamage?.ValueText ?? "--";

	public string? MaxDamageIconUrl => MaxDamage?.IconUrl;

	public int MaxDamageAvatarId => MaxDamage?.AvatarId ?? 0;

	public int MaxDamageRarity => MaxDamage?.Rarity ?? 0;

	public bool HasMaxDamage => (object)MaxDamage != null;

	public TheaterAvatarDamage? MaxTakeDamage => BattleStats?.MaxTakeDamage;

	public string MaxTakeDamageValueText => MaxTakeDamage?.ValueText ?? "--";

	public string? MaxTakeDamageIconUrl => MaxTakeDamage?.IconUrl;

	public int MaxTakeDamageAvatarId => MaxTakeDamage?.AvatarId ?? 0;

	public int MaxTakeDamageRarity => MaxTakeDamage?.Rarity ?? 0;

	public bool HasMaxTakeDamage => (object)MaxTakeDamage != null;

	public IReadOnlyList<TheaterAvatarDamage> ShortestClear => BattleStats?.ShortestClear ?? Array.Empty<TheaterAvatarDamage>();

	public bool HasShortestClear => ShortestClear.Count > 0;

	public static RoleCombatDisplay CreateState(TheaterDisplayState state, string? detail = null)
	{
		return new RoleCombatDisplay
		{
			State = state,
			ErrorMessage = (detail ?? string.Empty)
		};
	}

	public static RoleCombatDisplay CreateError(string message)
	{
		return CreateState(TheaterDisplayState.Error, message);
	}
}
