using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using FufuLauncher.ViewModels;

namespace FufuLauncher.Helpers;

public static class PluginPresetStorage
{
	public static string GetDirectory(string pluginFolderName)
	{
		return ResolveDirectory(AppPaths.PluginPresetsDir, pluginFolderName);
	}

	public static string GetFallbackDirectory(string pluginFolderName)
	{
		return ResolveDirectory(Path.Combine(AppPaths.RootDir, "Data", "PluginPresets"), pluginFolderName);
	}

	private static string ResolveDirectory(string root, string pluginFolderName)
	{
		if (!pluginFolderName.Equals("FuFuPlugin", StringComparison.OrdinalIgnoreCase))
		{
			return Path.Combine(root, pluginFolderName);
		}
		return root;
	}

	public static IEnumerable<string> EnumerateFiles(string directory, bool includeLegacyMain = true)
	{
		foreach (string readDirectory in GetReadDirectories(directory, includeLegacyMain))
		{
			if (!Directory.Exists(readDirectory))
			{
				continue;
			}
			foreach (string item in Directory.EnumerateFiles(readDirectory, "*.json"))
			{
				if (!Path.GetFileName(item).Equals("active_state.json", StringComparison.OrdinalIgnoreCase))
				{
					yield return item;
				}
			}
		}
	}

	public static IReadOnlyList<PresetModel> ReadPresets(string directory, bool includeLegacyMain = true)
	{
		List<PresetModel> list = new List<PresetModel>();
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		foreach (string item in EnumerateFiles(directory, includeLegacyMain))
		{
			try
			{
				PresetModel presetModel = JsonSerializer.Deserialize<PresetModel>(File.ReadAllText(item));
				if (presetModel != null && !string.IsNullOrWhiteSpace(presetModel.Id) && presetModel.ConfigData != null && hashSet.Add(presetModel.Id))
				{
					presetModel.FilePath = item;
					list.Add(presetModel);
				}
			}
			catch (Exception)
			{
			}
		}
		return list;
	}

	public static string ReadActivePresetId(string directory, bool includeLegacyMain = true)
	{
		foreach (string readDirectory in GetReadDirectories(directory, includeLegacyMain))
		{
			string path = Path.Combine(readDirectory, "active_state.json");
			if (!File.Exists(path))
			{
				continue;
			}
			try
			{
				Dictionary<string, string>? dictionary = JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllText(path));
				if (dictionary != null && dictionary.TryGetValue("ActiveId", out var value) && !string.IsNullOrWhiteSpace(value))
				{
					return value;
				}
			}
			catch (Exception)
			{
			}
		}
		return string.Empty;
	}

	private static IEnumerable<string> GetReadDirectories(string directory, bool includeLegacyMain)
	{
		yield return directory;
		if (includeLegacyMain)
		{
			yield return Path.Combine(directory, "FuFuPlugin");
		}
	}
}
