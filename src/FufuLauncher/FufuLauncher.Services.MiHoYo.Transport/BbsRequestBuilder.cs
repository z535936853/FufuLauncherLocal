using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using FufuLauncher.Contracts.Services;
using FufuLauncher.Models.MiHoYo.Identity;
using FufuLauncher.Services.MiHoYo.Networking;

namespace FufuLauncher.Services.MiHoYo.Transport;

public sealed class BbsRequestBuilder : IBbsRequestBuilder
{
	internal enum CookieMode
	{
		Cookie,
		SToken,
		CnWeb
	}

	private const string Page = "v6.6.1-gr-cn_#/ys";

	public HttpRequestMessage Build(AccountContext ctx, BbsRequestScene scene, HttpMethod method, string url, string? body = null, string? challenge = null, BbsRequestOptions? options = null)
	{
		switch (scene)
		{
		case BbsRequestScene.DailyNote:
			return BuildGameRecord(ctx, method, url, body, challenge, options, "xV8v4Qu54lUKrEYFZkJhB8cuOh9Asafs", CookieMode.CnWeb, acceptLanguage: true, "v6.6.1-gr-cn", "v6.6.1-gr-cn_#/ys");
		case BbsRequestScene.DailyNoteWidget:
			return BuildGameRecord(ctx, method, url, body, challenge, options, "t0qEgfub6cvueAPgR5m9aQWWVciEer7v", CookieMode.SToken, acceptLanguage: true);
		case BbsRequestScene.Geetest:
			return BuildGameRecord(ctx, method, url, body, challenge, options, "xV8v4Qu54lUKrEYFZkJhB8cuOh9Asafs", CookieMode.CnWeb, acceptLanguage: false, null, null, "2");
		case BbsRequestScene.GetFpNative:
			return BuildGetFp(ctx, method, url, body);
		case BbsRequestScene.UserFullInfo:
		case BbsRequestScene.CommunitySign:
		case BbsRequestScene.WebLogin:
			throw new NotSupportedException($"BbsRequestScene.{scene} 尚未接入场景化 Builder（BBS 社区系 / 登录系迁移后实现）");
		default:
			throw new ArgumentOutOfRangeException("scene", scene, null);
		}
	}

	private static HttpRequestMessage BuildGameRecord(AccountContext ctx, HttpMethod method, string url, string? body, string? challenge, BbsRequestOptions? options, string dsSalt, CookieMode cookieMode, bool acceptLanguage, string? toolVersion = null, string? page = null, string? defaultChallengeGame = null)
	{
		string cookie = BuildCookieString(ctx.Cookies, cookieMode);
		string text = new Uri(url).Query.TrimStart('?');
		string sortedQuery = string.Join("&", text.Split('&').OrderBy<string, string>((string s) => s, StringComparer.Ordinal));
		HttpRequestMessage httpRequestMessage = new HttpRequestMessage(method, url);
		if (!string.IsNullOrEmpty(body))
		{
			httpRequestMessage.Content = new StringContent(body, Encoding.UTF8, "application/json");
		}
		MiHoYoHeaderFactory.ApplyGameRecordHeaders(httpRequestMessage, new GameRecordHeaderOptions("2.112.0", ctx.UserAgent.Mobile, ctx.Device.BbsDeviceId, ctx.Device.DeviceFp, Uri.EscapeDataString(ctx.Device.DeviceName), ctx.Device.SysVersion, cookie, dsSalt, sortedQuery, body ?? "", challenge, ResolveChallengeGame(options?.ChallengeGame, defaultChallengeGame), options?.ChallengePath, toolVersion, page));
		if (acceptLanguage)
		{
			httpRequestMessage.Headers.Add("Accept-Language", "zh-CN,zh;q=0.9,en-US;q=0.8,en;q=0.7");
		}
		return httpRequestMessage;
	}

	private static HttpRequestMessage BuildGetFp(AccountContext ctx, HttpMethod method, string url, string? body)
	{
		HttpRequestMessage httpRequestMessage = new HttpRequestMessage(method, url);
		if (!string.IsNullOrEmpty(body))
		{
			httpRequestMessage.Content = new StringContent(body, Encoding.UTF8, "application/json");
		}
		MiHoYoHeaderFactory.ApplyDeviceFpHeaders(httpRequestMessage, ctx.UserAgent.OkHttp);
		return httpRequestMessage;
	}

	private static int? ResolveChallengeGame(string? value, string? fallback)
	{
		string text = ((!string.IsNullOrEmpty(value)) ? value : fallback);
		if (text == null || !int.TryParse(text, out var result))
		{
			return null;
		}
		return result;
	}

