using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace FufuLauncher.Models.DataCenter;

public sealed class RerunEntry
{
	[JsonPropertyName("role")]
	public string? Name { get; set; }

	[JsonPropertyName("avatar")]
	public string? Avatar { get; set; }

	[JsonPropertyName("star")]
	public int? Star { get; set; }

	[JsonPropertyName("days")]
	public double? Days { get; set; }

	[JsonPropertyName("intro")]
	public string? Intro { get; set; }

	[JsonPropertyName("avg_days")]
	public double? AvgDays { get; set; }

	[JsonPropertyName("up_times")]
	public int? UpTimes { get; set; }

	[JsonPropertyName("history")]
	public List<string>? History { get; set; }

	[JsonPropertyName("tags")]
	public string? Tags { get; set; }

	[JsonPropertyName("max_gap_days")]
	public double? MaxGapDays { get; set; }

	[JsonPropertyName("max_gap_pool")]
	public string? MaxGapPool { get; set; }

	[JsonPropertyName("min_gap_days")]
	public double? MinGapDays { get; set; }

	[JsonPropertyName("min_gap_pool")]
	public string? MinGapPool { get; set; }

	[JsonPropertyName("width_rate")]
	public double? WidthRate { get; set; }
}
