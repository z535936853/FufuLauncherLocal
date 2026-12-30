using System;
using System.Collections.Generic;
using System.Linq;
using System.Management;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Security.Principal;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Win32;

namespace FufuLauncher.Helpers;

public static class SystemEnvironmentHelper
{
	private enum TOKEN_INFORMATION_CLASS
	{
		TokenElevationType = 18
	}

	private enum TOKEN_ELEVATION_TYPE
	{
		TokenElevationTypeFull = 2
	}

	private static readonly string[] InvalidValues = new string[5] { "To Be Filled By O.E.M.", "System Serial Number", "Default string", "None", "N/A" };

	private static readonly string[] KnownFamilies = new string[13]
	{
		"RTX", "GTX", "Quadro", "Tesla", "Radeon Pro", "RX", "Pro", "Arc", "Iris Xe", "Iris",
		"UHD", "HD", "Xe"
	};

	private static readonly Regex NvidiaSeriesRegex = new Regex("(?:RTX|GTX|Quadro|Tesla)\\s+(\\d{4})", RegexOptions.IgnoreCase | RegexOptions.Compiled);

	private static readonly Regex AmdRxSeriesRegex = new Regex("RX\\s+(\\d{4})", RegexOptions.IgnoreCase | RegexOptions.Compiled);

	private static readonly Regex IntelArcSeriesRegex = new Regex("Arc\\s+(A\\d{3})", RegexOptions.IgnoreCase | RegexOptions.Compiled);

	private static readonly Regex IntelUhdSeriesRegex = new Regex("(?:UHD|HD)\\s*(?:Graphics\\s*)?(\\d{3,4})", RegexOptions.IgnoreCase | RegexOptions.Compiled);

	[DllImport("advapi32.dll", SetLastError = true)]
	private static extern bool OpenProcessToken(nint ProcessHandle, uint DesiredAccess, out nint TokenHandle);

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern nint GetCurrentProcess();

	[DllImport("advapi32.dll", SetLastError = true)]
	private static extern bool GetTokenInformation(nint TokenHandle, TOKEN_INFORMATION_CLASS TokenInformationClass, nint TokenInformation, uint TokenInformationLength, out uint ReturnLength);

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool CloseHandle(nint hObject);

	public static bool IsRunningAsAdministrator()
	{
		try
		{
			using WindowsIdentity ntIdentity = WindowsIdentity.GetCurrent();
			return new WindowsPrincipal(ntIdentity).IsInRole(WindowsBuiltInRole.Administrator);
		}
		catch
		{
			return false;
		}
	}

	public static bool IsUacElevatedWithConsent()
	{
		try
		{
			if (!IsRunningAsAdministrator())
			{
				return false;
			}
			if (OpenProcessToken(GetCurrentProcess(), 8u, out var TokenHandle))
			{
				int num = Marshal.SizeOf(typeof(int));
				nint num2 = Marshal.AllocHGlobal(num);
				try
				{
					if (GetTokenInformation(TokenHandle, TOKEN_INFORMATION_CLASS.TokenElevationType, num2, (uint)num, out var _))
					{
						return Marshal.ReadInt32(num2) == 2;
					}
				}
				finally
				{
					Marshal.FreeHGlobal(num2);
					if (TokenHandle != IntPtr.Zero)
					{
						CloseHandle(TokenHandle);
					}
				}
			}
		}
		catch
		{
		}
		return false;
	}

	public static bool IsVCRedistInstalled()
	{
		try
		{
			using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\VisualStudio\\14.0\\VC\\Runtimes\\x64"))
			{
				if (registryKey != null && registryKey.GetValue("Installed") is int num && num == 1)
				{
					return true;
				}
			}
			using RegistryKey registryKey2 = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\VisualStudio\\14.0\\VC\\Runtimes\\x86");
			if (registryKey2 != null && registryKey2.GetValue("Installed") is int num2 && num2 == 1)
			{
				return true;
			}
		}
		catch
		{
		}
		return false;
	}

	public static string GetHwid()
	{
		try
		{
			string text = WmiQuery("Win32_Processor", "ProcessorId");
			string text2 = WmiQuery("Win32_BaseBoard", "SerialNumber");
			string text3 = WmiQuery("Win32_BIOS", "SerialNumber");
			string systemDiskSerial = GetSystemDiskSerial();
			List<string> list = new string[4] { text, text2, text3, systemDiskSerial }.Where((string value) => !string.IsNullOrWhiteSpace(value) && !InvalidValues.Contains<string>(value, StringComparer.OrdinalIgnoreCase)).ToList();
			if (list.Count == 0)
			{
				return "Unknown";
			}
			string s = string.Join("|", list);
			using SHA256 sHA = SHA256.Create();
			return BitConverter.ToString(sHA.ComputeHash(Encoding.UTF8.GetBytes(s))).Replace("-", "").Substring(0, 32);
		}
		catch
		{
			return "Unknown";
		}
	}

	private static string WmiQuery(string wmiClass, string property)
	{
		try
		{
			using ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("SELECT " + property + " FROM " + wmiClass);
			foreach (ManagementBaseObject item in managementObjectSearcher.Get())
			{
				string text = item[property]?.ToString()?.Trim();
				if (!string.IsNullOrWhiteSpace(text))
				{
					return text;
				}
			}
		}
		catch
		{
		}
		return string.Empty;
	}

