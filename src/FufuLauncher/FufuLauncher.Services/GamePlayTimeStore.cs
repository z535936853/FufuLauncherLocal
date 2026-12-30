using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using FufuLauncher.Helpers;
using FufuLauncher.Models;

namespace FufuLauncher.Services;

public sealed class GamePlayTimeStore
{
	public const int CurrentSchemaVersion = 2;

	public const string StorageIdentifier = "fufu.game-play-time";

	public const string CloudPlayTimeVersion = "v1.0";

	private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions
	{
		WriteIndented = true,
		PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
		PropertyNameCaseInsensitive = true
	};

	private static readonly JsonSerializerOptions CompactCloudJsonOptions = new JsonSerializerOptions
	{
		WriteIndented = false,
		PropertyNameCaseInsensitive = true,
		Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
	};

	private readonly object _sync = new object();

	private readonly SemaphoreSlim _writeLock = new SemaphoreSlim(1, 1);

	private readonly Dictionary<string, long> _dailyPlayTimeSeconds = new Dictionary<string, long>(StringComparer.Ordinal);

	private readonly Dictionary<string, long> _legacyDailySeconds = new Dictionary<string, long>(StringComparer.Ordinal);

	private readonly List<PlayTimeSegment> _segments = new List<PlayTimeSegment>();

	private string? _lastPlayDate;

	private bool _hasVerifiedStorageIdentity;

	private bool _isLoaded;

	public event EventHandler? PlayTimeChanged;

	public async Task<string> BuildCloudPlayTimeJsonAsync(string appVersion, CancellationToken cancellationToken = default(CancellationToken))
	{
		await EnsureInitializedAsync(cancellationToken);
		PlayTimeCloudDocument value;
		lock (_sync)
		{
			string text = (string.IsNullOrWhiteSpace(appVersion) ? "1.0.0" : appVersion.Trim());
			if (text.Length > 64)
			{
				text = text.Substring(0, 64);
			}
			ReplaceSegmentsNormalizedLocked(_segments);
			RecalculateDailyTotalsLocked(null);
			Dictionary<string, long> dictionary = new Dictionary<string, long>(StringComparer.Ordinal);
			foreach (KeyValuePair<string, long> item in _dailyPlayTimeSeconds.OrderBy<KeyValuePair<string, long>, string>((KeyValuePair<string, long> k) => k.Key, StringComparer.Ordinal))
			{
				if (IsValidDateKey(item.Key) && item.Value >= 0)
				{
					dictionary[item.Key] = item.Value;
				}
			}
			Dictionary<string, long> dictionary2 = new Dictionary<string, long>(StringComparer.Ordinal);
			foreach (KeyValuePair<string, long> item2 in _legacyDailySeconds.OrderBy<KeyValuePair<string, long>, string>((KeyValuePair<string, long> k) => k.Key, StringComparer.Ordinal))
			{
				if (IsValidDateKey(item2.Key) && item2.Value > 0)
				{
					dictionary2[item2.Key] = item2.Value;
				}
			}
			value = new PlayTimeCloudDocument
			{
				Info = new PlayTimeCloudInfo
				{
					ExportApp = "FufuLauncher",
					ExportAppVersion = text,
					PlaytimeVersion = "v1.0",
					ExportTimestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds()
				},
				Segments = _segments.Select((PlayTimeSegment s) => new PlayTimeSegment
				{
					Start = s.Start,
					End = s.End
				}).ToList(),
				DailySeconds = dictionary,
				LegacyDailySeconds = dictionary2
			};
		}
		return JsonSerializer.Serialize(value, CompactCloudJsonOptions);
	}

