using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Text.RegularExpressions.Generated;
using System.Threading;
using System.Threading.Tasks;
using FufuLauncher.Constants;
using FufuLauncher.Contracts.Services;
using FufuLauncher.Helpers;
using FufuLauncher.Models;

namespace FufuLauncher.Services;

public sealed class CloudSyncService : ICloudSyncService
{
	private sealed class RawHttpResponse
	{
		public int StatusCode { get; init; }

		public bool IsSuccessStatusCode { get; init; }

		public string Body { get; init; } = string.Empty;

		public TimeSpan? RetryAfter { get; init; }

		public string? DataType { get; init; }

		public string? Slot { get; init; }

		public string? Sha256 { get; init; }

		public long? CompressedBytes { get; init; }

		public long? RawBytes { get; init; }

		public bool IsNetworkError { get; init; }

		public string? NetworkErrorMessage { get; init; }
	}

	private const string ServiceBaseUrl = "offline://cloud";

	private const string SessionFileName = "fufu_cloud_session.dat";

	private static readonly Uri BaseUri = new Uri("offline://cloud/", UriKind.Absolute);

	private static readonly byte[] DpapiEntropy = Encoding.UTF8.GetBytes("FufuLauncher.CloudSync.Session.v1");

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

	private readonly SemaphoreSlim _authLock = new SemaphoreSlim(1, 1);

	private readonly string _sessionFilePath;

	private readonly IReadOnlyList<TimeSpan> _transientRetryDelays;

	private string _email = string.Empty;

	private string _stoken = string.Empty;

	private long _stokenExpiresAtUnix;

	private string _ltoken = string.Empty;

	private long _ltokenExpiresAtUnix;

	private string _accountStatus = "unknown";

	private bool _isLocked;

	private string? _lockedAt;

	private string? _lastStartupMessage;

	public bool IsLoggedIn
	{
		get
		{
			if (!string.IsNullOrWhiteSpace(_stoken))
			{
				return !IsStokenExpiredLocally();
			}
			return false;
		}
	}

	public bool HasLtoken
	{
		get
		{
			if (!string.IsNullOrWhiteSpace(_ltoken))
			{
				return !IsLtokenExpiredLocally();
			}
			return false;
		}
	}

	public string CurrentEmail => _email;

	public string AccountStatus => _accountStatus;

	public bool IsLocked => _isLocked;

	public string? LockedAt => _lockedAt;

	public string? LastStartupMessage => _lastStartupMessage;

	public event EventHandler? SessionChanged;

	public async Task<CloudApiResult<CloudQuotaData>> GetQuotaAsync()
	{
		CloudApiResult<CloudQuotaData> cloudApiResult = await SendAuthenticatedJsonAsync<CloudQuotaData>(HttpMethod.Get, "/api/data/quota");
		MarkLockedIf423(cloudApiResult.HttpStatusCode, cloudApiResult.Code);
		return cloudApiResult;
	}

	public async Task<CloudApiResult<CloudActivationResultData>> ActivateCodeAsync(string code)
	{
		CloudApiResult<CloudActivationResultData> cloudApiResult = await SendAuthenticatedJsonAsync<CloudActivationResultData>(HttpMethod.Post, "/api/data/activate", new
		{
			code = code.Trim()
		});
		MarkLockedIf423(cloudApiResult.HttpStatusCode, cloudApiResult.Code);
		return cloudApiResult;
	}

	public async Task<CloudApiResult<CloudArchiveListData>> ListArchivesAsync(string? typeFilter = null)
	{
		string path = ((string.IsNullOrWhiteSpace(typeFilter) || string.Equals(typeFilter, "all", StringComparison.OrdinalIgnoreCase)) ? "/api/data/list" : ApiEndpoints.GetCloudSyncDataListPath(typeFilter));
		CloudApiResult<CloudArchiveListData> cloudApiResult = await SendAuthenticatedJsonAsync<CloudArchiveListData>(HttpMethod.Get, path);
		MarkLockedIf423(cloudApiResult.HttpStatusCode, cloudApiResult.Code);
		return cloudApiResult;
	}

	public async Task<CloudApiResult<CloudUploadResultData>> UploadArchiveAsync(string dataType, string slot, string jsonContent, bool overwrite = true)
	{
		string normalizedType = (dataType ?? string.Empty).Trim().ToLowerInvariant();
		bool flag;
		switch (normalizedType)
		{
		case "uiaf":
		case "uigf":
		case "playtime":
		case "challenge":
			flag = true;
			break;
		default:
			flag = false;
			break;
		}
		if (!flag)
		{
			return new CloudApiResult<CloudUploadResultData>
			{
				Ok = false,
				HttpStatusCode = 400,
				Code = "INVALID_DATA_TYPE",
				Message = "CloudSync_ErrUnsupportedDataType".GetLocalized()
			};
		}
		string trimmedSlot = (slot ?? string.Empty).Trim();
		if (!IsValidSlotName(trimmedSlot))
		{
			return new CloudApiResult<CloudUploadResultData>
			{
				Ok = false,
				HttpStatusCode = 400,
				Code = "INVALID_DATA_SLOT",
				Message = FormatFriendlyError("INVALID_DATA_SLOT", null, 400)
			};
		}
		RawHttpResponse rawHttpResponse = await SendAuthenticatedRawAsync((string token) => new HttpRequestMessage(HttpMethod.Post, "/api/data/upload")
		{
			Headers = 
			{
				{ "X-LToken", token },
				{ "X-Data-Type", normalizedType },
				{ "X-Data-Slot", trimmedSlot },
				{
					"X-Overwrite",
					overwrite ? "true" : "false"
				}
			},
			Content = new StringContent(jsonContent, Encoding.UTF8, "application/json")
		}, overwrite);
		if (rawHttpResponse == null)
		{
			return UnauthorizedResult<CloudUploadResultData>();
		}
		if (rawHttpResponse.IsNetworkError)
		{
			return NetworkErrorResult<CloudUploadResultData>(rawHttpResponse.NetworkErrorMessage);
		}
		CloudApiResult<CloudUploadResultData> cloudApiResult = ParseEnvelope<CloudUploadResultData>(rawHttpResponse.StatusCode, rawHttpResponse.Body, rawHttpResponse.RetryAfter);
		MarkLockedIf423(cloudApiResult.HttpStatusCode, cloudApiResult.Code);
		return cloudApiResult;
	}

