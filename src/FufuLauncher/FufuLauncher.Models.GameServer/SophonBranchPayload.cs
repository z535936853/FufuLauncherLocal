using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace FufuLauncher.Models.GameServer;

public sealed class SophonBranchPayload
{
	[JsonPropertyName("package_id")]
	public string? PackageId { get; set; }

	[JsonPropertyName("branch")]
	public string? Branch { get; set; }

	[JsonPropertyName("password")]
	public string? Password { get; set; }

	[JsonPropertyName("tag")]
	public string Tag { get; set; } = string.Empty;

	[JsonPropertyName("diff_tags")]
	public List<string> DiffTags { get; set; } = new List<string>();

	[JsonPropertyName("categories")]
	public List<SophonBranchCategory>? Categories { get; set; }
}
