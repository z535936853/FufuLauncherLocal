using System;

namespace FufuLauncher.Services;

public class PrivatePluginAccessException : Exception
{
	public string PluginId { get; }

	public PrivatePluginAccessException(string pluginId, string message)
		: base(message)
	{
		PluginId = pluginId;
	}
}