	public async Task<CloudPullResult> PullArchiveAsync(string dataType, string slot)
	{
		string payload = JsonSerializer.Serialize(new
		{
			type = dataType.Trim().ToLowerInvariant(),
			slot = slot.Trim()
		});
		RawHttpResponse rawHttpResponse = await SendAuthenticatedRawAsync((string token) => new HttpRequestMessage(HttpMethod.Post, "/api/data/pull")
		{
			Headers = { { "X-LToken", token } },
			Content = new StringContent(payload, Encoding.UTF8, "application/json")
		}, retryOnTransientFailure: true);
		if (rawHttpResponse == null)
		{
			return new CloudPullResult
			{
				Ok = false,
				HttpStatusCode = 403,
				Code = "FORBIDDEN",
				Message = "CloudSync_ErrAuthRequired".GetLocalized()
			};
		}
		if (rawHttpResponse.IsNetworkError)
		{
			return new CloudPullResult
			{
				Ok = false,
				HttpStatusCode = 0,
				Code = "NETWORK_ERROR",
				Message = (rawHttpResponse.NetworkErrorMessage ?? string.Empty)
			};
		}
		if (rawHttpResponse.IsSuccessStatusCode)
		{
			if (!LooksLikeJsonValueStart(rawHttpResponse.Body, objectOnly: false))
			{
				return new CloudPullResult
				{
					Ok = false,
					HttpStatusCode = rawHttpResponse.StatusCode,
					Code = "INVALID_RESPONSE",
					Message = "CloudSync_ErrServiceUnavailable".GetLocalized()
				};
			}
			return new CloudPullResult
			{
				Ok = true,
				HttpStatusCode = rawHttpResponse.StatusCode,
				Code = "PULL_SUCCESS",
				DataType = (rawHttpResponse.DataType ?? dataType),
				Slot = (rawHttpResponse.Slot ?? slot),
				Sha256 = (rawHttpResponse.Sha256 ?? string.Empty),
				CompressedBytes = rawHttpResponse.CompressedBytes.GetValueOrDefault(),
				RawBytes = (rawHttpResponse.RawBytes ?? Encoding.UTF8.GetByteCount(rawHttpResponse.Body)),
				JsonContent = rawHttpResponse.Body
			};
		}
		CloudApiResult<object> cloudApiResult = ParseEnvelope<object>(rawHttpResponse.StatusCode, rawHttpResponse.Body, rawHttpResponse.RetryAfter);
		MarkLockedIf423(cloudApiResult.HttpStatusCode, cloudApiResult.Code);
		return new CloudPullResult
		{
			Ok = false,
			HttpStatusCode = cloudApiResult.HttpStatusCode,
			Code = cloudApiResult.Code,
			Message = cloudApiResult.Message
		};
	}

	public async Task<CloudApiResult<CloudRenameResultData>> RenameArchiveAsync(string dataType, string oldSlot, string newSlot, bool overwrite = false)
	{
		string text = (newSlot ?? string.Empty).Trim();
		if (!IsValidSlotName(text))
		{
			return new CloudApiResult<CloudRenameResultData>
			{
				Ok = false,
				HttpStatusCode = 400,
				Code = "INVALID_DATA_SLOT",
				Message = FormatFriendlyError("INVALID_DATA_SLOT", null, 400)
			};
		}
		CloudApiResult<CloudRenameResultData> cloudApiResult = await SendAuthenticatedJsonAsync<CloudRenameResultData>(HttpMethod.Post, "/api/data/rename", new
		{
			type = dataType.Trim().ToLowerInvariant(),
			old_slot = oldSlot.Trim(),
			new_slot = text,
			overwrite = overwrite
		});
		MarkLockedIf423(cloudApiResult.HttpStatusCode, cloudApiResult.Code);
		return cloudApiResult;
	}

	public async Task<CloudApiResult<CloudDeleteResultData>> DeleteArchiveAsync(string dataType, string slot)
	{
		CloudApiResult<CloudDeleteResultData> cloudApiResult = await SendAuthenticatedJsonAsync<CloudDeleteResultData>(HttpMethod.Post, "/api/data/delete", new
		{
			type = dataType.Trim().ToLowerInvariant(),
			slot = slot.Trim()
		});
		MarkLockedIf423(cloudApiResult.HttpStatusCode, cloudApiResult.Code);
		return cloudApiResult;
	}

