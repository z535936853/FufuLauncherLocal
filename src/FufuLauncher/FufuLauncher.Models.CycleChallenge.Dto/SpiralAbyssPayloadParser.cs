using System.Text.Json;
using System.Text.Json.Serialization;

namespace FufuLauncher.Models.CycleChallenge.Dto;

public static class SpiralAbyssPayloadParser
{
	internal static readonly JsonSerializerOptions SerializerOptions = new JsonSerializerOptions
	{
		PropertyNameCaseInsensitive = true,
		NumberHandling = JsonNumberHandling.AllowReadingFromString,
		AllowTrailingCommas = true,
		ReadCommentHandling = JsonCommentHandling.Skip
	};

	private static readonly JsonDocumentOptions DocumentOptions = new JsonDocumentOptions
	{
		AllowTrailingCommas = true,
		CommentHandling = JsonCommentHandling.Skip
	};

	public static SpiralAbyssDto? Parse(string? payloadJson)
	{
		if (string.IsNullOrWhiteSpace(payloadJson))
		{
			return null;
		}
		using JsonDocument jsonDocument = JsonDocument.Parse(payloadJson, DocumentOptions);
		JsonElement element = jsonDocument.RootElement;
		if (element.ValueKind == JsonValueKind.Array && element.GetArrayLength() > 0)
		{
			element = element[0];
		}
		if (element.ValueKind != JsonValueKind.Object)
		{
			return null;
		}
		if (element.TryGetProperty("data", out var value))
		{
			if (value.ValueKind == JsonValueKind.Object)
			{
				element = value;
			}
			else
			{
				if (value.ValueKind != JsonValueKind.Array || value.GetArrayLength() <= 0 || value[0].ValueKind != JsonValueKind.Object)
				{
					return null;
				}
				element = value[0];
			}
		}
		return element.Deserialize<SpiralAbyssDto>(SerializerOptions);
	}
}
