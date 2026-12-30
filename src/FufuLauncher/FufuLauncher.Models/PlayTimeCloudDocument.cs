using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace FufuLauncher.Models;

public sealed class PlayTimeCloudDocument
{
	[JsonPropertyName("info")]
	public PlayTimeCloudInfo Info { get; set; } = new PlayTimeCloudInfo();

	[JsonPropertyName("segments")]
	public List<PlayTimeSegment> Segments { get; set; } = new List<PlayTimeSegment>();

	[JsonPropertyName("daily_seconds")]
	public Dictionary<string, long> DailySeconds { get; set; } = new Dictionary<string, long>(StringComparer.Ordinal);

	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	[JsonPropertyName("legacy_daily_seconds")]
	public Dictionary<string, long>? LegacyDailySeconds { get; set; }
}
