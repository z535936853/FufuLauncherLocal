using System.Text.Json;
using System.Text.Json.Serialization;

namespace FufuLauncher.Models.MiHoYo.Passport;

public sealed class AigisSession
{
	[JsonPropertyName("session_id")]
	public string SessionId { get; set; } = "";

	[JsonPropertyName("mmt_type")]
	public int MmtType { get; set; }

	[JsonPropertyName("data")]
	public JsonElement Data { get; set; }
}
