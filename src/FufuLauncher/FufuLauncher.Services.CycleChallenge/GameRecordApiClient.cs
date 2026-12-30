using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using FufuLauncher.Constants;
using FufuLauncher.Contracts.Services;
using FufuLauncher.Helpers;
using FufuLauncher.Models;
using FufuLauncher.Models.CycleChallenge;
using FufuLauncher.Models.MiHoYo.Identity;
using FufuLauncher.Services.MiHoYo;
using FufuLauncher.Services.MiHoYo.Networking;
using FufuLauncher.Services.MiHoYo.Passport;
using FufuLauncher.Services.MiHoYo.Transport;

namespace FufuLauncher.Services.CycleChallenge;

public sealed class GameRecordApiClient
{
	private const string CnGameRecordBase = "https://api-takumi-record.mihoyo.com/game_record/app/genshin/api";

	private const string OsGameRecordBase = "https://bbs-api-os.hoyolab.com/game_record/app/genshin/api";

	private const string OsEventBase = "https://sg-public-api.hoyoverse.com/event/game_record/genshin/api";

	private const string ToolVersionCn = "v6.6.1-gr-cn";

	private const string PageCn = "v6.6.1-gr-cn_#/ys";

	private static readonly HttpClient HttpClient = new HttpClient(new HttpClientHandler
	{
		UseCookies = false
	})
	{
		Timeout = TimeSpan.FromSeconds(20.0)
	};

	private readonly AccountIdentityService _identityService;

	private readonly GeetestService _geetestService;

	private readonly AccountManager _accountManager;

	private readonly PassportClient _passportClient;

	private readonly OverseaPassportClient _overseaPassportClient;

	private readonly string _osDeviceId = Guid.NewGuid().ToString("D");

	public GameRecordApiClient(AccountIdentityService identityService, GeetestService geetestService, AccountManager accountManager, PassportClient passportClient, OverseaPassportClient overseaPassportClient)
	{
		_identityService = identityService;
		_geetestService = geetestService;
		_accountManager = accountManager;
		_passportClient = passportClient;
		_overseaPassportClient = overseaPassportClient;
	}

	public Task<RawChallengeResponse> GetSpiralAbyssAsync(SelectedGameRole role, int scheduleType, CancellationToken token)
	{
		return GetAsync(role, "spiralAbyss", $"{RoleQuery(role)}&schedule_type={scheduleType}", ChallengePath("spiralAbyss"), token);
	}

	public Task<RawChallengeResponse> GetRoleCombatAsync(SelectedGameRole role, CancellationToken token)
	{
		return GetAsync(role, "role_combat", RoleQuery(role) + "&need_detail=true&active=1", ChallengePath("role_combat"), token);
	}

	public Task<RawChallengeResponse> GetHardChallengeAsync(SelectedGameRole role, CancellationToken token)
	{
		return GetAsync(role, "hard_challenge", RoleQuery(role) + "&need_detail=true", ChallengePath("hard_challenge"), token);
	}

