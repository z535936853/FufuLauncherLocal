using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace FufuLauncher.Models.Genshin;

public class MonthData
{
	[JsonPropertyName("current_primogems")]
	public int CurrentPrimogems { get; set; }

	[JsonPropertyName("current_mora")]
	public int CurrentMora { get; set; }

	[JsonPropertyName("last_primogems")]
	public int LastPrimogems { get; set; }

	[JsonPropertyName("last_mora")]
	public int LastMora { get; set; }

	[JsonPropertyName("current_primogems_level")]
	public int CurrentPrimogemsLevel { get; set; }

	[JsonPropertyName("primogems_rate")]
	public int PrimogemsRate { get; set; }

	[JsonPropertyName("mora_rate")]
	public int MoraRate { get; set; }

	[JsonPropertyName("group_by")]
	public List<IncomeSource> GroupBy { get; set; } = new List<IncomeSource>();
}
