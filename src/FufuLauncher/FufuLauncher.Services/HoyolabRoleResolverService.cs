using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using FufuLauncher.Contracts.Services;
using FufuLauncher.Helpers;
using FufuLauncher.Models;

namespace FufuLauncher.Services;

public class HoyolabRoleResolverService : IHoyolabRoleResolverService
{
	private const string GameBiz = "hk4e_global";

	private const string DsSalt = "h4c1d6ywfq5bsbnbhm1bzq7bxzzv6srt";

	private readonly HttpClient _httpClient;

	private readonly JsonSerializerOptions _jsonOptions = new JsonSerializerOptions
	{
		PropertyNameCaseInsensitive = true
	};

	public HoyolabRoleResolverService()
	{
		_httpClient = new HttpClient(new HttpClientHandler
		{
			AutomaticDecompression = (DecompressionMethods.GZip | DecompressionMethods.Deflate)
		});
		_httpClient.Timeout = TimeSpan.FromSeconds(15.0);
	}

	public async Task<HoyolabRoleResolveResult> ResolveRolesAsync(string cookie, CancellationToken cancellationToken = default(CancellationToken))
	{
		HoyolabRoleResolveResult bindingResult = await TryResolveFromBindingAsync(cookie, cancellationToken);
		if (bindingResult.HasRoles)
		{
			return bindingResult;
		}
		HoyolabRoleResolveResult hoyolabRoleResolveResult = await TryResolveFromGameRecordCardAsync(cookie, cancellationToken);
		if (hoyolabRoleResolveResult.HasRoles)
		{
			return hoyolabRoleResolveResult;
		}
		string text = string.Join("；", new string[2]
		{
			BuildSourceMessage(bindingResult),
			BuildSourceMessage(hoyolabRoleResolveResult)
		}.Where((string s) => !string.IsNullOrWhiteSpace(s)));
		return new HoyolabRoleResolveResult((hoyolabRoleResolveResult.RetCode != 0) ? hoyolabRoleResolveResult.RetCode : bindingResult.RetCode, string.IsNullOrWhiteSpace(text) ? "Checkin_NoBoundAccount".GetLocalized() : text, "none", new List<GameRoleInfo>());
	}