	public async Task<PlayTimeMergeResult> MergeCloudPlayTimeJsonAsync(string cloudJson, CancellationToken cancellationToken = default(CancellationToken))
	{
		if (!TryParseCloudDocument(cloudJson, out PlayTimeCloudDocument incomingDoc) || incomingDoc == null)
		{
			return new PlayTimeMergeResult
			{
				Ok = false,
				ErrorCode = "INVALID_PLAYTIME_SCHEMA"
			};
		}
		await _writeLock.WaitAsync(cancellationToken);
		PlayTimeMergeResult result;
		try
		{
			if (!IsLoadedFlag())
			{
				await LoadCoreAsync(cancellationToken);
			}
			GamePlayTimeDocument document;
			lock (_sync)
			{
				Dictionary<string, long> dictionary = new Dictionary<string, long>(_dailyPlayTimeSeconds, StringComparer.Ordinal);
				long num = dictionary.Values.Sum();
				List<PlayTimeSegment> list = NormalizeSegments(_segments);
				long num2 = SumSegmentSeconds(list);
				List<PlayTimeSegment> list2 = NormalizeSegments(incomingDoc.Segments);
				long num3 = SumSegmentSeconds(list2);
				Dictionary<string, long> dictionary2 = ComputeSegmentDailySeconds(list2);
				Dictionary<string, long> dictionary3 = new Dictionary<string, long>(StringComparer.Ordinal);
				if (incomingDoc.LegacyDailySeconds != null)
				{
					foreach (KeyValuePair<string, long> legacyDailySecond in incomingDoc.LegacyDailySeconds)
					{
						if (IsValidDateKey(legacyDailySecond.Key) && legacyDailySecond.Value > 0)
						{
							dictionary3[legacyDailySecond.Key] = legacyDailySecond.Value;
						}
					}
				}
				else
				{
					foreach (KeyValuePair<string, long> dailySecond in incomingDoc.DailySeconds)
					{
						if (IsValidDateKey(dailySecond.Key) && dailySecond.Value > 0)
						{
							long valueOrDefault = dictionary2.GetValueOrDefault(dailySecond.Key);
							long num4 = ((list2.Count == 0) ? dailySecond.Value : Math.Max(0L, dailySecond.Value - valueOrDefault));
							if (num4 > 0)
							{
								dictionary3[dailySecond.Key] = num4;
							}
						}
					}
				}
				List<PlayTimeSegment> list3 = new List<PlayTimeSegment>(list.Count + list2.Count);
				list3.AddRange(list);
				list3.AddRange(list2);
				List<PlayTimeSegment> segments = NormalizeSegments(list3);
				long num5 = SumSegmentSeconds(segments);
				long overlapDeduplicatedSeconds = Math.Max(0L, num2 + num3 - num5);
				ReplaceSegmentsNormalizedLocked(segments);
				foreach (KeyValuePair<string, long> item in dictionary3)
				{
					_legacyDailySeconds[item.Key] = Math.Max(_legacyDailySeconds.GetValueOrDefault(item.Key), item.Value);
				}
				RecalculateDailyTotalsLocked(dictionary);
				long num6 = _dailyPlayTimeSeconds.Values.Sum();
				long addedSeconds = Math.Max(0L, num6 - num);
				int num7 = 0;
				foreach (KeyValuePair<string, long> dailyPlayTimeSecond in _dailyPlayTimeSeconds)
				{
					if (dailyPlayTimeSecond.Value > dictionary.GetValueOrDefault(dailyPlayTimeSecond.Key))
					{
						num7++;
					}
				}
				result = new PlayTimeMergeResult
				{
					Ok = true,
					BeforeTotalSeconds = num,
					AfterTotalSeconds = num6,
					AddedSeconds = addedSeconds,
					IncomingSegmentSeconds = num3,
					OverlapDeduplicatedSeconds = overlapDeduplicatedSeconds,
					ResultingSegmentCount = _segments.Count,
					UpdatedDaysCount = num7
				};
				document = new GamePlayTimeDocument
				{
					SchemaVersion = 2,
					StorageKey = "fufu.game-play-time",
					LastPlayDate = _lastPlayDate,
					UpdatedAt = DateTimeOffset.Now,
					DailyPlayTimeSeconds = new Dictionary<string, long>(_dailyPlayTimeSeconds, StringComparer.Ordinal),
					LegacyDailySeconds = new Dictionary<string, long>(_legacyDailySeconds, StringComparer.Ordinal),
					Segments = _segments.Select((PlayTimeSegment s) => new PlayTimeSegment
					{
						Start = s.Start,
						End = s.End
					}).ToList()
				};
			}
			await SaveDocumentCoreAsync(document, cancellationToken);
		}
		finally
		{
			_writeLock.Release();
		}
		this.PlayTimeChanged?.Invoke(this, EventArgs.Empty);
		return result;
	}

