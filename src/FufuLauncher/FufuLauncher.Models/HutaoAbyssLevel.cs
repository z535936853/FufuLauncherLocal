using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace FufuLauncher.Models;

public sealed class HutaoAbyssLevel
{
	[JsonPropertyName("Index")]
	public int Index { get; set; }

	[JsonPropertyName("Star")]
	public int Star { get; set; }

	[JsonPropertyName("Battles")]
	public List<HutaoAbyssBattle> Battles { get; set; } = new List<HutaoAbyssBattle>();
}
