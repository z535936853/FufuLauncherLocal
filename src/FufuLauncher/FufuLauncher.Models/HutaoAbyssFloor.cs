using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace FufuLauncher.Models;

public sealed class HutaoAbyssFloor
{
	[JsonPropertyName("Index")]
	public int Index { get; set; }

	[JsonPropertyName("Star")]
	public int Star { get; set; }

	[JsonPropertyName("Levels")]
	public List<HutaoAbyssLevel> Levels { get; set; } = new List<HutaoAbyssLevel>();
}
