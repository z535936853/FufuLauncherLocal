using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using CommunityToolkit.Mvvm.Messaging;
using FufuLauncher.Helpers;
using FufuLauncher.Messages;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;

namespace FufuLauncher.Services;

public static class PluginConfigGuard
{
	public static readonly TimeSpan TemporaryBypassDuration = TimeSpan.FromMinutes(10.0);

	private const string MainPluginConfigName = "config.ini";

	private static readonly object StateLock = new object();

	private static DateTimeOffset? _temporaryBypassUntilUtc;

	private static Func<bool>? _exemptBuildProvider;

	private static PluginConfigBaseline? _cachedBaseline;

	private static DateTime _cachedBaselineStampUtc;

	private static DateTime _lastRepairNoticeUtc;

	public static bool IsExemptBuild
	{
		get
		{
			try
			{
				if (!(Application.Current is App))
				{
					return true;
				}
				if (AppVersionHelper.IsPreviewBuild)
				{
					return true;
				}
				return _exemptBuildProvider?.Invoke() ?? false;
			}
			catch
			{
				return true;
			}
		}
	}

	public static bool IsTemporaryBypassActive
	{
		get
		{
			lock (StateLock)
			{
				DateTimeOffset? temporaryBypassUntilUtc = _temporaryBypassUntilUtc;
				if (temporaryBypassUntilUtc.HasValue)
				{
					DateTimeOffset valueOrDefault = temporaryBypassUntilUtc.GetValueOrDefault();
					if (DateTimeOffset.UtcNow < valueOrDefault)
					{
						return true;
					}
					_temporaryBypassUntilUtc = null;
					return false;
				}
				return false;
			}
		}
	}

	public static TimeSpan TemporaryBypassRemaining
	{
		get
		{
			lock (StateLock)
			{
				DateTimeOffset? temporaryBypassUntilUtc = _temporaryBypassUntilUtc;
				TimeSpan result;
				if (temporaryBypassUntilUtc.HasValue)
				{
					DateTimeOffset valueOrDefault = temporaryBypassUntilUtc.GetValueOrDefault();
					if (valueOrDefault > DateTimeOffset.UtcNow)
					{
						result = valueOrDefault - DateTimeOffset.UtcNow;
						goto IL_0046;
					}
				}
				result = TimeSpan.Zero;
				goto IL_0046;
				IL_0046:
				return result;
			}
		}
	}

	public static bool IsValidationActive
	{
		get
		{
			if (!IsExemptBuild)
			{
				return !IsTemporaryBypassActive;
			}
			return false;
		}
	}

	internal static void AttachExemptBuildProvider(Func<bool> provider)
	{
		_exemptBuildProvider = provider;
	}

	public static void StartTemporaryBypass()
	{
		lock (StateLock)
		{
			_temporaryBypassUntilUtc = DateTimeOffset.UtcNow + TemporaryBypassDuration;
		}
	}

	public static void StopTemporaryBypass()
	{
		lock (StateLock)
		{
			_temporaryBypassUntilUtc = null;
		}
	}

	public static bool TryRepairLines(string configPath, IReadOnlyList<string> lines, out List<string> repaired)
	{
		repaired = new List<string>();
		try
		{
			if (!TryPrepare(configPath, lines, out PluginConfigBaseline baseline))
			{
				return false;
			}
			PluginConfigRepairSummary summary;
			List<string> list = PluginConfigRepair.Repair(baseline, lines, out summary);
			if (!summary.HasChanges)
			{
				return false;
			}
			repaired = list;
			NotifyRepaired(summary);
			return true;
		}
		catch
		{
			return false;
		}
	}

	public static bool TryRepairText(string configPath, string content, out string repaired)
	{
		repaired = content;
		try
		{
			string separator = (content.Contains("\r\n", StringComparison.Ordinal) ? "\r\n" : (content.Contains('\n') ? "\n" : (content.Contains('\r') ? "\r" : Environment.NewLine)));
			string[] lines = content.Replace("\r\n", "\n", StringComparison.Ordinal).Replace('\r', '\n').Split('\n');
			if (!TryRepairLines(configPath, lines, out List<string> repaired2))
			{
				return false;
			}
			repaired = string.Join(separator, repaired2);
			return true;
		}
		catch
		{
			repaired = content;
			return false;
		}
	}

