using System.Text.Json.Serialization;

namespace FufuLauncher.Models.CycleChallenge.Dto;

public sealed class HardChallengeDateTimeDto
{
	[JsonPropertyName("year")]
	public int? Year { get; set; }

	[JsonPropertyName("month")]
	public int? Month { get; set; }

	[JsonPropertyName("day")]
	public int? Day { get; set; }

	[JsonPropertyName("hour")]
	public int? Hour { get; set; }

	[JsonPropertyName("minute")]
	public int? Minute { get; set; }

	[JsonPropertyName("second")]
	public int? Second { get; set; }
}
