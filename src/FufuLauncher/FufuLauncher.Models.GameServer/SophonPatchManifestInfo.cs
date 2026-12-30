using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace FufuLauncher.Models.GameServer;

public sealed class SophonPatchManifestInfo
{
	[JsonPropertyName("category_id")]
	public string CategoryId { get; set; } = string.Empty;

	[JsonPropertyName("category_name")]
	public string CategoryName { get; set; } = string.Empty;

	[JsonPropertyName("manifest")]
	public SophonPatchManifestRef Manifest { get; set; } = new SophonPatchManifestRef();

	[JsonPropertyName("diff_download")]
	public SophonPatchDownloadInfo? DiffDownload { get; set; }

	[JsonPropertyName("manifest_download")]
	public SophonPatchDownloadInfo? ManifestDownload { get; set; }

	[JsonPropertyName("matching_field")]
	public string MatchingField { get; set; } = string.Empty;

	[JsonPropertyName("stats")]
	public Dictionary<string, SophonPatchStats> Stats { get; set; } = new Dictionary<string, SophonPatchStats>();
}
