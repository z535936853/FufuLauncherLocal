using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace FufuLauncher.Services.PluginMirror;

public class MirrorSiteConfig
{
	[JsonPropertyName("ProbeUrl")]
	public string ProbeUrl { get; set; } = string.Empty;

	[JsonPropertyName("ProbeMd5")]
	public string ProbeMd5 { get; set; } = string.Empty;

	[JsonPropertyName("Mirrors")]
	public List<string> Mirrors { get; set; } = new List<string>();
}
