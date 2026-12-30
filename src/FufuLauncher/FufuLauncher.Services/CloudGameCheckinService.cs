using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using FufuLauncher.Contracts.Services;
using FufuLauncher.Helpers;
using FufuLauncher.Models;

namespace FufuLauncher.Services;

public class CloudGameCheckinService : ICloudGameCheckinService
{
	private readonly HttpClient _httpClient;

	public CloudGameCheckinService()
		: this(new HttpClient(new HttpClientHandler
		{
			UseCookies = false,
			AllowAutoRedirect = false,
			AutomaticDecompression = (DecompressionMethods.GZip | DecompressionMethods.Deflate)
		})
		{
			Timeout = TimeSpan.FromSeconds(30.0)
		})
	{
	}

	internal CloudGameCheckinService(HttpClient httpClient)
	{
		_httpClient = httpClient;
	}

	public async Task<CheckinTypeResult> ExecuteCheckinAsync(string uid, string comboToken)
	{
		CheckinTypeResult result = new CheckinTypeResult
		{
			TypeName = "CheckinCloud_Title".GetLocalized(),
			Executed = true
		};
		if (string.IsNullOrEmpty(comboToken))
		{
			result.Success = false;
			result.Message = "CheckinCloud_MissingCredential".GetLocalized();
			return result;
		}
		try
		{
			JsonElement element;
			try
			{
				element = await RequestWalletAsync(comboToken);
			}
			catch (Exception)
			{
				result.Success = false;
				result.Message = "Status_RequestFailed".GetLocalized();
				return result;
			}
			if (!TryReadInt(element, "retcode", out var value))
			{
				result.Success = false;
				result.Message = "Status_RequestFailed".GetLocalized();
				return result;
			}
			switch (value)
			{
			case -100:
				result.Success = false;
				result.Message = "CheckinCloud_TokenExpired".GetLocalized();
				return result;
			default:
			{
				string value2 = TryGetString(element, "message") ?? "Status_UnknownError".GetLocalized();
				result.Success = false;
				result.Message = $"{value2}({value})";
				return result;
			}
			case 0:
			{
				JsonElement? wallet = TryGetProperty(element, "data");
				if (!wallet.HasValue || wallet.GetValueOrDefault().ValueKind != JsonValueKind.Object)
				{
					result.Success = false;
					result.Message = "Status_RequestFailed".GetLocalized();
					return result;
				}
				int freeTime = GetFreeTime(wallet);
				int num = GetSendFreeTime(wallet);
				if (num <= 0 && freeTime < 600)
				{
					num = await RetryDetectGainedTime(comboToken, freeTime);
				}
				if (num > 0)
				{
					result.Success = true;
					result.SuccessCount++;
					result.Message = string.Format("CheckinCloud_GainedTime".GetLocalized(), num);
					result.Details.Add(string.Format("CheckinCloud_CurrentFreeTime".GetLocalized(), FormatMinutes(freeTime + num)));
				}
				else
				{
					result.Success = true;
					result.SkippedCount++;
					result.Message = "CheckinCloud_AlreadyCheckedIn".GetLocalized();
					result.Details.Add(string.Format("CheckinCloud_CurrentFreeTime".GetLocalized(), FormatMinutes(freeTime)));
				}
				if (wallet.HasValue)
				{
					string arg = TryGetString(wallet.Value, "play_card", "short_msg") ?? "Status_Unknown".GetLocalized();
					int num2 = 0;
					JsonElement? jsonElement = TryGetProperty(wallet.Value, "coin");
					if (jsonElement.HasValue)
					{
						num2 = TryGetInt(jsonElement.Value, "coin_num");
					}
					result.Details.Add(string.Format("CheckinCloud_PlayCardStatus".GetLocalized(), arg, num2));
				}
				break;
			}
			}
		}
		catch (Exception ex2)
		{
			result.Success = false;
			result.Message = string.Format("CheckinCloud_Exception".GetLocalized(), ex2.Message);
		}
		return result;
	}

