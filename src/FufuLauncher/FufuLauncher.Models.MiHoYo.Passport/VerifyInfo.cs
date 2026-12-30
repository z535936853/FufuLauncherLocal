using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace FufuLauncher.Models.MiHoYo.Passport;

public sealed class VerifyInfo
{
	[JsonPropertyName("status")]
	[JsonConverter(typeof(JsonStringEnumConverter<VerifyStatus>))]
	public VerifyStatus Status { get; set; }

	[JsonPropertyName("verify_method_combinations")]
	public List<VerifyMethodsWrapper> VerifyMethodCombinations { get; set; } = new List<VerifyMethodsWrapper>();

	[JsonPropertyName("chosen_methods")]
	public List<int> ChosenMethods { get; set; } = new List<int>();

	[JsonPropertyName("partly_verified_methods")]
	public List<int> PartlyVerifiedMethods { get; set; } = new List<int>();
}
