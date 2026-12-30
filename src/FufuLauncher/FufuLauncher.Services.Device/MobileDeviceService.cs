using System;
using System.Globalization;

namespace FufuLauncher.Services.Device;

public sealed class MobileDeviceService
{
	private readonly long _appInstallTimeMs = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() - (long)Random.Shared.Next(2, 8) * 60000L;

	public MobileDeviceDefinition Device { get; } = MobileDeviceDefinition.Default;

	public MobileDeviceSnapshot CaptureSnapshot()
	{
		long capturedAtMs = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
		MobileDeviceSnapshot mobileDeviceSnapshot = new MobileDeviceSnapshot();
		mobileDeviceSnapshot.Device = Device;
		mobileDeviceSnapshot.CapturedAtMs = capturedAtMs;
		mobileDeviceSnapshot.BatteryPercent = Random.Shared.Next(40, 96);
		mobileDeviceSnapshot.HeapFreeMb = Random.Shared.Next(392, 492);
		mobileDeviceSnapshot.DataFreeMb = Random.Shared.Next(2164, 2589);
		mobileDeviceSnapshot.AppInstallTimeMs = _appInstallTimeMs;
		mobileDeviceSnapshot.Accelerometer = Inv(Random.Shared.NextDouble() * 0.8 - 0.4, "F7") + "x" + Inv(9.8 + Random.Shared.NextDouble() * 0.1 - 0.05, "F7") + "x" + Inv(Random.Shared.NextDouble() * 0.4, "F7");
		mobileDeviceSnapshot.Gyroscope = Inv((double)Random.Shared.Next(-6, 7) * 6.1E-05, "F7") + "x" + Inv((double)Random.Shared.Next(-6, 7) * 6.1E-05, "F7") + "x" + Inv((double)Random.Shared.Next(-6, 7) * 6.1E-05, "F7");
		mobileDeviceSnapshot.Magnetometer = Inv((double)Random.Shared.Next(-600, 601) * 0.0625, "F4") + "x" + Inv((double)Random.Shared.Next(-600, 601) * 0.0625, "F4") + "x" + Inv((double)Random.Shared.Next(-600, 601) * 0.0625, "F4");
		return mobileDeviceSnapshot;
	}

	private static string Inv(double value, string format)
	{
		return value.ToString(format, CultureInfo.InvariantCulture);
	}
}
