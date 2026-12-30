using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Microsoft.Data.Sqlite;

namespace FufuLauncher.Services;

public static class PluginConflictSettings
{
	public const string CheckEnabledKey = "PluginConflictCheckEnabled";

	public const string MainDllOnlyKey = "PluginConflictMainDllOnly";

	public static PluginConflictCheckOptions Read()
	{
		bool checkEnabled = true;
		bool mainDllOnly = true;
		try
		{
			string settingsDbPath = GetSettingsDbPath();
			if (File.Exists(settingsDbPath))
			{
				using SqliteConnection sqliteConnection = new SqliteConnection(new SqliteConnectionStringBuilder
				{
					DataSource = settingsDbPath,
					Mode = SqliteOpenMode.ReadOnly
				}.ToString());
				sqliteConnection.Open();
				checkEnabled = ReadBool(sqliteConnection, "PluginConflictCheckEnabled", defaultValue: true);
				mainDllOnly = ReadBool(sqliteConnection, "PluginConflictMainDllOnly", defaultValue: true);
			}
		}
		catch (Exception)
		{
		}
		return new PluginConflictCheckOptions(checkEnabled, mainDllOnly);
	}

	private static bool ReadBool(SqliteConnection connection, string key, bool defaultValue)
	{
		try
		{
			using SqliteCommand sqliteCommand = connection.CreateCommand();
			sqliteCommand.CommandText = "SELECT \"Value\" FROM \"Settings\" WHERE \"Key\" = $key LIMIT 1;";
			sqliteCommand.Parameters.AddWithValue("$key", key);
			if (!(sqliteCommand.ExecuteScalar() is string text))
			{
				return defaultValue;
			}
			string text2 = text.Trim();
			if (text2.Equals("true", StringComparison.OrdinalIgnoreCase) || text2 == "1")
			{
				return true;
			}
			if (text2.Equals("false", StringComparison.OrdinalIgnoreCase) || text2 == "0")
			{
				return false;
			}
			return defaultValue;
		}
		catch (Exception)
		{
			return defaultValue;
		}
	}

	private static string GetSettingsDbPath()
	{
		string root = LocalProfile.Root;
		string path = Path.Combine(root, "Data");
		try
		{
			string path2 = Path.Combine(root, "Settings", "paths.json");
			if (File.Exists(path2))
			{
				Dictionary<string, string> dictionary = JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllText(path2));
				if (dictionary != null && dictionary.TryGetValue("DataDir", out var value) && !string.IsNullOrWhiteSpace(value))
				{
					path = value;
				}
			}
		}
		catch (Exception)
		{
		}
		return Path.Combine(path, "LocalSettings.db");
	}
}
