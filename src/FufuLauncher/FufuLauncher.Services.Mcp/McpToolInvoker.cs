using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using FufuLauncher.Contracts.Services;
using FufuLauncher.Data.Entities;
using FufuLauncher.Data.Repositories;
using FufuLauncher.Helpers;
using FufuLauncher.Models;
using FufuLauncher.Models.GameServer;
using FufuLauncher.Services.GameServer;
using FufuLauncher.Views;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;

namespace FufuLauncher.Services.Mcp;

public sealed class McpToolInvoker
{
	private sealed record AchievementEntry(int Id, string Title, string Description, string Category, string Version, string SeriesId, string SeriesMasterTitle, int StageIndex, int StageTotal, int Reward, bool IsCompleted, int CurrentProgress, int MaxProgress, long CompletionTimestamp);

	private sealed record AchievementSnapshot(bool DatabaseExists, bool Available, string? ProfileName, List<string> CategoryNames, List<AchievementEntry> Entries);

	private sealed record AchievementCategoryProgress(string Name, int Total, int Completed, int InProgress, int Primogems, int ObtainedPrimogems)
	{
		public double Percent
		{
			get
			{
				if (Total > 0)
				{
					return Math.Round((double)Completed * 100.0 / (double)Total, 1);
				}
				return 0.0;
			}
		}

		public int Remaining => Total - Completed;
	}

	private sealed record GachaUpItem(int ItemId, string Name, int Rank);

	private sealed record GachaPoolRow(string Key, string PoolType, string Version, string PoolName, DateTime Start, DateTime End, string StartText, string EndText, List<GachaUpItem> UpItems);

	private sealed record GachaLogView(GachaLogItem Log, DateTime Time, long SortId, string Bucket, int Pity);

	private sealed record GachaData(string? Uid, List<GachaLogView> Records, List<GachaPoolRow> Periods);

	private sealed record GachaPeriodSummary(GachaPoolRow Row, List<GachaLogView> Records, List<GachaLogView> FiveStars, int FourStarCount, bool GotUpFiveStar);

	private sealed record PluginSnapshot(string Id, string FolderPath, string Name, string Developer, string Description, string Version, string FileName, string FullPath, bool Enabled, bool Official, string? ConfigPath, long FileSize, DateTime Modified);

	private const string AchievementProfileFileName = "current_profile.txt";

	private const string AchievementDatabaseFileName = "achievements.db";

	private static readonly IReadOnlyDictionary<string, string> PageTags = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
	{
		["home"] = "FufuLauncher.ViewModels.MainViewModel",
		["control_panel"] = "FufuLauncher.ViewModels.ControlPanelViewModel",
		["game_settings"] = "FufuLauncher.ViewModels.GameSettingsViewModel",
		["account"] = "FufuLauncher.ViewModels.AccountViewModel",
		["other"] = "FufuLauncher.ViewModels.OtherViewModel",
		["plugins"] = "FufuLauncher.ViewModels.PluginViewModel",
		["plugin_store"] = "FufuLauncher.ViewModels.PluginStoreViewModel",
		["plugin_settings"] = "FufuLauncher.ViewModels.PluginSettingsViewModel",
		["help"] = "FufuLauncher.ViewModels.HelpViewModel",
		["settings"] = "FufuLauncher.ViewModels.SettingsViewModel"
	};

	private static readonly IReadOnlyDictionary<string, Func<Window?>> ToolWindowFactories = new Dictionary<string, Func<Window>>(StringComparer.OrdinalIgnoreCase)
	{
		["gacha_analysis"] = () => new GachaAnalysisWindow(),
		["data_center"] = () => new DataCenterWindow(),
		["calculator"] = () => new CalculatorWindow(),
		["cycle_challenge"] = () => new CycleChallengeWindow(),
		["achievements"] = () => new AchievementWindow(),
		["inventory"] = () => new InventoryWindow(),
		["player_info"] = () => new PlayerInfoWindow(),
		["daily_note"] = () => new DailyNoteWindow(),
		["bbs"] = () => new BBSWindow(),
		["video_resources"] = () => new VideoResourcesWindow(),
		["community"] = () => new CommunityWindow(),
		["miyoushe"] = delegate
		{
			MiyousheWindow.Show();
			return (Window?)null;
		}
	};

	private readonly IGameLauncherService _gameLauncher;

	private readonly GameSessionService _gameSession;

	private readonly GameServerConfigurationService _serverConfiguration;

	private readonly GameChannelSdkService _channelSdk;

	private readonly PluginStoreService _pluginStore;

	private readonly McpInstallJobService _installJobs;

	private readonly LightweightPluginService _lightweightPlugin;

	private readonly PluginGameVersionGuard _pluginGameVersionGuard;

	private readonly ConstraintService _constraintService;

	private readonly IUpdateService _updateService;

	private readonly MetadataRepository _metadataRepository;

	private readonly AchievementRepository _achievementRepository;

	private readonly ILocalSettingsService _localSettingsService;

	private readonly AccountManager _accountManager;

	private readonly SemaphoreSlim _mutationGate = new SemaphoreSlim(1, 1);

	private const string GachaLastSelectedUidSettingKey = "GachaLastSelectedUid";

	private const int GachaPrimogemsPerPull = 160;

	private static readonly string[] GachaPoolPeriodTypes = new string[4] { "301", "400", "302", "500" };

	private static readonly (string Bucket, string PoolType)[] GachaPoolBuckets = new(string, string)[5]
	{
		("character", "301"),
		("weapon", "302"),
		("chronicled", "500"),
		("novice", "100"),
		("standard", "200")
	};

	private static readonly string[] RecordTimeFormats = new string[15]
	{
		"yyyy-MM-dd HH:mm:ss", "yyyy-M-d HH:mm:ss", "yyyy/MM/dd HH:mm:ss", "yyyy/M/d HH:mm:ss", "yyyy.MM.dd HH:mm:ss", "yyyy.M.d HH:mm:ss", "yyyy-MM-dd HH:mm", "yyyy/MM/dd HH:mm", "yyyy.MM.dd HH:mm", "yyyy-MM-dd",
		"yyyy-M-d", "yyyy/MM/dd", "yyyy/M/d", "yyyy.MM.dd", "yyyy.M.d"
	};

	private static readonly string[] InputDateFormats = new string[8] { "yyyy-MM-dd HH:mm:ss", "yyyy-MM-dd HH:mm", "yyyy-MM-dd", "yyyy/M/d HH:mm:ss", "yyyy/M/d HH:mm", "yyyy/M/d", "yyyy.M.d HH:mm:ss", "yyyy.M.d" };

	private static string PluginsDirectory => Path.Combine(AppContext.BaseDirectory, "Plugins");

	private async Task<McpToolResult> GetAchievementOverviewAsync(CancellationToken cancellationToken)
	{
		AchievementSnapshot achievementSnapshot = await LoadAchievementSnapshotAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		if (!achievementSnapshot.Available)
		{
			return McpToolResult.Success(new
			{
				available = false,
				profile = achievementSnapshot.ProfileName,
				totalAchievements = 0,
				completedAchievements = 0,
				message = DescribeAchievementUnavailable(achievementSnapshot)
			});
		}
		List<AchievementEntry> entries = achievementSnapshot.Entries;
		int num = entries.Count((AchievementEntry entry) => entry.IsCompleted);
		int num2 = entries.Sum((AchievementEntry entry) => entry.Reward);
		int num3 = entries.Where((AchievementEntry entry) => entry.IsCompleted).Sum((AchievementEntry entry) => entry.Reward);
		long num4 = (from entry in entries
			where entry.IsCompleted && entry.CompletionTimestamp > 0
			select entry.CompletionTimestamp).DefaultIfEmpty(0L).Max();
		Version result;
		var versions = (from @group in (from @group in entries.GroupBy<AchievementEntry, string>((AchievementEntry entry) => (!string.IsNullOrWhiteSpace(entry.Version)) ? entry.Version : "unknown", StringComparer.Ordinal)
				orderby (!Version.TryParse(@group.Key, out result)) ? null : result
				select @group).ThenBy<IGrouping<string, AchievementEntry>, string>((IGrouping<string, AchievementEntry> @group) => @group.Key, StringComparer.Ordinal)
			select new
			{
				version = @group.Key,
				total = @group.Count(),
				completed = @group.Count((AchievementEntry entry) => entry.IsCompleted),
				percent = FormatPercent(@group.Count((AchievementEntry entry) => entry.IsCompleted), @group.Count())
			}).ToList();
		return McpToolResult.Success(new
		{
			available = true,
			profile = achievementSnapshot.ProfileName,
			totalAchievements = entries.Count,
			completedAchievements = num,
			remainingAchievements = entries.Count - num,
			completionPercent = FormatPercent(num, entries.Count),
			totalPrimogems = num2,
			obtainedPrimogems = num3,
			remainingPrimogems = num2 - num3,
			categoryCount = achievementSnapshot.CategoryNames.Count,
			lastCompletionTime = ((num4 > 0) ? FormatUnixTime(num4) : null),
			versions = versions,
			dataSource = "launcher local achievement save (achievements.db)"
		});
	}

	private async Task<McpToolResult> GetAchievementCategoriesAsync(JsonElement arguments, CancellationToken cancellationToken)
	{
		string categoryFilter = OptionalString(arguments, "category")?.Trim();
		string order = (OptionalString(arguments, "order")?.Trim() ?? "default").ToLowerInvariant();
		bool flag;
		switch (order)
		{
		case "default":
		case "progress_asc":
		case "progress_desc":
		case "name":
		case "total_desc":
			flag = true;
			break;
		default:
			flag = false;
			break;
		}
		if (!flag)
		{
			throw new McpToolException("Unknown order \"" + order + "\". Use default, progress_asc, progress_desc, name or total_desc.");
		}
		AchievementSnapshot achievementSnapshot = await LoadAchievementSnapshotAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		if (!achievementSnapshot.Available)
		{
			return McpToolResult.Success(new
			{
				available = false,
				profile = achievementSnapshot.ProfileName,
				totalCategories = 0,
				categories = Array.Empty<object>(),
				message = DescribeAchievementUnavailable(achievementSnapshot)
			});
		}
		List<AchievementCategoryProgress> list = BuildCategoryProgress(achievementSnapshot);
		List<string> list2 = list.Select((AchievementCategoryProgress item) => item.Name).ToList();
		List<AchievementCategoryProgress> source = (string.IsNullOrWhiteSpace(categoryFilter) ? list : list.Where((AchievementCategoryProgress item) => ContainsText(item.Name, categoryFilter)).ToList());
		List<object> list3 = (order switch
		{
			"progress_asc" => source.OrderBy((AchievementCategoryProgress item) => item.Percent).ThenBy<AchievementCategoryProgress, string>((AchievementCategoryProgress item) => item.Name, StringComparer.Ordinal), 
			"progress_desc" => source.OrderByDescending((AchievementCategoryProgress item) => item.Percent).ThenBy<AchievementCategoryProgress, string>((AchievementCategoryProgress item) => item.Name, StringComparer.Ordinal), 
			"name" => source.OrderBy<AchievementCategoryProgress, string>((AchievementCategoryProgress item) => item.Name, StringComparer.Ordinal), 
			"total_desc" => source.OrderByDescending((AchievementCategoryProgress item) => item.Total).ThenBy<AchievementCategoryProgress, string>((AchievementCategoryProgress item) => item.Name, StringComparer.Ordinal), 
			_ => source.AsEnumerable(), 
		}).Select((Func<AchievementCategoryProgress, object>)((AchievementCategoryProgress item) => new
		{
			name = item.Name,
			total = item.Total,
			completed = item.Completed,
			remaining = item.Remaining,
			percent = FormatPercent(item.Completed, item.Total),
			inProgress = item.InProgress,
			primogems = item.Primogems,
			obtainedPrimogems = item.ObtainedPrimogems
		})).ToList();
		return McpToolResult.Success(new
		{
			available = true,
			profile = achievementSnapshot.ProfileName,
			totalCategories = list.Count,
			matchedCategories = list3.Count,
			order = order,
			categories = list3,
			message = ((list3.Count == 0) ? "No category matches the filter. availableCategories lists every category name." : null),
			availableCategories = ((list3.Count == 0) ? list2 : null)
		});
	}

