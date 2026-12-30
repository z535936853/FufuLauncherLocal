using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace FufuLauncher.Models;

public class PluginDependency
{
	[JsonPropertyName("plugin_name")]
	public string PluginName { get; set; } = string.Empty;

	[JsonPropertyName("project_name")]
	public string ProjectName { get; set; } = string.Empty;

	[JsonPropertyName("project_version")]
	public string ProjectVersion { get; set; } = string.Empty;

	[JsonIgnore]
	public bool IsEmpty
	{
		get
		{
			if (PluginName == "无" && ProjectName == "无")
			{
				return ProjectVersion == "无";
			}
			return false;
		}
	}

	public override string ToString()
	{
		if (IsEmpty)
		{
			return string.Empty;
		}
		List<string> list = new List<string>();
		if (!string.IsNullOrWhiteSpace(PluginName) && PluginName != "无")
		{
			list.Add(PluginName);
		}
		if (!string.IsNullOrWhiteSpace(ProjectName) && ProjectName != "无")
		{
			list.Add(ProjectName);
		}
		if (!string.IsNullOrWhiteSpace(ProjectVersion) && ProjectVersion != "无")
		{
			list.Add("v" + ProjectVersion);
		}
		return string.Join(" / ", list);
	}
}
