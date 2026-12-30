using System.Text.Json.Serialization;

namespace FufuLauncher.Models.MiHoYo.Passport;

public sealed class Link
{
	[JsonPropertyName("thirdparty")]
	public string Thirdparty { get; set; } = "";

	[JsonPropertyName("union_id")]
	public string UnionId { get; set; } = "";

	[JsonPropertyName("nickname")]
	public string Nickname { get; set; } = "";
}
