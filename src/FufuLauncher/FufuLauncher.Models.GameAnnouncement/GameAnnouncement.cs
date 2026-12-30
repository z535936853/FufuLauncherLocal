using System;
using System.Text.Json.Serialization;
using FufuLauncher.Helpers;
using FufuLauncher.Helpers.Serialization;

namespace FufuLauncher.Models.GameAnnouncement;

public class GameAnnouncement : AnnouncementContent
{
	public bool ShouldShowTimeDescription => Type == 1;

	public string TimeDescription
	{
		get
		{
			if (StartTime <= DateTimeOffset.UnixEpoch)
			{
				return string.Empty;
			}
			DateTimeOffset utcNow = DateTimeOffset.UtcNow;
			if (StartTime > utcNow)
			{
				TimeSpan timeSpan = StartTime - utcNow;
				if (!(timeSpan.TotalDays <= 1.0))
				{
					return string.Format("GameAnnouncement_TimeDaysBegin".GetLocalized(), (int)timeSpan.TotalDays);
				}
				return string.Format("GameAnnouncement_TimeHoursBegin".GetLocalized(), (int)timeSpan.TotalHours);
			}
			TimeSpan timeSpan2 = EndTime - utcNow;
			if (!(timeSpan2.TotalDays <= 1.0))
			{
				return string.Format("GameAnnouncement_TimeDaysEnd".GetLocalized(), (int)timeSpan2.TotalDays);
			}
			return string.Format("GameAnnouncement_TimeHoursEnd".GetLocalized(), (int)timeSpan2.TotalHours);
		}
	}

	public bool ShouldShowTimePercent
	{
		get
		{
			if (ShouldShowTimeDescription)
			{
				double timePercent = TimePercent;
				if (timePercent > 0.0)
				{
					return timePercent < 1.0;
				}
				return false;
			}
			return false;
		}
	}

	public double TimePercent
	{
		get
		{
			TimeSpan timeSpan = EndTime - StartTime;
			if (timeSpan <= TimeSpan.Zero)
			{
				return 0.0;
			}
			return (DateTimeOffset.UtcNow - StartTime) / timeSpan;
		}
	}

	public string TimeFormatted
	{
		get
		{
			if (StartTime <= DateTimeOffset.UnixEpoch)
			{
				return string.Empty;
			}
			return $"{StartTime.ToLocalTime():yyyy.MM.dd HH:mm} - {EndTime.ToLocalTime():yyyy.MM.dd HH:mm}";
		}
	}

	[JsonPropertyName("type_label")]
	public string TypeLabel { get; set; } = string.Empty;

	[JsonPropertyName("tag_label")]
	public string TagLabel { get; set; } = string.Empty;

	[JsonPropertyName("tag_icon")]
	public string TagIcon { get; set; } = string.Empty;

	[JsonPropertyName("login_alert")]
	public int LoginAlert { get; set; }

	[JsonPropertyName("start_time")]
	[JsonConverter(typeof(SimpleDateTimeOffsetConverter))]
	public DateTimeOffset StartTime { get; set; }

	[JsonPropertyName("end_time")]
	[JsonConverter(typeof(SimpleDateTimeOffsetConverter))]
	public DateTimeOffset EndTime { get; set; }

	[JsonPropertyName("type")]
	public int Type { get; set; }

	[JsonPropertyName("remind")]
	public int Remind { get; set; }

	[JsonPropertyName("alert")]
	public int Alert { get; set; }

	[JsonPropertyName("tag_start_time")]
	public string TagStartTime { get; set; } = string.Empty;

	[JsonPropertyName("tag_end_time")]
	public string TagEndTime { get; set; } = string.Empty;

	[JsonPropertyName("remind_ver")]
	public int RemindVersion { get; set; }

	[JsonPropertyName("has_content")]
	public bool HasContent { get; set; }
}
