using System;
using System.Text.Json;
using FufuLauncher.Data.Entities;

namespace FufuLauncher.Data;

internal readonly record struct AchievementIdentity(string CategoryName, string SeriesId, int StageIndex, string Title, string Description)
{
	public static AchievementIdentity FromEntity(AchievementEntity entity)
	{
		if (string.IsNullOrWhiteSpace(entity.RawJson))
		{
			return new AchievementIdentity(entity.CategoryName ?? "", "", 1, entity.Title ?? "", "");
		}
		using JsonDocument jsonDocument = JsonDocument.Parse(entity.RawJson);
		JsonElement rootElement = jsonDocument.RootElement;
		string text = GetString(rootElement, "series_id");
		int value = 1;
		if (rootElement.TryGetProperty("stage_index", out var value2))
		{
			if (value2.ValueKind == JsonValueKind.Number)
			{
				value2.TryGetInt32(out value);
			}
			else if (value2.ValueKind == JsonValueKind.String)
			{
				int.TryParse(value2.GetString(), out value);
			}
		}
		return new AchievementIdentity(entity.CategoryName ?? "", text, Math.Max(1, value), string.IsNullOrEmpty(text) ? (entity.Title ?? GetString(rootElement, "title")) : "", string.IsNullOrEmpty(text) ? GetString(rootElement, "description") : "");
	}

	private static string GetString(JsonElement root, string name)
	{
		if (!root.TryGetProperty(name, out var value) || value.ValueKind != JsonValueKind.String)
		{
			return "";
		}
		return value.GetString() ?? "";
	}
}