	public static string? TryConvertPlayTimeJsonToCloudJson(string rawJson, string appVersion)
	{
		if (string.IsNullOrWhiteSpace(rawJson))
		{
			return null;
		}
		string text = (string.IsNullOrWhiteSpace(appVersion) ? "1.0.0" : appVersion.Trim());
		if (text.Length > 64)
		{
			text = text.Substring(0, 64);
		}
		if (TryParseCloudDocument(rawJson, out PlayTimeCloudDocument doc) && doc != null)
		{
			List<PlayTimeSegment> segments = NormalizeSegments(doc.Segments);
			Dictionary<string, long> dictionary = new Dictionary<string, long>(StringComparer.Ordinal);
			foreach (KeyValuePair<string, long> dailySecond in doc.DailySeconds)
			{
				if (IsValidDateKey(dailySecond.Key) && dailySecond.Value >= 0)
				{
					dictionary[dailySecond.Key] = dailySecond.Value;
				}
			}
			Dictionary<string, long> dictionary2 = ((doc.LegacyDailySeconds != null) ? new Dictionary<string, long>(StringComparer.Ordinal) : null);
			if (dictionary2 != null && doc.LegacyDailySeconds != null)
			{
				foreach (KeyValuePair<string, long> legacyDailySecond in doc.LegacyDailySeconds)
				{
					if (IsValidDateKey(legacyDailySecond.Key) && legacyDailySecond.Value >= 0)
					{
						dictionary2[legacyDailySecond.Key] = legacyDailySecond.Value;
					}
				}
			}
			return JsonSerializer.Serialize(new PlayTimeCloudDocument
			{
				Info = new PlayTimeCloudInfo
				{
					ExportApp = (string.IsNullOrWhiteSpace(doc.Info.ExportApp) ? "FufuLauncher" : doc.Info.ExportApp),
					ExportAppVersion = (string.IsNullOrWhiteSpace(doc.Info.ExportAppVersion) ? text : doc.Info.ExportAppVersion),
					PlaytimeVersion = "v1.0",
					ExportTimestamp = ((doc.Info.ExportTimestamp > 0) ? doc.Info.ExportTimestamp : DateTimeOffset.UtcNow.ToUnixTimeSeconds())
				},
				Segments = segments,
				DailySeconds = dictionary,
				LegacyDailySeconds = dictionary2
			}, CompactCloudJsonOptions);
		}
		try
		{
			GamePlayTimeDocument gamePlayTimeDocument = JsonSerializer.Deserialize<GamePlayTimeDocument>(rawJson, JsonOptions);
			if (gamePlayTimeDocument == null || !string.Equals(gamePlayTimeDocument.StorageKey, "fufu.game-play-time", StringComparison.Ordinal))
			{
				return null;
			}
			List<PlayTimeSegment> list = NormalizeSegments(gamePlayTimeDocument.Segments ?? new List<PlayTimeSegment>());
			Dictionary<string, long> dictionary3 = ComputeSegmentDailySeconds(list);
			Dictionary<string, long> dictionary4 = new Dictionary<string, long>(StringComparer.Ordinal);
			if (gamePlayTimeDocument.LegacyDailySeconds != null)
			{
				foreach (KeyValuePair<string, long> legacyDailySecond2 in gamePlayTimeDocument.LegacyDailySeconds)
				{
					if (IsValidDateKey(legacyDailySecond2.Key) && legacyDailySecond2.Value > 0)
					{
						dictionary4[legacyDailySecond2.Key] = legacyDailySecond2.Value;
					}
				}
			}
			Dictionary<string, long> dictionary5 = new Dictionary<string, long>(StringComparer.Ordinal);
			if (gamePlayTimeDocument.DailyPlayTimeSeconds != null)
			{
				foreach (KeyValuePair<string, long> dailyPlayTimeSecond in gamePlayTimeDocument.DailyPlayTimeSeconds)
				{
					if (IsValidDateKey(dailyPlayTimeSecond.Key) && dailyPlayTimeSecond.Value >= 0)
					{
						dictionary5[dailyPlayTimeSecond.Key] = dailyPlayTimeSecond.Value;
						long valueOrDefault = dictionary3.GetValueOrDefault(dailyPlayTimeSecond.Key);
						if (dailyPlayTimeSecond.Value > valueOrDefault && gamePlayTimeDocument.LegacyDailySeconds == null)
						{
							dictionary4[dailyPlayTimeSecond.Key] = dailyPlayTimeSecond.Value - valueOrDefault;
						}
					}
				}
			}
			foreach (KeyValuePair<string, long> item in dictionary3)
			{
				dictionary5[item.Key] = Math.Max(dictionary5.GetValueOrDefault(item.Key), dictionary4.GetValueOrDefault(item.Key) + item.Value);
			}
			return JsonSerializer.Serialize(new PlayTimeCloudDocument
			{
				Info = new PlayTimeCloudInfo
				{
					ExportApp = "FufuLauncher",
					ExportAppVersion = text,
					PlaytimeVersion = "v1.0",
					ExportTimestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds()
				},
				Segments = list,
				DailySeconds = dictionary5,
				LegacyDailySeconds = dictionary4
			}, CompactCloudJsonOptions);
		}
		catch
		{
			return null;
		}
	}

	public static string FormatMergeSummary(string slot, PlayTimeMergeResult merge)
	{
		string text = FormatSecondsReadable(merge.AfterTotalSeconds);
		if (merge.AddedSeconds <= 0)
		{
			return string.Format("CloudSync_PlayTimeMergedNoGainFormat".GetLocalized(), slot, text);
		}
		string text2 = FormatSecondsReadable(merge.AddedSeconds);
		if (merge.OverlapDeduplicatedSeconds > 0)
		{
			string text3 = FormatSecondsReadable(merge.OverlapDeduplicatedSeconds);
			return string.Format("CloudSync_PlayTimeMergedOverlapFormat".GetLocalized(), slot, text2, text3, text);
		}
		return string.Format("CloudSync_PlayTimeMergedAddedFormat".GetLocalized(), slot, text2, text);
	}

