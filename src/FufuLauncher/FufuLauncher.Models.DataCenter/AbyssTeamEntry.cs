using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace FufuLauncher.Models.DataCenter;

public sealed class AbyssTeamEntry
{
	[JsonPropertyName("role")]
	public List<AbyssTeamMember>? Members { get; set; }

	[JsonPropertyName("use")]
	public double? UseCount { get; set; }

	[JsonPropertyName("use_rate")]
	public double? UseRate { get; set; }

	[JsonPropertyName("has")]
	public double? HasCount { get; set; }

	[JsonPropertyName("has_rate")]
	public double? HasRate { get; set; }

	[JsonPropertyName("attend_rate")]
	public double? AttendRate { get; set; }

	[JsonPropertyName("time")]
	public double? ClearTime { get; set; }

	[JsonPropertyName("up_use")]
	public double? FirstHalfRate { get; set; }

	[JsonPropertyName("mid_use")]
	public double? MidHalfRate { get; set; }

	[JsonPropertyName("down_use")]
	public double? SecondHalfRate { get; set; }

	[JsonPropertyName("up_use_num")]
	public double? FirstHalfCount { get; set; }

	[JsonPropertyName("mid_use_num")]
	public double? MidHalfCount { get; set; }

	[JsonPropertyName("down_use_num")]
	public double? SecondHalfCount { get; set; }
}