	public async Task<CloudApiResult<CloudDeleteAllResultData>> DeleteAllDataAsync()
	{
		CloudApiResult<CloudDeleteAllResultData> cloudApiResult = await SendAuthenticatedJsonAsync<CloudDeleteAllResultData>(HttpMethod.Post, "/api/data/delete-all", new
		{
			confirm = true
		});
		MarkLockedIf423(cloudApiResult.HttpStatusCode, cloudApiResult.Code);
		return cloudApiResult;
	}

	public Task<CloudApiResult<CloudChallengeInfo>> StartLoginAsync(string email, string password)
	{
		return SendAnonymousJsonAsync<CloudChallengeInfo>(HttpMethod.Post, "/api/auth/login", new
		{
			email = email.Trim(),
			password = password
		}, true);
	}

	public Task<CloudApiResult<CloudChallengeInfo>> StartRegisterSendCodeAsync(string email)
	{
		return SendAnonymousJsonAsync<CloudChallengeInfo>(HttpMethod.Post, "/api/auth/register/send-code", new
		{
			email = email.Trim()
		});
	}

	public async Task<CloudApiResult<CloudLoginSessionData>> ConfirmRegisterAsync(string email, string password, string code)
	{
		string trimmedEmail = email.Trim();
		CloudApiResult<CloudLoginSessionData> cloudApiResult = await SendAnonymousJsonAsync<CloudLoginSessionData>(HttpMethod.Post, "/api/auth/register/confirm", new
		{
			email = trimmedEmail,
			password = password,
			code = code.Trim()
		});
		if (cloudApiResult.Ok && cloudApiResult.Data != null)
		{
			ApplyLoginSession(trimmedEmail, cloudApiResult.Data);
		}
		return cloudApiResult;
	}

	public Task<CloudApiResult<CloudChallengeInfo>> StartResetPasswordSendCodeAsync(string email)
	{
		return SendAnonymousJsonAsync<CloudChallengeInfo>(HttpMethod.Post, "/api/auth/reset-password/send-code", new
		{
			email = email.Trim()
		});
	}

	public Task<CloudApiResult<object>> ConfirmResetPasswordAsync(string email, string code, string newPassword)
	{
		return SendAnonymousJsonAsync<object>(HttpMethod.Post, "/api/auth/reset-password/confirm", new
		{
			email = email.Trim(),
			code = code.Trim(),
			new_password = newPassword
		});
	}

	public async Task<CloudApiResult<T>> PollChallengeAsync<T>(string pollUrl, string challengeSecret)
	{
		RawHttpResponse rawHttpResponse = await SendWithTransientRetryAsync(() => new HttpRequestMessage(HttpMethod.Get, ResolveServiceUri(pollUrl))
		{
			Headers = { { "X-Challenge-Secret", challengeSecret } }
		}, retryOnTransientFailure: true);
		return rawHttpResponse.IsNetworkError ? NetworkErrorResult<T>(rawHttpResponse.NetworkErrorMessage) : ParseEnvelope<T>(rawHttpResponse.StatusCode, rawHttpResponse.Body, rawHttpResponse.RetryAfter);
	}

	public void ApplyLoginSession(string email, CloudLoginSessionData loginData)
	{
		long num = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
		_email = (string.IsNullOrWhiteSpace(email) ? _email : email.Trim());
		_stoken = loginData.Stoken;
		_stokenExpiresAtUnix = ((loginData.StokenExpiresIn > 0) ? (num + loginData.StokenExpiresIn) : 0);
		_ltoken = loginData.Ltoken;
		_ltokenExpiresAtUnix = ((loginData.LtokenExpiresIn > 0) ? (num + loginData.LtokenExpiresIn) : 0);
		_accountStatus = ((!string.IsNullOrWhiteSpace(loginData.AccountStatus)) ? loginData.AccountStatus : (loginData.Locked ? "locked" : "active"));
		_isLocked = loginData.Locked || string.Equals(_accountStatus, "locked", StringComparison.OrdinalIgnoreCase);
		_lockedAt = loginData.LockedAt;
		_lastStartupMessage = null;
		SavePersistedSession();
		RaiseSessionChanged();
	}

	public async Task<CloudApiResult<CloudLtokenIssueData>> RotateLtokenAsync()
	{
		return await RotateLtokenInternalAsync(null);
	}

