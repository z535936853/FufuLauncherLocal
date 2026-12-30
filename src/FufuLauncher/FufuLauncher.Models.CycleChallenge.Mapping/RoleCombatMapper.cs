using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text.Json;
using FufuLauncher.Helpers;
using FufuLauncher.Models.CycleChallenge.Dto;
using FufuLauncher.Services.CycleChallenge;

namespace FufuLauncher.Models.CycleChallenge.Mapping;

public static class RoleCombatMapper
{
	private static readonly TimeSpan MaxRoundDuration = TimeSpan.FromMinutes(30.0);

	public static RoleCombatDisplay Parse(string? payloadJson, string? region = null)
	{
		if (string.IsNullOrWhiteSpace(payloadJson))
		{
			return RoleCombatDisplay.CreateState(TheaterDisplayState.NotParticipated);
		}
		CycleChallengePayloadEnvelope cycleChallengePayloadEnvelope = CycleChallengePayloadReader.Read(payloadJson);
		JsonElement? entry = cycleChallengePayloadEnvelope.Entry;
		if (entry.HasValue)
		{
			JsonElement valueOrDefault = entry.GetValueOrDefault();
			return Map(valueOrDefault.Deserialize<RoleCombatEntryDto>(CycleChallengePayloadReader.SerializerOptions), cycleChallengePayloadEnvelope.IsUnlock, region);
		}
		return RoleCombatDisplay.CreateState(TheaterDisplayState.NotParticipated);
	}

	public static RoleCombatDisplay Map(RoleCombatEntryDto? entry, bool? isUnlock, string? region = null)
	{
		CycleChallengeTimeContext context = CycleChallengeTime.CreateContext(region);
		if (entry == null)
		{
			return RoleCombatDisplay.CreateState((isUnlock == false) ? TheaterDisplayState.NotUnlocked : TheaterDisplayState.NotParticipated);
		}
		bool valueOrDefault = entry.HasData == true;
		bool flag = entry.HasDetailData ?? (entry.Detail != null);
		if (isUnlock == false || (!valueOrDefault && !flag))
		{
			return RoleCombatDisplay.CreateState((isUnlock == false) ? TheaterDisplayState.NotUnlocked : TheaterDisplayState.NotParticipated);
		}
		if (!flag)
		{
			return BuildSummaryOnly(entry, context);
		}
		RoleCombatDetailDto detail = entry.Detail;
		RoleCombatStatDto roleCombatStatDto = entry.Stat ?? detail?.DetailStat;
		RoleCombatScheduleDto schedule = entry.Schedule;
		List<TheaterRound> rounds = MapRounds(detail, roleCombatStatDto, context);
		List<TheaterAvatar> backupAvatars = MapAvatars(detail?.BackupAvatars);
		TheaterBattleStats battleStats = MapBattleStats(detail?.FightStatistics);
		int heraldry = roleCombatStatDto?.Heraldry ?? entry.Heraldry.GetValueOrDefault();
		return new RoleCombatDisplay
		{
			State = TheaterDisplayState.Content,
			PeriodText = FormatPeriod(schedule, entry, context),
			DifficultyName = TheaterDifficulty.GetDisplayName(roleCombatStatDto?.DifficultyId ?? entry.DifficultyId.GetValueOrDefault()),
			HeraldryIconPath = CycleChallengeIcons.TheaterHeraldry(heraldry),
			MaxRoundText = FormatMaxRound(roleCombatStatDto, entry),
			MedalIcons = MapMedalIcons(rounds),
			CoinText = FormatNumber((roleCombatStatDto?.CoinNum).GetValueOrDefault()),
			AvatarBonusText = FormatNumber((roleCombatStatDto?.AvatarBonusNum).GetValueOrDefault()),
			RentText = FormatNumber((roleCombatStatDto?.RentCount).GetValueOrDefault()),
			Rounds = rounds,
			BackupAvatars = backupAvatars,
			BattleStats = battleStats
		};
	}

