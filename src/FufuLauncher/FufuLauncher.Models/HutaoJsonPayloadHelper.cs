using System.Text.Json;

namespace FufuLauncher.Models;

public sealed class HutaoJsonPayloadHelper
{
	public static readonly JsonSerializerOptions SerializerOptions = new JsonSerializerOptions
	{
		PropertyNameCaseInsensitive = true
	};
}
