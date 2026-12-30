using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;

namespace FufuLauncher.Services.Mcp;

internal static class McpIpFilter
{
	private static readonly char[] Separators = new char[6] { '\r', '\n', ',', ';', ' ', '\t' };

	public static bool TryParse(string? text, out List<McpIpRule> rules, out List<string> invalid)
	{
		rules = new List<McpIpRule>();
		invalid = new List<string>();
		if (string.IsNullOrWhiteSpace(text))
		{
			return true;
		}
		string[] array = text.Split(Separators, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
		foreach (string text2 in array)
		{
			if (TryParseRule(text2, out McpIpRule rule))
			{
				rules.Add(rule);
			}
			else
			{
				invalid.Add(text2);
			}
		}
		return invalid.Count == 0;
	}

	public static bool TryParseRule(string value, out McpIpRule rule)
	{
		rule = null;
		int result = -1;
		string ipString = value;
		int num = value.IndexOf('/');
		if (num >= 0)
		{
			if (!int.TryParse(value.Substring(num + 1), out result) || result < 0)
			{
				return false;
			}
			ipString = value.Substring(0, num);
		}
		if (!IPAddress.TryParse(ipString, out IPAddress address))
		{
			return false;
		}
		int num2 = ((address.AddressFamily == AddressFamily.InterNetwork) ? 32 : 128);
		if (result < 0)
		{
			result = num2;
		}
		if (result > num2)
		{
			return false;
		}
		rule = new McpIpRule(address, result);
		return true;
	}

	public static string Describe(IPAddress? address)
	{
		if (address == null)
		{
			return "-";
		}
		if (!address.IsIPv4MappedToIPv6)
		{
			return address.ToString();
		}
		return address.MapToIPv4().ToString();
	}
}