	public static bool TryRepairFileInPlace(string configPath)
	{
		if (!IsValidationActive || !IsMainPluginConfigPath(configPath) || !File.Exists(configPath))
		{
			return false;
		}
		byte[] array;
		try
		{
			array = File.ReadAllBytes(configPath);
		}
		catch
		{
			return false;
		}
		var (encoding, num) = DetectEncoding(array);
		string content;
		try
		{
			content = encoding.GetString(array, num, array.Length - num);
		}
		catch
		{
			return false;
		}
		if (!TryRepairText(configPath, content, out string repaired))
		{
			return false;
		}
		try
		{
			File.WriteAllText(configPath, repaired, encoding);
			return true;
		}
		catch
		{
			return false;
		}
	}

	private static (Encoding Encoding, int Offset) DetectEncoding(byte[] bytes)
	{
		byte b;
		if (bytes != null)
		{
			int num = bytes.Length;
			if (num >= 3)
			{
				if (num < 4)
				{
					b = bytes[0];
					if (b == 239)
					{
						goto IL_00a7;
					}
					goto IL_00c7;
				}
				b = bytes[0];
				if ((uint)b <= 239u)
				{
					if (b != 0)
					{
						if (b == 239)
						{
							goto IL_00a7;
						}
					}
					else if (bytes[1] == 0 && bytes[2] == 254 && bytes[3] == byte.MaxValue)
					{
						return (Encoding: new UTF32Encoding(bigEndian: true, byteOrderMark: true, throwOnInvalidCharacters: true), Offset: 4);
					}
				}
				else
				{
					if (b == 254)
					{
						goto IL_00e3;
					}
					if (b == byte.MaxValue && bytes[1] == 254)
					{
						if (bytes[2] != 0 || bytes[3] != 0)
						{
							goto IL_0121;
						}
						return (Encoding: new UTF32Encoding(bigEndian: false, byteOrderMark: true, throwOnInvalidCharacters: true), Offset: 4);
					}
				}
			}
			else if (num >= 2)
			{
				b = bytes[0];
				goto IL_00c7;
			}
		}
		goto IL_0143;
		IL_0143:
		return (Encoding: new UTF8Encoding(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true), Offset: 0);
		IL_00c7:
		if (b == byte.MaxValue)
		{
			if (bytes[1] == 254)
			{
				goto IL_0121;
			}
		}
		else if (b == 254)
		{
			goto IL_00e3;
		}
		goto IL_0143;
		IL_00a7:
		if (bytes[1] != 187 || bytes[2] != 191)
		{
			goto IL_0143;
		}
		return (Encoding: new UTF8Encoding(encoderShouldEmitUTF8Identifier: true, throwOnInvalidBytes: true), Offset: 3);
		IL_0121:
		return (Encoding: new UnicodeEncoding(bigEndian: false, byteOrderMark: true, throwOnInvalidBytes: true), Offset: 2);
		IL_00e3:
		if (bytes[1] != byte.MaxValue)
		{
			goto IL_0143;
		}
		return (Encoding: new UnicodeEncoding(bigEndian: true, byteOrderMark: true, throwOnInvalidBytes: true), Offset: 2);
	}

