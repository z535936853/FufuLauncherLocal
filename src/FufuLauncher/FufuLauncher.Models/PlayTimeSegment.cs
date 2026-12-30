using System.Text.Json.Serialization;

namespace FufuLauncher.Models;

public sealed class PlayTimeSegment
{
	[JsonPropertyName("start")]
	public long Start { get; set; }

	[JsonPropertyName("end")]
	public long End { get; set; }
}