	public static string FormatSecondsReadable(long totalSeconds)
	{
		if (totalSeconds <= 0)
		{
			return string.Format("CloudSync_DurationSecsFormat".GetLocalized(), 0);
		}
		if (totalSeconds >= 3600)
		{
			long num = totalSeconds / 3600;
			long num2 = totalSeconds % 3600 / 60;
			return string.Format("CloudSync_DurationHoursMinsFormat".GetLocalized(), num, num2);
		}
		if (totalSeconds >= 60)
		{
			long num3 = totalSeconds / 60;
			long num4 = totalSeconds % 60;
			return string.Format("CloudSync_DurationMinsSecsFormat".GetLocalized(), num3, num4);
		}
		return string.Format("CloudSync_DurationSecsFormat".GetLocalized(), totalSeconds);
	}

	private static bool TryParseCloudDocument(string rawJson, out PlayTimeCloudDocument? doc)
	{
		doc = null;
		if (string.IsNullOrWhiteSpace(rawJson))
		{
			return false;
		}
		try
		{
			using JsonDocument jsonDocument = JsonDocument.Parse(rawJson);
			if (jsonDocument.RootElement.ValueKind != JsonValueKind.Object)
			{
				return false;
			}
			JsonElement rootElement = jsonDocument.RootElement;
			if (!rootElement.TryGetProperty("info", out var value) || value.ValueKind != JsonValueKind.Object)
			{
				return false;
			}
			if (!value.TryGetProperty("playtime_version", out var value2) || value2.ValueKind != JsonValueKind.String || !string.Equals(value2.GetString(), "v1.0", StringComparison.Ordinal))
			{
				return false;
			}
			if (!rootElement.TryGetProperty("segments", out var value3) || value3.ValueKind != JsonValueKind.Array)
			{
				return false;
			}
			if (!rootElement.TryGetProperty("daily_seconds", out var value4) || value4.ValueKind != JsonValueKind.Object)
			{
				return false;
			}
			PlayTimeCloudDocument playTimeCloudDocument = JsonSerializer.Deserialize<PlayTimeCloudDocument>(rawJson, CompactCloudJsonOptions);
			if (playTimeCloudDocument?.Info == null || playTimeCloudDocument.Segments == null || playTimeCloudDocument.DailySeconds == null)
			{
				return false;
			}
			foreach (PlayTimeSegment segment in playTimeCloudDocument.Segments)
			{
				if (segment == null || segment.Start < 0 || segment.End < segment.Start)
				{
					return false;
				}
			}
			foreach (KeyValuePair<string, long> dailySecond in playTimeCloudDocument.DailySeconds)
			{
				if (!IsValidDateKey(dailySecond.Key) || dailySecond.Value < 0)
				{
					return false;
				}
			}
			if (playTimeCloudDocument.LegacyDailySeconds != null)
			{
				foreach (KeyValuePair<string, long> legacyDailySecond in playTimeCloudDocument.LegacyDailySeconds)
				{
					if (!IsValidDateKey(legacyDailySecond.Key) || legacyDailySecond.Value < 0)
					{
						return false;
					}
				}
			}
			doc = playTimeCloudDocument;
			return true;
		}
		catch
		{
			return false;
		}
	}

	public IReadOnlyDictionary<string, long> GetDailyPlayTimeSnapshot()
	{
		lock (_sync)
		{
			return new Dictionary<string, long>(_dailyPlayTimeSeconds, StringComparer.Ordinal);
		}
	}

	public async Task EnsureInitializedAsync(CancellationToken cancellationToken = default(CancellationToken))
	{
		lock (_sync)
		{
			if (_isLoaded)
			{
				return;
			}
		}
		await _writeLock.WaitAsync(cancellationToken);
		try
		{
			lock (_sync)
			{
				if (_isLoaded)
				{
					return;
				}
			}
			await LoadCoreAsync(cancellationToken);
		}
		finally
		{
			_writeLock.Release();
		}
	}

	public async Task<PlayTimeLocalSummary> GetSummaryAsync(CancellationToken cancellationToken = default(CancellationToken))
	{
		await EnsureInitializedAsync(cancellationToken);
		lock (_sync)
		{
			long segmentedSeconds = SumSegmentSeconds(_segments);
			long totalSeconds = _dailyPlayTimeSeconds.Values.Sum();
			long legacySeconds = _legacyDailySeconds.Values.Sum();
			int totalDays = _dailyPlayTimeSeconds.Count<KeyValuePair<string, long>>((KeyValuePair<string, long> kv) => kv.Value > 0);
			return new PlayTimeLocalSummary
			{
				TotalDays = totalDays,
				TotalSeconds = totalSeconds,
				SegmentCount = _segments.Count,
				SegmentedSeconds = segmentedSeconds,
				LegacySeconds = legacySeconds
			};
		}
	}

