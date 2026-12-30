using System;
using System.Collections.Generic;
using System.Linq;

namespace FufuLauncher.Services;

internal sealed class PluginConfigDocument
{
	public List<string> PrefixLines { get; } = new List<string>();

	public List<PluginConfigSection> Sections { get; } = new List<PluginConfigSection>();

	public static PluginConfigDocument Parse(IReadOnlyList<string> lines)
	{
		PluginConfigDocument pluginConfigDocument = new PluginConfigDocument();
		PluginConfigSection pluginConfigSection = null;
		foreach (string line in lines)
		{
			string trimmedLine = line.Trim();
			if (TryParseSectionName(trimmedLine, out string name))
			{
				pluginConfigSection = new PluginConfigSection(name);
				pluginConfigSection.Lines.Add(line);
				pluginConfigDocument.Sections.Add(pluginConfigSection);
				continue;
			}
			if (pluginConfigSection == null)
			{
				pluginConfigDocument.PrefixLines.Add(line);
				continue;
			}
			pluginConfigSection.Lines.Add(line);
			if (TryParseKey(trimmedLine, out string key, out string value))
			{
				pluginConfigSection.Values[key] = value;
				if (pluginConfigSection.KeyLines.TryAdd(key, line))
				{
					pluginConfigSection.KeyOrder.Add(key);
				}
			}
		}
		return pluginConfigDocument;
	}

	public PluginConfigSection? Find(string sectionName)
	{
		return Sections.FirstOrDefault((PluginConfigSection section) => string.Equals(section.Name, sectionName, StringComparison.OrdinalIgnoreCase));
	}

	public string? GetValue(string sectionName, string key)
	{
		PluginConfigSection pluginConfigSection = Find(sectionName);
		if (pluginConfigSection == null || !pluginConfigSection.Values.TryGetValue(key, out string value))
		{
			return null;
		}
		return value;
	}

	public static bool TryParseSectionName(string trimmedLine, out string name)
	{
		name = string.Empty;
		if (trimmedLine.Length < 3 || !trimmedLine.StartsWith('[') || !trimmedLine.EndsWith(']'))
		{
			return false;
		}
		name = trimmedLine.Substring(1, trimmedLine.Length - 1 - 1).Trim();
		return name.Length > 0;
	}

	public static bool TryParseKey(string trimmedLine, out string key, out string value)
	{
		key = string.Empty;
		value = string.Empty;
		bool flag = trimmedLine.Length == 0;
		if (!flag)
		{
			char c = trimmedLine[0];
			bool flag2 = ((c == '#' || c == ';' || c == '[') ? true : false);
			flag = flag2;
		}
		if (flag)
		{
			return false;
		}
		int num = trimmedLine.IndexOf('=');
		if (num <= 0)
		{
			return false;
		}
		key = trimmedLine.Substring(0, num).Trim();
		if (key.Length == 0)
		{
			return false;
		}
		value = trimmedLine.Substring(num + 1).Trim();
		return true;
	}
}
