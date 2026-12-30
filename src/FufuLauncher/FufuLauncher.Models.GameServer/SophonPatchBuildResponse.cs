using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace FufuLauncher.Models.GameServer;

public sealed class SophonPatchBuildResponse
{
	[JsonPropertyName("build_id")]
	public string BuildId { get; set; } = string.Empty;

	[JsonPropertyName("patch_id")]
	public string PatchId { get; set; } = string.Empty;

	[JsonPropertyName("tag")]
	public string Tag { get; set; } = string.Empty;

	[JsonPropertyName("manifests")]
	public List<SophonPatchManifestInfo> Manifests { get; set; } = new List<SophonPatchManifestInfo>();
}