	private async Task<CloudApiResult<CloudLtokenIssueData>> RotateLtokenInternalAsync(string? staleLtoken)
	{
		await _authLock.WaitAsync();
		try
		{
			if (!string.IsNullOrEmpty(staleLtoken) && !string.IsNullOrEmpty(_ltoken) && !string.Equals(_ltoken, staleLtoken, StringComparison.Ordinal) && !IsLtokenExpiredLocally())
			{
				return new CloudApiResult<CloudLtokenIssueData>
				{
					Ok = true,
					HttpStatusCode = 200,
					Code = "LTOKEN_REUSED",
					Data = new CloudLtokenIssueData
					{
						Ltoken = _ltoken,
						AccountStatus = _accountStatus,
						Locked = _isLocked,
						LockedAt = _lockedAt
					}
				};
			}
			if (string.IsNullOrWhiteSpace(_stoken) || IsStokenExpiredLocally())
			{
				ClearSessionState(clearEmail: false);
				return new CloudApiResult<CloudLtokenIssueData>
				{
					Ok = false,
					HttpStatusCode = 403,
					Code = "FORBIDDEN",
					Message = "CloudSync_ErrAuthRequired".GetLocalized()
				};
			}
			RawHttpResponse rawHttpResponse = await SendWithTransientRetryAsync(() => new HttpRequestMessage(HttpMethod.Post, "/api/auth/ltoken")
			{
				Headers = { { "X-SToken", _stoken } },
				Content = new StringContent("{}", Encoding.UTF8, "application/json")
			}, retryOnTransientFailure: true);
			if (rawHttpResponse.IsNetworkError)
			{
				return NetworkErrorResult<CloudLtokenIssueData>(rawHttpResponse.NetworkErrorMessage);
			}
			CloudApiResult<CloudLtokenIssueData> cloudApiResult = ParseEnvelope<CloudLtokenIssueData>(rawHttpResponse.StatusCode, rawHttpResponse.Body, rawHttpResponse.RetryAfter);
			if (cloudApiResult.Ok && cloudApiResult.Data != null && !string.IsNullOrWhiteSpace(cloudApiResult.Data.Ltoken))
			{
				long num = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
				_ltoken = cloudApiResult.Data.Ltoken;
				_ltokenExpiresAtUnix = ((cloudApiResult.Data.ExpiresIn > 0) ? (num + cloudApiResult.Data.ExpiresIn) : 0);
				_accountStatus = ((!string.IsNullOrWhiteSpace(cloudApiResult.Data.AccountStatus)) ? cloudApiResult.Data.AccountStatus : (cloudApiResult.Data.Locked ? "locked" : "active"));
				_isLocked = cloudApiResult.Data.Locked || string.Equals(_accountStatus, "locked", StringComparison.OrdinalIgnoreCase);
				_lockedAt = cloudApiResult.Data.LockedAt;
				RaiseSessionChanged();
			}
			else if (rawHttpResponse.StatusCode == 403)
			{
				ClearSessionState(clearEmail: false);
			}
			return cloudApiResult;
		}
		finally
		{
			_authLock.Release();
		}
	}

	public async Task<CloudApiResult<object>> LogoutAsync(bool revokeStoken = false)
	{
		CloudApiResult<object> result = ((!HasLtoken) ? new CloudApiResult<object>
		{
			Ok = true,
			HttpStatusCode = 200,
			Code = "LOGOUT_LOCAL"
		} : (await SendAuthenticatedJsonAsync<object>(HttpMethod.Post, "/api/auth/logout", new
		{
			revoke_stoken = revokeStoken
		})));
		_ltoken = string.Empty;
		_ltokenExpiresAtUnix = 0L;
		if (revokeStoken)
		{
			ClearSessionState(clearEmail: false);
		}
		else
		{
			ClearSessionState(clearEmail: false);
		}
		return result;
	}

	public Task ClearLocalSessionAsync()
	{
		ClearSessionState(clearEmail: false);
		return Task.CompletedTask;
	}

	public async Task<CloudApiResult<CloudAccountStatusData>> GetAccountStatusAsync()
	{
		CloudApiResult<CloudAccountStatusData> cloudApiResult = await SendAuthenticatedJsonAsync<CloudAccountStatusData>(HttpMethod.Get, "/api/account/status");
		if (cloudApiResult.Ok && cloudApiResult.Data != null)
		{
			UpdateAccountLockState(cloudApiResult.Data);
		}
		return cloudApiResult;
	}

	public Task<CloudApiResult<CloudOtpSentData>> SendLockCodeAsync()
	{
		return SendAuthenticatedJsonAsync<CloudOtpSentData>(HttpMethod.Post, "/api/account/lock/send-code", new { });
	}

	public async Task<CloudApiResult<CloudAccountStatusData>> ConfirmLockAsync(string code)
	{
		CloudApiResult<CloudAccountStatusData> cloudApiResult = await SendAuthenticatedJsonAsync<CloudAccountStatusData>(HttpMethod.Post, "/api/account/lock/confirm", new
		{
			code = code.Trim()
		});
		if (cloudApiResult.Ok && cloudApiResult.Data != null)
		{
			UpdateAccountLockState(cloudApiResult.Data);
		}
		return cloudApiResult;
	}

	public Task<CloudApiResult<CloudOtpSentData>> SendUnlockCodeAsync()
	{
		return SendAuthenticatedJsonAsync<CloudOtpSentData>(HttpMethod.Post, "/api/account/unlock/send-code", new { });
	}

	public async Task<CloudApiResult<CloudAccountStatusData>> ConfirmUnlockAsync(string code)
	{
		CloudApiResult<CloudAccountStatusData> cloudApiResult = await SendAuthenticatedJsonAsync<CloudAccountStatusData>(HttpMethod.Post, "/api/account/unlock/confirm", new
		{
			code = code.Trim()
		});
		if (cloudApiResult.Ok && cloudApiResult.Data != null)
		{
			UpdateAccountLockState(cloudApiResult.Data);
		}
		return cloudApiResult;
	}

	public async Task<CloudApiResult<object>> DeleteAccountAsync(string password)
	{
		CloudApiResult<object> obj = await SendAuthenticatedJsonAsync<object>(HttpMethod.Post, "/api/account/delete", new
		{
			password = password,
			confirm = true
		});
		if (obj.Ok)
		{
			ClearSessionState(clearEmail: true);
		}
		return obj;
	}

