using System;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace FufuLauncher.Models.CycleChallenge.Dto;

public sealed class FlexibleStringConverter : JsonConverter<string>
{
	public override string? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		switch (reader.TokenType)
		{
		case JsonTokenType.String:
			return reader.GetString();
		case JsonTokenType.Number:
		{
			if (reader.TryGetInt64(out var value))
			{
				return value.ToString(CultureInfo.InvariantCulture);
			}
			if (!reader.TryGetDouble(out var value2))
			{
				return null;
			}
			return value2.ToString("R", CultureInfo.InvariantCulture);
		}
		case JsonTokenType.True:
			return "true";
		case JsonTokenType.False:
			return "false";
		case JsonTokenType.Null:
			return null;
		default:
			reader.Skip();
			return null;
		}
	}

	public override void Write(Utf8JsonWriter writer, string value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value);
	}
}