	private static RoleCombatDisplay BuildSummaryOnly(RoleCombatEntryDto entry, CycleChallengeTimeContext context)
	{
		RoleCombatStatDto roleCombatStatDto = entry.Stat ?? entry.Detail?.DetailStat;
		RoleCombatScheduleDto schedule = entry.Schedule;
		int heraldry = roleCombatStatDto?.Heraldry ?? entry.Heraldry.GetValueOrDefault();
		return new RoleCombatDisplay
		{
			State = TheaterDisplayState.Content,
			PeriodText = FormatPeriod(schedule, entry, context),
			DifficultyName = TheaterDifficulty.GetDisplayName(roleCombatStatDto?.DifficultyId ?? entry.DifficultyId.GetValueOrDefault()),
			HeraldryIconPath = CycleChallengeIcons.TheaterHeraldry(heraldry),
			MaxRoundText = FormatMaxRound(roleCombatStatDto, entry),
			CoinText = FormatNumber((roleCombatStatDto?.CoinNum).GetValueOrDefault()),
			AvatarBonusText = FormatNumber((roleCombatStatDto?.AvatarBonusNum).GetValueOrDefault()),
			RentText = FormatNumber((roleCombatStatDto?.RentCount).GetValueOrDefault())
		};
	}

	private static List<TheaterRound> MapRounds(RoleCombatDetailDto? detail, RoleCombatStatDto? stat, CycleChallengeTimeContext context)
	{
		List<RoleCombatRoundDto> list = detail?.RoundsData;
		if (list == null || list.Count == 0)
		{
			return new List<TheaterRound>();
		}
		List<int> list2 = stat?.GetMedalRoundList;
		List<TheaterRound> list3 = new List<TheaterRound>(list.Count);
		long? num = null;
		for (int i = 0; i < list.Count; i++)
		{
			RoleCombatRoundDto roleCombatRoundDto = list[i];
			if (roleCombatRoundDto == null)
			{
				continue;
			}
			bool flag = roleCombatRoundDto.IsGetMedal ?? (list2 != null && i < list2.Count && list2[i] != 0);
			bool valueOrDefault = roleCombatRoundDto.IsTarot == true;
			int valueOrDefault2 = roleCombatRoundDto.RoundId.GetValueOrDefault();
			long? num2 = ParseUnixSeconds(roleCombatRoundDto.FinishTime);
			string durationText = string.Empty;
			if (num.HasValue)
			{
				long valueOrDefault3 = num.GetValueOrDefault();
				if (num2.HasValue)
				{
					long valueOrDefault4 = num2.GetValueOrDefault();
					if (valueOrDefault4 >= valueOrDefault3)
					{
						long num3 = valueOrDefault4 - valueOrDefault3;
						if (num3 > 0 && num3 <= (long)MaxRoundDuration.TotalSeconds)
						{
							durationText = string.Format("Theater_UsedTime".GetLocalized(), FormatDuration(num3));
						}
					}
				}
			}
			if (num2.HasValue)
			{
				num = num2;
			}
			string tarotIconPath = (valueOrDefault ? CycleChallengeIcons.Tarot(flag) : string.Empty);
			list3.Add(new TheaterRound(valueOrDefault2, flag, valueOrDefault, FormatRoundTitle(roleCombatRoundDto, valueOrDefault), CycleChallengeIcons.TheaterStar(flag), FormatFinishTime(roleCombatRoundDto, context), durationText, tarotIconPath, MapAvatars(roleCombatRoundDto.Avatars), MapEnemies(roleCombatRoundDto.Enemies), MapBuffs(roleCombatRoundDto.ChoiceCards), roleCombatRoundDto.SplendourBuff?.Summary?.Description ?? string.Empty, MapSplendourBuffs(roleCombatRoundDto.SplendourBuff)));
		}
		return list3;
	}

	private static string FormatMaxRound(RoleCombatStatDto? stat, RoleCombatEntryDto entry)
	{
		int? num = stat?.MaxRoundId ?? entry.MaxRoundId;
		int valueOrDefault = (stat?.TarotFinishedCount).GetValueOrDefault();
		if (valueOrDefault <= 0)
		{
			return string.Format("Theater_RoundTitle".GetLocalized(), num);
		}
		return string.Format("Theater_MaxRoundWithTarot".GetLocalized(), num, valueOrDefault);
	}

