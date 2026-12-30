using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace FufuLauncher.Helpers;

public static class AppPaths
{
	private static string _dataDir;

	private static string _cacheDir;

	public static string RootDir { get; }

	public static string SettingsDir => Path.Combine(RootDir, "Settings");

	public static string DataDir => _dataDir;

	public static string CacheDir => _cacheDir;

	private static string PathsConfigFile => Path.Combine(SettingsDir, "paths.json");

	public static string LocalSettingsDb => Path.Combine(DataDir, "LocalSettings.db");

	public static string GameAccountsFile => Path.Combine(DataDir, "game_accounts.json");

	public static string GachaDataFile => Path.Combine(DataDir, "gacha_data.json");

	public static string MetadataDb => Path.Combine(DataDir, "metadata.db");

	public static string GamePlayTimeFile => Path.Combine(DataDir, "game_play_time.json");

	public static string LegacyFufuConfigFile => Path.Combine(DataDir, "FufuConfig.cfg");

	public static string InventoryCacheFile => Path.Combine(DataDir, "inventory_cache.json");

	public static string MiHoYoDeviceFile => Path.Combine(DataDir, "mihoyo_device.json");

	public static string ServerCacheDir => Path.Combine(CacheDir, "ServerCache");

	public static string VerifyCacheDir => Path.Combine(CacheDir, "VerifyCache");

	public static string PluginPresetsDir => Path.Combine(DataDir, "PluginPresets");

	public static string PluginConfigBaselineDir => Path.Combine(DataDir, "PluginConfigBaseline");

	public static string MainPluginConfigBaselineFile => Path.Combine(PluginConfigBaselineDir, "FuFuPlugin.config.bin");

	public static bool IsFirstRun { get; private set; }

	public static string? MissingDataDir { get; private set; }

	public static string? MissingCacheDir { get; private set; }

	public static bool HasMissingPaths
	{
		get
		{
			if (MissingDataDir == null)
			{
				return MissingCacheDir != null;
			}
			return true;
		}
	}

	static AppPaths()
	{
		RootDir = LocalProfile.Root;
		_dataDir = Path.Combine(RootDir, "Data");
		_cacheDir = Path.Combine(RootDir, "Cache");
	}

	public static void EnsureDirectories()
	{
		Directory.CreateDirectory(SettingsDir);
		LoadCustomPaths();
		string text = Path.Combine(RootDir, "Data");
		string text2 = Path.Combine(RootDir, "Cache");
		if (!Directory.Exists(_dataDir) && !string.Equals(_dataDir, text, StringComparison.OrdinalIgnoreCase))
		{
			MissingDataDir = _dataDir;
		}
		if (!Directory.Exists(_cacheDir) && !string.Equals(_cacheDir, text2, StringComparison.OrdinalIgnoreCase))
		{
			MissingCacheDir = _cacheDir;
		}
		ValidateOrFallbackDataDir();
		ValidateOrFallbackCacheDir();
		IsFirstRun = !File.Exists(PathsConfigFile) && !File.Exists(LocalSettingsDb);
		Directory.CreateDirectory(DataDir);
		Directory.CreateDirectory(CacheDir);
		if (IsFirstRun)
		{
			try
			{
				WritePathsConfig(_dataDir, _cacheDir);
				return;
			}
			catch (Exception)
			{
				return;
			}
		}
		if (!string.Equals(text, _dataDir, StringComparison.OrdinalIgnoreCase) && Directory.Exists(text) && !ArePathsOverlapping(text, _dataDir) && MoveDirectoryContents(text, _dataDir))
		{
			TryDeleteEmptyDirectory(text);
		}
		if (!string.Equals(text2, _cacheDir, StringComparison.OrdinalIgnoreCase) && Directory.Exists(text2) && !ArePathsOverlapping(text2, _cacheDir) && MoveDirectoryContents(text2, _cacheDir))
		{
			TryDeleteEmptyDirectory(text2);
		}
		MigrateOldFiles();
	}

	public static void FinalizeFirstRun()
	{
		IsFirstRun = false;
	}

