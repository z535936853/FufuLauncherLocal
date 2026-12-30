using System;
using System.Runtime.InteropServices;
using System.Threading;

namespace FufuLauncher.Services;

public static class MemoryOptimizationService
{
	private sealed class LowLevelHookLease : IDisposable
	{
		private int _disposed;

		public void Dispose()
		{
			if (Interlocked.Exchange(ref _disposed, 1) == 0)
			{
				Interlocked.Decrement(ref _activeLowLevelHookCount);
			}
		}
	}

	public const string IsEnabledSettingKey = "IsMemoryReleaseEnabled";

	private static int _activeLowLevelHookCount;

	public static bool HasActiveLowLevelHook => Volatile.Read(in _activeLowLevelHookCount) > 0;

	public static IDisposable RegisterActiveLowLevelHook()
	{
		Interlocked.Increment(ref _activeLowLevelHookCount);
		return new LowLevelHookLease();
	}

	[DllImport("kernel32.dll")]
	private static extern bool SetProcessWorkingSetSize(nint process, int minimumWorkingSetSize, int maximumWorkingSetSize);

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern nint GetCurrentProcess();

	public static void FlushMemory()
	{
		if (Environment.OSVersion.Platform != PlatformID.Win32NT)
		{
			return;
		}
		try
		{
			if (HasActiveLowLevelHook)
			{
				GC.Collect(2, GCCollectionMode.Optimized, blocking: false, compacting: false);
				return;
			}
			GC.Collect(2, GCCollectionMode.Aggressive, blocking: true, compacting: true);
			GC.WaitForPendingFinalizers();
			GC.Collect(0, GCCollectionMode.Forced, blocking: true);
			SetProcessWorkingSetSize(GetCurrentProcess(), -1, -1);
		}
		catch (Exception)
		{
		}
	}
}
