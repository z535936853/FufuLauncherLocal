using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using FufuLauncher.Data.Entities;
using FufuLauncher.Data.Repositories;
using FufuLauncher.Helpers;
using FufuLauncher.Models;
using FufuLauncher.Models.UIGF;
using FufuLauncher.ViewModels;

namespace FufuLauncher.Services;

public static class CloudArchiveLocalBridge
{
	private sealed class UiafBridgeDocument
	{
		[JsonPropertyName("list")]
		public List<UiafBridgeItem>? List { get; set; }
	}

	private sealed class UiafBridgeItem
	{
		[JsonPropertyName("id")]
		public int Id { get; set; }

		[JsonPropertyName("current")]
		public int Current { get; set; }

		[JsonPropertyName("status")]
		public int Status { get; set; }

		[JsonPropertyName("timestamp")]
		public long Timestamp { get; set; }
	}

	private static readonly JsonSerializerOptions ReadOptions = new JsonSerializerOptions
	{
		PropertyNameCaseInsensitive = true,
		NumberHandling = JsonNumberHandling.AllowReadingFromString,
		ReadCommentHandling = JsonCommentHandling.Skip,
		PropertyNamingPolicy = JsonNamingPolicy.CamelCase
	};

	private static readonly JsonSerializerOptions WriteOptions = new JsonSerializerOptions
	{
		WriteIndented = false,
		Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
	};

	public static List<FufuCloudUigfUidItem> InspectUigfUids(string jsonContent)
	{
		List<FufuCloudUigfUidItem> list = new List<FufuCloudUigfUidItem>();
		if (string.IsNullOrWhiteSpace(jsonContent))
		{
			return list;
		}
		UIGFJson uIGFJson;
		try
		{
			uIGFJson = JsonSerializer.Deserialize<UIGFJson>(jsonContent, ReadOptions);
		}
		catch
		{
			return list;
		}
		if (uIGFJson == null)
		{
			return list;
		}
		Dictionary<string, int> dictionary = new Dictionary<string, int>(StringComparer.Ordinal);
		if (uIGFJson.Hk4e != null && uIGFJson.Hk4e.Count > 0)
		{
			foreach (UIGFEntry item in uIGFJson.Hk4e)
			{
				string text = (item.Uid ?? string.Empty).Trim();
				if (!string.IsNullOrWhiteSpace(text) && item.List != null && item.List.Count != 0)
				{
					dictionary[text] = dictionary.GetValueOrDefault(text, 0) + item.List.Count;
				}
			}
		}
		else if (uIGFJson.List != null && uIGFJson.List.Count > 0)
		{
			string key = (string.IsNullOrWhiteSpace(uIGFJson.Info?.Uid) ? "unknown" : uIGFJson.Info.Uid.Trim());
			dictionary[key] = uIGFJson.List.Count;
		}
		foreach (var (uid, recordCount) in dictionary.OrderBy<KeyValuePair<string, int>, string>((KeyValuePair<string, int> kv) => kv.Key, StringComparer.Ordinal))
		{
			list.Add(new FufuCloudUigfUidItem
			{
				Uid = uid,
				RecordCount = recordCount,
				IsSelected = true
			});
		}
		return list;
	}

