using System.Text.Json.Serialization;

namespace FufuLauncher.Models.CycleChallenge.Dto;

public sealed class RoleCombatBuffDto
{
	[JsonPropertyName("id")]
	public int? Id { get; set; }

	[JsonPropertyName("icon")]
	public string? Icon { get; set; }

	[JsonPropertyName("name")]
	public string? Name { get; set; }

	[JsonPropertyName("desc")]
	public string? Description { get; set; }

	[JsonPropertyName("is_enhanced")]
	public bool? IsEnhanced { get; set; }
}
