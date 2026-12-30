using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;
using FufuLauncher.Data.Entities;
using FufuLauncher.Data.Repositories;
using FufuLauncher.Helpers;
using FufuLauncher.Models;
using FufuLauncher.Models.CycleChallenge;

namespace FufuLauncher.Services.CycleChallenge;

public sealed class CycleChallengeService
{
	private readonly record struct AbyssProgress(bool HasData, bool IsUnlock, int TotalStar, int MaxFloorNum, int MaxChamberNum, int FloorsCount, int TotalWinTimes, int TotalBattleTimes);

	private readonly record struct TheaterProgress(bool HasData, bool IsUnlock, int DifficultyId, int MaxRoundId, int MedalNum, int TarotFinishedCnt, int Heraldry, int RoundsCount, bool HasDetailData);

	private readonly record struct StygianProgress(bool SingleHasData, int SingleDifficulty, int SingleSecond, int SingleChallengeCount, bool MpHasData, int MpDifficulty, int MpSecond, int MpChallengeCount, bool IsUnlock);

	private const int MaxCloudRecords = 5000;

	private const int MaxPayloadUtf16Length = 1048576;

	private const int MaxSummaryUtf16Length = 16384;

	private const int MaxIdentifierLength = 64;

	private static readonly JsonSerializerOptions CloudJsonOptions = new JsonSerializerOptions
	{
		Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
		WriteIndented = false
	};

	private const string ApiVersion = "cn-2.112.0/os-2.54.0";

	private readonly GameRecordApiClient _api;

	private readonly CycleChallengeRepository _repository;

	public event EventHandler? ChallengesChanged;

	public static bool IsIncomingRecordBetter(ChallengeMode mode, CycleChallengeRecordEntity incoming, CycleChallengeRecordEntity existing)
	{
		return mode switch
		{
			ChallengeMode.SpiralAbyss => CompareAbyssProgress(incoming, existing) > 0, 
			ChallengeMode.Theater => CompareTheaterProgress(incoming, existing) > 0, 
			ChallengeMode.Stygian => CompareStygianProgress(incoming, existing) > 0, 
			_ => false, 
		};
	}

	private static int CompareAbyssProgress(CycleChallengeRecordEntity candidate, CycleChallengeRecordEntity baseline)
	{
		AbyssProgress abyssProgress = ExtractAbyssProgress(candidate);
		AbyssProgress abyssProgress2 = ExtractAbyssProgress(baseline);
		int num = abyssProgress.HasData.CompareTo(abyssProgress2.HasData);
		if (num != 0)
		{
			return num;
		}
		if (!abyssProgress.HasData && !abyssProgress2.HasData)
		{
			num = abyssProgress.IsUnlock.CompareTo(abyssProgress2.IsUnlock);
			if (num != 0)
			{
				return num;
			}
		}
		num = abyssProgress.TotalStar.CompareTo(abyssProgress2.TotalStar);
		if (num != 0)
		{
			return num;
		}
		num = abyssProgress.MaxFloorNum.CompareTo(abyssProgress2.MaxFloorNum);
		if (num != 0)
		{
			return num;
		}
		num = abyssProgress.MaxChamberNum.CompareTo(abyssProgress2.MaxChamberNum);
		if (num != 0)
		{
			return num;
		}
		num = abyssProgress.FloorsCount.CompareTo(abyssProgress2.FloorsCount);
		if (num != 0)
		{
			return num;
		}
		num = abyssProgress.TotalWinTimes.CompareTo(abyssProgress2.TotalWinTimes);
		if (num != 0)
		{
			return num;
		}
		return abyssProgress.TotalBattleTimes.CompareTo(abyssProgress2.TotalBattleTimes);
	}

	private static int CompareTheaterProgress(CycleChallengeRecordEntity candidate, CycleChallengeRecordEntity baseline)
	{
		TheaterProgress theaterProgress = ExtractTheaterProgress(candidate);
		TheaterProgress theaterProgress2 = ExtractTheaterProgress(baseline);
		int num = theaterProgress.HasData.CompareTo(theaterProgress2.HasData);
		if (num != 0)
		{
			return num;
		}
		if (!theaterProgress.HasData && !theaterProgress2.HasData)
		{
			num = theaterProgress.IsUnlock.CompareTo(theaterProgress2.IsUnlock);
			if (num != 0)
			{
				return num;
			}
		}
		num = theaterProgress.DifficultyId.CompareTo(theaterProgress2.DifficultyId);
		if (num != 0)
		{
			return num;
		}
		num = theaterProgress.MaxRoundId.CompareTo(theaterProgress2.MaxRoundId);
		if (num != 0)
		{
			return num;
		}
		num = theaterProgress.MedalNum.CompareTo(theaterProgress2.MedalNum);
		if (num != 0)
		{
			return num;
		}
		num = theaterProgress.TarotFinishedCnt.CompareTo(theaterProgress2.TarotFinishedCnt);
		if (num != 0)
		{
			return num;
		}
		num = theaterProgress.Heraldry.CompareTo(theaterProgress2.Heraldry);
		if (num != 0)
		{
			return num;
		}
		num = theaterProgress.RoundsCount.CompareTo(theaterProgress2.RoundsCount);
		if (num != 0)
		{
			return num;
		}
		return theaterProgress.HasDetailData.CompareTo(theaterProgress2.HasDetailData);
	}

	private static int CompareStygianProgress(CycleChallengeRecordEntity candidate, CycleChallengeRecordEntity baseline)
	{
		StygianProgress stygianProgress = ExtractStygianProgress(candidate);
		StygianProgress stygianProgress2 = ExtractStygianProgress(baseline);
		bool flag = stygianProgress.SingleHasData || stygianProgress.MpHasData;
		bool flag2 = stygianProgress2.SingleHasData || stygianProgress2.MpHasData;
		int num = flag.CompareTo(flag2);
		if (num != 0)
		{
			return num;
		}
		if (!flag && !flag2)
		{
			num = stygianProgress.IsUnlock.CompareTo(stygianProgress2.IsUnlock);
			if (num != 0)
			{
				return num;
			}
		}
		int num2 = (stygianProgress.SingleHasData ? Math.Max(0, stygianProgress.SingleDifficulty) : 0);
		int num3 = (stygianProgress2.SingleHasData ? Math.Max(0, stygianProgress2.SingleDifficulty) : 0);
		int num4 = (stygianProgress.MpHasData ? Math.Max(0, stygianProgress.MpDifficulty) : 0);
		int num5 = (stygianProgress2.MpHasData ? Math.Max(0, stygianProgress2.MpDifficulty) : 0);
		int num6 = Math.Max(num2, num4);
		int value = Math.Max(num3, num5);
		num = num6.CompareTo(value);
		if (num != 0)
		{
			return num;
		}
		num = num2.CompareTo(num3);
		if (num != 0)
		{
			return num;
		}
		if (num2 > 0)
		{
			num = CompareDurationSeconds(stygianProgress.SingleSecond, stygianProgress2.SingleSecond);
			if (num != 0)
			{
				return num;
			}
		}
		num = num4.CompareTo(num5);
		if (num != 0)
		{
			return num;
		}
		if (num4 > 0)
		{
			num = CompareDurationSeconds(stygianProgress.MpSecond, stygianProgress2.MpSecond);
			if (num != 0)
			{
				return num;
			}
		}
		int num7 = stygianProgress.SingleChallengeCount + stygianProgress.MpChallengeCount;
		int value2 = stygianProgress2.SingleChallengeCount + stygianProgress2.MpChallengeCount;
		return num7.CompareTo(value2);
	}

