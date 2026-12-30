using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FufuLauncher.Contracts.Services;
using FufuLauncher.Data.Repositories;
using FufuLauncher.Helpers;
using Microsoft.UI.Xaml;

namespace FufuLauncher.Services;

public sealed class PluginGameVersionGuard
{
	public const string RuleKey = "GameVersion";

	public const string IgnoreSettingKey = "IgnorePluginGameVersionRestriction";

	private static readonly string[] SupportRuleKeys = new string[5] { "GameVersion", "SupportedGameVersions", "GameVersions", "游戏版本", "支持游戏版本" };

	private static readonly object StaticCacheLock = new object();

	private static string? _staticGamePath;

	private static DateTime _staticConfigStamp;

	private static string _staticGameVersion = string.Empty;

	private static bool _staticResolved;

	private readonly ILocalSettingsService _localSettings;

	private readonly object _cacheLock = new object();

	private string? _cachedGamePath;

	private DateTime _cachedConfigStamp;

	private string _cachedGameVersion = string.Empty;

	private bool _cached;

	public PluginGameVersionGuard(ILocalSettingsService localSettings)
	{
		_localSettings = localSettings;
	}

	public string GetGameVersion()
	{
		string text = ResolveGamePath(_localSettings);
		if (string.IsNullOrEmpty(text))
		{
			return string.Empty;
		}
		string text2 = Path.Combine(text, "config.ini");
		DateTime timestamp = GetTimestamp(text2);
		lock (_cacheLock)
		{
			if (_cached && string.Equals(_cachedGamePath, text, StringComparison.OrdinalIgnoreCase) && _cachedConfigStamp == timestamp)
			{
				return _cachedGameVersion;
			}
		}
		string text3 = ReadGameVersion(text2);
		lock (_cacheLock)
		{
			_cached = true;
			_cachedGamePath = text;
			_cachedConfigStamp = timestamp;
			_cachedGameVersion = text3;
			return text3;
		}
	}

	public PluginGameVersionStatus Inspect(string pluginDirectory, string? configPath = null)
	{
		string text = configPath;
		if (string.IsNullOrEmpty(text) || !File.Exists(text))
		{
			text = ResolveConfigPath(pluginDirectory);
		}
		PluginGameVersionStatus pluginGameVersionStatus = Evaluate(ReadSupportRule(text), GetGameVersion());
		if (!IsIgnoreEnabled())
		{
			return pluginGameVersionStatus;
		}
		return pluginGameVersionStatus with
		{
			Ignored = true
		};
	}

	public bool IsIgnoreEnabled()
	{
		try
		{
			object obj = RunOnThreadPool(() => _localSettings.ReadSettingAsync("IgnorePluginGameVersionRestriction"));
			return obj != null && Convert.ToBoolean(obj);
		}
		catch (Exception)
		{
			return false;
		}
	}

	public bool TryDisablePlugin(string pluginDirectory, string? configPath, out string disabledPath)
	{
		disabledPath = string.Empty;
		try
		{
			string text = configPath;
			if (string.IsNullOrEmpty(text) || !File.Exists(text))
			{
				text = ResolveConfigPath(pluginDirectory);
			}
			string text2 = ResolvePluginDllPath(pluginDirectory, ReadGeneral(text));
			if (string.IsNullOrEmpty(text2))
			{
				return false;
			}
			if (text2.EndsWith(".disabled", StringComparison.OrdinalIgnoreCase))
			{
				disabledPath = text2;
				return true;
			}
			disabledPath = text2 + ".disabled";
			File.Move(text2, disabledPath, overwrite: true);
			return true;
		}
		catch (Exception)
		{
			return false;
		}
	}

	public IReadOnlyList<PluginGameVersionEnforcement> EnforceAll()
	{
		List<PluginGameVersionEnforcement> list = new List<PluginGameVersionEnforcement>();
		string pluginsDir = LightweightPluginService.PluginsDir;
		if (!Directory.Exists(pluginsDir))
		{
			return list;
		}
		foreach (string item in EnumerateDirectories(pluginsDir))
		{
			string text = ResolveConfigPath(item);
			if (string.IsNullOrEmpty(text))
			{
				continue;
			}
			Dictionary<string, string> dictionary = ReadGeneral(text);
			if (dictionary != null && dictionary.TryGetValue("File", out var value) && !string.IsNullOrWhiteSpace(value))
			{
				PluginGameVersionStatus pluginGameVersionStatus = Inspect(item, text);
				if (pluginGameVersionStatus.IsBlocked && TryDisablePlugin(item, text, out string disabledPath))
				{
					list.Add(new PluginGameVersionEnforcement(Path.GetFileName(item), disabledPath, pluginGameVersionStatus));
				}
			}
		}
		return list;
	}

