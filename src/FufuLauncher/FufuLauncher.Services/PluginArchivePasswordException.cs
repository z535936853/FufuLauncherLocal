using System;

namespace FufuLauncher.Services;

public sealed class PluginArchivePasswordException : Exception
{
	public PluginArchivePasswordException(string message)
		: base(message)
	{
	}
}
