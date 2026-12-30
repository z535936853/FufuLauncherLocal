using System.Text.Json.Serialization;

namespace FufuLauncher.Models;

public class ArtifactDetail
{
	[JsonPropertyName("artifacts_name")]
	public string Name { get; set; }

	[JsonPropertyName("artifacts_type")]
	public string Type { get; set; }

	[JsonPropertyName("level")]
	public int Level { get; set; }

	[JsonPropertyName("maintips")]
	public string MainStatName { get; set; }

	[JsonPropertyName("mainvalue")]
	public object MainStatValueRaw { get; set; }

	public string MainStatDisplay => $"{MainStatName}: {MainStatValueRaw}";

	[JsonPropertyName("tips1")]
	public string SubStat1 { get; set; }

	[JsonPropertyName("tips2")]
	public string SubStat2 { get; set; }

	[JsonPropertyName("tips3")]
	public string SubStat3 { get; set; }

	[JsonPropertyName("tips4")]
	public string SubStat4 { get; set; }
}
