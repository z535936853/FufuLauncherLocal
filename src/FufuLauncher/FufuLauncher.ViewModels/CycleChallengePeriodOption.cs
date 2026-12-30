using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.Json;
using FufuLauncher.Helpers;
using FufuLauncher.Models.CycleChallenge;

namespace FufuLauncher.ViewModels;

public sealed class CycleChallengePeriodOption
{
	private enum PeriodTimeState
	{
		Unknown,
		Upcoming,
		Active,
		Settled
	}

	public ChallengePeriod Period { get; }

	public string ScheduleId { get; }

	public string ScheduleText { get; }

	public string TitleText { get; }

	public string SubtitleText { get; }

	public bool HasSubtitle { get; }

	public string RangeText { get; }

	public string StatusText { get; }

	public string MetricText { get; }

	public bool HasMetric { get; }

	public bool HasStatus { get; }

	public bool IsActive { get; }

	public bool ShowInactiveStatus { get; }

	public CycleChallengePeriodOption(ChallengePeriod period, TimeSpan displayOffset)
	{
		Period = period;
		ScheduleId = period.ScheduleId;
		ScheduleText = "CycleChallenge_PeriodLabel".GetLocalized() + " " + period.ScheduleId;
		RangeText = BuildRange(period, displayOffset);
		string text = ReadSummaryString(period.Summary, "name").Trim();
		TitleText = ((text.Length == 0) ? ScheduleText : text);
		SubtitleText = ((text.Length == 0) ? RangeText : string.Join(" · ", new string[2] { ScheduleText, RangeText }.Where((string text2) => text2.Length > 0)));
		HasSubtitle = SubtitleText.Length > 0;
		PeriodTimeState timeState = GetTimeState(period);
		IsActive = timeState == PeriodTimeState.Active;
		StatusText = timeState switch
		{
			PeriodTimeState.Active => "CycleChallenge_PeriodCurrent".GetLocalized(), 
			PeriodTimeState.Upcoming => "CycleChallenge_Upcoming".GetLocalized(), 
			PeriodTimeState.Settled => "CycleChallenge_Settled".GetLocalized(), 
			_ => string.Empty, 
		};
		HasStatus = StatusText.Length > 0;
		ShowInactiveStatus = HasStatus && !IsActive;
		MetricText = BuildMetric(period);
		HasMetric = MetricText.Length > 0;
	}

	private static PeriodTimeState GetTimeState(ChallengePeriod period)
	{
		DateTimeOffset? dateTimeOffset = ParseStoredTime(period.StartUtc);
		DateTimeOffset? dateTimeOffset2 = ParseStoredTime(period.EndUtc);
		if (!dateTimeOffset.HasValue && !dateTimeOffset2.HasValue)
		{
			return PeriodTimeState.Unknown;
		}
		DateTimeOffset utcNow = DateTimeOffset.UtcNow;
		if (dateTimeOffset.HasValue)
		{
			DateTimeOffset valueOrDefault = dateTimeOffset.GetValueOrDefault();
			if (utcNow < valueOrDefault)
			{
				return PeriodTimeState.Upcoming;
			}
		}
		if (dateTimeOffset2.HasValue)
		{
			DateTimeOffset valueOrDefault2 = dateTimeOffset2.GetValueOrDefault();
			if (utcNow > valueOrDefault2)
			{
				return PeriodTimeState.Settled;
			}
		}
		return PeriodTimeState.Active;
	}

	private static DateTimeOffset? ParseStoredTime(string? raw)
	{
		if (string.IsNullOrWhiteSpace(raw))
		{
			return null;
		}
		if (!DateTimeOffset.TryParse(raw, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var result))
		{
			return null;
		}
		return result;
	}

	private static string BuildRange(ChallengePeriod period, TimeSpan displayOffset)
	{
		string text = CycleChallengeTime.FormatStoredString(period.StartUtc, "yyyy-MM-dd HH:mm", displayOffset);
		string text2 = CycleChallengeTime.FormatStoredString(period.EndUtc, "yyyy-MM-dd HH:mm", displayOffset);
		if (text.Length == 0)
		{
			return text2;
		}
		if (text2.Length != 0)
		{
			return text + " ~ " + text2;
		}
		return text;
	}

