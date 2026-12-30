using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace MihoyoBBS;

public class CheckinCalendarData
{
	[JsonPropertyName("month")]
	public int Month { get; set; }

	[JsonPropertyName("awards")]
	public List<CalendarRewardItem> Awards { get; set; }
}