	private async Task<McpToolResult> SearchAchievementsAsync(JsonElement arguments, CancellationToken cancellationToken)
	{
		string text = OptionalString(arguments, "id")?.Trim();
		int? id = null;
		if (!string.IsNullOrWhiteSpace(text))
		{
			if (!int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
			{
				throw new McpToolException("Invalid achievement id \"" + text + "\".");
			}
			id = result;
		}
		string query = OptionalString(arguments, "query")?.Trim();
		string categoryFilter = OptionalString(arguments, "category")?.Trim();
		string versionFilter = OptionalString(arguments, "version")?.Trim();
		string status = (OptionalString(arguments, "status")?.Trim() ?? "all").ToLowerInvariant();
		bool flag;
		switch (status)
		{
		case "all":
		case "completed":
		case "incomplete":
			flag = true;
			break;
		default:
			flag = false;
			break;
		}
		if (!flag)
		{
			throw new McpToolException("Unknown status \"" + status + "\". Use all, completed or incomplete.");
		}
		int page = OptionalInt(arguments, "page", 1, 1, 100000);
		int pageSize = OptionalInt(arguments, "pageSize", 20, 1, 100);
		AchievementSnapshot achievementSnapshot = await LoadAchievementSnapshotAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		if (!achievementSnapshot.Available)
		{
			return McpToolResult.Success(new
			{
				available = false,
				profile = achievementSnapshot.ProfileName,
				totalMatched = 0,
				achievements = Array.Empty<object>(),
				message = DescribeAchievementUnavailable(achievementSnapshot)
			});
		}
		Dictionary<string, int> categoryOrder = new Dictionary<string, int>(StringComparer.Ordinal);
		foreach (string categoryName in achievementSnapshot.CategoryNames)
		{
			if (!categoryOrder.ContainsKey(categoryName))
			{
				categoryOrder[categoryName] = categoryOrder.Count;
			}
		}
		int value;
		List<AchievementEntry> list = (from entry in (from entry in achievementSnapshot.Entries
				where !id.HasValue || entry.Id == id
				where string.IsNullOrWhiteSpace(query) || ContainsText(entry.Title, query) || ContainsText(entry.Description, query)
				where string.IsNullOrWhiteSpace(categoryFilter) || ContainsText(entry.Category, categoryFilter)
				where string.IsNullOrWhiteSpace(versionFilter) || ContainsText(entry.Version, versionFilter)
				select entry).Where(delegate(AchievementEntry entry)
			{
				string text2 = status;
				if (text2 == "completed")
				{
					return entry.IsCompleted;
				}
				return !(text2 == "incomplete") || !entry.IsCompleted;
			})
			orderby (!categoryOrder.TryGetValue(entry.Category, out value)) ? int.MaxValue : value
			select entry).ThenBy<AchievementEntry, string>((AchievementEntry entry) => (!string.IsNullOrWhiteSpace(entry.SeriesId)) ? entry.SeriesId : entry.Title, StringComparer.Ordinal).ThenBy((AchievementEntry entry) => entry.StageIndex).ThenBy((AchievementEntry entry) => entry.Id)
			.ToList();
		Dictionary<string, (int Total, int Completed)> seriesProgress = achievementSnapshot.Entries.Where((AchievementEntry entry) => !string.IsNullOrWhiteSpace(entry.SeriesId)).GroupBy<AchievementEntry, string>((AchievementEntry entry) => entry.SeriesId, StringComparer.Ordinal).ToDictionary<IGrouping<string, AchievementEntry>, string, (int, int)>((IGrouping<string, AchievementEntry> group) => group.Key, (IGrouping<string, AchievementEntry> group) => (Total: group.Count(), Completed: group.Count((AchievementEntry entry) => entry.IsCompleted)), StringComparer.Ordinal);
		List<object> achievements = (from entry in list.Skip((page - 1) * pageSize).Take(pageSize)
			select DescribeAchievement(entry, seriesProgress)).ToList();
		return McpToolResult.Success(new
		{
			available = true,
			profile = achievementSnapshot.ProfileName,
			totalMatched = list.Count,
			page = page,
			pageSize = pageSize,
			pageCount = PageCount(list.Count, pageSize),
			hasMore = (page * pageSize < list.Count),
			achievements = achievements,
			message = ((list.Count == 0) ? "No achievement matches the given filters. Use get_achievement_categories to list the category names." : null)
		});
	}

	private static object DescribeAchievement(AchievementEntry entry, IReadOnlyDictionary<string, (int Total, int Completed)> seriesProgress)
	{
		bool flag = !string.IsNullOrWhiteSpace(entry.SeriesId);
		(int, int) tuple = (flag ? seriesProgress[entry.SeriesId] : (0, 0));
		double progressPercent = ((entry.MaxProgress > 1) ? Math.Round((double)entry.CurrentProgress * 100.0 / (double)entry.MaxProgress, 1) : (entry.IsCompleted ? 100.0 : 0.0));
		return new
		{
			id = entry.Id,
			title = entry.Title,
			description = entry.Description,
			category = entry.Category,
			version = NullIfEmpty(entry.Version),
			seriesId = (flag ? entry.SeriesId : null),
			seriesMasterTitle = NullIfEmpty(entry.SeriesMasterTitle),
			stageIndex = (flag ? new int?(entry.StageIndex) : ((int?)null)),
			stageTotal = (flag ? new int?(entry.StageTotal) : ((int?)null)),
			seriesCompleted = (flag ? new int?(tuple.Item2) : ((int?)null)),
			seriesTotal = (flag ? new int?(tuple.Item1) : ((int?)null)),
			reward = entry.Reward,
			isCompleted = entry.IsCompleted,
			currentProgress = entry.CurrentProgress,
			maxProgress = entry.MaxProgress,
			progressPercent = progressPercent,
			completedAt = ((entry.CompletionTimestamp > 0) ? FormatUnixTime(entry.CompletionTimestamp) : null)
		};
	}

	private static List<AchievementCategoryProgress> BuildCategoryProgress(AchievementSnapshot snapshot)
	{
		Dictionary<string, List<AchievementEntry>> grouped = snapshot.Entries.GroupBy<AchievementEntry, string>((AchievementEntry entry) => entry.Category, StringComparer.Ordinal).ToDictionary<IGrouping<string, AchievementEntry>, string, List<AchievementEntry>>((IGrouping<string, AchievementEntry> group) => group.Key, (IGrouping<string, AchievementEntry> group) => group.ToList(), StringComparer.Ordinal);
		List<string> list = new List<string>();
		foreach (string categoryName in snapshot.CategoryNames)
		{
			if (grouped.ContainsKey(categoryName) && !list.Contains<string>(categoryName, StringComparer.Ordinal))
			{
				list.Add(categoryName);
			}
		}
		foreach (KeyValuePair<string, List<AchievementEntry>> item in grouped)
		{
			if (!list.Contains<string>(item.Key, StringComparer.Ordinal))
			{
				list.Add(item.Key);
			}
		}
		return list.Select(delegate(string name)
		{
			List<AchievementEntry> list2 = grouped[name];
			return new AchievementCategoryProgress(name, list2.Count, list2.Count((AchievementEntry entry) => entry.IsCompleted), list2.Count((AchievementEntry entry) => !entry.IsCompleted && entry.MaxProgress > 1 && entry.CurrentProgress > 0), list2.Sum((AchievementEntry entry) => entry.Reward), list2.Where((AchievementEntry entry) => entry.IsCompleted).Sum((AchievementEntry entry) => entry.Reward));
		}).ToList();
	}

	private Task<AchievementSnapshot> LoadAchievementSnapshotAsync(CancellationToken cancellationToken)
	{
		return Task.Run(delegate
		{
			string profileName = ReadAchievementProfileName();
			if (!AchievementDatabaseExists())
			{
				return new AchievementSnapshot(DatabaseExists: false, Available: false, profileName, new List<string>(), new List<AchievementEntry>());
			}
			List<AchievementCategoryEntity> allCategories = _achievementRepository.GetAllCategories();
			List<AchievementEntity> allAchievements = _achievementRepository.GetAllAchievements();
			List<AchievementEntry> list = new List<AchievementEntry>(allAchievements.Count);
			foreach (AchievementEntity item in allAchievements)
			{
				cancellationToken.ThrowIfCancellationRequested();
				list.Add(ToAchievementEntry(item));
			}
			return new AchievementSnapshot(DatabaseExists: true, list.Count > 0, profileName, allCategories.Select((AchievementCategoryEntity category) => category.Name).ToList(), list);
		}, cancellationToken);
	}

	private static bool AchievementDatabaseExists()
	{
		return File.Exists(Path.Combine(AppPaths.DataDir, "achievements.db"));
	}

	private static string DescribeAchievementUnavailable(AchievementSnapshot snapshot)
	{
		if (!snapshot.DatabaseExists)
		{
			return "No achievement save is imported yet. Open the launcher achievements window and import or update the achievement data first.";
		}
		return "The achievement save exists but returned no records, or it is busy right now. Open the launcher achievements window once and retry.";
	}

	private static AchievementEntry ToAchievementEntry(AchievementEntity entity)
	{
		string text = entity.Title ?? string.Empty;
		string text2 = string.Empty;
		string text3 = string.Empty;
		string text4 = string.Empty;
		string text5 = string.Empty;
		int num = 1;
		int num2 = 1;
		int num3 = 0;
		int num4 = entity.CurrentProgress;
		int num5 = entity.MaxProgress;
		if (!string.IsNullOrWhiteSpace(entity.RawJson))
		{
			try
			{
				using JsonDocument jsonDocument = JsonDocument.Parse(entity.RawJson);
				JsonElement rootElement = jsonDocument.RootElement;
				if (rootElement.ValueKind == JsonValueKind.Object)
				{
					text = ReadJsonString(rootElement, "title") ?? text;
					text2 = ReadJsonString(rootElement, "description") ?? text2;
					text3 = ReadJsonString(rootElement, "version") ?? text3;
					text4 = ReadJsonString(rootElement, "series_id") ?? text4;
					text5 = ReadJsonString(rootElement, "series_master_title") ?? text5;
					num = Math.Max(1, ReadJsonInt(rootElement, "stage_index", num));
					num2 = Math.Max(1, ReadJsonInt(rootElement, "stage_total", num2));
					num3 = ReadJsonInt(rootElement, "reward", num3);
					if (num5 <= 0)
					{
						num5 = ReadJsonInt(rootElement, "total", num5);
					}
					if (num4 <= 0)
					{
						num4 = ReadJsonInt(rootElement, "current", num4);
					}
				}
			}
			catch (JsonException)
			{
			}
		}
		return new AchievementEntry(entity.Id, text, text2, entity.CategoryName ?? string.Empty, text3, text4, text5, num, num2, num3, entity.IsCompleted == 1, num4, num5, entity.CompletionTimestamp);
	}

	private static string? ReadJsonString(JsonElement root, string name)
	{
		if (!root.TryGetProperty(name, out var value))
		{
			return null;
		}
		return value.ValueKind switch
		{
			JsonValueKind.String => value.GetString(), 
			JsonValueKind.Number => value.GetRawText(), 
			_ => null, 
		};
	}

	private static int ReadJsonInt(JsonElement root, string name, int fallback)
	{
		if (!root.TryGetProperty(name, out var value))
		{
			return fallback;
		}
		if (value.ValueKind == JsonValueKind.Number && value.TryGetInt32(out var value2))
		{
			return value2;
		}
		if (value.ValueKind == JsonValueKind.String && int.TryParse(value.GetString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
		{
			return result;
		}
		return fallback;
	}

	private static string? ReadAchievementProfileName()
	{
		try
		{
			string path = Path.Combine(AppPaths.DataDir, "current_profile.txt");
			if (!File.Exists(path))
			{
				return null;
			}
			string text = File.ReadAllText(path).Trim();
			return string.IsNullOrWhiteSpace(text) ? null : text;
		}
		catch (Exception)
		{
			return null;
		}
	}

	private static string FormatUnixTime(long timestamp)
	{
		return DateTimeOffset.FromUnixTimeSeconds(timestamp).ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
	}

	private async Task<McpToolResult> OpenPageAsync(JsonElement arguments, CancellationToken cancellationToken)
	{
		cancellationToken.ThrowIfCancellationRequested();
		string page = RequiredString(arguments, "page").ToLowerInvariant();
		if (!PageTags.TryGetValue(page, out string tag))
		{
			string text = string.Join(", ", PageTags.Keys);
			throw new McpToolException("Unknown page: " + page + ". Available pages: " + text);
		}
		await McpUi.InvokeAsync(async delegate
		{
			if (!(App.MainWindow is MainWindow mainWindow))
			{
				throw new McpToolException("Launcher main window is not ready yet.");
			}
			if (!mainWindow.CanNavigateToPage(tag))
			{
				throw new McpToolException("Page \"" + page + "\" is hidden in the launcher navigation.");
			}
			try
			{
				mainWindow.Activate();
			}
			catch (COMException)
			{
			}
			mainWindow.NavigateToPage(tag);
			await Task.Delay(400);
			return true;
		}, 15000);
		return McpToolResult.Success(new
		{
			page = page,
			viewModel = tag,
			navigated = true
		});
	}

	private async Task<McpToolResult> OpenToolWindowAsync(JsonElement arguments, CancellationToken cancellationToken)
	{
		cancellationToken.ThrowIfCancellationRequested();
		string tool = RequiredString(arguments, "tool").ToLowerInvariant();
		if (!ToolWindowFactories.TryGetValue(tool, out Func<Window?> factory))
		{
			string text = string.Join(", ", ToolWindowFactories.Keys);
			throw new McpToolException("Unknown tool window: " + tool + ". Available tools: " + text);
		}
		string title;
		try
		{
			title = await McpUi.InvokeAsync(async delegate
			{
				Window window = factory();
				if (window == null)
				{
					await Task.Delay(300);
					return "Miyoushe";
				}
				window.Activate();
				await Task.Delay(200);
				return string.IsNullOrWhiteSpace(window.Title) ? tool : window.Title;
			});
		}
		catch (McpToolException)
		{
			throw;
		}
		catch (Exception ex2)
		{
			throw new McpToolException("Failed to open tool window \"" + tool + "\": " + ex2.Message);
		}
		return McpToolResult.Success(new
		{
			tool = tool,
			title = title,
			opened = true
		});
	}

	private async Task<McpToolResult> SetWindowStateAsync(JsonElement arguments, CancellationToken cancellationToken)
	{
		cancellationToken.ThrowIfCancellationRequested();
		string state = RequiredString(arguments, "state").ToLowerInvariant();
		bool flag;
		switch (state)
		{
		case "maximize":
		case "minimize":
		case "restore":
			flag = true;
			break;
		default:
			flag = false;
			break;
		}
		if (!flag)
		{
			throw new McpToolException("state must be maximize, minimize or restore.");
		}
		string presenterState = await McpUi.InvokeAsync(async delegate
		{
			AppWindowPresenter presenter = (App.MainWindow ?? throw new McpToolException("Launcher main window is not ready yet.")).AppWindow.Presenter;
			if (!(presenter is OverlappedPresenter presenter2))
			{
				throw new McpToolException("The current window does not support maximize or minimize.");
			}
			string text = state;
			if (!(text == "maximize"))
			{
				if (text == "minimize")
				{
					if (!presenter2.IsMinimizable)
					{
						throw new McpToolException("The launcher window cannot be minimized right now.");
					}
					presenter2.Minimize();
				}
				else
				{
					presenter2.Restore();
				}
			}
			else
			{
				if (!presenter2.IsMaximizable)
				{
					throw new McpToolException("The launcher window cannot be maximized right now.");
				}
				presenter2.Maximize();
			}
			await Task.Delay(150);
			return presenter2.State.ToString();
		}, 10000);
		return McpToolResult.Success(new { state, presenterState });
	}

	private static Task<McpToolResult> ReadCrashLogAsync(JsonElement arguments, CancellationToken cancellationToken)
	{
		cancellationToken.ThrowIfCancellationRequested();
		int maxLines = OptionalInt(arguments, "maxLines", 120, 1, 500);
		string text = Path.Combine(AppPaths.RootDir, "CrashLog.txt");
		if (!File.Exists(text))
		{
			return Task.FromResult(McpToolResult.Success(new
			{
				exists = false,
				path = text,
				lines = Array.Empty<string>(),
				truncated = false,
				message = "No crash log has been created yet."
			}));
		}
		try
		{
			FileInfo fileInfo = new FileInfo(text);
			var (lines, truncated) = ReadTailLines(text, maxLines, 524288);
			return Task.FromResult(McpToolResult.Success(new
			{
				exists = true,
				path = text,
				sizeBytes = fileInfo.Length,
				lastModified = fileInfo.LastWriteTime.ToString("yyyy-MM-dd HH:mm:ss"),
				truncated = truncated,
				lines = lines
			}));
		}
		catch (Exception ex)
		{
			throw new McpToolException("Failed to read the crash log: " + ex.Message);
		}
	}

	private async Task<McpToolResult> CheckUpdateAsync(JsonElement arguments, CancellationToken cancellationToken)
	{
		UpdateProbeResult updateProbeResult = await _updateService.ProbeUpdateAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		return McpToolResult.Success(new
		{
			succeeded = updateProbeResult.Succeeded,
			currentVersion = updateProbeResult.CurrentVersion,
			serverVersion = updateProbeResult.ServerVersion,
			previewVersion = updateProbeResult.PreviewVersion,
			hasUpdate = updateProbeResult.HasUpdate,
			hasPreviewUpdate = updateProbeResult.HasPreviewUpdate,
			isDevBuild = updateProbeResult.IsDevBuild,
			isPreviewBuild = updateProbeResult.IsPreviewBuild,
			updateInfoUrl = updateProbeResult.UpdateInfoUrl,
			previewUpdateInfoUrl = updateProbeResult.PreviewUpdateInfoUrl,
			updateStarted = false,
			message = updateProbeResult.Message
		});
	}

	private static (List<string> Lines, bool Truncated) ReadTailLines(string path, int maxLines, int maxBytes)
	{
		using FileStream fileStream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
		long length = fileStream.Length;
		long num = Math.Max(0L, length - maxBytes);
		fileStream.Seek(num, SeekOrigin.Begin);
		byte[] array = new byte[length - num];
		int i;
		int num2;
		for (i = 0; i < array.Length; i += num2)
		{
			num2 = fileStream.Read(array, i, array.Length - i);
			if (num2 <= 0)
			{
				break;
			}
		}
		string text = Encoding.UTF8.GetString(array, 0, i);
		bool item = num > 0;
		if (num > 0)
		{
			int num3 = text.IndexOf('\n');
			if (num3 >= 0 && num3 + 1 < text.Length)
			{
				text = text.Substring(num3 + 1);
			}
		}
		List<string> list = (from line in text.Replace("\r\n", "\n").Split('\n')
			where line.Length > 0
			select line).ToList();
		if (list.Count > maxLines)
		{
			List<string> list2 = list;
			int count = list2.Count;
			int num4 = count - maxLines;
			list = list2.Slice(num4, count - num4);
			item = true;
		}
		return (Lines: list, Truncated: item);
	}

	public McpToolInvoker(IGameLauncherService gameLauncher, GameSessionService gameSession, GameServerConfigurationService serverConfiguration, GameChannelSdkService channelSdk, PluginStoreService pluginStore, McpInstallJobService installJobs, LightweightPluginService lightweightPlugin, PluginGameVersionGuard pluginGameVersionGuard, ConstraintService constraintService, IUpdateService updateService, MetadataRepository metadataRepository, AchievementRepository achievementRepository, ILocalSettingsService localSettingsService, AccountManager accountManager)
	{
		_gameLauncher = gameLauncher;
		_gameSession = gameSession;
		_serverConfiguration = serverConfiguration;
		_channelSdk = channelSdk;
		_pluginStore = pluginStore;
		_installJobs = installJobs;
		_lightweightPlugin = lightweightPlugin;
		_pluginGameVersionGuard = pluginGameVersionGuard;
		_constraintService = constraintService;
		_updateService = updateService;
		_metadataRepository = metadataRepository;
		_achievementRepository = achievementRepository;
		_localSettingsService = localSettingsService;
		_accountManager = accountManager;
	}

	public Task<McpToolResult> InvokeAsync(string toolId, JsonElement arguments, CancellationToken cancellationToken)
	{
		return toolId switch
		{
			"list_plugins" => ListPluginsAsync(cancellationToken), 
			"set_plugin_enabled" => SetPluginEnabledAsync(arguments, cancellationToken), 
			"get_plugin_config" => GetPluginConfigAsync(arguments, cancellationToken), 
			"set_plugin_config" => SetPluginConfigAsync(arguments, cancellationToken), 
			"search_plugin_store" => SearchPluginStoreAsync(arguments, cancellationToken), 
			"install_plugin" => InstallPluginAsync(arguments, cancellationToken), 
			"get_install_status" => GetInstallStatusAsync(arguments, cancellationToken), 
			"cancel_install" => CancelInstallAsync(arguments, cancellationToken), 
			"get_game_status" => GetGameStatusAsync(cancellationToken), 
			"start_game" => StartGameAsync(cancellationToken), 
			"stop_game" => StopGameAsync(cancellationToken), 
			"list_servers" => ListServersAsync(cancellationToken), 
			"switch_server" => SwitchServerAsync(arguments, cancellationToken), 
			"open_page" => OpenPageAsync(arguments, cancellationToken), 
			"open_tool_window" => OpenToolWindowAsync(arguments, cancellationToken), 
			"set_window_state" => SetWindowStateAsync(arguments, cancellationToken), 
			"get_gacha_records" => GetGachaRecordsAsync(arguments, cancellationToken), 
			"get_gacha_overview" => GetGachaOverviewAsync(arguments, cancellationToken), 
			"search_gacha_pools" => SearchGachaPoolsAsync(arguments, cancellationToken), 
			"get_gacha_pool_records" => GetGachaPoolRecordsAsync(arguments, cancellationToken), 
			"get_achievement_overview" => GetAchievementOverviewAsync(cancellationToken), 
			"get_achievement_categories" => GetAchievementCategoriesAsync(arguments, cancellationToken), 
			"search_achievements" => SearchAchievementsAsync(arguments, cancellationToken), 
			"read_crash_log" => ReadCrashLogAsync(arguments, cancellationToken), 
			"check_update" => CheckUpdateAsync(arguments, cancellationToken), 
			_ => throw new McpToolException("Unknown tool: " + toolId), 
		};
	}

	private static JsonElement? GetProperty(JsonElement arguments, string name)
	{
		JsonElement value = default(JsonElement);
		bool flag = arguments.ValueKind != JsonValueKind.Object || !arguments.TryGetProperty(name, out value);
		if (!flag)
		{
			JsonValueKind valueKind = value.ValueKind;
			bool flag2 = ((valueKind == JsonValueKind.Undefined || valueKind == JsonValueKind.Null) ? true : false);
			flag = flag2;
		}
		if (flag)
		{
			return null;
		}
		return value;
	}

	private static string? OptionalString(JsonElement arguments, string name)
	{
		JsonElement? property = GetProperty(arguments, name);
		if (!property.HasValue)
		{
			return null;
		}
		return property.Value.ValueKind switch
		{
			JsonValueKind.String => property.Value.GetString(), 
			JsonValueKind.Number => property.Value.GetRawText(), 
			JsonValueKind.True => "true", 
			JsonValueKind.False => "false", 
			_ => null, 
		};
	}

	private static string RequiredString(JsonElement arguments, string name)
	{
		string? text = OptionalString(arguments, name);
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new McpToolException("缺少必填参数：" + name);
		}
		return text.Trim();
	}

	private static bool OptionalBool(JsonElement arguments, string name, bool fallback)
	{
		JsonElement? property = GetProperty(arguments, name);
		if (!property.HasValue)
		{
			return fallback;
		}
		bool result;
		double value;
		return property.Value.ValueKind switch
		{
			JsonValueKind.True => true, 
			JsonValueKind.False => false, 
			JsonValueKind.String => bool.TryParse(property.Value.GetString(), out result) ? result : fallback, 
			JsonValueKind.Number => property.Value.TryGetDouble(out value) && Math.Abs(value) > 0.0001, 
			_ => fallback, 
		};
	}

	private static bool RequiredBool(JsonElement arguments, string name)
	{
		if (!GetProperty(arguments, name).HasValue)
		{
			throw new McpToolException("缺少必填参数：" + name);
		}
		return OptionalBool(arguments, name, fallback: false);
	}

	private static int OptionalInt(JsonElement arguments, string name, int fallback, int minimum, int maximum)
	{
		JsonElement? property = GetProperty(arguments, name);
		if (!property.HasValue)
		{
			return fallback;
		}
		int value = fallback;
		int result;
		if (property.Value.ValueKind == JsonValueKind.Number && property.Value.TryGetInt32(out var value2))
		{
			value = value2;
		}
		else if (property.Value.ValueKind == JsonValueKind.String && int.TryParse(property.Value.GetString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out result))
		{
			value = result;
		}
		return Math.Clamp(value, minimum, maximum);
	}

	private static string? GetScalarValue(JsonElement arguments, string name)
	{
		JsonElement? property = GetProperty(arguments, name);
		if (!property.HasValue)
		{
			return null;
		}
		return property.Value.ValueKind switch
		{
			JsonValueKind.String => property.Value.GetString(), 
			JsonValueKind.Number => property.Value.GetRawText(), 
			JsonValueKind.True => "true", 
			JsonValueKind.False => "false", 
			_ => null, 
		};
	}

	private async Task<McpToolResult> GetGachaRecordsAsync(JsonElement arguments, CancellationToken cancellationToken)
	{
		string uid = await ResolveGachaUidAsync(arguments, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		HashSet<string> poolTypes = ResolveGachaPoolTypes(OptionalString(arguments, "pool"));
		int? rank = OptionalRank(arguments);
		string itemKeyword = OptionalString(arguments, "item")?.Trim();
		DateTime? from = ParseUserDateTime(OptionalString(arguments, "from"), endOfDay: false);
		DateTime? to = ParseUserDateTime(OptionalString(arguments, "to"), endOfDay: true);
		if (from.HasValue && to.HasValue && from > to)
		{
			throw new McpToolException("\"from\" must not be later than \"to\".");
		}
		bool descending = !string.Equals(OptionalString(arguments, "order"), "asc", StringComparison.OrdinalIgnoreCase);
		int page = OptionalInt(arguments, "page", 1, 1, 100000);
		int pageSize = OptionalInt(arguments, "pageSize", 20, 1, 100);
		GachaData gachaData = await LoadGachaDataAsync(uid, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		List<GachaLogView> list = (from view in gachaData.Records
			where poolTypes == null || poolTypes.Contains(view.Log.GachaType)
			where !rank.HasValue || ParseRank(view.Log.RankType) == rank
			where string.IsNullOrWhiteSpace(itemKeyword) || ContainsText(view.Log.Name, itemKeyword) || ContainsText(view.Log.ItemId, itemKeyword)
			select view).Where(delegate(GachaLogView view)
		{
			if (from.HasValue)
			{
				DateTime time = view.Time;
				DateTime? dateTime = from;
				return time >= dateTime;
			}
			return true;
		}).Where(delegate(GachaLogView view)
		{
			if (to.HasValue)
			{
				DateTime time = view.Time;
				DateTime? dateTime = to;
				return time <= dateTime;
			}
			return true;
		}).ToList();
		int total;
		List<object> records = SelectGachaPage(descending ? (from view in list
			orderby view.Time descending, view.SortId descending
			select view) : (from view in list
			orderby view.Time, view.SortId
			select view), page, pageSize, out total);
		var byPool = (from @group in list.GroupBy<GachaLogView, string>((GachaLogView view) => view.Bucket, StringComparer.Ordinal)
			select new
			{
				Bucket = @group.Key,
				Count = @group.Count()
			} into @group
			orderby GachaBucketOrder(@group.Bucket)
			select new
			{
				pool = @group.Bucket,
				poolName = DescribeBucketName(@group.Bucket),
				count = @group.Count
			}).ToList();
		if (list.Count == 0)
		{
			return McpToolResult.Success(new
			{
				uid = uid,
				hasRecords = false,
				totalMatched = 0,
				storedRecords = gachaData.Records.Count,
				page = page,
				pageSize = pageSize,
				pageCount = 0,
				hasMore = false,
				message = ((gachaData.Records.Count == 0) ? "No wish records are stored for this player yet. Refresh the gacha analysis window first." : "No wish record matches the given filters."),
				records = Array.Empty<object>()
			});
		}
		int num = list.Count((GachaLogView view) => view.Log.RankType == "5");
		int num2 = list.Count((GachaLogView view) => view.Log.RankType == "4");
		List<DateTime> list2 = (from view in list
			where view.Time != DateTime.MinValue
			select view.Time).ToList();
		return McpToolResult.Success(new
		{
			uid = uid,
			hasRecords = true,
			totalMatched = total,
			storedRecords = gachaData.Records.Count,
			page = page,
			pageSize = pageSize,
			pageCount = PageCount(total, pageSize),
			hasMore = (page * pageSize < total),
			summary = new
			{
				total = list.Count,
				fiveStar = num,
				fourStar = num2,
				threeStar = list.Count - num - num2,
				fiveStarRate = FormatPercent(num, list.Count),
				earliest = ((list2.Count == 0) ? null : FormatRecordTime(list2.Min())),
				latest = ((list2.Count == 0) ? null : FormatRecordTime(list2.Max())),
				byPool = byPool
			},
			records = records
		});
	}

	private async Task<McpToolResult> GetGachaOverviewAsync(JsonElement arguments, CancellationToken cancellationToken)
	{
		string uid = await ResolveGachaUidAsync(arguments, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		int recentCount = OptionalInt(arguments, "recentFiveStars", 10, 0, 50);
		GachaData gachaData = await LoadGachaDataAsync(uid, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		if (gachaData.Records.Count == 0)
		{
			return McpToolResult.Success(new
			{
				uid = uid,
				hasRecords = false,
				totalPulls = 0,
				message = "No wish records are stored for this player yet. Refresh the gacha analysis window first."
			});
		}
		List<GachaLogView> records = gachaData.Records;
		List<GachaLogView> list = records.Where((GachaLogView view) => view.Log.RankType == "5").ToList();
		int num = records.Count((GachaLogView view) => view.Log.RankType == "4");
		List<DateTime> list2 = (from view in records
			where view.Time != DateTime.MinValue
			select view.Time).ToList();
		double averageFiveStarPity = ((list.Count == 0) ? 0.0 : Math.Round(list.Average((GachaLogView view) => view.Pity), 1));
		GachaLogView gachaLogView = (from view in list
			orderby view.Pity, view.Time
			select view).FirstOrDefault();
		GachaLogView gachaLogView2 = (from view in list
			orderby view.Pity descending, view.Time
			select view).FirstOrDefault();
		List<object> list3 = new List<object>();
		(string, string)[] gachaPoolBuckets = GachaPoolBuckets;
		for (int num2 = 0; num2 < gachaPoolBuckets.Length; num2++)
		{
			(string Bucket, string PoolType) bucket = gachaPoolBuckets[num2];
			List<GachaLogView> list4 = records.Where((GachaLogView view) => view.Bucket == bucket.Bucket).ToList();
			List<GachaLogView> list5 = list4.Where((GachaLogView view) => view.Log.RankType == "5").ToList();
			GachaLogView gachaLogView3 = list4.LastOrDefault();
			int currentPity = ((!(gachaLogView3 == null)) ? ((!(gachaLogView3.Log.RankType == "5")) ? gachaLogView3.Pity : 0) : 0);
			list3.Add(new
			{
				pool = bucket.Bucket,
				poolName = DescribeBucketName(bucket.Bucket),
				pulls = list4.Count,
				fiveStar = list5.Count,
				fourStar = list4.Count((GachaLogView view) => view.Log.RankType == "4"),
				fiveStarRate = FormatPercent(list5.Count, list4.Count),
				averageFiveStarPity = ((list5.Count == 0) ? 0.0 : Math.Round(list5.Average((GachaLogView view) => view.Pity), 1)),
				currentPity = currentPity
			});
		}
		var monthly = (from @group in records.Where((GachaLogView view) => view.Time != DateTime.MinValue).GroupBy<GachaLogView, string>((GachaLogView view) => view.Time.ToString("yyyy-MM", CultureInfo.InvariantCulture), StringComparer.Ordinal).OrderBy<IGrouping<string, GachaLogView>, string>((IGrouping<string, GachaLogView> @group) => @group.Key, StringComparer.Ordinal)
			select new
			{
				month = @group.Key,
				pulls = @group.Count(),
				fiveStar = @group.Count((GachaLogView view) => view.Log.RankType == "5")
			}).ToList();
		var recentFiveStars = (from view in (from view in list
				orderby view.Time descending, view.SortId descending
				select view).Take(recentCount)
			select new
			{
				name = view.Log.Name,
				itemId = NullIfEmpty(view.Log.ItemId),
				pool = view.Bucket,
				poolName = DescribeBucketName(view.Bucket),
				pity = view.Pity,
				time = FormatRecordTime(view.Time)
			}).ToList();
		return McpToolResult.Success(new
		{
			uid = uid,
			hasRecords = true,
			totalPulls = records.Count,
			primogemsSpent = records.Count * 160,
			fiveStarCount = list.Count,
			fourStarCount = num,
			threeStarCount = records.Count - list.Count - num,
			fiveStarRate = FormatPercent(list.Count, records.Count),
			fourStarRate = FormatPercent(num, records.Count),
			firstPullTime = ((list2.Count == 0) ? null : FormatRecordTime(list2.Min())),
			lastPullTime = ((list2.Count == 0) ? null : FormatRecordTime(list2.Max())),
			averageFiveStarPity = averageFiveStarPity,
			bestFiveStarPity = ((gachaLogView == null) ? null : new
			{
				name = gachaLogView.Log.Name,
				poolName = DescribeBucketName(gachaLogView.Bucket),
				pity = gachaLogView.Pity,
				time = FormatRecordTime(gachaLogView.Time)
			}),
			worstFiveStarPity = ((gachaLogView2 == null) ? null : new
			{
				name = gachaLogView2.Log.Name,
				poolName = DescribeBucketName(gachaLogView2.Bucket),
				pity = gachaLogView2.Pity,
				time = FormatRecordTime(gachaLogView2.Time)
			}),
			pools = list3,
			monthly = monthly,
			recentFiveStars = recentFiveStars,
			dataSource = "launcher local wish history (updated when the gacha analysis window refreshes)"
		});
	}

	private async Task<McpToolResult> SearchGachaPoolsAsync(JsonElement arguments, CancellationToken cancellationToken)
	{
		string uid = await TryResolveGachaUidAsync(arguments, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		HashSet<string> poolTypes = ResolveGachaPoolTypes(OptionalString(arguments, "pool"));
		string query = OptionalString(arguments, "query")?.Trim();
		DateTime? from = ParseUserDateTime(OptionalString(arguments, "from"), endOfDay: false);
		DateTime? to = ParseUserDateTime(OptionalString(arguments, "to"), endOfDay: true);
		if (from.HasValue && to.HasValue && from > to)
		{
			throw new McpToolException("\"from\" must not be later than \"to\".");
		}
		bool hasPullsOnly = OptionalBool(arguments, "hasPulls", fallback: false);
		int page = OptionalInt(arguments, "page", 1, 1, 100000);
		int pageSize = OptionalInt(arguments, "pageSize", 20, 1, 100);
		GachaData data = await LoadGachaDataAsync(uid, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		List<GachaPeriodSummary> source = (from row in data.Periods.Where((GachaPoolRow row) => poolTypes == null || poolTypes.Contains(row.PoolType)).Where(delegate(GachaPoolRow row)
			{
				if (@from.HasValue)
				{
					DateTime end = row.End;
					DateTime? dateTime = @from;
					return end >= dateTime;
				}
				return true;
			}).Where(delegate(GachaPoolRow row)
			{
				if (to.HasValue)
				{
					DateTime start = row.Start;
					DateTime? dateTime = to;
					return start <= dateTime;
				}
				return true;
			})
			where string.IsNullOrWhiteSpace(query) || MatchesPeriodQuery(row, query)
			select BuildPeriodSummary(row, data.Records) into summary
			where !hasPullsOnly || summary.Records.Count > 0
			select summary).ToList();
		source = (from summary in source
			orderby summary.Row.Start descending, GachaPoolPeriodOrder(summary.Row.PoolType)
			select summary).ThenBy<GachaPeriodSummary, string>((GachaPeriodSummary summary) => summary.Row.Version, StringComparer.Ordinal).ToList();
		List<GachaPeriodSummary> source2 = source.AsEnumerable().Skip((page - 1) * pageSize).Take(pageSize)
			.ToList();
		bool includePlayer = uid != null;
		return McpToolResult.Success(new
		{
			uid = uid,
			recordsAvailable = (includePlayer && data.Records.Count > 0),
			knownPeriods = data.Periods.Count,
			totalMatched = source.Count,
			page = page,
			pageSize = pageSize,
			pageCount = PageCount(source.Count, pageSize),
			hasMore = (page * pageSize < source.Count),
			periods = source2.Select((GachaPeriodSummary summary) => DescribePeriod(summary, includePlayer)).ToList(),
			message = ((source.Count == 0) ? "No banner period matches the given filters. The launcher stores periods after the gacha analysis window loaded the pool metadata." : null)
		});
	}

	private async Task<McpToolResult> GetGachaPoolRecordsAsync(JsonElement arguments, CancellationToken cancellationToken)
	{
		string uid = await ResolveGachaUidAsync(arguments, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		string key = OptionalString(arguments, "key")?.Trim();
		string version = OptionalString(arguments, "version")?.Trim();
		HashSet<string> poolTypes = ResolveGachaPoolTypes(OptionalString(arguments, "pool"));
		bool descending = !string.Equals(OptionalString(arguments, "order"), "asc", StringComparison.OrdinalIgnoreCase);
		int page = OptionalInt(arguments, "page", 1, 1, 100000);
		int pageSize = OptionalInt(arguments, "pageSize", 20, 1, 100);
		if (string.IsNullOrWhiteSpace(key) && string.IsNullOrWhiteSpace(version))
		{
			throw new McpToolException("Provide \"key\" from search_gacha_pools, or \"version\" (optionally with \"pool\").");
		}
		GachaData data = await LoadGachaDataAsync(uid, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		List<GachaPoolRow> list = ((!string.IsNullOrWhiteSpace(key)) ? data.Periods.Where((GachaPoolRow row) => MatchesPeriodKey(row, key)).ToList() : (from row in data.Periods
			where poolTypes == null || poolTypes.Contains(row.PoolType)
			where ContainsText(row.Version, version)
			select row).ToList());
		if (list.Count == 0)
		{
			string text = (string.IsNullOrWhiteSpace(key) ? ("version \"" + version + "\"") : ("key \"" + key + "\""));
			throw new McpToolException("No banner period matches " + text + ". Call search_gacha_pools to list the available periods and their keys.");
		}
		if (list.Count > 1)
		{
			return McpToolResult.Success(new
			{
				uid = uid,
				matched = false,
				ambiguous = true,
				message = "More than one banner period matches. Repeat the call with one of the candidate keys.",
				candidates = list.Select((GachaPoolRow row) => DescribePeriod(BuildPeriodSummary(row, data.Records), includePlayer: true)).ToList()
			});
		}
		GachaPeriodSummary gachaPeriodSummary = BuildPeriodSummary(list[0], data.Records);
		int total;
		List<object> records = SelectGachaPage(descending ? (from view in gachaPeriodSummary.Records
			orderby view.Time descending, view.SortId descending
			select view) : (from view in gachaPeriodSummary.Records
			orderby view.Time, view.SortId
			select view), page, pageSize, out total);
		return McpToolResult.Success(new
		{
			uid = uid,
			matched = true,
			ambiguous = false,
			period = DescribePeriod(gachaPeriodSummary, includePlayer: true),
			summary = new
			{
				pulls = gachaPeriodSummary.Records.Count,
				fiveStarCount = gachaPeriodSummary.FiveStars.Count,
				fourStarCount = gachaPeriodSummary.FourStarCount,
				threeStarCount = gachaPeriodSummary.Records.Count - gachaPeriodSummary.FiveStars.Count - gachaPeriodSummary.FourStarCount,
				gotUpFiveStar = gachaPeriodSummary.GotUpFiveStar,
				obtainedItems = DescribeObtainedItems(gachaPeriodSummary.Records)
			},
			page = page,
			pageSize = pageSize,
			pageCount = PageCount(total, pageSize),
			hasMore = (page * pageSize < total),
			records = records
		});
	}

	private static List<object> SelectGachaPage(IEnumerable<GachaLogView> ordered, int page, int pageSize, out int total)
	{
		List<GachaLogView> list = ordered.ToList();
		total = list.Count;
		return list.Skip((page - 1) * pageSize).Take(pageSize).Select(DescribeGachaRecord)
			.ToList();
	}

	private static object DescribeGachaRecord(GachaLogView view)
	{
		return new
		{
			id = view.Log.Id,
			gachaType = view.Log.GachaType,
			pool = view.Bucket,
			poolName = DescribeBucketName(view.Bucket),
			itemId = NullIfEmpty(view.Log.ItemId),
			name = view.Log.Name,
			itemType = NullIfEmpty(view.Log.ItemType),
			rank = ParseRank(view.Log.RankType),
			count = ParseCount(view.Log.Count),
			time = FormatRecordTime(view.Time),
			pity = view.Pity
		};
	}

	private static object DescribePeriod(GachaPeriodSummary summary, bool includePlayer)
	{
		GachaPoolRow row = summary.Row;
		return new
		{
			key = row.Key,
			version = row.Version,
			pool = row.PoolType,
			poolName = (string.IsNullOrWhiteSpace(row.PoolName) ? GachaService.GetPoolName(row.PoolType) : row.PoolName),
			start = row.StartText,
			end = row.EndText,
			upItems = ((IEnumerable<GachaUpItem>)row.UpItems).Select((Func<GachaUpItem, object>)((GachaUpItem item) => new
			{
				itemId = ((item.ItemId > 0) ? new int?(item.ItemId) : ((int?)null)),
				name = item.Name,
				rank = ((item.Rank > 0) ? new int?(item.Rank) : ((int?)null))
			})).ToList(),
			pulls = (includePlayer ? new int?(summary.Records.Count) : ((int?)null)),
			fiveStarCount = (includePlayer ? new int?(summary.FiveStars.Count) : ((int?)null)),
			fourStarCount = (includePlayer ? new int?(summary.FourStarCount) : ((int?)null)),
			gotUpFiveStar = (includePlayer ? new bool?(summary.GotUpFiveStar) : ((bool?)null)),
			obtainedFiveStars = (includePlayer ? summary.FiveStars.Select((GachaLogView view) => DescribeFiveStar(view, row)).ToList() : new List<object>())
		};
	}

	private static object DescribeFiveStar(GachaLogView view, GachaPoolRow row)
	{
		return new
		{
			name = view.Log.Name,
			itemId = NullIfEmpty(view.Log.ItemId),
			pity = view.Pity,
			time = FormatRecordTime(view.Time),
			isUp = IsUpItem(row, view.Log)
		};
	}

	private static List<object> DescribeObtainedItems(IEnumerable<GachaLogView> records)
	{
		return (from entry in (from @group in records.GroupBy<GachaLogView, string>((GachaLogView view) => (!string.IsNullOrWhiteSpace(view.Log.ItemId)) ? ("id:" + view.Log.ItemId) : ("name:" + view.Log.Name), StringComparer.Ordinal)
				select new
				{
					First = @group.First(),
					Count = @group.Count()
				} into entry
				orderby ParseRank(entry.First.Log.RankType) descending, entry.Count descending
				select entry).ThenBy(entry => entry.First.Log.Name, StringComparer.Ordinal)
			select (object)new
			{
				name = entry.First.Log.Name,
				itemId = NullIfEmpty(entry.First.Log.ItemId),
				rank = ParseRank(entry.First.Log.RankType),
				count = entry.Count
			}).ToList();
	}

	private static GachaPeriodSummary BuildPeriodSummary(GachaPoolRow row, IEnumerable<GachaLogView> records)
	{
		List<GachaLogView> list = records.Where((GachaLogView view) => string.Equals(view.Log.GachaType, row.PoolType, StringComparison.Ordinal) && view.Time != DateTime.MinValue && view.Time >= row.Start && view.Time <= row.End).ToList();
		List<GachaLogView> list2 = list.Where((GachaLogView view) => view.Log.RankType == "5").ToList();
		return new GachaPeriodSummary(row, list, list2, list.Count((GachaLogView view) => view.Log.RankType == "4"), list2.Any((GachaLogView view) => IsUpItem(row, view.Log)));
	}

	private static bool IsUpItem(GachaPoolRow row, GachaLogItem log)
	{
		return row.UpItems.Any((GachaUpItem item) => (item.ItemId > 0 && log.ItemId == item.ItemId.ToString(CultureInfo.InvariantCulture)) || (!string.IsNullOrWhiteSpace(item.Name) && string.Equals(log.Name, item.Name, StringComparison.Ordinal)));
	}

	private static bool MatchesPeriodKey(GachaPoolRow row, string key)
	{
		if (!string.Equals(row.Key, key, StringComparison.OrdinalIgnoreCase) && !string.Equals(row.PoolType + "|" + row.Version, key, StringComparison.OrdinalIgnoreCase))
		{
			return string.Equals($"{row.PoolType}|{row.Version}|{row.Start:yyyy-MM-dd}", key, StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}

	private static bool MatchesPeriodQuery(GachaPoolRow row, string query)
	{
		if (!ContainsText(row.Version, query) && !ContainsText(row.PoolName, query) && !ContainsText(row.StartText, query) && !ContainsText(row.EndText, query))
		{
			return row.UpItems.Any((GachaUpItem item) => ContainsText(item.Name, query));
		}
		return true;
	}

	private Task<GachaData> LoadGachaDataAsync(string? uid, CancellationToken cancellationToken)
	{
		return Task.Run(delegate
		{
			List<GachaLogView> records = ((uid == null) ? new List<GachaLogView>() : BuildGachaViews(_metadataRepository.GetGachaLogsByUid(uid), cancellationToken));
			return new GachaData(uid, records, LoadGachaPeriods(cancellationToken));
		}, cancellationToken);
	}

	private List<GachaPoolRow> LoadGachaPeriods(CancellationToken cancellationToken)
	{
		Dictionary<string, int> dictionary = new Dictionary<string, int>(StringComparer.Ordinal);
		foreach (MetadataEntity allMetadatum in _metadataRepository.GetAllMetadata())
		{
			if (!string.IsNullOrWhiteSpace(allMetadatum.ItemId) && !dictionary.ContainsKey(allMetadatum.ItemId) && int.TryParse(allMetadatum.Rank, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
			{
				dictionary[allMetadatum.ItemId] = result;
			}
		}
		List<GachaPoolRow> list = new List<GachaPoolRow>();
		foreach (GachaPoolMetadataEntity item in _metadataRepository.GetPoolMetadataByType(GachaPoolPeriodTypes))
		{
			cancellationToken.ThrowIfCancellationRequested();
			if (TryParseRecordTime(item.StartTime, out var value) && TryParseRecordTime(item.EndTime, out var value2))
			{
				list.Add(new GachaPoolRow($"{item.PoolType}|{item.Version}|{item.StartTime}", item.PoolType, item.Version ?? string.Empty, item.PoolName ?? string.Empty, value, value2, item.StartTime ?? string.Empty, item.EndTime ?? string.Empty, ParseUpItems(item, dictionary)));
			}
		}
		return (from row in list
			orderby row.Start descending, GachaPoolPeriodOrder(row.PoolType)
			select row).ThenBy<GachaPoolRow, string>((GachaPoolRow row) => row.Version, StringComparer.Ordinal).ToList();
	}

	private static List<GachaUpItem> ParseUpItems(GachaPoolMetadataEntity entity, IReadOnlyDictionary<string, int> rankByItemId)
	{
		List<int> list = ParseJsonIntList(entity.UpItems);
		List<string> list2 = ParseJsonStringList(entity.UpItemNames);
		int num = Math.Max(list.Count, list2.Count);
		List<GachaUpItem> list3 = new List<GachaUpItem>(num);
		for (int i = 0; i < num; i++)
		{
			int num2 = ((i < list.Count) ? list[i] : 0);
			string name = ((i < list2.Count) ? list2[i] : string.Empty);
			int value;
			int rank = ((num2 > 0 && rankByItemId.TryGetValue(num2.ToString(CultureInfo.InvariantCulture), out value)) ? value : 0);
			list3.Add(new GachaUpItem(num2, name, rank));
		}
		return list3;
	}

	private static List<int> ParseJsonIntList(string? json)
	{
		if (string.IsNullOrWhiteSpace(json))
		{
			return new List<int>();
		}
		try
		{
			return JsonSerializer.Deserialize<List<int>>(json) ?? new List<int>();
		}
		catch (JsonException)
		{
			return new List<int>();
		}
	}

	private static List<string> ParseJsonStringList(string? json)
	{
		if (string.IsNullOrWhiteSpace(json))
		{
			return new List<string>();
		}
		try
		{
			return JsonSerializer.Deserialize<List<string>>(json) ?? new List<string>();
		}
		catch (JsonException)
		{
			return new List<string>();
		}
	}

	private static List<GachaLogView> BuildGachaViews(IEnumerable<GachaLogEntity> entities, CancellationToken cancellationToken)
	{
		DateTime value2;
		var list = (from entity in entities
			select new
			{
				Log = new GachaLogItem
				{
					Id = entity.Id,
					Uid = entity.Uid,
					GachaType = entity.GachaType,
					ItemId = (entity.ItemId ?? string.Empty),
					Count = (entity.Count ?? string.Empty),
					Time = (entity.Time ?? string.Empty),
					Name = (entity.Name ?? string.Empty),
					Lang = (entity.Lang ?? string.Empty),
					ItemType = (entity.ItemType ?? string.Empty),
					RankType = (entity.RankType ?? string.Empty)
				},
				Time = (TryParseRecordTime(entity.Time, out value2) ? value2 : DateTime.MinValue),
				SortId = ParseRecordId(entity.Id)
			} into item
			orderby item.Time, item.SortId
			select item).ToList();
		Dictionary<string, int> dictionary = new Dictionary<string, int>(StringComparer.Ordinal);
		List<GachaLogView> list2 = new List<GachaLogView>(list.Count);
		foreach (var item in list)
		{
			cancellationToken.ThrowIfCancellationRequested();
			string text = NormalizeGachaBucket(item.Log.GachaType);
			dictionary.TryGetValue(text, out var value);
			value++;
			int pity = value;
			if (item.Log.RankType == "5")
			{
				value = 0;
			}
			dictionary[text] = value;
			list2.Add(new GachaLogView(item.Log, item.Time, item.SortId, text, pity));
		}
		return list2;
	}

	private async Task<string> ResolveGachaUidAsync(JsonElement arguments, CancellationToken cancellationToken)
	{
		string text = OptionalString(arguments, "uid")?.Trim();
		if (!string.IsNullOrEmpty(text))
		{
			int length = text.Length;
			bool flag = ((length < 9 || length > 10) ? true : false);
			if (flag || !text.All(char.IsAsciiDigit))
			{
				throw new McpToolException("Invalid uid \"" + text + "\". A Genshin Impact UID is a 9 or 10 digit number.");
			}
			return text;
		}
		List<string> knownUids = await Task.Run(() => _metadataRepository.GetDistinctUids(), cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		try
		{
			string text2 = (await _localSettingsService.ReadSettingAsync("GachaLastSelectedUid").ConfigureAwait(continueOnCapturedContext: false))?.ToString()?.Trim();
			if (!string.IsNullOrEmpty(text2) && (knownUids.Count == 0 || knownUids.Contains<string>(text2, StringComparer.Ordinal)))
			{
				return text2;
			}
		}
		catch (Exception)
		{
		}
		AccountEntry activeAccountEntry = _accountManager.GetActiveAccountEntry();
		string text3 = ((activeAccountEntry == null) ? null : GameRoleSelection.Current(activeAccountEntry)?.game_uid);
		if (!string.IsNullOrWhiteSpace(text3) && (knownUids.Count == 0 || knownUids.Contains<string>(text3, StringComparer.Ordinal)))
		{
			return text3;
		}
		if (knownUids.Count == 1)
		{
			return knownUids[0];
		}
		if (knownUids.Count > 1)
		{
			throw new McpToolException("Wish records exist for several players. Pass \"uid\" explicitly. Known UIDs: " + string.Join(", ", knownUids) + ".");
		}
		throw new McpToolException("No wish records are stored for this launcher yet. Open the gacha analysis window and refresh the records first.");
	}

	private async Task<string?> TryResolveGachaUidAsync(JsonElement arguments, CancellationToken cancellationToken)
	{
		if (!string.IsNullOrWhiteSpace(OptionalString(arguments, "uid")))
		{
			return await ResolveGachaUidAsync(arguments, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		}
		try
		{
			return await ResolveGachaUidAsync(arguments, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (McpToolException)
		{
			return null;
		}
	}

	private static HashSet<string>? ResolveGachaPoolTypes(string? pool)
	{
		if (string.IsNullOrWhiteSpace(pool))
		{
			return null;
		}
		return pool.Trim().ToLowerInvariant() switch
		{
			"character" => new HashSet<string> { "301", "400" }, 
			"weapon" => new HashSet<string> { "302" }, 
			"chronicled" => new HashSet<string> { "500" }, 
			"novice" => new HashSet<string> { "100" }, 
			"standard" => new HashSet<string> { "200" }, 
			"301" => new HashSet<string> { "301" }, 
			"400" => new HashSet<string> { "400" }, 
			"302" => new HashSet<string> { "302" }, 
			"500" => new HashSet<string> { "500" }, 
			"100" => new HashSet<string> { "100" }, 
			"200" => new HashSet<string> { "200" }, 
			_ => throw new McpToolException("Unknown pool \"" + pool + "\". Use character, weapon, chronicled, novice, standard or a gacha type id (301, 400, 302, 500, 100, 200)."), 
		};
	}

	private static int? OptionalRank(JsonElement arguments)
	{
		string text = OptionalString(arguments, "rank");
		if (string.IsNullOrWhiteSpace(text))
		{
			return null;
		}
		int result;
		bool flag = !int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out result);
		if (!flag)
		{
			bool flag2 = ((result < 3 || result > 5) ? true : false);
			flag = flag2;
		}
		if (flag)
		{
			throw new McpToolException("Invalid rank \"" + text + "\". Use 3, 4 or 5.");
		}
		return result;
	}

	private static string NormalizeGachaBucket(string? gachaType)
	{
		switch (gachaType)
		{
		case "301":
		case "400":
			return "character";
		case "302":
			return "weapon";
		case "500":
			return "chronicled";
		case "100":
			return "novice";
		default:
			return "standard";
		}
	}

	private static string DescribeBucketName(string bucket)
	{
		return bucket switch
		{
			"character" => GachaService.GetPoolName("301"), 
			"weapon" => GachaService.GetPoolName("302"), 
			"chronicled" => GachaService.GetPoolName("500"), 
			"novice" => GachaService.GetPoolName("100"), 
			_ => GachaService.GetPoolName("200"), 
		};
	}

	private static int GachaBucketOrder(string bucket)
	{
		return bucket switch
		{
			"character" => 0, 
			"weapon" => 1, 
			"chronicled" => 2, 
			"novice" => 3, 
			_ => 4, 
		};
	}

	private static int GachaPoolPeriodOrder(string poolType)
	{
		return poolType switch
		{
			"301" => 0, 
			"400" => 1, 
			"302" => 2, 
			"500" => 3, 
			_ => 4, 
		};
	}

	private static int ParseRank(string? rankType)
	{
		if (!int.TryParse(rankType, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
		{
			return 0;
		}
		return result;
	}

	private static int ParseCount(string? count)
	{
		if (!int.TryParse(count, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result) || result <= 0)
		{
			return 1;
		}
		return result;
	}

	private static long ParseRecordId(string? id)
	{
		if (!long.TryParse(id, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
		{
			return 0L;
		}
		return result;
	}

	private static bool TryParseRecordTime(string? text, out DateTime value)
	{
		value = DateTime.MinValue;
		if (string.IsNullOrWhiteSpace(text))
		{
			return false;
		}
		string text2 = text.Trim();
		if (DateTime.TryParseExact(text2, RecordTimeFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out value))
		{
			return true;
		}
		if (DateTime.TryParse(text2, CultureInfo.InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out value) || DateTime.TryParse(text2, CultureInfo.CurrentCulture, DateTimeStyles.AllowWhiteSpaces, out value))
		{
			return true;
		}
		string text3 = NormalizeDateSeparators(text2);
		if (!string.Equals(text3, text2, StringComparison.Ordinal))
		{
			return DateTime.TryParseExact(text3, RecordTimeFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out value);
		}
		return false;
	}

	private static string NormalizeDateSeparators(string text)
	{
		int num = text.IndexOf(' ');
		string text2 = ((num < 0) ? text : text.Substring(0, num));
		if (!text2.Contains('.'))
		{
			return text;
		}
		string text3 = ((num < 0) ? string.Empty : text.Substring(num));
		return text2.Replace('.', '-') + text3;
	}

	private static DateTime? ParseUserDateTime(string? text, bool endOfDay)
	{
		if (string.IsNullOrWhiteSpace(text))
		{
			return null;
		}
		string text2 = text.Trim();
		if (!DateTime.TryParseExact(text2, InputDateFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out var result) && !DateTime.TryParse(text2, CultureInfo.InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out result) && !DateTime.TryParse(text2, CultureInfo.CurrentCulture, DateTimeStyles.AllowWhiteSpaces, out result))
		{
			throw new McpToolException("Invalid date \"" + text + "\". Use yyyy-MM-dd or yyyy-MM-dd HH:mm:ss.");
		}
		if (text2.Contains(':'))
		{
			return result;
		}
		return endOfDay ? result.Date.AddDays(1.0).AddTicks(-1L) : result.Date;
	}

	private static string? FormatRecordTime(DateTime value)
	{
		if (!(value == DateTime.MinValue))
		{
			return value.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
		}
		return null;
	}

	private static string? NullIfEmpty(string? value)
	{
		if (!string.IsNullOrWhiteSpace(value))
		{
			return value;
		}
		return null;
	}

	private static bool ContainsText(string? source, string? keyword)
	{
		if (!string.IsNullOrWhiteSpace(source) && !string.IsNullOrWhiteSpace(keyword))
		{
			return source.Contains(keyword.Trim(), StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	private static int PageCount(int total, int pageSize)
	{
		if (total > 0)
		{
			return (total + pageSize - 1) / pageSize;
		}
		return 0;
	}

	private static string FormatPercent(int hit, int total)
	{
		if (total > 0)
		{
			return $"{(double)hit * 100.0 / (double)total:0.##}%";
		}
		return "0%";
	}

	private async Task<McpToolResult> GetGameStatusAsync(CancellationToken cancellationToken)
	{
		GameSessionSnapshot snapshot = await _gameSession.GetSnapshotAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		List<string> exeNames = await GameExeManager.GetExeNamesAsync().ConfigureAwait(continueOnCapturedContext: false);
		return McpToolResult.Success(new
		{
			configured = snapshot.Configured,
			gamePath = snapshot.GamePath,
			installed = snapshot.Installed,
			running = snapshot.Running,
			gameVersion = snapshot.GameVersion,
			server = ((snapshot.Server == null) ? null : DescribeScheme(snapshot.Server, isCurrent: true)),
			exeNames = exeNames,
			launcherVersion = AppVersionHelper.FullVersion
		});
	}

	private async Task<McpToolResult> StartGameAsync(CancellationToken cancellationToken)
	{
		GameSessionSnapshot snapshot = await _gameSession.GetSnapshotAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		if (!snapshot.Installed)
		{
			throw new McpToolException("No valid game path is configured. Set the game path in the launcher first.");
		}
		if (snapshot.Running)
		{
			throw new McpToolException("The game is already running.");
		}
		LaunchResult launchResult;
		try
		{
			launchResult = await _gameLauncher.LaunchGameAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (OperationCanceledException)
		{
			throw;
		}
		catch (Exception ex2)
		{
			throw new McpToolException("Failed to start the game: " + ex2.Message);
		}
		if (!launchResult.Success)
		{
			throw new McpToolException(string.IsNullOrWhiteSpace(launchResult.ErrorMessage) ? "Failed to start the game." : launchResult.ErrorMessage);
		}
		return McpToolResult.Success(new
		{
			started = true,
			gamePath = snapshot.GamePath,
			detailLog = Tail(launchResult.DetailLog, 4000)
		});
	}

	private async Task<McpToolResult> StopGameAsync(CancellationToken cancellationToken)
	{
		if (!(await _gameSession.GetSnapshotAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false)).Running)
		{
			return McpToolResult.Success(new
			{
				stopped = false,
				terminatedProcesses = 0,
				message = "The game is not running."
			});
		}
		int num = await _gameSession.StopGameAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		return McpToolResult.Success(new
		{
			stopped = (num > 0),
			terminatedProcesses = num
		});
	}

	private async Task<McpToolResult> ListServersAsync(CancellationToken cancellationToken)
	{
		GameSessionSnapshot snapshot = await _gameSession.GetSnapshotAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		bool? clientIsOversea = ResolveClientIsOversea(snapshot);
		bool installed = snapshot.Installed;
		bool running = snapshot.Running;
		object current = ((snapshot.Server == null) ? null : DescribeScheme(snapshot.Server, isCurrent: true));
		string client;
		if (snapshot.Installed)
		{
			string text = ((!clientIsOversea.HasValue) ? "unknown" : ((clientIsOversea != true) ? "cn" : "os"));
			client = text;
		}
		else
		{
			client = null;
		}
		return McpToolResult.Success(new
		{
			installed = installed,
			running = running,
			current = current,
			client = client,
			servers = GameServerScheme.Selectable.Select((GameServerScheme scheme) => DescribeScheme(scheme, snapshot.Server != null && snapshot.Server.Equals(scheme), clientIsOversea)).ToList()
		});
	}

	private async Task<McpToolResult> SwitchServerAsync(JsonElement arguments, CancellationToken cancellationToken)
	{
		string serverId = RequiredString(arguments, "serverId");
		GameSessionSnapshot gameSessionSnapshot = await _gameSession.GetSnapshotAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		if (!gameSessionSnapshot.Installed)
		{
			throw new McpToolException("No valid game path is configured; cannot switch servers.");
		}
		if (gameSessionSnapshot.Running)
		{
			throw new McpToolException("The game is running; stop it before switching servers.");
		}
		GameServerScheme scheme = GameServerScheme.Selectable.FirstOrDefault((GameServerScheme candidate) => string.Equals(BuildServerId(candidate), serverId, StringComparison.OrdinalIgnoreCase));
		if (scheme == null)
		{
			throw new McpToolException("Unknown server scheme: " + serverId + ". Call list_servers to get valid server ids.");
		}
		bool? flag = ResolveClientIsOversea(gameSessionSnapshot);
		if (!flag.HasValue)
		{
			throw new McpToolException("Cannot determine whether the installed client is Chinese or oversea; switch cancelled.");
		}
		if (flag != scheme.IsOversea)
		{
			throw new McpToolException("The target server does not match the installed client (current: " + (flag.Value ? "oversea" : "Chinese") + "). Use the launcher advanced conversion feature to switch between Chinese and oversea clients.");
		}
		object previous = ((gameSessionSnapshot.Server == null) ? null : DescribeScheme(gameSessionSnapshot.Server, isCurrent: true));
		try
		{
			await _channelSdk.SwitchSchemeAsync(gameSessionSnapshot.GamePath, scheme, null, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (OperationCanceledException)
		{
			throw;
		}
		catch (Exception ex2)
		{
			throw new McpToolException("Server switch failed: " + ex2.Message);
		}
		GameSessionSnapshot gameSessionSnapshot2 = await _gameSession.GetSnapshotAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		return McpToolResult.Success(new
		{
			switched = true,
			serverId = BuildServerId(scheme),
			previous = previous,
			current = ((gameSessionSnapshot2.Server == null) ? null : DescribeScheme(gameSessionSnapshot2.Server, isCurrent: true))
		});
	}

	private static object DescribeScheme(GameServerScheme scheme, bool isCurrent, bool? clientIsOversea = null)
	{
		return new
		{
			id = BuildServerId(scheme),
			displayName = scheme.DisplayName,
			channel = scheme.Channel.ToString(),
			channelValue = (int)scheme.Channel,
			subChannel = scheme.SubChannel.ToString(),
			subChannelValue = (int)scheme.SubChannel,
			isOversea = scheme.IsOversea,
			cps = scheme.Cps,
			current = isCurrent,
			compatibleWithClient = (!clientIsOversea.HasValue || clientIsOversea == scheme.IsOversea)
		};
	}

	private static string BuildServerId(GameServerScheme scheme)
	{
		return $"{scheme.Channel}-{scheme.SubChannel}-{(scheme.IsOversea ? "os" : "cn")}";
	}

	private static bool? ResolveClientIsOversea(GameSessionSnapshot snapshot)
	{
		if (!snapshot.Installed)
		{
			return null;
		}
		if (snapshot.Server != null)
		{
			return snapshot.Server.IsOversea;
		}
		bool num = File.Exists(Path.Combine(snapshot.GamePath, "YuanShen.exe"));
		bool flag = File.Exists(Path.Combine(snapshot.GamePath, "GenshinImpact.exe"));
		if (num == flag)
		{
			return null;
		}
		return flag;
	}

	private static string Tail(string? text, int maxLength)
	{
		if (string.IsNullOrEmpty(text) || text.Length <= maxLength)
		{
			return text ?? string.Empty;
		}
		return "..." + text.Substring(text.Length - maxLength);
	}

	private Task<McpToolResult> ListPluginsAsync(CancellationToken cancellationToken)
	{
		cancellationToken.ThrowIfCancellationRequested();
		List<PluginSnapshot> list = ScanPlugins();
		return Task.FromResult(McpToolResult.Success(new
		{
			pluginsDirectory = PluginsDirectory,
			count = list.Count,
			plugins = list.Select((PluginSnapshot plugin) => new
			{
				id = plugin.Id,
				name = plugin.Name,
				enabled = plugin.Enabled,
				official = plugin.Official,
				fileName = plugin.FileName,
				folderPath = plugin.FolderPath,
				fullPath = plugin.FullPath,
				version = plugin.Version,
				gameVersionSupport = _pluginGameVersionGuard.Inspect(plugin.FolderPath, plugin.ConfigPath).Support.ToString(),
				developer = plugin.Developer,
				description = plugin.Description,
				hasConfig = (plugin.ConfigPath != null),
				configPath = plugin.ConfigPath,
				fileSizeBytes = plugin.FileSize,
				modifiedAt = plugin.Modified.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)
			})
		}));
	}

	private Task<McpToolResult> SetPluginEnabledAsync(JsonElement arguments, CancellationToken cancellationToken)
	{
		cancellationToken.ThrowIfCancellationRequested();
		string text = RequiredString(arguments, "plugin");
		bool flag = RequiredBool(arguments, "enabled");
		PluginSnapshot plugin = ResolvePlugin(ScanPlugins(), text) ?? throw new McpToolException("Plugin not found: " + text + ". Call list_plugins to see installed plugins.");
		if (plugin.Enabled == flag)
		{
			return Task.FromResult(McpToolResult.Success(new
			{
				changed = false,
				plugin = plugin.Id,
				name = plugin.Name,
				enabled = plugin.Enabled,
				message = "Plugin is already in the requested state."
			}));
		}
		if (flag)
		{
			string fileName = Path.GetFileName(plugin.FolderPath);
			if (_constraintService.IsRestricted && LightweightPluginService.IsMainPluginPackage(fileName, plugin.FileName))
			{
				throw new McpToolException("Enabling this plugin is blocked by the launcher policy: " + _constraintService.BlockMessage);
			}
			string installBlockReason = _lightweightPlugin.GetInstallBlockReason(fileName, plugin.FileName);
			if (installBlockReason != null)
			{
				throw new McpToolException("Plugin operation is blocked by the launcher settings: " + installBlockReason);
			}
			PluginGameVersionStatus pluginGameVersionStatus = _pluginGameVersionGuard.Inspect(plugin.FolderPath, plugin.ConfigPath);
			if (pluginGameVersionStatus.IsBlocked)
			{
				throw new McpToolException((pluginGameVersionStatus.Support == PluginGameVersionSupport.Malformed) ? $"Enabling this plugin is blocked: its game version requirement cannot be parsed ('{pluginGameVersionStatus.DeclaredRule}', unrecognized part: '{pluginGameVersionStatus.InvalidSegment}')." : $"Enabling this plugin is blocked: installed game version '{pluginGameVersionStatus.GameVersion}' is outside the plugin requirement '{pluginGameVersionStatus.DeclaredRule}'.");
			}
		}
		string fullPath = plugin.FullPath;
		if (!flag && !fullPath.EndsWith(".dll", StringComparison.OrdinalIgnoreCase))
		{
			throw new McpToolException("This file is not a toggleable plugin assembly.");
		}
		if (flag && !fullPath.EndsWith(".dll.disabled", StringComparison.OrdinalIgnoreCase))
		{
			throw new McpToolException("This file is not a toggleable plugin assembly.");
		}
		string text2;
		if (!flag)
		{
			text2 = fullPath + ".disabled";
		}
		else
		{
			string text3 = fullPath;
			int length = ".disabled".Length;
			text2 = text3.Substring(0, text3.Length - length);
		}
		string text4 = text2;
		if (File.Exists(text4))
		{
			throw new McpToolException("The target file already exists; plugin state cannot be changed.");
		}
		try
		{
			File.Move(fullPath, text4);
		}
		catch (Exception ex)
		{
			string text5 = FileLockHelper.FindLockedFile(fullPath, text4);
			throw (text5 != null) ? new McpToolException("The plugin file is in use: " + FileLockHelper.GetLockedFileMessage(text5)) : new McpToolException("Failed to change plugin state: " + ex.Message);
		}
		PluginSnapshot pluginSnapshot = ScanPlugins().FirstOrDefault((PluginSnapshot item) => string.Equals(item.Id, plugin.Id, StringComparison.OrdinalIgnoreCase));
		return Task.FromResult(McpToolResult.Success(new
		{
			changed = true,
			plugin = plugin.Id,
			name = plugin.Name,
			enabled = (pluginSnapshot?.Enabled ?? flag),
			fileName = (pluginSnapshot?.FileName ?? Path.GetFileName(text4))
		}));
	}

	private async Task<McpToolResult> GetPluginConfigAsync(JsonElement arguments, CancellationToken cancellationToken)
	{
		PluginSnapshot plugin = ResolveRequiredPlugin(arguments);
		string configPath = RequireConfigPath(plugin);
		PluginConfiguration pluginConfiguration = await PluginConfiguration.LoadAsync(configPath, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		var list = pluginConfiguration.Options.Select((PluginConfigOption option) => new
		{
			section = option.SectionName,
			name = option.DisplayName,
			type = option.Kind.ToString().ToLowerInvariant(),
			value = option.Value,
			description = option.Description,
			choices = ((option.Kind == PluginConfigValueKind.Enumeration && option.Choices.Count > 0) ? option.Choices.Select((PluginConfigChoice choice) => new
			{
				value = choice.Value,
				label = choice.Label
			}).ToList() : null)
		}).ToList();
		return McpToolResult.Success(new
		{
			plugin = plugin.Id,
			name = plugin.Name,
			configPath = configPath,
			info = pluginConfiguration.GeneralInfo,
			optionCount = list.Count,
			options = list
		});
	}

	private async Task<McpToolResult> SetPluginConfigAsync(JsonElement arguments, CancellationToken cancellationToken)
	{
		PluginSnapshot plugin = ResolveRequiredPlugin(arguments);
		string configPath = RequireConfigPath(plugin);
		string section = RequiredString(arguments, "section");
		string rawValue = GetScalarValue(arguments, "value") ?? throw new McpToolException("Missing required argument: value");
		await _mutationGate.WaitAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		try
		{
			PluginConfiguration pluginConfiguration = await PluginConfiguration.LoadAsync(configPath, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			PluginConfigOption option = pluginConfiguration.Options.FirstOrDefault((PluginConfigOption item) => string.Equals(item.SectionName, section, StringComparison.OrdinalIgnoreCase)) ?? throw new McpToolException("Plugin configuration has no option named \"" + section + "\". Only existing options can be changed; adding options or editing the config file directly is not supported.");
			string oldValue = option.Value;
			string text = NormalizeOptionValue(option, rawValue);
			if (string.Equals(text, oldValue, StringComparison.Ordinal))
			{
				return McpToolResult.Success(new
				{
					changed = false,
					plugin = plugin.Id,
					section = option.SectionName,
					value = oldValue
				});
			}
			option.Value = text;
			await pluginConfiguration.SaveAsync(configPath).ConfigureAwait(continueOnCapturedContext: false);
			return McpToolResult.Success(new
			{
				changed = true,
				plugin = plugin.Id,
				section = option.SectionName,
				oldValue = oldValue,
				newValue = option.Value
			});
		}
		finally
		{
			_mutationGate.Release();
		}
	}

	private async Task<McpToolResult> SearchPluginStoreAsync(JsonElement arguments, CancellationToken cancellationToken)
	{
		string search = OptionalString(arguments, "query");
		string category = OptionalString(arguments, "category");
		int page = OptionalInt(arguments, "page", 1, 1, 1000);
		int pageSize = OptionalInt(arguments, "pageSize", 20, 1, 50);
		PluginListData pluginListData;
		try
		{
			pluginListData = await _pluginStore.GetPluginListAsync(category, search, "popular", page, pageSize).WaitAsync(TimeSpan.FromSeconds(45.0), cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (McpToolException)
		{
			throw;
		}
		catch (Exception ex2)
		{
			throw new McpToolException("Plugin store request failed: " + ex2.Message);
		}
		HashSet<string> installedIds = (from item in ScanPlugins()
			select item.Id).ToHashSet<string>(StringComparer.OrdinalIgnoreCase);
		return McpToolResult.Success(new
		{
			total = pluginListData.Total,
			page = pluginListData.Page,
			plugins = pluginListData.Plugins.Select((PluginStoreItem item) => new
			{
				id = item.Id,
				name = item.Name,
				developer = item.Developer,
				version = item.Version,
				description = item.Description,
				category = item.Category,
				downloads = item.Downloads,
				sizeBytes = item.SizeBytes,
				minAppVersion = item.MinAppVersion,
				isPrivate = item.IsPrivate,
				installed = installedIds.Contains(item.Id)
			})
		});
	}

	private Task<McpToolResult> InstallPluginAsync(JsonElement arguments, CancellationToken cancellationToken)
	{
		cancellationToken.ThrowIfCancellationRequested();
		string text = OptionalString(arguments, "pluginId");
		string text2 = OptionalString(arguments, "path");
		string text3 = OptionalString(arguments, "url");
		string accessKey = OptionalString(arguments, "accessKey");
		bool overwrite = OptionalBool(arguments, "overwrite", fallback: false);
		if (new string[3] { text, text2, text3 }.Count((string value) => !string.IsNullOrWhiteSpace(value)) != 1)
		{
			throw new McpToolException("Provide exactly one install source: pluginId, path or url.");
		}
		return Task.FromResult(McpToolResult.Success(DescribeInstallJob((!string.IsNullOrWhiteSpace(text)) ? _installJobs.StartStoreInstall(text.Trim(), accessKey) : ((!string.IsNullOrWhiteSpace(text2)) ? _installJobs.StartPathInstall(text2.Trim(), overwrite) : _installJobs.StartUrlInstall(text3.Trim(), overwrite)))));
	}

	private Task<McpToolResult> GetInstallStatusAsync(JsonElement arguments, CancellationToken cancellationToken)
	{
		cancellationToken.ThrowIfCancellationRequested();
		string text = OptionalString(arguments, "jobId");
		if (!string.IsNullOrWhiteSpace(text))
		{
			return Task.FromResult(McpToolResult.Success(DescribeInstallJob(_installJobs.GetJob(text.Trim()) ?? throw new McpToolException("Unknown installation job: " + text))));
		}
		return Task.FromResult(McpToolResult.Success(new
		{
			jobs = _installJobs.GetJobs().Select(DescribeInstallJob).ToList()
		}));
	}

	private Task<McpToolResult> CancelInstallAsync(JsonElement arguments, CancellationToken cancellationToken)
	{
		cancellationToken.ThrowIfCancellationRequested();
		string jobId = RequiredString(arguments, "jobId");
		bool flag = _installJobs.Cancel(jobId);
		return Task.FromResult(McpToolResult.Success(new
		{
			jobId = jobId,
			cancelRequested = flag,
			status = _installJobs.GetJob(jobId)?.Status,
			message = (flag ? "Cancellation requested." : "The job was not found or has already finished.")
		}));
	}

	private static object DescribeInstallJob(McpInstallJobSnapshot job)
	{
		return new
		{
			jobId = job.JobId,
			status = job.Status,
			progressPercent = job.ProgressPercent,
			message = job.Message,
			pluginId = job.PluginId,
			pluginName = job.PluginName,
			captchaUrl = job.CaptchaUrl,
			error = job.Error,
			startedAt = job.StartedAt.ToString("yyyy-MM-dd HH:mm:ss"),
			updatedAt = job.UpdatedAt.ToString("yyyy-MM-dd HH:mm:ss")
		};
	}

	private PluginSnapshot ResolveRequiredPlugin(JsonElement arguments)
	{
		string text = RequiredString(arguments, "plugin");
		return ResolvePlugin(ScanPlugins(), text) ?? throw new McpToolException("Plugin not found: " + text + ". Call list_plugins to see installed plugins.");
	}

	private static string RequireConfigPath(PluginSnapshot plugin)
	{
		if (string.IsNullOrWhiteSpace(plugin.ConfigPath) || !File.Exists(plugin.ConfigPath))
		{
			throw new McpToolException("Plugin \"" + plugin.Id + "\" has no config file; configuration cannot be read or changed.");
		}
		return plugin.ConfigPath;
	}

	private static string NormalizeOptionValue(PluginConfigOption option, string value)
	{
		string trimmed = value.Trim();
		switch (option.Kind)
		{
		case PluginConfigValueKind.Boolean:
		{
			if (bool.TryParse(trimmed, out var result2))
			{
				if (!result2)
				{
					return "0";
				}
				return "1";
			}
			string text2 = trimmed;
			if ((text2 == "1" || text2 == "0") ? true : false)
			{
				return trimmed;
			}
			throw new McpToolException("Option \"" + option.SectionName + "\" is boolean; use true or false.");
		}
		case PluginConfigValueKind.Integer:
		{
			if (!int.TryParse(trimmed, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result4))
			{
				throw new McpToolException("Option \"" + option.SectionName + "\" requires an integer.");
			}
			return result4.ToString(CultureInfo.InvariantCulture);
		}
		case PluginConfigValueKind.Number:
		{
			if (!double.TryParse(trimmed, NumberStyles.Float, CultureInfo.InvariantCulture, out var result) || !double.IsFinite(result))
			{
				throw new McpToolException("Option \"" + option.SectionName + "\" requires a number.");
			}
			return result.ToString("G", CultureInfo.InvariantCulture);
		}
		case PluginConfigValueKind.Key:
		{
			if (!int.TryParse(trimmed, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result3))
			{
				throw new McpToolException("Option \"" + option.SectionName + "\" requires an integer virtual-key code.");
			}
			return result3.ToString(CultureInfo.InvariantCulture);
		}
		case PluginConfigValueKind.Enumeration:
		{
			PluginConfigChoice pluginConfigChoice = option.Choices.FirstOrDefault((PluginConfigChoice choice) => string.Equals(choice.Value, trimmed, StringComparison.OrdinalIgnoreCase));
			if (pluginConfigChoice != null)
			{
				return pluginConfigChoice.Value;
			}
			PluginConfigChoice pluginConfigChoice2 = option.Choices.FirstOrDefault((PluginConfigChoice choice) => string.Equals(choice.Label, trimmed, StringComparison.OrdinalIgnoreCase));
			if (pluginConfigChoice2 != null)
			{
				return pluginConfigChoice2.Value;
			}
			string text = string.Join(", ", option.Choices.Select((PluginConfigChoice choice) => choice.Value));
			throw new McpToolException("Option \"" + option.SectionName + "\" accepts only: " + text);
		}
		default:
			if (trimmed.Length > 2048)
			{
				throw new McpToolException("Option \"" + option.SectionName + "\" text is too long (max 2048 characters).");
			}
			if (trimmed.Contains('\r') || trimmed.Contains('\n') || trimmed.Contains('\0'))
			{
				throw new McpToolException("Option \"" + option.SectionName + "\" does not support multi-line text.");
			}
			return trimmed;
		}
	}

	private static PluginSnapshot? ResolvePlugin(IReadOnlyList<PluginSnapshot> plugins, string selector)
	{
		string value = selector.Trim();
		return plugins.FirstOrDefault((PluginSnapshot item) => string.Equals(item.Id, value, StringComparison.OrdinalIgnoreCase)) ?? plugins.FirstOrDefault((PluginSnapshot item) => string.Equals(item.Name, value, StringComparison.OrdinalIgnoreCase)) ?? plugins.FirstOrDefault((PluginSnapshot item) => string.Equals(item.FileName, value, StringComparison.OrdinalIgnoreCase)) ?? plugins.FirstOrDefault((PluginSnapshot item) => string.Equals(Path.GetFileNameWithoutExtension(item.FileName), value, StringComparison.OrdinalIgnoreCase));
	}

	private static List<PluginSnapshot> ScanPlugins()
	{
		List<PluginSnapshot> list = new List<PluginSnapshot>();
		string pluginsDirectory = PluginsDirectory;
		if (!Directory.Exists(pluginsDirectory))
		{
			return list;
		}
		string[] directories = Directory.GetDirectories(pluginsDirectory);
		foreach (string text in directories)
		{
			try
			{
				string fileName = Path.GetFileName(text);
				string text2 = Directory.GetFiles(text, "*.dll").FirstOrDefault();
				string text3 = Directory.GetFiles(text, "*.dll.disabled").FirstOrDefault();
				string text4 = text2 ?? text3;
				if (text4 != null)
				{
					string configPath = Directory.GetFiles(text, "config.ini").FirstOrDefault() ?? Directory.GetFiles(text, "*.ini").FirstOrDefault();
					Dictionary<string, string> info = ReadGeneralInfo(configPath);
					FileInfo fileInfo = new FileInfo(text4);
					list.Add(new PluginSnapshot(fileName, text, GetInfo(info, "Name", fileName), GetInfo(info, "Developer", string.Empty), GetInfo(info, "Description", string.Empty), GetInfo(info, "Version", string.Empty), Path.GetFileName(text4), text4, text2 != null, IsOfficialFolder(fileName), configPath, fileInfo.Exists ? fileInfo.Length : 0, fileInfo.Exists ? fileInfo.LastWriteTime : DateTime.MinValue));
				}
			}
			catch (Exception)
			{
			}
		}
		return list.OrderBy<PluginSnapshot, string>((PluginSnapshot item) => item.Name, StringComparer.CurrentCultureIgnoreCase).ToList();
	}

	private static bool IsOfficialFolder(string folderName)
	{
		if (!string.Equals(folderName, "FuFuPlugin", StringComparison.OrdinalIgnoreCase))
		{
			return string.Equals(folderName, "YuanShen-UnlockerLite", StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}

	private static string GetInfo(IReadOnlyDictionary<string, string> info, string key, string fallback)
	{
		if (!info.TryGetValue(key, out string value) || string.IsNullOrWhiteSpace(value))
		{
			return fallback;
		}
		return value;
	}

	private static Dictionary<string, string> ReadGeneralInfo(string? configPath)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		if (string.IsNullOrWhiteSpace(configPath) || !File.Exists(configPath))
		{
			return dictionary;
		}
		try
		{
			bool flag = false;
			string[] array = File.ReadAllLines(configPath, Encoding.UTF8);
			for (int i = 0; i < array.Length; i++)
			{
				string text = array[i].Trim();
				if (text.Length == 0 || text.StartsWith(';') || text.StartsWith('#'))
				{
					continue;
				}
				if (text.StartsWith('[') && text.EndsWith(']'))
				{
					flag = text.Equals("[General]", StringComparison.OrdinalIgnoreCase);
				}
				else if (flag)
				{
					int num = text.IndexOf('=');
					if (num > 0)
					{
						dictionary[text.Substring(0, num).Trim()] = text.Substring(num + 1).Trim();
					}
				}
			}
		}
		catch (Exception)
		{
		}
		return dictionary;
	}
}