	private static List<TheaterMedalIcon> MapMedalIcons(List<TheaterRound> rounds)
	{
		if (rounds.Count == 0)
		{
			return new List<TheaterMedalIcon>();
		}
		List<TheaterMedalIcon> list = new List<TheaterMedalIcon>(rounds.Count);
		foreach (TheaterRound round in rounds)
		{
			string iconPath = (round.IsTarot ? CycleChallengeIcons.Tarot(round.IsGetMedal) : CycleChallengeIcons.TheaterStar(round.IsGetMedal));
			list.Add(new TheaterMedalIcon(iconPath));
		}
		return list;
	}

	private static List<TheaterAvatar> MapAvatars(List<RoleCombatAvatarDto>? avatars)
	{
		if (avatars == null || avatars.Count == 0)
		{
			return new List<TheaterAvatar>();
		}
		List<TheaterAvatar> list = new List<TheaterAvatar>(avatars.Count);
		foreach (RoleCombatAvatarDto avatar in avatars)
		{
			if (avatar != null)
			{
				list.Add(new TheaterAvatar(avatar.AvatarId.GetValueOrDefault(), avatar.Image, avatar.Level.GetValueOrDefault(), avatar.Rarity.GetValueOrDefault(), avatar.Name, avatar.AvatarType ?? 1));
			}
		}
		return list;
	}

	private static List<TheaterEnemy> MapEnemies(List<RoleCombatEnemyDto>? enemies)
	{
		if (enemies == null || enemies.Count == 0)
		{
			return new List<TheaterEnemy>();
		}
		List<TheaterEnemy> list = new List<TheaterEnemy>(enemies.Count);
		foreach (RoleCombatEnemyDto enemy in enemies)
		{
			if (enemy != null && (!string.IsNullOrWhiteSpace(enemy.Name) || !string.IsNullOrWhiteSpace(enemy.Icon)))
			{
				list.Add(new TheaterEnemy(enemy.Name, enemy.Icon, enemy.Level.GetValueOrDefault()));
			}
		}
		return list;
	}

	private static List<TheaterBuff> MapBuffs(List<RoleCombatBuffDto>? buffs)
	{
		if (buffs == null || buffs.Count == 0)
		{
			return new List<TheaterBuff>();
		}
		List<TheaterBuff> list = new List<TheaterBuff>(buffs.Count);
		foreach (RoleCombatBuffDto buff in buffs)
		{
			if (buff != null)
			{
				string text = NormalizeRichText(buff.Name);
				string text2 = NormalizeRichText(buff.Description);
				if (text.Length != 0 || text2.Length != 0 || !string.IsNullOrWhiteSpace(buff.Icon))
				{
					list.Add(new TheaterBuff(buff.Icon, text, text2, buff.IsEnhanced == true));
				}
			}
		}
		return list;
	}

	private static List<TheaterSplendourBuff> MapSplendourBuffs(RoleCombatSplendourBuffDto? splendour)
	{
		if (splendour?.Buffs == null || splendour.Buffs.Count == 0)
		{
			return new List<TheaterSplendourBuff>();
		}
		List<TheaterSplendourBuff> list = new List<TheaterSplendourBuff>(splendour.Buffs.Count);
		foreach (RoleCombatSplendourBuffItemDto buff in splendour.Buffs)
		{
			if (buff == null)
			{
				continue;
			}
			List<string> list2 = new List<string>();
			List<RoleCombatBuffDto> levelEffects = buff.LevelEffects;
			if (levelEffects != null && levelEffects.Count > 0)
			{
				foreach (RoleCombatBuffDto levelEffect in buff.LevelEffects)
				{
					if (levelEffect != null)
					{
						string text = NormalizeRichText(levelEffect.Description);
						if (text.Length > 0)
						{
							list2.Add(text);
						}
					}
				}
			}
			string text2 = NormalizeRichText(buff.Name);
			if (text2.Length != 0 || !string.IsNullOrWhiteSpace(buff.Icon))
			{
				list.Add(new TheaterSplendourBuff(buff.Icon, text2, buff.Level.GetValueOrDefault(), list2));
			}
		}
		return list;
	}

