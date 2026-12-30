using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace FufuLauncher.Models;

public sealed class HutaoUserInfo
{
	[JsonPropertyName("NormalizedUserName")]
	public string? NormalizedUserName { get; set; }

	[JsonPropertyName("UserName")]
	public string? UserName { get; set; }

	[JsonPropertyName("CdnExpireAt")]
	public DateTimeOffset? CdnExpireAt { get; set; }

	[JsonPropertyName("GachaLogExpireAt")]
	public DateTimeOffset? GachaLogExpireAt { get; set; }

	[JsonPropertyName("IsLicensedDeveloper")]
	public bool IsLicensedDeveloper { get; set; }

	[JsonPropertyName("IsMaintainer")]
	public bool IsMaintainer { get; set; }

	[JsonExtensionData]
	public Dictionary<string, JsonElement>? ExtraFields { get; set; }

	[JsonIgnore]
	public bool HasValidGachaPlan
	{
		get
		{
			if (!IsMaintainer && !IsLicensedDeveloper)
			{
				if (GachaLogExpireAt.HasValue)
				{
					return GachaLogExpireAt.Value > DateTimeOffset.UtcNow;
				}
				return false;
			}
			return true;
		}
	}

	[JsonIgnore]
	public bool HasValidCdnPlan
	{
		get
		{
			if (!IsMaintainer && !IsLicensedDeveloper)
			{
				if (CdnExpireAt.HasValue)
				{
					return CdnExpireAt.Value > DateTimeOffset.UtcNow;
				}
				return false;
			}
			return true;
		}
	}
}
