using System.Text.Json.Serialization;

namespace FufuLauncher.Models;

public sealed class HutaoAbyssItemRank
{
	[JsonPropertyName("AvatarId")]
	public int AvatarId { get; set; }

	[JsonPropertyName("Value")]
	public long Value { get; set; }
}
