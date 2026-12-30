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
using MihoyoBBS;

namespace FufuLauncher.Services;

public class HoyolabCheckinService
{
	private HttpClient _httpClient;

	private Dictionary<string, string> _headers;

	private List<OsRewardItem> _checkinRewards;

	public string BaseApi { get; set; } = "https://sg-hk4e-api.hoyoverse.com";

	public string ActId { get; set; } = "e202102251931481";

	public string GameBiz { get; set; } = "hk4e_global";

	public static string LastApiError { get; set; } = string.Empty;

	public static int LastSignDays { get; set; } = 0;

	public static string LastRewardItem { get; set; } = "Status_None".GetLocalized();

	public List<OsAccountItem> AccountList { get; private set; } = new List<OsAccountItem>();

	public HoyolabCheckinService()
	{
		_httpClient = new HttpClient(new HttpClientHandler
		{
			AutomaticDecompression = (DecompressionMethods.GZip | DecompressionMethods.Deflate)
		});
		_httpClient.Timeout = TimeSpan.FromSeconds(30.0);
	}

	private void SetHeaders(string cookie)
	{
		string value = Guid.NewGuid().ToString("N");
		_headers = new Dictionary<string, string>
		{
			["Accept"] = "application/json, text/plain, */*",
			["Origin"] = "https://act.hoyolab.com",
			["x-rpc-app_version"] = "2.54.0",
			["x-rpc-client_type"] = "5",
			["x-rpc-language"] = "zh-cn",
			["Referer"] = "https://act.hoyolab.com/",
			["Accept-Encoding"] = "gzip, deflate",
			["Accept-Language"] = "zh-CN,en-US;q=0.8",
			["Cookie"] = cookie,
			["x-rpc-device_id"] = value,
			["x-rpc-game_biz"] = GameBiz,
			["X-Requested-With"] = "com.mihoyo.hoyolab",
			["User-Agent"] = "Mozilla/5.0 (Linux; Android 13; Pixel 5) AppleWebKit/537.36 (KHTML, like Gecko) Version/4.0 Chrome/118.0.0.0 Mobile Safari/537.36 miHoYoBBSOversea/2.54.0"
		};
	}

	private void AddHeaders(HttpRequestMessage request)
	{
		foreach (KeyValuePair<string, string> header in _headers)
		{
			AddHeader(request, header.Key, header.Value);
		}
	}

	private void AddHeader(HttpRequestMessage request, string key, string value)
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

	public async Task InitializeAsync(string cookie, List<OsAccountItem>? fallbackAccounts = null)
	{
		LastApiError = string.Empty;
		SetHeaders(cookie);
		AccountList = await GetAccountListAsync();
		if (AccountList.Count == 0 && fallbackAccounts != null && fallbackAccounts.Count > 0)
		{
			AccountList = fallbackAccounts;
		}
		if (AccountList.Count > 0)
		{
			_checkinRewards = await GetCheckinRewardsAsync();
		}
	}

	private async Task<List<OsAccountItem>> GetAccountListAsync()
	{
		_ = 1;
		try
		{
			string text = "game_biz=" + GameBiz;
			string requestUri = "https://api-account-os.hoyolab.com/binding/api/getUserGameRolesByCookieToken?" + text;
			using HttpRequestMessage req = new HttpRequestMessage(HttpMethod.Get, requestUri);
			AddHeaders(req);
			OsApiResponse<OsAccountInfoData> osApiResponse = JsonSerializer.Deserialize<OsApiResponse<OsAccountInfoData>>(await (await _httpClient.SendAsync(req)).Content.ReadAsStringAsync());
			if (osApiResponse != null && osApiResponse.RetCode == 0 && osApiResponse.Data?.List != null)
			{
				return osApiResponse.Data.List;
			}
			LastApiError = osApiResponse?.Message ?? "Checkin_ParseAccountListFailed".GetLocalized();
		}
		catch (Exception ex)
		{
			LastApiError = string.Format("Checkin_GetAccountListException".GetLocalized(), ex.Message);
		}
		return new List<OsAccountItem>();
	}