	private static bool TryPrepare(string configPath, IReadOnlyList<string> liveLines, out PluginConfigBaseline baseline)
	{
		baseline = null;
		if (!IsValidationActive || !IsMainPluginConfigPath(configPath))
		{
			return false;
		}
		PluginConfigBaseline pluginConfigBaseline = ReadBaselineCached();
		if (pluginConfigBaseline == null)
		{
			return false;
		}
		string value = PluginConfigDocument.Parse(liveLines).GetValue("General", "File");
		string value2 = PluginConfigDocument.Parse(PluginConfigBaseline.SplitLines(pluginConfigBaseline.Content)).GetValue("General", "File");
		if (string.IsNullOrWhiteSpace(value2))
		{
			return false;
		}
		if (!string.IsNullOrWhiteSpace(value) && !string.Equals(Path.GetFileName(value.Trim()), Path.GetFileName(value2.Trim()), StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		if (!IsBaselineCompatibleWithPlugin(pluginConfigBaseline))
		{
			return false;
		}
		baseline = pluginConfigBaseline;
		return true;
	}

	private static bool IsMainPluginConfigPath(string configPath)
	{
		if (string.IsNullOrWhiteSpace(configPath))
		{
			return false;
		}
		try
		{
			string path = Path.Combine(LightweightPluginService.MainPluginDir, "config.ini");
			return string.Equals(Path.GetFullPath(configPath), Path.GetFullPath(path), StringComparison.OrdinalIgnoreCase);
		}
		catch
		{
			return false;
		}
	}

	private static bool IsBaselineCompatibleWithPlugin(PluginConfigBaseline baseline)
	{
		int buildMonth = baseline.BuildMonth;
		bool flag = ((buildMonth < 1 || buildMonth > 12) ? true : false);
		bool flag2 = flag;
		if (!flag2)
		{
			int buildDay = baseline.BuildDay;
			bool flag3 = ((buildDay < 1 || buildDay > 31) ? true : false);
			flag2 = flag3;
		}
		if (flag2)
		{
			return false;
		}
		string text = (File.Exists(LightweightPluginService.MainPluginDllPath) ? LightweightPluginService.MainPluginDllPath : LightweightPluginService.FindMainPluginDisabledPath());
		if (string.IsNullOrEmpty(text) || !File.Exists(text))
		{
			return false;
		}
		DateTime date = File.GetLastWriteTime(text).Date;
		DateTime? dateTime = ResolveBuildDate(date, baseline.BuildMonth, baseline.BuildDay);
		if (dateTime.HasValue)
		{
			return dateTime.Value <= date;
		}
		return false;
	}

	private static DateTime? ResolveBuildDate(DateTime reference, int month, int day)
	{
		DateTime? result = null;
		double num = double.MaxValue;
		int[] array = new int[3]
		{
			reference.Year - 1,
			reference.Year,
			reference.Year + 1
		};
		foreach (int year in array)
		{
			DateTime dateTime;
			try
			{
				dateTime = new DateTime(year, month, day);
			}
			catch
			{
				continue;
			}
			double num2 = Math.Abs((dateTime - reference).TotalDays);
			if (!(num2 >= num))
			{
				result = dateTime;
				num = num2;
			}
		}
		return result;
	}

	private static PluginConfigBaseline? ReadBaselineCached()
	{
		try
		{
			string mainPluginConfigBaselineFile = AppPaths.MainPluginConfigBaselineFile;
			if (!File.Exists(mainPluginConfigBaselineFile))
			{
				return null;
			}
			DateTime lastWriteTimeUtc = File.GetLastWriteTimeUtc(mainPluginConfigBaselineFile);
			lock (StateLock)
			{
				if (_cachedBaseline != null && _cachedBaselineStampUtc == lastWriteTimeUtc)
				{
					return _cachedBaseline;
				}
			}
			PluginConfigBaseline pluginConfigBaseline = PluginConfigBaseline.Read(mainPluginConfigBaselineFile);
			lock (StateLock)
			{
				_cachedBaseline = pluginConfigBaseline;
				_cachedBaselineStampUtc = lastWriteTimeUtc;
			}
			return pluginConfigBaseline;
		}
		catch
		{
			return null;
		}
	}

	private static void NotifyRepaired(PluginConfigRepairSummary summary)
	{
		lock (StateLock)
		{
			if (DateTime.UtcNow - _lastRepairNoticeUtc < TimeSpan.FromSeconds(30.0))
			{
				return;
			}
			_lastRepairNoticeUtc = DateTime.UtcNow;
		}
		try
		{
			DispatcherQueue dispatcherQueue = App.MainWindow?.DispatcherQueue;
			if (dispatcherQueue == null)
			{
				return;
			}
			dispatcherQueue.TryEnqueue(delegate
			{
				try
				{
					WeakReferenceMessenger.Default.Send(new NotificationMessage("PluginConfigGuard_RepairedTitle".GetLocalized(), string.Format("PluginConfigGuard_RepairedMessage".GetLocalized(), summary.AddedTotal, summary.RemovedTotal), NotificationType.Success));
				}
				catch
				{
				}
			});
		}
		catch
		{
		}
	}
}