	public async Task LoadAsync(CancellationToken cancellationToken = default(CancellationToken))
	{
		await _writeLock.WaitAsync(cancellationToken);
		try
		{
			await LoadCoreAsync(cancellationToken);
		}
		finally
		{
			_writeLock.Release();
		}
		this.PlayTimeChanged?.Invoke(this, EventArgs.Empty);
	}

	private async Task LoadCoreAsync(CancellationToken cancellationToken)
	{
		lock (_sync)
		{
			_dailyPlayTimeSeconds.Clear();
			_legacyDailySeconds.Clear();
			_segments.Clear();
			_lastPlayDate = null;
			_hasVerifiedStorageIdentity = false;
		}
		string storagePath = AppPaths.GamePlayTimeFile;
		if (File.Exists(storagePath))
		{
			if (await TryLoadAsync(storagePath, cancellationToken))
			{
				lock (_sync)
				{
					_isLoaded = true;
				}
				if (_hasVerifiedStorageIdentity)
				{
					await RetireMigratedLegacyAsync(cancellationToken);
				}
				return;
			}
			BackupCorruptStorage(storagePath);
		}
		await MigrateLegacyCoreAsync(cancellationToken);
		lock (_sync)
		{
			_isLoaded = true;
		}
	}

	public void AddPlayTime(DateTime localDate, long secondsToAdd)
	{
		if (secondsToAdd <= 0)
		{
			return;
		}
		long num = Math.Max(secondsToAdd, ToDateTimeOffset(localDate).ToUnixTimeSeconds());
		long start = Math.Max(0L, num - secondsToAdd);
		string text = localDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
		lock (_sync)
		{
			if (_segments.Count > 0)
			{
				List<PlayTimeSegment> segments = _segments;
				PlayTimeSegment playTimeSegment = segments[segments.Count - 1];
				if (num >= playTimeSegment.End - 5 && num <= playTimeSegment.End + secondsToAdd + 25)
				{
					playTimeSegment.End += secondsToAdd;
				}
				else
				{
					_segments.Add(new PlayTimeSegment
					{
						Start = start,
						End = num
					});
					ReplaceSegmentsNormalizedLocked(_segments);
				}
			}
			else
			{
				_segments.Add(new PlayTimeSegment
				{
					Start = start,
					End = num
				});
			}
			string text2 = text;
			RecalculateDailyTotalsLocked(null);
			if (string.IsNullOrEmpty(_lastPlayDate) || string.CompareOrdinal(text2, _lastPlayDate) > 0)
			{
				_lastPlayDate = text2;
			}
		}
	}

	public async Task SaveAsync(CancellationToken cancellationToken = default(CancellationToken))
	{
		await _writeLock.WaitAsync(cancellationToken);
		try
		{
			await SaveDocumentCoreAsync(BuildDocumentSnapshot(), cancellationToken);
		}
		finally
		{
			_writeLock.Release();
		}
	}

	private GamePlayTimeDocument BuildDocumentSnapshot()
	{
		lock (_sync)
		{
			return new GamePlayTimeDocument
			{
				SchemaVersion = 2,
				StorageKey = "fufu.game-play-time",
				LastPlayDate = _lastPlayDate,
				UpdatedAt = DateTimeOffset.Now,
				DailyPlayTimeSeconds = new Dictionary<string, long>(_dailyPlayTimeSeconds, StringComparer.Ordinal),
				LegacyDailySeconds = new Dictionary<string, long>(_legacyDailySeconds, StringComparer.Ordinal),
				Segments = _segments.Select((PlayTimeSegment s) => new PlayTimeSegment
				{
					Start = s.Start,
					End = s.End
				}).ToList()
			};
		}
	}

	private static async Task SaveDocumentCoreAsync(GamePlayTimeDocument document, CancellationToken cancellationToken)
	{
		string json = JsonSerializer.Serialize(document, JsonOptions);
		await WriteAtomicallyAsync(AppPaths.GamePlayTimeFile, json, cancellationToken);
	}

	private bool IsLoadedFlag()
	{
		lock (_sync)
		{
			return _isLoaded;
		}
	}

