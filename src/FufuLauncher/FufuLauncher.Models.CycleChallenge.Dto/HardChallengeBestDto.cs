using System.Text.Json.Serialization;

namespace FufuLauncher.Models.CycleChallenge.Dto;

public sealed class HardChallengeBestDto
{
	[JsonPropertyName("difficulty")]
	public int? Difficulty { get; set; }

	[JsonPropertyName("second")]
	public int? Second { get; set; }

	[JsonPropertyName("icon")]
	public string? Icon { get; set; }
}
