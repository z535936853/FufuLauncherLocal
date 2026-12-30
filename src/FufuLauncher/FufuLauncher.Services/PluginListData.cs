using System.Collections.Generic;
using System.Text.Json.Serialization;
using FufuLauncher.Models;

namespace FufuLauncher.Services;

public class PluginListData
{
	[JsonPropertyName("total")]
	public int Total { get; set; }

	[JsonPropertyName("page")]
	public int Page { get; set; }

	[JsonPropertyName("plugins")]
	public List<PluginStoreItem> Plugins { get; set; } = new List<PluginStoreItem>();
}
