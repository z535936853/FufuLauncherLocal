using System;

namespace FufuLauncher.Services.Mcp;

internal sealed class McpToolException : Exception
{
	public McpToolException(string message)
		: base(message)
	{
	}
}
