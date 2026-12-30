using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using FufuLauncher.Helpers;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;
using Windows.UI;

namespace FufuLauncher.Models;

public sealed class ServiceMonitorEvent
{
	private static readonly Regex DurationPattern = new Regex("(\\d+)\\s+(day|hour|minute|second)s?", RegexOptions.IgnoreCase | RegexOptions.Compiled);

	private static readonly SolidColorBrush OperationalBrush = new SolidColorBrush(Color.FromArgb(byte.MaxValue, 46, 160, 67));

	private static readonly SolidColorBrush OutageBrush = new SolidColorBrush(Color.FromArgb(byte.MaxValue, 218, 54, 51));

	private static readonly SolidColorBrush UnknownBrush = new SolidColorBrush(Color.FromArgb(byte.MaxValue, 139, 148, 158));

	public string Class { get; init; } = string.Empty;

	public string Label { get; init; } = string.Empty;

	public DateTimeOffset? OccurredAt { get; init; }

	public string DateText { get; init; } = string.Empty;

	public string Duration { get; init; } = string.Empty;

	public string? ReasonCode { get; init; }

	public string? ReasonShort { get; init; }

	public string? ReasonFull { get; init; }

	public bool IsDown
	{
		get
		{
			if (!string.Equals(Label, "down", StringComparison.OrdinalIgnoreCase))
			{
				return string.Equals(Class, "danger", StringComparison.OrdinalIgnoreCase);
			}
			return true;
		}
	}

	public bool IsUp
	{
		get
		{
			if (!string.Equals(Label, "up", StringComparison.OrdinalIgnoreCase))
			{
				return string.Equals(Class, "success", StringComparison.OrdinalIgnoreCase);
			}
			return true;
		}
	}

	public string StatusText
	{
		get
		{
			if (!IsDown)
			{
				if (!IsUp)
				{
					return "ServiceStatus_Unknown".GetLocalized();
				}
				return "ServiceStatus_Operational".GetLocalized();
			}
			return "ServiceStatus_Outage".GetLocalized();
		}
	}

	public Brush StatusBrush
	{
		get
		{
			if (!IsDown)
			{
				if (!IsUp)
				{
					return UnknownBrush;
				}
				return OperationalBrush;
			}
			return OutageBrush;
		}
	}

	public string TimeText
	{
		get
		{
			DateTimeOffset? occurredAt = OccurredAt;
			if (!occurredAt.HasValue)
			{
				return DateText;
			}
			return occurredAt.GetValueOrDefault().ToLocalTime().ToString("MM-dd HH:mm");
		}
	}

	public string DurationText
	{
		get
		{
			if (!IsDown)
			{
				return string.Empty;
			}
			return FormatDuration(Duration);
		}
	}

	public string DetailText
	{
		get
		{
			if (!IsDown)
			{
				return string.Empty;
			}
			List<string> list = new List<string>();
			if (!string.IsNullOrWhiteSpace(ReasonShort))
			{
				list.Add(string.IsNullOrWhiteSpace(ReasonCode) ? ReasonShort : (ReasonShort + " (" + ReasonCode + ")"));
			}
			if (!string.IsNullOrWhiteSpace(DurationText))
			{
				list.Add(DurationText);
			}
			return string.Join(" · ", list);
		}
	}

	public Visibility DetailVisibility
	{
		get
		{
			if (!string.IsNullOrWhiteSpace(DetailText))
			{
				return Visibility.Visible;
			}
			return Visibility.Collapsed;
		}
	}

	private static string FormatDuration(string duration)
	{
		if (string.IsNullOrWhiteSpace(duration))
		{
			return string.Empty;
		}
		TimeSpan timeSpan = TimeSpan.Zero;
		foreach (Match item in DurationPattern.Matches(duration))
		{
			if (int.TryParse(item.Groups[1].Value, out var result))
			{
				string text = item.Groups[2].Value.ToLowerInvariant();
				TimeSpan timeSpan2 = timeSpan;
				timeSpan = timeSpan2 + text switch
				{
					"day" => TimeSpan.FromDays(result), 
					"hour" => TimeSpan.FromHours(result), 
					"minute" => TimeSpan.FromMinutes(result), 
					_ => TimeSpan.FromSeconds(result), 
				};
			}
		}
		if (timeSpan <= TimeSpan.Zero)
		{
			return string.Empty;
		}
		if (timeSpan.Days > 0)
		{
			return string.Format("ServiceDetail_DurationDays".GetLocalized(), timeSpan.Days, timeSpan.Hours);
		}
		if (timeSpan.Hours > 0)
		{
			if (timeSpan.Minutes <= 0)
			{
				return string.Format("ServiceDetail_DurationHours".GetLocalized(), timeSpan.Hours);
			}
			return string.Format("ServiceDetail_DurationHoursMinutes".GetLocalized(), timeSpan.Hours, timeSpan.Minutes);
		}
		if (timeSpan.Minutes <= 0)
		{
			return string.Format("ServiceDetail_DurationSeconds".GetLocalized(), timeSpan.Seconds);
		}
		return string.Format("ServiceDetail_DurationMinutes".GetLocalized(), timeSpan.Minutes);
	}
}