	private async Task<bool> TryLoadAsync(string path, CancellationToken cancellationToken)
	{
		try
		{
			GamePlayTimeDocument gamePlayTimeDocument = JsonSerializer.Deserialize<GamePlayTimeDocument>(await File.ReadAllTextAsync(path, cancellationToken), JsonOptions);
			if (gamePlayTimeDocument == null)
			{
				return false;
			}
			Dictionary<string, long> dailyPlayTimeSeconds = gamePlayTimeDocument.DailyPlayTimeSeconds;
			lock (_sync)
			{
				_dailyPlayTimeSeconds.Clear();
				_legacyDailySeconds.Clear();
				_segments.Clear();
				if (gamePlayTimeDocument.Segments != null)
				{
					ReplaceSegmentsNormalizedLocked(gamePlayTimeDocument.Segments);
				}
				Dictionary<string, long> dictionary = ComputeSegmentDailySeconds(_segments);
				if (gamePlayTimeDocument.LegacyDailySeconds != null)
				{
					foreach (KeyValuePair<string, long> legacyDailySecond in gamePlayTimeDocument.LegacyDailySeconds)
					{
						if (IsValidDateKey(legacyDailySecond.Key) && legacyDailySecond.Value > 0)
						{
							_legacyDailySeconds[legacyDailySecond.Key] = legacyDailySecond.Value;
						}
					}
				}
				Dictionary<string, long> dictionary2 = new Dictionary<string, long>(StringComparer.Ordinal);
				if (dailyPlayTimeSeconds != null)
				{
					foreach (KeyValuePair<string, long> item in dailyPlayTimeSeconds)
					{
						if (IsValidDateKey(item.Key) && item.Value >= 0)
						{
							dictionary2[item.Key] = item.Value;
							long valueOrDefault = dictionary.GetValueOrDefault(item.Key);
							if (item.Value > valueOrDefault && gamePlayTimeDocument.LegacyDailySeconds == null)
							{
								_legacyDailySeconds[item.Key] = Math.Max(_legacyDailySeconds.GetValueOrDefault(item.Key), item.Value - valueOrDefault);
							}
						}
					}
				}
				_lastPlayDate = gamePlayTimeDocument.LastPlayDate;
				RecalculateDailyTotalsLocked(dictionary2);
				bool flag = string.Equals(gamePlayTimeDocument.StorageKey, "fufu.game-play-time", StringComparison.Ordinal);
				if (flag)
				{
					int schemaVersion = gamePlayTimeDocument.SchemaVersion;
					bool flag2 = (uint)(schemaVersion - 1) <= 1u;
					flag = flag2;
				}
				_hasVerifiedStorageIdentity = flag;
			}
			return true;
		}
		catch (Exception ex) when (((ex is JsonException || ex is IOException || ex is UnauthorizedAccessException) ? 1 : 0) != 0)
		{
			return false;
		}
	}

	private static async Task WriteAtomicallyAsync(string path, string json, CancellationToken cancellationToken)
	{
		string directoryName = Path.GetDirectoryName(path);
		if (!string.IsNullOrEmpty(directoryName))
		{
			Directory.CreateDirectory(directoryName);
		}
		string tempPath = path + ".tmp";
		await File.WriteAllTextAsync(tempPath, json, Encoding.UTF8, cancellationToken);
		File.Move(tempPath, path, overwrite: true);
	}

	private static void BackupCorruptStorage(string path)
	{
		try
		{
			string destFileName = $"{path}.corrupt.{DateTime.Now:yyyyMMddHHmmss}.bak";
			File.Copy(path, destFileName, overwrite: true);
		}
		catch (Exception)
		{
		}
	}

	private async Task MigrateLegacyCoreAsync(CancellationToken cancellationToken)
	{
		string legacyPath = AppPaths.LegacyFufuConfigFile;
		if (!File.Exists(legacyPath))
		{
			return;
		}
		LegacyGamePlayTimeConfig legacyGamePlayTimeConfig;
		try
		{
			legacyGamePlayTimeConfig = JsonSerializer.Deserialize<LegacyGamePlayTimeConfig>(await File.ReadAllTextAsync(legacyPath, cancellationToken), JsonOptions);
		}
		catch (Exception ex) when (((ex is JsonException || ex is IOException || ex is UnauthorizedAccessException) ? 1 : 0) != 0)
		{
			return;
		}
		if (legacyGamePlayTimeConfig == null)
		{
			return;
		}
		lock (_sync)
		{
			if (legacyGamePlayTimeConfig.GamePlayTimeData != null)
			{
				foreach (KeyValuePair<string, long> gamePlayTimeDatum in legacyGamePlayTimeConfig.GamePlayTimeData)
				{
					if (IsValidDateKey(gamePlayTimeDatum.Key) && gamePlayTimeDatum.Value >= 0)
					{
						_legacyDailySeconds[gamePlayTimeDatum.Key] = gamePlayTimeDatum.Value;
					}
				}
			}
			_lastPlayDate = (string.IsNullOrWhiteSpace(legacyGamePlayTimeConfig.LastPlayDate) ? null : legacyGamePlayTimeConfig.LastPlayDate);
			RecalculateDailyTotalsLocked(null);
		}
		try
		{
			await SaveDocumentCoreAsync(BuildDocumentSnapshot(), cancellationToken);
		}
		catch (Exception)
		{
			return;
		}
		if (await VerifyMigratedStorageAsync(cancellationToken))
		{
			TryDeleteLegacyConfig(legacyPath);
		}
	}