	[GeneratedRegex("^[a-zA-Z0-9][a-zA-Z0-9_.-]{0,63}$", RegexOptions.CultureInvariant)]
	[GeneratedCode("System.Text.RegularExpressions.Generator", "8.0.14.42015")]
	private static Regex ValidSlotRegex()
	{
		return _003CRegexGenerator_g_003EFA4DF73EECA42E695AD319D8DAA8435F11D21999C32D412968179D54BD0FE5F38__ValidSlotRegex_5.Instance;
	}

	[GeneratedRegex("[^a-zA-Z0-9_.-]+", RegexOptions.CultureInvariant)]
	[GeneratedCode("System.Text.RegularExpressions.Generator", "8.0.14.42015")]
	private static Regex UnsafeSlotCharsRegex()
	{
		return _003CRegexGenerator_g_003EFA4DF73EECA42E695AD319D8DAA8435F11D21999C32D412968179D54BD0FE5F38__UnsafeSlotCharsRegex_6.Instance;
	}

	public CloudSyncService()
		: this(CreateDefaultHandler(), Path.Combine(AppPaths.SettingsDir, "fufu_cloud_session.dat"))
	{
	}

	internal CloudSyncService(HttpMessageHandler handler, string? sessionFilePath = null, IReadOnlyList<TimeSpan>? transientRetryDelays = null)
	{
		_sessionFilePath = (string.IsNullOrWhiteSpace(sessionFilePath) ? Path.Combine(AppPaths.SettingsDir, "fufu_cloud_session.dat") : sessionFilePath);
		_transientRetryDelays = transientRetryDelays ?? DefaultTransientRetryDelays;
		_httpClient = new HttpClient(handler)
		{
			BaseAddress = BaseUri,
			Timeout = TimeSpan.FromSeconds(30.0)
		};
		_httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("FufuLauncher-CloudSync/1.0");
	}

	private static HttpClientHandler CreateDefaultHandler()
	{
		return new HttpClientHandler
		{
			AutomaticDecompression = (DecompressionMethods.GZip | DecompressionMethods.Deflate),
			AllowAutoRedirect = false
		};
	}

	public async Task InitializeOnStartupAsync()
	{
		if (!IsLoggedIn)
		{
			return;
		}
		try
		{
			CloudApiResult<CloudLtokenIssueData> cloudApiResult = await RotateLtokenAsync();
			if (cloudApiResult.Ok)
			{
				_lastStartupMessage = null;
			}
			else
			{
				_lastStartupMessage = ((cloudApiResult.HttpStatusCode == 403 || string.Equals(cloudApiResult.Code, "FORBIDDEN", StringComparison.Ordinal)) ? "CloudSync_ErrAuthRequired".GetLocalized() : null);
			}
		}
		catch (Exception)
		{
			_lastStartupMessage = null;
		}
	}

	public async Task<bool> EnsureAuthenticatedAsync()
	{
		if (HasLtoken)
		{
			return true;
		}
		if (!IsLoggedIn)
		{
			return false;
		}
		return (await RotateLtokenAsync()).Ok && HasLtoken;
	}

	public Uri ResolveServiceUri(string relativeOrAbsoluteUrl)
	{
		if (Uri.TryCreate(relativeOrAbsoluteUrl, UriKind.Absolute, out Uri result))
		{
			return result;
		}
		return new Uri(BaseUri, relativeOrAbsoluteUrl.TrimStart('/'));
	}

	public bool IsValidSlotName(string? slot)
	{
		if (string.IsNullOrEmpty(slot))
		{
			return false;
		}
		if (ValidSlotRegex().IsMatch(slot) && !slot.Contains("..", StringComparison.Ordinal))
		{
			return !slot.EndsWith('.');
		}
		return false;
	}

	public string SuggestValidSlot(string? preferred, string fallbackPrefix = "archive")
	{
		string text = (IsValidSlotName(fallbackPrefix) ? fallbackPrefix : "archive");
		if (string.IsNullOrWhiteSpace(preferred))
		{
			return text;
		}
		string text2 = preferred.Trim();
		if (IsValidSlotName(text2))
		{
			return text2;
		}
		string text3 = UnsafeSlotCharsRegex().Replace(text2, "_").Replace("..", "_", StringComparison.Ordinal).Trim('.', '_');
		if (string.IsNullOrEmpty(text3) || !char.IsAsciiLetterOrDigit(text3[0]))
		{
			text3 = (string.IsNullOrEmpty(text3) ? text : (text + "_" + text3));
		}
		if (text3.Length > 64)
		{
			text3 = text3.Substring(0, 64).TrimEnd('.');
		}
		if (!IsValidSlotName(text3))
		{
			return text;
		}
		return text3;
	}

