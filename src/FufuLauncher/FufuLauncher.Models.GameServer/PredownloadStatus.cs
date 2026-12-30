using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace FufuLauncher.Models.GameServer;

public sealed class PredownloadStatus
{
	[JsonPropertyName("tag")]
	public string Tag { get; set; } = string.Empty;

	[JsonPropertyName("finished")]
	public bool Finished { get; set; }

	[JsonPropertyName("total_blocks")]
	public int TotalBlocks { get; set; }

	[JsonPropertyName("blocks")]
	public Dictionary<string, long> Blocks { get; set; } = new Dictionary<string, long>(StringComparer.Ordinal);

	[JsonPropertyName("completed_blocks")]
	public Dictionary<string, long> CompletedBlocks { get; set; } = new Dictionary<string, long>(StringComparer.Ordinal);
}
