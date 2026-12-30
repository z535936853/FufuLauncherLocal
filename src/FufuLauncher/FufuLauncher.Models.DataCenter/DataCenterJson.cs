using System.Text.Json;
using System.Text.Json.Serialization;

namespace FufuLauncher.Models.DataCenter;

public static class DataCenterJson
{
	public static readonly JsonSerializerOptions Options = new JsonSerializerOptions
	{
		PropertyNameCaseInsensitive = true,
		AllowTrailingCommas = true,
		ReadCommentHandling = JsonCommentHandling.Skip,
		Converters = 
		{
			(JsonConverter)new LenientDoubleConverter(),
			(JsonConverter)new LenientIntConverter()
		}
	};
}
