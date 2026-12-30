using System;
using System.Collections.Generic;
using FufuLauncher.Models;

namespace FufuLauncher.Services;

internal sealed class GamePlayTimeDocument
{
	public int SchemaVersion { get; set; }

	public string StorageKey { get; set; } = string.Empty;

	public string? LastPlayDate { get; set; }

	public DateTimeOffset UpdatedAt { get; set; }

	public Dictionary<string, long> DailyPlayTimeSeconds { get; set; } = new Dictionary<string, long>();

	public Dictionary<string, long>? LegacyDailySeconds { get; set; }

	public List<PlayTimeSegment>? Segments { get; set; }
}
