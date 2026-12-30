using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace FufuLauncher.Models;

public sealed class HutaoLoggedInDevice
{
	[JsonPropertyName("DeviceId")]
	public string? DeviceId { get; set; }

	[JsonPropertyName("Id")]
	public string? Id { get; set; }

	[JsonPropertyName("DeviceName")]
	public string? DeviceName { get; set; }

	[JsonPropertyName("Name")]
	public string? Name { get; set; }

	[JsonPropertyName("OperatingSystem")]
	public string? OperatingSystem { get; set; }

	[JsonPropertyName("OS")]
	public string? Os { get; set; }

	[JsonPropertyName("Platform")]
	public string? Platform { get; set; }

	[JsonPropertyName("LastLoginTime")]
	public string? LastLoginTime { get; set; }

	[JsonPropertyName("LoginTime")]
	public string? LoginTime { get; set; }

	[JsonPropertyName("CreatedAt")]
	public string? CreatedAt { get; set; }

	[JsonExtensionData]
	public Dictionary<string, JsonElement>? ExtraFields { get; set; }

	[JsonIgnore]
	public string EffectiveDeviceId => FirstNonEmpty(DeviceId, Id, ReadExtraString("device_id"), ReadExtraString("id"));

	[JsonIgnore]
	public string EffectiveDeviceName => FirstNonEmpty(DeviceName, Name, ReadExtraString("device_name"), ReadExtraString("name"));

	[JsonIgnore]
	public string EffectiveOs => FirstNonEmpty(OperatingSystem, Os, Platform, ReadExtraString("os"), ReadExtraString("operating_system"), ReadExtraString("system"));

	[JsonIgnore]
	public string EffectiveLoginTime => FirstNonEmpty(LastLoginTime, LoginTime, CreatedAt, ReadExtraString("last_login_time"), ReadExtraString("login_time"), ReadExtraString("created_at"));

	private string? ReadExtraString(string key)
	{
		if (ExtraFields == null)
		{
			return null;
		}
		foreach (KeyValuePair<string, JsonElement> extraField in ExtraFields)
		{
			if (string.Equals(extraField.Key, key, StringComparison.OrdinalIgnoreCase))
			{
				return (extraField.Value.ValueKind == JsonValueKind.String) ? extraField.Value.GetString() : extraField.Value.ToString();
			}
		}
		return null;
	}

	private static string FirstNonEmpty(params string?[] candidates)
	{
		foreach (string text in candidates)
		{
			if (!string.IsNullOrWhiteSpace(text))
			{
				return text.Trim();
			}
		}
		return string.Empty;
	}
}
