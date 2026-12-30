using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using FufuLauncher.Helpers;

namespace FufuLauncher.Services.Backpack;

internal static class GameLaunchService
{
	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	private struct STARTUPINFOW
	{
		public uint cb;

		public nint lpReserved;

		public nint lpDesktop;

		public nint lpTitle;

		public uint dwX;

		public uint dwY;

		public uint dwXSize;

		public uint dwYSize;

		public uint dwXCountChars;

		public uint dwYCountChars;

		public uint dwFillAttribute;

		public uint dwFlags;

		public ushort wShowWindow;

		public ushort cbReserved2;

		public nint lpReserved2;

		public nint hStdInput;

		public nint hStdOutput;

		public nint hStdError;
	}

	private struct PROCESS_INFORMATION
	{
		public nint hProcess;

		public nint hThread;

		public uint dwProcessId;

		public uint dwThreadId;
	}

	private static class NativeMethods
	{
		[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		[return: MarshalAs(UnmanagedType.Bool)]
		public static extern bool CreateProcessW(string? lpApplicationName, string lpCommandLine, nint lpProcessAttributes, nint lpThreadAttributes, [MarshalAs(UnmanagedType.Bool)] bool bInheritHandles, uint dwCreationFlags, nint lpEnvironment, string? lpCurrentDirectory, ref STARTUPINFOW lpStartupInfo, out PROCESS_INFORMATION lpProcessInformation);

		[DllImport("kernel32.dll")]
		public static extern uint ResumeThread(nint hThread);

		[DllImport("kernel32.dll")]
		[return: MarshalAs(UnmanagedType.Bool)]
		public static extern bool TerminateProcess(nint hProcess, uint uExitCode);

		[DllImport("kernel32.dll")]
		[return: MarshalAs(UnmanagedType.Bool)]
		public static extern bool CloseHandle(nint hObject);

		[DllImport("kernel32.dll")]
		public static extern nint VirtualAllocEx(nint hProcess, nint lpAddress, nuint dwSize, uint flAllocationType, uint flProtect);

		[DllImport("kernel32.dll")]
		[return: MarshalAs(UnmanagedType.Bool)]
		public static extern bool VirtualFreeEx(nint hProcess, nint lpAddress, nuint dwSize, uint dwFreeType);

		[DllImport("kernel32.dll")]
		[return: MarshalAs(UnmanagedType.Bool)]
		public static extern bool WriteProcessMemory(nint hProcess, nint lpBaseAddress, byte[] lpBuffer, nuint nSize, out nuint lpNumberOfBytesWritten);

		[DllImport("kernel32.dll")]
		public static extern nint CreateRemoteThread(nint hProcess, nint lpThreadAttributes, nuint dwStackSize, nint lpStartAddress, nint lpParameter, uint dwCreationFlags, out uint lpThreadId);

		[DllImport("kernel32.dll")]
		public static extern uint WaitForSingleObject(nint hHandle, uint dwMilliseconds);

		[DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
		public static extern nint GetModuleHandleW(string lpModuleName);

		[DllImport("kernel32.dll", CharSet = CharSet.Ansi)]
		public static extern nint GetProcAddress(nint hModule, string lpProcName);

		[DllImport("kernel32.dll")]
		[return: MarshalAs(UnmanagedType.Bool)]
		public static extern bool GetExitCodeThread(nint hThread, out uint lpExitCode);
	}

	private const string DllFileName = "backpack.dll";

	public static bool IsGameRunning()
	{
		return Process.GetProcessesByName("YuanShen").Length != 0;
	}

	public static string? GetDllPath()
	{
		string text = Path.Combine(AppContext.BaseDirectory, "modules", "backpack.dll");
		if (!File.Exists(text))
		{
			return null;
		}
		return text;
	}

	public static async Task<int> LaunchAsync(string gameExePath)
	{
		if (RuntimeInformation.ProcessArchitecture != Architecture.X64)
		{
			throw new PlatformNotSupportedException("Backpack_ErrX64Required".GetLocalized());
		}
		string text = GetDllPath() ?? throw new FileNotFoundException("Backpack_ErrDllMissing".GetLocalized());
		string text2 = Path.GetDirectoryName(gameExePath) ?? AppContext.BaseDirectory;
		string cfgFile = Path.Combine(Path.GetTempPath(), $"BackpackViewer_{Guid.NewGuid():N}.tmp");
		string text3 = Environment.ProcessPath ?? throw new InvalidOperationException("Backpack_ErrNoProcessPath".GetLocalized());
		File.WriteAllLines(cfgFile, new string[5]
		{
			gameExePath,
			text,
			text2,
			string.Empty,
			"0"
		});
		ProcessStartInfo psi = new ProcessStartInfo
		{
			FileName = text3,
			Arguments = "--backpack-elevated-inject \"" + cfgFile + "\"",
			UseShellExecute = true,
			Verb = "runas",
			WorkingDirectory = Path.GetDirectoryName(text3)
		};
		return await Task.Run(delegate
		{
			Process process;
			try
			{
				process = Process.Start(psi);
			}
			catch (Win32Exception ex) when (ex.NativeErrorCode == 1223)
			{
				TryDelete(cfgFile);
				throw new InvalidOperationException("Backpack_ErrElevationCancelled".GetLocalized());
			}
			if (process == null)
			{
				TryDelete(cfgFile);
				throw new InvalidOperationException("Backpack_ErrHelperStartFailed".GetLocalized());
			}
			using (process)
			{
				process.WaitForExit();
				int exitCode = process.ExitCode;
				if (exitCode != 0)
				{
					TryDelete(cfgFile);
					throw new InvalidOperationException(exitCode switch
					{
						1 => "Backpack_ErrInvalidConfig".GetLocalized(), 
						2 => "Backpack_ErrGameCreateFailed".GetLocalized(), 
						3 => "Backpack_ErrDllInjFailed".GetLocalized(), 
						_ => string.Format("Backpack_ErrHelperExitCode".GetLocalized(), exitCode), 
					});
				}
				int result = 0;
				try
				{
					int.TryParse(File.ReadAllText(cfgFile).Trim(), out result);
				}
				catch
				{
				}
				TryDelete(cfgFile);
				return result;
			}
		});
	}

	public static int RunElevatedInjection(string configFile)
	{
		try
		{
			if (!File.Exists(configFile))
			{
				return 1;
			}
			string[] array = File.ReadAllLines(configFile);
			if (array.Length < 5)
			{
				return 1;
			}
			string text = array[0];
			string text2 = array[1];
			string lpCurrentDirectory = array[2];
			string text3 = array[3];
			int result;
			int num = (int.TryParse(array[4], out result) ? result : 0);
			List<string> list = new List<string>();
			for (int i = 0; i < num && 5 + i < array.Length; i++)
			{
				if (File.Exists(array[5 + i]))
				{
					list.Add(array[5 + i]);
				}
			}
			string lpCommandLine = (string.IsNullOrEmpty(text3) ? ("\"" + text + "\"") : ("\"" + text + "\" " + text3));
			STARTUPINFOW lpStartupInfo = new STARTUPINFOW
			{
				cb = (uint)Marshal.SizeOf<STARTUPINFOW>()
			};
			if (!NativeMethods.CreateProcessW(text, lpCommandLine, 0, 0, bInheritHandles: false, 4u, 0, lpCurrentDirectory, ref lpStartupInfo, out var lpProcessInformation))
			{
				return 2;
			}
			if (!string.IsNullOrEmpty(text2) && !InjectDll(lpProcessInformation.hProcess, text2))
			{
				NativeMethods.TerminateProcess(lpProcessInformation.hProcess, 1u);
				NativeMethods.CloseHandle(lpProcessInformation.hThread);
				NativeMethods.CloseHandle(lpProcessInformation.hProcess);
				return 3;
			}
			foreach (string item in list)
			{
				InjectDll(lpProcessInformation.hProcess, item);
			}
			NativeMethods.ResumeThread(lpProcessInformation.hThread);
			NativeMethods.CloseHandle(lpProcessInformation.hThread);
			File.WriteAllText(configFile, lpProcessInformation.dwProcessId.ToString());
			NativeMethods.CloseHandle(lpProcessInformation.hProcess);
			return 0;
		}
		catch
		{
			return 99;
		}
	}

	private static void TryDelete(string path)
	{
		try
		{
			File.Delete(path);
		}
		catch
		{
		}
	}

	private static bool InjectDll(nint hProcess, string dllPath)
	{
		byte[] bytes = Encoding.Unicode.GetBytes(dllPath + "\0");
		nint num = NativeMethods.VirtualAllocEx(hProcess, 0, (nuint)bytes.Length, 12288u, 4u);
		if (num == 0)
		{
			return false;
		}
		if (!NativeMethods.WriteProcessMemory(hProcess, num, bytes, (nuint)bytes.Length, out var _))
		{
			NativeMethods.VirtualFreeEx(hProcess, num, 0u, 32768u);
			return false;
		}
		nint procAddress = NativeMethods.GetProcAddress(NativeMethods.GetModuleHandleW("kernel32.dll"), "LoadLibraryW");
		if (procAddress == 0)
		{
			NativeMethods.VirtualFreeEx(hProcess, num, 0u, 32768u);
			return false;
		}
		uint lpThreadId;
		nint num2 = NativeMethods.CreateRemoteThread(hProcess, 0, 0u, procAddress, num, 0u, out lpThreadId);
		if (num2 == 0)
		{
			NativeMethods.VirtualFreeEx(hProcess, num, 0u, 32768u);
			return false;
		}
		NativeMethods.WaitForSingleObject(num2, 10000u);
		NativeMethods.GetExitCodeThread(num2, out var lpExitCode);
		NativeMethods.CloseHandle(num2);
		NativeMethods.VirtualFreeEx(hProcess, num, 0u, 32768u);
		return lpExitCode != 0;
	}
}
