using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Management;
using System.Net.Http;
using System.Net.NetworkInformation;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using FufuLauncher.Helpers;
using FufuLauncher.Models;

namespace FufuLauncher.Services;

public class SystemDiagnosticsService
{
	private struct DEVMODE
	{
		private const int CCHDEVICENAME = 32;

		private const int CCHFORMNAME = 32;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
		public string dmDeviceName;

		public short dmSpecVersion;

		public short dmDriverVersion;

		public short dmSize;

		public short dmDriverExtra;

		public int dmFields;

		public int dmPositionX;

		public int dmPositionY;

		public int dmDisplayOrientation;

		public int dmDisplayFixedOutput;

		public short dmColor;

		public short dmDuplex;

		public short dmYResolution;

		public short dmTTOption;

		public short dmCollate;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
		public string dmFormName;

		public short dmLogPixels;

		public int dmBitsPerPel;

		public int dmPelsWidth;

		public int dmPelsHeight;

		public int dmDisplayFlags;

		public int dmDisplayFrequency;

		public int dmICMMethod;

		public int dmICMIntent;

		public int dmMediaType;

		public int dmDitherType;

		public int dmReserved1;

		public int dmReserved2;

		public int dmPanningWidth;

		public int dmPanningHeight;
	}

	[DllImport("user32.dll")]
	private static extern bool EnumDisplaySettings(string deviceName, int modeNum, ref DEVMODE devMode);

	public async Task<SystemDiagnosticsInfo> GetSystemInfoAsync()
	{
		SystemDiagnosticsInfo info = new SystemDiagnosticsInfo();
		long totalMemoryGB = -1L;
		long freeDiskGB = -1L;
		bool isNetworkAvailable = false;
		string regionCode = "未知";
		try
		{
			isNetworkAvailable = NetworkInterface.GetIsNetworkAvailable();
			info.NetworkStatus = (isNetworkAvailable ? "Diagnostics_Connected".GetLocalized() : "Diagnostics_Disconnected".GetLocalized());
			if (isNetworkAvailable)
			{
				try
				{
					using HttpClient client = new HttpClient
					{
						Timeout = TimeSpan.FromSeconds(3.0)
					};
					regionCode = await client.GetStringAsync("http://ip-api.com/line/?fields=countryCode");
					regionCode = regionCode.Trim();
					info.NetworkRegion = ((regionCode == "CN") ? "Diagnostics_Domestic".GetLocalized() : "Diagnostics_Overseas".GetLocalized());
				}
				catch
				{
					regionCode = RegionInfo.CurrentRegion.TwoLetterISORegionName;
					info.NetworkRegion = ((regionCode == "CN") ? "Diagnostics_DomesticSystem".GetLocalized() : "Diagnostics_OverseasSystem".GetLocalized());
				}
			}
			else
			{
				info.NetworkRegion = "Diagnostics_NoNetwork".GetLocalized();
			}
		}
		catch (Exception)
		{
		}
		return await Task.Run(delegate
		{
			try
			{
				info.OsVersion = RuntimeInformation.OSDescription;
				using (ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("select Name from Win32_Processor"))
				{
					using ManagementObjectCollection.ManagementObjectEnumerator managementObjectEnumerator = managementObjectSearcher.Get().GetEnumerator();
					if (managementObjectEnumerator.MoveNext())
					{
						ManagementBaseObject current = managementObjectEnumerator.Current;
						info.CpuName = current["Name"]?.ToString() ?? "Diagnostics_UnknownCpu".GetLocalized();
					}
				}
				using (ManagementObjectSearcher managementObjectSearcher2 = new ManagementObjectSearcher("select Capacity from Win32_PhysicalMemory"))
				{
					long num = 0L;
					foreach (ManagementBaseObject item in managementObjectSearcher2.Get())
					{
						if (long.TryParse(item["Capacity"]?.ToString(), out var result))
						{
							num += result;
						}
					}
					totalMemoryGB = num / 1073741824;
					info.TotalMemory = $"{totalMemoryGB} GB";
				}
				using (ManagementObjectSearcher managementObjectSearcher3 = new ManagementObjectSearcher("select Name from Win32_VideoController"))
				{
					foreach (ManagementBaseObject item2 in managementObjectSearcher3.Get())
					{
						info.GpuName = item2["Name"]?.ToString() ?? "Diagnostics_UnknownGpu".GetLocalized();
						if (info.GpuName.Contains("NVIDIA") || info.GpuName.Contains("AMD"))
						{
							break;
						}
					}
				}
				try
				{
					string pathRoot = Path.GetPathRoot(Environment.SystemDirectory);
					if (!string.IsNullOrEmpty(pathRoot))
					{
						DriveInfo driveInfo = new DriveInfo(pathRoot);
						freeDiskGB = driveInfo.AvailableFreeSpace / 1073741824;
						info.DiskSpace = $"{freeDiskGB} GB";
					}
				}
				catch
				{
					info.DiskSpace = "Diagnostics_ReadFailed".GetLocalized();
				}
				try
				{
					using ManagementObjectSearcher managementObjectSearcher4 = new ManagementObjectSearcher("select State from Win32_Service where Name='WinDefend'");
					bool flag = false;
					using (ManagementObjectCollection.ManagementObjectEnumerator managementObjectEnumerator = managementObjectSearcher4.Get().GetEnumerator())
					{
						if (managementObjectEnumerator.MoveNext())
						{
							ManagementBaseObject current3 = managementObjectEnumerator.Current;
							info.SecurityCenterStatus = ((current3["State"]?.ToString() == "Running") ? "Diagnostics_Enabled".GetLocalized() : "Diagnostics_Disabled".GetLocalized());
							flag = true;
						}
					}
					if (!flag)
					{
						info.SecurityCenterStatus = "Diagnostics_NotInstalled".GetLocalized();
					}
				}
				catch
				{
					info.SecurityCenterStatus = "Diagnostics_ReadFailed".GetLocalized();
				}
				DEVMODE devMode = new DEVMODE
				{
					dmSize = (short)Marshal.SizeOf(typeof(DEVMODE))
				};
				if (EnumDisplaySettings(null, -1, ref devMode))
				{
					info.ScreenResolution = $"{devMode.dmPelsWidth} x {devMode.dmPelsHeight}";
					info.CurrentRefreshRate = $"{devMode.dmDisplayFrequency} Hz";
				}
				int num2 = 0;
				for (int i = 0; EnumDisplaySettings(null, i, ref devMode); i++)
				{
					if (devMode.dmDisplayFrequency > num2)
					{
						num2 = devMode.dmDisplayFrequency;
					}
				}
				info.MaxRefreshRate = ((num2 > 0) ? $"{num2} Hz" : "Diagnostics_CannotDetect".GetLocalized());
				info.Suggestion = GenerateSuggestion(info, totalMemoryGB, freeDiskGB, isNetworkAvailable, regionCode);
			}
			catch (Exception)
			{
				info.Suggestion = "Diagnostics_PartialError".GetLocalized();
			}
			return info;
		});
	}

