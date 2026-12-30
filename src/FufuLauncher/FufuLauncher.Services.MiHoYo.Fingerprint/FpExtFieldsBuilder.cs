using System.Collections.Generic;
using System.Linq;
using System.Text.Encodings.Web;
using System.Text.Json;
using FufuLauncher.Models.MiHoYo.Fingerprint;
using FufuLauncher.Services.Device;

namespace FufuLauncher.Services.MiHoYo.Fingerprint;

public static class FpExtFieldsBuilder
{
	public const string DeviceIdErrorCode = "error_1008005";

	public const string HostPackageName = "com.mihoyo.hyperion";

	public const string HostPackageVersion = "2.42.0";

	private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions
	{
		Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
	};

	public static ExtFields FromSnapshot(MobileDeviceSnapshot snapshot)
	{
		MobileDeviceDefinition device = snapshot.Device;
		return new ExtFields
		{
			Model = device.Model,
			ProductName = device.ProductName,
			Brand = device.Brand,
			Manufacturer = device.Manufacturer,
			Hardware = device.Hardware,
			Board = device.Board,
			DeviceType = device.DeviceType,
			DeviceInfo = device.DeviceInfo,
			OsVersion = device.OsVersion,
			SdkVersion = device.SdkVersion,
			CpuType = device.CpuType,
			Vendor = device.Vendor,
			ScreenSize = device.ScreenSize,
			BuildTime = device.BuildTime.ToString(),
			Display = device.BuildDisplay,
			BuildTags = device.BuildTags,
			BuildType = device.BuildType,
			BuildUser = device.BuildUser,
			DevId = device.DevId,
			Hostname = device.Hostname,
			PackageName = "com.mihoyo.hyperion",
			PackageVersion = "2.42.0",
			DeviceName = device.ResolvedDisplayName,
			RomCapacity = device.HeapCapMb.ToString(),
			AppMemory = device.HeapCapMb.ToString(),
			RamCapacity = device.DataTotalMb.ToString(),
			SdCapacity = device.DataTotalMb,
			RomRemain = snapshot.HeapFreeMb.ToString(),
			RamRemain = snapshot.DataFreeMb.ToString(),
			SdRemain = snapshot.SdFreeMb,
			AppInstallTimeDiff = snapshot.AppInstallTimeMs,
			AppUpdateTimeDiff = snapshot.AppInstallTimeMs,
			BatteryStatus = snapshot.BatteryPercent,
			Accelerometer = snapshot.Accelerometer,
			Gyroscope = snapshot.Gyroscope,
			Magnetometer = snapshot.Magnetometer,
			IsTablet = device.IsTablet,
			HasKeyboard = device.HasKeyboard,
			ProxyStatus = 1,
			IsRoot = 0,
			DebugStatus = 0,
			EmulatorStatus = 0,
			IsMockLocation = 0,
			IsAirMode = 0,
			RingMode = 2,
			SimState = 5,
			UiMode = "UI_MODE_TYPE_NORMAL",
			ChargeStatus = 1,
			NetworkType = "WiFi",
			Aaid = "error_1008005",
			Vaid = "error_1008005",
			Oaid = "error_1008005"
		};
	}

	public static Dictionary<string, object> BuildFiltered(MobileDeviceSnapshot snapshot, IReadOnlySet<string>? allowedKeys)
	{
		Dictionary<string, object> dictionary = ToFieldDictionary(FromSnapshot(snapshot));
		if (allowedKeys == null || allowedKeys.Count == 0)
		{
			return dictionary;
		}
		return dictionary.Where((KeyValuePair<string, object> kv) => allowedKeys.Contains(kv.Key)).ToDictionary((KeyValuePair<string, object> kv) => kv.Key, (KeyValuePair<string, object> kv) => kv.Value);
	}

	public static string BuildJson(MobileDeviceSnapshot snapshot, IReadOnlySet<string>? allowedKeys = null)
	{
		return JsonSerializer.Serialize(BuildFiltered(snapshot, allowedKeys), JsonOptions);
	}

	public static Dictionary<string, object> ToFieldDictionary(ExtFields fields)
	{
		using JsonDocument jsonDocument = JsonDocument.Parse(JsonSerializer.Serialize(fields, JsonOptions));
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		foreach (JsonProperty item in jsonDocument.RootElement.EnumerateObject())
		{
			dictionary[item.Name] = item.Value.Clone();
		}
		return dictionary;
	}
}