	public static void SaveCustomPaths(string newDataDir, string newCacheDir)
	{
		string dataDir = _dataDir;
		string cacheDir = _cacheDir;
		Directory.CreateDirectory(newDataDir);
		Directory.CreateDirectory(newCacheDir);
		bool flag = true;
		bool flag2 = true;
		if (!string.Equals(dataDir, newDataDir, StringComparison.OrdinalIgnoreCase) && !ArePathsOverlapping(dataDir, newDataDir))
		{
			flag = MoveDirectoryContents(dataDir, newDataDir);
		}
		if (!string.Equals(cacheDir, newCacheDir, StringComparison.OrdinalIgnoreCase) && !ArePathsOverlapping(cacheDir, newCacheDir))
		{
			flag2 = MoveDirectoryContents(cacheDir, newCacheDir);
		}
		_dataDir = newDataDir;
		_cacheDir = newCacheDir;
		WritePathsConfig(newDataDir, newCacheDir);
		Environment.SetEnvironmentVariable("WEBVIEW2_USER_DATA_FOLDER", Path.Combine(newCacheDir, "WebView2Data"));
		if (flag && !string.Equals(dataDir, newDataDir, StringComparison.OrdinalIgnoreCase))
		{
			TryDeleteEmptyDirectory(dataDir);
		}
		if (flag2 && !string.Equals(cacheDir, newCacheDir, StringComparison.OrdinalIgnoreCase))
		{
			TryDeleteEmptyDirectory(cacheDir);
		}
	}

	private static void TryDeleteEmptyDirectory(string dir)
	{
		try
		{
			if (Directory.Exists(dir) && Directory.GetFileSystemEntries(dir).Length == 0)
			{
				Directory.Delete(dir, recursive: false);
			}
		}
		catch
		{
		}
	}

	private static void WritePathsConfig(string dataDir, string cacheDir)
	{
		Directory.CreateDirectory(SettingsDir);
		Dictionary<string, string> value = new Dictionary<string, string>
		{
			["DataDir"] = dataDir,
			["CacheDir"] = cacheDir
		};
		File.WriteAllText(PathsConfigFile, JsonSerializer.Serialize(value));
	}

	public static string? ValidateCustomPaths(string dataPath, string cachePath)
	{
		string localized = "AgreementPage_UserDataDir".GetLocalized();
		string localized2 = "AgreementPage_CacheDir".GetLocalized();
		if (string.IsNullOrWhiteSpace(dataPath))
		{
			return string.Format("StoragePath_Error_Empty".GetLocalized(), localized);
		}
		if (string.IsNullOrWhiteSpace(cachePath))
		{
			return string.Format("StoragePath_Error_Empty".GetLocalized(), localized2);
		}
		string normalized;
		string text = TryNormalizeDirectory(dataPath, localized, out normalized);
		if (text != null)
		{
			return text;
		}
		string normalized2;
		string text2 = TryNormalizeDirectory(cachePath, localized2, out normalized2);
		if (text2 != null)
		{
			return text2;
		}
		if (string.Equals(normalized, normalized2, StringComparison.OrdinalIgnoreCase))
		{
			return string.Format("StoragePath_Error_Same".GetLocalized(), localized, localized2, dataPath);
		}
		if (normalized.StartsWith(normalized2, StringComparison.OrdinalIgnoreCase) || normalized2.StartsWith(normalized, StringComparison.OrdinalIgnoreCase))
		{
			return string.Format("StoragePath_Error_Nested".GetLocalized(), localized, dataPath, localized2, cachePath);
		}
		string text3 = NormalizeDirectory(AppContext.BaseDirectory);
		string arg = AppContext.BaseDirectory.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
		if (normalized.StartsWith(text3, StringComparison.OrdinalIgnoreCase))
		{
			return string.Format("StoragePath_Error_UnderAppDir".GetLocalized(), localized, dataPath, arg);
		}
		if (normalized2.StartsWith(text3, StringComparison.OrdinalIgnoreCase))
		{
			return string.Format("StoragePath_Error_UnderAppDir".GetLocalized(), localized2, cachePath, arg);
		}
		if (text3.StartsWith(normalized, StringComparison.OrdinalIgnoreCase))
		{
			return string.Format("StoragePath_Error_ParentOfAppDir".GetLocalized(), localized, dataPath, arg);
		}
		if (text3.StartsWith(normalized2, StringComparison.OrdinalIgnoreCase))
		{
			return string.Format("StoragePath_Error_ParentOfAppDir".GetLocalized(), localized2, cachePath, arg);
		}
		if (string.Equals(Path.GetPathRoot(dataPath), normalized, StringComparison.OrdinalIgnoreCase))
		{
			return string.Format("StoragePath_Error_DriveRoot".GetLocalized(), localized, dataPath);
		}
		if (string.Equals(Path.GetPathRoot(cachePath), normalized2, StringComparison.OrdinalIgnoreCase))
		{
			return string.Format("StoragePath_Error_DriveRoot".GetLocalized(), localized2, cachePath);
		}
		return null;
	}

