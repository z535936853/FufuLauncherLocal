using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using FufuLauncher.Helpers;

namespace FufuLauncher.Services;

public class LauncherService : ILauncherService
{
	private const string DllName = "Launcher.dll";

	public static bool IsLauncherDllLoaded { get; private set; }

	public static LauncherDllLoadError DllLoadError { get; private set; }

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern nint LoadLibrary(string lpFileName);

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern bool SetDllDirectory(string lpPathName);

	static LauncherService()
	{
		try
		{
			string obj = (Environment.CurrentDirectory = AppContext.BaseDirectory);
			SetDllDirectory(obj);
			string text = Path.Combine(obj, "Launcher.dll");
			if (!File.Exists(text))
			{
				IsLauncherDllLoaded = false;
				DllLoadError = LauncherDllLoadError.FileNotFound;
			}
			else if (LoadLibrary(text) == IntPtr.Zero)
			{
				Marshal.GetLastWin32Error();
				IsLauncherDllLoaded = false;
				DllLoadError = LauncherDllLoadError.LoadFailed;
			}
			else
			{
				IsLauncherDllLoaded = true;
				DllLoadError = LauncherDllLoadError.None;
			}
		}
		catch (Exception)
		{
			IsLauncherDllLoaded = false;
			DllLoadError = LauncherDllLoadError.Exception;
		}
	}

	[DllImport("Launcher.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Unicode)]
	[return: MarshalAs(UnmanagedType.I1)]
	private static extern bool ValidateGamePathInternal([MarshalAs(UnmanagedType.LPWStr)] string gamePath);

	[DllImport("Launcher.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Unicode)]
	[return: MarshalAs(UnmanagedType.I1)]
	private static extern bool ValidateDllPathInternal([MarshalAs(UnmanagedType.LPWStr)] string dllPath);

	[DllImport("Launcher.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Unicode)]
	private static extern int LaunchGameAndInject([MarshalAs(UnmanagedType.LPWStr)] string gamePath, [MarshalAs(UnmanagedType.LPWStr)] string dllPath, [MarshalAs(UnmanagedType.LPWStr)] string commandLineArgs, [MarshalAs(UnmanagedType.LPWStr)] StringBuilder errorMessage, int errorMessageSize);

	[DllImport("Launcher.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Unicode)]
	private static extern int GetDefaultDllPath([MarshalAs(UnmanagedType.LPWStr)] StringBuilder dllPath, int dllPathSize);

	[DllImport("Launcher.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Unicode)]
	private static extern void UpdateConfig([MarshalAs(UnmanagedType.LPWStr)] string gamePath, int hideQuestBanner, int disableDamageText, int useTouchScreen, int disableEventCameraMove, int removeTeamProgress, int redirectCombineEntry, int resin106, int resin201, int resin107009, int resin107012, int resin220007);

	public bool ValidateGamePath(string gamePath)
	{
		if (!IsLauncherDllLoaded)
		{
			return false;
		}
		return ValidateGamePathInternal(gamePath);
	}

	public bool ValidateDllPath(string dllPath)
	{
		if (!IsLauncherDllLoaded)
		{
			return false;
		}
		return ValidateDllPathInternal(dllPath);
	}

	public int LaunchGameAndInject(string gamePath, string dllPath, string commandLineArgs, out string errorMessage, out int processId)
	{
		if (!IsLauncherDllLoaded)
		{
			errorMessage = ((DllLoadError == LauncherDllLoadError.FileNotFound) ? "Launcher_DllNotFound".GetLocalized() : "Launcher_DllNotLoaded".GetLocalized());
			processId = 0;
			return -1;
		}
		StringBuilder stringBuilder = new StringBuilder(1024);
		int num = LaunchGameAndInject(gamePath, dllPath ?? "", commandLineArgs ?? "", stringBuilder, stringBuilder.Capacity);
		errorMessage = stringBuilder.ToString();
		if (num == 0 && int.TryParse(errorMessage, out var result))
		{
			processId = result;
			errorMessage = "";
			return num;
		}
		processId = 0;
		return num;
	}

	public string GetDefaultDllPath()
	{
		if (!IsLauncherDllLoaded)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder(1024);
		if (GetDefaultDllPath(stringBuilder, stringBuilder.Capacity) != 0)
		{
			return string.Empty;
		}
		return stringBuilder.ToString();
	}

	public void UpdateConfig(string gamePath, bool hideQuestBanner, bool disableDamageText, bool useTouchScreen, bool disableEventCameraMove, bool removeTeamProgress, bool redirectCombineEntry, bool resin106, bool resin201, bool resin107009, bool resin107012, bool resin220007)
	{
		if (IsLauncherDllLoaded)
		{
			UpdateConfig(gamePath ?? "", hideQuestBanner ? 1 : 0, disableDamageText ? 1 : 0, useTouchScreen ? 1 : 0, disableEventCameraMove ? 1 : 0, removeTeamProgress ? 1 : 0, redirectCombineEntry ? 1 : 0, resin106 ? 1 : 0, resin201 ? 1 : 0, resin107009 ? 1 : 0, resin107012 ? 1 : 0, resin220007 ? 1 : 0);
		}
	}
}
