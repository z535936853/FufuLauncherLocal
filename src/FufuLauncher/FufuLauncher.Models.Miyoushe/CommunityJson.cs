using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

namespace FufuLauncher.Models.Miyoushe;

internal static class CommunityJson
{
	public static JsonElement Get(this JsonElement element, string name)
	{
		if (element.ValueKind != JsonValueKind.Object || !element.TryGetProperty(name, out var value))
		{
			return default(JsonElement);
		}
		return value;
	}

	public static string Text(this JsonElement element, string name)
	{
		return element.Get(name).ValueKind switch
		{
			JsonValueKind.String => element.Get(name).GetString() ?? "", 
			JsonValueKind.Number => element.Get(name).GetRawText(), 
			_ => "", 
		};
	}

	public static long Number(this JsonElement element, string name)
	{
		if (!long.TryParse(element.Text(name), out var result))
		{
			return 0L;
		}
		return result;
	}

	public static bool Flag(this JsonElement element, string name)
	{
		return element.Get(name).ValueKind == JsonValueKind.True;
	}

	public static IEnumerable<JsonElement> Items(this JsonElement element)
	{
		if (element.ValueKind != JsonValueKind.Array)
		{
			return Enumerable.Empty<JsonElement>();
		}
		return element.EnumerateArray();
	}
}
