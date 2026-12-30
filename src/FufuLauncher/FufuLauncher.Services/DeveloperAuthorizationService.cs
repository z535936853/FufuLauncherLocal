using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Text.RegularExpressions.Generated;
using System.Threading.Tasks;
using FufuLauncher.Helpers;
using FufuLauncher.Models;

namespace FufuLauncher.Services;

public sealed class DeveloperAuthorizationService
{
	private sealed class RawHttpResponse
	{
		public int StatusCode { get; init; }

		public string Body { get; init; } = string.Empty;

		public bool IsNetworkError { get; init; }

		public string? NetworkErrorMessage { get; init; }
	}

	private const string VerifyHwidUrl = "offline://developer-application/api/verify-hwid";

	private const string ApplyUrl = "offline://developer-application/api/dev-apply";

	private static readonly Uri BaseUri = new Uri("offline://developer-application".TrimEnd('/') + "/", UriKind.Absolute);

	private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions
	{
		PropertyNameCaseInsensitive = true
	};

	private static readonly TimeSpan[] DefaultTransientRetryDelays = new TimeSpan[2]
	{
		TimeSpan.FromMilliseconds(350.0),
		TimeSpan.FromMilliseconds(900.0)
	};

	private readonly HttpClient _httpClient;

	private readonly IReadOnlyList<TimeSpan> _transientRetryDelays;

	public bool IsTemporaryAuthorized { get; set; }

	[GeneratedRegex("^[0-9A-Fa-f]{32}$", RegexOptions.CultureInvariant)]
	[GeneratedCode("System.Text.RegularExpressions.Generator", "8.0.14.42015")]
	private static Regex HwidHexRegex()
	{
		return _003CRegexGenerator_g_003EFA4DF73EECA42E695AD319D8DAA8435F11D21999C32D412968179D54BD0FE5F38__HwidHexRegex_3.Instance;
	}

	[GeneratedRegex("^[1-9]\\d{8,9}$", RegexOptions.CultureInvariant)]
	[GeneratedCode("System.Text.RegularExpressions.Generator", "8.0.14.42015")]
	private static Regex UidDigitsRegex()
	{
		return _003CRegexGenerator_g_003EFA4DF73EECA42E695AD319D8DAA8435F11D21999C32D412968179D54BD0FE5F38__UidDigitsRegex_4.Instance;
	}

	public DeveloperAuthorizationService()
		: this(CreateDefaultHandler())
	{
	}

	internal DeveloperAuthorizationService(HttpMessageHandler handler, IReadOnlyList<TimeSpan>? transientRetryDelays = null)
	{
		_transientRetryDelays = transientRetryDelays ?? DefaultTransientRetryDelays;
		_httpClient = new HttpClient(handler)
		{
			BaseAddress = BaseUri,
			Timeout = TimeSpan.FromSeconds(15.0)
		};
		_httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("FufuLauncher-DevAuth/1.0");
	}

	private static HttpClientHandler CreateDefaultHandler()
	{
		return new HttpClientHandler
		{
			AutomaticDecompression = (DecompressionMethods.GZip | DecompressionMethods.Deflate),
			AllowAutoRedirect = false
		};
	}

