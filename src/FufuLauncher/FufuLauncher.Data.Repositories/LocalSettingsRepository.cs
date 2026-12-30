using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using FufuLauncher.Data.Entities;
using FufuLauncher.Helpers;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace FufuLauncher.Data.Repositories;

public class LocalSettingsRepository
{
	private static readonly object _migrateLock = new object();

	private static readonly ConcurrentDictionary<string, bool> _migratedPaths = new ConcurrentDictionary<string, bool>(StringComparer.OrdinalIgnoreCase);

	private string DbPath => AppPaths.LocalSettingsDb;

	private LocalSettingsDbContext CreateContext()
	{
		string dbPath = DbPath;
		if (!_migratedPaths.ContainsKey(dbPath))
		{
			lock (_migrateLock)
			{
				if (!_migratedPaths.ContainsKey(dbPath))
				{
					PerformMigration(dbPath);
					_migratedPaths[dbPath] = true;
				}
			}
		}
		return new LocalSettingsDbContext(dbPath);
	}

	private static void EnsureSettingsTable(string dbPath)
	{
		using SqliteConnection sqliteConnection = new SqliteConnection(SqlitePaths.BuildConnectionString(dbPath));
		sqliteConnection.Open();
		using SqliteCommand sqliteCommand = sqliteConnection.CreateCommand();
		sqliteCommand.CommandText = "CREATE TABLE IF NOT EXISTS \"Settings\" (\"Key\" TEXT NOT NULL PRIMARY KEY, \"Value\" TEXT);";
		sqliteCommand.ExecuteNonQuery();
	}

	private void PerformMigration(string dbPath)
	{
		try
		{
			string directoryName = Path.GetDirectoryName(dbPath);
			if (!string.IsNullOrEmpty(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
			EnsureSettingsTable(dbPath);
			using LocalSettingsDbContext localSettingsDbContext = new LocalSettingsDbContext(dbPath);
			localSettingsDbContext.Database.ExecuteSqlRaw("CREATE TABLE IF NOT EXISTS __EFMigrationsHistory (MigrationId TEXT PRIMARY KEY, ProductVersion TEXT);");
			localSettingsDbContext.Database.ExecuteSqlRaw("INSERT OR IGNORE INTO __EFMigrationsHistory VALUES ('20240716000000_InitialCreate', '8.0.28');");
		}
		catch (Exception)
		{
			try
			{
				EnsureSettingsTable(dbPath);
				using LocalSettingsDbContext localSettingsDbContext2 = new LocalSettingsDbContext(dbPath);
				localSettingsDbContext2.Database.ExecuteSqlRaw("CREATE TABLE IF NOT EXISTS __EFMigrationsHistory (MigrationId TEXT PRIMARY KEY, ProductVersion TEXT);");
				localSettingsDbContext2.Database.ExecuteSqlRaw("INSERT OR IGNORE INTO __EFMigrationsHistory VALUES ('20240716000000_InitialCreate', '8.0.28');");
			}
			catch (Exception)
			{
			}
		}
	}

	public Dictionary<string, string> GetAllSettings()
	{
		try
		{
			using LocalSettingsDbContext localSettingsDbContext = CreateContext();
			return localSettingsDbContext.Settings.ToDictionary((SettingEntity s) => s.Key, (SettingEntity s) => s.Value ?? string.Empty);
		}
		catch (Exception)
		{
			return new Dictionary<string, string>();
		}
	}

	public async Task<(bool Success, bool Found, string Value)> TryGetSettingAsync(string key)
	{
		try
		{
			using LocalSettingsDbContext context = CreateContext();
			SettingEntity settingEntity = await context.Settings.FindAsync(key);
			return (settingEntity == null) ? (Success: true, Found: false, Value: string.Empty) : (Success: true, Found: true, Value: settingEntity.Value ?? string.Empty);
		}
		catch (Exception)
		{
			return (Success: false, Found: false, Value: string.Empty);
		}
	}

	public async Task<(bool Success, Dictionary<string, string> Values)> TryGetAllSettingsAsync()
	{
		try
		{
			using LocalSettingsDbContext context = CreateContext();
			return (Success: true, Values: (await context.Settings.ToListAsync()).ToDictionary((SettingEntity s) => s.Key, (SettingEntity s) => s.Value ?? string.Empty));
		}
		catch (Exception)
		{
			return (Success: false, Values: new Dictionary<string, string>());
		}
	}

	public async Task UpsertSettingAsync(string key, string value)
	{
		using LocalSettingsDbContext context = CreateContext();
		SettingEntity settingEntity = await context.Settings.FindAsync(key);
		if (settingEntity != null)
		{
			settingEntity.Value = value;
		}
		else
		{
			context.Settings.Add(new SettingEntity
			{
				Key = key,
				Value = value
			});
		}
		await context.SaveChangesAsync();
	}

	public async Task<bool> DeleteSettingAsync(string key)
	{
		_ = 1;
		try
		{
			using LocalSettingsDbContext context = CreateContext();
			SettingEntity settingEntity = await context.Settings.FindAsync(key);
			if (settingEntity != null)
			{
				context.Settings.Remove(settingEntity);
				await context.SaveChangesAsync();
			}
			return true;
		}
		catch (Exception)
		{
			return false;
		}
	}

	public async Task<List<SettingEntity>> GetAllSettingEntitiesAsync()
	{
		try
		{
			using LocalSettingsDbContext context = CreateContext();
			return await context.Settings.ToListAsync();
		}
		catch (Exception)
		{
			return new List<SettingEntity>();
		}
	}

	public async Task ReplaceAllSettingsAsync(List<SettingEntity> settings)
	{
		using LocalSettingsDbContext context = CreateContext();
		context.Settings.RemoveRange(context.Settings);
		foreach (SettingEntity setting in settings)
		{
			if (!string.IsNullOrWhiteSpace(setting.Key))
			{
				context.Settings.Add(setting);
			}
		}
		await context.SaveChangesAsync();
	}
}
