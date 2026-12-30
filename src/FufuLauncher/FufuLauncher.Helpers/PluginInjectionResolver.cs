using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace FufuLauncher.Helpers;

public static class PluginInjectionResolver
{
	private sealed record PresetMatch(string PluginFolder, string PresetsDirectory, string PresetFilePath, string PresetId);

	public const string MainPluginFolderName = "FuFuPlugin";

	public const string MainPluginDllName = "FufuLauncher.UnlockerIsland.dll";

	public const string LitePluginFolderName = "YuanShen-UnlockerLite";

	public const string LitePluginDllName = "YuanShen-UnlockerLite.dll";

	public const string LitePluginConfigName = "Config.ini";

	public const string FpsPluginFolderName = "FPS";

	public static bool ParseBoolSetting(string? raw, bool defaultValue = false)
	{
		if (string.IsNullOrWhiteSpace(raw))
		{
			return defaultValue;
		}
		string text = raw.Trim().Trim('"');
		if (text.Equals("true", StringComparison.OrdinalIgnoreCase) || text == "1")
		{
			return true;
		}
		if (text.Equals("false", StringComparison.OrdinalIgnoreCase) || text == "0")
		{
			return false;
		}
		return defaultValue;
	}

	public static string ResolvePrimaryDllPath(string pluginsDir, bool isLightweightMode, string? defaultDllPath = null, Func<string, bool>? isPluginUsable = null)
	{
		Func<string, bool> usable = isPluginUsable ?? ((Func<string, bool>)((string _) => true));
		string text = Path.Combine(pluginsDir, "FuFuPlugin", "FufuLauncher.UnlockerIsland.dll");
		string text2 = Path.Combine(pluginsDir, "YuanShen-UnlockerLite", "YuanShen-UnlockerLite.dll");
		string text3 = (isLightweightMode ? text2 : text);
		if (IsUsableExistingDll(text3, usable))
		{
			return text3;
		}
		if (!string.IsNullOrWhiteSpace(defaultDllPath) && IsUsableExistingDll(defaultDllPath, usable))
		{
			return defaultDllPath;
		}
		string text4 = (isLightweightMode ? text : text2);
		if (IsUsableExistingDll(text4, usable))
		{
			return text4;
		}
		try
		{
			if (Directory.Exists(pluginsDir))
			{
				string text5 = Directory.GetFiles(pluginsDir, "*.dll", SearchOption.AllDirectories).FirstOrDefault((string file) => !file.EndsWith(".disabled", StringComparison.OrdinalIgnoreCase) && usable(file));
				if (!string.IsNullOrEmpty(text5))
				{
					return text5;
				}
			}
		}
		catch (Exception)
		{
		}
		return defaultDllPath ?? string.Empty;
	}

	public static string ResolvePluginConfigPath(string pluginDirectory, string pluginsDir)
	{
		if (string.IsNullOrEmpty(pluginDirectory) || !Directory.Exists(pluginDirectory))
		{
			return Path.Combine(pluginsDir, "FuFuPlugin", "config.ini");
		}
		if (Path.GetFileName(Path.TrimEndingDirectorySeparator(pluginDirectory)).Equals("YuanShen-UnlockerLite", StringComparison.OrdinalIgnoreCase))
		{
			string text = Path.Combine(pluginDirectory, "Config.ini");
			if (File.Exists(text))
			{
				return text;
			}
		}
		string text2 = Path.Combine(pluginDirectory, "config.ini");
		if (File.Exists(text2))
		{
			return text2;
		}
		string text3 = Path.Combine(pluginDirectory, "Config.ini");
		if (File.Exists(text3))
		{
			return text3;
		}
		return text2;
	}

	public static string ResolvePresetDirectory(string presetsRootDir, string pluginFolderName)
	{
		if (!pluginFolderName.Equals("FuFuPlugin", StringComparison.OrdinalIgnoreCase))
		{
			return Path.Combine(presetsRootDir, pluginFolderName);
		}
		return presetsRootDir;
	}