	private static string GetSystemDiskSerial()
	{
		try
		{
			string text = Environment.GetEnvironmentVariable("SystemDrive") ?? "C:";
			using ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("ASSOCIATORS OF {Win32_LogicalDisk.DeviceID='" + text + "'} WHERE AssocClass=Win32_LogicalDiskToPartition");
			foreach (ManagementBaseObject item in managementObjectSearcher.Get())
			{
				Match match = Regex.Match(item["DeviceID"]?.ToString() ?? "", "Disk #(\\d+)");
				if (!match.Success)
				{
					continue;
				}
				string value = match.Groups[1].Value;
				using ManagementObjectSearcher managementObjectSearcher2 = new ManagementObjectSearcher("SELECT SerialNumber FROM Win32_DiskDrive WHERE Index=" + value);
				foreach (ManagementBaseObject item2 in managementObjectSearcher2.Get())
				{
					string text2 = item2["SerialNumber"]?.ToString()?.Trim();
					if (!string.IsNullOrWhiteSpace(text2))
					{
						return text2;
					}
				}
			}
		}
		catch
		{
		}
		return string.Empty;
	}

	public static string GetGpuName()
	{
		try
		{
			string text = string.Empty;
			using (ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("select Name from Win32_VideoController"))
			{
				foreach (ManagementBaseObject item in managementObjectSearcher.Get())
				{
					string text2 = item["Name"]?.ToString()?.Trim() ?? string.Empty;
					if (!string.IsNullOrEmpty(text2))
					{
						if (string.IsNullOrEmpty(text))
						{
							text = text2;
						}
						if (text2.Contains("NVIDIA", StringComparison.OrdinalIgnoreCase) || text2.Contains("AMD", StringComparison.OrdinalIgnoreCase))
						{
							return text2;
						}
					}
				}
			}
			return string.IsNullOrEmpty(text) ? "Unknown" : text;
		}
		catch
		{
			return "Unknown";
		}
	}

	public static string GetGpuVendor()
	{
		string gpuName = GetGpuName();
		if (string.IsNullOrEmpty(gpuName) || gpuName == "Unknown")
		{
			return "Unknown";
		}
		if (gpuName.Contains("NVIDIA", StringComparison.OrdinalIgnoreCase))
		{
			return "NVIDIA";
		}
		if (gpuName.Contains("AMD", StringComparison.OrdinalIgnoreCase) || gpuName.Contains("Radeon", StringComparison.OrdinalIgnoreCase))
		{
			return "AMD";
		}
		if (gpuName.Contains("Intel", StringComparison.OrdinalIgnoreCase))
		{
			return "Intel";
		}
		return "Unknown";
	}

	public static GpuInfo GetGpuInfo()
	{
		string gpuName = GetGpuName();
		string gpuVendor = GetGpuVendor();
		return new GpuInfo(gpuName, gpuVendor, ParseFamily(gpuName), ParseSeries(gpuName));
	}

	private static string ParseFamily(string name)
	{
		if (string.IsNullOrEmpty(name) || name == "Unknown")
		{
			return "Unknown";
		}
		string[] knownFamilies = KnownFamilies;
		foreach (string text in knownFamilies)
		{
			if (name.Contains(text, StringComparison.OrdinalIgnoreCase))
			{
				if (text.Equals("Radeon Pro", StringComparison.OrdinalIgnoreCase))
				{
					return "Pro";
				}
				if (text.Equals("Iris Xe", StringComparison.OrdinalIgnoreCase))
				{
					return "Iris";
				}
				return text;
			}
		}
		return "Unknown";
	}

	private static string ParseSeries(string name)
	{
		if (string.IsNullOrEmpty(name))
		{
			return string.Empty;
		}
		Match match = NvidiaSeriesRegex.Match(name);
		if (match.Success)
		{
			return match.Groups[1].Value.Substring(0, 2);
		}
		match = AmdRxSeriesRegex.Match(name);
		if (match.Success)
		{
			return match.Groups[1].Value.Substring(0, 1) + "000";
		}
		match = IntelArcSeriesRegex.Match(name);
		if (match.Success)
		{
			return match.Groups[1].Value;
		}
		match = IntelUhdSeriesRegex.Match(name);
		if (match.Success)
		{
			return match.Groups[1].Value;
		}
		return string.Empty;
	}

	public static string GetCpuName()
	{
		try
		{
			using ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("select Name from Win32_Processor");
			foreach (ManagementBaseObject item in managementObjectSearcher.Get())
			{
				string text = item["Name"]?.ToString()?.Trim();
				if (!string.IsNullOrWhiteSpace(text))
				{
					return text;
				}
			}
		}
		catch
		{
		}
		return "Unknown";
	}

	public static long GetTotalMemoryGB()
	{
		try
		{
			long num = 0L;
			using (ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("select Capacity from Win32_PhysicalMemory"))
			{
				foreach (ManagementBaseObject item in managementObjectSearcher.Get())
				{
					if (long.TryParse(item["Capacity"]?.ToString(), out var result))
					{
						num += result;
					}
				}
			}
			return (num > 0) ? (num / 1073741824) : 0;
		}
		catch
		{
			return 0L;
		}
	}

	public static string GetOsVersion()
	{
		try
		{
			return RuntimeInformation.OSDescription;
		}
		catch
		{
			return "Unknown";
		}
	}
}
