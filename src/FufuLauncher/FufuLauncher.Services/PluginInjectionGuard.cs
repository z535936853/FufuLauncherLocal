using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using FufuLauncher.Helpers;

namespace FufuLauncher.Services;

public static class PluginInjectionGuard
{
	private static readonly string[] StrayFilePatterns = new string[3] { "*.dll", "*.ini", "*.config" };

	public static IReadOnlyList<string> QuarantineRootStrayFiles()
	{
		string pluginsDir = LightweightPluginService.PluginsDir;
		if (!Directory.Exists(pluginsDir))
		{
			return Array.Empty<string>();
		}
		List<string> list = new List<string>();
		string text = "." + Guid.NewGuid().ToString("N").Substring(0, 8);
		string[] strayFilePatterns = StrayFilePatterns;
		foreach (string searchPattern in strayFilePatterns)
		{
			foreach (string item in Directory.EnumerateFiles(pluginsDir, searchPattern, SearchOption.TopDirectoryOnly))
			{
				if (!string.Equals(Path.GetFileName(item), "desktop.ini", StringComparison.OrdinalIgnoreCase))
				{
					try
					{
						string text2 = item + text;
						File.Move(item, text2);
						list.Add(text2);
					}
					catch (Exception)
					{
					}
				}
			}
		}
		return list;
	}

	public static IReadOnlyList<PluginDllConflict> FindDuplicateDllNames(PluginConflictCheckOptions options)
	{
		if (!options.CheckEnabled)
		{
			return Array.Empty<PluginDllConflict>();
		}
		string pluginsDir = LightweightPluginService.PluginsDir;
		if (!Directory.Exists(pluginsDir))
		{
			return Array.Empty<PluginDllConflict>();
		}
		try
		{
			return (from @group in (from path in Directory.EnumerateFiles(pluginsDir, "*.dll", SearchOption.AllDirectories).Where(IsActiveDll)
					where !options.MainDllOnly || IsMainPluginDll(path)
					select path).Where(IsPluginDll).GroupBy<string, string>((string path) => Path.GetFileName(path), StringComparer.OrdinalIgnoreCase)
				where @group.Count() > 1
				select new PluginDllConflict(@group.Key, (from candidate in @group.Select(ToCandidate)
					orderby candidate.LastWriteTime descending
					select candidate).ToList()) into conflict
				orderby conflict.Candidates[0].LastWriteTime descending
				select conflict).ToList();
		}
		catch (Exception)
		{
			return Array.Empty<PluginDllConflict>();
		}
	}

	public static bool TryRemovePlugin(string dllPath, out string errorMessage)
	{
		errorMessage = string.Empty;
		string directoryName = Path.GetDirectoryName(dllPath);
		string text = (string.IsNullOrEmpty(directoryName) ? null : Path.Combine(directoryName, "config.ini"));
		try
		{
			if (File.Exists(dllPath))
			{
				File.Delete(dllPath);
			}
			if (text != null && File.Exists(text))
			{
				File.Delete(text);
			}
			if (!string.IsNullOrEmpty(directoryName) && Directory.Exists(directoryName) && !Directory.EnumerateFileSystemEntries(directoryName).Any())
			{
				Directory.Delete(directoryName);
			}
			return true;
		}
		catch (Exception ex)
		{
			string text2 = FileLockHelper.FindLockedFile(dllPath, text);
			errorMessage = ((text2 != null) ? FileLockHelper.GetLockedFileMessage(text2) : ex.Message);
			return false;
		}
	}

	public static string BuildConflictReport(IReadOnlyList<PluginDllConflict> conflicts)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("PluginDllConflict_Message".GetLocalized());
		stringBuilder.AppendLine();
		foreach (PluginDllConflict conflict in conflicts)
		{
			stringBuilder.AppendLine(string.Format("PluginDllConflict_DllNameFormat".GetLocalized(), conflict.DllName));
			for (int i = 0; i < conflict.Candidates.Count; i++)
			{
				PluginDllCandidate pluginDllCandidate = conflict.Candidates[i];
				string localized = ((i == 0) ? "PluginDllConflict_NewestBadge" : "PluginDllConflict_OlderBadge").GetLocalized();
				StringBuilder stringBuilder2 = stringBuilder;
				StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(9, 3, stringBuilder2);
				handler.AppendLiteral("  [");
				handler.AppendFormatted(localized);
				handler.AppendLiteral("] ");
				handler.AppendFormatted(pluginDllCandidate.FilePath);
				handler.AppendLiteral("    ");
				handler.AppendFormatted(pluginDllCandidate.LastWriteTime, "yyyy-MM-dd HH:mm:ss");
				stringBuilder2.AppendLine(ref handler);
			}
			stringBuilder.AppendLine();
		}
		stringBuilder.Append("PluginDllConflict_Hint".GetLocalized());
		return stringBuilder.ToString();
	}

	private static bool IsActiveDll(string path)
	{
		return string.Equals(Path.GetExtension(path), ".dll", StringComparison.OrdinalIgnoreCase);
	}

	private static bool IsMainPluginDll(string path)
	{
		return string.Equals(Path.GetFileName(path), "FufuLauncher.UnlockerIsland.dll", StringComparison.OrdinalIgnoreCase);
	}

	private static bool IsPluginDll(string dllPath)
	{
		string directoryName = Path.GetDirectoryName(dllPath);
		if (string.IsNullOrEmpty(directoryName))
		{
			return false;
		}
		string path = Path.Combine(directoryName, "config.ini");
		if (!File.Exists(path))
		{
			return false;
		}
		try
		{
			if (!new IniFile(path).ReadAll().TryGetValue("General", out Dictionary<string, string> value))
			{
				return false;
			}
			if (!value.TryGetValue("File", out var value2) || string.IsNullOrWhiteSpace(value2))
			{
				return false;
			}
			return string.Equals(Path.GetFileName(value2.Trim()), Path.GetFileName(dllPath), StringComparison.OrdinalIgnoreCase);
		}
		catch (Exception)
		{
			return false;
		}
	}

	private static PluginDllCandidate ToCandidate(string path)
	{
		FileInfo fileInfo = new FileInfo(path);
		return new PluginDllCandidate(path, fileInfo.LastWriteTime);
	}
}
