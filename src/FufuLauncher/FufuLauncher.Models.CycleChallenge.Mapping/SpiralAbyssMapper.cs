using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.Json;
using FufuLauncher.Models.CycleChallenge.Dto;

namespace FufuLauncher.Models.CycleChallenge.Mapping;

public static class SpiralAbyssMapper
{
	public static SpiralAbyssDisplay Map(SpiralAbyssDto? dto, CycleChallengeTimeContext? timeContext = null)
	{
		CycleChallengeTimeContext cycleChallengeTimeContext = timeContext ?? CycleChallengeTimeContext.Default;
		if (dto == null)
		{
			return SpiralAbyssDisplay.Empty(null, null, cycleChallengeTimeContext);
		}
		List<SpiralAbyssFloor> list = new List<SpiralAbyssFloor>();
		foreach (SpiralAbyssFloorDto item3 in dto.Floors ?? new List<SpiralAbyssFloorDto>())
		{
			if (item3 != null)
			{
				list.Add(MapFloor(item3, cycleChallengeTimeContext));
			}
		}
		list.Sort((SpiralAbyssFloor left, SpiralAbyssFloor right) => left.Index.CompareTo(right.Index));
		int totalStar = Math.Max(dto.TotalStar, 0);
		(int Value, string Text) tuple = ResolveMaxFloor(dto.MaxFloor, list);
		int item = tuple.Value;
		string item2 = tuple.Text;
		long strongestHitValue = 0L;
		foreach (SpiralAbyssRankDto item4 in dto.DamageRank ?? new List<SpiralAbyssRankDto>())
		{
			if (item4 != null)
			{
				strongestHitValue = Math.Max(item4.Value, 0L);
				break;
			}
		}
		return new SpiralAbyssDisplay(dto.Uid?.Trim() ?? string.Empty, dto.ScheduleId?.Trim() ?? string.Empty, ParseTime(dto.StartTime), ParseTime(dto.EndTime), totalStar, 36, item, item2, Math.Max(dto.TotalBattleTimes, 0), Math.Max(dto.TotalWinTimes, 0), strongestHitValue, dto.IsUnlock, dto.IsJustSkippedFloor, string.IsNullOrWhiteSpace(dto.SkippedFloor) ? null : dto.SkippedFloor.Trim(), list, MapRank(SpiralAbyssRankKind.Reveal, dto.RevealRank), MapRank(SpiralAbyssRankKind.Defeat, dto.DefeatRank), MapRank(SpiralAbyssRankKind.Damage, dto.DamageRank), MapRank(SpiralAbyssRankKind.TakeDamage, dto.TakeDamageRank), MapRank(SpiralAbyssRankKind.NormalSkill, dto.NormalSkillRank), MapRank(SpiralAbyssRankKind.EnergySkill, dto.EnergySkillRank), cycleChallengeTimeContext);
	}

	private static SpiralAbyssFloor MapFloor(SpiralAbyssFloorDto dto, CycleChallengeTimeContext context)
	{
		List<SpiralAbyssLevel> list = new List<SpiralAbyssLevel>();
		foreach (SpiralAbyssLevelDto item in dto.Levels ?? new List<SpiralAbyssLevelDto>())
		{
			if (item != null)
			{
				list.Add(MapLevel(item, context));
			}
		}
		list.Sort((SpiralAbyssLevel left, SpiralAbyssLevel right) => left.Index.CompareTo(right.Index));
		List<string> leyLineDisorder = NormalizeTextList(dto.LeyLineDisorder);
		List<string> leyLineDisorderUpper = NormalizeTextList(dto.LeyLineDisorderUpper);
		List<string> leyLineDisorderLower = NormalizeTextList(dto.LeyLineDisorderLower);
		return new SpiralAbyssFloor(dto.Index, dto.IsUnlock, Math.Max(dto.Star, 0), Math.Max(dto.MaxStar, 0), leyLineDisorder, leyLineDisorderUpper, leyLineDisorderLower, list);
	}

	private static SpiralAbyssLevel MapLevel(SpiralAbyssLevelDto dto, CycleChallengeTimeContext context)
	{
		List<SpiralAbyssBattle> list = new List<SpiralAbyssBattle>();
		foreach (SpiralAbyssBattleDto item in dto.Battles ?? new List<SpiralAbyssBattleDto>())
		{
			if (item != null)
			{
				list.Add(MapBattle(item, context));
			}
		}
		list.Sort((SpiralAbyssBattle left, SpiralAbyssBattle right) => left.Index.CompareTo(right.Index));
		return new SpiralAbyssLevel(dto.Index, Math.Max(dto.Star, 0), Math.Max(dto.MaxStar, 0), list);
	}

	private static SpiralAbyssBattle MapBattle(SpiralAbyssBattleDto dto, CycleChallengeTimeContext context)
	{
		List<SpiralAbyssAvatar> list = new List<SpiralAbyssAvatar>();
		foreach (SpiralAbyssAvatarDto item in dto.Avatars ?? new List<SpiralAbyssAvatarDto>())
		{
			if (item != null)
			{
				list.Add(new SpiralAbyssAvatar(item.Id, NormalizeIconUrl(item.Icon), Math.Max(item.Level, 0), Math.Max(item.Rarity, 0)));
			}
		}
		return new SpiralAbyssBattle(dto.Index, ParseDateTimeElement(dto.SettleDateTime, context), ParseTime(dto.Timestamp), list, context);
	}

