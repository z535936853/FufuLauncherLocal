using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace FufuLauncher.Models;

public sealed class HutaoAbyssBattle
{
	[JsonPropertyName("Index")]
	public int Index { get; set; }

	[JsonPropertyName("Avatars")]
	public List<int> Avatars { get; set; } = new List<int>();
}
