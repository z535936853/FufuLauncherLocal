using System.Text.Json.Serialization;

namespace FufuLauncher.Models.MiHoYo.Passport;

public sealed class ThirdPartyToken : IVerifyProvider
{
	[JsonPropertyName("thirdparty_type")]
	public string ThirdPartyType { get; set; }

	[JsonPropertyName("token")]
	public string Token { get; set; }

	[JsonIgnore]
	public string? Verify { get; set; }

	public ThirdPartyToken(string thirdPartyType, string token)
	{
		ThirdPartyType = thirdPartyType;
		Token = token;
	}
}
