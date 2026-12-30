using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace FufuLauncher.Models;

public class OsCheckinCalendarData
{
	[JsonPropertyName("month")]
	public int Month { get; set; }

	[JsonPropertyName("awards")]
	public List<OsRewardItem> Awards { get; set; }
}
