using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Web;
using FufuLauncher.Contracts.Services;
using FufuLauncher.Helpers;
using FufuLauncher.Models;
using FufuLauncher.Models.MiHoYo;

namespace FufuLauncher.Services;

public class GachaService
{
	private const string Lk2Salt = "sidQFEglajEz7FA0Aj7HQPV88zpf17SO";

	private const string AppVersion = "2.95.1";

	private readonly HttpClient _httpClient;

	public static readonly Dictionary<string, string> GachaTypes = new Dictionary<string, string>
	{
		{ "301", "角色活动祈愿" },
		{ "302", "武器活动祈愿" },
		{ "200", "常驻祈愿" },
		{ "100", "新手祈愿" },
		{ "400", "角色活动祈愿" },
		{ "500", "集录祈愿" }
	};

	public GachaService()
		: this(new HttpClient(new HttpClientHandler
		{
			UseCookies = false
		}))
	{
	}

	public GachaService(HttpClient httpClient)
	{
		_httpClient = httpClient;
	}

	public async Task<GameRolesResponse> GetBoundRolesAsync(string cookie)
	{
		using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, "https://api-takumi.mihoyo.com/binding/api/getUserGameRolesByCookie?game_biz=hk4e_cn");
		request.Headers.TryAddWithoutValidation("Cookie", cookie);
		request.Headers.TryAddWithoutValidation("DS", CalculateDs("xV8v4Qu54lUKrEYFZkJhB8cuoh9NXmz9", Random.Shared.Next(100000, 200000).ToString(CultureInfo.InvariantCulture)));
		request.Headers.TryAddWithoutValidation("x-rpc-device_id", Guid.NewGuid().ToString("N"));
		request.Headers.TryAddWithoutValidation("x-rpc-client_type", "5");
		request.Headers.TryAddWithoutValidation("Referer", "https://act.mihoyo.com/");
		request.Headers.TryAddWithoutValidation("Origin", "https://act.mihoyo.com");
		request.Headers.TryAddWithoutValidation("User-Agent", "Mozilla/5.0 (Linux; Android 12; Unspecified Device) AppleWebKit/537.36 (KHTML, like Gecko) Version/4.0 Chrome/103.0.5060.129 Mobile Safari/537.36 miHoYoBBS/2.93.1");
		using HttpResponseMessage response = await _httpClient.SendAsync(request);
		response.EnsureSuccessStatusCode();
		return JsonSerializer.Deserialize<GameRolesResponse>(await response.Content.ReadAsStringAsync()) ?? throw new JsonException("Gacha_InvalidRoleBindingResponse".GetLocalized());
	}

	public Task<GachaLink> GenerateAuthKeyAsync(IReadOnlyDictionary<string, string> cookies, GameRoleInfo role)
	{
		string text = Read(new string[2] { "stoken_v2", "stoken" });
		string text2 = Read(new string[3] { "mid", "account_mid_v2", "ltmid_v2" });
		string text3 = Read(new string[6] { "stuid", "stuid_v2", "account_id", "account_id_v2", "ltuid", "ltuid_v2" });
		if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(text2) || string.IsNullOrEmpty(text3))
		{
			throw new GachaAuthKeyException("Gacha_AuthKey_IncompleteLogin".GetLocalized(), null, requiresReLogin: true);
		}
		return GenerateAuthKeyAsync(text, text2, text3, role);
		string Read(params string[] names)
		{
			string value;
			return names.Select((string name) => (!cookies.TryGetValue(name, out value)) ? null : value).FirstOrDefault((string value) => !string.IsNullOrWhiteSpace(value))?.Trim() ?? "";
		}
	}

	public async Task<GachaLink> GenerateAuthKeyAsync(string stoken, string mid, string stuid, GameRoleInfo role)
	{
		if (!GachaAccountResolver.IsSupportedRole(role))
		{
			throw new ArgumentException("Gacha_AuthKey_InvalidRole".GetLocalized(), "role");
		}
		if (string.IsNullOrWhiteSpace(stoken) || string.IsNullOrWhiteSpace(mid) || string.IsNullOrWhiteSpace(stuid))
		{
			throw new ArgumentException("Gacha_AuthKey_ReloginRequired".GetLocalized());
		}
		string content = JsonSerializer.Serialize(new
		{
			auth_appid = "webview_gacha",
			game_biz = role.game_biz,
			game_uid = long.Parse(role.game_uid, CultureInfo.InvariantCulture),
			region = role.region
		});
		using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "https://api-takumi.mihoyo.com/binding/api/genAuthKey");
		request.Content = new StringContent(content, Encoding.UTF8, "application/json");
		request.Headers.TryAddWithoutValidation("Cookie", $"stuid={stuid};stoken={stoken};mid={mid};");
		request.Headers.TryAddWithoutValidation("DS", CalculateLk2Ds());
		request.Headers.TryAddWithoutValidation("x-rpc-app_version", "2.95.1");
		request.Headers.TryAddWithoutValidation("x-rpc-client_type", "5");
		request.Headers.TryAddWithoutValidation("x-rpc-device_id", Guid.NewGuid().ToString("N"));
		request.Headers.TryAddWithoutValidation("Referer", "https://app.mihoyo.com");
		request.Headers.TryAddWithoutValidation("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) miHoYoBBS/2.95.1");
		using HttpResponseMessage response = await _httpClient.SendAsync(request);
		if (!response.IsSuccessStatusCode)
		{
			throw new GachaAuthKeyException(string.Format("Gacha_AuthKey_HttpError_Format".GetLocalized(), (int)response.StatusCode));
		}
		try
		{
			using JsonDocument jsonDocument = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
			JsonElement rootElement = jsonDocument.RootElement;
			if (rootElement.ValueKind != JsonValueKind.Object || !rootElement.TryGetProperty("retcode", out var value) || value.ValueKind != JsonValueKind.Number || !value.TryGetInt32(out var value2))
			{
				throw new GachaAuthKeyException("Gacha_AuthKey_InvalidResponse".GetLocalized());
			}
			switch (value2)
			{
			case -100:
				throw new GachaAuthKeyException("Gacha_AuthKey_Rejected".GetLocalized(), value2);
			default:
				throw new GachaAuthKeyException(string.Format("Gacha_AuthKey_GenFailed_Format".GetLocalized(), value2), value2);
			case 0:
			{
				if (!rootElement.TryGetProperty("data", out var value3) || value3.ValueKind != JsonValueKind.Object || !value3.TryGetProperty("authkey", out var value4) || value4.ValueKind != JsonValueKind.String || string.IsNullOrWhiteSpace(value4.GetString()) || !value3.TryGetProperty("authkey_ver", out var value5) || value5.ValueKind != JsonValueKind.Number || !value5.TryGetInt32(out var value6) || value6 <= 0 || !value3.TryGetProperty("sign_type", out var value7) || value7.ValueKind != JsonValueKind.Number || !value7.TryGetInt32(out var value8) || value8 <= 0)
				{
					throw new GachaAuthKeyException("Gacha_AuthKey_IncompleteData".GetLocalized());
				}
				return GachaUrlHelper.Parse("https://public-operation-hk4e.mihoyo.com/gacha_info/api/getGachaLog" + $"?authkey={Uri.EscapeDataString(value4.GetString())}&authkey_ver={value6}" + $"&sign_type={value8}&region={role.region}&lang=zh-cn") ?? throw new GachaAuthKeyException("Gacha_AuthKey_InvalidData".GetLocalized());
			}
			}
		}
		catch (JsonException)
		{
			throw new GachaAuthKeyException("Gacha_AuthKey_InvalidResponse".GetLocalized());
		}
	}

	private static string CalculateLk2Ds()
	{
		string chars = "abcdefghijklmnopqrstuvwxyz0123456789";
		string r = new string((from _ in Enumerable.Range(0, 6)
			select chars[Random.Shared.Next(chars.Length)]).ToArray());
		return CalculateDs("sidQFEglajEz7FA0Aj7HQPV88zpf17SO", r);
	}

	private static string CalculateDs(string salt, string r)
	{
		long value = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
		string value2 = Convert.ToHexString(MD5.HashData(Encoding.UTF8.GetBytes($"salt={salt}&t={value}&r={r}"))).ToLowerInvariant();
		return $"{value},{r},{value2}";
	}

	public string? ExtractBaseUrl(string fullUrl)
	{
		return GachaUrlHelper.Parse(fullUrl)?.ApiUrl;
	}

	public async Task<List<GachaLogItem>> FetchGachaLogAsync(string baseUrl, string gachaType, Action<int>? onPageFetched = null, long knownEndId = 0L, bool requireComplete = false, string? expectedRegion = null, string? expectedUid = null)
	{
		List<GachaLogItem> allItems = new List<GachaLogItem>();
		string observedUid = null;
		string endId = "0";
		int page = 1;
		bool reachedKnown = false;
		int[] retryDelays = new int[3] { 2000, 4000, 6000 };
		Uri uri = new Uri(baseUrl);
		NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(uri.Query);
		string[] array = new string[3] { "authkey", "authkey_ver", "sign_type" };
		NameValueCollection cleanQuery = HttpUtility.ParseQueryString(string.Empty);
		string[] allKeys = nameValueCollection.AllKeys;
		foreach (string text in allKeys)
		{
			if (((ReadOnlySpan<string>)array).Contains(text) || text == "region" || text == "lang")
			{
				cleanQuery[text] = nameValueCollection[text];
			}
		}
		bool gotData;
		bool reachedEnd;
		do
		{
			cleanQuery["gacha_type"] = gachaType;
			cleanQuery["page"] = page.ToString();
			cleanQuery["size"] = "20";
			cleanQuery["end_id"] = endId;
			string requestUrl = $"{uri.Scheme}://{uri.Host}{uri.AbsolutePath}?{cleanQuery}";
			gotData = false;
			reachedEnd = false;
			for (int retry = 0; retry < 3; retry++)
			{
				try
				{
					GachaLogResponse gachaLogResponse = JsonSerializer.Deserialize<GachaLogResponse>(await _httpClient.GetStringAsync(requestUrl));
					if (gachaLogResponse == null || gachaLogResponse.Retcode != 0)
					{
						if (requireComplete && gachaLogResponse != null && gachaLogResponse.Retcode == -100)
						{
							throw new GachaFetchException("Gacha_Fetch_LinkExpired".GetLocalized(), -100);
						}
						if (retry < 2)
						{
							await Task.Delay(retryDelays[retry]);
							continue;
						}
						if (requireComplete)
						{
							throw new GachaFetchException(string.Format("Gacha_Fetch_ErrorCode_Format".GetLocalized(), gachaLogResponse?.Retcode), gachaLogResponse?.Retcode);
						}
						break;
					}
					if (requireComplete)
					{
						ValidateIdentity(gachaLogResponse.Data, expectedRegion, expectedUid, ref observedUid);
					}
					if (gachaLogResponse?.Data?.List == null || gachaLogResponse.Data.List.Count == 0)
					{
						reachedEnd = true;
					}
					else if (knownEndId > 0)
					{
						bool reachedBoundary = false;
						foreach (GachaLogItem item in gachaLogResponse.Data.List)
						{
							if (long.TryParse(item.Id, out var result) && result <= knownEndId)
							{
								reachedBoundary = true;
								break;
							}
							allItems.Add(item);
						}
						endId = gachaLogResponse.Data.List.Last().Id;
						onPageFetched?.Invoke(allItems.Count);
						await Task.Delay(500);
						if (reachedBoundary)
						{
							reachedKnown = true;
						}
						else
						{
							page++;
						}
						gotData = true;
					}
					else
					{
						allItems.AddRange(gachaLogResponse.Data.List);
						endId = gachaLogResponse.Data.List.Last().Id;
						page++;
						onPageFetched?.Invoke(allItems.Count);
						await Task.Delay(500);
						gotData = true;
					}
				}
				catch (GachaFetchException)
				{
					throw;
				}
				catch (Exception ex2)
				{
					_ = ex2;
					if (retry < 2)
					{
						await Task.Delay(retryDelays[retry]);
					}
					else if (requireComplete)
					{
						throw new GachaFetchException("Gacha_Fetch_NetworkError".GetLocalized(), null);
					}
					continue;
				}
				break;
			}
		}
		while (!(reachedEnd || !gotData || reachedKnown));
		allItems.Reverse();
		return allItems;
	}

	private static void ValidateIdentity(GachaLogData? data, string? expectedRegion, string? expectedUid, ref string? observedUid)
	{
		if (data?.List == null)
		{
			throw new GachaFetchException("Gacha_Fetch_InvalidServerData".GetLocalized(), null);
		}
		if (!string.IsNullOrEmpty(expectedRegion) && !string.IsNullOrEmpty(data.Region) && data.Region != expectedRegion)
		{
			throw new GachaFetchException("Gacha_Fetch_ServerMismatch".GetLocalized(), null);
		}
		string text = (string.IsNullOrEmpty(expectedRegion) ? data.Region : expectedRegion);
		foreach (GachaLogItem item in data.List)
		{
			string uid = item.Uid;
			bool flag = string.IsNullOrEmpty(uid);
			if (!flag)
			{
				int length = uid.Length;
				bool flag2 = ((length < 9 || length > 10) ? true : false);
				flag = flag2;
			}
			if (flag || !uid.All(char.IsAsciiDigit))
			{
				throw new GachaFetchException("Gacha_Fetch_MissingUid".GetLocalized(), null);
			}
			if (observedUid != null && uid != observedUid)
			{
				throw new GachaFetchException("Gacha_Fetch_MultipleAccounts".GetLocalized(), null);
			}
			if (!string.IsNullOrEmpty(expectedUid) && uid != expectedUid)
			{
				throw new GachaFetchException("Gacha_Fetch_UidMismatch".GetLocalized(), null);
			}
			if (!string.IsNullOrEmpty(text) && ServerRegion.Resolve(uid) != text)
			{
				throw new GachaFetchException("Gacha_Fetch_UidServerMismatch".GetLocalized(), null);
			}
			observedUid = uid;
		}
	}

	public static string GetPoolName(string gachaTypeId)
	{
		string value;
		return gachaTypeId switch
		{
			"301" => "Gacha_Pool_Character_FullName".GetLocalized(), 
			"302" => "Gacha_Pool_Weapon_FullName".GetLocalized(), 
			"200" => "Gacha_Pool_Standard_FullName".GetLocalized(), 
			"100" => "Gacha_Pool_Novice_FullName".GetLocalized(), 
			"400" => "Gacha_Pool_Character2_FullName".GetLocalized(), 
			"500" => "Gacha_Pool_Chronicled_FullName".GetLocalized(), 
			_ => GachaTypes.TryGetValue(gachaTypeId, out value) ? value : "Gacha_Pool_Unknown".GetLocalized(), 
		};
	}

	public GachaStatistic AnalyzePool(string gachaTypeId, List<GachaLogItem> items)
	{
		GachaStatistic gachaStatistic = new GachaStatistic
		{
			PoolName = GetPoolName(gachaTypeId),
			TotalCount = items.Count,
			CurrentPity = 0,
			CurrentPity4 = 0
		};
		int num = 0;
		int num2 = 0;
		foreach (GachaLogItem item in items)
		{
			num++;
			num2++;
			if (item.RankType == "5")
			{
				gachaStatistic.FiveStarRecords.Add(new FiveStarRecord
				{
					Name = item.Name,
					ItemId = item.ItemId,
					PityUsed = num,
					Time = item.Time,
					Rank = 5
				});
				gachaStatistic.FiveStarCount++;
				num = 0;
			}
			else if (item.RankType == "4")
			{
				gachaStatistic.FourStarRecords.Add(new FiveStarRecord
				{
					Name = item.Name,
					ItemId = item.ItemId,
					PityUsed = num2,
					Time = item.Time,
					Rank = 4
				});
				gachaStatistic.FourStarCount++;
				num2 = 0;
			}
		}
		gachaStatistic.CurrentPity = num;
		gachaStatistic.CurrentPity4 = num2;
		gachaStatistic.FiveStarRecords.Reverse();
		gachaStatistic.FourStarRecords.Reverse();
		return gachaStatistic;
	}
}
