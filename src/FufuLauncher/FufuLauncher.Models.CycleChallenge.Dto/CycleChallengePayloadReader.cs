using System.Text.Json;
using System.Text.Json.Serialization;

namespace FufuLauncher.Models.CycleChallenge.Dto;

public static class CycleChallengePayloadReader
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

	public static CycleChallengePayloadEnvelope Read(string? payloadJson)
	{
		if (string.IsNullOrWhiteSpace(payloadJson))
		{
			return new CycleChallengePayloadEnvelope(null, null);
		}
		using JsonDocument jsonDocument = JsonDocument.Parse(payloadJson, DocumentOptions);
		JsonElement jsonElement = jsonDocument.RootElement;
		if (jsonElement.ValueKind == JsonValueKind.Array)
		{
			if (jsonElement.GetArrayLength() == 0)
			{
				return new CycleChallengePayloadEnvelope(null, null);
			}
			jsonElement = jsonElement[0];
		}
		if (jsonElement.ValueKind != JsonValueKind.Object)
		{
			return new CycleChallengePayloadEnvelope(null, null);
		}
		bool? flag = TryReadBool(jsonElement, "is_unlock");
		JsonElement element = jsonElement;
		for (int i = 0; i < 3; i++)
		{
			if (element.ValueKind != JsonValueKind.Object)
			{
				return new CycleChallengePayloadEnvelope(null, flag);
			}
			bool? flag2 = flag;
			if (!flag2.HasValue)
			{
				flag = TryReadBool(element, "is_unlock");
			}
			if (!element.TryGetProperty("data", out var value))
			{
				return new CycleChallengePayloadEnvelope(element.Clone(), flag);
			}
			switch (value.ValueKind)
			{
			case JsonValueKind.Array:
			{
				if (value.GetArrayLength() == 0)
				{
					return new CycleChallengePayloadEnvelope(null, flag);
				}
				JsonElement jsonElement2 = value[0];
				return (jsonElement2.ValueKind == JsonValueKind.Object) ? new CycleChallengePayloadEnvelope(jsonElement2.Clone(), flag) : new CycleChallengePayloadEnvelope(null, flag);
			}
			case JsonValueKind.Object:
				break;
			default:
				return new CycleChallengePayloadEnvelope(null, flag);
			}
			element = value;
		}
		return new CycleChallengePayloadEnvelope((element.ValueKind == JsonValueKind.Object) ? new JsonElement?(element.Clone()) : ((JsonElement?)null), flag);
	}

	private static bool? TryReadBool(JsonElement element, string propertyName)
	{
		if (!element.TryGetProperty(propertyName, out var value))
		{
			return null;
		}
		switch (value.ValueKind)
		{
		case JsonValueKind.True:
			return true;
		case JsonValueKind.False:
			return false;
		case JsonValueKind.String:
		{
			if (bool.TryParse(value.GetString(), out var result))
			{
				return result;
			}
			break;
		}
		}
		return null;
	}
}