	private string GenerateSuggestion(SystemDiagnosticsInfo info, long totalMemoryGB, long freeDiskGB, bool isNetworkAvailable, string regionCode)
	{
		List<string> list = new List<string>();
		if (!isNetworkAvailable)
		{
			list.Add("Diagnostics_SuggestNoNetwork".GetLocalized());
		}
		else if (regionCode == "CN")
		{
			list.Add("Diagnostics_SuggestDomesticSlow".GetLocalized());
		}
		if (info.SecurityCenterStatus == "Diagnostics_Enabled".GetLocalized())
		{
			list.Add("Diagnostics_SuggestSecurityCenter".GetLocalized());
		}
		if (totalMemoryGB >= 0 && totalMemoryGB < 12)
		{
			list.Add(string.Format("Diagnostics_SuggestLowMemory".GetLocalized(), totalMemoryGB));
		}
		if (freeDiskGB >= 0 && freeDiskGB < 1)
		{
			list.Add(string.Format("Diagnostics_SuggestLowDisk".GetLocalized(), freeDiskGB));
		}
		if (int.TryParse(info.CurrentRefreshRate.Replace(" Hz", ""), out var result) && int.TryParse(info.MaxRefreshRate.Replace(" Hz", ""), out var result2) && result < result2)
		{
			list.Add(string.Format("Diagnostics_SuggestRefreshRate".GetLocalized(), result2, result));
		}
		if (list.Count == 0)
		{
			return "Diagnostics_AllNormal".GetLocalized();
		}
		return string.Join("\n", list);
	}
}
