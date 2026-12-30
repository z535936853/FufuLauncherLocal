using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.Json;
using FufuLauncher.Helpers;
using FufuLauncher.Models.CycleChallenge.Dto;
using FufuLauncher.Services.CycleChallenge;

namespace FufuLauncher.Models.CycleChallenge.Mapping;

public static class HardChallengeMapper
{
	public static HardChallengeDisplay Parse(string? payloadJson, string? region = null)
	{
		if (string.IsNullOrWhiteSpace(payloadJson))
		{
			return HardChallengeDisplay.CreateState(StygianDisplayState.NotParticipated);
		}
		CycleChallengePayloadEnvelope cycleChallengePayloadEnvelope = CycleChallengePayloadReader.Read(payloadJson);
		JsonElement? entry = cycleChallengePayloadEnvelope.Entry;
		if (entry.HasValue)
		{
			JsonElement valueOrDefault = entry.GetValueOrDefault();
			return Map(valueOrDefault.Deserialize<HardChallengeEntryDto>(CycleChallengePayloadReader.SerializerOptions), cycleChallengePayloadEnvelope.IsUnlock, region);
		}
		return HardChallengeDisplay.CreateState((cycleChallengePayloadEnvelope.IsUnlock == false) ? StygianDisplayState.NotUnlocked : StygianDisplayState.NotParticipated);
	}

	public static HardChallengeDisplay Map(HardChallengeEntryDto? entry, bool? isUnlock, string? region = null)
	{
		CycleChallengeTimeContext context = CycleChallengeTime.CreateContext(region);
		if (entry == null)
		{
			return HardChallengeDisplay.CreateState((isUnlock == false) ? StygianDisplayState.NotUnlocked : StygianDisplayState.NotParticipated);
		}
		if (isUnlock == false)
		{
			return HardChallengeDisplay.CreateState(StygianDisplayState.NotUnlocked);
		}
		StygianMode stygianMode = MapMode(entry.Single);
		StygianMode stygianMode2 = MapMode(entry.MultiPlayer);
		List<StygianBling> blings = MapBlings(entry.Blings);
		if (!stygianMode.HasData && !stygianMode2.HasData)
		{
			return HardChallengeDisplay.CreateState(StygianDisplayState.NotParticipated);
		}
		HardChallengeScheduleDto schedule = entry.Schedule;
		return new HardChallengeDisplay
		{
			State = StygianDisplayState.Content,
			ScheduleName = (schedule?.Name ?? string.Empty),
			PeriodText = FormatPeriod(schedule, context),
			Solo = stygianMode,
			Coop = stygianMode2,
			Blings = blings
		};
	}

	private static StygianMode MapMode(HardChallengeModeDto? mode)
	{
		if (mode == null)
		{
			return StygianMode.CreateEmpty();
		}
		if (!(mode.HasData ?? (mode.Best != null)))
		{
			return StygianMode.CreateEmpty();
		}
		HardChallengeBestDto best = mode.Best;
		int valueOrDefault = (best?.Difficulty).GetValueOrDefault();
		string iconName = SplitIconName(best?.Icon);
		string difficultyIconPath = CycleChallengeIcons.DifficultyMedal(valueOrDefault, iconName);
		List<StygianChallenge> challenges = MapChallenges(mode.Challenges);
		string extremeValueText = FindExtremeValue(challenges);
		return new StygianMode(HasData: true, StygianDifficulty.GetDisplayName(valueOrDefault), difficultyIconPath, FormatSeconds((best?.Second).GetValueOrDefault()), extremeValueText, challenges);
	}

	private static List<StygianChallenge> MapChallenges(List<HardChallengeChallengeDto>? challenges)
	{
		if (challenges == null || challenges.Count == 0)
		{
			return new List<StygianChallenge>();
		}
		List<StygianChallenge> list = new List<StygianChallenge>(challenges.Count);
		foreach (HardChallengeChallengeDto challenge in challenges)
		{
			if (challenge != null)
			{
				list.Add(new StygianChallenge(challenge.Name ?? string.Empty, challenge.Second.GetValueOrDefault(), FormatSeconds(challenge.Second.GetValueOrDefault()), MapTeam(challenge.Teams), MapBestAvatars(challenge.BestAvatars), MapMonster(challenge.Monster)));
			}
		}
		return list;
	}

	private static List<StygianAvatar> MapTeam(List<HardChallengeAvatarDto>? team)
	{
		if (team == null || team.Count == 0)
		{
			return new List<StygianAvatar>();
		}
		List<StygianAvatar> list = new List<StygianAvatar>(team.Count);
		foreach (HardChallengeAvatarDto item in team)
		{
			if (item != null)
			{
				list.Add(new StygianAvatar(item.AvatarId.GetValueOrDefault(), item.Image, item.Level.GetValueOrDefault(), item.Rarity.GetValueOrDefault(), item.Name, item.Rank.GetValueOrDefault()));
			}
		}
		return list;
	}