	private async Task<JsonElement> RequestWalletAsync(string comboToken)
	{
		using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, "https://api-cloudgame.mihoyo.com/hk4e_cg_cn/wallet/wallet/get");
		request.Headers.Add("Host", "api-cloudgame.mihoyo.com");
		request.Headers.Add("Accept", "*/*");
		request.Headers.Add("x-rpc-combo_token", comboToken);
		request.Headers.Add("Accept-Encoding", "gzip, deflate");
		request.Headers.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/99.0.4844.84 Safari/537.36");
		request.Headers.Add("Referer", "https://app.mihoyo.com");
		using HttpResponseMessage response = await _httpClient.SendAsync(request);
		response.EnsureSuccessStatusCode();
		using Stream stream = await response.Content.ReadAsStreamAsync();
		using JsonDocument jsonDocument = await JsonDocument.ParseAsync(stream);
		return jsonDocument.RootElement.Clone();
	}

	private async Task<int> RetryDetectGainedTime(string comboToken, int initialFreeTime)
	{
		await Task.Delay(new Random().Next(3000, 6000));
		JsonElement element;
		try
		{
			element = await RequestWalletAsync(comboToken);
		}
		catch
		{
			return 0;
		}
		if (!TryReadInt(element, "retcode", out var value) || value != 0)
		{
			return 0;
		}
		return Math.Max(GetFreeTime(TryGetProperty(element, "data")) - initialFreeTime, 0);
	}

	private static int GetFreeTime(JsonElement? wallet)
	{
		if (!wallet.HasValue)
		{
			return 0;
		}
		JsonElement? jsonElement = TryGetProperty(wallet.Value, "free_time");
		if (!jsonElement.HasValue)
		{
			return 0;
		}
		return TryGetInt(jsonElement.Value, "free_time");
	}

	private static int GetSendFreeTime(JsonElement? wallet)
	{
		if (!wallet.HasValue)
		{
			return 0;
		}
		JsonElement? jsonElement = TryGetProperty(wallet.Value, "free_time");
		if (!jsonElement.HasValue)
		{
			return 0;
		}
		return TryGetInt(jsonElement.Value, "send_freetime");
	}

	private static string FormatMinutes(int minutes)
	{
		minutes = Math.Max(minutes, 0);
		int num = minutes / 60;
		int num2 = minutes % 60;
		if (num > 0 && num2 > 0)
		{
			return string.Format("CheckinCloud_HoursMinutes".GetLocalized(), num, num2);
		}
		if (num > 0)
		{
			return string.Format("CheckinCloud_HoursOnly".GetLocalized(), num);
		}
		return string.Format("CheckinCloud_MinutesOnly".GetLocalized(), num2);
	}

	internal static bool TryReadInt(JsonElement element, string propertyName, out int value)
	{
		value = 0;
		if (element.ValueKind != JsonValueKind.Object || !element.TryGetProperty(propertyName, out var value2))
		{
			return false;
		}
		if (value2.ValueKind != JsonValueKind.Number)
		{
			if (value2.ValueKind == JsonValueKind.String)
			{
				return int.TryParse(value2.GetString(), out value);
			}
			return false;
		}
		return value2.TryGetInt32(out value);
	}

	private static int TryGetInt(JsonElement element, string propertyName)
	{
		if (!TryReadInt(element, propertyName, out var value))
		{
			return 0;
		}
		return value;
	}

	private static string? TryGetString(JsonElement element, string propertyName)
	{
		try
		{
			return element.GetProperty(propertyName).GetString();
		}
		catch
		{
			return null;
		}
	}

	private static string? TryGetString(JsonElement element, string parentProperty, string childProperty)
	{
		try
		{
			return element.GetProperty(parentProperty).GetProperty(childProperty).GetString();
		}
		catch
		{
			return null;
		}
	}

	private static JsonElement? TryGetProperty(JsonElement element, string propertyName)
	{
		try
		{
			return element.GetProperty(propertyName);
		}
		catch
		{
			return null;
		}
	}
}