	public async Task<(bool Ok, string ErrorMessage, List<HutaoSimpleAvatar> Avatars)> GetCharactersForUidAsync(string uid, CancellationToken token)
	{
		if (string.IsNullOrWhiteSpace(uid))
		{
			return (Ok: false, ErrorMessage: string.Empty, Avatars: new List<HutaoSimpleAvatar>());
		}
		string cleanUid = uid.Trim();
		string activeId = _accountManager.ActiveAccountId;
		List<AccountEntry> list = (from a in _accountManager.GetAllAccounts()
			orderby string.Equals(a.Id, activeId, StringComparison.Ordinal) descending
			select a).ToList();
		List<(AccountEntry, GameRoleInfo)> list2 = new List<(AccountEntry, GameRoleInfo)>();
		foreach (AccountEntry item2 in list)
		{
			GameRoleInfo gameRoleInfo = GameRoleSelection.Filter(item2.GameRoles ?? new List<GameRoleInfo>(), item2.ServerType).FirstOrDefault((GameRoleInfo r) => string.Equals(r.game_uid, cleanUid, StringComparison.Ordinal));
			if (gameRoleInfo != null)
			{
				list2.Add((item2, gameRoleInfo));
			}
		}
		if (list2.Count == 0)
		{
			return (Ok: false, ErrorMessage: string.Empty, Avatars: new List<HutaoSimpleAvatar>());
		}
		GameRoleInfo matchedRole = null;
		SelectedGameRole selectedRole = null;
		RawChallengeResponse listResp = null;
		ChallengeErrorKind lastKind = ChallengeErrorKind.ServerError;
		string lastError = string.Empty;
		foreach (var candidate in list2)
		{
			Dictionary<string, string> dictionary = await _accountManager.LoadCookiesAsync(candidate.Item1.Id).ConfigureAwait(continueOnCapturedContext: false);
			if (dictionary == null || dictionary.Count == 0)
			{
				lastKind = ChallengeErrorKind.LoginExpired;
				lastError = "HutaoSync_ErrMiHoYoLoginExpired".GetLocalized();
				continue;
			}
			SelectedGameRole candidateSelectedRole = new SelectedGameRole(candidate.Item1.Id, candidate.Item1.ServerType, candidate.Item2, dictionary);
			string jsonBody = JsonSerializer.Serialize(new
			{
				role_id = candidate.Item2.game_uid,
				server = candidate.Item2.region
			});
			RawChallengeResponse rawChallengeResponse = await PostAsync(candidateSelectedRole, "character/list", jsonBody, ChallengePath("character/list"), token).ConfigureAwait(continueOnCapturedContext: false);
			if (rawChallengeResponse.Success && !string.IsNullOrWhiteSpace(rawChallengeResponse.DataJson))
			{
				matchedRole = candidate.Item2;
				selectedRole = candidateSelectedRole;
				listResp = rawChallengeResponse;
				break;
			}
			lastKind = rawChallengeResponse.Kind;
			lastError = rawChallengeResponse.Message;
			if (rawChallengeResponse.Kind == ChallengeErrorKind.LoginExpired)
			{
				continue;
			}
			return (Ok: false, ErrorMessage: rawChallengeResponse.Message, Avatars: new List<HutaoSimpleAvatar>());
		}
		if (listResp == null || matchedRole == null || selectedRole == null)
		{
			string item = ((lastKind == ChallengeErrorKind.LoginExpired) ? "HutaoSync_ErrMiHoYoLoginExpired".GetLocalized() : lastError);
			return (Ok: false, ErrorMessage: item, Avatars: new List<HutaoSimpleAvatar>());
		}
		List<HutaoSimpleAvatar> fallbackList = new List<HutaoSimpleAvatar>();
		List<int> avatarIds = new List<int>();
		try
		{
			using JsonDocument jsonDocument = JsonDocument.Parse(listResp.DataJson);
			if (jsonDocument.RootElement.TryGetProperty("list", out var value) && value.ValueKind == JsonValueKind.Array)
			{
				foreach (JsonElement item3 in value.EnumerateArray())
				{
					if (item3.TryGetProperty("id", out var value2) && value2.TryGetInt32(out var value3) && value3 > 0)
					{
						avatarIds.Add(value3);
						int value4 = 0;
						if (item3.TryGetProperty("weapon", out var value5) && value5.ValueKind == JsonValueKind.Object && value5.TryGetProperty("id", out var value6))
						{
							value6.TryGetInt32(out value4);
						}
						int value7 = 0;
						if (item3.TryGetProperty("actived_constellation_num", out var value8))
						{
							value8.TryGetInt32(out value7);
						}
						fallbackList.Add(new HutaoSimpleAvatar
						{
							AvatarId = value3,
							WeaponId = value4,
							ActivedConstellationNumber = value7,
							ReliquarySetIds = new List<int>()
						});
					}
				}
			}
		}
		catch
		{
			return (Ok: false, ErrorMessage: string.Empty, Avatars: new List<HutaoSimpleAvatar>());
		}
		if (avatarIds.Count == 0)
		{
			return (Ok: false, ErrorMessage: string.Empty, Avatars: new List<HutaoSimpleAvatar>());
		}
		List<HutaoSimpleAvatar> detailed = new List<HutaoSimpleAvatar>();
		for (int i = 0; i < avatarIds.Count; i += 40)
		{
			List<int> character_ids = avatarIds.Skip(i).Take(40).ToList();
			string jsonBody2 = JsonSerializer.Serialize(new
			{
				role_id = matchedRole.game_uid,
				server = matchedRole.region,
				character_ids = character_ids
			});
			RawChallengeResponse rawChallengeResponse2 = await PostAsync(selectedRole, "character/detail", jsonBody2, ChallengePath("character/detail"), token).ConfigureAwait(continueOnCapturedContext: false);
			if (!rawChallengeResponse2.Success || string.IsNullOrWhiteSpace(rawChallengeResponse2.DataJson))
			{
				detailed.Clear();
				break;
			}
			try
			{
				using JsonDocument jsonDocument2 = JsonDocument.Parse(rawChallengeResponse2.DataJson);
				if (!jsonDocument2.RootElement.TryGetProperty("list", out var value9) || value9.ValueKind != JsonValueKind.Array)
				{
					continue;
				}
				foreach (JsonElement item4 in value9.EnumerateArray())
				{
					if (!item4.TryGetProperty("base", out var value10) || value10.ValueKind != JsonValueKind.Object || !value10.TryGetProperty("id", out var value11) || !value11.TryGetInt32(out var value12) || value12 <= 0)
					{
						continue;
					}
					int value13 = 0;
					if (value10.TryGetProperty("actived_constellation_num", out var value14))
					{
						value14.TryGetInt32(out value13);
					}
					int value15 = 0;
					if (item4.TryGetProperty("weapon", out var value16) && value16.ValueKind == JsonValueKind.Object && value16.TryGetProperty("id", out var value17))
					{
						value17.TryGetInt32(out value15);
					}
					List<int> list3 = new List<int>();
					if (item4.TryGetProperty("relics", out var value18) && value18.ValueKind == JsonValueKind.Array)
					{
						foreach (JsonElement item5 in value18.EnumerateArray())
						{
							if (item5.TryGetProperty("set", out var value19) && value19.ValueKind == JsonValueKind.Object && value19.TryGetProperty("id", out var value20) && value20.TryGetInt32(out var value21) && value21 > 0)
							{
								list3.Add(value21);
							}
						}
					}
					detailed.Add(new HutaoSimpleAvatar
					{
						AvatarId = value12,
						WeaponId = value15,
						ActivedConstellationNumber = value13,
						ReliquarySetIds = list3
					});
				}
			}
			catch
			{
				detailed.Clear();
				break;
			}
		}
		return (detailed.Count > 0) ? (Ok: true, ErrorMessage: string.Empty, Avatars: detailed) : (Ok: true, ErrorMessage: string.Empty, Avatars: fallbackList);
	}

