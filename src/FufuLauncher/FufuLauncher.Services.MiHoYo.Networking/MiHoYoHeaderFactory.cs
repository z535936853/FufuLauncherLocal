using System;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using FufuLauncher.Models.MiHoYo.Identity;

namespace FufuLauncher.Services.MiHoYo.Networking;

public static class MiHoYoHeaderFactory
{
	internal static void ApplyCnPassportHeaders(HttpRequestMessage request, string body, string? aigis, string? cookie, DeviceIdentity device)
	{
		request.Headers.TryAddWithoutValidation("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) miHoYoBBS/2.95.1");
		request.Headers.TryAddWithoutValidation("Accept", "application/json");
		request.Headers.TryAddWithoutValidation("Accept-Language", "zh-cn");
		if (!string.IsNullOrEmpty(cookie))
		{
			request.Headers.TryAddWithoutValidation("Cookie", cookie);
		}
		request.Headers.TryAddWithoutValidation("x-rpc-aigis", aigis ?? string.Empty);
		request.Headers.TryAddWithoutValidation("x-rpc-app_id", "bll8iq97cem8");
		request.Headers.TryAddWithoutValidation("x-rpc-app_version", "2.95.1");
		request.Headers.TryAddWithoutValidation("x-rpc-client_type", "2");
		ApplyDeviceIdentityHeaders(request, device, device.DeviceId);
		request.Headers.TryAddWithoutValidation("x-rpc-game_biz", "bbs_cn");
		request.Headers.TryAddWithoutValidation("x-rpc-sdk_version", "2.16.0");
		request.Headers.TryAddWithoutValidation("DS", CalculateDsGen2("JwYDpKvLj6MrMqqYU6jTKF17KNO2PXoS", body));
	}

	public static string CalculateDs1(string salt, string query = "", string body = "")
	{
		long value = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
		int num = Random.Shared.Next(100000, 200000);
		string value2 = ((num == 100000) ? 642367 : num).ToString();
		string value3 = Convert.ToHexString(MD5.HashData(Encoding.UTF8.GetBytes($"salt={salt}&t={value}&r={value2}&b={body}&q={query}"))).ToLowerInvariant();
		return $"{value},{value2},{salt},{value3}";
	}

	public static string CalculateDs2(string salt, string query = "", string body = "")
	{
		long value = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
		int num = Random.Shared.Next(100000, 200000);
		string value2 = ((num == 100000) ? 642367 : num).ToString();
		string value3 = Convert.ToHexString(MD5.HashData(Encoding.UTF8.GetBytes($"salt={salt}&t={value}&r={value2}&b={body}&q={query}"))).ToLowerInvariant();
		return $"{value},{value2},{value3}";
	}

	public static string CalculateDs(string salt, string query, string body, string clientType)
	{
		if (!(clientType == "5"))
		{
			return CalculateDs1(salt, query, body);
		}
		return CalculateDs2(salt, query, body);
	}

	public static string CalculateDsGen2(string salt, string body = "", string query = "")
	{
		long value = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
		string value2 = GenerateLowerAndNumberString(6);
		string value3 = Convert.ToHexString(MD5.HashData(Encoding.UTF8.GetBytes($"salt={salt}&t={value}&r={value2}&b={body}&q={query}"))).ToLowerInvariant();
		return $"{value},{value2},{value3}";
	}

	private static string GenerateLowerAndNumberString(int length)
	{
		return string.Create(length, "abcdefghijklmnopqrstuvwxyz0123456789", delegate(Span<char> span, string state)
		{
			for (int i = 0; i < span.Length; i++)
			{
				span[i] = state[Random.Shared.Next(state.Length)];
			}
		});
	}

	public static void ApplyGameRecordHeaders(HttpRequestMessage request, GameRecordHeaderOptions options)
	{
		request.Headers.Add("Cookie", options.Cookie);
		request.Headers.Add("x-rpc-app_version", options.AppVersion);
		request.Headers.Add("x-rpc-client_type", "5");
		request.Headers.Add("x-rpc-device_id", options.DeviceId);
		request.Headers.Add("x-rpc-device_name", options.DeviceName);
		request.Headers.Add("x-rpc-device_fp", options.DeviceFp);
		request.Headers.Add("x-rpc-sys_version", options.SysVersion);
		if (!string.IsNullOrEmpty(options.ToolVersion))
		{
			request.Headers.Add("x-rpc-tool_verison", options.ToolVersion);
		}
		if (!string.IsNullOrEmpty(options.Page))
		{
			request.Headers.Add("x-rpc-page", options.Page);
		}
		request.Headers.Add("X-Requested-With", "com.mihoyo.hyperion");
		request.Headers.Add("Origin", "https://webstatic.mihoyo.com");
		if (options.ChallengeGame.HasValue)
		{
			request.Headers.Add("x-rpc-challenge_game", options.ChallengeGame.Value.ToString());
		}
		if (!string.IsNullOrEmpty(options.ChallengePath))
		{
			request.Headers.Add("x-rpc-challenge_path", options.ChallengePath);
		}
		if (!string.IsNullOrEmpty(options.Challenge))
		{
			request.Headers.Add("x-rpc-challenge", options.Challenge);
		}
		request.Headers.Add("DS", CalculateDs2(options.DsSalt, options.SortedQuery, options.Body));
		request.Headers.Add("Referer", "https://webstatic.mihoyo.com");
		request.Headers.Add("Accept", "application/json, text/plain, */*");
		request.Headers.UserAgent.ParseAdd(options.UserAgent);
	}

	public static void ApplyDeviceFpHeaders(HttpRequestMessage request, string userAgent = "okhttp/4.9.3")
	{
		request.Headers.UserAgent.ParseAdd(userAgent);
	}

	internal static void ApplyDeviceIdentityHeaders(HttpRequestMessage request, DeviceIdentity device, string deviceId)
	{
		request.Headers.Add("x-rpc-device_id", deviceId);
		if (!string.IsNullOrEmpty(device.DeviceFp))
		{
			request.Headers.Add("x-rpc-device_fp", device.DeviceFp);
		}
		request.Headers.Add("x-rpc-device_name", Uri.EscapeDataString(device.DeviceName));
		request.Headers.Add("x-rpc-device_model", Uri.EscapeDataString(device.Model));
		request.Headers.Add("x-rpc-sys_version", device.SysVersion);
	}
}
