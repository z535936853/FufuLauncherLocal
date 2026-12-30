using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace FufuLauncher.Models.DataCenter;

public sealed class RerunResponse
{
	[JsonPropertyName("code")]
	public int? Code { get; set; }

	[JsonPropertyName("version")]
	public string? Version { get; set; }

	[JsonPropertyName("result")]
	public List<List<RerunEntry>>? Result { get; set; }
}
