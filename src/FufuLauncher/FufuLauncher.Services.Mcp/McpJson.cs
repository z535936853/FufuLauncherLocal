using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace FufuLauncher.Services.Mcp;

internal static class McpJson
{
	public const string ContentType = "application/json; charset=utf-8";

	public static readonly JsonSerializerOptions Options = new JsonSerializerOptions
	{
		DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
		Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
	};

	public static string Serialize(object? value)
	{
		return JsonSerializer.Serialize(value, Options);
	}

	public static JsonElement ToElement(object? value)
	{
		return JsonSerializer.SerializeToElement(value, Options);
	}
}
