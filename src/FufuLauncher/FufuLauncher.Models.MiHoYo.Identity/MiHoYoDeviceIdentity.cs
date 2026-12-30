using System;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Serialization;

namespace FufuLauncher.Models.MiHoYo.Identity;

public sealed record MiHoYoDeviceIdentity
{
	[JsonPropertyName("version")]
	public int Version { get; init; } = 1;

	[JsonPropertyName("device_id")]
	public string DeviceId { get; init; } = "";

	[JsonPropertyName("device_fp")]
	public string DeviceFp { get; init; } = "";

	[JsonPropertyName("seed_id")]
	public string SeedId { get; init; } = "";

	[JsonPropertyName("seed_time")]
	public string SeedTime { get; init; } = "";

	[JsonPropertyName("fingerprint_updated_at")]
	public DateTimeOffset? FingerprintUpdatedAt { get; init; }

	[JsonIgnore]
	public string BbsDeviceId => NameUuidFromBytes(Encoding.UTF8.GetBytes(DeviceId)).ToString();

	[JsonIgnore]
	public bool IsUsable
	{
		get
		{
			if (IsValidDeviceId(DeviceId) && IsValidSeedId(SeedId))
			{
				return IsValidSeedTime(SeedTime);
			}
			return false;
		}
	}

	public const int DeviceIdLength = 16;

	public const int CurrentVersion = 1;

	public static bool IsValidDeviceId(string? deviceId)
	{
		if (deviceId != null && deviceId.Length == 16)
		{
			return deviceId.All(Uri.IsHexDigit);
		}
		return false;
	}

	public static bool IsValidSeedId(string? seedId)
	{
		Guid result;
		return Guid.TryParse(seedId, out result);
	}

	public static bool IsValidSeedTime(string? seedTime)
	{
		if (long.TryParse(seedTime, NumberStyles.None, CultureInfo.InvariantCulture, out var result))
		{
			return result > 0;
		}
		return false;
	}

	public static MiHoYoDeviceIdentity CreateNew(string? deviceId = null)
	{
		return new MiHoYoDeviceIdentity
		{
			DeviceId = (IsValidDeviceId(deviceId) ? deviceId : Convert.ToHexString(RandomNumberGenerator.GetBytes(8)).ToLowerInvariant()),
			SeedId = Guid.NewGuid().ToString(),
			SeedTime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds().ToString()
		};
	}

	private static Guid NameUuidFromBytes(byte[] name)
	{
		byte[] array = MD5.HashData(name);
		array[6] = (byte)((array[6] & 0xF) | 0x30);
		array[8] = (byte)((array[8] & 0x3F) | 0x80);
		Array.Reverse(array, 0, 4);
		Array.Reverse(array, 4, 2);
		Array.Reverse(array, 6, 2);
		return new Guid(array);
	}

	[CompilerGenerated]
	private MiHoYoDeviceIdentity(MiHoYoDeviceIdentity original)
	{
		Version = original.Version;
		DeviceId = original.DeviceId;
		DeviceFp = original.DeviceFp;
		SeedId = original.SeedId;
		SeedTime = original.SeedTime;
		FingerprintUpdatedAt = original.FingerprintUpdatedAt;
	}

	public MiHoYoDeviceIdentity()
	{
	}
}