	public static string? FilterUigfJsonByUids(string jsonContent, IReadOnlySet<string> selectedUids)
	{
		if (string.IsNullOrWhiteSpace(jsonContent) || selectedUids.Count == 0)
		{
			return null;
		}
		UIGFJson uIGFJson;
		try
		{
			uIGFJson = JsonSerializer.Deserialize<UIGFJson>(jsonContent, ReadOptions);
		}
		catch
		{
			return null;
		}
		if (uIGFJson == null)
		{
			return null;
		}
		if (uIGFJson.Hk4e != null && uIGFJson.Hk4e.Count > 0)
		{
			List<UIGFEntry> list = uIGFJson.Hk4e.Where(delegate(UIGFEntry e)
			{
				if (!string.IsNullOrWhiteSpace(e.Uid) && selectedUids.Contains(e.Uid.Trim()))
				{
					List<UIGFItem> list2 = e.List;
					if (list2 != null)
					{
						return list2.Count > 0;
					}
					return false;
				}
				return false;
			}).ToList();
			if (list.Count == 0)
			{
				return null;
			}
			return JsonSerializer.Serialize(new
			{
				info = uIGFJson.Info,
				hk4e = list
			}, WriteOptions);
		}
		if (uIGFJson.List != null && uIGFJson.List.Count > 0)
		{
			string item = (string.IsNullOrWhiteSpace(uIGFJson.Info?.Uid) ? "unknown" : uIGFJson.Info.Uid.Trim());
			if (!selectedUids.Contains(item))
			{
				return null;
			}
			return jsonContent;
		}
		return null;
	}

	public static async Task<(bool Success, int ImportedAccounts, int ImportedRecords, string? DisplayUid)> ImportUigfToLocalAsync(string jsonContent, IReadOnlySet<string>? selectedUids)
	{
		string text = ((selectedUids != null) ? FilterUigfJsonByUids(jsonContent, selectedUids) : jsonContent);
		if (string.IsNullOrWhiteSpace(text))
		{
			return (Success: false, ImportedAccounts: 0, ImportedRecords: 0, DisplayUid: null);
		}
		return await App.GetService<GachaAnalysisViewModel>().ImportUigfJsonFromCloudAsync(text);
	}

	public static (bool Ok, int TotalItems, int CompletedItems) InspectUiafJson(string jsonContent)
	{
		if (string.IsNullOrWhiteSpace(jsonContent))
		{
			return (Ok: false, TotalItems: 0, CompletedItems: 0);
		}
		try
		{
			UiafBridgeDocument uiafBridgeDocument = JsonSerializer.Deserialize<UiafBridgeDocument>(jsonContent, ReadOptions);
			if (uiafBridgeDocument?.List == null || uiafBridgeDocument.List.Count == 0)
			{
				return (Ok: false, TotalItems: 0, CompletedItems: 0);
			}
			List<UiafBridgeItem> list = uiafBridgeDocument.List.Where((UiafBridgeItem i) => i.Id > 0).ToList();
			if (list.Count == 0)
			{
				return (Ok: false, TotalItems: 0, CompletedItems: 0);
			}
			int item = list.Count((UiafBridgeItem i) => i.Status == 2 || i.Status == 3);
			return (Ok: true, TotalItems: list.Count, CompletedItems: item);
		}
		catch
		{
			return (Ok: false, TotalItems: 0, CompletedItems: 0);
		}
	}

	public static List<LocalAchievementProfileOption> GetLocalAchievementProfiles()
	{
		string dataDir = AppPaths.DataDir;
		string path = Path.Combine(dataDir, "archives");
		string dbPath = Path.Combine(dataDir, "achievements.db");
		string path2 = Path.Combine(dataDir, "current_profile.txt");
		string text = (File.Exists(path2) ? File.ReadAllText(path2).Trim() : string.Empty);
		string displayName = (string.IsNullOrWhiteSpace(text) ? "CloudSync_UiafTargetCurrentDefault".GetLocalized() : string.Format("CloudSync_UiafTargetCurrentNamedFormat".GetLocalized(), text));
		List<LocalAchievementProfileOption> list = new List<LocalAchievementProfileOption>
		{
			new LocalAchievementProfileOption
			{
				DisplayName = displayName,
				ProfileName = text,
				DbPath = dbPath,
				IsCurrentActive = true
			}
		};
		if (Directory.Exists(path))
		{
			foreach (string item in Directory.GetFiles(path, "*.db").OrderBy<string, string>((string p) => Path.GetFileNameWithoutExtension(p), StringComparer.OrdinalIgnoreCase))
			{
				string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(item);
				if (!string.IsNullOrWhiteSpace(fileNameWithoutExtension) && (string.IsNullOrWhiteSpace(text) || !string.Equals(fileNameWithoutExtension, text, StringComparison.OrdinalIgnoreCase)))
				{
					list.Add(new LocalAchievementProfileOption
					{
						DisplayName = string.Format("CloudSync_UiafTargetNamedFormat".GetLocalized(), fileNameWithoutExtension),
						ProfileName = fileNameWithoutExtension,
						DbPath = item,
						IsCurrentActive = false
					});
				}
			}
		}
		list.Add(new LocalAchievementProfileOption
		{
			DisplayName = "CloudSync_UiafTargetNewProfile".GetLocalized(),
			IsNewProfileOption = true
		});
		return list;
	}

