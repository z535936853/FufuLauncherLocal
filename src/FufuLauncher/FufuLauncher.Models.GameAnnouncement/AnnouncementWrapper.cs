using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using FufuLauncher.Helpers.Serialization;

namespace FufuLauncher.Models.GameAnnouncement;

public class AnnouncementWrapper : IJsonOnDeserialized
{
	[JsonPropertyName("list")]
	public List<AnnouncementListWrapper> List { get; set; } = new List<AnnouncementListWrapper>();

	[JsonPropertyName("total")]
	public int Total { get; set; }

	[JsonPropertyName("type_list")]
	public List<AnnouncementType> TypeList { get; set; } = new List<AnnouncementType>();

	[JsonPropertyName("alert")]
	public bool Alert { get; set; }

	[JsonPropertyName("alert_id")]
	public int AlertId { get; set; }

	[JsonPropertyName("timezone")]
	public int TimeZone { get; set; }

	[JsonPropertyName("t")]
	public string TimeStamp { get; set; } = string.Empty;

	public void OnDeserialized()
	{
		if (List == null)
		{
			return;
		}
		TimeSpan offset = TimeSpan.FromHours(TimeZone);
		foreach (AnnouncementListWrapper item in List)
		{
			if (item.List == null)
			{
				continue;
			}
			foreach (GameAnnouncement item2 in item.List)
			{
				item2.StartTime = item2.StartTime.AdjustOffsetOnly(offset);
				item2.EndTime = item2.EndTime.AdjustOffsetOnly(offset);
			}
		}
	}
}
