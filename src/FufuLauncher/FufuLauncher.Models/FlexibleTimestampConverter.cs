using System;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace FufuLauncher.Models;

public sealed class FlexibleTimestampConverter : JsonConverter<string?>
{
	public override string? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		long value;
		return reader.TokenType switch
		{
			JsonTokenType.Null => null, 
			JsonTokenType.String => reader.GetString(), 
			JsonTokenType.Number => reader.TryGetInt64(out value) ? value.ToString(CultureInfo.InvariantCulture) : ((long)reader.GetDouble()).ToString(CultureInfo.InvariantCulture), 
			_ => throw new JsonException($"Unexpected token {reader.TokenType} when parsing timestamp."), 
		};
	}

	public override void Write(Utf8JsonWriter writer, string? value, JsonSerializerOptions options)
	{
		if (value == null)
		{
			writer.WriteNullValue();
		}
		else
		{
			writer.WriteStringValue(value);
		}
	}
}
