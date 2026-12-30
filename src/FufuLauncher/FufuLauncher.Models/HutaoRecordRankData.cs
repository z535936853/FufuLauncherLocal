using System.Text.Json.Serialization;

namespace FufuLauncher.Models;

public sealed class HutaoRecordRankData
{
	[JsonPropertyName("Damage")]
	public HutaoRankValue? Damage { get; set; }

	[JsonPropertyName("TakeDamage")]
	public HutaoRankValue? TakeDamage { get; set; }
}
