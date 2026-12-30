using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;

namespace FufuLauncher.Helpers;

public static class GameProcessHelper
{
	private const int ErrorAccessDenied = 5;

	public static async Task<bool> IsGameRunningAsync()
	{
		try
		{
			foreach (string item in await GameExeManager.GetExeNamesAsync().ConfigureAwait(continueOnCapturedContext: false))
			{
				if (HasRunningProcess(Path.GetFileNameWithoutExtension(item)))
				{
					return true;
				}
			}
		}
		catch (Exception)
		{
		}
		return false;
	}

	public static bool HasRunningProcess(string? processName)
	{
		if (string.IsNullOrWhiteSpace(processName))
		{
			return false;
		}
		Process[] processesByName = Process.GetProcessesByName(processName);
		bool flag = false;
		Process[] array = processesByName;
		foreach (Process process in array)
		{
			using (process)
			{
				if (!flag && IsProcessAlive(() => process.HasExited))
				{
					flag = true;
				}
			}
		}
		return flag;
	}

	internal static bool IsProcessAlive(Func<bool> hasExitedProbe)
	{
		try
		{
			return !hasExitedProbe();
		}
		catch (Win32Exception ex) when (ex.NativeErrorCode == 5)
		{
			return true;
		}
		catch (InvalidOperationException)
		{
			return false;
		}
		catch (Win32Exception)
		{
			return false;
		}
	}
}