	public string FormatFriendlyError(string? code, string? message, int statusCode = 0)
	{
		if (string.IsNullOrWhiteSpace(code))
		{
			string.IsNullOrWhiteSpace(message);
		}
		switch (code)
		{
		case "ACCOUNT_LOCKED":
			return "CloudSync_ErrLocked".GetLocalized();
		case "INVALID_CREDENTIALS":
			return "CloudSync_ErrInvalidCredentials".GetLocalized();
		case "EMAIL_ALREADY_REGISTERED":
			return "CloudSync_ErrEmailRegistered".GetLocalized();
		case "ACCOUNT_NOT_FOUND":
			return "CloudSync_ErrAccountNotFound".GetLocalized();
		case "OTP_EXPIRED":
			return "CloudSync_ErrOtpExpired".GetLocalized();
		case "OTP_INVALID":
			return "CloudSync_ErrOtpInvalid".GetLocalized();
		case "OTP_TOO_MANY_ATTEMPTS":
			return "CloudSync_ErrOtpAttempts".GetLocalized();
		case "OTP_COOLDOWN":
			return "CloudSync_ErrOtpCooldown".GetLocalized();
		case "CHALLENGE_INVALID":
		case "CHALLENGE_EXPIRED":
			return "CloudSync_ErrCaptchaFailed".GetLocalized();
		case "FORBIDDEN":
			return "CloudSync_ErrAuthRequired".GetLocalized();
		case "USER_STORAGE_LIMIT_EXCEEDED":
			return "CloudSync_ErrStorageLimit".GetLocalized();
		case "USER_FILE_LIMIT_EXCEEDED":
			return "CloudSync_ErrFileLimit".GetLocalized();
		case "ARCHIVE_ALREADY_EXISTS":
			return "CloudSync_ErrArchiveExists".GetLocalized();
		case "ARCHIVE_NOT_FOUND":
			return "CloudSync_ErrArchiveNotFound".GetLocalized();
		case "INVALID_UIGF_SCHEMA":
		case "INVALID_UIAF_SCHEMA":
		case "UNSUPPORTED_UIAF_VERSION":
		case "UNSUPPORTED_UIGF_VERSION":
		case "INVALID_CHALLENGE_SCHEMA":
		case "INVALID_PLAYTIME_SCHEMA":
		case "UNSUPPORTED_PLAYTIME_VERSION":
		case "UNSUPPORTED_CHALLENGE_VERSION":
			return "CloudSync_ErrInvalidFormat".GetLocalized();
		case "INVALID_DATA_SLOT":
		case "INVALID_SLOT":
			return "CloudSync_ErrInvalidSlot".GetLocalized();
		case "INVALID_ACTIVATION_CODE":
		case "INVALID_ACTIVATION_CODE_FORMAT":
			return "CloudSync_ErrActivationInvalid".GetLocalized();
		case "ACTIVATION_ALREADY_REDEEMED":
			return "CloudSync_ErrActivationRedeemed".GetLocalized();
		case "ACTIVATION_CODE_EXHAUSTED":
			return "CloudSync_ErrActivationExhausted".GetLocalized();
		case "ACTIVATION_DISABLED":
			return "CloudSync_ErrActivationDisabled".GetLocalized();
		case "DAILY_OPS_LIMIT_EXCEEDED":
		case "DAILY_UPLOAD_LIMIT_EXCEEDED":
		case "DAILY_DELETE_LIMIT_EXCEEDED":
			return "CloudSync_ErrQuotaExceeded".GetLocalized();
		case "RATE_LIMITED":
			return "CloudSync_ErrRateLimited".GetLocalized();
		case "INVALID_DATA_TYPE":
			return "CloudSync_ErrUnsupportedDataType".GetLocalized();
		case "UPSTREAM_ERROR":
		case "SERVICE_UNAVAILABLE":
		case "BAD_GATEWAY":
		case "GATEWAY_TIMEOUT":
			return "CloudSync_ErrServiceUnavailable".GetLocalized();
		default:
			if ((uint)(statusCode - 502) <= 2u)
			{
				return "CloudSync_ErrServiceUnavailable".GetLocalized();
			}
			return statusCode switch
			{
				423 => "CloudSync_ErrLocked".GetLocalized(), 
				429 => "CloudSync_ErrRateLimited".GetLocalized(), 
				413 => "CloudSync_ErrPayloadTooLarge".GetLocalized(), 
				_ => "CloudSync_ErrGeneric".GetLocalized(), 
			};
		}
	}

	private async Task<CloudApiResult<T>> SendAnonymousJsonAsync<T>(HttpMethod method, string path, object? payload = null, bool? retryOnTransient = null)
	{
		string jsonPayload = ((payload == null) ? null : JsonSerializer.Serialize(payload));
		bool retryOnTransientFailure = retryOnTransient ?? (method == HttpMethod.Get);
		RawHttpResponse rawHttpResponse = await SendWithTransientRetryAsync(() => CreateJsonRequest(method, path, jsonPayload), retryOnTransientFailure);
		return rawHttpResponse.IsNetworkError ? NetworkErrorResult<T>(rawHttpResponse.NetworkErrorMessage) : ParseEnvelope<T>(rawHttpResponse.StatusCode, rawHttpResponse.Body, rawHttpResponse.RetryAfter);
	}

	private async Task<CloudApiResult<T>> SendAuthenticatedJsonAsync<T>(HttpMethod method, string path, object? payload = null, bool? retryOnTransient = null)
	{
		string jsonPayload = ((payload == null) ? null : JsonSerializer.Serialize(payload));
		bool retryOnTransientFailure = retryOnTransient ?? (method == HttpMethod.Get);
		RawHttpResponse rawHttpResponse = await SendAuthenticatedRawAsync(delegate(string token)
		{
			HttpRequestMessage httpRequestMessage = CreateJsonRequest(method, path, jsonPayload);
			httpRequestMessage.Headers.Add("X-LToken", token);
			return httpRequestMessage;
		}, retryOnTransientFailure);
		if (rawHttpResponse == null)
		{
			return UnauthorizedResult<T>();
		}
		return rawHttpResponse.IsNetworkError ? NetworkErrorResult<T>(rawHttpResponse.NetworkErrorMessage) : ParseEnvelope<T>(rawHttpResponse.StatusCode, rawHttpResponse.Body, rawHttpResponse.RetryAfter);
	}

