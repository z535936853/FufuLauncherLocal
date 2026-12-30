using System;
using System.Collections.Generic;

namespace FufuLauncher.Helpers;

public sealed class QuickFpsKeyPressTracker
{
	public const long DefaultStaleKeyTimeoutMs = 1500L;

	private readonly long _staleKeyTimeoutMs;

	private readonly object _lock = new object();

	private readonly Dictionary<int, long> _downKeyTicks = new Dictionary<int, long>();

	public QuickFpsKeyPressTracker(long staleKeyTimeoutMs = 1500L)
	{
		_staleKeyTimeoutMs = ((staleKeyTimeoutMs > 0) ? staleKeyTimeoutMs : 1500);
	}

	public bool TryAcceptKeyDown(int vkCode, long timestampMs)
	{
		lock (_lock)
		{
			if (_downKeyTicks.TryGetValue(vkCode, out var value) && timestampMs - value >= 0 && timestampMs - value <= _staleKeyTimeoutMs)
			{
				_downKeyTicks[vkCode] = timestampMs;
				return false;
			}
			_downKeyTicks[vkCode] = timestampMs;
			return true;
		}
	}

	public void ReleaseKey(int vkCode)
	{
		lock (_lock)
		{
			_downKeyTicks.Remove(vkCode);
		}
	}

	public void Clear()
	{
		lock (_lock)
		{
			_downKeyTicks.Clear();
		}
	}

	public static int NormalizeRawInputVirtualKey(ushort vKey, ushort makeCode, ushort flags, Func<uint, uint>? mapScanCodeToVkEx = null)
	{
		if (vKey == 0 || vKey == 255)
		{
			return 0;
		}
		bool flag = (flags & 2) != 0;
		return vKey switch
		{
			16 => (mapScanCodeToVkEx != null) ? ResolveMappedOrFallback(mapScanCodeToVkEx(makeCode), 16) : ((makeCode == 54) ? 161 : 160), 
			17 => flag ? 163 : 162, 
			18 => flag ? 165 : 164, 
			_ => vKey, 
		};
	}

	private static int ResolveMappedOrFallback(uint mapped, int fallback)
	{
		if (mapped == 0 || mapped >= 256)
		{
			return fallback;
		}
		return (int)mapped;
	}
}
