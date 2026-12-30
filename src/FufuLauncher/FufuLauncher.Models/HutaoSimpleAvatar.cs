using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace FufuLauncher.Models;

public sealed class HutaoSimpleAvatar
{
	[JsonPropertyName("AvatarId")]
	public int AvatarId { get; set; }

	[JsonPropertyName("WeaponId")]
	public int WeaponId { get; set; }

	[JsonPropertyName("ReliquarySetIds")]
	public List<int> ReliquarySetIds { get; set; } = new List<int>();

	[JsonPropertyName("ActivedConstellationNumber")]
	public int ActivedConstellationNumber { get; set; }
}
