using System;
using System.Text;
using System.Text.Json;
using FufuLauncher.Models.Miyoushe;

namespace FufuLauncher.Services.Miyoushe;

internal sealed record MiyousheAigisChallenge(string SessionId, JsonElement Parameters)
{
	public static MiyousheAigisChallenge? Parse(string raw)
	{
		try
		{
			using JsonDocument jsonDocument = JsonDocument.Parse(raw);
			string text = jsonDocument.RootElement.Text("session_id");
			JsonElement element = jsonDocument.RootElement.Get("data");
			if (element.ValueKind == JsonValueKind.String)
			{
				using JsonDocument jsonDocument2 = JsonDocument.Parse(element.GetString());
				element = jsonDocument2.RootElement.Clone();
			}
			if (text.Length == 0 || element.Text("gt").Length == 0)
			{
				return null;
			}
			return new MiyousheAigisChallenge(text, element.Clone());
		}
		catch (JsonException)
		{
			return null;
		}
	}

	public string CreateProof(JsonElement result)
	{
		return SessionId + ";" + Convert.ToBase64String(Encoding.UTF8.GetBytes(result.GetRawText()));
	}
}
