using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using FufuLauncher.Contracts.Services;
using FufuLauncher.Helpers;
using FufuLauncher.Models.MiHoYo;
using Microsoft.Extensions.Logging;

namespace FufuLauncher.Services;

public class UserInfoService : IUserInfoService
{
	private readonly HttpClient _httpClient;

	private readonly ILogger<UserInfoService> _logger;

	private readonly IHoyolabRoleResolverService _hoyolabRoleResolverService;

	public UserInfoService(ILogger<UserInfoService> logger, IHoyolabRoleResolverService hoyolabRoleResolverService)
	{
		_logger = logger;
		_hoyolabRoleResolverService = hoyolabRoleResolverService;
		_httpClient = new HttpClient(new HttpClientHandler
		{
			AutomaticDecompression = (DecompressionMethods.GZip | DecompressionMethods.Deflate)
		});
		_httpClient.Timeout = TimeSpan.FromSeconds(15.0);
	}

	private void ApplyCommonHeaders(HttpRequestMessage request, string cookie)
	{
		string[] source = new string[8] { "ltoken", "ltuid", "cookie_token", "account_id", "ltoken_v2", "ltuid_v2", "cookie_token_v2", "account_id_v2" };
		string[] found = source.Where((string k) => cookie.Contains(k + "=", StringComparison.OrdinalIgnoreCase)).ToArray();
		source.Where((string k) => !found.Contains<string>(k, StringComparer.OrdinalIgnoreCase)).ToArray();
		request.Headers.TryAddWithoutValidation("Cookie", cookie);
		request.Headers.TryAddWithoutValidation("DS", GenerateDS());
		request.Headers.TryAddWithoutValidation("x-rpc-device_id", Guid.NewGuid().ToString("N"));
		request.Headers.TryAddWithoutValidation("x-rpc-client_type", "5");
		request.Headers.TryAddWithoutValidation("Referer", "https://act.mihoyo.com/");
		request.Headers.TryAddWithoutValidation("Origin", "https://act.mihoyo.com");
		request.Headers.TryAddWithoutValidation("User-Agent", "Mozilla/5.0 (Linux; Android 12; Unspecified Device) AppleWebKit/537.36 (KHTML, like Gecko) Version/4.0 Chrome/103.0.5060.129 Mobile Safari/537.36 miHoYoBBS/2.93.1");
	}

	private void ApplyOverseaHeaders(HttpRequestMessage request, string cookie)
	{
		request.Headers.TryAddWithoutValidation("Cookie", cookie);
		request.Headers.TryAddWithoutValidation("Accept", "application/json");
		request.Headers.TryAddWithoutValidation("x-rpc-app_version", "2.54.0");
		request.Headers.TryAddWithoutValidation("x-rpc-client_type", "5");
		request.Headers.TryAddWithoutValidation("x-rpc-language", "zh-cn");
		request.Headers.TryAddWithoutValidation("x-rpc-device_id", Guid.NewGuid().ToString("N"));
		request.Headers.TryAddWithoutValidation("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) miHoYoBBSOversea/2.54.0");
	}

	private string GenerateDS()
	{
		string text = DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString();
		string text2 = new Random().Next(100000, 200000).ToString();
		byte[] array = MD5.HashData(Encoding.UTF8.GetBytes("salt=xV8v4Qu54lUKrEYFZkJhB8cuoh9NXmz9&t=" + text + "&r=" + text2));
		return $"{text},{text2},{BitConverter.ToString(array).Replace("-", "").ToLower()}";
	}

	public async Task<GameRolesResponse> GetUserGameRolesAsync(string cookie, string serverType)
	{
		_ = 3;
		try
		{
			if (string.Equals(serverType, "os", StringComparison.OrdinalIgnoreCase))
			{
				List<GameRoleInfo> list = await TryGetOverseaRolesFromBindingAsync(cookie);
				if (list != null)
				{
					return new GameRolesResponse(0, "OK", new GameRolesData(list));
				}
				HoyolabRoleResolveResult hoyolabRoleResolveResult = await _hoyolabRoleResolverService.ResolveRolesAsync(cookie);
				return new GameRolesResponse(hoyolabRoleResolveResult.RetCode, hoyolabRoleResolveResult.Message, new GameRolesData(hoyolabRoleResolveResult.Roles));
			}
			using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, "https://api-takumi.mihoyo.com/binding/api/getUserGameRolesByCookie?game_biz=hk4e_cn");
			ApplyCommonHeaders(request, cookie);
			using HttpResponseMessage response = await _httpClient.SendAsync(request);
			return JsonSerializer.Deserialize<GameRolesResponse>(await response.Content.ReadAsStringAsync(), new JsonSerializerOptions
			{
				PropertyNameCaseInsensitive = true
			});
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, "Failed to get role info");
			return new GameRolesResponse(-1, ex.Message, null);
		}
	}

	private async Task<List<GameRoleInfo>?> TryGetOverseaRolesFromBindingAsync(string cookie)
	{
		_ = 1;
		try
		{
			using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, "https://api-os-takumi.hoyoverse.com/binding/api/getUserGameRolesByCookie?game_biz=hk4e_global");
			ApplyOverseaHeaders(request, cookie);
			using HttpResponseMessage response = await _httpClient.SendAsync(request);
			GameRolesResponse gameRolesResponse = JsonSerializer.Deserialize<GameRolesResponse>(await response.Content.ReadAsStringAsync(), new JsonSerializerOptions
			{
				PropertyNameCaseInsensitive = true
			});
			if (gameRolesResponse == null || gameRolesResponse.retcode != 0 || gameRolesResponse.data?.list == null || gameRolesResponse.data.list.Count == 0)
			{
				return null;
			}
			return gameRolesResponse.data.list.Select((GameRoleInfo role) => (!string.IsNullOrEmpty(role.region)) ? role : role with
			{
				region = ServerRegion.Resolve(role.game_uid)
			}).ToList();
		}
		catch (Exception exception)
		{
			_logger.LogWarning(exception, "International binding role parse failed, falling back to RoleResolver");
			return null;
		}
	}

	public async Task<UserFullInfoResponse> GetUserFullInfoAsync(string cookie, string serverType)
	{
		_ = 1;
		try
		{
			bool flag = string.Equals(serverType, "os", StringComparison.OrdinalIgnoreCase);
			string requestUri = (flag ? "https://bbs-api-os.hoyolab.com/community/painter/wapi/user/full" : "https://bbs-api.miyoushe.com/user/wapi/getUserFullInfo");
			using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, requestUri);
			if (flag)
			{
				ApplyOverseaHeaders(request, cookie);
			}
			else
			{
				ApplyCommonHeaders(request, cookie);
			}
			using HttpResponseMessage response = await _httpClient.SendAsync(request);
			return JsonSerializer.Deserialize<UserFullInfoResponse>(await response.Content.ReadAsStringAsync(), new JsonSerializerOptions
			{
				PropertyNameCaseInsensitive = true
			});
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, "Failed to get user info");
			return new UserFullInfoResponse(-1, ex.Message, null);
		}
	}

	public async Task<GameRecordCardResponse> GetGameRecordCardAsync(string stuid, string cookie)
	{
		return await Task.FromResult(new GameRecordCardResponse(-1, "UserInfo_FeatureRemoved".GetLocalized(), null));
	}
}