	public static PluginGameVersionStatus Evaluate(string? rawRule, string? gameVersion)
	{
		string text = gameVersion?.Trim() ?? string.Empty;
		if (string.IsNullOrWhiteSpace(rawRule))
		{
			return new PluginGameVersionStatus(PluginGameVersionSupport.Unspecified, text, string.Empty, string.Empty);
		}
		string text2 = rawRule.Trim();
		if (!PluginGameVersionRequirement.TryParse(text2, out PluginGameVersionRequirement requirement, out string invalidSegment))
		{
			return new PluginGameVersionStatus(PluginGameVersionSupport.Malformed, text, text2, invalidSegment);
		}
		if (text.Length == 0 || !PluginGameVersion.TryParseGameVersion(text, out var version))
		{
			return new PluginGameVersionStatus(PluginGameVersionSupport.Unknown, text, text2, string.Empty);
		}
		if (!requirement.IsSatisfiedBy(version))
		{
			return new PluginGameVersionStatus(PluginGameVersionSupport.Unsupported, text, text2, string.Empty);
		}
		return new PluginGameVersionStatus(PluginGameVersionSupport.Supported, text, text2, string.Empty);
	}

	public static string? ReadSupportRule(string? configPath)
	{
		if (string.IsNullOrEmpty(configPath) || !File.Exists(configPath))
		{
			return null;
		}
		try
		{
			if (!new IniFile(configPath).ReadAll().TryGetValue("General", out Dictionary<string, string> value))
			{
				return null;
			}
			string[] supportRuleKeys = SupportRuleKeys;
			foreach (string key in supportRuleKeys)
			{
				if (value.TryGetValue(key, out var value2) && !string.IsNullOrWhiteSpace(value2))
				{
					return value2.Trim();
				}
			}
		}
		catch (Exception)
		{
		}
		return null;
	}

	public static string? ResolveConfigPath(string? directory)
	{
		if (string.IsNullOrEmpty(directory) || !Directory.Exists(directory))
		{
			return null;
		}
		string text = Path.Combine(directory, "config.ini");
		if (File.Exists(text))
		{
			return text;
		}
		try
		{
			return Directory.GetFiles(directory, "*.ini", SearchOption.TopDirectoryOnly).OrderBy<string, string>((string path) => path, StringComparer.OrdinalIgnoreCase).FirstOrDefault();
		}
		catch (Exception)
		{
			return null;
		}
	}

	public static bool IsPluginUsable(string? dllPath)
	{
		try
		{
			string text = (string.IsNullOrEmpty(dllPath) ? null : Path.GetDirectoryName(dllPath));
			if (string.IsNullOrEmpty(text))
			{
				return true;
			}
			string text2 = ResolveConfigPath(text);
			if (string.IsNullOrEmpty(text2))
			{
				return true;
			}
			PluginGameVersionGuard guard;
			bool flag = TryGetRegisteredGuard(out guard);
			if (flag ? guard.IsIgnoreEnabled() : ResolveIgnoredFromRepository())
			{
				return true;
			}
			string gameVersion = (flag ? guard.GetGameVersion() : ResolveInstalledGameVersion());
			return !Evaluate(ReadSupportRule(text2), gameVersion).IsBlocked;
		}
		catch (Exception)
		{
			return true;
		}
	}

	private static bool TryGetRegisteredGuard(out PluginGameVersionGuard? guard)
	{
		guard = null;
		try
		{
			if (!(Application.Current is App app))
			{
				return false;
			}
			guard = app.Host?.Services.GetService(typeof(PluginGameVersionGuard)) as PluginGameVersionGuard;
			return guard != null;
		}
		catch (Exception)
		{
			return false;
		}
	}

	public static string ResolveInstalledGameVersion()
	{
		lock (StaticCacheLock)
		{
			if (_staticResolved && !string.IsNullOrEmpty(_staticGamePath) && GetTimestamp(Path.Combine(_staticGamePath, "config.ini")) == _staticConfigStamp)
			{
				return _staticGameVersion;
			}
		}
		string text = string.Empty;
		try
		{
			LocalSettingsRepository repository = new LocalSettingsRepository();
			var (flag, flag2, text2) = RunOnThreadPool(() => repository.TryGetSettingAsync("GameInstallationPath"));
			if (flag && flag2)
			{
				text = (text2 ?? string.Empty).Trim('"').Trim();
			}
		}
		catch (Exception)
		{
		}
		string text3 = (string.IsNullOrEmpty(text) ? null : Path.Combine(text, "config.ini"));
		string text4 = ReadGameVersion(text3);
		lock (StaticCacheLock)
		{
			_staticResolved = true;
			_staticGamePath = (string.IsNullOrEmpty(text) ? null : text);
			_staticConfigStamp = GetTimestamp(text3);
			_staticGameVersion = text4;
			return text4;
		}
	}