	private async Task RetireMigratedLegacyAsync(CancellationToken cancellationToken)
	{
		string legacyPath = AppPaths.LegacyFufuConfigFile;
		if (!File.Exists(legacyPath))
		{
			return;
		}
		LegacyGamePlayTimeConfig legacyGamePlayTimeConfig;
		try
		{
			legacyGamePlayTimeConfig = JsonSerializer.Deserialize<LegacyGamePlayTimeConfig>(await File.ReadAllTextAsync(legacyPath, cancellationToken), JsonOptions);
		}
		catch (Exception ex) when (((ex is JsonException || ex is IOException || ex is UnauthorizedAccessException) ? 1 : 0) != 0)
		{
			return;
		}
		if (legacyGamePlayTimeConfig == null)
		{
			return;
		}
		lock (_sync)
		{
			if (legacyGamePlayTimeConfig.GamePlayTimeData != null)
			{
				foreach (KeyValuePair<string, long> gamePlayTimeDatum in legacyGamePlayTimeConfig.GamePlayTimeData)
				{
					if (!string.IsNullOrWhiteSpace(gamePlayTimeDatum.Key) && gamePlayTimeDatum.Value > 0 && (!_dailyPlayTimeSeconds.TryGetValue(gamePlayTimeDatum.Key, out var value) || value < gamePlayTimeDatum.Value))
					{
						return;
					}
				}
			}
		}
		TryDeleteLegacyConfig(legacyPath);
	}

	private async Task<bool> VerifyMigratedStorageAsync(CancellationToken cancellationToken)
	{
		try
		{
			GamePlayTimeDocument gamePlayTimeDocument = JsonSerializer.Deserialize<GamePlayTimeDocument>(await File.ReadAllTextAsync(AppPaths.GamePlayTimeFile, cancellationToken), JsonOptions);
			if (gamePlayTimeDocument == null)
			{
				return false;
			}
			if (!string.Equals(gamePlayTimeDocument.StorageKey, "fufu.game-play-time", StringComparison.Ordinal))
			{
				return false;
			}
			if (gamePlayTimeDocument.SchemaVersion != 2)
			{
				return false;
			}
			Dictionary<string, long> dailyPlayTimeSeconds = gamePlayTimeDocument.DailyPlayTimeSeconds;
			if (dailyPlayTimeSeconds == null)
			{
				return false;
			}
			lock (_sync)
			{
				if (!string.Equals(gamePlayTimeDocument.LastPlayDate, _lastPlayDate, StringComparison.Ordinal))
				{
					return false;
				}
				if (dailyPlayTimeSeconds.Count != _dailyPlayTimeSeconds.Count)
				{
					return false;
				}
				foreach (KeyValuePair<string, long> dailyPlayTimeSecond in _dailyPlayTimeSeconds)
				{
					if (!dailyPlayTimeSeconds.TryGetValue(dailyPlayTimeSecond.Key, out var value) || value != dailyPlayTimeSecond.Value)
					{
						return false;
					}
				}
			}
			return true;
		}
		catch (Exception ex) when (((ex is JsonException || ex is IOException || ex is UnauthorizedAccessException) ? 1 : 0) != 0)
		{
			return false;
		}
	}

	private static void TryDeleteLegacyConfig(string path)
	{
		try
		{
			if (File.Exists(path))
			{
				File.Delete(path);
			}
		}
		catch (Exception)
		{
		}
	}

	private void ReplaceSegmentsNormalizedLocked(List<PlayTimeSegment> segments)
	{
		List<PlayTimeSegment> collection = NormalizeSegments(segments);
		_segments.Clear();
		_segments.AddRange(collection);
	}

