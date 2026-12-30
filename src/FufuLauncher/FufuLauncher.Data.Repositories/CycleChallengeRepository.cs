using System;
using System.Collections.Generic;
using System.Data.Common;
using System.IO;
using System.Linq;
using FufuLauncher.Data.Entities;
using FufuLauncher.Helpers;
using FufuLauncher.Models.CycleChallenge;
using Microsoft.EntityFrameworkCore;

namespace FufuLauncher.Data.Repositories;

public sealed class CycleChallengeRepository
{
	private const int CurrentSchemaVersion = 1;

	private readonly string _dbPath;

	private readonly object _initLock = new object();

	private bool _initialized;

	private static readonly string[] SchemaV1 = new string[3]
	{
		"CREATE TABLE IF NOT EXISTS CycleChallengeRecord\n(\n    Uid        TEXT    NOT NULL,\n    Mode       INTEGER NOT NULL,\n    ScheduleId TEXT    NOT NULL,\n    AccountId  TEXT,\n    StartUtc   TEXT,\n    EndUtc     TEXT,\n    Summary    TEXT,\n    Payload    TEXT    NOT NULL,\n    FetchedAt  TEXT    NOT NULL,\n    ApiVersion TEXT,\n    CONSTRAINT PK_CycleChallengeRecord PRIMARY KEY (Uid, Mode, ScheduleId)\n);",
		"CREATE INDEX IF NOT EXISTS IX_CycleChallengeRecord_Lookup ON CycleChallengeRecord (Uid, Mode);",
		$"PRAGMA user_version = {1};"
	};

	public string DatabasePath => _dbPath;

	public CycleChallengeRepository()
		: this(Path.Combine(AppPaths.DataDir, "cycle_challenge.db"))
	{
	}

	public CycleChallengeRepository(string dbPath)
	{
		_dbPath = dbPath;
		string directoryName = Path.GetDirectoryName(_dbPath);
		if (!string.IsNullOrEmpty(directoryName))
		{
			Directory.CreateDirectory(directoryName);
		}
	}

	private CycleChallengeDbContext CreateContext()
	{
		return new CycleChallengeDbContext(_dbPath);
	}

	public void EnsureInitialized()
	{
		if (_initialized)
		{
			return;
		}
		lock (_initLock)
		{
			if (_initialized)
			{
				return;
			}
			using CycleChallengeDbContext cycleChallengeDbContext = CreateContext();
			DbConnection dbConnection = cycleChallengeDbContext.Database.GetDbConnection();
			dbConnection.Open();
			int num;
			using (DbCommand dbCommand = dbConnection.CreateCommand())
			{
				dbCommand.CommandText = "PRAGMA user_version;";
				num = Convert.ToInt32(dbCommand.ExecuteScalar() ?? ((object)0));
			}
			if (num < 1)
			{
				string[] schemaV = SchemaV1;
				foreach (string commandText in schemaV)
				{
					using DbCommand dbCommand2 = dbConnection.CreateCommand();
					dbCommand2.CommandText = commandText;
					dbCommand2.ExecuteNonQuery();
				}
				num = 1;
			}
			dbConnection.Close();
			_initialized = true;
		}
	}

	public void Upsert(CycleChallengeRecordEntity record)
	{
		EnsureInitialized();
		lock (_initLock)
		{
			using CycleChallengeDbContext cycleChallengeDbContext = CreateContext();
			CycleChallengeRecordEntity cycleChallengeRecordEntity = cycleChallengeDbContext.CycleChallengeRecords.Find(record.Uid, record.Mode, record.ScheduleId);
			if (cycleChallengeRecordEntity == null)
			{
				cycleChallengeDbContext.CycleChallengeRecords.Add(record);
			}
			else
			{
				cycleChallengeDbContext.Entry(cycleChallengeRecordEntity).CurrentValues.SetValues(record);
			}
			cycleChallengeDbContext.SaveChanges();
		}
	}

	public IReadOnlyList<ChallengePeriod> GetPeriods(string uid, ChallengeMode mode)
	{
		EnsureInitialized();
		using CycleChallengeDbContext cycleChallengeDbContext = CreateContext();
		int modeValue = (int)mode;
		DateTimeOffset result;
		return (from x in (from x in cycleChallengeDbContext.CycleChallengeRecords.AsNoTracking()
				where x.Uid == uid && x.Mode == modeValue
				select new { x.ScheduleId, x.StartUtc, x.EndUtc, x.Summary, x.FetchedAt }).ToList()
			orderby ParseSchedule(x.ScheduleId) descending
			select new ChallengePeriod(uid, mode, x.ScheduleId, x.StartUtc, x.EndUtc, x.Summary, DateTimeOffset.TryParse(x.FetchedAt, out result) ? result : DateTimeOffset.MinValue)).ToList();
	}

	public CycleChallengeRecordEntity? Get(string uid, ChallengeMode mode, string scheduleId)
	{
		EnsureInitialized();
		using CycleChallengeDbContext cycleChallengeDbContext = CreateContext();
		int modeValue = (int)mode;
		return cycleChallengeDbContext.CycleChallengeRecords.AsNoTracking().FirstOrDefault((CycleChallengeRecordEntity x) => x.Uid == uid && x.Mode == modeValue && x.ScheduleId == scheduleId);
	}

	public CycleChallengeRecordEntity? GetLatest(string uid, ChallengeMode mode)
	{
		IReadOnlyList<ChallengePeriod> periods = GetPeriods(uid, mode);
		if (periods.Count == 0)
		{
			return null;
		}
		return Get(uid, mode, periods[0].ScheduleId);
	}