	public static async Task<(bool Ok, int UpdatedCount, string TargetDisplayName, string? ErrorMessage)> MergeUiafToLocalProfileAsync(string jsonContent, LocalAchievementProfileOption targetOption, string? newProfileName)
	{
		UiafBridgeDocument doc;
		try
		{
			doc = JsonSerializer.Deserialize<UiafBridgeDocument>(jsonContent, ReadOptions);
		}
		catch
		{
			return (Ok: false, UpdatedCount: 0, TargetDisplayName: string.Empty, ErrorMessage: "CloudSync_ErrInvalidFormat".GetLocalized());
		}
		if (doc?.List == null || doc.List.Count == 0)
		{
			return (Ok: false, UpdatedCount: 0, TargetDisplayName: string.Empty, ErrorMessage: "CloudSync_ErrInvalidFormat".GetLocalized());
		}
		string dataDir = AppPaths.DataDir;
		string text = Path.Combine(dataDir, "archives");
		string text2 = Path.Combine(dataDir, "achievements.db");
		string path = Path.Combine(dataDir, "current_profile.txt");
		bool shouldSyncNamedBackup = false;
		string syncBackupPath = null;
		string targetDbPath;
		string displayName;
		if (targetOption.IsNewProfileOption)
		{
			string text3 = (newProfileName ?? string.Empty).Trim();
			char[] invalidFileNameChars = Path.GetInvalidFileNameChars();
			foreach (char oldChar in invalidFileNameChars)
			{
				text3 = text3.Replace(oldChar, '_');
			}
			if (string.IsNullOrWhiteSpace(text3))
			{
				return (Ok: false, UpdatedCount: 0, TargetDisplayName: string.Empty, ErrorMessage: "CloudSync_UiafNewProfileEmptyErr".GetLocalized());
			}
			Directory.CreateDirectory(text);
			targetDbPath = Path.Combine(text, text3 + ".db");
			if (File.Exists(targetDbPath))
			{
				return (Ok: false, UpdatedCount: 0, TargetDisplayName: string.Empty, ErrorMessage: "CloudSync_UiafNewProfileExistsErr".GetLocalized());
			}
			displayName = text3;
		}
		else if (targetOption.IsCurrentActive)
		{
			Directory.CreateDirectory(dataDir);
			targetDbPath = text2;
			string text4 = (File.Exists(path) ? File.ReadAllText(path).Trim() : string.Empty);
			displayName = (string.IsNullOrWhiteSpace(text4) ? "CloudSync_UiafDefaultProfileName".GetLocalized() : text4);
			if (!string.IsNullOrWhiteSpace(text4))
			{
				string text5 = Path.Combine(text, text4 + ".db");
				if (File.Exists(text5))
				{
					shouldSyncNamedBackup = true;
					syncBackupPath = text5;
				}
			}
		}
		else
		{
			targetDbPath = targetOption.DbPath;
			displayName = targetOption.ProfileName;
		}
		AchievementRepository repo = App.GetService<AchievementRepository>();
		string assetsPath = Path.Combine(AppContext.BaseDirectory, "Assets", "achievements.json");
		try
		{
			return (Ok: true, UpdatedCount: await Task.Run(delegate
			{
				try
				{
					repo.ChangeDatabase(targetDbPath);
					repo.InvalidateMigrationCache(targetDbPath);
					List<AchievementEntity> allAchievements = repo.GetAllAchievements();
					if (allAchievements.Count == 0 && File.Exists(assetsPath))
					{
						List<AchievementCategory> list = JsonSerializer.Deserialize<List<AchievementCategory>>(File.ReadAllText(assetsPath), ReadOptions);
						if (list != null && list.Count > 0)
						{
							List<AchievementEntity> list2 = new List<AchievementEntity>();
							foreach (AchievementCategory item in list)
							{
								if (item.Achievements != null)
								{
									string categoryName = (string.IsNullOrWhiteSpace(item.Name) ? "AchievementWindow_UnknownCategory".GetLocalized() : item.Name);
									foreach (AchievementItem achievement in item.Achievements)
									{
										list2.Add(new AchievementEntity
										{
											Id = achievement.Id,
											Title = (achievement.Title ?? string.Empty),
											CategoryName = categoryName,
											RawJson = JsonSerializer.Serialize(achievement, WriteOptions),
											IsCompleted = (achievement.IsCompleted ? 1 : 0),
											CurrentProgress = achievement.CurrentProgress,
											MaxProgress = achievement.MaxProgress,
											CompletionTimestamp = achievement.CompletionTimestamp
										});
									}
								}
							}
							repo.SynchronizeCatalog(list.Select((AchievementCategory c) => (string.IsNullOrWhiteSpace(c.Name) ? "AchievementWindow_UnknownCategory".GetLocalized() : c.Name, IconUrl: c.IconUrl)), list2);
							allAchievements = repo.GetAllAchievements();
						}
					}
					Dictionary<int, List<AchievementEntity>> dictionary = (from e in allAchievements
						where e.Id > 0
						group e by e.Id).ToDictionary((IGrouping<int, AchievementEntity> g) => g.Key, (IGrouping<int, AchievementEntity> g) => g.ToList());
					Dictionary<int, (bool, int, int, long)> dictionary2 = new Dictionary<int, (bool, int, int, long)>();
					long num = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
					int num2 = 0;
					foreach (UiafBridgeItem item2 in doc.List)
					{
						if (item2.Id > 0 && dictionary.TryGetValue(item2.Id, out var value))
						{
							bool flag = item2.Status == 2 || item2.Status == 3;
							foreach (AchievementEntity item3 in value)
							{
								bool flag2 = item3.IsCompleted != 0;
								if (item2.Current > item3.CurrentProgress || (flag && !flag2))
								{
									bool flag3 = flag2 || flag;
									int num3 = Math.Max(item3.CurrentProgress, item2.Current);
									if (flag3 && item3.MaxProgress > 0 && num3 < item3.MaxProgress)
									{
										num3 = item3.MaxProgress;
									}
									long num4 = item3.CompletionTimestamp;
									if (flag3)
									{
										if (item2.Timestamp > 0)
										{
											num4 = item2.Timestamp;
										}
										else if (num4 == 0L)
										{
											num4 = num;
										}
									}
									dictionary2[item3.Uid] = (flag3, num3, item3.MaxProgress, num4);
									num2++;
								}
							}
						}
					}
					if (dictionary2.Count > 0)
					{
						repo.UpdateAchievementsBatch(dictionary2);
					}
					AchievementRepository.ClearConnectionPool();
					if (shouldSyncNamedBackup && !string.IsNullOrEmpty(syncBackupPath) && File.Exists(targetDbPath))
					{
						File.Copy(targetDbPath, syncBackupPath, overwrite: true);
					}
					return num2;
				}
				finally
				{
					repo.ChangeDatabase(null);
					AchievementRepository.ClearConnectionPool();
				}
			}), TargetDisplayName: displayName, ErrorMessage: null);
		}
		catch (Exception)
		{
			return (Ok: false, UpdatedCount: 0, TargetDisplayName: displayName, ErrorMessage: "CloudSync_UiafMergeFailed".GetLocalized());
		}
	}
}