	private static string NormalizeRichText(string? text)
	{
		if (!string.IsNullOrEmpty(text))
		{
			return text.Replace("\\n", "\n", StringComparison.Ordinal);
		}
		return string.Empty;
	}

	private static TheaterBattleStats? MapBattleStats(RoleCombatFightStatisticsDto? fight)
	{
		if (fight == null)
		{
			return null;
		}
		int valueOrDefault = fight.TotalUseTime.GetValueOrDefault();
		if (fight.IsShowBattleStats != true && valueOrDefault <= 0)
		{
			return null;
		}
		List<TheaterAvatarDamage> list = new List<TheaterAvatarDamage>();
		List<RoleCombatAvatarStatisticsDto> shortestAvatarList = fight.ShortestAvatarList;
		if (shortestAvatarList != null && shortestAvatarList.Count > 0)
		{
			foreach (RoleCombatAvatarStatisticsDto shortestAvatar in fight.ShortestAvatarList)
			{
				if (shortestAvatar != null && shortestAvatar.AvatarId.GetValueOrDefault() > 0)
				{
					list.Add(new TheaterAvatarDamage(shortestAvatar.AvatarId.GetValueOrDefault(), shortestAvatar.AvatarIcon, shortestAvatar.Rarity.GetValueOrDefault(), ParseValue(shortestAvatar.Value)));
				}
			}
		}
		return new TheaterBattleStats((valueOrDefault > 0) ? FormatDuration(valueOrDefault) : string.Empty, MapAvatarDamage(fight.MaxDefeatAvatar), MapAvatarDamage(fight.MaxDamageAvatar), MapAvatarDamage(fight.MaxTakeDamageAvatar), list);
	}

	private static TheaterAvatarDamage? MapAvatarDamage(RoleCombatAvatarStatisticsDto? avatar)
	{
		if (avatar == null || avatar.AvatarId.GetValueOrDefault() <= 0)
		{
			return null;
		}
		return new TheaterAvatarDamage(avatar.AvatarId.GetValueOrDefault(), avatar.AvatarIcon, avatar.Rarity.GetValueOrDefault(), ParseValue(avatar.Value));
	}

