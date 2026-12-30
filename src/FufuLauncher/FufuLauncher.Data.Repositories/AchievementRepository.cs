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

public class AchievementRepository
{
	private string? _overridePath;

	private static readonly object _migrateLock = new object();

	private static readonly ConcurrentDictionary<string, bool> _migratedPaths = new ConcurrentDictionary<string, bool>(StringComparer.OrdinalIgnoreCase);

	private string DbPath => _overridePath ?? Path.Combine(AppPaths.DataDir, "achievements.db");

	public void ChangeDatabase(string? newDbPath)
	{
		_overridePath = newDbPath;
	}

	public void InvalidateMigrationCache(string dbPath)
	{
		_migratedPaths.TryRemove(dbPath, out var _);
	}

	public static void ClearConnectionPool()
	{
		SqliteConnection.ClearAllPools();
	}

	private AchievementDbContext CreateContext()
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
		return new AchievementDbContext(dbPath);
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
				sqliteCommand.CommandText = "SELECT COUNT(*) FROM sqlite_master WHERE type='table' AND name='Categories';";
				flag = (long)sqliteCommand.ExecuteScalar() > 0;
			}
			catch
			{
			}
			if (flag)
			{
				using (AchievementDbContext achievementDbContext = new AchievementDbContext(dbPath))
				{
					achievementDbContext.Database.ExecuteSqlRaw("CREATE TABLE IF NOT EXISTS __EFMigrationsHistory (MigrationId TEXT PRIMARY KEY, ProductVersion TEXT);");
					achievementDbContext.Database.ExecuteSqlRaw("INSERT OR IGNORE INTO __EFMigrationsHistory VALUES ('20240716000000_InitialCreate', '8.0.28');");
					return;
				}
			}
			using AchievementDbContext achievementDbContext2 = new AchievementDbContext(dbPath);
			achievementDbContext2.Database.EnsureCreated();
		}
		catch (Exception)
		{
			try
			{
				using AchievementDbContext achievementDbContext3 = new AchievementDbContext(dbPath);
				achievementDbContext3.Database.ExecuteSqlRaw("CREATE TABLE IF NOT EXISTS __EFMigrationsHistory (MigrationId TEXT PRIMARY KEY, ProductVersion TEXT);");
				achievementDbContext3.Database.ExecuteSqlRaw("INSERT OR IGNORE INTO __EFMigrationsHistory VALUES ('20240716000000_InitialCreate', '8.0.28');");
			}
			catch (Exception)
			{
			}
		}
	}

	public List<AchievementCategoryEntity> GetAllCategories()
	{
		try
		{
			using AchievementDbContext achievementDbContext = CreateContext();
			return achievementDbContext.Categories.ToList();
		}
		catch (Exception)
		{
			return new List<AchievementCategoryEntity>();
		}
	}

	public void InsertOrIgnoreCategory(string name, string? iconUrl)
	{
		using AchievementDbContext achievementDbContext = CreateContext();
		if (!achievementDbContext.Categories.Any((AchievementCategoryEntity c) => c.Name == name))
		{
			achievementDbContext.Categories.Add(new AchievementCategoryEntity
			{
				Name = name,
				IconUrl = iconUrl
			});
			achievementDbContext.SaveChanges();
		}
	}

	public int InsertOrIgnoreCategories(IEnumerable<(string Name, string? IconUrl)> categories)
	{
		using AchievementDbContext achievementDbContext = CreateContext();
		HashSet<string> hashSet = achievementDbContext.Categories.Select((AchievementCategoryEntity c) => c.Name).ToHashSet();
		int num = 0;
		foreach (var (text, iconUrl) in categories)
		{
			if (!hashSet.Contains(text))
			{
				achievementDbContext.Categories.Add(new AchievementCategoryEntity
				{
					Name = text,
					IconUrl = iconUrl
				});
				hashSet.Add(text);
				num++;
			}
		}
		achievementDbContext.SaveChanges();
		return num;
	}

	public List<AchievementEntity> GetAllAchievements()
	{
		try
		{
			using AchievementDbContext achievementDbContext = CreateContext();
			return achievementDbContext.Achievements.ToList();
		}
		catch (Exception)
		{
			return new List<AchievementEntity>();
		}
	}

	public (int AddedCategories, int AddedAchievements, int UpdatedAchievements) SynchronizeCatalog(IEnumerable<(string Name, string? IconUrl)> categories, IReadOnlyCollection<AchievementEntity> achievements)
	{
		using AchievementDbContext achievementDbContext = CreateContext();
		using IDbContextTransaction dbContextTransaction = achievementDbContext.Database.BeginTransaction();
		Dictionary<string, AchievementCategoryEntity> dictionary = achievementDbContext.Categories.ToDictionary<AchievementCategoryEntity, string>((AchievementCategoryEntity c) => c.Name, StringComparer.Ordinal);
		int num = 0;
		foreach (var (text, iconUrl) in categories)
		{
			if (dictionary.TryGetValue(text, out var value))
			{
				value.IconUrl = iconUrl;
				continue;
			}
			value = new AchievementCategoryEntity
			{
				Name = text,
				IconUrl = iconUrl
			};
			achievementDbContext.Categories.Add(value);
			dictionary.Add(text, value);
			num++;
		}
		List<AchievementEntity> source = achievementDbContext.Achievements.OrderBy((AchievementEntity a) => a.Uid).ToList();
		Dictionary<AchievementEntity, AchievementIdentity> identities = source.ToDictionary((AchievementEntity a) => a, AchievementIdentity.FromEntity);
		ILookup<int, AchievementEntity> lookup = source.Where((AchievementEntity a) => a.Id > 0).ToLookup((AchievementEntity a) => a.Id);
		ILookup<AchievementIdentity, AchievementEntity> lookup2 = source.ToLookup((AchievementEntity a) => identities[a]);
		HashSet<AchievementEntity> matchedAchievements = new HashSet<AchievementEntity>();
		HashSet<(int, AchievementIdentity)> hashSet = new HashSet<(int, AchievementIdentity)>();
		int num2 = 0;
		int num3 = 0;
		foreach (AchievementEntity achievement in achievements)
		{
			AchievementIdentity identity = AchievementIdentity.FromEntity(achievement);
			if (!hashSet.Add((achievement.Id, identity)))
			{
				continue;
			}
			AchievementEntity achievementEntity = null;
			if (achievement.Id > 0)
			{
				List<AchievementEntity> source2 = lookup[achievement.Id].Where((AchievementEntity a) => !matchedAchievements.Contains(a)).ToList();
				achievementEntity = source2.FirstOrDefault((AchievementEntity a) => identities[a] == identity) ?? source2.FirstOrDefault((AchievementEntity a) => identities[a].StageIndex == identity.StageIndex) ?? source2.FirstOrDefault();
			}
			if (achievementEntity == null)
			{
				achievementEntity = lookup2[identity].FirstOrDefault((AchievementEntity a) => !matchedAchievements.Contains(a) && (!string.IsNullOrEmpty(identity.SeriesId) || achievement.Id <= 0 || a.Id <= 0 || a.Id == achievement.Id));
			}
			if (achievementEntity == null)
			{
				achievementDbContext.Achievements.Add(achievement);
				num2++;
				continue;
			}
			matchedAchievements.Add(achievementEntity);
			int num4 = ((achievement.Id > 0) ? achievement.Id : achievementEntity.Id);
			int num5 = ((achievement.MaxProgress > 0) ? achievement.MaxProgress : achievementEntity.MaxProgress);
			if (achievementEntity.Id != num4 || !(achievementEntity.Title == achievement.Title) || !(achievementEntity.CategoryName == achievement.CategoryName) || !(achievementEntity.RawJson == achievement.RawJson) || achievementEntity.MaxProgress != num5)
			{
				achievementEntity.Id = num4;
				achievementEntity.Title = achievement.Title;
				achievementEntity.CategoryName = achievement.CategoryName;
				achievementEntity.RawJson = achievement.RawJson;
				achievementEntity.MaxProgress = num5;
				num3++;
			}
		}
		achievementDbContext.SaveChanges();
		dbContextTransaction.Commit();
		return (AddedCategories: num, AddedAchievements: num2, UpdatedAchievements: num3);
	}

	public void InsertAchievement(AchievementEntity achievement)
	{
		using AchievementDbContext achievementDbContext = CreateContext();
		achievementDbContext.Achievements.Add(achievement);
		achievementDbContext.SaveChanges();
	}

	public void InsertAchievements(List<AchievementEntity> achievements)
	{
		using AchievementDbContext achievementDbContext = CreateContext();
		achievementDbContext.Achievements.AddRange(achievements);
		achievementDbContext.SaveChanges();
	}

	public void UpdateAchievement(int uid, bool isCompleted, int currentProgress, int maxProgress, long completionTimestamp)
	{
		using AchievementDbContext achievementDbContext = CreateContext();
		AchievementEntity achievementEntity = achievementDbContext.Achievements.Find(uid);
		if (achievementEntity != null)
		{
			achievementEntity.IsCompleted = (isCompleted ? 1 : 0);
			achievementEntity.CurrentProgress = currentProgress;
			achievementEntity.MaxProgress = maxProgress;
			achievementEntity.CompletionTimestamp = completionTimestamp;
			achievementDbContext.SaveChanges();
		}
	}

	public void UpdateAchievementsBatch(Dictionary<int, (bool IsCompleted, int CurrentProgress, int MaxProgress, long CompletionTimestamp)> updates)
	{
		using AchievementDbContext achievementDbContext = CreateContext();
		foreach (KeyValuePair<int, (bool, int, int, long)> update in updates)
		{
			update.Deconstruct(out var key, out var value);
			(bool, int, int, long) tuple = value;
			int num = key;
			bool item = tuple.Item1;
			int item2 = tuple.Item2;
			int item3 = tuple.Item3;
			long item4 = tuple.Item4;
			AchievementEntity achievementEntity = achievementDbContext.Achievements.Find(num);
			if (achievementEntity != null)
			{
				achievementEntity.IsCompleted = (item ? 1 : 0);
				achievementEntity.CurrentProgress = item2;
				achievementEntity.MaxProgress = item3;
				achievementEntity.CompletionTimestamp = item4;
			}
		}
		achievementDbContext.SaveChanges();
	}
}
