using System;
using Microsoft.Win32;

namespace FufuLauncher.Helpers;

public static class StartupManager
{
	public const string RegistryValueName = "FufuLauncher.Local";

	private const string RunKeyPath = "Software\\Microsoft\\Windows\\CurrentVersion\\Run";

	private const string ApprovedKeyPath = "Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\StartupApproved\\Run";

	public static bool IsRegistered()
	{
		try
		{
			using RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Run");
			return registryKey?.GetValue("FufuLauncher.Local") is string value && !string.IsNullOrWhiteSpace(value);
		}
		catch (Exception)
		{
			return false;
		}
	}

	public static bool TryApply(bool enabled, out string? errorMessage)
	{
		errorMessage = null;
		try
		{
			using RegistryKey registryKey = OpenRunKey(writable: true);
			if (registryKey == null)
			{
				errorMessage = "Startup_ErrOpenRegistryKey".GetLocalized();
				return false;
			}
			if (enabled)
			{
				string text = BuildCommand();
				if (text == null)
				{
					errorMessage = "Startup_ErrProcessPathUnavailable".GetLocalized();
					return false;
				}
				registryKey.SetValue("FufuLauncher.Local", text, RegistryValueKind.String);
				ClearTaskManagerDisabledFlag();
			}
			else
			{
				registryKey.DeleteValue("FufuLauncher.Local", throwOnMissingValue: false);
			}
			return true;
		}
		catch (Exception ex)
		{
			errorMessage = ex.Message;
			return false;
		}
	}

	public static bool ResolveEnabledState(bool requestedEnabled)
	{
		if (IsDisabledByTaskManager())
		{
			return false;
		}
		if (IsRegistered())
		{
			RefreshExecutablePath();
			return true;
		}
		string errorMessage;
		if (requestedEnabled)
		{
			return TryApply(enabled: true, out errorMessage);
		}
		return false;
	}

	private static void RefreshExecutablePath()
	{
		try
		{
			string text = BuildCommand();
			if (text == null)
			{
				return;
			}
			using RegistryKey registryKey = OpenRunKey(writable: true);
			if (registryKey?.GetValue("FufuLauncher.Local") is string)
			{
				registryKey.SetValue("FufuLauncher.Local", text, RegistryValueKind.String);
			}
		}
		catch (Exception)
		{
		}
	}

	private static RegistryKey? OpenRunKey(bool writable)
	{
		RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Run", writable);
		if (registryKey == null)
		{
			if (!writable)
			{
				return null;
			}
			registryKey = Registry.CurrentUser.CreateSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Run", writable: true);
		}
		return registryKey;
	}

	private static string? BuildCommand()
	{
		string processPath = Environment.ProcessPath;
		if (!string.IsNullOrEmpty(processPath))
		{
			return "\"" + processPath + "\"";
		}
		return null;
	}

	private static bool IsDisabledByTaskManager()
	{
		try
		{
			using RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\StartupApproved\\Run");
			if (!(registryKey?.GetValue("FufuLauncher.Local") is byte[] array) || array.Length == 0)
			{
				return false;
			}
			return (array[0] & 1) != 0;
		}
		catch (Exception)
		{
			return false;
		}
	}

	private static void ClearTaskManagerDisabledFlag()
	{
		try
		{
			using RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\StartupApproved\\Run", writable: true);
			registryKey?.DeleteValue("FufuLauncher.Local", throwOnMissingValue: false);
		}
		catch (Exception)
		{
		}
	}
}
