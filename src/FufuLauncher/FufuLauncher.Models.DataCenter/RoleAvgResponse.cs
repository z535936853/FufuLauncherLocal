using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace FufuLauncher.Models.DataCenter;

public sealed class RoleAvgResponse
{
	[JsonPropertyName("code")]
	public int? Code { get; set; }

	[JsonPropertyName("version")]
	public string? Version { get; set; }

	[JsonPropertyName("data_from")]
	public string? DataFrom { get; set; }

	[JsonPropertyName("last_update")]
	public string? LastUpdate { get; set; }

	[JsonPropertyName("title")]
	public string? Title { get; set; }

	[JsonPropertyName("result")]
	public List<RoleAvgEntry>? Result { get; set; }
}