	private static string BuildMetric(ChallengePeriod period)
	{
		if (string.IsNullOrWhiteSpace(period.Summary))
		{
			return string.Empty;
		}
		try
		{
			using JsonDocument jsonDocument = JsonDocument.Parse(period.Summary);
			JsonElement rootElement = jsonDocument.RootElement;
			if (rootElement.ValueKind != JsonValueKind.Object)
			{
				return string.Empty;
			}
			if (!ReadBool(rootElement, "is_unlock", fallback: true))
			{
				return "CycleChallenge_NotUnlocked".GetLocalized();
			}
			if (!ReadBool(rootElement, "has_data", fallback: false))
			{
				return "CycleChallenge_NotParticipated".GetLocalized();
			}
			List<string> list = new List<string>();
			switch (period.Mode)
			{
			case ChallengeMode.SpiralAbyss:
			{
				int num5 = ReadInt(rootElement, "total_star");
				string text = ReadString(rootElement, "max_floor");
				if (num5 > 0)
				{
					list.Add($"★ {num5}");
				}
				if (text.Length > 0)
				{
					list.Add(text);
				}
				break;
			}
			case ChallengeMode.Theater:
			{
				int num3 = ReadInt(rootElement, "difficulty_id");
				int num4 = ReadInt(rootElement, "medal_num");
				if (num3 > 0)
				{
					list.Add("Theater_Difficulty".GetLocalized() + " " + TheaterDifficulty.GetDisplayName(num3));
				}
				if (num4 > 0)
				{
					list.Add($"{"Theater_Medals".GetLocalized()} {num4}");
				}
				break;
			}
			case ChallengeMode.Stygian:
			{
				int num = ReadInt(rootElement, "difficulty");
				int num2 = ReadInt(rootElement, "second");
				if (num > 0)
				{
					list.Add("Stygian_Difficulty".GetLocalized() + " " + StygianDifficulty.GetDisplayName(num));
				}
				if (num2 > 0)
				{
					list.Add(FormatDuration(num2));
				}
				break;
			}
			}
			return string.Join(" · ", list);
		}
		catch (JsonException)
		{
			return string.Empty;
		}
	}

	private static string FormatDuration(int seconds)
	{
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

	private static string ReadSummaryString(string? summary, string property)
	{
		if (string.IsNullOrWhiteSpace(summary))
		{
			return string.Empty;
		}
		try
		{
			using JsonDocument jsonDocument = JsonDocument.Parse(summary);
			JsonElement rootElement = jsonDocument.RootElement;
			return (rootElement.ValueKind == JsonValueKind.Object) ? ReadString(rootElement, property) : string.Empty;
		}
		catch (JsonException)
		{
			return string.Empty;
		}
	}

	private static string ReadString(JsonElement element, string property)
	{
		if (element.ValueKind != JsonValueKind.Object || !element.TryGetProperty(property, out var value) || value.ValueKind != JsonValueKind.String)
		{
			return string.Empty;
		}
		return value.GetString() ?? string.Empty;
	}

	private static int ReadInt(JsonElement element, string property)
	{
		if (element.ValueKind != JsonValueKind.Object || !element.TryGetProperty(property, out var value))
		{
			return 0;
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
			if (int.TryParse(value.GetString(), out var result))
			{
				return result;
			}
			break;
		}
		}
		return 0;
	}

	private static bool ReadBool(JsonElement element, string property, bool fallback)
	{
		if (element.ValueKind != JsonValueKind.Object || !element.TryGetProperty(property, out var value))
		{
			return fallback;
		}
		switch (value.ValueKind)
		{
		case JsonValueKind.True:
			return true;
		case JsonValueKind.False:
			return false;
		case JsonValueKind.String:
		{
			if (bool.TryParse(value.GetString(), out var result))
			{
				return result;
			}
			break;
		}
		}
		return fallback;
	}
}