	private static bool ResolveIgnoredFromRepository()
	{
		try
		{
			LocalSettingsRepository repository = new LocalSettingsRepository();
			var (flag, flag2, value) = RunOnThreadPool(() => repository.TryGetSettingAsync("IgnorePluginGameVersionRestriction"));
			return flag && flag2 && Convert.ToBoolean(value);
		}
		catch (Exception)
		{
			return false;
		}
	}

	private static string ResolveGamePath(ILocalSettingsService settings)
	{
		try
		{
			return RunOnThreadPool(() => settings.ReadSettingAsync("GameInstallationPath"))?.ToString()?.Trim('"').Trim() ?? string.Empty;
		}
		catch (Exception)
		{
			return string.Empty;
		}
	}

	private static string ReadGameVersion(string? configPath)
	{
		if (string.IsNullOrEmpty(configPath) || !File.Exists(configPath))
		{
			return string.Empty;
		}
		try
		{
			Dictionary<string, string> value;
			string value2;
			return (new IniFile(configPath).ReadAll().TryGetValue("General", out value) && value.TryGetValue("game_version", out value2) && !string.IsNullOrWhiteSpace(value2)) ? value2.Trim() : string.Empty;
		}
		catch (Exception)
		{
			return string.Empty;
		}
	}

	private static Dictionary<string, string>? ReadGeneral(string? configPath)
	{
		if (string.IsNullOrEmpty(configPath) || !File.Exists(configPath))
		{
			return null;
		}
		try
		{
			return new IniFile(configPath).ReadAll().GetValueOrDefault("General");
		}
		catch (Exception)
		{
			return null;
		}
	}

	private static string? ResolvePluginDllPath(string directory, IReadOnlyDictionary<string, string>? general)
	{
		if (string.IsNullOrEmpty(directory) || !Directory.Exists(directory))
		{
			return null;
		}
		if (general != null && general.TryGetValue("File", out string value) && !string.IsNullOrWhiteSpace(value))
		{
			string fileName = Path.GetFileName(value.Trim());
			if (fileName.Length > 0)
			{
				string text = Path.Combine(directory, fileName);
				if (File.Exists(text))
				{
					return text;
				}
				string text2 = text + ".disabled";
				if (File.Exists(text2))
				{
					return text2;
				}
				string text3 = Path.Combine(directory, Path.GetFileNameWithoutExtension(fileName) + ".disabled");
				if (File.Exists(text3))
				{
					return text3;
				}
			}
		}
		try
		{
			string[] files = Directory.GetFiles(directory, "*.dll", SearchOption.TopDirectoryOnly);
			if (files.Length == 1)
			{
				return files[0];
			}
			if (files.Length == 0)
			{
				string[] files2 = Directory.GetFiles(directory, "*.dll.disabled", SearchOption.TopDirectoryOnly);
				if (files2.Length == 1)
				{
					return files2[0];
				}
			}
		}
		catch (Exception)
		{
		}
		return null;
	}

	private static IEnumerable<string> EnumerateDirectories(string root)
	{
		Stack<string> pending = new Stack<string>();
		pending.Push(root);
		while (pending.Count > 0)
		{
			string path = pending.Pop();
			string[] directories;
			try
			{
				directories = Directory.GetDirectories(path, "*", SearchOption.TopDirectoryOnly);
			}
			catch (Exception)
			{
				continue;
			}
			string[] array = directories;
			foreach (string child in array)
			{
				yield return child;
				pending.Push(child);
			}
		}
	}

	private static T RunOnThreadPool<T>(Func<Task<T>> operation)
	{
		return Task.Factory.StartNew(operation, CancellationToken.None, TaskCreationOptions.DenyChildAttach, TaskScheduler.Default).Unwrap().GetAwaiter()
			.GetResult();
	}

	private static DateTime GetTimestamp(string? path)
	{
		try
		{
			return (!string.IsNullOrEmpty(path) && File.Exists(path)) ? File.GetLastWriteTimeUtc(path) : default(DateTime);
		}
		catch (Exception)
		{
			return default(DateTime);
		}
	}
}