	private static int CompareDurationSeconds(int candidateSec, int baselineSec)
	{
		if (candidateSec <= 0 && baselineSec <= 0)
		{
			return 0;
		}
		if (candidateSec > 0 && baselineSec <= 0)
		{
			return 1;
		}
		if (candidateSec <= 0 && baselineSec > 0)
		{
			return -1;
		}
		return baselineSec.CompareTo(candidateSec);
	}

	private static AbyssProgress ExtractAbyssProgress(CycleChallengeRecordEntity entity)
	{
		int num = 0;
		int floorNum = 0;
		int chamberNum = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		bool flag = false;
		bool flag2 = false;
		if (TryParseJsonObject(entity.Payload, out JsonDocument doc, out JsonElement root))
		{
			using (doc)
			{
				num = GetInt(root, "total_star");
				TryParseMaxFloor(GetString(root, "max_floor"), out floorNum, out chamberNum);
				num3 = GetInt(root, "total_win_times");
				num4 = GetInt(root, "total_battle_times");
				flag2 = GetBool(root, "is_unlock");
				if (root.TryGetProperty("floors", out var value) && value.ValueKind == JsonValueKind.Array)
				{
					num2 = value.GetArrayLength();
				}
				flag = num2 > 0 || GetBool(root, "has_data") || num > 0 || floorNum > 0;
			}
		}
		if (TryParseJsonObject(entity.Summary, out JsonDocument doc2, out JsonElement root2))
		{
			using (doc2)
			{
				if (num == 0)
				{
					num = GetInt(root2, "total_star");
				}
				if (floorNum == 0)
				{
					TryParseMaxFloor(GetString(root2, "max_floor"), out floorNum, out chamberNum);
				}
				if (num3 == 0)
				{
					num3 = GetInt(root2, "total_win_times");
				}
				if (num4 == 0)
				{
					num4 = GetInt(root2, "total_battle_times");
				}
				flag2 |= GetBool(root2, "is_unlock");
				flag |= GetBool(root2, "has_data") || num > 0 || floorNum > 0;
			}
		}
		return new AbyssProgress(flag, flag2, num, floorNum, chamberNum, num2, num3, num4);
	}

