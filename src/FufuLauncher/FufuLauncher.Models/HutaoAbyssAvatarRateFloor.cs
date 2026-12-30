using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace FufuLauncher.Models;

public sealed class HutaoAbyssAvatarRateFloor
{
	[JsonPropertyName("Floor")]
	public int Floor { get; set; }

	[JsonPropertyName("Ranks")]
	public List<HutaoItemRateIntDouble> Ranks { get; set; } = new List<HutaoItemRateIntDouble>();
}
