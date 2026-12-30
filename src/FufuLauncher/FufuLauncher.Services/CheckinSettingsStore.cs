using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using FufuLauncher.Contracts.Services;
using FufuLauncher.Models;

namespace FufuLauncher.Services;

public sealed class CheckinSettingsStore(ILocalSettingsService settings)
{
	private const string AccountOptionsPrefix = "CheckinAccountOptions_";

	private const string AccountOrderKey = "CheckinAccountOrder";

	public async Task<bool> ReadBoolAsync(string key, bool defaultValue)
	{
		bool result;
		return bool.TryParse((await settings.ReadSettingAsync(key))?.ToString(), out result) ? result : defaultValue;
	}

	public async Task<CheckinOptions> LoadDefaultsAsync()
	{
		CheckinOptions checkinOptions = new CheckinOptions();
		CheckinOptions checkinOptions2 = checkinOptions;
		checkinOptions2.IsGameCheckinEnabled = await ReadBoolAsync("IsGameCheckinEnabled", defaultValue: true);
		CheckinOptions checkinOptions3 = checkinOptions;
		checkinOptions3.IsCommunityCheckinEnabled = await ReadBoolAsync("IsCommunityCheckinEnabled", defaultValue: true);
		CheckinOptions checkinOptions4 = checkinOptions;
		checkinOptions4.IsCloudGameCheckinEnabled = await ReadBoolAsync("IsCloudGameCheckinEnabled", defaultValue: false);
		CheckinOptions options = checkinOptions;
		foreach (MiyousheCheckinGame item in MiyousheCheckinGame.SupportedGames.Where((MiyousheCheckinGame g) => g.GameBiz != "hk4e_cn"))
		{
			Dictionary<string, bool> games = options.Games;
			string gameBiz = item.GameBiz;
			games[gameBiz] = await ReadBoolAsync(item.SettingKey, defaultValue: true);
		}
		return options;
	}

	public async Task<CheckinOptions?> LoadAccountAsync(string accountId)
	{
		CheckinOptions checkinOptions = await ReadJsonAsync<CheckinOptions>("CheckinAccountOptions_" + accountId);
		if (checkinOptions != null)
		{
			CheckinOptions checkinOptions2 = checkinOptions;
			if (checkinOptions2.Games == null)
			{
				checkinOptions2.Games = new Dictionary<string, bool>();
			}
		}
		return checkinOptions;
	}

	public Task SaveAccountAsync(string accountId, CheckinOptions options)
	{
		return settings.SaveSettingAsync("CheckinAccountOptions_" + accountId, JsonSerializer.Serialize(options));
	}

	public async Task<List<string>> LoadOrderAsync()
	{
		return (await ReadJsonAsync<List<string>>("CheckinAccountOrder")) ?? new List<string>();
	}

	public Task<bool> SaveOrderAsync(IEnumerable<string> accountIds)
	{
		return settings.TrySaveSettingAsync("CheckinAccountOrder", JsonSerializer.Serialize(accountIds.ToList()));
	}

	public static List<T> ApplyOrder<T>(IEnumerable<T> accounts, IReadOnlyList<string> order, Func<T, string> getId)
	{
		Dictionary<string, int> positions = new Dictionary<string, int>();
		for (int i = 0; i < order.Count; i++)
		{
			if (!string.IsNullOrEmpty(order[i]))
			{
				positions.TryAdd(order[i], i);
			}
		}
		return accounts.OrderBy((T a) => positions.GetValueOrDefault(getId(a), int.MaxValue)).ToList();
	}

	private async Task<T?> ReadJsonAsync<T>(string key) where T : class
	{
		object obj = await settings.ReadSettingAsync(key);
		if (obj == null)
		{
			return null;
		}
		try
		{
			return JsonSerializer.Deserialize<T>(obj.ToString() ?? "null");
		}
		catch (JsonException)
		{
			return null;
		}
	}
}