	private static string RoleQuery(SelectedGameRole role)
	{
		return "role_id=" + Uri.EscapeDataString(role.Role.game_uid) + "&server=" + Uri.EscapeDataString(role.Role.region);
	}

	private static string ChallengePath(string apiName)
	{
		return ApiEndpoints.GetGameRecordChallengePath(apiName);
	}

	private static bool IsOversea(SelectedGameRole role)
	{
		return string.Equals(role.ServerType, "os", StringComparison.OrdinalIgnoreCase);
	}

	private Task<RawChallengeResponse> GetAsync(SelectedGameRole role, string apiName, string rawQuery, string challengePath, CancellationToken token)
	{
		return ExecuteAsync(role, HttpMethod.Get, apiName, rawQuery, null, challengePath, token);
	}

	private Task<RawChallengeResponse> PostAsync(SelectedGameRole role, string apiName, string jsonBody, string challengePath, CancellationToken token)
	{
		return ExecuteAsync(role, HttpMethod.Post, apiName, string.Empty, jsonBody, challengePath, token);
	}

	private async Task<RawChallengeResponse> ExecuteAsync(SelectedGameRole role, HttpMethod method, string apiName, string rawQuery, string? jsonBody, string challengePath, CancellationToken token)
	{
		AccountContext context;
		try
		{
			context = await _identityService.BuildAsync(role.AccountId, token).ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (OperationCanceledException)
		{
			throw;
		}
		catch (Exception ex2)
		{
			return Failure(ChallengeErrorKind.NetworkError, -1, ex2.Message);
		}
		if (context.Cookies.Count == 0)
		{
			return Failure(ChallengeErrorKind.LoginExpired, -1, "CycleChallenge_LoginExpired".GetLocalized());
		}
		bool isOversea = IsOversea(role);
		RawChallengeResponse response = await SendWithFallbackAsync(context, isOversea, method, apiName, rawQuery, jsonBody, null, token).ConfigureAwait(continueOnCapturedContext: false);
		if (response.Kind == ChallengeErrorKind.RiskControlRequired && !isOversea)
		{
			response = await TryApplyRiskChallengeAsync(context, isOversea, method, apiName, rawQuery, jsonBody, challengePath, null, response, token).ConfigureAwait(continueOnCapturedContext: false);
		}
		if (response.Kind == ChallengeErrorKind.LoginExpired)
		{
			if (await TryRefreshCookiesAsync(role.AccountId, isOversea, token).ConfigureAwait(continueOnCapturedContext: false))
			{
				try
				{
					context = await _identityService.BuildAsync(role.AccountId, token).ConfigureAwait(continueOnCapturedContext: false);
					if (context.Cookies.Count > 0)
					{
						response = await SendWithFallbackAsync(context, isOversea, method, apiName, rawQuery, jsonBody, null, token).ConfigureAwait(continueOnCapturedContext: false);
						if (response.Kind == ChallengeErrorKind.RiskControlRequired && !isOversea)
						{
							response = await TryApplyRiskChallengeAsync(context, isOversea, method, apiName, rawQuery, jsonBody, challengePath, null, response, token).ConfigureAwait(continueOnCapturedContext: false);
						}
					}
				}
				catch (OperationCanceledException)
				{
					throw;
				}
				catch
				{
				}
			}
			if (response.Kind == ChallengeErrorKind.LoginExpired)
			{
				RawChallengeResponse rawChallengeResponse = await SendWithAlternateCookiesAsync(context, isOversea, method, apiName, rawQuery, jsonBody, challengePath, token).ConfigureAwait(continueOnCapturedContext: false);
				if ((object)rawChallengeResponse != null)
				{
					response = rawChallengeResponse;
				}
			}
		}
		return response;
	}

	private async Task<RawChallengeResponse> TryApplyRiskChallengeAsync(AccountContext context, bool isOversea, HttpMethod method, string apiName, string rawQuery, string? jsonBody, string challengePath, string? cookieOverride, RawChallengeResponse current, CancellationToken token)
	{
		_ = 1;
		try
		{
			string text = await _geetestService.TryVerifyForDailyNoteAsync(context, challengePath).ConfigureAwait(continueOnCapturedContext: false);
			if (!string.IsNullOrEmpty(text))
			{
				return await SendWithFallbackAsync(context, isOversea, method, apiName, rawQuery, jsonBody, text, token, cookieOverride).ConfigureAwait(continueOnCapturedContext: false);
			}
		}
		catch (OperationCanceledException)
		{
			throw;
		}
		catch
		{
		}
		return current;
	}

	private async Task<RawChallengeResponse?> SendWithAlternateCookiesAsync(AccountContext context, bool isOversea, HttpMethod method, string apiName, string rawQuery, string? jsonBody, string challengePath, CancellationToken token)
	{
		string primaryCookie = BbsRequestBuilder.BuildCookieString(context.Cookies, (!isOversea) ? BbsRequestBuilder.CookieMode.CnWeb : BbsRequestBuilder.CookieMode.Cookie);
		List<string> list = BuildAlternateRecordCookieStrings(context.Cookies, primaryCookie);
		RawChallengeResponse bestNonSuccess = null;
		foreach (string cookieOverride in list)
		{
			RawChallengeResponse rawChallengeResponse = await SendWithFallbackAsync(context, isOversea, method, apiName, rawQuery, jsonBody, null, token, cookieOverride).ConfigureAwait(continueOnCapturedContext: false);
			if (rawChallengeResponse.Kind == ChallengeErrorKind.RiskControlRequired && !isOversea)
			{
				rawChallengeResponse = await TryApplyRiskChallengeAsync(context, isOversea, method, apiName, rawQuery, jsonBody, challengePath, cookieOverride, rawChallengeResponse, token).ConfigureAwait(continueOnCapturedContext: false);
			}
			if (rawChallengeResponse.Success)
			{
				return rawChallengeResponse;
			}
			if (rawChallengeResponse.Kind != ChallengeErrorKind.LoginExpired)
			{
				return rawChallengeResponse;
			}
			if ((object)bestNonSuccess == null)
			{
				bestNonSuccess = rawChallengeResponse;
			}
		}
		return bestNonSuccess;
	}

	private async Task<RawChallengeResponse> SendWithFallbackAsync(AccountContext context, bool isOversea, HttpMethod method, string apiName, string rawQuery, string? jsonBody, string? challenge, CancellationToken token, string? cookieOverride = null)
	{
		string[] candidateBases = GetCandidateBases(isOversea, apiName);
		RawChallengeResponse rawChallengeResponse = null;
		string[] array = candidateBases;
		foreach (string text in array)
		{
			string url = (string.IsNullOrEmpty(rawQuery) ? (text + "/" + apiName) : $"{text}/{apiName}?{rawQuery}");
			try
			{
				using HttpRequestMessage request = new HttpRequestMessage(method, url);
				if (jsonBody != null)
				{
					request.Content = new StringContent(jsonBody, Encoding.UTF8, "application/json");
				}
				if (isOversea)
				{
					ApplyOverseaHeaders(request, context, rawQuery, jsonBody, challenge, cookieOverride);
				}
				else
				{
					ApplyChineseHeaders(request, context, rawQuery, jsonBody, challenge, cookieOverride);
				}
				using HttpResponseMessage httpResponse = await HttpClient.SendAsync(request, token).ConfigureAwait(continueOnCapturedContext: false);
				rawChallengeResponse = Parse(await httpResponse.Content.ReadAsStringAsync(token).ConfigureAwait(continueOnCapturedContext: false), (int)httpResponse.StatusCode);
				LogDebug($"{apiName} host={new Uri(url).Host} status={httpResponse.StatusCode} retcode={rawChallengeResponse.Retcode} kind={rawChallengeResponse.Kind} dataLen={rawChallengeResponse.DataJson?.Length ?? 0} msg={rawChallengeResponse.Message}");
				bool flag = rawChallengeResponse.Success;
				if (!flag)
				{
					ChallengeErrorKind kind = rawChallengeResponse.Kind;
					bool flag2 = (uint)(kind - 1) <= 4u;
					flag = flag2;
				}
				if (flag)
				{
					return rawChallengeResponse;
				}
			}
			catch (OperationCanceledException)
			{
				throw;
			}
			catch (Exception ex2)
			{
				rawChallengeResponse = Failure(ChallengeErrorKind.NetworkError, -1, ex2.Message);
			}
		}
		return rawChallengeResponse ?? Failure(ChallengeErrorKind.NetworkError, -1, "CycleChallenge_RequestFailed".GetLocalized());
	}

	private static string[] GetCandidateBases(bool isOversea, string apiName)
	{
		if (isOversea)
		{
			bool flag;
			switch (apiName)
			{
			case "spiralAbyss":
			case "character/list":
			case "character/detail":
				flag = true;
				break;
			default:
				flag = false;
				break;
			}
			if (flag)
			{
				return new string[2] { "https://bbs-api-os.hoyolab.com/game_record/app/genshin/api", "https://sg-public-api.hoyoverse.com/event/game_record/genshin/api" };
			}
			return new string[2] { "https://sg-public-api.hoyoverse.com/event/game_record/genshin/api", "https://bbs-api-os.hoyolab.com/game_record/app/genshin/api" };
		}
		return new string[1] { "https://api-takumi-record.mihoyo.com/game_record/app/genshin/api" };
	}

	private static string SortQuery(string rawQuery)
	{
		return string.Join("&", rawQuery.Split('&', StringSplitOptions.RemoveEmptyEntries).OrderBy<string, string>((string part) => part, StringComparer.Ordinal));
	}

	private void ApplyChineseHeaders(HttpRequestMessage request, AccountContext context, string rawQuery, string? jsonBody, string? challenge, string? cookieOverride = null)
	{
		string cookie = ((!string.IsNullOrEmpty(cookieOverride)) ? cookieOverride : BbsRequestBuilder.BuildCookieString(context.Cookies, BbsRequestBuilder.CookieMode.CnWeb));
		MiHoYoHeaderFactory.ApplyGameRecordHeaders(request, new GameRecordHeaderOptions("2.112.0", context.UserAgent.Mobile, context.Device.BbsDeviceId, context.Device.DeviceFp, Uri.EscapeDataString(context.Device.DeviceName), context.Device.SysVersion, cookie, "xV8v4Qu54lUKrEYFZkJhB8cuOh9Asafs", SortQuery(rawQuery), jsonBody ?? string.Empty, challenge, null, null, "v6.6.1-gr-cn", "v6.6.1-gr-cn_#/ys"));
		request.Headers.TryAddWithoutValidation("Accept-Language", "zh-CN,zh;q=0.9,en-US;q=0.8,en;q=0.7");
	}

	private void ApplyOverseaHeaders(HttpRequestMessage request, AccountContext context, string rawQuery, string? jsonBody, string? challenge, string? cookieOverride = null)
	{
		string value = ((!string.IsNullOrEmpty(cookieOverride)) ? cookieOverride : BbsRequestBuilder.BuildCookieString(context.Cookies, BbsRequestBuilder.CookieMode.Cookie));
		request.Headers.TryAddWithoutValidation("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) miHoYoBBSOversea/2.54.0");
		request.Headers.TryAddWithoutValidation("Accept", "application/json");
		request.Headers.TryAddWithoutValidation("x-rpc-app_version", "2.54.0");
		request.Headers.TryAddWithoutValidation("x-rpc-client_type", "5");
		request.Headers.TryAddWithoutValidation("x-rpc-language", "zh-cn");
		request.Headers.TryAddWithoutValidation("x-rpc-device_id", _osDeviceId);
		if (!string.IsNullOrEmpty(value))
		{
			request.Headers.TryAddWithoutValidation("Cookie", value);
		}
		if (!string.IsNullOrEmpty(challenge))
		{
			request.Headers.TryAddWithoutValidation("x-rpc-challenge", challenge);
		}
		request.Headers.TryAddWithoutValidation("DS", MiHoYoHeaderFactory.CalculateDs2("h4c1d6ywfq5bsbnbhm1bzq7bxzzv6srt", SortQuery(rawQuery), jsonBody ?? string.Empty));
	}

	private async Task<bool> TryRefreshCookiesAsync(string accountId, bool isOversea, CancellationToken token)
	{
		try
		{
			Dictionary<string, string> cookies = await _accountManager.LoadCookiesAsync(accountId).ConfigureAwait(continueOnCapturedContext: false);
			if (cookies == null || cookies.Count == 0)
			{
				return false;
			}
			if (cookies.TryGetValue("stoken", out string stoken) && !string.IsNullOrWhiteSpace(stoken))
			{
				string aid = FirstNonEmpty(cookies, "stuid", "ltuid_v2", "ltuid", "account_id_v2", "account_id");
				string value;
				string mid = (cookies.TryGetValue("mid", out value) ? value : string.Empty);
				if (!string.IsNullOrWhiteSpace(aid))
				{
					string newCookieToken = await TryFetchExchangedTokenAsync(() => (!isOversea) ? _passportClient.GetCookieAccountInfoBySTokenAsync(stoken, mid, aid, token) : _overseaPassportClient.GetCookieAccountInfoBySTokenAsync(stoken, mid, aid, token)).ConfigureAwait(continueOnCapturedContext: false);
					string tokenValue = await TryFetchExchangedTokenAsync(() => (!isOversea) ? _passportClient.GetLTokenBySTokenAsync(stoken, mid, aid, token) : _overseaPassportClient.GetLTokenBySTokenAsync(stoken, mid, aid, token)).ConfigureAwait(continueOnCapturedContext: false);
					Dictionary<string, string> dictionary = new Dictionary<string, string>(cookies, StringComparer.Ordinal);
					if (ApplyExchangedToken(dictionary, newCookieToken, aid, isOversea, "cookie_token", "cookie_token_v2", "account_id", "account_id_v2") | ApplyExchangedToken(dictionary, tokenValue, aid, isOversea, "ltoken", "ltoken_v2", "ltuid", "ltuid_v2"))
					{
						return await _accountManager.UpdateCookiesAsync(accountId, cookies, dictionary).ConfigureAwait(continueOnCapturedContext: false);
					}
				}
			}
			if (isOversea)
			{
				return false;
			}
			using TokenRefreshService refreshService = new TokenRefreshService();
			Dictionary<string, string> dictionary2 = await refreshService.RefreshCookieAsync(cookies, FufuLauncher.Models.MiHoYo.Identity.ServerType.Cn, isManual: false, forceRefresh: true).ConfigureAwait(continueOnCapturedContext: false);
			if (dictionary2 == null || dictionary2.Count == 0)
			{
				return false;
			}
			return await _accountManager.UpdateCookiesAsync(accountId, cookies, dictionary2).ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (OperationCanceledException)
		{
			throw;
		}
		catch
		{
			return false;
		}
	}

	private static async Task<string> TryFetchExchangedTokenAsync(Func<Task<string>> fetcher)
	{
		try
		{
			return await fetcher().ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (OperationCanceledException)
		{
			throw;
		}
		catch
		{
			return string.Empty;
		}
	}

	private static bool ApplyExchangedToken(Dictionary<string, string> target, string tokenValue, string aid, bool isOversea, string v1Key, string v2Key, string v1UidKey, string v2UidKey)
	{
		if (string.IsNullOrWhiteSpace(tokenValue))
		{
			return false;
		}
		if (tokenValue.StartsWith("v2_", StringComparison.Ordinal))
		{
			target[v2Key] = tokenValue;
			target[v2UidKey] = aid;
		}
		else if (isOversea)
		{
			target[v2Key] = tokenValue;
			target[v2UidKey] = aid;
			target[v1Key] = tokenValue;
			target[v1UidKey] = aid;
		}
		else
		{
			target[v1Key] = tokenValue;
			target[v1UidKey] = aid;
			target.Remove(v2Key);
		}
		return true;
	}

	private static string? FirstNonEmpty(IReadOnlyDictionary<string, string> cookies, params string[] keys)
	{
		foreach (string key in keys)
		{
			if (cookies.TryGetValue(key, out string value) && !string.IsNullOrWhiteSpace(value))
			{
				return value;
			}
		}
		return null;
	}

	private static List<string> BuildAlternateRecordCookieStrings(IReadOnlyDictionary<string, string> cookies, string primaryCookie)
	{
		List<string> candidates = new List<string>();
		HashSet<string> seen = new HashSet<string>(StringComparer.Ordinal);
		if (!string.IsNullOrEmpty(primaryCookie))
		{
			seen.Add(primaryCookie);
		}
		string item = FirstNonEmpty(cookies, "account_id", "account_id_v2", "stuid", "ltuid", "ltuid_v2");
		string item2 = FirstNonEmpty(cookies, "account_id_v2", "account_id", "ltuid_v2", "stuid", "ltuid");
		string item3 = FirstNonEmpty(cookies, "ltuid", "ltuid_v2", "account_id", "account_id_v2", "stuid");
		string item4 = FirstNonEmpty(cookies, "ltuid_v2", "ltuid", "account_id_v2", "account_id", "stuid");
		cookies.TryGetValue("cookie_token", out string value);
		cookies.TryGetValue("cookie_token_v2", out string value2);
		cookies.TryGetValue("ltoken", out string value3);
		cookies.TryGetValue("ltoken_v2", out string value4);
		cookies.TryGetValue("mid", out string value5);
		AddCandidate(new(string, string)[2]
		{
			("account_id", item),
			("cookie_token", value)
		});
		AddCandidate(new(string, string)[2]
		{
			("account_id_v2", item2),
			("cookie_token_v2", value2)
		});
		AddCandidate(new(string, string)[2]
		{
			("ltuid", item3),
			("ltoken", value3)
		});
		AddCandidate(new(string, string)[2]
		{
			("ltuid_v2", item4),
			("ltoken_v2", value4)
		});
		AddCandidate(new(string, string)[4]
		{
			("account_id", item),
			("cookie_token", value),
			("ltuid", item3),
			("ltoken", value3)
		});
		AddCandidate(new(string, string)[4]
		{
			("account_id_v2", item2),
			("cookie_token_v2", value2),
			("ltuid_v2", item4),
			("ltoken_v2", value4)
		});
		AddCandidate(new(string, string)[5]
		{
			("account_id_v2", item2),
			("cookie_token_v2", value2),
			("ltuid_v2", item4),
			("ltoken_v2", value4),
			("mid", value5)
		});
		return candidates;
		void AddCandidate(params (string Key, string? Value)[] pairs)
		{
			List<string> list = new List<string>(pairs.Length);
			for (int i = 0; i < pairs.Length; i++)
			{
				var (text, text2) = pairs[i];
				if (string.IsNullOrWhiteSpace(text2))
				{
					return;
				}
				list.Add(text + "=" + text2);
			}
			string item5 = string.Join("; ", list);
			if (seen.Add(item5))
			{
				candidates.Add(item5);
			}
		}
	}

	private static (int Retcode, string Message, string? DataJson) ReadEnvelope(string json)
	{
		using JsonDocument jsonDocument = JsonDocument.Parse(json);
		JsonElement rootElement = jsonDocument.RootElement;
		JsonElement value;
		int item = (rootElement.TryGetProperty("retcode", out value) ? value.GetInt32() : (-1));
		JsonElement value2;
		string item2 = (rootElement.TryGetProperty("message", out value2) ? (value2.GetString() ?? string.Empty) : string.Empty);
		string item3 = null;
		if (rootElement.TryGetProperty("data", out var value3) && value3.ValueKind != JsonValueKind.Null)
		{
			item3 = value3.GetRawText();
		}
		return (Retcode: item, Message: item2, DataJson: item3);
	}

	private static RawChallengeResponse Parse(string json, int statusCode)
	{
		try
		{
			var (num, message, dataJson) = ReadEnvelope(json);
			ChallengeErrorKind challengeErrorKind;
			switch (num)
			{
			case 0:
				challengeErrorKind = ChallengeErrorKind.Success;
				break;
			case -100:
			case 10001:
				challengeErrorKind = ChallengeErrorKind.LoginExpired;
				break;
			case 1034:
				challengeErrorKind = ChallengeErrorKind.RiskControlRequired;
				break;
			case -110:
				challengeErrorKind = ChallengeErrorKind.RateLimited;
				break;
			case -1:
				challengeErrorKind = ChallengeErrorKind.NotParticipated;
				break;
			default:
				challengeErrorKind = ChallengeErrorKind.ServerError;
				break;
			}
			ChallengeErrorKind challengeErrorKind2 = challengeErrorKind;
			return new RawChallengeResponse(challengeErrorKind2 == ChallengeErrorKind.Success, challengeErrorKind2, num, message, dataJson, json);
		}
		catch (JsonException)
		{
			string text = ((json.Length > 60) ? json.Substring(0, 60) : json);
			text = text.Replace('\r', ' ').Replace('\n', ' ').Trim();
			return Failure(ChallengeErrorKind.ServerError, -1, string.Format("CycleChallenge_NonJsonResponse_Format".GetLocalized(), statusCode, text));
		}
	}

	private static RawChallengeResponse Failure(ChallengeErrorKind kind, int retcode, string message)
	{
		return new RawChallengeResponse(Success: false, kind, retcode, message, null, string.Empty);
	}

	private static void LogDebug(string line)
	{
	}
}
