using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using FufuLauncher.Helpers;
using FufuLauncher.Models;

namespace MihoyoBBS;

public abstract class GameCheckin
{
	protected readonly string GameId;

	protected readonly string GameName;

	protected readonly string ActId;

	protected readonly string PlayerName;

	protected HttpClient HttpClient;

	protected Dictionary<string, string> Headers;

	protected List<RewardItem> CheckinRewards;

	protected static readonly string WebApi = "https://api-takumi.mihoyo.com";

	protected readonly string AccountInfoUrl = "https://api-takumi.mihoyo.com/binding/api/getUserGameRolesByCookie";

	protected readonly string CheckinRewardsUrl = "https://api-takumi.mihoyo.com/event/luna/home";

	protected readonly string IsSignUrl = "https://api-takumi.mihoyo.com/event/luna/info";

	protected readonly string SignUrl = "https://api-takumi.mihoyo.com/event/luna/sign";

	protected readonly string ResignInfoUrl = "https://api-takumi.mihoyo.com/event/luna/resign_info";

	protected readonly string ResignUrl = "https://api-takumi.mihoyo.com/event/luna/resign";

	public static string LastApiError { get; set; } = string.Empty;

	public static int LastSignDays { get; set; } = 0;

	public static string LastRewardItem { get; set; } = "Status_None".GetLocalized();

	public List<AccountItem> AccountList { get; protected set; } = new List<AccountItem>();

	protected GameCheckin(string gameId, string gameName, string actId, string playerName = "玩家")
	{
		GameId = gameId;
		GameName = gameName;
		ActId = actId;
		PlayerName = playerName;
		HttpClient = new HttpClient(new HttpClientHandler
		{
			AutomaticDecompression = (DecompressionMethods.GZip | DecompressionMethods.Deflate)
		});
		HttpClient.Timeout = TimeSpan.FromSeconds(30.0);
	}

