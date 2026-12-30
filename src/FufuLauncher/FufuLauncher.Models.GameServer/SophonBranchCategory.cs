using System.Text.Json.Serialization;

namespace FufuLauncher.Models.GameServer;

public sealed class SophonBranchCategory
{
	[JsonPropertyName("category_id")]
	public string? CategoryId { get; set; }

	[JsonPropertyName("matching_field")]
	public string? MatchingField { get; set; }
}
