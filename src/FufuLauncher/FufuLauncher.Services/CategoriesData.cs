using System.Collections.Generic;
using System.Text.Json.Serialization;
using FufuLauncher.Models;

namespace FufuLauncher.Services;

public class CategoriesData
{
	[JsonPropertyName("categories")]
	public List<PluginStoreCategory> Categories { get; set; } = new List<PluginStoreCategory>();
}
