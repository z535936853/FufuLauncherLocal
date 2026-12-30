using System;
using System.ComponentModel;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using FufuLauncher.Helpers;

namespace FufuLauncher.Services.Yae;

internal sealed class YaeGameProcess : IDisposable
{
	private readonly nint _processHandle;

	private readonly nint _mainThreadHandle;

	private readonly nint _entryThreadHandle;

	private bool _disposed;

	public uint Id { get; }

	public nint MainThreadHandle { get; }

	public bool IsRunning => YaeNative.WaitForSingleObject(_processHandle, 0u) == 258;

	public YaeGameProcess(string gameExePath, string dllPath)
	{
		YaeNative.StartupInfoW lpStartupInfo = new YaeNative.StartupInfoW
		{
			cb = (uint)Marshal.SizeOf<YaeNative.StartupInfoW>()
		};
		string lpCurrentDirectory = Path.GetDirectoryName(gameExePath) ?? AppContext.BaseDirectory;
		string lpCommandLine = "\"" + gameExePath + "\"";
		if (!YaeNative.CreateProcessW(gameExePath, lpCommandLine, 0, 0, bInheritHandles: false, 4u, 0, lpCurrentDirectory, ref lpStartupInfo, out var lpProcessInformation))
		{
			throw new YaeGameCreateException(string.Format("Yae_ErrCreateProcessFailed_Format".GetLocalized(), Marshal.GetLastPInvokeErrorMessage()));
		}
		_processHandle = lpProcessInformation.hProcess;
		_mainThreadHandle = lpProcessInformation.hThread;
		Id = lpProcessInformation.dwProcessId;
		try
		{
			nint num = InjectDllAndGetBase(lpProcessInformation.hProcess, lpProcessInformation.dwProcessId, dllPath);
			nint num2 = ResolveYaeMainRva(dllPath);
			_entryThreadHandle = StartRemoteThread(lpProcessInformation.hProcess, num + num2);
		}
		catch (Exception ex)
		{
			YaeNative.TerminateProcess(_processHandle, 1u);
			CloseHandles();
			throw new YaeInjectionException(string.Format("Yae_ErrInjectFailed_Format".GetLocalized(), ex.Message), ex);
		}
	}

	public void ResumeMainThread()
	{
		YaeNative.ResumeThread(_mainThreadHandle);
	}

	public void Kill()
	{
		YaeNative.TerminateProcess(_processHandle, 0u);
	}

	public void Dispose()
	{
		if (!_disposed)
		{
			_disposed = true;
			CloseHandles();
		}
	}

	private void CloseHandles()
	{
		YaeNative.CloseHandle(_processHandle);
		YaeNative.CloseHandle(_mainThreadHandle);
		if (_entryThreadHandle != 0)
		{
			YaeNative.CloseHandle(_entryThreadHandle);
		}
	}

	private static nint InjectDllAndGetBase(nint hProcess, uint processId, string dllPath)
	{
		byte[] bytes = Encoding.Unicode.GetBytes(dllPath + "\0");
		uint num = (uint)bytes.Length;
		nint num2 = YaeNative.VirtualAllocEx(hProcess, 0, num, 12288u, 4u);
		if (num2 == 0)
		{
			throw new Win32Exception("VirtualAllocEx failed.");
		}
		try
		{
			if (!YaeNative.WriteProcessMemory(hProcess, num2, bytes, num, out var _))
			{
				throw new Win32Exception("WriteProcessMemory failed.");
			}
			nint procAddress = YaeNative.GetProcAddress(YaeNative.GetModuleHandleW("kernel32.dll"), "LoadLibraryW");
			if (procAddress == 0)
			{
				throw new Win32Exception("GetProcAddress(LoadLibraryW) failed.");
			}
			uint lpThreadId;
			nint num3 = YaeNative.CreateRemoteThread(hProcess, 0, 0u, procAddress, num2, 0u, out lpThreadId);
			if (num3 == 0)
			{
				throw new Win32Exception("CreateRemoteThread(LoadLibraryW) failed.");
			}
			try
			{
				if (YaeNative.WaitForSingleObject(num3, 10000u) != 0)
				{
					throw new Win32Exception(string.Format("Yae_ErrDllLoadTimeout_Format".GetLocalized(), dllPath));
				}
			}
			finally
			{
				YaeNative.CloseHandle(num3);
			}
		}
		finally
		{
			YaeNative.VirtualFreeEx(hProcess, num2, 0u, 32768u);
		}
		nint num4 = FindRemoteModuleBase(processId, dllPath);
		if (num4 == 0)
		{
			throw new Win32Exception(string.Format("Yae_ErrModuleNotFound_Format".GetLocalized(), dllPath));
		}
		return num4;
	}

	private static nint FindRemoteModuleBase(uint processId, string dllPath)
	{
		string text = SafeGetFullPath(dllPath);
		string fileName = Path.GetFileName(text);
		nint num;
		bool flag;
		do
		{
			num = YaeNative.CreateToolhelp32Snapshot(24u, processId);
			int lastSystemError = Marshal.GetLastSystemError();
			flag = ((lastSystemError == 0 || lastSystemError == 24) ? true : false);
		}
		while (flag && num == -1);
		if (num == -1)
		{
			return 0;
		}
		try
		{
			YaeNative.ModuleEntry32 lpme = new YaeNative.ModuleEntry32
			{
				dwSize = (uint)Marshal.SizeOf<YaeNative.ModuleEntry32>()
			};
			if (!YaeNative.Module32First(num, ref lpme))
			{
				return 0;
			}
			do
			{
				string szExePath = lpme.szExePath;
				if (!string.IsNullOrEmpty(szExePath))
				{
					string text2 = SafeGetFullPath(szExePath);
					if (string.Equals(text2, text, StringComparison.OrdinalIgnoreCase) || string.Equals(Path.GetFileName(text2), fileName, StringComparison.OrdinalIgnoreCase))
					{
						return lpme.modBaseAddr;
					}
				}
			}
			while (YaeNative.Module32Next(num, ref lpme));
		}
		finally
		{
			YaeNative.CloseHandle(num);
		}
		return 0;
	}

	private static string SafeGetFullPath(string path)
	{
		try
		{
			return Path.GetFullPath(path);
		}
		catch
		{
			return path;
		}
	}

	private static nint ResolveYaeMainRva(string dllPath)
	{
		nint num = YaeNative.LoadLibraryEx(dllPath, 0, 1u);
		if (num == 0)
		{
			throw new Win32Exception("LoadLibraryEx(DONT_RESOLVE_DLL_REFERENCES) failed.");
		}
		nint procAddress = YaeNative.GetProcAddress(num, "YaeMain");
		if (procAddress == 0)
		{
			throw new Win32Exception("GetProcAddress(YaeMain) failed.");
		}
		return procAddress - num;
	}

	private static nint StartRemoteThread(nint hProcess, nint startAddress)
	{
		uint lpThreadId;
		nint num = YaeNative.CreateRemoteThread(hProcess, 0, 0u, startAddress, 0, 0u, out lpThreadId);
		if (num == 0)
		{
			throw new Win32Exception("CreateRemoteThread(YaeMain) failed.");
		}
		return num;
	}
}
