using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using FufuLauncher.Data.Entities;
using FufuLauncher.Helpers;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace FufuLauncher.Data.Repositories;

public class MetadataRepository
{
	private static readonly object _migrateLock = new object();

	private static readonly ConcurrentDictionary<string, bool> _migratedPaths = new ConcurrentDictionary<string, bool>(StringComparer.OrdinalIgnoreCase);

	private string DbPath => AppPaths.MetadataDb;

	private MetadataDbContext CreateContext()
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
		return new MetadataDbContext(dbPath);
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
			bool flag = false;
			try
			{
				using SqliteConnection sqliteConnection = new SqliteConnection(SqlitePaths.BuildConnectionString(dbPath));
				sqliteConnection.Open();
				using SqliteCommand sqliteCommand = sqliteConnection.CreateCommand();
				sqliteCommand.CommandText = "SELECT COUNT(*) FROM sqlite_master WHERE type='table' AND name='Metadata';";
				flag = (long)sqliteCommand.ExecuteScalar() > 0;
			}
			catch
			{
			}
			if (flag)
			{
				using MetadataDbContext metadataDbContext = new MetadataDbContext(dbPath);
				metadataDbContext.Database.ExecuteSqlRaw("CREATE TABLE IF NOT EXISTS __EFMigrationsHistory (MigrationId TEXT PRIMARY KEY, ProductVersion TEXT);");
				metadataDbContext.Database.ExecuteSqlRaw("INSERT OR IGNORE INTO __EFMigrationsHistory VALUES ('20240716000000_InitialCreate', '8.0.28');");
			}
			else
			{
				using MetadataDbContext metadataDbContext2 = new MetadataDbContext(dbPath);
				metadataDbContext2.Database.EnsureCreated();
			}
			EnsureGachaPoolMetadataSchema(dbPath);
			using MetadataDbContext metadataDbContext3 = new MetadataDbContext(dbPath);
			metadataDbContext3.Database.ExecuteSqlRaw("CREATE TABLE IF NOT EXISTS __EFMigrationsHistory (MigrationId TEXT PRIMARY KEY, ProductVersion TEXT);");
			metadataDbContext3.Database.ExecuteSqlRaw("INSERT OR IGNORE INTO __EFMigrationsHistory VALUES ('20240716000000_InitialCreate', '8.0.28');");
			metadataDbContext3.Database.ExecuteSqlRaw("INSERT OR IGNORE INTO __EFMigrationsHistory VALUES ('20261008000000_AddGachaPoolPresentation', '8.0.28');");
		}
		catch (Exception)
		{
			try
			{
				EnsureGachaPoolMetadataSchema(dbPath);
				using MetadataDbContext metadataDbContext4 = new MetadataDbContext(dbPath);
				metadataDbContext4.Database.ExecuteSqlRaw("CREATE TABLE IF NOT EXISTS __EFMigrationsHistory (MigrationId TEXT PRIMARY KEY, ProductVersion TEXT);");
				metadataDbContext4.Database.ExecuteSqlRaw("INSERT OR IGNORE INTO __EFMigrationsHistory VALUES ('20240716000000_InitialCreate', '8.0.28');");
				metadataDbContext4.Database.ExecuteSqlRaw("INSERT OR IGNORE INTO __EFMigrationsHistory VALUES ('20261008000000_AddGachaPoolPresentation', '8.0.28');");
			}
			catch (Exception)
			{
			}
		}
	}

	private static void EnsureGachaPoolMetadataSchema(string dbPath)
	{
		using SqliteConnection sqliteConnection = new SqliteConnection(SqlitePaths.BuildConnectionString(dbPath));
		sqliteConnection.Open();
		using (SqliteCommand sqliteCommand = sqliteConnection.CreateCommand())
		{
			sqliteCommand.CommandText = "CREATE TABLE IF NOT EXISTS \"GachaPoolMetadata\" (\n    \"Version\" TEXT NOT NULL,\n    \"PoolType\" TEXT NOT NULL,\n    \"PoolName\" TEXT NOT NULL DEFAULT '',\n    \"BannerImageUrl\" TEXT NOT NULL DEFAULT '',\n    \"StartTime\" TEXT NOT NULL,\n    \"EndTime\" TEXT NOT NULL,\n    \"UpItems\" TEXT NOT NULL,\n    \"UpItemNames\" TEXT NOT NULL DEFAULT '[]',\n    CONSTRAINT \"PK_GachaPoolMetadata\" PRIMARY KEY (\"Version\", \"PoolType\")\n);";
			sqliteCommand.ExecuteNonQuery();
		}
		EnsureColumn(sqliteConnection, "PoolName");
		EnsureColumn(sqliteConnection, "BannerImageUrl");
	}

	private static void EnsureColumn(SqliteConnection connection, string columnName)
	{
		bool flag = false;
		using (SqliteCommand sqliteCommand = connection.CreateCommand())
		{
			sqliteCommand.CommandText = "PRAGMA table_info(\"GachaPoolMetadata\");";
			using SqliteDataReader sqliteDataReader = sqliteCommand.ExecuteReader();
			while (sqliteDataReader.Read())
			{
				if (string.Equals(sqliteDataReader.GetString(1), columnName, StringComparison.OrdinalIgnoreCase))
				{
					flag = true;
					break;
				}
			}
		}
		if (flag)
		{
			return;
		}
		using SqliteCommand sqliteCommand2 = connection.CreateCommand();
		sqliteCommand2.CommandText = "ALTER TABLE \"GachaPoolMetadata\" ADD COLUMN \"" + columnName + "\" TEXT NOT NULL DEFAULT '';";
		sqliteCommand2.ExecuteNonQuery();
	}

	public List<MetadataEntity> GetAllMetadata()
	{
		try
		{
			using MetadataDbContext metadataDbContext = CreateContext();
			return metadataDbContext.Metadata.ToList();
		}
		catch (Exception)
		{
			return new List<MetadataEntity>();
		}
	}

	public void UpsertMetadata(List<MetadataEntity> items)
	{
		using MetadataDbContext metadataDbContext = CreateContext();
		foreach (MetadataEntity item in items)
		{
			MetadataEntity metadataEntity = metadataDbContext.Metadata.Find(item.Name);
			if (metadataEntity != null)
			{
				metadataEntity.ImgSrc = item.ImgSrc;
				metadataEntity.ElementSrc = item.ElementSrc;
				metadataEntity.Type = item.Type;
				metadataEntity.Rank = item.Rank;
				metadataEntity.ItemId = item.ItemId;
			}
			else
			{
				metadataDbContext.Metadata.Add(item);
			}
		}
		metadataDbContext.SaveChanges();
	}

	public List<string> GetDistinctUids()
	{
		try
		{
			using MetadataDbContext metadataDbContext = CreateContext();
			return (from u in metadataDbContext.GachaLogs.Select((GachaLogEntity l) => l.Uid).Distinct()
				orderby u
				select u).ToList();
		}
		catch
		{
			return new List<string>();
		}
	}

	public List<GachaLogEntity> GetGachaLogsByUid(string uid)
	{
		try
		{
			using MetadataDbContext metadataDbContext = CreateContext();
			return metadataDbContext.GachaLogs.Where((GachaLogEntity l) => l.Uid == uid).ToList();
		}
		catch (Exception)
		{
			return new List<GachaLogEntity>();
		}
	}

	public void ReplaceGachaLogs(string uid, List<GachaLogEntity> logs)
	{
		using MetadataDbContext metadataDbContext = CreateContext();
		IQueryable<GachaLogEntity> entities = metadataDbContext.GachaLogs.Where((GachaLogEntity l) => l.Uid == uid);
		metadataDbContext.GachaLogs.RemoveRange(entities);
		foreach (GachaLogEntity log in logs)
		{
			log.Uid = uid;
			metadataDbContext.GachaLogs.Add(log);
		}
		metadataDbContext.SaveChanges();
	}

	public void InsertOrIgnoreGachaLogs(List<GachaLogEntity> logs)
	{
		using MetadataDbContext metadataDbContext = CreateContext();
		HashSet<string> hashSet = (from l in metadataDbContext.GachaLogs
			where logs.Select((GachaLogEntity x) => x.Id).Contains(l.Id)
			select l.Id).ToHashSet();
		foreach (GachaLogEntity log in logs)
		{
			if (!hashSet.Contains(log.Id))
			{
				metadataDbContext.GachaLogs.Add(log);
			}
		}
		metadataDbContext.SaveChanges();
	}

	public void DeleteGachaLogsByUid(string uid)
	{
		using MetadataDbContext metadataDbContext = CreateContext();
		IQueryable<GachaLogEntity> entities = metadataDbContext.GachaLogs.Where((GachaLogEntity l) => l.Uid == uid);
		metadataDbContext.GachaLogs.RemoveRange(entities);
		metadataDbContext.SaveChanges();
	}

	public bool HasPoolMetadata()
	{
		try
		{
			using MetadataDbContext metadataDbContext = CreateContext();
			return metadataDbContext.GachaPoolMetadata.Any((GachaPoolMetadataEntity pool) => pool.BannerImageUrl != string.Empty);
		}
		catch
		{
			return false;
		}
	}

	public List<GachaPoolMetadataEntity> GetPoolMetadataByType(params string[] poolTypes)
	{
		try
		{
			using MetadataDbContext metadataDbContext = CreateContext();
			return (from p in metadataDbContext.GachaPoolMetadata
				where ((ReadOnlySpan<string>)poolTypes).Contains(p.PoolType)
				orderby p.StartTime descending
				select p).ToList();
		}
		catch (Exception)
		{
			return new List<GachaPoolMetadataEntity>();
		}
	}

	public void ReplacePoolMetadata(string poolType, List<GachaPoolMetadataEntity> pools)
	{
		using MetadataDbContext metadataDbContext = CreateContext();
		using IDbContextTransaction dbContextTransaction = metadataDbContext.Database.BeginTransaction();
		metadataDbContext.GachaPoolMetadata.Where((GachaPoolMetadataEntity pool) => pool.PoolType == poolType).ExecuteDelete();
		foreach (GachaPoolMetadataEntity pool in pools)
		{
			pool.PoolType = poolType;
			metadataDbContext.GachaPoolMetadata.Add(pool);
		}
		metadataDbContext.SaveChanges();
		dbContextTransaction.Commit();
	}
}
