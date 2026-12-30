using System.Text.Json.Serialization;

namespace FufuLauncher.Models.GameServer;

public sealed class SophonPatchManifestRef
{
	[JsonPropertyName("id")]
	public string Id { get; set; } = string.Empty;

	[JsonPropertyName("checksum")]
	public string Checksum { get; set; } = string.Empty;
}
