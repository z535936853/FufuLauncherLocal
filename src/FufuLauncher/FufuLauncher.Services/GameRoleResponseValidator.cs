using System.Text.Json;

namespace FufuLauncher.Services;

public static class GameRoleResponseValidator
{
	public static bool MatchesWidget(string json, string uid, string region)
	{
		using JsonDocument jsonDocument = JsonDocument.Parse(json);
		if (!jsonDocument.RootElement.TryGetProperty("data", out var value))
		{
			return false;
		}
		if (value.TryGetProperty("role", out var value2))
		{
			value = value2;
		}
		else if (value.TryGetProperty("game_role", out value2))
		{
			value = value2;
		}
		string? obj = Read(value, "game_uid") ?? Read(value, "game_role_id") ?? Read(value, "uid");
		string text = Read(value, "region") ?? Read(value, "server");
		return obj == uid && text == region;
	}

	private static string? Read(JsonElement data, string key)
	{
		if (data.ValueKind != JsonValueKind.Object || !data.TryGetProperty(key, out var value))
		{
			return null;
		}
		return value.ToString();
	}
}