	private static TheaterProgress ExtractTheaterProgress(CycleChallengeRecordEntity entity)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int tarotFinishedCnt = 0;
		int num4 = 0;
		int num5 = 0;
		bool hasDetailData = false;
		bool flag = false;
		bool flag2 = false;
		if (TryParseJsonObject(entity.Payload, out JsonDocument doc, out JsonElement root))
		{
			using (doc)
			{
				JsonElement value2;
				JsonElement jsonElement;
				if (!root.TryGetProperty("stat", out var value) || value.ValueKind != JsonValueKind.Object)
				{
					value2 = default(JsonElement);
					jsonElement = value2;
				}
				else
				{
					jsonElement = value;
				}
				JsonElement element = jsonElement;
				num = ((element.ValueKind == JsonValueKind.Object && element.TryGetProperty("difficulty_id", out value2)) ? SafeInt(element, "difficulty_id") : SafeInt(root, "difficulty_id"));
				num2 = ((element.ValueKind == JsonValueKind.Object && element.TryGetProperty("max_round_id", out value2)) ? SafeInt(element, "max_round_id") : SafeInt(root, "max_round_id"));
				num3 = ((element.ValueKind == JsonValueKind.Object && element.TryGetProperty("medal_num", out value2)) ? SafeInt(element, "medal_num") : SafeInt(root, "medal_num"));
				tarotFinishedCnt = ((element.ValueKind == JsonValueKind.Object) ? SafeInt(element, "tarot_finished_cnt") : 0);
				num4 = ((element.ValueKind == JsonValueKind.Object && element.TryGetProperty("heraldry", out value2)) ? SafeInt(element, "heraldry") : SafeInt(root, "heraldry"));
				if (root.TryGetProperty("detail", out var value3) && value3.ValueKind == JsonValueKind.Object && value3.TryGetProperty("rounds_data", out var value4) && value4.ValueKind == JsonValueKind.Array)
				{
					num5 = value4.GetArrayLength();
				}
				hasDetailData = GetBool(root, "has_detail_data") || num5 > 0;
				flag2 = GetBool(root, "is_unlock");
				flag = GetBool(root, "has_data") || num5 > 0 || num2 > 0 || num3 > 0;
			}
		}
		if (TryParseJsonObject(entity.Summary, out JsonDocument doc2, out JsonElement root2))
		{
			using (doc2)
			{
				if (num == 0)
				{
					num = SafeInt(root2, "difficulty_id");
				}
				if (num2 == 0)
				{
					num2 = SafeInt(root2, "max_round_id");
				}
				if (num3 == 0)
				{
					num3 = SafeInt(root2, "medal_num");
				}
				if (num4 == 0)
				{
					num4 = SafeInt(root2, "heraldry");
				}
				flag2 |= GetBool(root2, "is_unlock");
				flag |= GetBool(root2, "has_data") || num2 > 0 || num3 > 0;
			}
		}
		return new TheaterProgress(flag, flag2, num, num2, num3, tarotFinishedCnt, num4, num5, hasDetailData);
	}

	private static StygianProgress ExtractStygianProgress(CycleChallengeRecordEntity entity)
	{
		bool hasData = false;
		int difficulty = 0;
		int second = 0;
		int challengeCount = 0;
		bool hasData2 = false;
		int difficulty2 = 0;
		int second2 = 0;
		int challengeCount2 = 0;
		bool flag = false;
		if (TryParseJsonObject(entity.Payload, out JsonDocument doc, out JsonElement root))
		{
			using (doc)
			{
				flag = GetBool(root, "is_unlock");
				if (root.TryGetProperty("single", out var value) && value.ValueKind == JsonValueKind.Object)
				{
					ExtractStygianMode(value, out hasData, out difficulty, out second, out challengeCount);
				}
				if (root.TryGetProperty("mp", out var value2) && value2.ValueKind == JsonValueKind.Object)
				{
					ExtractStygianMode(value2, out hasData2, out difficulty2, out second2, out challengeCount2);
				}
			}
		}
		if (TryParseJsonObject(entity.Summary, out JsonDocument doc2, out JsonElement root2))
		{
			using (doc2)
			{
				flag |= GetBool(root2, "is_unlock");
				int num = SafeInt(root2, "difficulty");
				int num2 = SafeInt(root2, "second");
				bool flag2 = GetBool(root2, "has_data") || num > 0;
				if (!hasData && flag2)
				{
					hasData = true;
					difficulty = num;
					second = num2;
				}
			}
		}
		return new StygianProgress(hasData, difficulty, second, challengeCount, hasData2, difficulty2, second2, challengeCount2, flag);
	}

	private static void ExtractStygianMode(JsonElement modeObj, out bool hasData, out int difficulty, out int second, out int challengeCount)
	{
		difficulty = 0;
		second = 0;
		challengeCount = 0;
		if (modeObj.TryGetProperty("best", out var value) && value.ValueKind == JsonValueKind.Object)
		{
			difficulty = SafeInt(value, "difficulty");
			second = SafeInt(value, "second");
		}
		if (modeObj.TryGetProperty("challenge", out var value2) && value2.ValueKind == JsonValueKind.Array)
		{
			challengeCount = value2.GetArrayLength();
		}
		hasData = GetBool(modeObj, "has_data") || difficulty > 0 || challengeCount > 0;
	}

	public async Task<CycleChallengeLocalSummary> GetCloudSummaryAsync(string? uid = null, CancellationToken cancellationToken = default(CancellationToken))
	{
		IReadOnlyList<(string, int, int)> source = await Task.Run(() => _repository.GetUidModeCounts(), cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		string normalizedFilterUid = (string.IsNullOrWhiteSpace(uid) ? null : uid.Trim());
		List<CycleChallengeLocalUidSummary> list = source.GroupBy<(string, int, int), string>(((string Uid, int Mode, int Count) x) => x.Uid, StringComparer.Ordinal).OrderBy<IGrouping<string, (string, int, int)>, string>((IGrouping<string, (string Uid, int Mode, int Count)> g) => g.Key, StringComparer.Ordinal).Select(delegate(IGrouping<string, (string Uid, int Mode, int Count)> g)
		{
			int num = g.Where(((string Uid, int Mode, int Count) x) => x.Mode == 0).Sum(((string Uid, int Mode, int Count) x) => x.Count);
			int num2 = g.Where(((string Uid, int Mode, int Count) x) => x.Mode == 1).Sum(((string Uid, int Mode, int Count) x) => x.Count);
			int num3 = g.Where(((string Uid, int Mode, int Count) x) => x.Mode == 2).Sum(((string Uid, int Mode, int Count) x) => x.Count);
			return new CycleChallengeLocalUidSummary
			{
				Uid = g.Key,
				TotalCount = num + num2 + num3,
				AbyssCount = num,
				TheaterCount = num2,
				StygianCount = num3
			};
		})
			.ToList();
		if (normalizedFilterUid != null)
		{
			CycleChallengeLocalUidSummary cycleChallengeLocalUidSummary = list.FirstOrDefault((CycleChallengeLocalUidSummary x) => string.Equals(x.Uid, normalizedFilterUid, StringComparison.Ordinal));
			return new CycleChallengeLocalSummary
			{
				UidCount = ((cycleChallengeLocalUidSummary != null) ? 1 : 0),
				TotalCount = (cycleChallengeLocalUidSummary?.TotalCount ?? 0),
				AbyssCount = (cycleChallengeLocalUidSummary?.AbyssCount ?? 0),
				TheaterCount = (cycleChallengeLocalUidSummary?.TheaterCount ?? 0),
				StygianCount = (cycleChallengeLocalUidSummary?.StygianCount ?? 0),
				Uids = list
			};
		}
		return new CycleChallengeLocalSummary
		{
			UidCount = list.Count,
			TotalCount = list.Sum((CycleChallengeLocalUidSummary x) => x.TotalCount),
			AbyssCount = list.Sum((CycleChallengeLocalUidSummary x) => x.AbyssCount),
			TheaterCount = list.Sum((CycleChallengeLocalUidSummary x) => x.TheaterCount),
			StygianCount = list.Sum((CycleChallengeLocalUidSummary x) => x.StygianCount),
			Uids = list
		};
	}

	public async Task<string> BuildCloudChallengeJsonAsync(IReadOnlyList<string>? targetUids, string appVersion, CancellationToken cancellationToken = default(CancellationToken))
	{
		IReadOnlyList<CycleChallengeRecordEntity> readOnlyList = await Task.Run(() => _repository.GetRecords(targetUids), cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		List<CycleChallengeCloudRecord> list = new List<CycleChallengeCloudRecord>(Math.Min(readOnlyList.Count, 5000));
		IEnumerable<CycleChallengeRecordEntity> enumerable2;
		if (readOnlyList.Count <= 5000)
		{
			IEnumerable<CycleChallengeRecordEntity> enumerable = readOnlyList;
			enumerable2 = enumerable;
		}
		else
		{
			enumerable2 = readOnlyList.OrderByDescending((CycleChallengeRecordEntity x) => ParseScheduleSortKey(x.ScheduleId)).ThenBy<CycleChallengeRecordEntity, string>((CycleChallengeRecordEntity x) => x.Uid, StringComparer.Ordinal).ThenBy((CycleChallengeRecordEntity x) => x.Mode)
				.Take(5000);
		}
		foreach (CycleChallengeRecordEntity item in enumerable2)
		{
			string text = ClampOptionalString(item.Uid, 64);
			string text2 = ClampOptionalString(item.ScheduleId, 64);
			if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(text2) && item.Mode >= 0 && item.Mode <= 2 && !string.IsNullOrWhiteSpace(item.Payload) && item.Payload.Length <= 1048576 && IsValidPayloadJson(item.Payload))
			{
				string summary = NormalizeOptionalSummaryJson(item.Summary);
				list.Add(new CycleChallengeCloudRecord
				{
					Uid = text,
					Mode = item.Mode,
					ScheduleId = text2,
					AccountId = ClampOptionalString(item.AccountId, 64),
					StartUtc = ClampOptionalString(item.StartUtc, 64),
					EndUtc = ClampOptionalString(item.EndUtc, 64),
					Summary = summary,
					Payload = item.Payload,
					FetchedAt = ClampOptionalString(item.FetchedAt, 64),
					ApiVersion = ClampOptionalString(item.ApiVersion, 64)
				});
			}
		}
		return JsonSerializer.Serialize(new CycleChallengeCloudDocument
		{
			Info = new CycleChallengeCloudInfo
			{
				ExportApp = "FufuLauncher",
				ExportAppVersion = (string.IsNullOrWhiteSpace(appVersion) ? "1.0.0" : ClampOptionalString(appVersion, 64)),
				ChallengeVersion = "v1.0",
				ExportTimestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds()
			},
			Records = list
		}, CloudJsonOptions);
	}

	public static string? TryConvertChallengeJsonToCloudJson(string rawJson, string appVersion)
	{
		if (!TryParseCloudChallengeDocument(rawJson, out CycleChallengeCloudDocument doc, out string _))
		{
			return null;
		}
		return JsonSerializer.Serialize(new CycleChallengeCloudDocument
		{
			Info = new CycleChallengeCloudInfo
			{
				ExportApp = (string.IsNullOrWhiteSpace(doc.Info.ExportApp) ? "FufuLauncher" : (ClampOptionalString(doc.Info.ExportApp, 128) ?? "FufuLauncher")),
				ExportAppVersion = ((!string.IsNullOrWhiteSpace(doc.Info.ExportAppVersion)) ? ClampOptionalString(doc.Info.ExportAppVersion, 64) : (string.IsNullOrWhiteSpace(appVersion) ? "1.0.0" : ClampOptionalString(appVersion, 64))),
				ChallengeVersion = "v1.0",
				ExportTimestamp = ((doc.Info.ExportTimestamp > 0) ? doc.Info.ExportTimestamp : DateTimeOffset.UtcNow.ToUnixTimeSeconds())
			},
			Records = doc.Records
		}, CloudJsonOptions);
	}

	public async Task<CycleChallengeMergeResult> MergeCloudChallengeJsonAsync(string cloudJson, CancellationToken cancellationToken = default(CancellationToken))
	{
		if (!TryParseCloudChallengeDocument(cloudJson, out CycleChallengeCloudDocument doc, out string errorCode))
		{
			return new CycleChallengeMergeResult
			{
				Ok = false,
				ErrorCode = (errorCode ?? "INVALID_CHALLENGE_SCHEMA")
			};
		}
		CycleChallengeMergeResult cycleChallengeMergeResult = await Task.Run(delegate
		{
			IReadOnlyList<CycleChallengeRecordEntity> records = _repository.GetRecords();
			int count = records.Count;
			Dictionary<(string, int, string), CycleChallengeRecordEntity> dictionary = new Dictionary<(string, int, string), CycleChallengeRecordEntity>(records.Count);
			foreach (CycleChallengeRecordEntity item in records)
			{
				dictionary[(item.Uid, item.Mode, item.ScheduleId)] = item;
			}
			Dictionary<(string, int, string), CycleChallengeRecordEntity> dictionary2 = new Dictionary<(string, int, string), CycleChallengeRecordEntity>(doc.Records.Count);
			foreach (CycleChallengeCloudRecord record in doc.Records)
			{
				ChallengeMode mode = (ChallengeMode)record.Mode;
				string summary = EnsureSummaryJson(mode, record.Payload, record.Summary);
				CycleChallengeRecordEntity cycleChallengeRecordEntity = new CycleChallengeRecordEntity
				{
					Uid = record.Uid,
					Mode = record.Mode,
					ScheduleId = record.ScheduleId,
					AccountId = record.AccountId,
					StartUtc = record.StartUtc,
					EndUtc = record.EndUtc,
					Summary = summary,
					Payload = record.Payload,
					FetchedAt = (string.IsNullOrWhiteSpace(record.FetchedAt) ? DateTimeOffset.UtcNow.ToString("O") : record.FetchedAt),
					ApiVersion = record.ApiVersion
				};
				(string, int, string) key = (cycleChallengeRecordEntity.Uid, cycleChallengeRecordEntity.Mode, cycleChallengeRecordEntity.ScheduleId);
				if (!dictionary2.TryGetValue(key, out var value) || IsIncomingRecordBetter(mode, cycleChallengeRecordEntity, value))
				{
					dictionary2[key] = cycleChallengeRecordEntity;
				}
			}
			List<CycleChallengeRecordEntity> list = new List<CycleChallengeRecordEntity>();
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			int num5 = 0;
			int num6 = 0;
			int num7 = 0;
			int num8 = 0;
			int num9 = 0;
			foreach (KeyValuePair<(string, int, string), CycleChallengeRecordEntity> item2 in dictionary2)
			{
				CycleChallengeRecordEntity value2 = item2.Value;
				ChallengeMode mode2 = (ChallengeMode)value2.Mode;
				if (!dictionary.TryGetValue(item2.Key, out var value3))
				{
					list.Add(value2);
					num++;
					switch (mode2)
					{
					case ChallengeMode.SpiralAbyss:
						num4++;
						break;
					case ChallengeMode.Theater:
						num5++;
						break;
					case ChallengeMode.Stygian:
						num6++;
						break;
					}
				}
				else if (IsIncomingRecordBetter(mode2, value2, value3))
				{
					CycleChallengeRecordEntity cycleChallengeRecordEntity2 = value2;
					if (cycleChallengeRecordEntity2.AccountId == null)
					{
						string text = (cycleChallengeRecordEntity2.AccountId = value3.AccountId);
					}
					cycleChallengeRecordEntity2 = value2;
					if (cycleChallengeRecordEntity2.StartUtc == null)
					{
						string text = (cycleChallengeRecordEntity2.StartUtc = value3.StartUtc);
					}
					cycleChallengeRecordEntity2 = value2;
					if (cycleChallengeRecordEntity2.EndUtc == null)
					{
						string text = (cycleChallengeRecordEntity2.EndUtc = value3.EndUtc);
					}
					cycleChallengeRecordEntity2 = value2;
					if (cycleChallengeRecordEntity2.ApiVersion == null)
					{
						string text = (cycleChallengeRecordEntity2.ApiVersion = value3.ApiVersion);
					}
					list.Add(value2);
					num2++;
					switch (mode2)
					{
					case ChallengeMode.SpiralAbyss:
						num7++;
						break;
					case ChallengeMode.Theater:
						num8++;
						break;
					case ChallengeMode.Stygian:
						num9++;
						break;
					}
				}
				else
				{
					num3++;
				}
			}
			if (list.Count > 0)
			{
				_repository.UpsertRange(list);
			}
			return new CycleChallengeMergeResult
			{
				Ok = true,
				IncomingCount = dictionary2.Count,
				AddedCount = num,
				UpgradedCount = num2,
				KeptLocalCount = num3,
				BeforeTotalCount = count,
				AfterTotalCount = count + num,
				AddedAbyssCount = num4,
				AddedTheaterCount = num5,
				AddedStygianCount = num6,
				UpgradedAbyssCount = num7,
				UpgradedTheaterCount = num8,
				UpgradedStygianCount = num9
			};
		}, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		if (cycleChallengeMergeResult.Ok && (cycleChallengeMergeResult.AddedCount > 0 || cycleChallengeMergeResult.UpgradedCount > 0))
		{
			this.ChallengesChanged?.Invoke(this, EventArgs.Empty);
		}
		return cycleChallengeMergeResult;
	}

	public static string FormatMergeSummary(string slot, CycleChallengeMergeResult merge)
	{
		return string.Format("CloudSync_CycleChallengeMergeSummaryFormat".GetLocalized(), slot, merge.AddedCount, merge.UpgradedCount, merge.KeptLocalCount, merge.AfterTotalCount);
	}

	private static string EnsureSummaryJson(ChallengeMode mode, string payloadJson, string? existingSummary)
	{
		string text = NormalizeOptionalSummaryJson(existingSummary);
		if (!string.IsNullOrEmpty(text))
		{
			return text;
		}
		if (!TryParseJsonObject(payloadJson, out JsonDocument doc, out JsonElement root))
		{
			return "{}";
		}
		using (doc)
		{
			JsonObject jsonObject;
			switch (mode)
			{
			case ChallengeMode.SpiralAbyss:
			{
				jsonObject = new JsonObject
				{
					["total_star"] = GetInt(root, "total_star"),
					["max_floor"] = GetString(root, "max_floor"),
					["total_battle_times"] = GetInt(root, "total_battle_times"),
					["total_win_times"] = GetInt(root, "total_win_times"),
					["is_unlock"] = GetBool(root, "is_unlock"),
					["has_data"] = root.TryGetProperty("floors", out var value4) && value4.ValueKind == JsonValueKind.Array && value4.GetArrayLength() > 0
				};
				break;
			}
			case ChallengeMode.Theater:
			{
				JsonElement value5;
				JsonElement element4 = ((root.TryGetProperty("stat", out value5) && value5.ValueKind == JsonValueKind.Object) ? value5 : default(JsonElement));
				jsonObject = new JsonObject
				{
					["difficulty_id"] = SafeInt(element4, "difficulty_id"),
					["max_round_id"] = SafeInt(element4, "max_round_id"),
					["heraldry"] = SafeInt(element4, "heraldry"),
					["medal_num"] = SafeInt(element4, "medal_num"),
					["has_data"] = GetBool(root, "has_data"),
					["is_unlock"] = GetBool(root, "is_unlock")
				};
				break;
			}
			default:
			{
				JsonElement value;
				JsonElement element = ((root.TryGetProperty("schedule", out value) && value.ValueKind == JsonValueKind.Object) ? value : root);
				JsonElement value2;
				JsonElement element2 = ((root.TryGetProperty("single", out value2) && value2.ValueKind == JsonValueKind.Object) ? value2 : default(JsonElement));
				JsonElement value3;
				JsonElement element3 = ((element2.ValueKind == JsonValueKind.Object && element2.TryGetProperty("best", out value3) && value3.ValueKind == JsonValueKind.Object) ? value3 : default(JsonElement));
				jsonObject = new JsonObject
				{
					["difficulty"] = SafeInt(element3, "difficulty"),
					["second"] = SafeInt(element3, "second"),
					["has_data"] = element2.ValueKind == JsonValueKind.Object && GetBool(element2, "has_data"),
					["name"] = GetString(element, "name"),
					["is_unlock"] = GetBool(root, "is_unlock")
				};
				break;
			}
			}
			return jsonObject.ToJsonString(CloudJsonOptions);
		}
	}

	private static bool TryParseCloudChallengeDocument(string rawJson, out CycleChallengeCloudDocument? doc, out string? errorCode)
	{
		doc = null;
		errorCode = null;
		if (string.IsNullOrWhiteSpace(rawJson))
		{
			errorCode = "INVALID_CHALLENGE_SCHEMA";
			return false;
		}
		try
		{
			using JsonDocument jsonDocument = JsonDocument.Parse(rawJson);
			JsonElement rootElement = jsonDocument.RootElement;
			if (rootElement.ValueKind != JsonValueKind.Object)
			{
				errorCode = "INVALID_CHALLENGE_SCHEMA";
				return false;
			}
			if (!rootElement.TryGetProperty("info", out var value) || value.ValueKind != JsonValueKind.Object)
			{
				errorCode = "INVALID_CHALLENGE_SCHEMA";
				return false;
			}
			if (!value.TryGetProperty("challenge_version", out var value2) || value2.ValueKind != JsonValueKind.String || !string.Equals(value2.GetString(), "v1.0", StringComparison.Ordinal))
			{
				errorCode = "UNSUPPORTED_CHALLENGE_VERSION";
				return false;
			}
			if (!value.TryGetProperty("export_app", out var value3) || value3.ValueKind != JsonValueKind.String || string.IsNullOrWhiteSpace(value3.GetString()))
			{
				errorCode = "INVALID_CHALLENGE_SCHEMA";
				return false;
			}
			if (!rootElement.TryGetProperty("records", out var value4) || value4.ValueKind != JsonValueKind.Array || value4.GetArrayLength() > 5000)
			{
				errorCode = "INVALID_CHALLENGE_SCHEMA";
				return false;
			}
			List<CycleChallengeCloudRecord> list = new List<CycleChallengeCloudRecord>(value4.GetArrayLength());
			foreach (JsonElement item in value4.EnumerateArray())
			{
				if (item.ValueKind != JsonValueKind.Object)
				{
					errorCode = "INVALID_CHALLENGE_SCHEMA";
					return false;
				}
				if (!TryReadRequiredBoundedString(item, "uid", 64, out string value5) || !TryReadRequiredBoundedString(item, "schedule_id", 64, out string value6) || !TryReadMode(item, out var mode))
				{
					errorCode = "INVALID_CHALLENGE_SCHEMA";
					return false;
				}
				if (!item.TryGetProperty("payload", out var value7) || value7.ValueKind != JsonValueKind.String)
				{
					errorCode = "INVALID_CHALLENGE_SCHEMA";
					return false;
				}
				string text = value7.GetString();
				if (string.IsNullOrWhiteSpace(text) || text.Length > 1048576 || !IsValidPayloadJson(text))
				{
					errorCode = "INVALID_CHALLENGE_SCHEMA";
					return false;
				}
				if (!TryReadNullableString(item, "summary", 16384, out string value8) || (value8 != null && value8.Length > 0 && !IsValidSummaryObjectJson(value8)))
				{
					errorCode = "INVALID_CHALLENGE_SCHEMA";
					return false;
				}
				if (!TryReadNullableString(item, "account_id", 64, out string value9) || !TryReadNullableString(item, "start_utc", 64, out string value10) || !TryReadNullableString(item, "end_utc", 64, out string value11) || !TryReadNullableString(item, "fetched_at", 64, out string value12) || !TryReadNullableString(item, "api_version", 64, out string value13))
				{
					errorCode = "INVALID_CHALLENGE_SCHEMA";
					return false;
				}
				list.Add(new CycleChallengeCloudRecord
				{
					Uid = value5,
					Mode = mode,
					ScheduleId = value6,
					AccountId = value9,
					StartUtc = value10,
					EndUtc = value11,
					Summary = (string.IsNullOrEmpty(value8) ? null : value8),
					Payload = text,
					FetchedAt = value12,
					ApiVersion = value13
				});
			}
			long exportTimestamp = 0L;
			if (value.TryGetProperty("export_timestamp", out var value14) && value14.ValueKind == JsonValueKind.Number && value14.TryGetInt64(out var value15) && value15 >= 0)
			{
				exportTimestamp = value15;
			}
			doc = new CycleChallengeCloudDocument
			{
				Info = new CycleChallengeCloudInfo
				{
					ExportApp = (ClampOptionalString(value3.GetString(), 128) ?? "FufuLauncher"),
					ExportAppVersion = ((value.TryGetProperty("export_app_version", out var value16) && value16.ValueKind == JsonValueKind.String) ? ClampOptionalString(value16.GetString(), 64) : null),
					ChallengeVersion = "v1.0",
					ExportTimestamp = exportTimestamp
				},
				Records = list
			};
			return true;
		}
		catch (JsonException)
		{
			errorCode = "INVALID_CHALLENGE_SCHEMA";
			return false;
		}
	}

	private static bool TryReadRequiredBoundedString(JsonElement obj, string propertyName, int maxLen, out string value)
	{
		value = string.Empty;
		if (!obj.TryGetProperty(propertyName, out var value2) || value2.ValueKind != JsonValueKind.String)
		{
			return false;
		}
		string text = value2.GetString()?.Trim();
		if (string.IsNullOrEmpty(text) || text.Length > maxLen)
		{
			return false;
		}
		value = text;
		return true;
	}

	private static bool TryReadMode(JsonElement obj, out int mode)
	{
		mode = -1;
		if (!obj.TryGetProperty("mode", out var value) || value.ValueKind != JsonValueKind.Number || !value.TryGetInt32(out var value2))
		{
			return false;
		}
		if (value2 < 0 || value2 > 2)
		{
			return false;
		}
		mode = value2;
		return true;
	}

	private static bool TryReadNullableString(JsonElement obj, string propertyName, int maxLen, out string? value)
	{
		value = null;
		if (!obj.TryGetProperty(propertyName, out var value2) || value2.ValueKind == JsonValueKind.Null)
		{
			return true;
		}
		if (value2.ValueKind != JsonValueKind.String)
		{
			return false;
		}
		string text = value2.GetString();
		if (text != null && text.Length > maxLen)
		{
			return false;
		}
		value = text;
		return true;
	}

	private static string? ClampOptionalString(string? value, int maxLen)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return null;
		}
		string text = value.Trim();
		if (text.Length > maxLen)
		{
			return text.Substring(0, maxLen);
		}
		return text;
	}

	private static bool IsValidPayloadJson(string payload)
	{
		try
		{
			using JsonDocument jsonDocument = JsonDocument.Parse(payload);
			JsonValueKind valueKind = jsonDocument.RootElement.ValueKind;
			return valueKind - 1 <= JsonValueKind.Object;
		}
		catch (JsonException)
		{
			return false;
		}
	}

	private static bool IsValidSummaryObjectJson(string summary)
	{
		try
		{
			using JsonDocument jsonDocument = JsonDocument.Parse(summary);
			return jsonDocument.RootElement.ValueKind == JsonValueKind.Object;
		}
		catch (JsonException)
		{
			return false;
		}
	}

	private static string? NormalizeOptionalSummaryJson(string? summary)
	{
		if (string.IsNullOrWhiteSpace(summary))
		{
			return null;
		}
		string text = summary.Trim();
		if (text.Length > 16384)
		{
			return null;
		}
		if (!IsValidSummaryObjectJson(text))
		{
			return null;
		}
		return text;
	}

	private static bool TryParseJsonObject(string? json, out JsonDocument doc, out JsonElement root)
	{
		doc = null;
		root = default(JsonElement);
		if (string.IsNullOrWhiteSpace(json))
		{
			return false;
		}
		try
		{
			JsonDocument jsonDocument = JsonDocument.Parse(json);
			if (jsonDocument.RootElement.ValueKind != JsonValueKind.Object)
			{
				jsonDocument.Dispose();
				return false;
			}
			doc = jsonDocument;
			root = jsonDocument.RootElement;
			return true;
		}
		catch (JsonException)
		{
			return false;
		}
	}

	private static void TryParseMaxFloor(string? maxFloor, out int floorNum, out int chamberNum)
	{
		floorNum = 0;
		chamberNum = 0;
		if (!string.IsNullOrWhiteSpace(maxFloor))
		{
			string[] array = maxFloor.Trim().Split('-', StringSplitOptions.TrimEntries);
			if (array.Length >= 1 && int.TryParse(array[0], out var result) && result > 0)
			{
				floorNum = result;
			}
			if (array.Length >= 2 && int.TryParse(array[1], out var result2) && result2 >= 0)
			{
				chamberNum = result2;
			}
		}
	}

	private static long ParseScheduleSortKey(string scheduleId)
	{
		if (!long.TryParse(scheduleId, out var result))
		{
			return long.MinValue;
		}
		return result;
	}

	public CycleChallengeService(GameRecordApiClient api, CycleChallengeRepository repository)
	{
		_api = api;
		_repository = repository;
	}

	public ChallengeLoadResult LoadFromCache(ChallengeMode mode, SelectedGameRole role, string? scheduleId)
	{
		IReadOnlyList<ChallengePeriod> periods = _repository.GetPeriods(role.Role.game_uid, mode);
		CycleChallengeRecordEntity cycleChallengeRecordEntity = ((scheduleId == null) ? PickPreferredRecord(role.Role.game_uid, mode, periods) : _repository.Get(role.Role.game_uid, mode, scheduleId));
		if (cycleChallengeRecordEntity == null)
		{
			return new ChallengeLoadResult
			{
				Success = false,
				Kind = ((periods.Count == 0) ? ChallengeErrorKind.NotParticipated : ChallengeErrorKind.ServerError),
				Message = ((periods.Count == 0) ? "CycleChallenge_NotParticipated".GetLocalized() : "CycleChallenge_NoCachedPeriod".GetLocalized()),
				Periods = periods
			};
		}
		DateTimeOffset result;
		return new ChallengeLoadResult
		{
			Success = true,
			Kind = ChallengeErrorKind.Success,
			Periods = periods,
			Payload = WrapForPanel(mode, cycleChallengeRecordEntity),
			ActiveScheduleId = cycleChallengeRecordEntity.ScheduleId,
			IsFromCache = true,
			FetchedAt = (DateTimeOffset.TryParse(cycleChallengeRecordEntity.FetchedAt, out result) ? new DateTimeOffset?(result) : ((DateTimeOffset?)null))
		};
	}

	public async Task<ChallengeLoadResult> RefreshAsync(ChallengeMode mode, SelectedGameRole role, CancellationToken token)
	{
		IReadOnlyList<ChallengePeriod> periodsBefore = _repository.GetPeriods(role.Role.game_uid, mode);
		CycleChallengeTimeContext timeContext = CycleChallengeTime.CreateContext(role.Role.region);
		List<RawChallengeResponse> failures = new List<RawChallengeResponse>();
		bool saveFailed = false;
		RawChallengeResponse preferredAbyssResponse = null;
		string freshPanelPayload = null;
		string freshScheduleId = null;
		switch (mode)
		{
		case ChallengeMode.SpiralAbyss:
		{
			for (int schedule = 1; schedule <= 2; schedule++)
			{
				RawChallengeResponse rawChallengeResponse3 = await _api.GetSpiralAbyssAsync(role, schedule, token).ConfigureAwait(continueOnCapturedContext: false);
				if (rawChallengeResponse3.Success)
				{
					if ((object)preferredAbyssResponse == null || (!HasAbyssData(preferredAbyssResponse.DataJson) && HasAbyssData(rawChallengeResponse3.DataJson)))
					{
						preferredAbyssResponse = rawChallengeResponse3;
					}
					try
					{
						SaveSinglePeriod(mode, role, rawChallengeResponse3.DataJson, token);
					}
					catch (Exception)
					{
						saveFailed = true;
						if (freshPanelPayload == null)
						{
							freshPanelPayload = BuildFreshPanelPayload(mode, rawChallengeResponse3.DataJson, isUnlock: true);
						}
						if (freshScheduleId == null)
						{
							freshScheduleId = TryGetFreshScheduleId(mode, rawChallengeResponse3.DataJson);
						}
					}
				}
				else if (rawChallengeResponse3.Kind != ChallengeErrorKind.NotParticipated)
				{
					failures.Add(rawChallengeResponse3);
				}
			}
			break;
		}
		case ChallengeMode.Theater:
		{
			RawChallengeResponse rawChallengeResponse2 = await _api.GetRoleCombatAsync(role, token).ConfigureAwait(continueOnCapturedContext: false);
			if (rawChallengeResponse2.Success)
			{
				bool isUnlock2 = ReadIsUnlock(rawChallengeResponse2.RawJson);
				try
				{
					SavePeriodArray(mode, role, rawChallengeResponse2.DataJson, isUnlock2, timeContext);
				}
				catch (Exception)
				{
					saveFailed = true;
					if (freshPanelPayload == null)
					{
						freshPanelPayload = BuildFreshPanelPayload(mode, rawChallengeResponse2.DataJson, isUnlock2);
					}
					if (freshScheduleId == null)
					{
						freshScheduleId = TryGetFreshScheduleId(mode, rawChallengeResponse2.DataJson);
					}
				}
			}
			else
			{
				failures.Add(rawChallengeResponse2);
			}
			break;
		}
		case ChallengeMode.Stygian:
		{
			RawChallengeResponse rawChallengeResponse = await _api.GetHardChallengeAsync(role, token).ConfigureAwait(continueOnCapturedContext: false);
			if (rawChallengeResponse.Success)
			{
				bool isUnlock = ReadIsUnlock(rawChallengeResponse.RawJson);
				try
				{
					SavePeriodArray(mode, role, rawChallengeResponse.DataJson, isUnlock, timeContext);
				}
				catch (Exception)
				{
					saveFailed = true;
					if (freshPanelPayload == null)
					{
						freshPanelPayload = BuildFreshPanelPayload(mode, rawChallengeResponse.DataJson, isUnlock);
					}
					if (freshScheduleId == null)
					{
						freshScheduleId = TryGetFreshScheduleId(mode, rawChallengeResponse.DataJson);
					}
				}
			}
			else
			{
				failures.Add(rawChallengeResponse);
			}
			break;
		}
		}
		if (mode == ChallengeMode.SpiralAbyss && saveFailed && (object)preferredAbyssResponse != null)
		{
			freshPanelPayload = BuildFreshPanelPayload(mode, preferredAbyssResponse.DataJson, isUnlock: true);
			freshScheduleId = TryGetFreshScheduleId(mode, preferredAbyssResponse.DataJson);
		}
		_ = periodsBefore;
		CycleChallengeRecordEntity cycleChallengeRecordEntity;
		IReadOnlyList<ChallengePeriod> periods;
		try
		{
			periods = _repository.GetPeriods(role.Role.game_uid, mode);
			cycleChallengeRecordEntity = PickPreferredRecord(role.Role.game_uid, mode, periods);
		}
		catch (Exception) when (saveFailed && freshPanelPayload != null)
		{
			periods = periodsBefore;
			cycleChallengeRecordEntity = null;
		}
		if (saveFailed && freshPanelPayload != null)
		{
			string text = freshScheduleId ?? cycleChallengeRecordEntity?.ScheduleId ?? string.Empty;
			periods = EnsureFreshPeriodPresent(periods, role, mode, text);
			return new ChallengeLoadResult
			{
				Success = true,
				Kind = ChallengeErrorKind.Success,
				Periods = periods,
				Payload = freshPanelPayload,
				ActiveScheduleId = text,
				IsFromCache = false
			};
		}
		if (cycleChallengeRecordEntity == null)
		{
			RawChallengeResponse rawChallengeResponse4 = failures.FirstOrDefault();
			return new ChallengeLoadResult
			{
				Success = false,
				Kind = (rawChallengeResponse4?.Kind ?? ChallengeErrorKind.NotParticipated),
				Message = rawChallengeResponse4?.Message,
				Periods = periods
			};
		}
		bool flag = failures.Count > 0 && periodsBefore.Count > 0;
		DateTimeOffset result;
		return new ChallengeLoadResult
		{
			Success = true,
			Kind = (flag ? failures[0].Kind : ChallengeErrorKind.Success),
			Message = (flag ? failures[0].Message : null),
			Periods = periods,
			Payload = WrapForPanel(mode, cycleChallengeRecordEntity),
			ActiveScheduleId = cycleChallengeRecordEntity.ScheduleId,
			IsFromCache = flag,
			FetchedAt = (DateTimeOffset.TryParse(cycleChallengeRecordEntity.FetchedAt, out result) ? new DateTimeOffset?(result) : ((DateTimeOffset?)null))
		};
	}

	private void SaveSinglePeriod(ChallengeMode mode, SelectedGameRole role, string dataJson, CancellationToken token)
	{
		using JsonDocument jsonDocument = JsonDocument.Parse(dataJson);
		JsonElement element = jsonDocument.RootElement.Clone();
		if (element.ValueKind == JsonValueKind.Object)
		{
			string text = GetString(element, "schedule_id");
			if (!string.IsNullOrEmpty(text))
			{
				string start = NormalizeTime(element, "start_time");
				string end = NormalizeTime(element, "end_time");
				JsonElement value;
				JsonObject jsonObject = new JsonObject
				{
					["total_star"] = GetInt(element, "total_star"),
					["max_floor"] = GetString(element, "max_floor"),
					["total_battle_times"] = GetInt(element, "total_battle_times"),
					["total_win_times"] = GetInt(element, "total_win_times"),
					["is_unlock"] = GetBool(element, "is_unlock"),
					["has_data"] = element.TryGetProperty("floors", out value) && value.ValueKind == JsonValueKind.Array && value.GetArrayLength() > 0
				};
				Upsert(mode, role, text, start, end, jsonObject.ToJsonString(), dataJson);
			}
		}
	}

	private void SavePeriodArray(ChallengeMode mode, SelectedGameRole role, string dataJson, bool isUnlock, CycleChallengeTimeContext timeContext)
	{
		using JsonDocument jsonDocument = JsonDocument.Parse(dataJson);
		JsonElement rootElement = jsonDocument.RootElement;
		bool flag = isUnlock;
		JsonElement jsonElement;
		if (rootElement.ValueKind == JsonValueKind.Array)
		{
			jsonElement = rootElement;
		}
		else
		{
			if (rootElement.ValueKind != JsonValueKind.Object || !rootElement.TryGetProperty("data", out var value) || value.ValueKind != JsonValueKind.Array)
			{
				return;
			}
			jsonElement = value;
			if (rootElement.TryGetProperty("is_unlock", out var _))
			{
				flag = GetBool(rootElement, "is_unlock");
			}
		}
		foreach (JsonElement item in jsonElement.EnumerateArray())
		{
			if (item.ValueKind != JsonValueKind.Object)
			{
				continue;
			}
			JsonElement value3;
			JsonElement element = ((item.TryGetProperty("schedule", out value3) && value3.ValueKind == JsonValueKind.Object) ? value3 : item);
			string text = GetString(element, "schedule_id");
			if (!string.IsNullOrEmpty(text))
			{
				string start = NormalizeScheduleTime(element, "start_time", "start_date_time", timeContext);
				string end = NormalizeScheduleTime(element, "end_time", "end_date_time", timeContext);
				JsonObject jsonObject;
				if (mode == ChallengeMode.Theater)
				{
					JsonElement value4;
					JsonElement element2 = ((item.TryGetProperty("stat", out value4) && value4.ValueKind == JsonValueKind.Object) ? value4 : default(JsonElement));
					jsonObject = new JsonObject
					{
						["difficulty_id"] = SafeInt(element2, "difficulty_id"),
						["max_round_id"] = SafeInt(element2, "max_round_id"),
						["heraldry"] = SafeInt(element2, "heraldry"),
						["medal_num"] = SafeInt(element2, "medal_num"),
						["has_data"] = GetBool(item, "has_data"),
						["is_unlock"] = flag
					};
				}
				else
				{
					JsonElement value5;
					JsonElement element3 = ((item.TryGetProperty("single", out value5) && value5.ValueKind == JsonValueKind.Object) ? value5 : default(JsonElement));
					JsonElement value6;
					JsonElement element4 = ((element3.ValueKind == JsonValueKind.Object && element3.TryGetProperty("best", out value6) && value6.ValueKind == JsonValueKind.Object) ? value6 : default(JsonElement));
					jsonObject = new JsonObject
					{
						["difficulty"] = SafeInt(element4, "difficulty"),
						["second"] = SafeInt(element4, "second"),
						["has_data"] = element3.ValueKind == JsonValueKind.Object && GetBool(element3, "has_data"),
						["name"] = GetString(element, "name"),
						["is_unlock"] = flag
					};
				}
				Upsert(mode, role, text, start, end, jsonObject.ToJsonString(), item.GetRawText());
			}
		}
	}

	private void Upsert(ChallengeMode mode, SelectedGameRole role, string scheduleId, string? start, string? end, string summary, string payload)
	{
		_repository.Upsert(new CycleChallengeRecordEntity
		{
			Uid = role.Role.game_uid,
			Mode = (int)mode,
			ScheduleId = scheduleId,
			AccountId = role.AccountId,
			StartUtc = start,
			EndUtc = end,
			Summary = summary,
			Payload = payload,
			FetchedAt = DateTimeOffset.UtcNow.ToString("O"),
			ApiVersion = "cn-2.112.0/os-2.54.0"
		});
	}

	private static string? BuildFreshPanelPayload(ChallengeMode mode, string? dataJson, bool isUnlock)
	{
		if (string.IsNullOrWhiteSpace(dataJson))
		{
			return null;
		}
		if (mode == ChallengeMode.SpiralAbyss)
		{
			return dataJson;
		}
		try
		{
			using JsonDocument jsonDocument = JsonDocument.Parse(dataJson);
			JsonElement rootElement = jsonDocument.RootElement;
			JsonElement jsonElement;
			if (rootElement.ValueKind == JsonValueKind.Array)
			{
				jsonElement = rootElement;
			}
			else
			{
				if (rootElement.ValueKind != JsonValueKind.Object || !rootElement.TryGetProperty("data", out var value) || value.ValueKind != JsonValueKind.Array)
				{
					return null;
				}
				jsonElement = value;
			}
			string value2 = (isUnlock ? "true" : "false");
			return $"{{\"retcode\":0,\"message\":\"OK\",\"is_unlock\":{value2},\"data\":{jsonElement.GetRawText()}}}";
		}
		catch (JsonException)
		{
			return null;
		}
	}

	private static bool HasAbyssData(string? dataJson)
	{
		if (string.IsNullOrWhiteSpace(dataJson))
		{
			return false;
		}
		try
		{
			using JsonDocument jsonDocument = JsonDocument.Parse(dataJson);
			JsonElement rootElement = jsonDocument.RootElement;
			JsonElement value;
			return rootElement.ValueKind == JsonValueKind.Object && rootElement.TryGetProperty("floors", out value) && value.ValueKind == JsonValueKind.Array && value.GetArrayLength() > 0;
		}
		catch (JsonException)
		{
			return false;
		}
	}

	private static string? TryGetFreshScheduleId(ChallengeMode mode, string? dataJson)
	{
		if (string.IsNullOrWhiteSpace(dataJson))
		{
			return null;
		}
		try
		{
			using JsonDocument jsonDocument = JsonDocument.Parse(dataJson);
			JsonElement element = jsonDocument.RootElement;
			if (element.ValueKind == JsonValueKind.Array)
			{
				if (element.GetArrayLength() == 0)
				{
					return null;
				}
				element = element[0];
			}
			if (element.ValueKind != JsonValueKind.Object)
			{
				return null;
			}
			if (mode == ChallengeMode.SpiralAbyss)
			{
				return NullIfBlank(GetString(element, "schedule_id"));
			}
			if (element.TryGetProperty("data", out var value) && value.ValueKind == JsonValueKind.Array)
			{
				if (value.GetArrayLength() == 0)
				{
					return null;
				}
				element = value[0];
			}
			if (element.ValueKind != JsonValueKind.Object)
			{
				return null;
			}
			if (element.TryGetProperty("schedule", out var value2) && value2.ValueKind == JsonValueKind.Object)
			{
				string text = NullIfBlank(GetString(value2, "schedule_id"));
				if (text != null)
				{
					return text;
				}
			}
			return NullIfBlank(GetString(element, "schedule_id"));
		}
		catch (JsonException)
		{
			return null;
		}
	}

	private static string? NullIfBlank(string? value)
	{
		if (!string.IsNullOrWhiteSpace(value))
		{
			return value;
		}
		return null;
	}

	private static IReadOnlyList<ChallengePeriod> EnsureFreshPeriodPresent(IReadOnlyList<ChallengePeriod> periods, SelectedGameRole role, ChallengeMode mode, string scheduleId)
	{
		if (string.IsNullOrWhiteSpace(scheduleId) || periods.Any((ChallengePeriod p) => string.Equals(p.ScheduleId, scheduleId, StringComparison.Ordinal)))
		{
			return periods;
		}
		List<ChallengePeriod> list = new List<ChallengePeriod>(periods.Count + 1);
		list.Add(new ChallengePeriod(role.Role.game_uid, mode, scheduleId, null, null, null, DateTimeOffset.UtcNow));
		list.AddRange(periods);
		return list;
	}

	private static string WrapForPanel(ChallengeMode mode, CycleChallengeRecordEntity record)
	{
		if (mode == ChallengeMode.SpiralAbyss)
		{
			return record.Payload;
		}
		bool flag = ReadSummaryBool(record.Summary, "is_unlock");
		return $"{{\"retcode\":0,\"message\":\"OK\",\"is_unlock\":{flag.ToString().ToLowerInvariant()},\"data\":[{record.Payload}]}}";
	}

	private static bool ReadIsUnlock(string rawJson)
	{
		if (string.IsNullOrWhiteSpace(rawJson))
		{
			return true;
		}
		try
		{
			using JsonDocument jsonDocument = JsonDocument.Parse(rawJson);
			JsonElement rootElement = jsonDocument.RootElement;
			if (rootElement.TryGetProperty("is_unlock", out var value))
			{
				return GetBool(rootElement, "is_unlock");
			}
			if (rootElement.TryGetProperty("data", out var value2) && value2.ValueKind == JsonValueKind.Object && value2.TryGetProperty("is_unlock", out value))
			{
				return GetBool(value2, "is_unlock");
			}
			return true;
		}
		catch (JsonException)
		{
			return true;
		}
	}

	private CycleChallengeRecordEntity? PickPreferredRecord(string uid, ChallengeMode mode, IReadOnlyList<ChallengePeriod> periods)
	{
		if (periods.Count == 0)
		{
			return null;
		}
		foreach (ChallengePeriod period in periods)
		{
			if (ReadSummaryBool(period.Summary, "has_data"))
			{
				return _repository.Get(uid, mode, period.ScheduleId);
			}
		}
		return _repository.Get(uid, mode, periods[0].ScheduleId);
	}

	private static bool ReadSummaryBool(string? summaryJson, string property)
	{
		if (string.IsNullOrWhiteSpace(summaryJson))
		{
			return true;
		}
		try
		{
			using JsonDocument jsonDocument = JsonDocument.Parse(summaryJson);
			JsonElement value;
			return !jsonDocument.RootElement.TryGetProperty(property, out value) || GetBool(jsonDocument.RootElement, property);
		}
		catch (JsonException)
		{
			return true;
		}
	}

	private static string? NormalizeTime(JsonElement element, string property)
	{
		if (!element.TryGetProperty(property, out var value))
		{
			return null;
		}
		switch (value.ValueKind)
		{
		case JsonValueKind.Number:
		{
			if (value.TryGetInt64(out var value2))
			{
				return CycleChallengeTime.ToUtcStorageString(DateTimeOffset.FromUnixTimeSeconds(value2));
			}
			break;
		}
		case JsonValueKind.String:
			return NormalizeTimeString(value.GetString());
		}
		return null;
	}

	private static string? NormalizeScheduleTime(JsonElement element, string timeProperty, string dateTimeProperty, CycleChallengeTimeContext context)
	{
		if (element.TryGetProperty(timeProperty, out var value) && value.ValueKind == JsonValueKind.String && long.TryParse(value.GetString(), out var result) && result > 0)
		{
			return CycleChallengeTime.ToUtcStorageString(DateTimeOffset.FromUnixTimeSeconds(result));
		}
		if (element.TryGetProperty(dateTimeProperty, out var value2) && value2.ValueKind == JsonValueKind.Object)
		{
			int num = GetInt(value2, "year");
			int num2 = GetInt(value2, "month");
			int num3 = GetInt(value2, "day");
			int value3 = GetInt(value2, "hour");
			int value4 = GetInt(value2, "minute");
			int value5 = GetInt(value2, "second");
			if (num > 0 && num2 > 0 && num3 > 0)
			{
				return CycleChallengeTime.ToUtcStorageString(CycleChallengeTime.WallClockToDisplay(new DateTime(num, Math.Clamp(num2, 1, 12), Math.Clamp(num3, 1, 31), Math.Clamp(value3, 0, 23), Math.Clamp(value4, 0, 59), Math.Clamp(value5, 0, 59), DateTimeKind.Unspecified), context));
			}
		}
		return NormalizeTime(element, timeProperty);
	}

	private static string? NormalizeTimeString(string? raw)
	{
		if (string.IsNullOrWhiteSpace(raw))
		{
			return null;
		}
		string text = raw.Trim();
		if (long.TryParse(text, out var result))
		{
			return CycleChallengeTime.ToUtcStorageString(DateTimeOffset.FromUnixTimeSeconds(result));
		}
		if (!DateTimeOffset.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var result2))
		{
			return null;
		}
		return CycleChallengeTime.ToUtcStorageString(result2);
	}

	private static string GetString(JsonElement element, string property)
	{
		if (element.TryGetProperty(property, out var value))
		{
			return value.ValueKind switch
			{
				JsonValueKind.String => value.GetString() ?? string.Empty, 
				JsonValueKind.Number => value.GetRawText(), 
				_ => string.Empty, 
			};
		}
		return string.Empty;
	}

	private static int GetInt(JsonElement element, string property)
	{
		return SafeInt(element, property);
	}

	private static int SafeInt(JsonElement element, string property)
	{
		if (element.ValueKind != JsonValueKind.Object || !element.TryGetProperty(property, out var value))
		{
			return 0;
		}
		switch (value.ValueKind)
		{
		case JsonValueKind.Number:
		{
			if (value.TryGetInt32(out var value2))
			{
				return value2;
			}
			break;
		}
		case JsonValueKind.String:
		{
			if (int.TryParse(value.GetString(), out var result))
			{
				return result;
			}
			break;
		}
		}
		return 0;
	}

	private static bool GetBool(JsonElement element, string property)
	{
		if (element.ValueKind != JsonValueKind.Object || !element.TryGetProperty(property, out var value))
		{
			return false;
		}
		switch (value.ValueKind)
		{
		case JsonValueKind.True:
			return true;
		case JsonValueKind.String:
		{
			if (bool.TryParse(value.GetString(), out var result))
			{
				return result;
			}
			break;
		}
		}
		return false;
	}
}