	private void RecalculateDailyTotalsLocked(IReadOnlyDictionary<string, long>? beforeDailyFloor)
	{
		Dictionary<string, long> dictionary = ComputeSegmentDailySeconds(_segments);
		HashSet<string> hashSet = new HashSet<string>(_legacyDailySeconds.Keys, StringComparer.Ordinal);
		hashSet.UnionWith(dictionary.Keys);
		if (beforeDailyFloor != null)
		{
			hashSet.UnionWith(beforeDailyFloor.Keys);
		}
		_dailyPlayTimeSeconds.Clear();
		string text = _lastPlayDate;
		foreach (string item in hashSet)
		{
			if (!IsValidDateKey(item))
			{
				continue;
			}
			long num = Math.Max(0L, _legacyDailySeconds.GetValueOrDefault(item));
			long num2 = Math.Max(0L, dictionary.GetValueOrDefault(item));
			long num3 = num + num2;
			if (beforeDailyFloor != null && beforeDailyFloor.TryGetValue(item, out var value) && num3 < value)
			{
				long num4 = value - num3;
				num += num4;
				_legacyDailySeconds[item] = num;
				num3 = value;
			}
			if (num3 > 0)
			{
				_dailyPlayTimeSeconds[item] = num3;
				if (string.IsNullOrEmpty(text) || string.CompareOrdinal(item, text) > 0)
				{
					text = item;
				}
			}
		}
		_lastPlayDate = text;
	}

	private static List<PlayTimeSegment> NormalizeSegments(IEnumerable<PlayTimeSegment> rawSegments)
	{
		List<PlayTimeSegment> list = new List<PlayTimeSegment>();
		foreach (PlayTimeSegment rawSegment in rawSegments)
		{
			if (rawSegment != null && rawSegment.Start >= 0 && rawSegment.End > rawSegment.Start)
			{
				list.Add(new PlayTimeSegment
				{
					Start = rawSegment.Start,
					End = rawSegment.End
				});
			}
		}
		if (list.Count == 0)
		{
			return list;
		}
		list.Sort(delegate(PlayTimeSegment a, PlayTimeSegment b)
		{
			int num2 = a.Start.CompareTo(b.Start);
			return (num2 == 0) ? a.End.CompareTo(b.End) : num2;
		});
		List<PlayTimeSegment> list2 = new List<PlayTimeSegment>(list.Count) { list[0] };
		for (int num = 1; num < list.Count; num++)
		{
			PlayTimeSegment playTimeSegment = list[num];
			PlayTimeSegment playTimeSegment2 = list2[list2.Count - 1];
			if (playTimeSegment.Start <= playTimeSegment2.End)
			{
				if (playTimeSegment.End > playTimeSegment2.End)
				{
					playTimeSegment2.End = playTimeSegment.End;
				}
			}
			else
			{
				list2.Add(playTimeSegment);
			}
		}
		return list2;
	}

	private static long SumSegmentSeconds(IReadOnlyList<PlayTimeSegment> segments)
	{
		long num = 0L;
		for (int i = 0; i < segments.Count; i++)
		{
			long num2 = segments[i].End - segments[i].Start;
			if (num2 > 0)
			{
				num += num2;
			}
		}
		return num;
	}

	private static Dictionary<string, long> ComputeSegmentDailySeconds(IReadOnlyList<PlayTimeSegment> normalizedSegments)
	{
		Dictionary<string, long> dictionary = new Dictionary<string, long>(StringComparer.Ordinal);
		for (int i = 0; i < normalizedSegments.Count; i++)
		{
			PlayTimeSegment playTimeSegment = normalizedSegments[i];
			if (playTimeSegment.End <= playTimeSegment.Start)
			{
				continue;
			}
			DateTimeOffset dateTimeOffset = DateTimeOffset.FromUnixTimeSeconds(playTimeSegment.Start).ToLocalTime();
			DateTimeOffset dateTimeOffset2 = DateTimeOffset.FromUnixTimeSeconds(playTimeSegment.End).ToLocalTime();
			while (dateTimeOffset < dateTimeOffset2)
			{
				DateTime dateTime = dateTimeOffset.Date.AddDays(1.0);
				TimeSpan utcOffset = TimeZoneInfo.Local.GetUtcOffset(dateTime);
				DateTimeOffset dateTimeOffset3 = new DateTimeOffset(dateTime, utcOffset);
				DateTimeOffset obj = ((dateTimeOffset2 < dateTimeOffset3) ? dateTimeOffset2 : dateTimeOffset3);
				long num = (long)(obj - dateTimeOffset).TotalSeconds;
				if (num > 0)
				{
					string key = dateTimeOffset.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
					dictionary[key] = dictionary.GetValueOrDefault(key) + num;
				}
				dateTimeOffset = obj;
			}
		}
		return dictionary;
	}

	private static DateTimeOffset ToDateTimeOffset(DateTime dt)
	{
		if (dt.Kind == DateTimeKind.Utc)
		{
			return new DateTimeOffset(dt, TimeSpan.Zero);
		}
		return new DateTimeOffset(dt, TimeZoneInfo.Local.GetUtcOffset(dt));
	}

	private static bool IsValidDateKey(string key)
	{
		DateOnly result;
		if (!string.IsNullOrEmpty(key) && key.Length == 10)
		{
			return DateOnly.TryParseExact(key, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out result);
		}
		return false;
	}
}
