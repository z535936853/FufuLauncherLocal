using System;
using System.Collections.Generic;

namespace FufuLauncher.Services;

internal sealed class PluginConfigSection
{
	public string Name { get; }

	public List<string> Lines { get; } = new List<string>();

	public List<string> KeyOrder { get; } = new List<string>();

	public Dictionary<string, string> KeyLines { get; } = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

	public Dictionary<string, string> Values { get; } = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

	public PluginConfigSection(string name)
	{
		Name = name;
	}
}
