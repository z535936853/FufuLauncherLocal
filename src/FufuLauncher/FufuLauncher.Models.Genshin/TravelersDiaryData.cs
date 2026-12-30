using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace FufuLauncher.Models.Genshin;

public class TravelersDiaryData
{
	[JsonPropertyName("uid")]
	public long Uid { get; set; }

	[JsonPropertyName("region")]
	public string Region { get; set; } = "";

	[JsonPropertyName("account_id")]
	public int AccountId { get; set; }

	[JsonPropertyName("nickname")]
	public string Nickname { get; set; } = "";

	[JsonPropertyName("date")]
	public string Date { get; set; } = "";

	[JsonPropertyName("month")]
	public int Month { get; set; }

	[JsonPropertyName("optional_month")]
	public List<int> OptionalMonth { get; set; } = new List<int>();

	[JsonPropertyName("day_data")]
	public DayData DayData { get; set; } = new DayData();

	[JsonPropertyName("month_data")]
	public MonthData MonthData { get; set; } = new MonthData();
}