	private async Task<RawHttpResponse?> SendAuthenticatedRawAsync(Func<string, HttpRequestMessage> authenticatedRequestFactory, bool retryOnTransientFailure)
	{
		if (!(await EnsureAuthenticatedAsync()))
		{
			return null;
		}
		for (int attempt = 0; attempt < 2; attempt++)
		{
			string usedLtoken = _ltoken;
			RawHttpResponse raw = await SendWithTransientRetryAsync(() => authenticatedRequestFactory(usedLtoken), retryOnTransientFailure);
			if (raw.IsNetworkError)
			{
				return raw;
			}
			if (raw.StatusCode != 403 || attempt != 0 || !IsLoggedIn || !(await RotateLtokenInternalAsync(usedLtoken)).Ok)
			{
				return raw;
			}
		}
		return null;
	}

	private async Task<RawHttpResponse> SendWithTransientRetryAsync(Func<HttpRequestMessage> requestFactory, bool retryOnTransientFailure)
	{
		int maxRetryCount = (retryOnTransientFailure ? _transientRetryDelays.Count : 0);
		for (int attempt = 0; attempt <= maxRetryCount; attempt++)
		{
			try
			{
				using HttpRequestMessage req = requestFactory();
				_ = req.Method.Method;
				if (!(req.RequestUri?.IsAbsoluteUri ?? false))
				{
					if (req.RequestUri?.OriginalString == null)
					{
						_ = string.Empty;
					}
				}
				else
				{
					_ = req.RequestUri.AbsolutePath;
				}
				using HttpResponseMessage resp = await _httpClient.SendAsync(req);
				string body = await resp.Content.ReadAsStringAsync();
				long result;
				long result2;
				if (attempt >= maxRetryCount || !IsTransientGatewayStatus(resp.StatusCode))
				{
					return new RawHttpResponse
					{
						StatusCode = (int)resp.StatusCode,
						IsSuccessStatusCode = resp.IsSuccessStatusCode,
						Body = body,
						RetryAfter = GetRetryAfter(resp.Headers),
						DataType = TryGetHeader(resp.Headers, "X-Data-Type"),
						Slot = TryGetHeader(resp.Headers, "X-Data-Slot"),
						Sha256 = TryGetHeader(resp.Headers, "X-Data-SHA256"),
						CompressedBytes = (long.TryParse(TryGetHeader(resp.Headers, "X-Compressed-Bytes"), out result) ? new long?(result) : ((long?)null)),
						RawBytes = (long.TryParse(TryGetHeader(resp.Headers, "X-Raw-Bytes"), out result2) ? new long?(result2) : ((long?)null))
					};
				}
				await Task.Delay(_transientRetryDelays[attempt]);
			}
			catch (HttpRequestException ex) when (((Func<bool>)delegate
			{
				// Could not convert BlockContainer to single expression
				_ = ex;
				return attempt < maxRetryCount;
			}).Invoke())
			{
				await Task.Delay(_transientRetryDelays[attempt]);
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

	private static HttpRequestMessage CreateJsonRequest(HttpMethod method, string path, string? jsonPayload)
	{
		HttpRequestMessage httpRequestMessage = new HttpRequestMessage(method, path);
		if (jsonPayload != null)
		{
			httpRequestMessage.Content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");
		}
		return httpRequestMessage;
	}

	private static bool IsTransientGatewayStatus(HttpStatusCode statusCode)
	{
		if ((uint)(statusCode - 502) <= 2u)
		{
			return true;
		}
		return false;
	}

	private static CloudApiResult<T> NetworkErrorResult<T>(string? message)
	{
		return new CloudApiResult<T>
		{
			Ok = false,
			HttpStatusCode = 0,
			Code = "NETWORK_ERROR",
			Message = (message ?? string.Empty)
		};
	}

	private static TimeSpan? GetRetryAfter(HttpResponseHeaders headers)
	{
		return headers.RetryAfter?.Delta ?? (headers.RetryAfter?.Date - DateTimeOffset.UtcNow);
	}

	private static bool LooksLikeJsonValueStart(string? rawBody, bool objectOnly)
	{
		if (string.IsNullOrWhiteSpace(rawBody))
		{
			return false;
		}
		foreach (char c in rawBody)
		{
			if (!char.IsWhiteSpace(c))
			{
				if (objectOnly)
				{
					return c == '{';
				}
				return (c == '[' || c == '{') ? true : false;
			}
		}
		return false;
	}

	private static string SummarizeNonJsonBody(string? rawBody)
	{
		if (string.IsNullOrWhiteSpace(rawBody))
		{
			return "<empty>";
		}
		string text = rawBody.Trim().Replace("\r", " ", StringComparison.Ordinal).Replace("\n", " ", StringComparison.Ordinal)
			.Replace("\t", " ", StringComparison.Ordinal);
		if (text.Length <= 120)
		{
			return text;
		}
		return text.Substring(0, 120) + "...";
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
			423 => (Code: "ACCOUNT_LOCKED", ResourceKey: "CloudSync_ErrLocked"), 
			413 => (Code: "PAYLOAD_TOO_LARGE", ResourceKey: "CloudSync_ErrPayloadTooLarge"), 
			403 => (Code: "FORBIDDEN", ResourceKey: "CloudSync_ErrAuthRequired"), 
			_ => (Code: "INVALID_RESPONSE", ResourceKey: "CloudSync_ErrGeneric"), 
		};
	}

	private static CloudApiResult<T> ParseEnvelope<T>(int statusCode, string rawBody, TimeSpan? retryAfter = null)
	{
		if (!LooksLikeJsonValueStart(rawBody, objectOnly: true))
		{
			var (code, resourceKey) = MapUpstreamHttpError(statusCode);
			return new CloudApiResult<T>
			{
				Ok = false,
				HttpStatusCode = statusCode,
				RetryAfter = retryAfter,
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
					RetryAfter = retryAfter,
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
				RetryAfter = retryAfter,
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
				RetryAfter = retryAfter,
				Code = code3,
				Message = resourceKey3.GetLocalized()
			};
		}
	}

	private static CloudApiResult<T> UnauthorizedResult<T>()
	{
		return new CloudApiResult<T>
		{
			Ok = false,
			HttpStatusCode = 403,
			Code = "FORBIDDEN",
			Message = "CloudSync_ErrAuthRequired".GetLocalized()
		};
	}

	private static string? TryGetHeader(HttpResponseHeaders headers, string name)
	{
		if (!headers.TryGetValues(name, out IEnumerable<string> values))
		{
			return null;
		}
		return values.FirstOrDefault();
	}

	private bool IsStokenExpiredLocally()
	{
		if (_stokenExpiresAtUnix > 0)
		{
			return DateTimeOffset.UtcNow.ToUnixTimeSeconds() >= _stokenExpiresAtUnix - 30;
		}
		return false;
	}

	private bool IsLtokenExpiredLocally()
	{
		if (_ltokenExpiresAtUnix > 0)
		{
			return DateTimeOffset.UtcNow.ToUnixTimeSeconds() >= _ltokenExpiresAtUnix - 30;
		}
		return false;
	}

	private void UpdateAccountLockState(CloudAccountStatusData status)
	{
		_accountStatus = ((!string.IsNullOrWhiteSpace(status.AccountStatus)) ? status.AccountStatus : (status.Locked ? "locked" : "active"));
		_isLocked = status.Locked || string.Equals(_accountStatus, "locked", StringComparison.OrdinalIgnoreCase);
		_lockedAt = status.LockedAt;
		RaiseSessionChanged();
	}

	private void MarkLockedIf423(int statusCode, string code)
	{
		if (statusCode == 423 || string.Equals(code, "ACCOUNT_LOCKED", StringComparison.Ordinal))
		{
			_accountStatus = "locked";
			_isLocked = true;
			RaiseSessionChanged();
		}
	}

	private void ClearSessionState(bool clearEmail)
	{
		if (clearEmail)
		{
			_email = string.Empty;
		}
		_stoken = string.Empty;
		_stokenExpiresAtUnix = 0L;
		_ltoken = string.Empty;
		_ltokenExpiresAtUnix = 0L;
		_accountStatus = "unknown";
		_isLocked = false;
		_lockedAt = null;
		_lastStartupMessage = null;
		SavePersistedSession();
		RaiseSessionChanged();
	}

	private void LoadPersistedSession()
	{
		try
		{
			if (!File.Exists(_sessionFilePath))
			{
				return;
			}
			byte[] array = File.ReadAllBytes(_sessionFilePath);
			if (array.Length == 0)
			{
				return;
			}
			byte[] bytes = ProtectedData.Unprotect(array, DpapiEntropy, DataProtectionScope.CurrentUser);
			CloudPersistedSession cloudPersistedSession = JsonSerializer.Deserialize<CloudPersistedSession>(Encoding.UTF8.GetString(bytes), JsonOptions);
			if (cloudPersistedSession != null)
			{
				_email = cloudPersistedSession.Email ?? string.Empty;
				_stoken = cloudPersistedSession.Stoken ?? string.Empty;
				_stokenExpiresAtUnix = cloudPersistedSession.StokenExpiresAtUnix;
				if (IsStokenExpiredLocally())
				{
					_stoken = string.Empty;
					_stokenExpiresAtUnix = 0L;
				}
			}
		}
		catch (Exception)
		{
		}
	}

	private void SavePersistedSession()
	{
		try
		{
			Directory.CreateDirectory(AppPaths.SettingsDir);
			if (string.IsNullOrWhiteSpace(_email) && string.IsNullOrWhiteSpace(_stoken))
			{
				if (File.Exists(_sessionFilePath))
				{
					File.Delete(_sessionFilePath);
				}
				return;
			}
			CloudPersistedSession value = new CloudPersistedSession
			{
				Email = _email,
				Stoken = _stoken,
				StokenExpiresAtUnix = _stokenExpiresAtUnix
			};
			byte[] bytes = ProtectedData.Protect(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(value)), DpapiEntropy, DataProtectionScope.CurrentUser);
			File.WriteAllBytes(_sessionFilePath, bytes);
		}
		catch (Exception)
		{
		}
	}

	private void RaiseSessionChanged()
	{
		this.SessionChanged?.Invoke(this, EventArgs.Empty);
	}
}