	private static List<StygianBestAvatar> MapBestAvatars(List<HardChallengeBestAvatarDto>? bestAvatars)
	{
		if (bestAvatars == null || bestAvatars.Count == 0)
		{
			return new List<StygianBestAvatar>();
		}
		List<StygianBestAvatar> list = new List<StygianBestAvatar>(bestAvatars.Count);
		foreach (HardChallengeBestAvatarDto bestAvatar in bestAvatars)
		{
			if (bestAvatar != null)
			{
				int valueOrDefault = bestAvatar.Type.GetValueOrDefault();
				list.Add(new StygianBestAvatar(bestAvatar.AvatarId.GetValueOrDefault(), bestAvatar.SideIcon, FormatDps(bestAvatar.Dps), BestAvatarTypeText(valueOrDefault), valueOrDefault));
			}
		}
		return list;
	}

	private static StygianMonster MapMonster(HardChallengeMonsterDto? monster)
	{
		if (monster == null)
		{
			return StygianMonster.Empty;
		}
		List<string> list = new List<string>();
		List<string> descriptions = monster.Descriptions;
		if (descriptions != null && descriptions.Count > 0)
		{
			foreach (string description in monster.Descriptions)
			{
				if (!string.IsNullOrWhiteSpace(description))
				{
					list.Add(description);
				}
			}
		}
		return new StygianMonster(monster.Name, monster.Icon, monster.Level.GetValueOrDefault(), list);
	}

	private static List<StygianBling> MapBlings(List<HardChallengeBlingAvatarDto>? blings)
	{
		if (blings == null || blings.Count == 0)
		{
			return new List<StygianBling>();
		}
		List<StygianBling> list = new List<StygianBling>(blings.Count);
		foreach (HardChallengeBlingAvatarDto bling in blings)
		{
			if (bling != null)
			{
				list.Add(new StygianBling(bling.AvatarId.GetValueOrDefault(), bling.Image, bling.Rarity.GetValueOrDefault(), bling.Name, bling.IsPlus == true));
			}
		}
		return list;
	}

	private static string? SplitIconName(string? iconName)
	{
		if (string.IsNullOrWhiteSpace(iconName))
		{
			return null;
		}
		string[] array = iconName.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
		if (array.Length != 0)
		{
			return array[^1];
		}
		return null;
	}

	private static string BestAvatarTypeText(int type)
	{
		return type switch
		{
			1 => "Stygian_BestType_1".GetLocalized(), 
			2 => "Stygian_BestType_2".GetLocalized(), 
			_ => "Stygian_BestType_Other".GetLocalized(), 
		};
	}

	private static string FormatSeconds(int seconds)
	{
		if (seconds <= 0)
		{
			return string.Empty;
		}
		return seconds.ToString(CultureInfo.InvariantCulture) + " " + "Stygian_Second".GetLocalized();
	}

	private static string FindExtremeValue(List<StygianChallenge> challenges)
	{
		long num = 0L;
		foreach (StygianChallenge challenge in challenges)
		{
			foreach (StygianBestAvatar bestAvatar in challenge.BestAvatars)
			{
				if (TryParseDps(bestAvatar.ValueText, out var value) && value > num)
				{
					num = value;
				}
			}
		}
		if (num <= 0)
		{
			return string.Empty;
		}
		return num.ToString("N0", CultureInfo.InvariantCulture);
	}

	private static string FormatDps(string? dps)
	{
		if (string.IsNullOrWhiteSpace(dps))
		{
			return string.Empty;
		}
		string text = dps.Trim();
		if (!TryParseDps(text, out var value) || value <= 0)
		{
			return text;
		}
		return value.ToString("N0", CultureInfo.InvariantCulture);
	}

	private static bool TryParseDps(string? text, out long value)
	{
		value = 0L;
		if (string.IsNullOrWhiteSpace(text))
		{
			return false;
		}
		return long.TryParse(text.Replace(",", string.Empty, StringComparison.Ordinal).Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out value);
	}

	private static string FormatPeriod(HardChallengeScheduleDto? schedule, CycleChallengeTimeContext context)
	{
		if (schedule == null)
		{
			return string.Empty;
		}
		string text = FormatUnixTime(schedule.StartTime, context) ?? FormatDateTime(schedule.StartDateTime, context);
		string text2 = FormatUnixTime(schedule.EndTime, context) ?? FormatDateTime(schedule.EndDateTime, context);
		if (text != null && text2 != null)
		{
			return text + " - " + text2;
		}
		return text ?? text2 ?? string.Empty;
	}

	private static string? FormatDateTime(HardChallengeDateTimeDto? dateTime, CycleChallengeTimeContext context)
	{
		if (dateTime == null)
		{
			return null;
		}
		int valueOrDefault = dateTime.Year.GetValueOrDefault();
		int valueOrDefault2 = dateTime.Month.GetValueOrDefault();
		int valueOrDefault3 = dateTime.Day.GetValueOrDefault();
		if (valueOrDefault <= 0 || valueOrDefault2 <= 0 || valueOrDefault3 <= 0)
		{
			return null;
		}
		return CycleChallengeTime.FormatWallClock(new DateTime(valueOrDefault, valueOrDefault2, valueOrDefault3, 0, 0, 0, DateTimeKind.Unspecified), "yyyy.MM.dd", context);
	}

	private static string? FormatUnixTime(string? raw, CycleChallengeTimeContext context)
	{
		if (string.IsNullOrWhiteSpace(raw) || !long.TryParse(raw.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var result) || result <= 0)
		{
			return null;
		}
		return CycleChallengeTime.FormatUnix(result, "yyyy.MM.dd", context);
	}
}
