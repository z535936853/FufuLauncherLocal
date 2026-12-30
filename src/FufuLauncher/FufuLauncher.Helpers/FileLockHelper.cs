using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;

namespace FufuLauncher.Helpers;

public static class FileLockHelper
{
	private struct RmUniqueProcess
	{
		public int ProcessId;

		public FILETIME ProcessStartTime;
	}

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	private struct RmProcessInfo
	{
		public RmUniqueProcess Process;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)]
		public string? AppName;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 64)]
		public string? ServiceShortName;

		public int ApplicationType;

		public uint AppStatus;

		public uint SessionId;

		[MarshalAs(UnmanagedType.Bool)]
		public bool Restartable;
	}

	private const int ErrorMoreData = 234;

	[DllImport("rstrtmgr.dll", CharSet = CharSet.Unicode)]
	private static extern int RmStartSession(out uint sessionHandle, int sessionFlags, string sessionKey);

	[DllImport("rstrtmgr.dll")]
	private static extern int RmEndSession(uint sessionHandle);

	[DllImport("rstrtmgr.dll", CharSet = CharSet.Unicode)]
	private static extern int RmRegisterResources(uint sessionHandle, uint fileCount, string[] fileNames, uint applicationCount, [In] RmUniqueProcess[]? applications, uint serviceCount, string[]? serviceNames);

	[DllImport("rstrtmgr.dll")]
	private static extern int RmGetList(uint sessionHandle, out uint processInfoNeeded, ref uint processInfoCount, [In][Out] RmProcessInfo[]? processInfo, out uint rebootReasons);

	public static bool IsFileLocked(string filePath)
	{
		if (string.IsNullOrEmpty(filePath) || !File.Exists(filePath))
		{
			return false;
		}
		try
		{
			using (new FileStream(filePath, FileMode.Open, FileAccess.ReadWrite, FileShare.None))
			{
				return false;
			}
		}
		catch (IOException)
		{
			return true;
		}
		catch (Exception)
		{
			return false;
		}
	}

	public static string? FindLockedFile(params string?[] filePaths)
	{
		foreach (string text in filePaths)
		{
			if (!string.IsNullOrEmpty(text) && IsFileLocked(text))
			{
				return text;
			}
		}
		return null;
	}

	public static string? FindLockedFileInDirectory(string? directoryPath)
	{
		if (string.IsNullOrEmpty(directoryPath) || !Directory.Exists(directoryPath))
		{
			return null;
		}
		try
		{
			string[] files = Directory.GetFiles(directoryPath, "*", SearchOption.AllDirectories);
			foreach (string text in files)
			{
				if (IsFileLocked(text))
				{
					return text;
				}
			}
		}
		catch (Exception)
		{
		}
		return null;
	}

	public static IReadOnlyList<FileLockOwner> FindFileUsers(string? filePath)
	{
		if (string.IsNullOrWhiteSpace(filePath))
		{
			return Array.Empty<FileLockOwner>();
		}
		int num = RmStartSession(out var sessionHandle, 0, Guid.NewGuid().ToString("N").Substring(0, 24));
		if (num != 0)
		{
			throw new Win32Exception(num);
		}
		try
		{
			num = RmRegisterResources(sessionHandle, 1u, new string[1] { filePath }, 0u, null, 0u, null);
			if (num != 0)
			{
				throw new Win32Exception(num);
			}
			List<FileLockOwner> list = new List<FileLockOwner>();
			uint processInfoNeeded = 0u;
			do
			{
				RmProcessInfo[] array = ((processInfoNeeded == 0) ? null : new RmProcessInfo[processInfoNeeded]);
				uint processInfoCount = processInfoNeeded;
				num = RmGetList(sessionHandle, out processInfoNeeded, ref processInfoCount, array, out var _);
				switch (num)
				{
				case 234:
					continue;
				default:
					throw new Win32Exception(num);
				case 0:
					if (array != null)
					{
						for (int i = 0; i < processInfoCount && i < array.Length; i++)
						{
							int processId = array[i].Process.ProcessId;
							list.Add(new FileLockOwner(processId, ResolveProcessName(processId, array[i].AppName)));
						}
					}
					break;
				}
				break;
			}
			while (processInfoNeeded != 0);
			return list.DistinctBy((FileLockOwner owner) => owner.ProcessId).ToArray();
		}
		finally
		{
			RmEndSession(sessionHandle);
		}
	}

	public static string? DescribeFileUsers(string? filePath)
	{
		try
		{
			IReadOnlyList<FileLockOwner> readOnlyList = FindFileUsers(filePath);
			return (readOnlyList.Count == 0) ? null : string.Join(", ", readOnlyList.Select((FileLockOwner owner) => $"{owner.ProcessName} (PID {owner.ProcessId})"));
		}
		catch (Exception)
		{
			return null;
		}
	}

	private static string ResolveProcessName(int processId, string? appName)
	{
		if (!string.IsNullOrWhiteSpace(appName))
		{
			return appName;
		}
		try
		{
			using Process process = Process.GetProcessById(processId);
			return process.ProcessName;
		}
		catch
		{
			return $"PID {processId}";
		}
	}

	public static string GetLockedFileTitle()
	{
		return "Plugin_FileLocked_Title".GetLocalized();
	}

	public static string GetLockedFileMessage(string lockedFilePath)
	{
		return string.Format("Plugin_FileLocked_Content".GetLocalized(), Path.GetFileName(lockedFilePath));
	}
}
