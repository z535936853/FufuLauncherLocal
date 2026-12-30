using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace FufuLauncher.Models.MiHoYo.Passport;

public sealed class UserInformation
{
	[JsonPropertyName("aid")]
	public string Aid { get; set; } = "";

	[JsonPropertyName("mid")]
	public string Mid { get; set; } = "";

	[JsonPropertyName("account_name")]
	public string AccountName { get; set; } = "";

	[JsonPropertyName("email")]
	public string Email { get; set; } = "";

	[JsonPropertyName("is_email_verify")]
	public JsonElement IsEmailVerify { get; set; }

	[JsonPropertyName("area_code")]
	public string AreaCode { get; set; } = "";

	[JsonPropertyName("mobile")]
	public string Mobile { get; set; } = "";

	[JsonPropertyName("safe_area_code")]
	public string SafeAreaCode { get; set; } = "";

	[JsonPropertyName("safe_mobile")]
	public string SafeMobile { get; set; } = "";

	[JsonPropertyName("realname")]
	public string Realname { get; set; } = "";

	[JsonPropertyName("identity_code")]
	public string IdentityCode { get; set; } = "";

	[JsonPropertyName("rebind_area_code")]
	public string RebindAreaCode { get; set; } = "";

	[JsonPropertyName("rebind_mobile")]
	public string RebindMobile { get; set; } = "";

	[JsonPropertyName("rebind_mobile_time")]
	public string RebindMobileTime { get; set; } = "";

	[JsonPropertyName("links")]
	public List<Link> Links { get; set; } = new List<Link>();
}