	private async Task<List<OsRewardItem>> GetCheckinRewardsAsync()
	{
		for (int i = 0; i < 3; i++)
		{
			try
			{
				string text = "act_id=" + ActId + "&lang=zh-cn";
				string requestUri = BaseApi + "/event/sol/home?" + text;
				using HttpRequestMessage req = new HttpRequestMessage(HttpMethod.Get, requestUri);
				AddHeaders(req);
				OsApiResponse<OsCheckinRewardsData> osApiResponse = JsonSerializer.Deserialize<OsApiResponse<OsCheckinRewardsData>>(await (await _httpClient.SendAsync(req)).Content.ReadAsStringAsync());
				if (osApiResponse != null && osApiResponse.RetCode == 0 && osApiResponse.Data?.Awards != null)
				{
					return osApiResponse.Data.Awards;
				}
			}
			catch
			{
			}
			await Task.Delay(5000);
		}
		return new List<OsRewardItem>();
	}

	public async Task<CheckinCalendarData?> GetCheckinCalendarAsync()
	{
		_ = 1;
		try
		{
			string text = "act_id=" + ActId + "&lang=zh-cn";
			string requestUri = BaseApi + "/event/sol/home?" + text;
			using HttpRequestMessage req = new HttpRequestMessage(HttpMethod.Get, requestUri);
			AddHeaders(req);
			OsApiResponse<OsCheckinCalendarData> osApiResponse = JsonSerializer.Deserialize<OsApiResponse<OsCheckinCalendarData>>(await (await _httpClient.SendAsync(req)).Content.ReadAsStringAsync());
			if (osApiResponse != null && osApiResponse.RetCode == 0 && osApiResponse.Data != null)
			{
				return new CheckinCalendarData
				{
					Month = osApiResponse.Data.Month,
					Awards = (osApiResponse.Data.Awards?.Select((OsRewardItem a) => new CalendarRewardItem
					{
						Icon = a.Icon,
						Name = a.Name,
						Count = a.Count
					}).ToList() ?? new List<CalendarRewardItem>())
				};
			}
			LastApiError = osApiResponse?.Message ?? "Checkin_GetCalendarException".GetLocalized();
		}
		catch (Exception ex)
		{
			LastApiError = string.Format("Checkin_GetCalendarException".GetLocalized(), ex.Message);
		}
		return null;
	}

	public async Task<CheckinResignInfo?> GetResignInfoAsync(string region, string uid)
	{
		_ = 1;
		try
		{
			string text = $"act_id={ActId}&lang=zh-cn&region={region}&uid={uid}";
			string requestUri = BaseApi + "/event/sol/resign_info?" + text;
			using HttpRequestMessage req = new HttpRequestMessage(HttpMethod.Get, requestUri);
			AddHeaders(req);
			OsApiResponse<CheckinResignInfo> osApiResponse = JsonSerializer.Deserialize<OsApiResponse<CheckinResignInfo>>(await (await _httpClient.SendAsync(req)).Content.ReadAsStringAsync());
			if (osApiResponse != null && osApiResponse.RetCode == 0 && osApiResponse.Data != null)
			{
				return osApiResponse.Data;
			}
			LastApiError = osApiResponse?.Message ?? "Checkin_ResignQueryFailed".GetLocalized();
		}
		catch (Exception ex)
		{
			LastApiError = string.Format("Checkin_ResignQueryFailed".GetLocalized(), ex.Message);
		}
		return null;
	}

