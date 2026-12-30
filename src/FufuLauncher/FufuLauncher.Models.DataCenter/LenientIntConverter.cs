using System;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace FufuLauncher.Models.DataCenter;

internal sealed class LenientIntConverter : JsonConverter<int?>
{
	public override int? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		switch (reader.TokenType)
		{
		case JsonTokenType.Number:
		{
			if (reader.TryGetInt32(out var value))
			{
				return value;
			}
			if (!reader.TryGetDouble(out var value2))
			{
				return null;
			}
			return (int)Math.Round(value2);
		}
		case JsonTokenType.String:
		{
			string text = reader.GetString();
			if (string.IsNullOrWhiteSpace(text))
			{
				return null;
			}
			if (!double.TryParse(text.Trim().TrimEnd('%', ' '), NumberStyles.Any, CultureInfo.InvariantCulture, out var result))
			{
				return null;
			}
			return (int)Math.Round(result);
		}
		case JsonTokenType.True:
			return 1;
		case JsonTokenType.False:
			return 0;
		case JsonTokenType.Null:
			return null;
		default:
			reader.Skip();
			return null;
		}
	}

	public override void Write(Utf8JsonWriter writer, int? value, JsonSerializerOptions options)
	{
		if (value.HasValue)
		{
			writer.WriteNumberValue(value.Value);
		}
		else
		{
			writer.WriteNullValue();
		}
	}
}
