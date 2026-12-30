using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace FufuLauncher.Models;

public sealed class HutaoAbyssTeamFloor
{
	[JsonPropertyName("Floor")]
	public int Floor { get; set; }

	[JsonPropertyName("Up")]
	public List<HutaoTeamRateEntry> Up { get; set; } = new List<HutaoTeamRateEntry>();

	[JsonPropertyName("Down")]
	public List<HutaoTeamRateEntry> Down { get; set; } = new List<HutaoTeamRateEntry>();
}