	public async Task<CheckinCalendarData> GetCheckinCalendarAsync()
	{
		_ = 1;
		try
		{
			string requestUri = CheckinRewardsUrl + "?act_id=" + ActId + "&lang=zh-cn";
			using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, requestUri);
			AddHeadersToRequest(request);
			ApiResponse<CheckinCalendarData> apiResponse = JsonSerializer.Deserialize<ApiResponse<CheckinCalendarData>>(await (await HttpClient.SendAsync(request).ConfigureAwait(continueOnCapturedContext: false)).Content.ReadAsStringAsync().ConfigureAwait(continueOnCapturedContext: false));
			if (apiResponse != null && apiResponse.RetCode == 0)
			{
				return apiResponse.Data;
			}
		}
		catch (Exception ex)
		{
			LastApiError = string.Format("Checkin_GetCalendarException".GetLocalized(), ex.Message);
		}
		return null;
	}

	protected virtual void SetHeaders(Config config)
	{
		string value = (string.IsNullOrEmpty(config.Device.Id) ? Tools.GetDeviceId(config.Account.Cookie) : config.Device.Id);
		string text = Tools.TidyCookie(config.Account.Cookie);
		(from s in text.Split(';')
			select s.Trim() into s
			where !string.IsNullOrEmpty(s)
			select s).ToList().Any((string p) => p.StartsWith("cookie_token="));
		string userAgent = Tools.GetUserAgent(config.Games.Cn.UserAgent);
		Headers = new Dictionary<string, string>
		{
			["Accept"] = "application/json, text/plain, */*",
			["DS"] = Tools.GetDs(),
			["x-rpc-channel"] = "miyousheluodi",
			["Origin"] = "https://act.mihoyo.com",
			["x-rpc-app_version"] = "2.93.1",
			["x-rpc-client_type"] = "5",
			["Referer"] = "https://act.mihoyo.com/",
			["Accept-Encoding"] = "gzip, deflate",
			["Accept-Language"] = "zh-CN,en-US;q=0.8",
			["X-Requested-With"] = "com.mihoyo.hyperion",
			["Cookie"] = text,
			["x-rpc-device_id"] = value,
			["User-Agent"] = userAgent,
			["x-rpc-signgame"] = "hk4e"
		};
	}

	public virtual async Task InitializeAsync(Config config)
	{
		SetHeaders(config);
		Task<List<AccountItem>> accountListAsync = GetAccountListAsync(config);
		Task<List<RewardItem>> rewardsTask = GetCheckinRewardsAsync();
		AccountList = await accountListAsync.ConfigureAwait(continueOnCapturedContext: false);
		List<AccountItem> accountList = AccountList;
		if (accountList != null && accountList.Count > 0)
		{
			CheckinRewards = await rewardsTask.ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	protected async Task<List<AccountItem>> GetAccountListAsync(Config config)
	{
		_ = 1;
		try
		{
			string requestUri = AccountInfoUrl + "?game_biz=" + GameId;
			using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, requestUri);
			AddHeadersToRequest(request);
			ApiResponse<AccountInfoData> apiResponse = JsonSerializer.Deserialize<ApiResponse<AccountInfoData>>(await (await HttpClient.SendAsync(request).ConfigureAwait(continueOnCapturedContext: false)).Content.ReadAsStringAsync().ConfigureAwait(continueOnCapturedContext: false));
			if (apiResponse != null)
			{
				if (apiResponse.RetCode == 0 && apiResponse.Data?.List != null)
				{
					return apiResponse.Data.List;
				}
				LastApiError = apiResponse.Message ?? "";
			}
			else
			{
				LastApiError = "Checkin_ParseResponseDataFailed".GetLocalized();
			}
		}
		catch (Exception ex)
		{
			LastApiError = string.Format("Checkin_NetworkRequestException".GetLocalized(), ex.Message);
		}
		return new List<AccountItem>();
	}

	protected async Task<List<RewardItem>> GetCheckinRewardsAsync()
	{
		int maxRetry = 3;
		for (int i = 0; i < maxRetry; i++)
		{
			try
			{
				string requestUri = CheckinRewardsUrl + "?lang=zh-cn&act_id=" + ActId;
				using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, requestUri);
				AddHeadersToRequest(request);
				ApiResponse<CheckinRewardsData> apiResponse = JsonSerializer.Deserialize<ApiResponse<CheckinRewardsData>>(await (await HttpClient.SendAsync(request).ConfigureAwait(continueOnCapturedContext: false)).Content.ReadAsStringAsync().ConfigureAwait(continueOnCapturedContext: false));
				if (apiResponse != null && apiResponse.RetCode == 0 && apiResponse.Data?.Awards != null)
				{
					return apiResponse.Data.Awards;
				}
			}
			catch (Exception)
			{
			}
			await Task.Delay(1500);
		}
		return new List<RewardItem>();
	}

	public async Task<IsSignData> IsSignAsync(string region, string uid, bool update = false)
	{
		_ = 1;
		try
		{
			string requestUri = $"{IsSignUrl}?lang=zh-cn&act_id={ActId}&region={region}&uid={uid}";
			using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, requestUri);
			AddHeadersToRequest(request);
			using HttpResponseMessage response = await HttpClient.SendAsync(request);
			response.EnsureSuccessStatusCode();
			ApiResponse<IsSignData> apiResponse = JsonSerializer.Deserialize<ApiResponse<IsSignData>>(await response.Content.ReadAsStringAsync());
			if (apiResponse != null)
			{
				if (apiResponse.RetCode == 0 && apiResponse.Data != null)
				{
					return apiResponse.Data;
				}
				LastApiError = apiResponse.Message ?? "";
			}
			else
			{
				LastApiError = "Checkin_ParseSignStatusFailed".GetLocalized();
			}
			return null;
		}
		catch (Exception ex)
		{
			LastApiError = string.Format("Checkin_RequestSignStatusException".GetLocalized(), ex.Message);
			return null;
		}
	}

	public async Task<CheckinResignInfo?> GetResignInfoAsync(string region, string uid)
	{
		_ = 1;
		try
		{
			string requestUri = $"{ResignInfoUrl}?lang=zh-cn&act_id={ActId}&region={region}&uid={uid}";
			using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, requestUri);
			AddHeadersToRequest(request);
			ApiResponse<CheckinResignInfo> apiResponse = JsonSerializer.Deserialize<ApiResponse<CheckinResignInfo>>(await (await HttpClient.SendAsync(request).ConfigureAwait(continueOnCapturedContext: false)).Content.ReadAsStringAsync().ConfigureAwait(continueOnCapturedContext: false));
			if (apiResponse != null && apiResponse.RetCode == 0 && apiResponse.Data != null)
			{
				return apiResponse.Data;
			}
			LastApiError = apiResponse?.Message ?? "Checkin_ResignQueryFailed".GetLocalized();
		}
		catch (Exception ex)
		{
			LastApiError = string.Format("Checkin_ResignQueryFailed".GetLocalized(), ex.Message);
		}
		return null;
	}

	public async Task<(bool success, string message, int retcode)> ResignAsync(string region, string uid)
	{
		_ = 1;
		try
		{
			string content = JsonSerializer.Serialize(new
			{
				act_id = ActId,
				region = region,
				uid = uid
			});
			using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, ResignUrl);
			foreach (KeyValuePair<string, string> header in Headers)
			{
				AddHeaderToRequest(request, header.Key, header.Value);
			}
			request.Content = new StringContent(content, Encoding.UTF8, "application/json");
			ApiResponse<SignResponseData> apiResponse = JsonSerializer.Deserialize<ApiResponse<SignResponseData>>(await (await HttpClient.SendAsync(request).ConfigureAwait(continueOnCapturedContext: false)).Content.ReadAsStringAsync().ConfigureAwait(continueOnCapturedContext: false));
			if (apiResponse == null)
			{
				return (success: false, message: "Checkin_ParseResultFailed".GetLocalized(), retcode: -1);
			}
			if (apiResponse.RetCode == 0)
			{
				return (success: true, message: "Checkin_ResignSuccess".GetLocalized(), retcode: 0);
			}
			return (success: false, message: apiResponse.Message, retcode: apiResponse.RetCode);
		}
		catch (Exception ex)
		{
			return (success: false, message: ex.Message, retcode: -1);
		}
	}

	protected async Task<HttpResponseMessage> CheckIn(AccountItem account)
	{
		Dictionary<string, string> header = new Dictionary<string, string>(Headers);
		int retries = 3;
		HttpResponseMessage result = null;
		for (int i = 1; i <= retries + 1; i++)
		{
			_ = i;
			_ = 1;
			try
			{
				string content = JsonSerializer.Serialize(new
				{
					act_id = ActId,
					region = account.Region,
					uid = account.GameUid
				});
				using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, SignUrl);
				foreach (KeyValuePair<string, string> item in header)
				{
					AddHeaderToRequest(request, item.Key, item.Value);
				}
				request.Content = new StringContent(content, Encoding.UTF8, "application/json");
				result = await HttpClient.SendAsync(request);
				if (result.StatusCode == HttpStatusCode.TooManyRequests)
				{
					await Task.Delay(10000);
					continue;
				}
				ApiResponse<SignResponseData> apiResponse = JsonSerializer.Deserialize<ApiResponse<SignResponseData>>(await result.Content.ReadAsStringAsync());
				if (apiResponse != null && apiResponse.RetCode == 0 && apiResponse.Data != null && apiResponse.Data.Success == 1 && i <= retries)
				{
					await Task.Delay(new Random().Next(6000, 15000));
					continue;
				}
			}
			catch (Exception)
			{
				return null;
			}
			break;
		}
		return result;
	}

	public async Task<string> SignAccountAsync(Config config, string targetUid = null, HashSet<string> disabledUids = null)
	{
		LastApiError = string.Empty;
		string returnData = GameName + ": ";
		if (AccountList == null || AccountList.Count == 0)
		{
			returnData += "Checkin_NoBoundAccount".GetLocalized();
			if (!string.IsNullOrEmpty(LastApiError))
			{
				returnData += string.Format("Checkin_Reason".GetLocalized(), LastApiError);
			}
			return returnData;
		}
		List<AccountItem> activeAccounts = (from a in AccountList
			where disabledUids == null || !disabledUids.Contains(a.GameUid)
			where string.IsNullOrEmpty(targetUid) || a.GameUid == targetUid
			select a).ToList();
		bool isFirstActive = true;
		foreach (AccountItem account in AccountList)
		{
			if ((disabledUids != null && disabledUids.Contains(account.GameUid)) || (!string.IsNullOrEmpty(targetUid) && account.GameUid != targetUid))
			{
				continue;
			}
			if (!isFirstActive)
			{
				await Task.Delay(new Random().Next(2000, 8000));
			}
			else
			{
				isFirstActive = false;
			}
			IsSignData isSignData = await IsSignAsync(account.Region, account.GameUid);
			if (isSignData == null || (isSignData != null && !isSignData.FirstBind && !isSignData.IsSign.HasValue))
			{
				returnData = returnData + "\n" + account.Nickname + "Checkin_GetInfoFailed".GetLocalized();
				if (!string.IsNullOrEmpty(LastApiError))
				{
					returnData += string.Format("Checkin_Detail".GetLocalized(), LastApiError);
				}
				continue;
			}
			if (isSignData.FirstBind)
			{
				returnData = returnData + "\n" + account.Nickname + "Checkin_FirstBindWarning".GetLocalized();
				continue;
			}
			int signDays = isSignData.TotalSignDay - 1;
			if (isSignData.IsSign == true)
			{
				if (CheckinRewards != null && CheckinRewards.Count > signDays)
				{
					returnData = returnData + "\n" + account.Nickname + "Checkin_AlreadySignedToday".GetLocalized();
					returnData = returnData + "\n" + string.Format("Checkin_TodayReward".GetLocalized(), Tools.GetItem(CheckinRewards[signDays]));
					signDays++;
				}
				else
				{
					returnData = returnData + "\n" + account.Nickname + "Checkin_AlreadySignedToday".GetLocalized();
					signDays++;
				}
			}
			else
			{
				if (activeAccounts.Count > 1)
				{
					await Task.Delay(new Random().Next(2000, 8000));
				}
				HttpResponseMessage httpResponseMessage = await CheckIn(account);
				if (httpResponseMessage == null)
				{
					returnData = returnData + "\n" + account.Nickname + "Checkin_SignRequestFailed".GetLocalized();
					if (!string.IsNullOrEmpty(LastApiError))
					{
						returnData += string.Format("Checkin_Detail".GetLocalized(), LastApiError);
					}
					continue;
				}
				if (httpResponseMessage.StatusCode == HttpStatusCode.TooManyRequests)
				{
					returnData = returnData + "\n" + account.Nickname + "Checkin_SignRateLimited".GetLocalized();
					continue;
				}
				ApiResponse<SignResponseData> apiResponse = JsonSerializer.Deserialize<ApiResponse<SignResponseData>>(await httpResponseMessage.Content.ReadAsStringAsync());
				if (apiResponse == null)
				{
					returnData = returnData + "\n" + account.Nickname + "Checkin_ParseResultFailed".GetLocalized();
					continue;
				}
				if (apiResponse.RetCode == 0 && apiResponse.Data != null && apiResponse.Data.Success == 0)
				{
					int num = ((signDays != 0) ? (signDays + 1) : 0);
					if (CheckinRewards != null && CheckinRewards.Count > num)
					{
						returnData = returnData + "\n" + account.Nickname + "Checkin_SignSuccess".GetLocalized();
						returnData = returnData + "\n" + string.Format("Checkin_RewardIs".GetLocalized(), Tools.GetItem(CheckinRewards[num]));
						signDays += 2;
					}
					else
					{
						returnData = returnData + "\n" + account.Nickname + "Checkin_SignSuccess".GetLocalized();
						signDays += 2;
					}
				}
				else
				{
					if (apiResponse.RetCode != -5003)
					{
						returnData = returnData + "\n" + account.Nickname + string.Format("Checkin_SignFailedApi".GetLocalized(), apiResponse.Message);
						continue;
					}
					if (CheckinRewards != null && CheckinRewards.Count > signDays)
					{
						returnData = returnData + "\n" + account.Nickname + "Checkin_AlreadySignedToday".GetLocalized();
						returnData = returnData + "\n" + string.Format("Checkin_RewardIs".GetLocalized(), Tools.GetItem(CheckinRewards[signDays]));
					}
				}
			}
			returnData = returnData + "\n" + account.Nickname + string.Format("Checkin_SignedDays".GetLocalized(), signDays);
			LastSignDays = signDays;
			if (CheckinRewards != null && CheckinRewards.Count > signDays - 1)
			{
				LastRewardItem = Tools.GetItem(CheckinRewards[signDays - 1]);
				returnData = returnData + "\n" + string.Format("Checkin_RewardIs".GetLocalized(), LastRewardItem);
			}
		}
		return returnData;
	}

	private void AddHeadersToRequest(HttpRequestMessage request)
	{
		foreach (KeyValuePair<string, string> header in Headers)
		{
			AddHeaderToRequest(request, header.Key, header.Value);
		}
	}

	private void AddHeaderToRequest(HttpRequestMessage request, string key, string value)
	{
		if (!string.IsNullOrEmpty(value))
		{
			switch (key.ToLower())
			{
			case "cookie":
				request.Headers.Add("Cookie", value);
				break;
			case "user-agent":
				request.Headers.UserAgent.ParseAdd(value);
				break;
			case "referer":
				request.Headers.Referrer = new Uri(value);
				break;
			case "accept-encoding":
			case "accept-language":
				request.Headers.TryAddWithoutValidation(key, value);
				break;
			default:
				request.Headers.Add(key, value);
				break;
			}
		}
	}
}
