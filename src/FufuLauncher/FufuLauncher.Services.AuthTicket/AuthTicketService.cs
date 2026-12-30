using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using FufuLauncher.Helpers;
using FufuLauncher.Services.MiHoYo.Passport;
using FufuLauncher.Services.MiHoYo.Transport;

namespace FufuLauncher.Services.AuthTicket;

public sealed class AuthTicketService : IAuthTicketService
{
	private readonly AccountManager _accountManager;

	public AuthTicketService(AccountManager accountManager)
	{
		_accountManager = accountManager;
	}

	public async Task<AuthTicketResult> CreateAuthTicketAsync(string accountId)
	{
		AuthTicketResult result = new AuthTicketResult();
		try
		{
			Dictionary<string, string> dictionary = await _accountManager.LoadCookiesAsync(accountId);
			if (dictionary == null || dictionary.Count == 0)
			{
				result.ErrorMessage = "AuthTicket_NotLoggedIn".GetLocalized();
				return result;
			}
			dictionary.TryGetValue("stoken", out var value);
			dictionary.TryGetValue("mid", out var value2);
			string firstNonEmpty = GetFirstNonEmpty(dictionary, "stuid", "account_id", "ltuid_v2", "account_id_v2");
			if (string.IsNullOrEmpty(value))
			{
				result.ErrorMessage = "AuthTicket_SessionExpired".GetLocalized();
				return result;
			}
			if (string.IsNullOrEmpty(value2))
			{
				result.ErrorMessage = "AuthTicket_SessionExpired".GetLocalized();
				return result;
			}
			bool flag = accountId.StartsWith("os", StringComparison.OrdinalIgnoreCase);
			string requestUri;
			string content;
			if (flag)
			{
				requestUri = "https://sg-public-api.hoyoverse.com/account/ma-verifier/api/createAuthTicketBySToken";
				content = JsonSerializer.Serialize(new AuthTicketRequestOversea
				{
					BizName = "hk4e_global",
					Mid = value2,
					SToken = value
				});
			}
			else
			{
				requestUri = "https://passport-api.mihoyo.com/account/ma-cn-verifier/app/createAuthTicketByGameBiz";
				if (string.IsNullOrEmpty(firstNonEmpty) || !int.TryParse(firstNonEmpty, CultureInfo.InvariantCulture, out var result2))
				{
					result.ErrorMessage = "AuthTicket_SessionExpired".GetLocalized();
					return result;
				}
				content = JsonSerializer.Serialize(new AuthTicketRequest
				{
					GameBiz = "hk4e_cn",
					Mid = value2,
					SToken = value,
					Uid = result2
				});
			}
			using HttpClient httpClient = new HttpClient();
			using HttpRequestMessage httpRequest = new HttpRequestMessage(HttpMethod.Post, requestUri);
			httpRequest.Content = new StringContent(content, Encoding.UTF8, "application/json");
			ApplyHoyoPlayHeaders(httpRequest, dictionary, flag);
			HttpResponseMessage response = await httpClient.SendAsync(httpRequest);
			string json = await response.Content.ReadAsStringAsync();
			if (!response.IsSuccessStatusCode)
			{
				result.ErrorMessage = string.Format("AuthTicket_HttpError_Format".GetLocalized(), (int)response.StatusCode);
				return result;
			}
			MihoyoApiResponse<AuthTicketData> mihoyoApiResponse = JsonSerializer.Deserialize<MihoyoApiResponse<AuthTicketData>>(json);
			if (mihoyoApiResponse == null)
			{
				result.ErrorMessage = "AuthTicket_ParseError".GetLocalized();
				return result;
			}
			if (mihoyoApiResponse.RetCode != 0)
			{
				result.ErrorMessage = string.Format("AuthTicket_ApiError_Format".GetLocalized(), mihoyoApiResponse.RetCode, mihoyoApiResponse.Message);
				return result;
			}
			if (mihoyoApiResponse.Data == null || string.IsNullOrEmpty(mihoyoApiResponse.Data.Ticket))
			{
				result.ErrorMessage = "AuthTicket_NoTicket".GetLocalized();
				return result;
			}
			result.Success = true;
			result.Ticket = mihoyoApiResponse.Data.Ticket;
			return result;
		}
		catch (Exception ex)
		{
			result.ErrorMessage = string.Format("AuthTicket_RequestException_Format".GetLocalized(), ex.Message);
			return result;
		}
	}

	private static void ApplyHoyoPlayHeaders(HttpRequestMessage request, IReadOnlyDictionary<string, string> cookies, bool isOversea)
	{
		request.Headers.UserAgent.ParseAdd("HYPContainer/1.1.4.133");
		request.Headers.Accept.ParseAdd("application/json");
		if (isOversea)
		{
			request.Headers.Add("x-rpc-app_id", "ddxf6vlr1reo");
			request.Headers.Add("x-rpc-client_type", "3");
			request.Headers.Add("x-rpc-device_id", PassportDeviceId.Generate53());
			return;
		}
		request.Headers.Add("x-rpc-app_id", "ddxf5dufpuyo");
		request.Headers.Add("x-rpc-client_type", "3");
		string value = BbsRequestBuilder.BuildCookieString(cookies, BbsRequestBuilder.CookieMode.CnWeb);
		if (!string.IsNullOrEmpty(value))
		{
			request.Headers.Add("Cookie", value);
		}
	}

	private static string GetFirstNonEmpty(IReadOnlyDictionary<string, string> dict, params string[] keys)
	{
		foreach (string key in keys)
		{
			if (dict.TryGetValue(key, out string value) && !string.IsNullOrEmpty(value))
			{
				return value;
			}
		}
		return string.Empty;
	}
}
