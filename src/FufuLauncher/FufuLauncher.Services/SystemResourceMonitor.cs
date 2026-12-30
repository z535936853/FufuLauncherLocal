using System;
using System.Runtime.InteropServices;

namespace FufuLauncher.Services;

public sealed class SystemResourceMonitor
{
	private struct FileTime
	{
		public uint Low;

		public uint High;

		public ulong ToUInt64()
		{
			return ((ulong)High << 32) | Low;
		}
	}

	private struct MemoryStatus
	{
		public uint Length;

		public uint MemoryLoad;

		public ulong TotalPhysical;

		public ulong AvailablePhysical;

		public ulong TotalPageFile;

		public ulong AvailablePageFile;

		public ulong TotalVirtual;

		public ulong AvailableVirtual;

		public ulong AvailableExtendedVirtual;
	}

	private ulong _lastIdleTime;

	private ulong _lastSystemTime;

	private bool _hasCpuBaseline;

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool GetSystemTimes(out FileTime idleTime, out FileTime kernelTime, out FileTime userTime);

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool GlobalMemoryStatusEx(ref MemoryStatus buffer);

	public double? SampleCpuUsagePercent()
	{
		if (!GetSystemTimes(out var idleTime, out var kernelTime, out var userTime))
		{
			return null;
		}
		ulong num = idleTime.ToUInt64();
		ulong num2 = kernelTime.ToUInt64() + userTime.ToUInt64();
		if (!_hasCpuBaseline)
		{
			_lastIdleTime = num;
			_lastSystemTime = num2;
			_hasCpuBaseline = true;
			return null;
		}
		ulong num3 = num2 - _lastSystemTime;
		ulong num4 = num - _lastIdleTime;
		_lastIdleTime = num;
		_lastSystemTime = num2;
		if (num3 == 0L)
		{
			return null;
		}
		return Math.Clamp((double)(num3 - num4) * 100.0 / (double)num3, 0.0, 100.0);
	}

	public int GetMemoryUsagePercent()
	{
		MemoryStatus buffer = new MemoryStatus
		{
			Length = (uint)Marshal.SizeOf<MemoryStatus>()
		};
		if (!GlobalMemoryStatusEx(ref buffer))
		{
			return 0;
		}
		return (int)Math.Min(buffer.MemoryLoad, 100u);
	}

	public void ResetCpuBaseline()
	{
		_lastIdleTime = 0uL;
		_lastSystemTime = 0uL;
		_hasCpuBaseline = false;
	}
}