	private static SpiralAbyssRankSection MapRank(SpiralAbyssRankKind kind, List<SpiralAbyssRankDto>? rankDtos)
	{
		List<SpiralAbyssRankRow> list = new List<SpiralAbyssRankRow>();
		foreach (SpiralAbyssRankDto item in rankDtos ?? new List<SpiralAbyssRankDto>())
		{
			if (item != null)
			{
				list.Add(new SpiralAbyssRankRow(item.AvatarId, NormalizeIconUrl(item.AvatarIcon), Math.Max(item.Rarity, 0), item.Value));
			}
		}
		return new SpiralAbyssRankSection(kind, list);
	}

	private static (int Value, string Text) ResolveMaxFloor(string? raw, IReadOnlyList<SpiralAbyssFloor> floors)
	{
		if (!string.IsNullOrWhiteSpace(raw))
		{
			string text = raw.Trim();
			if (int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
			{
				int num = Math.Max(result, 0);
				return (Value: num, Text: (num > 0) ? num.ToString(CultureInfo.InvariantCulture) : string.Empty);
			}
			if (int.TryParse(text.Split('-', '－')[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out var result2))
			{
				return (Value: Math.Max(result2, 0), Text: text);
			}
			return (Value: 0, Text: text);
		}
		int num2 = 0;
		foreach (SpiralAbyssFloor floor in floors)
		{
			if (floor.Index > num2)
			{
				num2 = floor.Index;
			}
		}
		return (Value: num2, Text: (num2 > 0) ? num2.ToString(CultureInfo.InvariantCulture) : string.Empty);
	}

	private static DateTimeOffset? ParseTime(string? raw)
	{
		if (string.IsNullOrWhiteSpace(raw))
		{
			return null;
		}
		string text = raw.Trim();
		if (long.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
		{
			if (result <= 0)
			{
				return null;
			}
			return (result > 100000000000L) ? DateTimeOffset.FromUnixTimeMilliseconds(result) : DateTimeOffset.FromUnixTimeSeconds(result);
		}
		if (double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var result2) && result2 > 0.0)
		{
			return (result2 > 100000000000.0) ? DateTimeOffset.FromUnixTimeMilliseconds((long)result2) : DateTimeOffset.FromUnixTimeSeconds((long)result2);
		}
		if (DateTimeOffset.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var result3))
		{
			return result3;
		}
		if (DateTime.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var result4))
		{
			return new DateTimeOffset(result4, TimeSpan.Zero);
		}
		return null;
	}

	private static DateTime? ParseDateTimeElement(JsonElement? element, CycleChallengeTimeContext context)
	{
		if (element.HasValue)
		{
			JsonElement valueOrDefault = element.GetValueOrDefault();
			switch (valueOrDefault.ValueKind)
			{
			case JsonValueKind.Object:
			{
				int? num = ReadInt(valueOrDefault, "year");
				int? num2 = ReadInt(valueOrDefault, "month");
				int? num3 = ReadInt(valueOrDefault, "day");
				if (!num.HasValue || num.GetValueOrDefault() <= 0 || !num2.HasValue || num2.GetValueOrDefault() <= 0 || !num3.HasValue || num3.GetValueOrDefault() <= 0)
				{
					return null;
				}
				int valueOrDefault2 = ReadInt(valueOrDefault, "hour").GetValueOrDefault();
				int valueOrDefault3 = ReadInt(valueOrDefault, "minute").GetValueOrDefault();
				int valueOrDefault4 = ReadInt(valueOrDefault, "second").GetValueOrDefault();
				try
				{
					return new DateTime(num.Value, num2.Value, num3.Value, Math.Clamp(valueOrDefault2, 0, 23), Math.Clamp(valueOrDefault3, 0, 59), Math.Clamp(valueOrDefault4, 0, 59), DateTimeKind.Unspecified);
				}
				catch (ArgumentOutOfRangeException)
				{
					return null;
				}
			}
			case JsonValueKind.String:
			{
				string text = valueOrDefault.GetString();
				if (!string.IsNullOrWhiteSpace(text))
				{
					if (DateTime.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var result) && result.Kind == DateTimeKind.Unspecified)
					{
						return result;
					}
					if (DateTimeOffset.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var result2))
					{
						return result2.ToOffset(context.SourceOffset).DateTime;
					}
				}
				break;
			}
			case JsonValueKind.Number:
			{
				if (valueOrDefault.TryGetInt64(out var value) && value > 0)
				{
					return DateTimeOffset.FromUnixTimeSeconds(value).ToOffset(context.SourceOffset).DateTime;
				}
				break;
			}
			}
			return null;
		}
		return null;
	}

	private static int? ReadInt(JsonElement element, string propertyName)
	{
		if (!element.TryGetProperty(propertyName, out var value))
		{
			string propertyName2 = char.ToUpperInvariant(propertyName[0]) + propertyName.Substring(1);
			if (!element.TryGetProperty(propertyName2, out value))
			{
				return null;
			}
		}
		switch (value.ValueKind)
		{
		case JsonValueKind.Number:
		{
			if (value.TryGetInt32(out var value2))
			{
				return value2;
			}
			break;
		}
		case JsonValueKind.String:
		{
			if (int.TryParse(value.GetString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
			{
				return result;
			}
			break;
		}
		}
		return null;
	}

	private static List<string> NormalizeTextList(List<string>? texts)
	{
		List<string> list = new List<string>();
		foreach (string item in texts ?? new List<string>())
		{
			if (!string.IsNullOrWhiteSpace(item))
			{
				list.Add(item.Trim());
			}
		}
		return list;
	}

	private static string? NormalizeIconUrl(string? raw)
	{
		if (string.IsNullOrWhiteSpace(raw))
		{
			return null;
		}
		string text = raw.Trim();
		if (text.StartsWith("//", StringComparison.Ordinal))
		{
			return "https:" + text;
		}
		return text;
	}
}
