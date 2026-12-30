using System;
using System.Globalization;

namespace FufuLauncher.Models.CycleChallenge;

public static class CycleChallengeTime
{
	public static readonly TimeSpan Utc8 = TimeSpan.FromHours(8.0);

	public static TimeSpan GetDisplayOffset(string? region)
	{
		return GetServerOffset(region);
	}

	public static TimeSpan GetServerOffset(string? region)
	{
		return region?.ToLowerInvariant() switch
		{
			"os_usa" => TimeSpan.FromHours(-5.0), 
			"os_euro" => TimeSpan.FromHours(1.0), 
			"os_asia" => Utc8, 
			"os_cht" => Utc8, 
			_ => Utc8, 
		};
	}

	public static CycleChallengeTimeContext CreateContext(string? region)
	{
		return new CycleChallengeTimeContext(GetServerOffset(region), GetDisplayOffset(region));
	}

	public static DateTimeOffset ToDisplay(DateTimeOffset value, CycleChallengeTimeContext context)
	{
		return value.ToOffset(context.DisplayOffset);
	}

	public static string FormatStoredString(string? raw, string format, TimeSpan displayOffset)
	{
		if (string.IsNullOrWhiteSpace(raw))
		{
			return string.Empty;
		}
		string text = raw.Trim();
		if (HasExplicitOffset(text))
		{
			if (!DateTimeOffset.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var result))
			{
				return text;
			}
			return result.ToOffset(displayOffset).ToString(format, CultureInfo.InvariantCulture);
		}
		if (!DateTime.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.None, out var result2))
		{
			return text;
		}
		return result2.ToString(format, CultureInfo.InvariantCulture);
	}

	public static string ToUtcStorageString(DateTimeOffset value)
	{
		return value.ToUniversalTime().ToString("yyyy-MM-dd HH:mm:ss'+00:00'", CultureInfo.InvariantCulture);
	}

	private static bool HasExplicitOffset(string text)
	{
		if (text.EndsWith('Z') || text.EndsWith('z'))
		{
			return true;
		}
		int num = text.IndexOfAny(new char[2] { ' ', 'T' });
		if (num < 0)
		{
			return false;
		}
		return text.AsSpan(num + 1).IndexOfAny('+', '-') >= 0;
	}

	public static string Format(DateTimeOffset value, string format, CycleChallengeTimeContext context)
	{
		return ToDisplay(value, context).ToString(format, CultureInfo.InvariantCulture);
	}

	public static string FormatUnix(long unixSeconds, string format, CycleChallengeTimeContext context)
	{
		return Format(DateTimeOffset.FromUnixTimeSeconds(unixSeconds), format, context);
	}

	public static string FormatWallClock(DateTime value, string format, CycleChallengeTimeContext context)
	{
		return new DateTimeOffset(DateTime.SpecifyKind(value, DateTimeKind.Unspecified), context.SourceOffset).ToOffset(context.DisplayOffset).ToString(format, CultureInfo.InvariantCulture);
	}

	public static DateTimeOffset WallClockToDisplay(DateTime value, CycleChallengeTimeContext context)
	{
		return new DateTimeOffset(DateTime.SpecifyKind(value, DateTimeKind.Unspecified), context.SourceOffset).ToOffset(context.DisplayOffset);
	}
}