	private async Task<HoyolabRoleResolveResult> TryResolveFromBindingAsync(string cookie, CancellationToken cancellationToken)
	{
		_ = 1;
		try
		{
			string text = "game_biz=hk4e_global";
			string requestUri = "https://api-account-os.hoyolab.com/binding/api/getUserGameRolesByCookieToken?" + text;
			using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, requestUri);
			AddCommonHeaders(request, cookie);
			request.Headers.TryAddWithoutValidation("DS", GenerateDs("", text));
			HttpResponseMessage response = await _httpClient.SendAsync(request, cancellationToken);
			OsApiResponse<OsAccountInfoData> osApiResponse = JsonSerializer.Deserialize<OsApiResponse<OsAccountInfoData>>(await response.Content.ReadAsStringAsync(cancellationToken), _jsonOptions);
			if (osApiResponse != null && osApiResponse.RetCode == 0 && osApiResponse.Data?.List != null)
			{
				List<GameRoleInfo> roles = (from r in osApiResponse.Data.List
					where !string.IsNullOrWhiteSpace(r.GameUid) && !string.IsNullOrWhiteSpace(r.Region)
					select new GameRoleInfo("hk4e_global", r.Region, r.GameUid, r.Nickname ?? "", 0, FriendlyRegionName(r.Region))).ToList();
				return new HoyolabRoleResolveResult(0, osApiResponse.Message ?? "OK", "binding", roles);
			}
			return new HoyolabRoleResolveResult(osApiResponse?.RetCode ?? ((int)response.StatusCode), osApiResponse?.Message ?? $"HTTP {response.StatusCode}", "binding", new List<GameRoleInfo>());
		}
		catch (Exception ex)
		{
			return new HoyolabRoleResolveResult(-1, ex.Message, "binding", new List<GameRoleInfo>());
		}
	}

	private async Task<HoyolabRoleResolveResult> TryResolveFromGameRecordCardAsync(string cookie, CancellationToken cancellationToken)
	{
		_ = 1;
		try
		{
			string text = ExtractCookieValue(cookie, "account_id_v2") ?? ExtractCookieValue(cookie, "ltuid_v2") ?? ExtractCookieValue(cookie, "account_id");
			if (string.IsNullOrWhiteSpace(text))
			{
				return new HoyolabRoleResolveResult(-1, "Account_MissingHoyolabUidCookie".GetLocalized(), "game_record_card", new List<GameRoleInfo>());
			}
			string requestUri = "https://bbs-api-os.hoyolab.com/game_record/card/wapi/getGameRecordCard?uid=" + text;
			using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, requestUri);
			AddCommonHeaders(request, cookie, "https://www.hoyolab.com/", "https://www.hoyolab.com");
			HttpResponseMessage response = await _httpClient.SendAsync(request, cancellationToken);
			GameRecordCardResponse gameRecordCardResponse = JsonSerializer.Deserialize<GameRecordCardResponse>(await response.Content.ReadAsStringAsync(cancellationToken), _jsonOptions);
			if ((object)gameRecordCardResponse != null && gameRecordCardResponse.retcode == 0 && gameRecordCardResponse.data?.list != null)
			{
				List<GameRoleInfo> roles = (from r in gameRecordCardResponse.data.list
					where !string.IsNullOrWhiteSpace(r.game_role_id)
					select new GameRoleInfo("hk4e_global", ResolveRegion(r), r.game_role_id, r.nickname ?? "", r.level, r.region_name ?? "") into r
					where !string.IsNullOrWhiteSpace(r.region)
					select r).ToList();
				return new HoyolabRoleResolveResult(0, gameRecordCardResponse.message ?? "OK", "game_record_card", roles);
			}
			return new HoyolabRoleResolveResult(gameRecordCardResponse?.retcode ?? ((int)response.StatusCode), gameRecordCardResponse?.message ?? $"HTTP {response.StatusCode}", "game_record_card", new List<GameRoleInfo>());
		}
		catch (Exception ex)
		{
			return new HoyolabRoleResolveResult(-1, ex.Message, "game_record_card", new List<GameRoleInfo>());
		}
	}

	private static string FriendlyRegionName(string regionCode)
	{
		return regionCode switch
		{
			"os_asia" => "Hoyolab_AsiaServer".GetLocalized(), 
			"os_usa" => "Hoyolab_USAServer".GetLocalized(), 
			"os_euro" => "Hoyolab_EuroServer".GetLocalized(), 
			"os_cht" => "Hoyolab_CHTServer".GetLocalized(), 
			_ => regionCode, 
		};
	}

	private static string ResolveRegion(GameRecordCardInfo role)
	{
		string text = role.region_name ?? "";
		if (text.Contains("America", StringComparison.OrdinalIgnoreCase) || text.Contains("美", StringComparison.OrdinalIgnoreCase))
		{
			return "os_usa";
		}
		if (text.Contains("Europe", StringComparison.OrdinalIgnoreCase) || text.Contains("欧", StringComparison.OrdinalIgnoreCase))
		{
			return "os_euro";
		}
		if (text.Contains("Asia", StringComparison.OrdinalIgnoreCase) || text.Contains("亚", StringComparison.OrdinalIgnoreCase))
		{
			return "os_asia";
		}
		if (text.Contains("TW", StringComparison.OrdinalIgnoreCase) || text.Contains("HK", StringComparison.OrdinalIgnoreCase) || text.Contains("MO", StringComparison.OrdinalIgnoreCase) || text.Contains("港", StringComparison.OrdinalIgnoreCase) || text.Contains("台", StringComparison.OrdinalIgnoreCase))
		{
			return "os_cht";
		}
		return "";
	}

	private static void AddCommonHeaders(HttpRequestMessage request, string cookie, string referer = "https://act.hoyolab.com/", string origin = "https://act.hoyolab.com")
	{
		request.Headers.TryAddWithoutValidation("Accept", "application/json, text/plain, */*");
		request.Headers.TryAddWithoutValidation("Accept-Language", "zh-CN,en-US;q=0.8");
		request.Headers.TryAddWithoutValidation("Cookie", cookie);
		request.Headers.TryAddWithoutValidation("x-rpc-app_version", "3.13.0");
		request.Headers.TryAddWithoutValidation("x-rpc-client_type", "5");
		request.Headers.TryAddWithoutValidation("x-rpc-language", "zh-cn");
		request.Headers.TryAddWithoutValidation("x-rpc-device_id", Guid.NewGuid().ToString("N"));
		request.Headers.TryAddWithoutValidation("x-rpc-game_biz", "hk4e_global");
		request.Headers.TryAddWithoutValidation("X-Requested-With", "com.mihoyo.hoyolab");
		request.Headers.TryAddWithoutValidation("Referer", referer);
		request.Headers.TryAddWithoutValidation("Origin", origin);
		request.Headers.UserAgent.ParseAdd("Mozilla/5.0 (Linux; Android 13; Pixel 5) AppleWebKit/537.36 (KHTML, like Gecko) Version/4.0 Chrome/118.0.0.0 Mobile Safari/537.36 miHoYoBBSOversea/3.13.0");
	}

	private static string GenerateDs(string body = "", string query = "")
	{
		string value = DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString();
		string value2 = new Random().Next(100001, 200000).ToString();
		string value3 = (string.IsNullOrEmpty(query) ? "" : string.Join("&", from x in query.Split('&')
			orderby x
			select x));
		string value4 = Md5($"salt={"h4c1d6ywfq5bsbnbhm1bzq7bxzzv6srt"}&t={value}&r={value2}&b={body}&q={value3}");
		return $"{value},{value2},{value4}";
	}

	private static string Md5(string input)
	{
		using MD5 mD = MD5.Create();
		byte[] bytes = Encoding.UTF8.GetBytes(input);
		return BitConverter.ToString(mD.ComputeHash(bytes)).Replace("-", "").ToLower();
	}

	private static string? ExtractCookieValue(string cookie, string key)
	{
		string pattern = "(?:^|;)\\s*" + Regex.Escape(key) + "=([^;]+)";
		Match match = Regex.Match(cookie, pattern);
		if (!match.Success)
		{
			return null;
		}
		return match.Groups[1].Value.Trim();
	}

	private static string BuildSourceMessage(HoyolabRoleResolveResult result)
	{
		if (string.IsNullOrWhiteSpace(result.Message))
		{
			return "";
		}
		return result.Source + ": " + result.Message;
	}
}
