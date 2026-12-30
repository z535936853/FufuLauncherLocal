using System.Text.Json.Serialization;

namespace FufuLauncher.Models;

public sealed class HutaoAbyssOverview
{
	[JsonPropertyName("ScheduleId")]
	public int ScheduleId { get; set; }

	[JsonPropertyName("RecordTotal")]
	public int RecordTotal { get; set; }

	[JsonPropertyName("SpiralAbyssTotal")]
	public int SpiralAbyssTotal { get; set; }

	[JsonPropertyName("SpiralAbyssFullStar")]
	public int SpiralAbyssFullStar { get; set; }

	[JsonPropertyName("SpiralAbyssPassed")]
	public int SpiralAbyssPassed { get; set; }

	[JsonPropertyName("SpiralAbyssStarTotal")]
	public int SpiralAbyssStarTotal { get; set; }

	[JsonPropertyName("SpiralAbyssBattleTotal")]
	public int SpiralAbyssBattleTotal { get; set; }

	[JsonPropertyName("Timestamp")]
	public long Timestamp { get; set; }

	[JsonPropertyName("TimeTotal")]
	public double TimeTotal { get; set; }

	[JsonPropertyName("TimeAverage")]
	public double TimeAverage { get; set; }
}