	public static bool IsValidHwid(string? hwid)
	{
		if (string.IsNullOrWhiteSpace(hwid) || string.Equals(hwid.Trim(), "Unknown", StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		return HwidHexRegex().IsMatch(hwid.Trim());
	}

	public static bool IsValidUid(string? uid)
	{
		if (!string.IsNullOrWhiteSpace(uid))
		{
			return UidDigitsRegex().IsMatch(uid.Trim());
		}
		return false;
	}

	public static bool IsValidUsername(string? username)
	{
		if (string.IsNullOrWhiteSpace(username))
		{
			return false;
		}
		string text = username.Trim();
		int length = text.Length;
		bool flag = ((length < 1 || length > 32) ? true : false);
		if (flag || text.Contains('<') || text.Contains('>'))
		{
			return false;
		}
		string text2 = text;
		for (length = 0; length < text2.Length; length++)
		{
			if (char.IsControl(text2[length]))
			{
				return false;
			}
		}
		return true;
	}

	public static bool IsValidOptionalGithubUrl(string? github)
	{
		if (string.IsNullOrWhiteSpace(github))
		{
			return true;
		}
		string text = github.Trim();
		if (text.Length > 128 || !Uri.TryCreate(text, UriKind.Absolute, out Uri result))
		{
			return false;
		}
		if (!string.Equals(result.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase) && !string.Equals(result.Scheme, Uri.UriSchemeHttp, StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		if (!string.Equals(result.Host, "github.com", StringComparison.OrdinalIgnoreCase) && !string.Equals(result.Host, "www.github.com", StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		int num = result.AbsolutePath.Trim('/').Split('/', StringSplitOptions.RemoveEmptyEntries).Length;
		if ((uint)(num - 1) <= 1u)
		{
			return true;
		}
		return false;
	}

	public Uri ResolveServiceUri(string relativeOrAbsoluteUrl)
	{
		Uri? uri = TryResolveServiceUri(relativeOrAbsoluteUrl);
		if (uri == null)
		{
			throw new InvalidOperationException("Target URL must use HTTPS on the trusted developer service host.");
		}
		return uri;
	}

	public Uri? TryResolveServiceUri(string? relativeOrAbsoluteUrl)
	{
		if (string.IsNullOrWhiteSpace(relativeOrAbsoluteUrl))
		{
			return null;
		}
		Uri result2;
		if (Uri.TryCreate(relativeOrAbsoluteUrl, UriKind.Absolute, out Uri result))
		{
			result2 = result;
		}
		else if (!Uri.TryCreate(BaseUri, relativeOrAbsoluteUrl.TrimStart('/'), out result2))
		{
			return null;
		}
		if (!string.Equals(result2.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase) || !string.Equals(result2.Host, BaseUri.Host, StringComparison.OrdinalIgnoreCase) || result2.Port != BaseUri.Port)
		{
			return null;
		}
		return result2;
	}

	public Task<bool> IsAuthorizedAsync()
	{
		return Task.FromResult(result: false);
	}

	public Task<DevVerifyStatusResult> GetVerificationStatusAsync(string hwid)
	{
		return Task.FromResult(new DevVerifyStatusResult
		{
			Authorized = false,
			Ok = false,
			Status = "offline",
			Code = "OFFLINE",
			Message = "本地版未连接开发者服务。"
		});
	}

	public async Task<CloudApiResult<CloudChallengeInfo>> StartApplicationAsync(string uid, string username, string hwid, string? github = null)
	{
		string jsonPayload = JsonSerializer.Serialize(new
		{
			uid = (uid ?? string.Empty).Trim(),
			username = (username ?? string.Empty).Trim(),
			hwid = (hwid ?? string.Empty).Trim().ToUpperInvariant(),
			github = (github ?? string.Empty).Trim()
		});
		RawHttpResponse rawHttpResponse = await SendWithTransientRetryAsync(() => CreateJsonRequest(HttpMethod.Post, "offline://developer-application/api/dev-apply", jsonPayload), retryOnTransientFailure: false).ConfigureAwait(continueOnCapturedContext: false);
		return rawHttpResponse.IsNetworkError ? NetworkErrorResult<CloudChallengeInfo>(rawHttpResponse.NetworkErrorMessage) : ParseEnvelope<CloudChallengeInfo>(rawHttpResponse.StatusCode, rawHttpResponse.Body);
	}

	public async Task<CloudApiResult<DevApplySubmissionData>> PollApplicationChallengeAsync(CloudChallengeInfo challenge)
	{
		Uri pollUri = TryResolveServiceUri(challenge?.PollUrl);
		if (pollUri == null || string.IsNullOrWhiteSpace(challenge?.ChallengeSecret))
		{
			return new CloudApiResult<DevApplySubmissionData>
			{
				Ok = false,
				HttpStatusCode = 400,
				Code = "SECURITY_REJECTED",
				Message = "DevAuth_ErrSecurityRejected".GetLocalized()
			};
		}
		string secret = challenge.ChallengeSecret;
		RawHttpResponse rawHttpResponse = await SendWithTransientRetryAsync(delegate
		{
			HttpRequestMessage httpRequestMessage = new HttpRequestMessage(HttpMethod.Get, pollUri);
			httpRequestMessage.Headers.TryAddWithoutValidation("X-Challenge-Secret", secret);
			return httpRequestMessage;
		}, retryOnTransientFailure: true).ConfigureAwait(continueOnCapturedContext: false);
		return rawHttpResponse.IsNetworkError ? NetworkErrorResult<DevApplySubmissionData>(rawHttpResponse.NetworkErrorMessage) : ParseEnvelope<DevApplySubmissionData>(rawHttpResponse.StatusCode, rawHttpResponse.Body);
	}

	public string FormatFriendlyError(string? code, string? message, int statusCode = 0)
	{
		if (string.IsNullOrWhiteSpace(code))
		{
			string.IsNullOrWhiteSpace(message);
		}
		switch (code)
		{
		case "ALREADY_APPROVED":
			return "DevAuth_ErrAlreadyApproved".GetLocalized();
		case "ALREADY_PENDING":
			return "DevAuth_ErrAlreadyPending".GetLocalized();
		case "APPLICATION_REJECTED":
			return "DevAuth_ErrRejected".GetLocalized();
		case "UID_DEVICE_LIMIT":
			return "DevAuth_ErrUidDeviceLimit".GetLocalized();
		case "CAPTCHA_NOT_CONFIGURED":
			return "DevAuth_ErrCaptchaNotConfigured".GetLocalized();
		case "INVALID_UID":
			return "DevAuth_ErrInvalidUid".GetLocalized();
		case "INVALID_USERNAME":
			return "DevAuth_ErrInvalidUsername".GetLocalized();
		case "INVALID_GITHUB":
			return "DevAuth_ErrInvalidGithub".GetLocalized();
		case "INVALID_HWID":
			return "DevAuth_ErrInvalidHwid".GetLocalized();
		case "CAPTCHA_EXPIRED":
		case "CAPTCHA_INVALID":
		case "CHALLENGE_ALREADY_USED":
		case "CAPTCHA_INVALID_PARAMS":
		case "CAPTCHA_FAILED":
		case "CHALLENGE_USED":
		case "CHALLENGE_INVALID":
		case "CHALLENGE_EXPIRED":
		case "CHALLENGE_NOT_FOUND":
			return "CloudSync_ErrCaptchaFailed".GetLocalized();
		case "RATE_LIMITED":
			return "CloudSync_ErrRateLimited".GetLocalized();
		case "QUOTA_EXCEEDED":
			return "CloudSync_ErrQuotaExceeded".GetLocalized();
		case "ORIGIN_FORBIDDEN":
		case "REQUEST_REJECTED":
		case "UNSUPPORTED_MEDIA_TYPE":
		case "BAD_REQUEST":
		case "INVALID_FIELDS":
		case "IP_TEMP_BANNED":
		case "CSRF_MISSING":
		case "CSRF_INVALID":
		case "INVALID_JSON":
		case "INVALID_FORM":
		case "SECURITY_REJECTED":
		case "FORBIDDEN":
		case "IP_BANNED":
		case "HONEYPOT_TRIGGERED":
		case "INVALID_ID":
			return "DevAuth_ErrSecurityRejected".GetLocalized();
		case "GATEWAY_TIMEOUT":
		case "SERVER_MISCONFIGURED":
		case "CAPTCHA_UPSTREAM_ERROR":
		case "BAD_GATEWAY":
		case "UPSTREAM_ERROR":
		case "INTERNAL_ERROR":
		case "SERVICE_UNAVAILABLE":
			return "CloudSync_ErrServiceUnavailable".GetLocalized();
		case "NETWORK_ERROR":
			return "Settings_NetworkError".GetLocalized();
		default:
			if (statusCode >= 500)
			{
				return "CloudSync_ErrServiceUnavailable".GetLocalized();
			}
			if (statusCode == 429)
			{
				return "CloudSync_ErrRateLimited".GetLocalized();
			}
			return "CloudSync_ErrGeneric".GetLocalized();
		}
	}

	private async Task<RawHttpResponse> SendWithTransientRetryAsync(Func<HttpRequestMessage> requestFactory, bool retryOnTransientFailure)
	{
		int maxRetryCount = (retryOnTransientFailure ? _transientRetryDelays.Count : 0);
		for (int attempt = 0; attempt <= maxRetryCount; attempt++)
		{
			try
			{
				using HttpRequestMessage req = requestFactory();
				using HttpResponseMessage resp = await _httpClient.SendAsync(req).ConfigureAwait(continueOnCapturedContext: false);
				string body = await resp.Content.ReadAsStringAsync().ConfigureAwait(continueOnCapturedContext: false);
				if (attempt >= maxRetryCount || !IsTransientGatewayStatus(resp.StatusCode))
				{
					return new RawHttpResponse
					{
						StatusCode = (int)resp.StatusCode,
						Body = body
					};
				}
				await Task.Delay(_transientRetryDelays[attempt]).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (HttpRequestException ex) when (((Func<bool>)delegate
			{
				// Could not convert BlockContainer to single expression
				_ = ex;
				return attempt < maxRetryCount;
			}).Invoke())
			{
				await Task.Delay(_transientRetryDelays[attempt]).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (Exception ex2)
			{
				return new RawHttpResponse
				{
					IsNetworkError = true,
					NetworkErrorMessage = ex2.Message
				};
			}
		}
		return new RawHttpResponse
		{
			IsNetworkError = true,
			NetworkErrorMessage = "Transient retry attempts exhausted."
		};
	}

	private static HttpRequestMessage CreateJsonRequest(HttpMethod method, string absoluteOrRelativeUrl, string jsonPayload)
	{
		return new HttpRequestMessage(method, absoluteOrRelativeUrl)
		{
			Content = new StringContent(jsonPayload, Encoding.UTF8, "application/json")
		};
	}

	private static bool IsTransientGatewayStatus(HttpStatusCode statusCode)
	{
		if ((uint)(statusCode - 502) <= 2u)
		{
			return true;
		}
		return false;
	}

	private static bool LooksLikeJsonObjectStart(string? rawBody)
	{
		if (string.IsNullOrWhiteSpace(rawBody))
		{
			return false;
		}
		foreach (char c in rawBody)
		{
			if (!char.IsWhiteSpace(c))
			{
				return c == '{';
			}
		}
		return false;
	}

	private static (string Code, string ResourceKey) MapUpstreamHttpError(int statusCode)
	{
		if (statusCode >= 500)
		{
			return statusCode switch
			{
				502 => (Code: "BAD_GATEWAY", ResourceKey: "CloudSync_ErrServiceUnavailable"), 
				503 => (Code: "SERVICE_UNAVAILABLE", ResourceKey: "CloudSync_ErrServiceUnavailable"), 
				504 => (Code: "GATEWAY_TIMEOUT", ResourceKey: "CloudSync_ErrServiceUnavailable"), 
				_ => (Code: "UPSTREAM_ERROR", ResourceKey: "CloudSync_ErrServiceUnavailable"), 
			};
		}
		return statusCode switch
		{
			429 => (Code: "RATE_LIMITED", ResourceKey: "CloudSync_ErrRateLimited"), 
			403 => (Code: "SECURITY_REJECTED", ResourceKey: "DevAuth_ErrSecurityRejected"), 
			_ => (Code: "INVALID_RESPONSE", ResourceKey: "CloudSync_ErrGeneric"), 
		};
	}

	private static CloudApiResult<T> NetworkErrorResult<T>(string? message)
	{
		return new CloudApiResult<T>
		{
			Ok = false,
			HttpStatusCode = 0,
			Code = "NETWORK_ERROR",
			Message = (message ?? "Settings_NetworkError".GetLocalized())
		};
	}

	private static CloudApiResult<T> ParseEnvelope<T>(int statusCode, string rawBody)
	{
		if (!LooksLikeJsonObjectStart(rawBody))
		{
			var (code, resourceKey) = MapUpstreamHttpError(statusCode);
			return new CloudApiResult<T>
			{
				Ok = false,
				HttpStatusCode = statusCode,
				Code = code,
				Message = resourceKey.GetLocalized()
			};
		}
		try
		{
			CloudApiEnvelope cloudApiEnvelope = JsonSerializer.Deserialize<CloudApiEnvelope>(rawBody, JsonOptions);
			if (cloudApiEnvelope != null)
			{
				T data = default(T);
				CloudChallengeInfo cloudChallengeInfo = null;
				if (cloudApiEnvelope.Data.HasValue && cloudApiEnvelope.Data.Value.ValueKind == JsonValueKind.Object)
				{
					if (statusCode == 202 && string.Equals(cloudApiEnvelope.Code, "CAPTCHA_REQUIRED", StringComparison.Ordinal))
					{
						cloudChallengeInfo = cloudApiEnvelope.Data.Value.Deserialize<CloudChallengeInfo>(JsonOptions);
						if (typeof(T) == typeof(CloudChallengeInfo))
						{
							data = (T)(object)cloudChallengeInfo;
						}
					}
					else
					{
						data = cloudApiEnvelope.Data.Value.Deserialize<T>(JsonOptions);
					}
				}
				return new CloudApiResult<T>
				{
					Ok = cloudApiEnvelope.Ok,
					HttpStatusCode = statusCode,
					Code = (cloudApiEnvelope.Code ?? string.Empty),
					Message = (cloudApiEnvelope.Message ?? string.Empty),
					Data = data,
					Challenge = cloudChallengeInfo
				};
			}
			var (code2, resourceKey2) = MapUpstreamHttpError(statusCode);
			return new CloudApiResult<T>
			{
				Ok = false,
				HttpStatusCode = statusCode,
				Code = code2,
				Message = resourceKey2.GetLocalized()
			};
		}
		catch (Exception)
		{
			string code3;
			string resourceKey3;
			if (statusCode >= 500)
			{
				(code3, resourceKey3) = MapUpstreamHttpError(statusCode);
			}
			else
			{
				code3 = "PARSE_ERROR";
				resourceKey3 = "CloudSync_ErrGeneric";
			}
			return new CloudApiResult<T>
			{
				Ok = false,
				HttpStatusCode = statusCode,
				Code = code3,
				Message = resourceKey3.GetLocalized()
			};
		}
	}

	private static string? TryGetStringProperty(JsonElement element, string propertyName)
	{
		if (element.TryGetProperty(propertyName, out var value) && value.ValueKind == JsonValueKind.String)
		{
			return value.GetString();
		}
		return null;
	}
}