	private static long ParseValue(string? value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return 0L;
		}
		if (!long.TryParse(value.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
		{
			return 0L;
		}
		return result;
	}

	private static long? ParseUnixSeconds(string? raw)
	{
		if (string.IsNullOrWhiteSpace(raw))
		{
			return null;
		}
		if (!long.TryParse(raw.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var result) || result <= 0)
		{
			return null;
		}
		return result;
	}

	private static string FormatRoundTitle(RoleCombatRoundDto round, bool isTarot)
	{
		if (!isTarot)
		{
			return string.Format("Theater_RoundTitle".GetLocalized(), round.RoundId.GetValueOrDefault());
		}
		int valueOrDefault = round.TarotSerialNumber.GetValueOrDefault();
		if (valueOrDefault <= 0)
		{
			return "Theater_TarotTitleShort".GetLocalized();
		}
		return string.Format("Theater_TarotTitle".GetLocalized(), ToRoman(valueOrDefault));
	}

	private static string FormatFinishTime(RoleCombatRoundDto round, CycleChallengeTimeContext context)
	{
		RoleCombatDateTimeDto finishDateTime = round.FinishDateTime;
		if (finishDateTime != null && finishDateTime.Year.GetValueOrDefault() > 0 && finishDateTime.Month.GetValueOrDefault() > 0 && finishDateTime.Day.GetValueOrDefault() > 0)
		{
			DateTime value = new DateTime(finishDateTime.Year ?? 1, finishDateTime.Month ?? 1, finishDateTime.Day ?? 1, Math.Clamp(finishDateTime.Hour.GetValueOrDefault(), 0, 23), Math.Clamp(finishDateTime.Minute.GetValueOrDefault(), 0, 59), Math.Clamp(finishDateTime.Second.GetValueOrDefault(), 0, 59), DateTimeKind.Unspecified);
			return string.Format("Theater_FinishAt".GetLocalized(), CycleChallengeTime.FormatWallClock(value, "MM-dd HH:mm", context));
		}
		long? num = ParseUnixSeconds(round.FinishTime);
		if (!num.HasValue)
		{
			return string.Empty;
		}
		return string.Format("Theater_FinishAt".GetLocalized(), CycleChallengeTime.FormatUnix(num.Value, "MM-dd HH:mm", context));
	}

	private static string FormatPeriod(RoleCombatScheduleDto? schedule, RoleCombatEntryDto entry, CycleChallengeTimeContext context)
	{
		string text = FormatUnixTime(schedule?.StartTime ?? entry.StartTime, context);
		string text2 = FormatUnixTime(schedule?.EndTime ?? entry.EndTime, context);
		if (text.Length == 0)
		{
			text = FormatDateTime(schedule?.StartDateTime, context);
		}
		if (text2.Length == 0)
		{
			text2 = FormatDateTime(schedule?.EndDateTime, context);
		}
		if (text.Length > 0 && text2.Length > 0)
		{
			return text + " - " + text2;
		}
		if (text.Length <= 0)
		{
			return text2;
		}
		return text;
	}

	private static string FormatDateTime(RoleCombatDateTimeDto? dateTime, CycleChallengeTimeContext context)
	{
		if (dateTime == null || dateTime.Year.GetValueOrDefault() <= 0 || dateTime.Month.GetValueOrDefault() <= 0 || dateTime.Day.GetValueOrDefault() <= 0)
		{
			return string.Empty;
		}
		return CycleChallengeTime.FormatWallClock(new DateTime(dateTime.Year ?? 1, dateTime.Month ?? 1, dateTime.Day ?? 1, 0, 0, 0, DateTimeKind.Unspecified), "yyyy.MM.dd", context);
	}

	private static string FormatUnixTime(string? raw, CycleChallengeTimeContext context)
	{
		long? num = ParseUnixSeconds(raw);
		if (!num.HasValue)
		{
			return string.Empty;
		}
		return CycleChallengeTime.FormatUnix(num.Value, "yyyy.MM.dd", context);
	}

	internal static string FormatDuration(long seconds)
	{
		if (seconds <= 0)
		{
			return string.Empty;
		}
		TimeSpan timeSpan = TimeSpan.FromSeconds(seconds);
		IFormatProvider invariantCulture;
		if (!(timeSpan.TotalHours >= 1.0))
		{
			invariantCulture = CultureInfo.InvariantCulture;
			IFormatProvider provider = invariantCulture;
			DefaultInterpolatedStringHandler handler = new DefaultInterpolatedStringHandler(1, 2, invariantCulture);
			handler.AppendFormatted(timeSpan.Minutes, "D2");
			handler.AppendLiteral(":");
			handler.AppendFormatted(timeSpan.Seconds, "D2");
			return string.Create(provider, ref handler);
		}
		invariantCulture = CultureInfo.InvariantCulture;
		IFormatProvider provider2 = invariantCulture;
		DefaultInterpolatedStringHandler handler2 = new DefaultInterpolatedStringHandler(2, 3, invariantCulture);
		handler2.AppendFormatted((int)timeSpan.TotalHours, "D2");
		handler2.AppendLiteral(":");
		handler2.AppendFormatted(timeSpan.Minutes, "D2");
		handler2.AppendLiteral(":");
		handler2.AppendFormatted(timeSpan.Seconds, "D2");
		return string.Create(provider2, ref handler2);
	}

	private static string FormatNumber(int? value)
	{
		if (value.HasValue)
		{
			if (value.Value <= 0)
			{
				return "0";
			}
			return value.Value.ToString(CultureInfo.InvariantCulture);
		}
		return "--";
	}

	private static string ToRoman(int value)
	{
		string[] array = new string[20]
		{
			"I", "II", "III", "IV", "V", "VI", "VII", "VIII", "IX", "X",
			"XI", "XII", "XIII", "XIV", "XV", "XVI", "XVII", "XVIII", "XIX", "XX"
		};
		if (value < 1 || value > array.Length)
		{
			return value.ToString(CultureInfo.InvariantCulture);
		}
		return array[value - 1];
	}
}
