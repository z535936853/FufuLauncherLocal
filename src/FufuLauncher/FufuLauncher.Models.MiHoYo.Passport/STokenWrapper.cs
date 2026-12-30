using System.Text.Json.Serialization;

namespace FufuLauncher.Models.MiHoYo.Passport;

public sealed class STokenWrapper
{
	[JsonPropertyName("stoken")]
	public string SToken { get; set; }

	[JsonPropertyName("uid")]
	public string Uid { get; set; }

	public STokenWrapper(string stoken, string uid)
	{
		SToken = stoken;
		Uid = uid;
	}
}