	internal static string BuildCookieString(IReadOnlyDictionary<string, string> cookies, CookieMode mode)
	{
		if (mode == CookieMode.SToken)
		{
			List<string> list = new List<string>();
			if (cookies.TryGetValue("stoken", out string value) && !string.IsNullOrEmpty(value))
			{
				list.Add("stoken=" + value);
			}
			if (cookies.TryGetValue("mid", out string value2) && !string.IsNullOrEmpty(value2))
			{
				list.Add("mid=" + value2);
			}
			string text = FirstNonEmpty(cookies, "stuid", "account_id", "ltuid_v2");
			if (!string.IsNullOrEmpty(text))
			{
				list.Add("stuid=" + text);
			}
			return string.Join(";", list);
		}
		List<string> full = new List<string>();
		(string, string)? tuple = FirstPair(cookies, "account_id", "account_id_v2");
		(string, string)? tuple2 = FirstPair(cookies, "cookie_token", "cookie_token_v2");
		if (mode == CookieMode.CnWeb && (tuple?.Item1 != "account_id" || tuple2?.Item1 != "cookie_token"))
		{
			(string, string)? tuple3 = FirstPair(cookies, "account_id_v2");
			if (tuple3.HasValue)
			{
				(string, string) valueOrDefault = tuple3.GetValueOrDefault();
				tuple3 = FirstPair(cookies, "cookie_token_v2");
				if (tuple3.HasValue)
				{
					(string, string) valueOrDefault2 = tuple3.GetValueOrDefault();
					(string, string)? tuple4 = valueOrDefault;
					tuple2 = valueOrDefault2;
					tuple = tuple4;
				}
			}
		}
		if (tuple.HasValue)
		{
			(string, string) valueOrDefault3 = tuple.GetValueOrDefault();
			full.Add(valueOrDefault3.Item1 + "=" + valueOrDefault3.Item2);
		}
		if (tuple2.HasValue)
		{
			(string, string) valueOrDefault4 = tuple2.GetValueOrDefault();
			full.Add(valueOrDefault4.Item1 + "=" + valueOrDefault4.Item2);
		}
		if (mode == CookieMode.CnWeb && tuple?.Item1 == "account_id_v2" && tuple2?.Item1 == "cookie_token_v2")
		{
			AddV2Mid("account_mid_v2");
		}
		(string, string)? tuple5 = FirstPair(cookies, "ltoken", "ltoken_v2");
		(string, string)? tuple6 = FirstPair(cookies, "ltuid", "ltuid_v2");
		if (mode == CookieMode.CnWeb && (tuple5?.Item1 != "ltoken" || tuple6?.Item1 != "ltuid"))
		{
			(string, string)? tuple3 = FirstPair(cookies, "ltoken_v2");
			if (tuple3.HasValue)
			{
				(string, string) valueOrDefault5 = tuple3.GetValueOrDefault();
				tuple3 = FirstPair(cookies, "ltuid_v2");
				if (tuple3.HasValue)
				{
					(string, string) valueOrDefault6 = tuple3.GetValueOrDefault();
					(string, string)? tuple7 = valueOrDefault5;
					tuple6 = valueOrDefault6;
					tuple5 = tuple7;
				}
			}
		}
		if (tuple5.HasValue)
		{
			(string, string) valueOrDefault7 = tuple5.GetValueOrDefault();
			if (tuple6.HasValue)
			{
				(string, string) valueOrDefault8 = tuple6.GetValueOrDefault();
				full.Add(valueOrDefault7.Item1 + "=" + valueOrDefault7.Item2);
				full.Add(valueOrDefault8.Item1 + "=" + valueOrDefault8.Item2);
				if (mode == CookieMode.CnWeb && valueOrDefault7.Item1 == "ltoken_v2" && valueOrDefault8.Item1 == "ltuid_v2")
				{
					AddV2Mid("ltmid_v2");
				}
			}
		}
		return string.Join(";", full);
		void AddV2Mid(string key)
		{
			string text2 = FirstNonEmpty(cookies, key, "mid");
			if (text2.Length != 0)
			{
				full.Add(key + "=" + text2);
			}
		}
	}

	private static string FirstNonEmpty(IReadOnlyDictionary<string, string> cookies, params string[] keys)
	{
		foreach (string key in keys)
		{
			if (cookies.TryGetValue(key, out string value) && !string.IsNullOrEmpty(value))
			{
				return value;
			}
		}
		return "";
	}

	private static (string Key, string Value)? FirstPair(IReadOnlyDictionary<string, string> cookies, params string[] keys)
	{
		foreach (string text in keys)
		{
			if (cookies.TryGetValue(text, out string value) && !string.IsNullOrEmpty(value))
			{
				return (text, value);
			}
		}
		return null;
	}
}
