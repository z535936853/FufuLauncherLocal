using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace FufuLauncher.Services.Device;

public sealed record MobileDeviceSnapshot
{
	public required MobileDeviceDefinition Device { get; init; }

	public required long CapturedAtMs { get; init; }

	public required int BatteryPercent { get; init; }

	public required int HeapFreeMb { get; init; }

	public required int DataFreeMb { get; init; }

	public required long AppInstallTimeMs { get; init; }

	public required string Accelerometer { get; init; }

	public required string Gyroscope { get; init; }

	public required string Magnetometer { get; init; }

	public int SdFreeMb => DataFreeMb - Device.SdFreeDeltaMb;

	[CompilerGenerated]
	[SetsRequiredMembers]
	private MobileDeviceSnapshot(MobileDeviceSnapshot original)
	{
		Device = original.Device;
		CapturedAtMs = original.CapturedAtMs;
		BatteryPercent = original.BatteryPercent;
		HeapFreeMb = original.HeapFreeMb;
		DataFreeMb = original.DataFreeMb;
		AppInstallTimeMs = original.AppInstallTimeMs;
		Accelerometer = original.Accelerometer;
		Gyroscope = original.Gyroscope;
		Magnetometer = original.Magnetometer;
	}

	public MobileDeviceSnapshot()
	{
	}
}
