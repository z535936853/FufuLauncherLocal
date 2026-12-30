using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace FufuLauncher.Models.MiHoYo.Passport;

public sealed class VerifyMethodsWrapper
{
	[JsonPropertyName("verify_methods")]
	public List<int> VerifyMethods { get; set; } = new List<int>();
}