	public async Task<(bool success, string message)> ResignAsync(string region, string uid)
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
			using HttpRequestMessage req = new HttpRequestMessage(HttpMethod.Post, BaseApi + "/event/sol/resign?lang=zh-cn?lang=zh-cn");
			foreach (KeyValuePair<string, string> header in _headers)
			{
				AddHeader(req, header.Key, header.Value);
			}
			req.Content = new StringContent(content, Encoding.UTF8, "application/json");
			OsApiResponse<OsSignResponseData> osApiResponse = JsonSerializer.Deserialize<OsApiResponse<OsSignResponseData>>(await (await _httpClient.SendAsync(req)).Content.ReadAsStringAsync());
			if (osApiResponse == null)
			{
				return (success: false, message: "Checkin_ParseResultFailed".GetLocalized());
			}
			if (osApiResponse.RetCode == 0 && osApiResponse.Data?.Code == "ok")
			{
				return (success: true, message: "Checkin_ResignSuccess".GetLocalized());
			}
			return (success: false, message: osApiResponse.RetCode switch
			{
				-5003 => "Checkin_AlreadySignedToday".GetLocalized(), 
				-5005 => "Checkin_ResignLimitExceeded".GetLocalized(), 
				-5007 => "Checkin_ResignNotSigned".GetLocalized(), 
				-5008 => "Checkin_ResignNoDate".GetLocalized(), 
				-5014 => "Checkin_ResignInsufficientCoin".GetLocalized(), 
				_ => string.Format("Checkin_ResignFailed".GetLocalized(), osApiResponse.RetCode, osApiResponse.Message), 
			});
		}
		catch (Exception ex)
		{
			return (success: false, message: string.Format("Checkin_ResignFailed".GetLocalized(), "Common_Exception".GetLocalized(), ex.Message));
		}
	}

	public async Task<OsIsSignData> IsSignAsync(string region, string uid)
	{
		_ = 1;
		try
		{
			string text = $"act_id={ActId}&lang=zh-cn&region={region}&uid={uid}";
			string requestUri = BaseApi + "/event/sol/info?" + text;
			using HttpRequestMessage req = new HttpRequestMessage(HttpMethod.Get, requestUri);
			AddHeaders(req);
			using HttpResponseMessage resp = await _httpClient.SendAsync(req);
			resp.EnsureSuccessStatusCode();
			OsApiResponse<OsIsSignData> osApiResponse = JsonSerializer.Deserialize<OsApiResponse<OsIsSignData>>(await resp.Content.ReadAsStringAsync());
			if (osApiResponse != null && osApiResponse.RetCode == 0 && osApiResponse.Data != null)
			{
				return osApiResponse.Data;
			}
			LastApiError = osApiResponse?.Message ?? "Checkin_ParseSignStatusFailed".GetLocalized();
		}
		catch (Exception ex)
		{
			LastApiError = string.Format("Checkin_RequestSignStatusException".GetLocalized(), ex.Message);
		}
		return null;
	}

	private async Task<HttpResponseMessage> DoSignAsync(OsAccountItem account)
	{
		Dictionary<string, string> headers = new Dictionary<string, string>(_headers);
		for (int i = 1; i <= 4; i++)
		{
			try
			{
				string content = JsonSerializer.Serialize(new
				{
					act_id = ActId,
					region = account.Region,
					uid = account.GameUid
				});
				using HttpRequestMessage req = new HttpRequestMessage(HttpMethod.Post, BaseApi + "/event/sol/sign");
				foreach (KeyValuePair<string, string> item in headers)
				{
					AddHeader(req, item.Key, item.Value);
				}
				req.Content = new StringContent(content, Encoding.UTF8, "application/json");
				HttpResponseMessage httpResponseMessage = await _httpClient.SendAsync(req);
				if (httpResponseMessage.StatusCode != HttpStatusCode.TooManyRequests)
				{
					return httpResponseMessage;
				}
				await Task.Delay(10000);
			}
			catch
			{
				return null;
			}
		}
		return null;
	}

	public async Task<string> SignAccountAsync(string cookie, HashSet<string> disabledUids = null)
	{
		return (await SignAccountWithResultAsync(cookie, disabledUids)).Message;
	}

	public async Task<HoyolabSignResult> SignAccountWithResultAsync(string cookie, HashSet<string> disabledUids = null, string targetUid = null)
	{
		LastApiError = string.Empty;
		string message = "HoYoLAB: ";
		HoyolabSignResult signResult = new HoyolabSignResult();
		if (AccountList.Count == 0)
		{
			message += "Checkin_NoBoundAccount".GetLocalized();
			if (!string.IsNullOrEmpty(LastApiError))
			{
				message += string.Format("Checkin_Reason".GetLocalized(), LastApiError);
			}
			signResult.FailCount++;
			signResult.Message = message;
			return signResult;
		}
		foreach (OsAccountItem account in AccountList)
		{
			if (disabledUids != null && disabledUids.Contains(account.GameUid))
			{
				signResult.SkippedCount++;
				continue;
			}
			if (!string.IsNullOrWhiteSpace(targetUid) && account.GameUid != targetUid)
			{
				signResult.SkippedCount++;
				continue;
			}
			await Task.Delay(new Random().Next(2000, 8000));
			OsIsSignData osIsSignData = await IsSignAsync(account.Region, account.GameUid);
			if (osIsSignData == null || (osIsSignData != null && !osIsSignData.FirstBind && !osIsSignData.IsSign.HasValue))
			{
				message = message + "\n" + account.Nickname + "Checkin_GetInfoFailed".GetLocalized();
				if (!string.IsNullOrEmpty(LastApiError))
				{
					message += string.Format("Checkin_Detail".GetLocalized(), LastApiError);
				}
				signResult.FailCount++;
				continue;
			}
			if (osIsSignData.FirstBind)
			{
				message = message + "\n" + account.Nickname + "Checkin_FirstBindWarning".GetLocalized();
				signResult.FailCount++;
				continue;
			}
			int signDays = osIsSignData.TotalSignDay;
			if (osIsSignData.IsSign == true)
			{
				message = message + "\n" + account.Nickname + "Checkin_AlreadySignedToday".GetLocalized();
				int num = signDays - 1;
				if (_checkinRewards != null && num >= 0 && num < _checkinRewards.Count)
				{
					message = message + "\n" + string.Format("Checkin_TodayReward".GetLocalized(), FormatItem(_checkinRewards[num]));
				}
			}
			else
			{
				await Task.Delay(new Random().Next(2000, 8000));
				HttpResponseMessage httpResponseMessage = await DoSignAsync(account);
				if (httpResponseMessage == null)
				{
					message = message + "\n" + account.Nickname + "Checkin_SignRequestFailed".GetLocalized();
					if (!string.IsNullOrEmpty(LastApiError))
					{
						message += string.Format("Checkin_Detail".GetLocalized(), LastApiError);
					}
					signResult.FailCount++;
					continue;
				}
				if (httpResponseMessage.StatusCode == HttpStatusCode.TooManyRequests)
				{
					message = message + "\n" + account.Nickname + "Checkin_SignRateLimited".GetLocalized();
					signResult.FailCount++;
					continue;
				}
				OsApiResponse<OsSignResponseData> osApiResponse = JsonSerializer.Deserialize<OsApiResponse<OsSignResponseData>>(await httpResponseMessage.Content.ReadAsStringAsync());
				if (osApiResponse == null)
				{
					message = message + "\n" + account.Nickname + "Checkin_ParseResultFailed".GetLocalized();
					signResult.FailCount++;
					continue;
				}
				if (osApiResponse.RetCode == 0 && osApiResponse.Data?.Code == "ok")
				{
					signResult.NewlySignedCount++;
					signDays++;
					message = message + "\n" + account.Nickname + "Checkin_SignSuccess".GetLocalized();
				}
				else
				{
					if (osApiResponse.RetCode != -5003)
					{
						message = message + "\n" + account.Nickname + string.Format("Checkin_SignFailedApi".GetLocalized(), osApiResponse.Message);
						signResult.FailCount++;
						continue;
					}
					message = message + "\n" + account.Nickname + "Checkin_AlreadySignedToday".GetLocalized();
				}
			}
			signResult.SuccessCount++;
			message = message + "\n" + account.Nickname + string.Format("Checkin_SignedDays".GetLocalized(), signDays);
			LastSignDays = signDays;
			int num2 = signDays - 1;
			if (_checkinRewards != null && num2 >= 0 && num2 < _checkinRewards.Count)
			{
				LastRewardItem = FormatItem(_checkinRewards[num2]);
				message = message + "\n" + string.Format("Checkin_RewardIs".GetLocalized(), LastRewardItem);
			}
		}
		if (signResult.SuccessCount == 0 && signResult.FailCount == 0)
		{
			message = message + "\n" + "Checkin_NoAccountToSign".GetLocalized();
		}
		signResult.Success = signResult.SuccessCount > 0 && signResult.FailCount == 0;
		signResult.Message = message;
		return signResult;
	}

	private string FormatItem(OsRewardItem item)
	{
		return $"「{item.Name}」x{item.Count}";
	}
}