	public static PresetApplyResult TryApplyPreset(string presetId, string? preferredPluginDirectory, string pluginsDir, string presetsRootDir, string? fallbackPresetsRootDir, Action<string, Dictionary<string, Dictionary<string, string>>> applyConfigToIni)
	{
		string text = presetId?.Trim() ?? string.Empty;
		if (string.IsNullOrEmpty(text))
		{
			return new PresetApplyResult(Applied: false, string.Empty, string.Empty, string.Empty, string.Empty, "Preset ID is empty.");
		}
		try
		{
			string text2 = (string.IsNullOrWhiteSpace(preferredPluginDirectory) ? "FuFuPlugin" : Path.GetFileName(Path.TrimEndingDirectorySeparator(preferredPluginDirectory)));
			PresetMatch presetMatch = FindPresetMatch(text, text2, presetsRootDir, fallbackPresetsRootDir);
			if (presetMatch == null)
			{
				string reason = $"Preset '{text}' was not found (preferred folder: '{text2}', presets root: '{presetsRootDir}').";
				return new PresetApplyResult(Applied: false, text2, string.Empty, string.Empty, string.Empty, reason);
			}
			string text3 = Path.Combine(pluginsDir, presetMatch.PluginFolder);
			if (!Directory.Exists(text3) && !string.IsNullOrWhiteSpace(preferredPluginDirectory) && Directory.Exists(preferredPluginDirectory) && string.Equals(Path.GetFileName(Path.TrimEndingDirectorySeparator(preferredPluginDirectory)), presetMatch.PluginFolder, StringComparison.OrdinalIgnoreCase))
			{
				text3 = preferredPluginDirectory;
			}
			string text4 = ResolvePluginConfigPath(text3, pluginsDir);
			using JsonDocument jsonDocument = JsonDocument.Parse(File.ReadAllText(presetMatch.PresetFilePath));
			if (!jsonDocument.RootElement.TryGetProperty("ConfigData", out var value) || value.ValueKind != JsonValueKind.Object)
			{
				string reason2 = "Preset file '" + presetMatch.PresetFilePath + "' does not contain a valid ConfigData object.";
				return new PresetApplyResult(Applied: false, presetMatch.PluginFolder, presetMatch.PresetFilePath, text4, string.Empty, reason2);
			}
			Dictionary<string, Dictionary<string, string>> dictionary = JsonSerializer.Deserialize<Dictionary<string, Dictionary<string, string>>>(value.GetRawText());
			if (dictionary == null)
			{
				string reason3 = "Preset file '" + presetMatch.PresetFilePath + "' ConfigData deserialized to null.";
				return new PresetApplyResult(Applied: false, presetMatch.PluginFolder, presetMatch.PresetFilePath, text4, string.Empty, reason3);
			}
			Dictionary<string, Dictionary<string, string>> dictionary2 = new Dictionary<string, Dictionary<string, string>>(StringComparer.OrdinalIgnoreCase);
			foreach (KeyValuePair<string, Dictionary<string, string>> item in dictionary)
			{
				if (!item.Key.Equals("General", StringComparison.OrdinalIgnoreCase) && item.Value != null)
				{
					dictionary2[item.Key] = new Dictionary<string, string>(item.Value, StringComparer.OrdinalIgnoreCase);
				}
			}
			applyConfigToIni(text4, dictionary2);
			string text5 = Path.Combine(presetMatch.PresetsDirectory, "active_state.json");
			Dictionary<string, string> value2 = new Dictionary<string, string> { { "ActiveId", presetMatch.PresetId } };
			File.WriteAllText(text5, JsonSerializer.Serialize(value2));
			return new PresetApplyResult(Applied: true, presetMatch.PluginFolder, presetMatch.PresetFilePath, text4, text5, string.Empty);
		}
		catch (Exception ex)
		{
			string reason4 = "Failed to apply preset '" + text + "': " + ex.Message;
			return new PresetApplyResult(Applied: false, string.Empty, string.Empty, string.Empty, string.Empty, reason4);
		}
	}

	private static bool IsUsableExistingDll(string path, Func<string, bool> isPluginUsable)
	{
		if (!string.IsNullOrWhiteSpace(path) && !path.EndsWith(".disabled", StringComparison.OrdinalIgnoreCase) && File.Exists(path))
		{
			return isPluginUsable(path);
		}
		return false;
	}

	private static PresetMatch? FindPresetMatch(string presetId, string preferredFolder, string presetsRootDir, string? fallbackPresetsRootDir)
	{
		List<string> list = new List<string>();
		AddUniqueFolder(list, preferredFolder);
		AddUniqueFolder(list, "FuFuPlugin");
		AddUniqueFolder(list, "YuanShen-UnlockerLite");
		AddUniqueFolder(list, "FPS");
		List<string> list2 = new List<string>();
		if (!string.IsNullOrWhiteSpace(presetsRootDir))
		{
			list2.Add(presetsRootDir);
		}
		if (!string.IsNullOrWhiteSpace(fallbackPresetsRootDir) && !string.Equals(presetsRootDir, fallbackPresetsRootDir, StringComparison.OrdinalIgnoreCase))
		{
			list2.Add(fallbackPresetsRootDir);
		}
		foreach (string item in list)
		{
			bool includeLegacyMain = item.Equals("FuFuPlugin", StringComparison.OrdinalIgnoreCase);
			foreach (string item2 in list2)
			{
				string presetsDir = ResolvePresetDirectory(item2, item);
				PresetMatch presetMatch = FindPresetInDirectory(presetId, item, presetsDir, includeLegacyMain);
				if (presetMatch != null)
				{
					return presetMatch;
				}
			}
		}
		return null;
	}

	private static PresetMatch? FindPresetInDirectory(string presetId, string folder, string presetsDir, bool includeLegacyMain)
	{
		foreach (string readDirectory in GetReadDirectories(presetsDir, includeLegacyMain))
		{
			if (!Directory.Exists(readDirectory))
			{
				continue;
			}
			foreach (string item in Directory.EnumerateFiles(readDirectory, "*.json"))
			{
				if (Path.GetFileName(item).Equals("active_state.json", StringComparison.OrdinalIgnoreCase))
				{
					continue;
				}
				try
				{
					using JsonDocument jsonDocument = JsonDocument.Parse(File.ReadAllText(item));
					if (jsonDocument.RootElement.TryGetProperty("Id", out var value) && value.ValueKind == JsonValueKind.String)
					{
						string text = value.GetString()?.Trim();
						if (!string.IsNullOrEmpty(text) && string.Equals(text, presetId, StringComparison.OrdinalIgnoreCase) && jsonDocument.RootElement.TryGetProperty("ConfigData", out var value2) && value2.ValueKind == JsonValueKind.Object)
						{
							return new PresetMatch(folder, presetsDir, item, text);
						}
					}
				}
				catch (Exception)
				{
				}
			}
		}
		return null;
	}

	private static IEnumerable<string> GetReadDirectories(string directory, bool includeLegacyMain)
	{
		yield return directory;
		if (includeLegacyMain)
		{
			yield return Path.Combine(directory, "FuFuPlugin");
		}
	}

	private static void AddUniqueFolder(List<string> list, string? folder)
	{
		if (!string.IsNullOrWhiteSpace(folder) && !list.Any((string existing) => existing.Equals(folder, StringComparison.OrdinalIgnoreCase)))
		{
			list.Add(folder);
		}
	}
}
