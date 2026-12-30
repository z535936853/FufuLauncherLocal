using System;

namespace FufuLauncher.Models.MiHoYo.Identity;

public sealed record DeviceIdentity(string DeviceId, string BbsDeviceId, string DeviceFp, string DeviceName, string SysVersion, string Model, DateTimeOffset FpLastUpdate);
