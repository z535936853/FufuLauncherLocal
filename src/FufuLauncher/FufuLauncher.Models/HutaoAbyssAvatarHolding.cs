using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace FufuLauncher.Models;

public sealed class HutaoAbyssAvatarHolding
{
	[JsonPropertyName("AvatarId")]
	public int AvatarId { get; set; }

	[JsonPropertyName("HoldingRate")]
	public double HoldingRate { get; set; }

	[JsonPropertyName("Constellations")]
	public List<HutaoItemRateIntDouble> Constellations { get; set; } = new List<HutaoItemRateIntDouble>();
}
