using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace FufuLauncher.Models.DataCenter;

public sealed class AbyssStatsResponse
{
	[JsonPropertyName("code")]
	public int? Code { get; set; }

	[JsonPropertyName("title")]
	public string? Title { get; set; }

	[JsonPropertyName("version")]
	public string? Version { get; set; }

	[JsonPropertyName("now_version")]
	public string? NowVersionLabel { get; set; }

	[JsonPropertyName("old_version")]
	public string? OldVersionLabel { get; set; }

	[JsonPropertyName("last_update")]
	public string? LastUpdate { get; set; }

	[JsonPropertyName("update")]
	public string? UpdateInfo { get; set; }

	[JsonPropertyName("top_own")]
	public double? SampleCount { get; set; }

	[JsonPropertyName("tips")]
	public string? Tips { get; set; }

	[JsonPropertyName("tips2")]
	public string? Tips2 { get; set; }

	[JsonPropertyName("star36_rate")]
	public string? FullStarRate { get; set; }

	[JsonPropertyName("star36_once_rate")]
	public string? FullStarOnceRate { get; set; }

	[JsonPropertyName("restart_times_avg")]
	public double? RestartTimesAvg { get; set; }

	[JsonPropertyName("nandu")]
	public double? Difficulty { get; set; }

	[JsonPropertyName("select_list")]
	public List<AbyssOption>? SelectList { get; set; }

	[JsonPropertyName("history_list")]
	public List<AbyssOption>? HistoryList { get; set; }

	[JsonPropertyName("has_list")]
	public List<AbyssCharacterEntry>? HasList { get; set; }

	[JsonPropertyName("restart_info")]
	public List<AbyssRestartEntry>? RestartInfo { get; set; }

	[JsonPropertyName("result")]
	public JsonElement? ResultRaw { get; set; }
}
