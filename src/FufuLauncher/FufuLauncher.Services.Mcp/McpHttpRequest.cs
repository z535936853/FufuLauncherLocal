using System;
using System.Collections.Generic;
using System.Net;

namespace FufuLauncher.Services.Mcp;

internal sealed class McpHttpRequest
{
	public string Method { get; init; } = "GET";

	public string Path { get; init; } = "/";

	public string RawQuery { get; init; } = string.Empty;

	public IReadOnlyDictionary<string, string> Headers { get; init; } = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

	public byte[] Body { get; init; } = Array.Empty<byte>();

	public IPAddress? RemoteAddress { get; init; }

	public string? Header(string name)
	{
		if (!Headers.TryGetValue(name, out string value))
		{
			return null;
		}
		return value;
	}

	public string? QueryValue(string name)
	{
		if (string.IsNullOrEmpty(RawQuery))
		{
			return null;
		}
		string[] array = RawQuery.Split('&', StringSplitOptions.RemoveEmptyEntries);
		foreach (string text in array)
		{
			int num = text.IndexOf('=');
			if (string.Equals(Uri.UnescapeDataString((num < 0) ? text : text.Substring(0, num)), name, StringComparison.OrdinalIgnoreCase))
			{
				return Uri.UnescapeDataString(((num < 0) ? string.Empty : text.Substring(num + 1)).Replace('+', ' '));
			}
		}
		return null;
	}
}