	public int Count(string uid, ChallengeMode mode)
	{
		EnsureInitialized();
		using CycleChallengeDbContext cycleChallengeDbContext = CreateContext();
		int modeValue = (int)mode;
		return cycleChallengeDbContext.CycleChallengeRecords.Count((CycleChallengeRecordEntity x) => x.Uid == uid && x.Mode == modeValue);
	}

	public IReadOnlyList<string> GetAvailableUids()
	{
		EnsureInitialized();
		using CycleChallengeDbContext cycleChallengeDbContext = CreateContext();
		return (from x in cycleChallengeDbContext.CycleChallengeRecords.AsNoTracking()
			select x.Uid).Distinct().ToList().OrderBy<string, string>((string x) => x, StringComparer.Ordinal)
			.ToList();
	}

	public IReadOnlyList<(string Uid, int Mode, int Count)> GetUidModeCounts()
	{
		EnsureInitialized();
		using CycleChallengeDbContext cycleChallengeDbContext = CreateContext();
		return (from x in (from x in cycleChallengeDbContext.CycleChallengeRecords.AsNoTracking()
				group x by new { x.Uid, x.Mode } into g
				select new
				{
					Uid = g.Key.Uid,
					Mode = g.Key.Mode,
					Count = g.Count()
				}).ToList()
			select (Uid: x.Uid, Mode: x.Mode, Count: x.Count)).OrderBy<(string, int, int), string>(((string Uid, int Mode, int Count) x) => x.Uid, StringComparer.Ordinal).ThenBy<(string, int, int), int>(((string Uid, int Mode, int Count) x) => x.Mode).ToList();
	}

	public IReadOnlyList<CycleChallengeRecordEntity> GetRecords(IReadOnlyCollection<string>? uids = null)
	{
		EnsureInitialized();
		using CycleChallengeDbContext cycleChallengeDbContext = CreateContext();
		IQueryable<CycleChallengeRecordEntity> source = cycleChallengeDbContext.CycleChallengeRecords.AsNoTracking();
		if (uids != null && uids.Count > 0)
		{
			List<string> filter = (from u in uids
				where !string.IsNullOrWhiteSpace(u)
				select u.Trim()).Distinct<string>(StringComparer.Ordinal).ToList();
			if (filter.Count == 0)
			{
				return Array.Empty<CycleChallengeRecordEntity>();
			}
			source = source.Where((CycleChallengeRecordEntity x) => filter.Contains(x.Uid));
		}
		return source.ToList().OrderBy<CycleChallengeRecordEntity, string>((CycleChallengeRecordEntity x) => x.Uid, StringComparer.Ordinal).ThenBy((CycleChallengeRecordEntity x) => x.Mode)
			.ThenByDescending((CycleChallengeRecordEntity x) => ParseSchedule(x.ScheduleId))
			.ThenBy<CycleChallengeRecordEntity, string>((CycleChallengeRecordEntity x) => x.ScheduleId, StringComparer.Ordinal)
			.ToList();
	}

	public void UpsertRange(IEnumerable<CycleChallengeRecordEntity> records)
	{
		IList<CycleChallengeRecordEntity> list = (records as IList<CycleChallengeRecordEntity>) ?? records.ToList();
		if (list.Count == 0)
		{
			return;
		}
		EnsureInitialized();
		lock (_initLock)
		{
			using CycleChallengeDbContext cycleChallengeDbContext = CreateContext();
			Dictionary<(string, int, string), CycleChallengeRecordEntity> dictionary = cycleChallengeDbContext.CycleChallengeRecords.ToList().ToDictionary((CycleChallengeRecordEntity x) => (Uid: x.Uid, Mode: x.Mode, ScheduleId: x.ScheduleId));
			foreach (CycleChallengeRecordEntity item in list)
			{
				(string, int, string) key = (item.Uid, item.Mode, item.ScheduleId);
				if (dictionary.TryGetValue(key, out var value))
				{
					cycleChallengeDbContext.Entry(value).CurrentValues.SetValues(item);
					continue;
				}
				cycleChallengeDbContext.CycleChallengeRecords.Add(item);
				dictionary[key] = item;
			}
			cycleChallengeDbContext.SaveChanges();
		}
	}

	public int Trim(string uid, ChallengeMode mode, int keep)
	{
		IReadOnlyList<ChallengePeriod> periods = GetPeriods(uid, mode);
		if (periods.Count <= keep)
		{
			return 0;
		}
		HashSet<string> remove = (from x in periods.Skip(keep)
			select x.ScheduleId).ToHashSet<string>(StringComparer.Ordinal);
		lock (_initLock)
		{
			using CycleChallengeDbContext cycleChallengeDbContext = CreateContext();
			int modeValue = (int)mode;
			List<CycleChallengeRecordEntity> list = cycleChallengeDbContext.CycleChallengeRecords.Where((CycleChallengeRecordEntity x) => x.Uid == uid && x.Mode == modeValue && remove.Contains(x.ScheduleId)).ToList();
			cycleChallengeDbContext.CycleChallengeRecords.RemoveRange(list);
			cycleChallengeDbContext.SaveChanges();
			return list.Count;
		}
	}

	private static long ParseSchedule(string scheduleId)
	{
		if (!long.TryParse(scheduleId, out var result))
		{
			return long.MinValue;
		}
		return result;
	}
}
