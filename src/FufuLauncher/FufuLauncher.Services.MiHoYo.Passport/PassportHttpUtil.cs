using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;
using FufuLauncher.Helpers;
using FufuLauncher.Models.MiHoYo.Passport;

namespace FufuLauncher.Services.MiHoYo.Passport;

internal static class PassportHttpUtil
{
	private sealed class ExchangeResponse<TData>
	{
		[JsonPropertyName("retcode")]
		public int? RetCode { get; set; }

		[JsonPropertyName("data")]
		public TData? Data { get; set; }
	}

	public static string? GetSingleHeader(HttpResponseMessage response, string headerName)
	{
		if (!response.Headers.TryGetValues(headerName, out IEnumerable<string> values))
		{
			return null;
		}
		return values.FirstOrDefault();
	}

	public static async Task<PassportResponse<TData>> DeserializeAsync<TData>(HttpResponseMessage response, CancellationToken token)
	{
		string json = await response.Content.ReadAsStringAsync(token).ConfigureAwait(continueOnCapturedContext: false);
		try
		{
			return JsonSerializer.Deserialize<PassportResponse<TData>>(json) ?? CreateFailure<TData>("Passport_ParseResponseFailed".GetLocalized());
		}
		catch (JsonException ex)
		{
			return CreateFailure<TData>(string.Format("Passport_ParseResponseFailedDetail_Format".GetLocalized(), ex.Message));
		}
	}

	public static async Task<PassportResponse> DeserializeAsync(HttpResponseMessage response, CancellationToken token)
	{
		string json = await response.Content.ReadAsStringAsync(token).ConfigureAwait(continueOnCapturedContext: false);
		try
		{
			return JsonSerializer.Deserialize<PassportResponse>(json) ?? CreateFailure("Passport_ParseResponseFailed".GetLocalized());
		}
		catch (JsonException ex)
		{
			return CreateFailure(string.Format("Passport_ParseResponseFailedDetail_Format".GetLocalized(), ex.Message));
		}
	}

	internal static async Task<TData?> DeserializeExchangeAsync<TData>(HttpResponseMessage response, CancellationToken token) where TData : class
	{
		string json = await response.Content.ReadAsStringAsync(token).ConfigureAwait(continueOnCapturedContext: false);
		try
		{
			ExchangeResponse<TData> exchangeResponse = JsonSerializer.Deserialize<ExchangeResponse<TData>>(json);
			return (exchangeResponse != null && exchangeResponse.RetCode == 0) ? exchangeResponse.Data : null;
		}
		catch (JsonException)
		{
			return null;
		}
	}

	private static PassportResponse<TData> CreateFailure<TData>(string message)
	{
		return new PassportResponse<TData>
		{
			Message = message
		};
	}

	private static PassportResponse CreateFailure(string message)
	{
		return new PassportResponse
		{
			Message = message
		};
	}
}