	private static string? TryNormalizeDirectory(string path, string label, out string normalized)
	{
		try
		{
			normalized = NormalizeDirectory(path);
			return null;
		}
		catch (Exception ex)
		{
			normalized = string.Empty;
			return string.Format("StoragePath_Error_Invalid".GetLocalized(), label, path, ex.Message);
		}
	}

	private static string NormalizeDirectory(string path)
	{
		return Path.GetFullPath(path).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar) + Path.DirectorySeparatorChar;
	}

	private static bool ArePathsOverlapping(string path1, string path2)
	{
		try
		{
			string text = NormalizeDirectory(path1);
			string text2 = NormalizeDirectory(path2);
			return text.StartsWith(text2, StringComparison.OrdinalIgnoreCase) || text2.StartsWith(text, StringComparison.OrdinalIgnoreCase);
		}
		catch
		{
			return true;
		}
	}

	private static bool IsSubdirectoryOf(string candidate, string parent)
	{
		string text = NormalizeDirectory(candidate);
		string value = NormalizeDirectory(parent);
		return text.StartsWith(value, StringComparison.OrdinalIgnoreCase);
	}

	private static bool MoveDirectoryContents(string sourceDir, string destDir)
	{
		bool result = true;
		try
		{
			if (!Directory.Exists(sourceDir))
			{
				return true;
			}
			if (IsSubdirectoryOf(destDir, sourceDir))
			{
				return false;
			}
			Directory.CreateDirectory(destDir);
			string[] files = Directory.GetFiles(sourceDir, "*", SearchOption.TopDirectoryOnly);
			foreach (string text in files)
			{
				string text2 = Path.Combine(destDir, Path.GetFileName(text));
				try
				{
					if (!File.Exists(text2))
					{
						File.Copy(text, text2, overwrite: false);
					}
					if (File.Exists(text2))
					{
						File.Delete(text);
					}
				}
				catch (Exception)
				{
					result = false;
				}
			}
			files = Directory.GetDirectories(sourceDir, "*", SearchOption.TopDirectoryOnly);
			foreach (string text3 in files)
			{
				string fullPath = Path.GetFullPath(text3);
				if (!string.Equals(b: Path.GetFullPath(destDir).TrimEnd(Path.DirectorySeparatorChar), a: fullPath.TrimEnd(Path.DirectorySeparatorChar), comparisonType: StringComparison.OrdinalIgnoreCase))
				{
					string destDir2 = Path.Combine(destDir, Path.GetFileName(text3));
					if (!MoveDirectoryContents(text3, destDir2))
					{
						result = false;
					}
				}
			}
			try
			{
				if (Directory.GetFileSystemEntries(sourceDir).Length == 0)
				{
					Directory.Delete(sourceDir, recursive: false);
				}
			}
			catch
			{
			}
		}
		catch (Exception)
		{
			result = false;
		}
		return result;
	}

	private static void LoadCustomPaths()
	{
		try
		{
			if (!File.Exists(PathsConfigFile))
			{
				return;
			}
			Dictionary<string, string> dictionary = JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllText(PathsConfigFile));
			if (dictionary != null)
			{
				if (dictionary.TryGetValue("DataDir", out var value) && !string.IsNullOrWhiteSpace(value))
				{
					_dataDir = value;
				}
				if (dictionary.TryGetValue("CacheDir", out var value2) && !string.IsNullOrWhiteSpace(value2))
				{
					_cacheDir = value2;
				}
			}
		}
		catch (Exception)
		{
		}
	}

	private static void ValidateOrFallbackDataDir()
	{
		if (string.IsNullOrWhiteSpace(_dataDir))
		{
			_dataDir = Path.Combine(RootDir, "Data");
		}
		try
		{
			Directory.CreateDirectory(_dataDir);
			string path = Path.Combine(_dataDir, $".write_test_{Environment.ProcessId}.tmp");
			File.WriteAllText(path, "ok");
			File.Delete(path);
		}
		catch (Exception)
		{
			string dataDir = Path.Combine(RootDir, "Data");
			MissingDataDir = _dataDir;
			_dataDir = dataDir;
			try
			{
				Directory.CreateDirectory(_dataDir);
			}
			catch (Exception)
			{
			}
		}
	}

	private static void ValidateOrFallbackCacheDir()
	{
		if (string.IsNullOrWhiteSpace(_cacheDir))
		{
			_cacheDir = Path.Combine(RootDir, "Cache");
		}
		try
		{
			Directory.CreateDirectory(_cacheDir);
			string path = Path.Combine(_cacheDir, $".write_test_{Environment.ProcessId}.tmp");
			File.WriteAllText(path, "ok");
			File.Delete(path);
		}
		catch (Exception)
		{
			string cacheDir = Path.Combine(RootDir, "Cache");
			MissingCacheDir = _cacheDir;
			_cacheDir = cacheDir;
			try
			{
				Directory.CreateDirectory(_cacheDir);
			}
			catch (Exception)
			{
			}
		}
	}

	private static void MigrateOldFiles()
	{
		MoveFileIfExists(Path.Combine(Path.Combine(RootDir, "ApplicationData"), "LocalSettings.db"), LocalSettingsDb);
		MoveFileIfExists(Path.Combine(RootDir, "game_accounts.json"), GameAccountsFile);
		string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Personal), "fufu");
		if (Directory.Exists(text))
		{
			MoveFileIfExists(Path.Combine(text, "gacha_data.json"), GachaDataFile);
			MoveFileIfExists(Path.Combine(text, "metadata.db"), MetadataDb);
			if (!File.Exists(GamePlayTimeFile))
			{
				MoveFileIfExists(Path.Combine(text, "FufuConfig.cfg"), LegacyFufuConfigFile);
			}
		}
		string baseDirectory = AppContext.BaseDirectory;
		MoveFileIfExists(Path.Combine(baseDirectory, "Data", "inventory_cache.json"), InventoryCacheFile);
		MoveFileIfExists(Path.Combine(baseDirectory, "browser_config.json"), Path.Combine(DataDir, "browser_config.json"));
		MoveFileIfExists(Path.Combine(baseDirectory, "user.config.json"), Path.Combine(DataDir, "user.config.json"));
		try
		{
			string[] files = Directory.GetFiles(baseDirectory, "config_*.json");
			foreach (string text2 in files)
			{
				string destination = Path.Combine(DataDir, Path.GetFileName(text2));
				MoveFileIfExists(text2, destination);
			}
			files = Directory.GetFiles(baseDirectory, "display_*.json");
			foreach (string text3 in files)
			{
				string destination2 = Path.Combine(DataDir, Path.GetFileName(text3));
				MoveFileIfExists(text3, destination2);
			}
		}
		catch (Exception)
		{
		}
	}

	private static void MoveFileIfExists(string source, string destination)
	{
		try
		{
			if (File.Exists(source) && !File.Exists(destination))
			{
				string directoryName = Path.GetDirectoryName(destination);
				if (!string.IsNullOrEmpty(directoryName))
				{
					Directory.CreateDirectory(directoryName);
				}
				File.Move(source, destination);
			}
		}
		catch (Exception)
		{
		}
	}
}
