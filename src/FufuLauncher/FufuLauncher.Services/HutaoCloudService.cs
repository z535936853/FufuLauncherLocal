using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using System.Text.RegularExpressions.Generated;
using System.Threading;
using System.Threading.Tasks;
using FufuLauncher.Contracts.Services;
using FufuLauncher.Data.Entities;
using FufuLauncher.Data.Repositories;
using FufuLauncher.Helpers;
using FufuLauncher.Models;
using FufuLauncher.Models.CycleChallenge.Dto;
using FufuLauncher.Models.UIGF;
using FufuLauncher.Services.CycleChallenge;

namespace FufuLauncher.Services;

public sealed class HutaoCloudService : IHutaoCloudService
{
	private const string HutaoPublicKeyPem = "-----BEGIN PUBLIC KEY-----\nMIIBIjANBgkqhkiG9w0BAQEFAAOCAQ8AMIIBCgKCAQEA5W2SEyZSlP2zBI1Sn8Gd\nTwbZoXlUGNKyoVrY8SVYu9GMefdGZCrUQNkCG/Np8pWPmSSEFGd5oeug/oIMtCZQ\nNOn0drlR+pul/XZ1KQhKmj/arWjN1XNok2qXF7uxhqD0JyNT/Fxy6QvzqIpBsM9S\n7ajm8/BOGlPG1SInDPaqTdTRTT30AuN+IhWEEFwT3Ctv1SmDupHs2Oan5qM7Y3uw\nb6K1rbnk5YokiV2FzHajGUymmSKXqtG1USZzwPqImpYb4Z0M/StPFWdsKqexBqMM\nmkXckI5O98GdlszEmQ0Ejv5Fx9fR2rXRwM76S4iZTfabYpiMbb4bM42mHMauupj6\n9QIDAQAB\n-----END PUBLIC KEY-----";

	private const string SessionFileName = "hutao_cloud_session.dat";

	private const string DeviceIdFileName = "hutao_device_id.txt";

	private static readonly Uri BaseUri = new Uri("https://homa.snapgenshin.cn/", UriKind.Absolute);

	private static readonly byte[] DpapiEntropy = Encoding.UTF8.GetBytes("FufuLauncher.HutaoCloud.Session.v1");

	private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions
	{
		PropertyNameCaseInsensitive = true,
		NumberHandling = JsonNumberHandling.AllowReadingFromString
	};

	private static readonly string[] ExactWishTimeFormats = new string[3] { "yyyy-MM-dd HH:mm:ss", "yyyy-MM-ddTHH:mm:ss", "yyyy-MM-ddTHH:mm:ss.fff" };

	private static readonly string[] ProblemDetailKeys = new string[3] { "detail", "message", "title" };

	private static readonly JsonSerializerOptions WriteJsonOptions = new JsonSerializerOptions
	{
		WriteIndented = false,
		Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
	};

	private static readonly HashSet<string> SupportedUigfLangs = new HashSet<string>(StringComparer.Ordinal)
	{
		"de-de", "en-us", "es-es", "fr-fr", "id-id", "it-it", "ja-jp", "ko-kr", "pt-pt", "ru-ru",
		"th-th", "tr-tr", "vi-vn", "zh-cn", "zh-tw"
	};

	private static readonly HashSet<int> ValidGachaTypes = new HashSet<int> { 100, 200, 301, 302, 400, 500 };

	private static readonly int[] QueryTypes = new int[5] { 100, 200, 301, 302, 500 };

	private readonly ICloudSyncService _cloudSync;

	private readonly MetadataRepository _metadataRepo;

	private readonly GameRecordApiClient _gameRecordApiClient;

	private readonly HttpClient _hutaoHttpClient;

	private readonly HttpClient _catalogHttpClient;

	private readonly SemaphoreSlim _authLock = new SemaphoreSlim(1, 1);

	private readonly string _sessionFilePath;

	private readonly string _deviceIdFilePath;

	private readonly string _deviceId;

	private string _email = string.Empty;

	private string _accessToken = string.Empty;

	private long _accessTokenExpiresAtUnix;

	private string _refreshToken = string.Empty;

	private HutaoUserInfo? _currentUserInfo;

	private DateTimeOffset? _verifyCodeCooldownUntil;

	private bool _calculatorCatalogLoaded;

	public bool IsLoggedIn
	{
		get
		{
			if (!string.IsNullOrEmpty(_refreshToken))
			{
				return !string.IsNullOrEmpty(_accessToken);
			}
			return false;
		}
	}

	public string CurrentEmail => _email;

	public HutaoUserInfo? CurrentUserInfo => _currentUserInfo;

	public string CurrentDeviceId => _deviceId;

	public DateTimeOffset? VerifyCodeCooldownUntil => _verifyCodeCooldownUntil;

	public event EventHandler? SessionChanged;

	public async Task<HutaoOperationResult<object>> SendVerifyCodeAsync(string email, bool isResetPassword)
	{
		if (string.IsNullOrWhiteSpace(email))
		{
			return Fail<object>("HutaoSync_ErrEnterEmail".GetLocalized());
		}
		if (_verifyCodeCooldownUntil.HasValue && _verifyCodeCooldownUntil.Value > DateTimeOffset.UtcNow)
		{
			return Fail<object>("HutaoSync_ErrRateLimited".GetLocalized());
		}
		var payload = new
		{
			UserName = EncryptRsa(email.Trim()),
			IsResetPassword = isResetPassword
		};
		(int, string, string, object, HttpStatusCode) tuple = await SendRawRequestAsync<object>(HttpMethod.Post, "/Passport/v2/Verify", payload, requiresAuth: false);
		if (tuple.Item1 == 0)
		{
			_verifyCodeCooldownUntil = DateTimeOffset.UtcNow.AddSeconds(60.0);
			return new HutaoOperationResult<object>
			{
				Ok = true,
				Message = "HutaoSync_MsgVerifySent".GetLocalized()
			};
		}
		return Fail<object>(FormatFriendlyError(tuple.Item1, tuple.Item2, tuple.Item3, tuple.Item5));
	}

	public async Task<HutaoOperationResult<HutaoUserInfo>> LoginAsync(string email, string password)
	{
		if (string.IsNullOrWhiteSpace(email) || string.IsNullOrEmpty(password))
		{
			return Fail<HutaoUserInfo>("HutaoSync_ErrEnterAccountPassword".GetLocalized());
		}
		string trimmedEmail = email.Trim();
		var payload = new
		{
			UserName = EncryptRsa(trimmedEmail),
			Password = EncryptRsa(password)
		};
		(int, string, string, HutaoTokenSet, HttpStatusCode) tuple = await SendRawRequestAsync<HutaoTokenSet>(HttpMethod.Post, "/Passport/v2/Login", payload, requiresAuth: false);
		if (tuple.Item1 != 0 || tuple.Item4 == null || string.IsNullOrWhiteSpace(tuple.Item4.AccessToken))
		{
			return Fail<HutaoUserInfo>(FormatFriendlyError(tuple.Item1, tuple.Item2, tuple.Item3, tuple.Item5));
		}
		ApplyTokenSet(trimmedEmail, tuple.Item4);
		HutaoOperationResult<HutaoUserInfo> hutaoOperationResult = await RefreshUserInfoAsync();
		return new HutaoOperationResult<HutaoUserInfo>
		{
			Ok = true,
			Message = "HutaoSync_MsgLoginSuccess".GetLocalized(),
			Data = (hutaoOperationResult.Data ?? _currentUserInfo)
		};
	}

	public async Task<HutaoOperationResult<HutaoUserInfo>> RegisterAsync(string email, string password, string verifyCode)
	{
		if (string.IsNullOrWhiteSpace(email) || string.IsNullOrEmpty(password) || string.IsNullOrWhiteSpace(verifyCode))
		{
			return Fail<HutaoUserInfo>("HutaoSync_ErrEnterCompleteAuth".GetLocalized());
		}
		string trimmedEmail = email.Trim();
		var payload = new
		{
			UserName = EncryptRsa(trimmedEmail),
			Password = EncryptRsa(password),
			VerifyCode = EncryptRsa(verifyCode.Trim())
		};
		(int, string, string, HutaoTokenSet, HttpStatusCode) tuple = await SendRawRequestAsync<HutaoTokenSet>(HttpMethod.Post, "/Passport/v2/Register", payload, requiresAuth: false);
		if (tuple.Item1 != 0 || tuple.Item4 == null || string.IsNullOrWhiteSpace(tuple.Item4.AccessToken))
		{
			return Fail<HutaoUserInfo>(FormatFriendlyError(tuple.Item1, tuple.Item2, tuple.Item3, tuple.Item5));
		}
		ApplyTokenSet(trimmedEmail, tuple.Item4);
		HutaoOperationResult<HutaoUserInfo> hutaoOperationResult = await RefreshUserInfoAsync();
		return new HutaoOperationResult<HutaoUserInfo>
		{
			Ok = true,
			Message = "HutaoSync_MsgRegisterSuccess".GetLocalized(),
			Data = (hutaoOperationResult.Data ?? _currentUserInfo)
		};
	}

	public async Task<HutaoOperationResult<HutaoUserInfo>> ResetPasswordAsync(string email, string newPassword, string verifyCode)
	{
		if (string.IsNullOrWhiteSpace(email) || string.IsNullOrEmpty(newPassword) || string.IsNullOrWhiteSpace(verifyCode))
		{
			return Fail<HutaoUserInfo>("HutaoSync_ErrEnterCompleteAuth".GetLocalized());
		}
		string trimmedEmail = email.Trim();
		var payload = new
		{
			UserName = EncryptRsa(trimmedEmail),
			Password = EncryptRsa(newPassword),
			VerifyCode = EncryptRsa(verifyCode.Trim()),
			IsResetPassword = true
		};
		(int, string, string, HutaoTokenSet, HttpStatusCode) tuple = await SendRawRequestAsync<HutaoTokenSet>(HttpMethod.Post, "/Passport/v2/ResetPassword", payload, requiresAuth: false);
		if (tuple.Item1 != 0 || tuple.Item4 == null || string.IsNullOrWhiteSpace(tuple.Item4.AccessToken))
		{
			return Fail<HutaoUserInfo>(FormatFriendlyError(tuple.Item1, tuple.Item2, tuple.Item3, tuple.Item5));
		}
		ApplyTokenSet(trimmedEmail, tuple.Item4);
		HutaoOperationResult<HutaoUserInfo> hutaoOperationResult = await RefreshUserInfoAsync();
		return new HutaoOperationResult<HutaoUserInfo>
		{
			Ok = true,
			Message = "HutaoSync_MsgResetSuccess".GetLocalized(),
			Data = (hutaoOperationResult.Data ?? _currentUserInfo)
		};
	}

	public async Task<HutaoOperationResult<HutaoUserInfo>> RefreshUserInfoAsync()
	{
		HutaoOperationResult<HutaoUserInfo> hutaoOperationResult = await SendAuthenticatedAsync<HutaoUserInfo>(HttpMethod.Get, "/Passport/v2/UserInfo", null);
		if (!hutaoOperationResult.Ok)
		{
			return hutaoOperationResult;
		}
		if (hutaoOperationResult.Data != null)
		{
			_currentUserInfo = hutaoOperationResult.Data;
			if (string.IsNullOrWhiteSpace(_email) && !string.IsNullOrWhiteSpace(hutaoOperationResult.Data.UserName))
			{
				_email = hutaoOperationResult.Data.UserName;
			}
			this.SessionChanged?.Invoke(this, EventArgs.Empty);
		}
		return hutaoOperationResult;
	}

	public async Task<HutaoOperationResult<List<HutaoLoggedInDevice>>> GetLoggedInDevicesAsync()
	{
		HutaoOperationResult<JsonElement> hutaoOperationResult = await SendAuthenticatedAsync<JsonElement>(HttpMethod.Get, "/Passport/v2/LoggedInDevices", null);
		if (!hutaoOperationResult.Ok)
		{
			return new HutaoOperationResult<List<HutaoLoggedInDevice>>
			{
				Ok = false,
				Message = hutaoOperationResult.Message,
				AuthInvalidated = hutaoOperationResult.AuthInvalidated
			};
		}
		List<HutaoLoggedInDevice> data = (from d in ParseLoggedInDevices(hutaoOperationResult.Data)
			where !string.IsNullOrWhiteSpace(d.EffectiveDeviceId) || !string.IsNullOrWhiteSpace(d.EffectiveDeviceName)
			orderby string.Equals(d.EffectiveDeviceId, _deviceId, StringComparison.OrdinalIgnoreCase) descending
			select d).ToList();
		return new HutaoOperationResult<List<HutaoLoggedInDevice>>
		{
			Ok = true,
			Data = data
		};
	}

	public async Task<HutaoOperationResult<object>> RevokeDeviceAsync(string deviceId)
	{
		if (string.IsNullOrWhiteSpace(deviceId))
		{
			return Fail<object>("HutaoSync_ErrDeviceInvalid".GetLocalized());
		}
		string trimmed = deviceId.Trim();
		HutaoOperationResult<object> hutaoOperationResult = await SendAuthenticatedAsync<object>(HttpMethod.Post, "/Passport/v2/RevokeToken", new
		{
			DeviceId = trimmed
		});
		if (!hutaoOperationResult.Ok && !hutaoOperationResult.AuthInvalidated && trimmed.Length <= 190)
		{
			hutaoOperationResult = await SendAuthenticatedAsync<object>(HttpMethod.Post, "/Passport/v2/RevokeToken", new
			{
				DeviceId = EncryptRsa(trimmed)
			});
		}
		if (hutaoOperationResult.Ok && string.Equals(trimmed, _deviceId, StringComparison.OrdinalIgnoreCase))
		{
			ClearSession();
		}
		return hutaoOperationResult;
	}

	public async Task<HutaoOperationResult<object>> RevokeAllDevicesAsync()
	{
		HutaoOperationResult<object> obj = await SendAuthenticatedAsync<object>(HttpMethod.Post, "/Passport/v2/RevokeAllTokens", new { });
		if (obj.Ok)
		{
			ClearSession();
		}
		return obj;
	}

	public async Task<HutaoOperationResult<string>> RedeemCodeAsync(string code)
	{
		if (string.IsNullOrWhiteSpace(code))
		{
			return Fail<string>("HutaoSync_ErrRedeemEmpty".GetLocalized());
		}
		string code2 = code.Trim();
		HutaoOperationResult<JsonElement> res = await SendAuthenticatedAsync<JsonElement>(HttpMethod.Post, "/Redeem/Use", new
		{
			code = code2
		});
		if (!res.Ok)
		{
			return new HutaoOperationResult<string>
			{
				Ok = false,
				Message = res.Message,
				AuthInvalidated = res.AuthInvalidated
			};
		}
		await RefreshUserInfoAsync();
		string text = ExtractRedeemDetail(res.Data);
		string text2 = (string.IsNullOrWhiteSpace(text) ? "HutaoSync_MsgRedeemSuccess".GetLocalized() : string.Format("HutaoSync_MsgRedeemDetailFormat".GetLocalized(), text));
		return new HutaoOperationResult<string>
		{
			Ok = true,
			Message = text2,
			Data = text2
		};
	}

	private static List<HutaoLoggedInDevice> ParseLoggedInDevices(JsonElement element)
	{
		if (element.ValueKind == JsonValueKind.Array)
		{
			return JsonSerializer.Deserialize<List<HutaoLoggedInDevice>>(element.GetRawText(), JsonOptions) ?? new List<HutaoLoggedInDevice>();
		}
		if (element.ValueKind == JsonValueKind.Object)
		{
			foreach (JsonProperty item in element.EnumerateObject())
			{
				if (item.Value.ValueKind == JsonValueKind.Array && (item.Name.Equals("Devices", StringComparison.OrdinalIgnoreCase) || item.Name.Equals("Items", StringComparison.OrdinalIgnoreCase) || item.Name.Equals("List", StringComparison.OrdinalIgnoreCase) || item.Name.Equals("Data", StringComparison.OrdinalIgnoreCase)))
				{
					return JsonSerializer.Deserialize<List<HutaoLoggedInDevice>>(item.Value.GetRawText(), JsonOptions) ?? new List<HutaoLoggedInDevice>();
				}
			}
		}
		return new List<HutaoLoggedInDevice>();
	}

	private static string ExtractRedeemDetail(JsonElement element)
	{
		if (element.ValueKind == JsonValueKind.String)
		{
			return element.GetString()?.Trim() ?? string.Empty;
		}
		if (element.ValueKind == JsonValueKind.Number)
		{
			return element.ToString();
		}
		if (element.ValueKind == JsonValueKind.Object)
		{
			foreach (JsonProperty item in element.EnumerateObject())
			{
				bool flag = item.Name.Equals("Value", StringComparison.OrdinalIgnoreCase) || item.Name.Equals("Days", StringComparison.OrdinalIgnoreCase) || item.Name.Equals("Duration", StringComparison.OrdinalIgnoreCase);
				if (flag)
				{
					JsonValueKind valueKind = item.Value.ValueKind;
					bool flag2 = valueKind - 3 <= JsonValueKind.Object;
					flag = flag2;
				}
				if (flag)
				{
					string text = item.Value.ToString();
					if (!string.IsNullOrWhiteSpace(text))
					{
						return text;
					}
				}
			}
		}
		return string.Empty;
	}

	public async Task LogoutAsync(bool revokeRemote = true)
	{
		if (revokeRemote && IsLoggedIn)
		{
			try
			{
				if ((await SendRawRequestAsync<object>(HttpMethod.Post, "/Passport/v2/RevokeToken", new
				{
					DeviceId = _deviceId
				}, requiresAuth: true)).Item1 != 0 && !string.IsNullOrWhiteSpace(_deviceId) && _deviceId.Length <= 190)
				{
					await SendRawRequestAsync<object>(HttpMethod.Post, "/Passport/v2/RevokeToken", new
					{
						DeviceId = EncryptRsa(_deviceId)
					}, requiresAuth: true);
				}
			}
			catch
			{
			}
		}
		ClearSession();
	}

	public async Task<HutaoOperationResult<List<FufuCloudChallengeItem>>> InspectFufuCloudChallengeAsync(string slot)
	{
		HutaoOperationResult<List<FufuCloudChallengeItem>> hutaoOperationResult = await EnsureFufuCloudReadyAsync<List<FufuCloudChallengeItem>>();
		if (hutaoOperationResult != null)
		{
			return hutaoOperationResult;
		}
		if (string.IsNullOrWhiteSpace(slot))
		{
			return Fail<List<FufuCloudChallengeItem>>("HutaoSync_ErrSelectFufuArchive".GetLocalized());
		}
		CloudPullResult cloudPullResult = await _cloudSync.PullArchiveAsync("challenge", slot.Trim());
		if (!cloudPullResult.Ok)
		{
			return Fail<List<FufuCloudChallengeItem>>(_cloudSync.FormatFriendlyError(cloudPullResult.Code, cloudPullResult.Message, cloudPullResult.HttpStatusCode));
		}
		CycleChallengeCloudDocument cycleChallengeCloudDocument;
		try
		{
			cycleChallengeCloudDocument = JsonSerializer.Deserialize<CycleChallengeCloudDocument>(cloudPullResult.JsonContent, JsonOptions);
		}
		catch
		{
			return Fail<List<FufuCloudChallengeItem>>("CloudSync_ErrInvalidFormat".GetLocalized());
		}
		if (cycleChallengeCloudDocument?.Records == null || cycleChallengeCloudDocument.Records.Count == 0)
		{
			return Fail<List<FufuCloudChallengeItem>>("HutaoSync_ErrArchiveNoValidRecords".GetLocalized());
		}
		DateTimeOffset utcNow = DateTimeOffset.UtcNow;
		List<FufuCloudChallengeItem> list = new List<FufuCloudChallengeItem>();
		foreach (CycleChallengeCloudRecord record in cycleChallengeCloudDocument.Records)
		{
			if (string.IsNullOrWhiteSpace(record.Uid) || string.IsNullOrWhiteSpace(record.Payload) || (record.Mode != 0 && record.Mode != 1))
			{
				continue;
			}
			if (record.Mode == 0)
			{
				SpiralAbyssDto spiralAbyssDto;
				try
				{
					spiralAbyssDto = SpiralAbyssPayloadParser.Parse(record.Payload);
				}
				catch
				{
					continue;
				}
				if (spiralAbyssDto != null && spiralAbyssDto.IsUnlock)
				{
					HutaoSpiralAbyssData result;
					bool flag = TryBuildSpiralAbyssData(spiralAbyssDto, record.ScheduleId, out result);
					bool flag2 = IsPeriodCurrent(record.StartUtc, record.EndUtc, spiralAbyssDto.StartTime, spiralAbyssDto.EndTime, utcNow);
					string periodText = BuildPeriodText(record.StartUtc, record.EndUtc, spiralAbyssDto.StartTime, spiralAbyssDto.EndTime, record.ScheduleId);
					string arg = (string.IsNullOrWhiteSpace(spiralAbyssDto.MaxFloor) ? "--" : spiralAbyssDto.MaxFloor);
					string summaryText = string.Format("HutaoSync_AbyssSummaryFormat".GetLocalized(), arg, spiralAbyssDto.TotalStar);
					list.Add(new FufuCloudChallengeItem
					{
						Uid = record.Uid.Trim(),
						Mode = 0,
						ScheduleId = ((!string.IsNullOrWhiteSpace(spiralAbyssDto.ScheduleId)) ? spiralAbyssDto.ScheduleId : record.ScheduleId),
						IsLikelyCurrent = flag2,
						CanUpload = flag,
						ModeLabel = "HutaoSync_ModeAbyss".GetLocalized(),
						PeriodText = periodText,
						SummaryText = summaryText,
						StatusBadgeText = ((!flag) ? "HutaoSync_ChallengeStatusIncomplete".GetLocalized() : (flag2 ? "HutaoSync_ChallengeStatusCurrent".GetLocalized() : "HutaoSync_ChallengeStatusPast".GetLocalized())),
						IsSelected = (flag && flag2),
						Payload = record.Payload
					});
				}
				continue;
			}
			RoleCombatEntryDto roleCombatEntryDto;
			try
			{
				JsonElement? entry = CycleChallengePayloadReader.Read(record.Payload).Entry;
				object obj3;
				if (entry.HasValue)
				{
					JsonElement valueOrDefault = entry.GetValueOrDefault();
					obj3 = valueOrDefault.Deserialize<RoleCombatEntryDto>(CycleChallengePayloadReader.SerializerOptions);
				}
				else
				{
					obj3 = null;
				}
				roleCombatEntryDto = (RoleCombatEntryDto)obj3;
			}
			catch
			{
				continue;
			}
			if (roleCombatEntryDto != null)
			{
				HutaoRoleCombatUploadRequest request;
				bool flag3 = TryBuildRoleCombatRequest(record.Uid.Trim(), roleCombatEntryDto, record.ScheduleId, out request);
				bool flag4 = IsPeriodCurrent(record.StartUtc, record.EndUtc, roleCombatEntryDto.Schedule?.StartTime ?? roleCombatEntryDto.StartTime, roleCombatEntryDto.Schedule?.EndTime ?? roleCombatEntryDto.EndTime, utcNow);
				string periodText2 = BuildPeriodText(record.StartUtc, record.EndUtc, roleCombatEntryDto.Schedule?.StartTime ?? roleCombatEntryDto.StartTime, roleCombatEntryDto.Schedule?.EndTime ?? roleCombatEntryDto.EndTime, record.ScheduleId);
				int num = roleCombatEntryDto.Stat?.MaxRoundId ?? roleCombatEntryDto.MaxRoundId.GetValueOrDefault();
				int num2 = roleCombatEntryDto.Stat?.MedalNum ?? roleCombatEntryDto.MedalNum.GetValueOrDefault();
				int num3 = request?.BackupAvatars.Count ?? 0;
				string summaryText2 = string.Format("HutaoSync_TheaterSummaryFormat".GetLocalized(), num, num2, num3);
				list.Add(new FufuCloudChallengeItem
				{
					Uid = record.Uid.Trim(),
					Mode = 1,
					ScheduleId = ((!string.IsNullOrWhiteSpace(roleCombatEntryDto.Schedule?.ScheduleId)) ? roleCombatEntryDto.Schedule.ScheduleId : ((!string.IsNullOrWhiteSpace(roleCombatEntryDto.ScheduleId)) ? roleCombatEntryDto.ScheduleId : record.ScheduleId)),
					IsLikelyCurrent = flag4,
					CanUpload = flag3,
					ModeLabel = "HutaoSync_ModeTheater".GetLocalized(),
					PeriodText = periodText2,
					SummaryText = summaryText2,
					StatusBadgeText = ((!flag3) ? "HutaoSync_ChallengeStatusIncomplete".GetLocalized() : (flag4 ? "HutaoSync_ChallengeStatusCurrent".GetLocalized() : "HutaoSync_ChallengeStatusPast".GetLocalized())),
					IsSelected = (flag3 && flag4),
					Payload = record.Payload
				});
			}
		}
		if (list.Count == 0)
		{
			return Fail<List<FufuCloudChallengeItem>>("HutaoSync_ErrNoSupportedChallengeRecords".GetLocalized());
		}
		long result2;
		List<FufuCloudChallengeItem> data = (from i in list
			orderby i.IsLikelyCurrent descending, (!long.TryParse(i.ScheduleId, out result2)) ? 0 : result2 descending, i.Mode
			select i).ThenBy<FufuCloudChallengeItem, string>((FufuCloudChallengeItem i) => i.Uid, StringComparer.Ordinal).ToList();
		return new HutaoOperationResult<List<FufuCloudChallengeItem>>
		{
			Ok = true,
			Data = data
		};
	}

	public async Task<HutaoOperationResult<HutaoChallengeUploadSummary>> PushFufuCloudChallengeToHutaoAsync(string slot, IReadOnlyList<FufuCloudChallengeItem> selectedItems, CancellationToken cancellationToken = default(CancellationToken))
	{
		HutaoOperationResult<HutaoChallengeUploadSummary> hutaoOperationResult = await EnsureFufuCloudReadyAsync<HutaoChallengeUploadSummary>();
		if (hutaoOperationResult != null)
		{
			return hutaoOperationResult;
		}
		bool flag = !IsLoggedIn;
		if (!flag)
		{
			flag = !(await EnsureAuthenticatedAsync());
		}
		if (flag)
		{
			return new HutaoOperationResult<HutaoChallengeUploadSummary>
			{
				Ok = false,
				Message = "HutaoSync_ErrAuthExpired".GetLocalized(),
				AuthInvalidated = true
			};
		}
		List<FufuCloudChallengeItem> targets = (selectedItems ?? Array.Empty<FufuCloudChallengeItem>()).Where((FufuCloudChallengeItem x) => x.IsSelected).ToList();
		if (targets.Count == 0)
		{
			return Fail<HutaoChallengeUploadSummary>("HutaoSync_ErrSelectChallengeFirst".GetLocalized());
		}
		if (_currentUserInfo == null)
		{
			await RefreshUserInfoAsync();
		}
		string reservedUserName = ((!string.IsNullOrWhiteSpace(_currentUserInfo?.NormalizedUserName)) ? _currentUserInfo.NormalizedUserName : ((!string.IsNullOrWhiteSpace(_currentUserInfo?.UserName)) ? _currentUserInfo.UserName : _email));
		int uploadedCount = 0;
		int extendedCount = 0;
		int skippedPastCount = 0;
		int skippedIncompleteCount = 0;
		int failedCount = 0;
		List<string> failureDetails = new List<string>();
		Dictionary<string, (bool Ok, string ErrorMessage, List<HutaoSimpleAvatar> Avatars)> avatarCache = new Dictionary<string, (bool, string, List<HutaoSimpleAvatar>)>(StringComparer.Ordinal);
		foreach (FufuCloudChallengeItem item in targets)
		{
			cancellationToken.ThrowIfCancellationRequested();
			if (!item.CanUpload)
			{
				skippedIncompleteCount++;
			}
			else if (item.Mode == 0)
			{
				SpiralAbyssDto spiralAbyssDto = SpiralAbyssPayloadParser.Parse(item.Payload);
				if (spiralAbyssDto == null || !TryBuildSpiralAbyssData(spiralAbyssDto, item.ScheduleId, out HutaoSpiralAbyssData abyssData) || abyssData == null)
				{
					skippedIncompleteCount++;
					continue;
				}
				if (!avatarCache.TryGetValue(item.Uid, out (bool, string, List<HutaoSimpleAvatar>) value))
				{
					value = await _gameRecordApiClient.GetCharactersForUidAsync(item.Uid, cancellationToken);
					avatarCache[item.Uid] = value;
				}
				if (!value.Item1 || !HasRequiredHutaoAvatars(value.Item3))
				{
					failedCount++;
					string text = ((!value.Item1 && !string.IsNullOrWhiteSpace(value.Item2)) ? string.Format("HutaoSync_ErrChallengeFetchAvatarsFormat".GetLocalized(), item.Uid, value.Item2) : string.Format("HutaoSync_ErrChallengeMissingAvatarsFormat".GetLocalized(), item.Uid));
					if (!failureDetails.Contains<string>(text, StringComparer.Ordinal))
					{
						failureDetails.Add(text);
					}
					continue;
				}
				HutaoRecordUploadRequest payload = new HutaoRecordUploadRequest
				{
					Uid = item.Uid,
					Identity = "FufuLauncher",
					SpiralAbyss = abyssData,
					Avatars = value.Item3,
					ReservedUserName = reservedUserName
				};
				(int, string, string, JsonElement?, HttpStatusCode) tuple = await SendRawRequestWithRetryAsync<JsonElement?>(HttpMethod.Post, "/Record/Upload?returningRank=false", payload, cancellationToken);
				if (tuple.Item1 == 0)
				{
					uploadedCount++;
					ref JsonElement? item2 = ref tuple.Item4;
					string dataText = ((item2.HasValue && item2.GetValueOrDefault().ValueKind == JsonValueKind.String) ? (tuple.Item4.Value.GetString() ?? string.Empty) : (tuple.Item4?.ToString() ?? string.Empty));
					if (ContainsExtendedRewardHint(tuple.Item2, tuple.Item3, dataText))
					{
						extendedCount++;
					}
				}
				else if (IsNotCurrentPeriodError(tuple.Item2, tuple.Item3))
				{
					skippedPastCount++;
				}
				else
				{
					if (tuple.Item1 == 514002 || tuple.Item5 == HttpStatusCode.Unauthorized)
					{
						ClearSession();
						return new HutaoOperationResult<HutaoChallengeUploadSummary>
						{
							Ok = false,
							Message = "HutaoSync_ErrAuthExpired".GetLocalized(),
							AuthInvalidated = true
						};
					}
					failedCount++;
					string text2 = ExtractChallengeFailureReason(tuple.Item1, tuple.Item2, tuple.Item3, tuple.Item5);
					if (!string.IsNullOrWhiteSpace(text2) && !failureDetails.Contains<string>(text2, StringComparer.Ordinal))
					{
						failureDetails.Add(text2);
					}
				}
				abyssData = null;
			}
			else
			{
				if (item.Mode != 1)
				{
					continue;
				}
				JsonElement? entry = CycleChallengePayloadReader.Read(item.Payload).Entry;
				object obj;
				if (entry.HasValue)
				{
					JsonElement valueOrDefault = entry.GetValueOrDefault();
					obj = valueOrDefault.Deserialize<RoleCombatEntryDto>(CycleChallengePayloadReader.SerializerOptions);
				}
				else
				{
					obj = null;
				}
				RoleCombatEntryDto roleCombatEntryDto = (RoleCombatEntryDto)obj;
				if (roleCombatEntryDto == null || !TryBuildRoleCombatRequest(item.Uid, roleCombatEntryDto, item.ScheduleId, out HutaoRoleCombatUploadRequest request) || request == null)
				{
					skippedIncompleteCount++;
					continue;
				}
				(int, string, string, JsonElement?, HttpStatusCode) tuple2 = await SendRawRequestWithRetryAsync<JsonElement?>(HttpMethod.Post, "/RoleCombat/Upload", request, cancellationToken);
				if (tuple2.Item1 == 0)
				{
					uploadedCount++;
					continue;
				}
				if (IsNotCurrentPeriodError(tuple2.Item2, tuple2.Item3))
				{
					skippedPastCount++;
					continue;
				}
				if (tuple2.Item1 == 514002 || tuple2.Item5 == HttpStatusCode.Unauthorized)
				{
					ClearSession();
					return new HutaoOperationResult<HutaoChallengeUploadSummary>
					{
						Ok = false,
						Message = "HutaoSync_ErrAuthExpired".GetLocalized(),
						AuthInvalidated = true
					};
				}
				failedCount++;
				string text3 = ExtractChallengeFailureReason(tuple2.Item1, tuple2.Item2, tuple2.Item3, tuple2.Item5);
				if (!string.IsNullOrWhiteSpace(text3) && !failureDetails.Contains<string>(text3, StringComparer.Ordinal))
				{
					failureDetails.Add(text3);
				}
			}
		}
		if (extendedCount > 0)
		{
			await RefreshUserInfoAsync();
		}
		List<string> list = new List<string>();
		if (uploadedCount > 0)
		{
			list.Add(string.Format("HutaoSync_ChallengeUploadedPart".GetLocalized(), uploadedCount));
		}
		if (extendedCount > 0)
		{
			list.Add("HutaoSync_ChallengeExtendedPart".GetLocalized());
		}
		if (skippedPastCount > 0)
		{
			list.Add(string.Format("HutaoSync_ChallengeSkippedPastPart".GetLocalized(), skippedPastCount));
		}
		if (skippedIncompleteCount > 0)
		{
			list.Add(string.Format("HutaoSync_ChallengeSkippedIncompletePart".GetLocalized(), skippedIncompleteCount));
		}
		if (failedCount > 0)
		{
			list.Add(string.Format("HutaoSync_ChallengeFailedPart".GetLocalized(), failedCount));
		}
		string text4 = ((list.Count > 0) ? string.Join("；", list) : "HutaoSync_MsgChallengeNothingUploaded".GetLocalized());
		if (failedCount > 0 && failureDetails.Count > 0)
		{
			text4 = text4 + "（" + string.Join("；", failureDetails.Take(2)) + "）";
		}
		bool ok = uploadedCount > 0 || (failedCount == 0 && skippedPastCount > 0);
		return new HutaoOperationResult<HutaoChallengeUploadSummary>
		{
			Ok = ok,
			Message = text4,
			Data = new HutaoChallengeUploadSummary
			{
				UploadedCount = uploadedCount,
				GachaExtendedCount = extendedCount,
				SkippedPastCount = skippedPastCount,
				SkippedIncompleteCount = skippedIncompleteCount,
				FailedCount = failedCount,
				DetailMessage = text4
			}
		};
	}

	private static bool TryBuildSpiralAbyssData(SpiralAbyssDto dto, string fallbackScheduleId, out HutaoSpiralAbyssData? result)
	{
		result = null;
		if (!int.TryParse((!string.IsNullOrWhiteSpace(dto.ScheduleId)) ? dto.ScheduleId : fallbackScheduleId, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result2) || result2 <= 0)
		{
			return false;
		}
		if (dto.TotalBattleTimes <= 0 || dto.TotalWinTimes <= 0)
		{
			return false;
		}
		SpiralAbyssRankDto spiralAbyssRankDto = dto.DamageRank?.FirstOrDefault();
		SpiralAbyssRankDto spiralAbyssRankDto2 = dto.DefeatRank?.FirstOrDefault();
		SpiralAbyssRankDto spiralAbyssRankDto3 = dto.EnergySkillRank?.FirstOrDefault();
		SpiralAbyssRankDto spiralAbyssRankDto4 = dto.NormalSkillRank?.FirstOrDefault();
		SpiralAbyssRankDto spiralAbyssRankDto5 = dto.TakeDamageRank?.FirstOrDefault();
		if (spiralAbyssRankDto == null || spiralAbyssRankDto2 == null || spiralAbyssRankDto3 == null || spiralAbyssRankDto4 == null || spiralAbyssRankDto5 == null || spiralAbyssRankDto.AvatarId <= 0 || spiralAbyssRankDto2.AvatarId <= 0 || spiralAbyssRankDto3.AvatarId <= 0 || spiralAbyssRankDto4.AvatarId <= 0 || spiralAbyssRankDto5.AvatarId <= 0)
		{
			return false;
		}
		List<HutaoAbyssFloor> list = (from f in dto.Floors ?? new List<SpiralAbyssFloorDto>()
			where (f.Levels?.Count ?? 0) > 0
			select new HutaoAbyssFloor
			{
				Index = f.Index,
				Star = f.Star,
				Levels = (from l in f.Levels ?? new List<SpiralAbyssLevelDto>()
					where (l.Battles?.Count ?? 0) > 0
					select new HutaoAbyssLevel
					{
						Index = l.Index,
						Star = l.Star,
						Battles = (from b in l.Battles ?? new List<SpiralAbyssBattleDto>()
							where (b.Avatars?.Count ?? 0) > 0
							select new HutaoAbyssBattle
							{
								Index = b.Index,
								Avatars = (from a in b.Avatars
									select a.Id into id
									where id > 0
									select id).ToList()
							} into b
							where b.Avatars.Count > 0
							select b).ToList()
					} into l
					where l.Battles.Count > 0
					select l).ToList()
			} into f
			where f.Levels.Count > 0
			select f).ToList();
		if (list.Count == 0)
		{
			return false;
		}
		result = new HutaoSpiralAbyssData
		{
			ScheduleId = result2,
			TotalBattleTimes = dto.TotalBattleTimes,
			TotalWinTimes = dto.TotalWinTimes,
			Damage = new HutaoAbyssItemRank
			{
				AvatarId = spiralAbyssRankDto.AvatarId,
				Value = spiralAbyssRankDto.Value
			},
			Defeat = new HutaoAbyssItemRank
			{
				AvatarId = spiralAbyssRankDto2.AvatarId,
				Value = spiralAbyssRankDto2.Value
			},
			EnergySkill = new HutaoAbyssItemRank
			{
				AvatarId = spiralAbyssRankDto3.AvatarId,
				Value = spiralAbyssRankDto3.Value
			},
			NormalSkill = new HutaoAbyssItemRank
			{
				AvatarId = spiralAbyssRankDto4.AvatarId,
				Value = spiralAbyssRankDto4.Value
			},
			TakeDamage = new HutaoAbyssItemRank
			{
				AvatarId = spiralAbyssRankDto5.AvatarId,
				Value = spiralAbyssRankDto5.Value
			},
			Floors = list
		};
		return true;
	}

	private static bool TryBuildRoleCombatRequest(string uid, RoleCombatEntryDto entry, string fallbackScheduleId, out HutaoRoleCombatUploadRequest? request)
	{
		request = null;
		if (!int.TryParse((!string.IsNullOrWhiteSpace(entry.Schedule?.ScheduleId)) ? entry.Schedule.ScheduleId : ((!string.IsNullOrWhiteSpace(entry.ScheduleId)) ? entry.ScheduleId : fallbackScheduleId), NumberStyles.Integer, CultureInfo.InvariantCulture, out var result) || result <= 0)
		{
			return false;
		}
		List<int> list = (from a in entry.Detail?.BackupAvatars ?? new List<RoleCombatAvatarDto>()
			select a.AvatarId.GetValueOrDefault() into id
			where id > 0
			select id).Distinct().ToList();
		if (list.Count == 0)
		{
			return false;
		}
		request = new HutaoRoleCombatUploadRequest
		{
			Version = 1,
			Uid = uid,
			Identity = "FufuLauncher",
			BackupAvatars = list,
			ScheduleId = result
		};
		return true;
	}

	private static bool IsPeriodCurrent(string? startUtc, string? endUtc, string? rawStartUnix, string? rawEndUnix, DateTimeOffset now)
	{
		DateTimeOffset? dateTimeOffset = ParseTimestampOrIso(endUtc) ?? ParseTimestampOrIso(rawEndUnix);
		DateTimeOffset? dateTimeOffset2 = ParseTimestampOrIso(startUtc) ?? ParseTimestampOrIso(rawStartUnix);
		if (dateTimeOffset.HasValue)
		{
			if (now > dateTimeOffset.Value)
			{
				return false;
			}
			if (dateTimeOffset2.HasValue && now < dateTimeOffset2.Value.AddDays(-1.0))
			{
				return false;
			}
			return true;
		}
		return false;
	}

	private static string BuildPeriodText(string? startUtc, string? endUtc, string? rawStartUnix, string? rawEndUnix, string fallbackSchedule)
	{
		DateTimeOffset? dateTimeOffset = ParseTimestampOrIso(startUtc) ?? ParseTimestampOrIso(rawStartUnix);
		DateTimeOffset? dateTimeOffset2 = ParseTimestampOrIso(endUtc) ?? ParseTimestampOrIso(rawEndUnix);
		if (dateTimeOffset.HasValue && dateTimeOffset2.HasValue)
		{
			return $"{dateTimeOffset.Value.ToLocalTime():yyyy-MM-dd} ~ {dateTimeOffset2.Value.ToLocalTime():yyyy-MM-dd}";
		}
		if (!string.IsNullOrWhiteSpace(fallbackSchedule))
		{
			return string.Format("HutaoSync_ScheduleFallbackFormat".GetLocalized(), fallbackSchedule);
		}
		return "-";
	}

	private static DateTimeOffset? ParseTimestampOrIso(string? raw)
	{
		if (string.IsNullOrWhiteSpace(raw))
		{
			return null;
		}
		string text = raw.Trim();
		if (long.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result) && result > 0)
		{
			return (result < 10000000000L) ? DateTimeOffset.FromUnixTimeSeconds(result) : DateTimeOffset.FromUnixTimeMilliseconds(result);
		}
		if (!DateTimeOffset.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var result2))
		{
			return null;
		}
		return result2;
	}

	private static bool ContainsExtendedRewardHint(string? message, string? l10nKey, string? dataText)
	{
		string text = $"{message} {l10nKey} {dataText}";
		if (!text.Contains("赠送", StringComparison.OrdinalIgnoreCase) && !text.Contains("延长", StringComparison.OrdinalIgnoreCase) && !text.Contains("天", StringComparison.OrdinalIgnoreCase) && !text.Contains("Extend", StringComparison.OrdinalIgnoreCase))
		{
			return text.Contains("GachaLog", StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}

	private static bool IsNotCurrentPeriodError(string? message, string? l10nKey)
	{
		string text = message + " " + l10nKey;
		if (!text.Contains("非当前", StringComparison.OrdinalIgnoreCase) && !text.Contains("NotCurrent", StringComparison.OrdinalIgnoreCase) && !text.Contains("ScheduleId", StringComparison.OrdinalIgnoreCase))
		{
			return text.Contains("期数", StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}

	[GeneratedRegex("^[0-9]{1,19}$", RegexOptions.CultureInvariant)]
	[GeneratedCode("System.Text.RegularExpressions.Generator", "8.0.14.42015")]
	private static Regex ValidIdRegex()
	{
		return _003CRegexGenerator_g_003EFA4DF73EECA42E695AD319D8DAA8435F11D21999C32D412968179D54BD0FE5F38__ValidIdRegex_7.Instance;
	}

	[GeneratedRegex("^\\d{4}-\\d{2}-\\d{2} \\d{2}:\\d{2}:\\d{2}$", RegexOptions.CultureInvariant)]
	[GeneratedCode("System.Text.RegularExpressions.Generator", "8.0.14.42015")]
	private static Regex ValidTimeRegex()
	{
		return _003CRegexGenerator_g_003EFA4DF73EECA42E695AD319D8DAA8435F11D21999C32D412968179D54BD0FE5F38__ValidTimeRegex_8.Instance;
	}

	public HutaoCloudService(ICloudSyncService cloudSync, MetadataRepository metadataRepo, GameRecordApiClient gameRecordApiClient)
	{
		_cloudSync = cloudSync;
		_metadataRepo = metadataRepo;
		_gameRecordApiClient = gameRecordApiClient;
		_sessionFilePath = Path.Combine(AppPaths.SettingsDir, "hutao_cloud_session.dat");
		_deviceIdFilePath = Path.Combine(AppPaths.SettingsDir, "hutao_device_id.txt");
		_deviceId = LoadOrCreateDeviceId();
		string text = ((!string.IsNullOrWhiteSpace(AppVersionHelper.NumericVersion)) ? AppVersionHelper.NumericVersion : "1.0.0");
		_hutaoHttpClient = new HttpClient(new HttpClientHandler
		{
			AutomaticDecompression = (DecompressionMethods.GZip | DecompressionMethods.Deflate)
		})
		{
			BaseAddress = BaseUri,
			Timeout = TimeSpan.FromSeconds(45.0)
		};
		_hutaoHttpClient.DefaultRequestHeaders.TryAddWithoutValidation("x-hutao-device-id", _deviceId);
		_hutaoHttpClient.DefaultRequestHeaders.TryAddWithoutValidation("User-Agent", "FufuLauncher/" + text);
		_catalogHttpClient = new HttpClient(new HttpClientHandler
		{
			AutomaticDecompression = (DecompressionMethods.GZip | DecompressionMethods.Deflate)
		})
		{
			Timeout = TimeSpan.FromSeconds(25.0)
		};
		_catalogHttpClient.DefaultRequestHeaders.TryAddWithoutValidation("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/124.0.0.0 Safari/537.36");
		_catalogHttpClient.DefaultRequestHeaders.TryAddWithoutValidation("Referer", "https://webstatic.mihoyo.com");
	}

	public async Task InitializeAsync()
	{
		LoadSessionFromDisk();
		if (IsLoggedIn && await EnsureAuthenticatedAsync())
		{
			await RefreshUserInfoAsync();
		}
	}

	public async Task<bool> EnsureAuthenticatedAsync()
	{
		if (string.IsNullOrEmpty(_refreshToken))
		{
			return false;
		}
		long num = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
		if (!string.IsNullOrEmpty(_accessToken) && _accessTokenExpiresAtUnix > num + 60)
		{
			return true;
		}
		await _authLock.WaitAsync();
		try
		{
			num = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
			if (!string.IsNullOrEmpty(_accessToken) && _accessTokenExpiresAtUnix > num + 60)
			{
				return true;
			}
			if (string.IsNullOrEmpty(_refreshToken))
			{
				return false;
			}
			var payload = new
			{
				RefreshToken = EncryptRsa(_refreshToken)
			};
			(int, string, string, HutaoTokenSet, HttpStatusCode) tuple = await SendRawRequestAsync<HutaoTokenSet>(HttpMethod.Post, "/Passport/v2/RefreshToken", payload, requiresAuth: false);
			if (tuple.Item1 == 0 && tuple.Item4 != null && !string.IsNullOrWhiteSpace(tuple.Item4.AccessToken))
			{
				ApplyTokenSet(_email, tuple.Item4);
				return true;
			}
			if (tuple.Item1 == 514002 || tuple.Item5 == HttpStatusCode.Unauthorized)
			{
				ClearSession();
			}
			return false;
		}
		finally
		{
			_authLock.Release();
		}
	}

	private async Task<HutaoOperationResult<T>?> EnsureFufuCloudReadyAsync<T>()
	{
		bool flag = !_cloudSync.IsLoggedIn;
		if (!flag)
		{
			flag = !(await _cloudSync.EnsureAuthenticatedAsync());
		}
		if (flag)
		{
			return Fail<T>("HutaoSync_ErrFufuLoginRequired".GetLocalized());
		}
		if (_cloudSync.IsLocked)
		{
			return Fail<T>("CloudSync_ErrLocked".GetLocalized());
		}
		return null;
	}

	private async Task<HutaoOperationResult<T>?> EnsureGachaServiceAvailableAsync<T>()
	{
		if (_currentUserInfo == null)
		{
			HutaoOperationResult<HutaoUserInfo> hutaoOperationResult = await RefreshUserInfoAsync();
			if (!hutaoOperationResult.Ok)
			{
				return new HutaoOperationResult<T>
				{
					Ok = false,
					Message = hutaoOperationResult.Message,
					AuthInvalidated = hutaoOperationResult.AuthInvalidated
				};
			}
		}
		if (_currentUserInfo == null || !_currentUserInfo.HasValidGachaPlan)
		{
			return Fail<T>("HutaoSync_ErrNoGachaService".GetLocalized());
		}
		return null;
	}

	private async Task<(Dictionary<int, (string Name, string ItemType, string RankType)> ById, Dictionary<string, int> ByName)> ResolveItemCatalogAsync(CancellationToken cancellationToken)
	{
		List<MetadataEntity> entities = _metadataRepo.GetAllMetadata();
		if (!_calculatorCatalogLoaded)
		{
			List<MetadataEntity> fetched = new List<MetadataEntity>();
			await TryFetchCalculatorCatalogAsync("https://api-takumi.mihoyo.com/event/e20200928calculate/v1/avatar/list", new
			{
				page = 1,
				size = 1000,
				is_all = true
			}, isAvatar: true, fetched, cancellationToken);
			await TryFetchCalculatorCatalogAsync("https://api-takumi.mihoyo.com/event/e20200928calculate/v1/weapon/list", new
			{
				page = 1,
				size = 1000,
				weapon_levels = new int[5] { 1, 2, 3, 4, 5 }
			}, isAvatar: false, fetched, cancellationToken);
			if (fetched.Count > 0)
			{
				try
				{
					_metadataRepo.UpsertMetadata(fetched);
					entities = _metadataRepo.GetAllMetadata();
				}
				catch
				{
					entities = entities.Concat(fetched).ToList();
				}
			}
			_calculatorCatalogLoaded = true;
		}
		Dictionary<int, (string, string, string)> dictionary = new Dictionary<int, (string, string, string)>();
		Dictionary<string, int> dictionary2 = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
		foreach (MetadataEntity item3 in entities)
		{
			if (int.TryParse(item3.ItemId, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result) && result > 0)
			{
				string item = ((string.Equals(item3.Type, "char", StringComparison.OrdinalIgnoreCase) || string.Equals(item3.Type, "角色", StringComparison.Ordinal) || result >= 10000000) ? "角色" : "武器");
				string text = item3.Name ?? string.Empty;
				string item2 = item3.Rank ?? string.Empty;
				if (!dictionary.ContainsKey(result) || (!string.IsNullOrEmpty(text) && string.IsNullOrEmpty(dictionary[result].Item1)))
				{
					dictionary[result] = (text, item, item2);
				}
				if (!string.IsNullOrWhiteSpace(text))
				{
					dictionary2[text.Trim()] = result;
				}
			}
		}
		return (ById: dictionary, ByName: dictionary2);
	}

	private async Task TryFetchCalculatorCatalogAsync(string url, object payload, bool isAvatar, List<MetadataEntity> output, CancellationToken cancellationToken)
	{
		_ = 1;
		try
		{
			using HttpRequestMessage req = new HttpRequestMessage(HttpMethod.Post, url)
			{
				Content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json")
			};
			using HttpResponseMessage resp = await _catalogHttpClient.SendAsync(req, cancellationToken);
			if (!resp.IsSuccessStatusCode)
			{
				return;
			}
			using JsonDocument jsonDocument = JsonDocument.Parse(await resp.Content.ReadAsStringAsync(cancellationToken));
			if (!jsonDocument.RootElement.TryGetProperty("data", out var value) || !value.TryGetProperty("list", out var value2) || value2.ValueKind != JsonValueKind.Array)
			{
				return;
			}
			foreach (JsonElement item in value2.EnumerateArray())
			{
				JsonElement value3;
				string text = (item.TryGetProperty("name", out value3) ? value3.GetString() : null);
				if (string.IsNullOrWhiteSpace(text) || text == "旅行者")
				{
					continue;
				}
				JsonElement value4;
				int value5;
				string text2 = ((item.TryGetProperty("id", out value4) && value4.TryGetInt32(out value5)) ? value5.ToString(CultureInfo.InvariantCulture) : string.Empty);
				if (!string.IsNullOrEmpty(text2))
				{
					JsonElement value6;
					string imgSrc = (item.TryGetProperty("icon", out value6) ? (value6.GetString() ?? string.Empty) : string.Empty);
					string rank = string.Empty;
					JsonElement value9;
					int value10;
					if (isAvatar && item.TryGetProperty("avatar_level", out var value7) && value7.TryGetInt32(out var value8))
					{
						rank = value8.ToString(CultureInfo.InvariantCulture);
					}
					else if (!isAvatar && item.TryGetProperty("weapon_level", out value9) && value9.TryGetInt32(out value10))
					{
						rank = value10.ToString(CultureInfo.InvariantCulture);
					}
					string elementSrc = string.Empty;
					if (isAvatar && item.TryGetProperty("element_attr_id", out var value11) && value11.TryGetInt32(out var value12))
					{
						elementSrc = ElementMapping.GetElementIconUrl(value12) ?? string.Empty;
					}
					output.Add(new MetadataEntity
					{
						Name = text.Trim(),
						ImgSrc = imgSrc,
						ElementSrc = elementSrc,
						Type = (isAvatar ? "char" : "weapon"),
						Rank = rank,
						ItemId = text2
					});
				}
			}
		}
		catch
		{
		}
	}

	public async Task<HutaoOperationResult<List<HutaoGachaEntry>>> GetGachaEntriesAsync()
	{
		HutaoOperationResult<List<HutaoGachaEntry>> hutaoOperationResult = await SendAuthenticatedAsync<List<HutaoGachaEntry>>(HttpMethod.Get, "/GachaLog/Entries", null);
		if (!hutaoOperationResult.Ok)
		{
			return hutaoOperationResult;
		}
		return new HutaoOperationResult<List<HutaoGachaEntry>>
		{
			Ok = true,
			Data = (hutaoOperationResult.Data ?? new List<HutaoGachaEntry>())
		};
	}

	public async Task<HutaoOperationResult<int>> DeleteGachaUidAsync(string uid)
	{
		if (string.IsNullOrWhiteSpace(uid))
		{
			return Fail<int>("HutaoSync_ErrSelectUidFirst".GetLocalized());
		}
		string path = "/GachaLog/Delete?Uid=" + Uri.EscapeDataString(uid.Trim());
		return await SendAuthenticatedAsync<int>(HttpMethod.Get, path, null);
	}

	public async Task<HutaoOperationResult<HutaoBridgeTransferSummary>> PullGachaToFufuCloudAsync(IReadOnlyList<string> uids, string targetSlot, bool mergeExistingFufuArchive, bool overwriteExisting = true, CancellationToken cancellationToken = default(CancellationToken))
	{
		HutaoOperationResult<HutaoBridgeTransferSummary> hutaoOperationResult = await EnsureFufuCloudReadyAsync<HutaoBridgeTransferSummary>();
		if (hutaoOperationResult != null)
		{
			return hutaoOperationResult;
		}
		List<string> cleanUids = (from u in uids ?? Array.Empty<string>()
			where !string.IsNullOrWhiteSpace(u)
			select u.Trim()).Distinct<string>(StringComparer.Ordinal).ToList();
		if (cleanUids.Count == 0)
		{
			return Fail<HutaoBridgeTransferSummary>("HutaoSync_ErrSelectUidFirst".GetLocalized());
		}
		if (!_cloudSync.IsValidSlotName(targetSlot))
		{
			return Fail<HutaoBridgeTransferSummary>("CloudSync_ErrInvalidSlot".GetLocalized());
		}
		string normalizedSlot = targetSlot.Trim();
		HutaoOperationResult<HutaoBridgeTransferSummary> hutaoOperationResult2 = await EnsureGachaServiceAvailableAsync<HutaoBridgeTransferSummary>();
		if (hutaoOperationResult2 != null)
		{
			return hutaoOperationResult2;
		}
		(Dictionary<int, (string Name, string ItemType, string RankType)> ById, Dictionary<string, int> ByName) catalog = await ResolveItemCatalogAsync(cancellationToken);
		Dictionary<string, UIGFEntry> uidEntries = new Dictionary<string, UIGFEntry>(StringComparer.Ordinal);
		int downloadedCount = 0;
		foreach (string uid in cleanUids)
		{
			cancellationToken.ThrowIfCancellationRequested();
			HutaoOperationResult<Dictionary<string, long>> hutaoOperationResult3 = await SendAuthenticatedAsync<Dictionary<string, long>>(HttpMethod.Get, "/GachaLog/EndIds?Uid=" + Uri.EscapeDataString(uid), null, cancellationToken);
			if (!hutaoOperationResult3.Ok)
			{
				return new HutaoOperationResult<HutaoBridgeTransferSummary>
				{
					Ok = false,
					Message = hutaoOperationResult3.Message,
					AuthInvalidated = hutaoOperationResult3.AuthInvalidated
				};
			}
			IEnumerable<int> enumerable = QueryTypes.AsEnumerable();
			Dictionary<string, long> data = hutaoOperationResult3.Data;
			if (data != null && data.Count > 0)
			{
				enumerable = (from kv in hutaoOperationResult3.Data
					where kv.Value > 0 && int.TryParse(kv.Key, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result) && ((ReadOnlySpan<int>)QueryTypes).Contains(result)
					select int.Parse(kv.Key, CultureInfo.InvariantCulture)).Distinct().ToList();
			}
			int tz = ResolveDefaultTimezone(uid);
			Dictionary<string, UIGFItem> itemMap = new Dictionary<string, UIGFItem>(StringComparer.Ordinal);
			foreach (int queryType in enumerable)
			{
				long? cursor = null;
				while (true)
				{
					cancellationToken.ThrowIfCancellationRequested();
					string path = (cursor.HasValue ? $"{"/GachaLog/LimitedRetrieve"}?uid={Uri.EscapeDataString(uid)}&configType={queryType}&endId={cursor.Value}&count=200" : $"{"/GachaLog/LimitedRetrieve"}?uid={Uri.EscapeDataString(uid)}&configType={queryType}&count=200");
					HutaoOperationResult<List<HutaoGachaItem>> hutaoOperationResult4 = await SendAuthenticatedAsync<List<HutaoGachaItem>>(HttpMethod.Get, path, null, cancellationToken);
					if (!hutaoOperationResult4.Ok)
					{
						return new HutaoOperationResult<HutaoBridgeTransferSummary>
						{
							Ok = false,
							Message = hutaoOperationResult4.Message,
							AuthInvalidated = hutaoOperationResult4.AuthInvalidated
						};
					}
					List<HutaoGachaItem> list = hutaoOperationResult4.Data ?? new List<HutaoGachaItem>();
					if (list.Count == 0)
					{
						break;
					}
					long num = long.MaxValue;
					foreach (HutaoGachaItem item in list)
					{
						if (item.Id > 0)
						{
							if (item.Id < num)
							{
								num = item.Id;
							}
							UIGFItem uIGFItem = ConvertHutaoItemToUigf(item, tz, catalog);
							if (uIGFItem != null)
							{
								itemMap[uIGFItem.Id] = uIGFItem;
							}
						}
					}
					if (list.Count < 200 || num == long.MaxValue || (cursor.HasValue && num >= cursor.Value))
					{
						break;
					}
					cursor = num;
				}
			}
			if (itemMap.Count > 0)
			{
				downloadedCount += itemMap.Count;
				uidEntries[uid] = new UIGFEntry
				{
					Uid = uid,
					Timezone = tz,
					Lang = "zh-cn",
					List = itemMap.Values.OrderByDescending((UIGFItem x) => (!long.TryParse(x.Id, out var result)) ? 0 : result).ToList()
				};
			}
		}
		if (uidEntries.Count == 0)
		{
			return Fail<HutaoBridgeTransferSummary>("HutaoSync_ErrNoHutaoGachaData".GetLocalized());
		}
		if (mergeExistingFufuArchive)
		{
			CloudApiResult<CloudArchiveListData> cloudApiResult = await _cloudSync.ListArchivesAsync("uigf");
			if (cloudApiResult.Ok && (cloudApiResult.Data?.Archives.Any((CloudArchiveItem a) => string.Equals(a.DataType, "uigf", StringComparison.OrdinalIgnoreCase) && string.Equals(a.Slot, normalizedSlot, StringComparison.OrdinalIgnoreCase)) ?? false))
			{
				CloudPullResult cloudPullResult = await _cloudSync.PullArchiveAsync("uigf", normalizedSlot);
				if (cloudPullResult.Ok && !string.IsNullOrWhiteSpace(cloudPullResult.JsonContent))
				{
					MergeExistingUigfIntoEntries(cloudPullResult.JsonContent, uidEntries, catalog);
				}
			}
		}
		string text = BuildStrictUigfV4Json(uidEntries);
		if (string.IsNullOrWhiteSpace(text))
		{
			return Fail<HutaoBridgeTransferSummary>("HutaoSync_ErrNoHutaoGachaData".GetLocalized());
		}
		CloudApiResult<CloudUploadResultData> cloudApiResult2 = await _cloudSync.UploadArchiveAsync("uigf", normalizedSlot, text, overwriteExisting || mergeExistingFufuArchive);
		if (!cloudApiResult2.Ok)
		{
			return Fail<HutaoBridgeTransferSummary>(_cloudSync.FormatFriendlyError(cloudApiResult2.Code, cloudApiResult2.Message, cloudApiResult2.HttpStatusCode));
		}
		int num2 = uidEntries.Values.Sum((UIGFEntry e) => e.List.Count);
		HutaoOperationResult<HutaoBridgeTransferSummary> hutaoOperationResult5 = new HutaoOperationResult<HutaoBridgeTransferSummary>();
		hutaoOperationResult5.Ok = true;
		hutaoOperationResult5.Message = string.Format("HutaoSync_MsgPullGachaSuccess".GetLocalized(), cleanUids.Count, downloadedCount, normalizedSlot, num2);
		hutaoOperationResult5.Data = new HutaoBridgeTransferSummary
		{
			TargetSlot = normalizedSlot,
			UidCount = uidEntries.Count,
			TransferredRecords = downloadedCount,
			TotalMergedRecords = num2
		};
		return hutaoOperationResult5;
	}

	public async Task<HutaoOperationResult<List<FufuCloudUigfUidItem>>> InspectFufuCloudUigfAsync(string slot)
	{
		HutaoOperationResult<List<FufuCloudUigfUidItem>> hutaoOperationResult = await EnsureFufuCloudReadyAsync<List<FufuCloudUigfUidItem>>();
		if (hutaoOperationResult != null)
		{
			return hutaoOperationResult;
		}
		if (string.IsNullOrWhiteSpace(slot))
		{
			return Fail<List<FufuCloudUigfUidItem>>("HutaoSync_ErrSelectFufuArchive".GetLocalized());
		}
		CloudPullResult cloudPullResult = await _cloudSync.PullArchiveAsync("uigf", slot.Trim());
		if (!cloudPullResult.Ok)
		{
			return Fail<List<FufuCloudUigfUidItem>>(_cloudSync.FormatFriendlyError(cloudPullResult.Code, cloudPullResult.Message, cloudPullResult.HttpStatusCode));
		}
		Dictionary<string, UIGFEntry> dictionary = ParseUigfEntries(cloudPullResult.JsonContent);
		if (dictionary.Count == 0)
		{
			return Fail<List<FufuCloudUigfUidItem>>("HutaoSync_ErrArchiveNoValidRecords".GetLocalized());
		}
		List<FufuCloudUigfUidItem> data = (from e in dictionary.Values.OrderBy<UIGFEntry, string>((UIGFEntry e) => e.Uid, StringComparer.Ordinal)
			select new FufuCloudUigfUidItem
			{
				Uid = e.Uid,
				RecordCount = e.List.Count,
				IsSelected = true
			}).ToList();
		return new HutaoOperationResult<List<FufuCloudUigfUidItem>>
		{
			Ok = true,
			Data = data
		};
	}

	public async Task<HutaoOperationResult<HutaoBridgeTransferSummary>> PushFufuCloudGachaToHutaoAsync(string slot, IReadOnlyList<string> selectedUids, CancellationToken cancellationToken = default(CancellationToken))
	{
		HutaoOperationResult<HutaoBridgeTransferSummary> hutaoOperationResult = await EnsureFufuCloudReadyAsync<HutaoBridgeTransferSummary>();
		if (hutaoOperationResult != null)
		{
			return hutaoOperationResult;
		}
		if (string.IsNullOrWhiteSpace(slot))
		{
			return Fail<HutaoBridgeTransferSummary>("HutaoSync_ErrSelectFufuArchive".GetLocalized());
		}
		HashSet<string> uidSet = (from u in selectedUids ?? Array.Empty<string>()
			where !string.IsNullOrWhiteSpace(u)
			select u.Trim()).ToHashSet<string>(StringComparer.Ordinal);
		if (uidSet.Count == 0)
		{
			return Fail<HutaoBridgeTransferSummary>("HutaoSync_ErrSelectUidFirst".GetLocalized());
		}
		HutaoOperationResult<HutaoBridgeTransferSummary> hutaoOperationResult2 = await EnsureGachaServiceAvailableAsync<HutaoBridgeTransferSummary>();
		if (hutaoOperationResult2 != null)
		{
			return hutaoOperationResult2;
		}
		CloudPullResult cloudPullResult = await _cloudSync.PullArchiveAsync("uigf", slot.Trim());
		if (!cloudPullResult.Ok)
		{
			return Fail<HutaoBridgeTransferSummary>(_cloudSync.FormatFriendlyError(cloudPullResult.Code, cloudPullResult.Message, cloudPullResult.HttpStatusCode));
		}
		Dictionary<string, UIGFEntry> dictionary = ParseUigfEntries(cloudPullResult.JsonContent);
		List<UIGFEntry> targetEntries = dictionary.Values.Where((UIGFEntry e) => uidSet.Contains(e.Uid) && e.List.Count > 0).ToList();
		if (targetEntries.Count == 0)
		{
			return Fail<HutaoBridgeTransferSummary>("HutaoSync_ErrArchiveNoValidRecords".GetLocalized());
		}
		(Dictionary<int, (string Name, string ItemType, string RankType)> ById, Dictionary<string, int> ByName) catalog = await ResolveItemCatalogAsync(cancellationToken);
		int totalUploaded = 0;
		int alreadySyncedCount = 0;
		int skippedInvalidCount = 0;
		foreach (UIGFEntry entry in targetEntries)
		{
			cancellationToken.ThrowIfCancellationRequested();
			HutaoOperationResult<Dictionary<string, long>> hutaoOperationResult3 = await SendAuthenticatedAsync<Dictionary<string, long>>(HttpMethod.Get, "/GachaLog/EndIds?Uid=" + Uri.EscapeDataString(entry.Uid), null, cancellationToken);
			if (!hutaoOperationResult3.Ok)
			{
				return new HutaoOperationResult<HutaoBridgeTransferSummary>
				{
					Ok = false,
					Message = hutaoOperationResult3.Message,
					AuthInvalidated = hutaoOperationResult3.AuthInvalidated
				};
			}
			Dictionary<string, long> dictionary2 = hutaoOperationResult3.Data ?? new Dictionary<string, long>(StringComparer.Ordinal);
			int timezone = entry.Timezone;
			int tzHours = ((timezone >= -12 && timezone <= 14) ? entry.Timezone : ResolveDefaultTimezone(entry.Uid));
			HashSet<long> hashSet = new HashSet<long>();
			List<HutaoGachaItem> toUpload = new List<HutaoGachaItem>();
			foreach (UIGFItem item in entry.List)
			{
				if (!long.TryParse((item.Id ?? string.Empty).Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var result) || result <= 0)
				{
					skippedInvalidCount++;
					continue;
				}
				if (!hashSet.Add(result))
				{
					skippedInvalidCount++;
					continue;
				}
				int num = ParseGachaTypeInt(item.GachaType, item.UigfGachaType);
				int num2;
				switch (num)
				{
				case 0:
					skippedInvalidCount++;
					continue;
				default:
					num2 = ParseGachaTypeInt(item.UigfGachaType, num.ToString(CultureInfo.InvariantCulture));
					break;
				case 400:
					num2 = 301;
					break;
				}
				int num3 = num2;
				bool flag;
				switch (num3)
				{
				case 100:
				case 200:
				case 301:
				case 302:
				case 500:
					flag = true;
					break;
				default:
					flag = false;
					break;
				}
				if (!flag)
				{
					num3 = ((num == 400) ? 301 : 200);
				}
				long valueOrDefault = dictionary2.GetValueOrDefault(num3.ToString(CultureInfo.InvariantCulture), 0L);
				if (result <= valueOrDefault)
				{
					alreadySyncedCount++;
					continue;
				}
				int num4 = ResolveItemId(item, catalog);
				if (num4 <= 0)
				{
					skippedInvalidCount++;
					continue;
				}
				string text = FormatHutaoIsoTime(item.Time, tzHours);
				if (text == null)
				{
					skippedInvalidCount++;
					continue;
				}
				toUpload.Add(new HutaoGachaItem
				{
					GachaType = num,
					QueryType = num3,
					ItemId = num4,
					Time = text,
					Id = result
				});
			}
			if (toUpload.Count == 0)
			{
				continue;
			}
			toUpload.Sort((HutaoGachaItem a, HutaoGachaItem b) => a.Id.CompareTo(b.Id));
			for (int i = 0; i < toUpload.Count; i += 5000)
			{
				cancellationToken.ThrowIfCancellationRequested();
				List<HutaoGachaItem> batch = toUpload.Skip(i).Take(5000).ToList();
				var payload = new
				{
					Uid = entry.Uid,
					Items = batch
				};
				HutaoOperationResult<JsonElement?> hutaoOperationResult4 = await SendAuthenticatedAsync<JsonElement?>(HttpMethod.Post, "/GachaLog/Upload", payload, cancellationToken);
				if (!hutaoOperationResult4.Ok)
				{
					return new HutaoOperationResult<HutaoBridgeTransferSummary>
					{
						Ok = false,
						Message = hutaoOperationResult4.Message,
						AuthInvalidated = hutaoOperationResult4.AuthInvalidated
					};
				}
				totalUploaded += batch.Count;
			}
		}
		int skippedRecords = alreadySyncedCount + skippedInvalidCount;
		if (totalUploaded == 0)
		{
			if (alreadySyncedCount == 0 && skippedInvalidCount > 0)
			{
				return Fail<HutaoBridgeTransferSummary>("HutaoSync_ErrArchiveNoValidRecords".GetLocalized());
			}
			return new HutaoOperationResult<HutaoBridgeTransferSummary>
			{
				Ok = true,
				Message = "HutaoSync_MsgPushGachaUpToDate".GetLocalized(),
				Data = new HutaoBridgeTransferSummary
				{
					TargetSlot = slot.Trim(),
					UidCount = targetEntries.Count,
					TransferredRecords = 0,
					SkippedRecords = skippedRecords
				}
			};
		}
		return new HutaoOperationResult<HutaoBridgeTransferSummary>
		{
			Ok = true,
			Message = string.Format("HutaoSync_MsgPushGachaSuccess".GetLocalized(), targetEntries.Count, totalUploaded),
			Data = new HutaoBridgeTransferSummary
			{
				TargetSlot = slot.Trim(),
				UidCount = targetEntries.Count,
				TransferredRecords = totalUploaded,
				SkippedRecords = skippedRecords
			}
		};
	}

	private static UIGFItem? ConvertHutaoItemToUigf(HutaoGachaItem item, int timezoneOffset, (Dictionary<int, (string Name, string ItemType, string RankType)> ById, Dictionary<string, int> ByName) catalog)
	{
		string text = item.Id.ToString(CultureInfo.InvariantCulture);
		if (!ValidIdRegex().IsMatch(text))
		{
			return null;
		}
		string text2 = (ValidGachaTypes.Contains(item.GachaType) ? item.GachaType.ToString(CultureInfo.InvariantCulture) : (ValidGachaTypes.Contains(item.QueryType) ? item.QueryType.ToString(CultureInfo.InvariantCulture) : "200"));
		bool flag;
		switch (item.QueryType)
		{
		case 100:
		case 200:
		case 301:
		case 302:
		case 500:
			flag = true;
			break;
		default:
			flag = false;
			break;
		}
		string uigfGachaType = (flag ? item.QueryType.ToString(CultureInfo.InvariantCulture) : ((text2 == "400") ? "301" : text2));
		string text3 = FormatUigfLocalTime(item.Time, timezoneOffset);
		if (text3 == null || !ValidTimeRegex().IsMatch(text3))
		{
			return null;
		}
		catalog.ById.TryGetValue(item.ItemId, out (string, string, string) value);
		string itemType = ((!string.IsNullOrEmpty(value.Item2)) ? value.Item2 : ((item.ItemId >= 10000000) ? "角色" : "武器"));
		return new UIGFItem
		{
			UigfGachaType = uigfGachaType,
			GachaType = text2,
			ItemId = ((item.ItemId > 0) ? item.ItemId.ToString(CultureInfo.InvariantCulture) : string.Empty),
			Count = "1",
			Time = text3,
			Name = (value.Item1 ?? string.Empty),
			ItemType = itemType,
			RankType = (value.Item3 ?? string.Empty),
			Id = text
		};
	}

	private static Dictionary<string, UIGFEntry> ParseUigfEntries(string jsonContent)
	{
		Dictionary<string, UIGFEntry> dictionary = new Dictionary<string, UIGFEntry>(StringComparer.Ordinal);
		if (string.IsNullOrWhiteSpace(jsonContent))
		{
			return dictionary;
		}
		UIGFJson uIGFJson;
		try
		{
			uIGFJson = JsonSerializer.Deserialize<UIGFJson>(jsonContent, JsonOptions);
		}
		catch
		{
			return dictionary;
		}
		if (uIGFJson == null)
		{
			return dictionary;
		}
		if (uIGFJson.Hk4e != null && uIGFJson.Hk4e.Count > 0)
		{
			foreach (UIGFEntry item in uIGFJson.Hk4e)
			{
				string text = (item.Uid ?? string.Empty).Trim();
				if (!string.IsNullOrWhiteSpace(text) && item.List != null && item.List.Count != 0)
				{
					string text2 = (item.Lang ?? string.Empty).Trim().ToLowerInvariant();
					if (!SupportedUigfLangs.Contains(text2))
					{
						text2 = "zh-cn";
					}
					int timezone = item.Timezone;
					int timezone2 = ((timezone >= -12 && timezone <= 14) ? item.Timezone : ResolveDefaultTimezone(text));
					if (!dictionary.TryGetValue(text, out var value))
					{
						value = (dictionary[text] = new UIGFEntry
						{
							Uid = text,
							Timezone = timezone2,
							Lang = text2,
							List = new List<UIGFItem>()
						});
					}
					value.List.AddRange(item.List);
				}
			}
		}
		else if (uIGFJson.List != null && uIGFJson.List.Count > 0)
		{
			string text3 = (uIGFJson.Info?.Uid ?? string.Empty).Trim();
			if (!string.IsNullOrWhiteSpace(text3))
			{
				string text4 = (uIGFJson.Info?.Lang ?? string.Empty).Trim().ToLowerInvariant();
				if (!SupportedUigfLangs.Contains(text4))
				{
					text4 = "zh-cn";
				}
				dictionary[text3] = new UIGFEntry
				{
					Uid = text3,
					Timezone = ResolveDefaultTimezone(text3),
					Lang = text4,
					List = uIGFJson.List
				};
			}
		}
		return dictionary;
	}

	private static void MergeExistingUigfIntoEntries(string existingJson, Dictionary<string, UIGFEntry> targetEntries, (Dictionary<int, (string Name, string ItemType, string RankType)> ById, Dictionary<string, int> ByName) catalog)
	{
		foreach (var (key, uIGFEntry2) in ParseUigfEntries(existingJson))
		{
			if (!targetEntries.TryGetValue(key, out UIGFEntry value))
			{
				targetEntries[key] = uIGFEntry2;
				continue;
			}
			Dictionary<string, UIGFItem> dictionary = new Dictionary<string, UIGFItem>(StringComparer.Ordinal);
			foreach (UIGFItem item in uIGFEntry2.List)
			{
				string text2 = (item.Id ?? string.Empty).Trim();
				if (!string.IsNullOrEmpty(text2))
				{
					EnrichUigfItemFromCatalog(item, catalog);
					dictionary[text2] = item;
				}
			}
			foreach (UIGFItem item2 in value.List)
			{
				string text3 = (item2.Id ?? string.Empty).Trim();
				if (!string.IsNullOrEmpty(text3))
				{
					EnrichUigfItemFromCatalog(item2, catalog);
					if (!dictionary.TryGetValue(text3, out var value2) || (string.IsNullOrWhiteSpace(value2.Name) && !string.IsNullOrWhiteSpace(item2.Name)))
					{
						dictionary[text3] = item2;
					}
				}
			}
			value.List = dictionary.Values.OrderByDescending((UIGFItem x) => (!long.TryParse(x.Id, out var result)) ? 0 : result).ToList();
		}
	}

	private static void EnrichUigfItemFromCatalog(UIGFItem rec, (Dictionary<int, (string Name, string ItemType, string RankType)> ById, Dictionary<string, int> ByName) catalog)
	{
		if (int.TryParse(rec.ItemId, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result) && result > 0 && catalog.ById.TryGetValue(result, out (string, string, string) value))
		{
			if (string.IsNullOrWhiteSpace(rec.Name) && !string.IsNullOrEmpty(value.Item1))
			{
				(rec.Name, _, _) = value;
			}
			if (string.IsNullOrWhiteSpace(rec.ItemType) && !string.IsNullOrEmpty(value.Item2))
			{
				rec.ItemType = value.Item2;
			}
			if (string.IsNullOrWhiteSpace(rec.RankType) && !string.IsNullOrEmpty(value.Item3))
			{
				rec.RankType = value.Item3;
			}
		}
		else
		{
			if (!string.IsNullOrWhiteSpace(rec.ItemId) || string.IsNullOrWhiteSpace(rec.Name) || !catalog.ByName.TryGetValue(rec.Name.Trim(), out var value2))
			{
				return;
			}
			rec.ItemId = value2.ToString(CultureInfo.InvariantCulture);
			if (catalog.ById.TryGetValue(value2, out (string, string, string) value3))
			{
				if (string.IsNullOrWhiteSpace(rec.ItemType))
				{
					rec.ItemType = value3.Item2;
				}
				if (string.IsNullOrWhiteSpace(rec.RankType))
				{
					rec.RankType = value3.Item3;
				}
			}
		}
	}

	private static string BuildStrictUigfV4Json(Dictionary<string, UIGFEntry> uidEntries)
	{
		List<object> list = new List<object>();
		int num = 0;
		foreach (var (text2, uIGFEntry2) in uidEntries.OrderBy<KeyValuePair<string, UIGFEntry>, string>((KeyValuePair<string, UIGFEntry> kv) => kv.Key, StringComparer.Ordinal))
		{
			if (string.IsNullOrWhiteSpace(text2) || text2.Length > 64)
			{
				continue;
			}
			List<object> list2 = new List<object>();
			HashSet<string> hashSet = new HashSet<string>(StringComparer.Ordinal);
			foreach (UIGFItem item in uIGFEntry2.List)
			{
				if (num >= 250000)
				{
					break;
				}
				string text3 = (item.Id ?? string.Empty).Trim();
				if (!ValidIdRegex().IsMatch(text3) || !hashSet.Add(text3))
				{
					continue;
				}
				string text4 = NormalizeTimeForUigf(item.Time);
				if (text4 == null || !ValidTimeRegex().IsMatch(text4))
				{
					continue;
				}
				int num2 = ParseGachaTypeInt(item.GachaType, item.UigfGachaType);
				if (num2 != 0)
				{
					string text5 = num2.ToString(CultureInfo.InvariantCulture);
					string text6 = ((text5 == "400") ? "301" : ParseGachaTypeInt(item.UigfGachaType, text5).ToString(CultureInfo.InvariantCulture));
					bool flag;
					switch (text6)
					{
					case "100":
					case "200":
					case "301":
					case "302":
					case "500":
						flag = true;
						break;
					default:
						flag = false;
						break;
					}
					if (!flag)
					{
						text6 = ((text5 == "400") ? "301" : "200");
					}
					list2.Add(new
					{
						uigf_gacha_type = text6,
						gacha_type = text5,
						item_id = TruncateString(item.ItemId, 64),
						count = (string.IsNullOrWhiteSpace(item.Count) ? "1" : TruncateString(item.Count, 16)),
						time = text4,
						name = TruncateString(item.Name, 128),
						item_type = TruncateString(item.ItemType, 64),
						rank_type = TruncateString(item.RankType, 16),
						id = text3
					});
					num++;
				}
			}
			if (list2.Count != 0)
			{
				string text7 = (uIGFEntry2.Lang ?? string.Empty).Trim().ToLowerInvariant();
				if (!SupportedUigfLangs.Contains(text7))
				{
					text7 = "zh-cn";
				}
				int timezone = uIGFEntry2.Timezone;
				list.Add(new
				{
					uid = text2,
					timezone = ((timezone >= -12 && timezone <= 14) ? uIGFEntry2.Timezone : ResolveDefaultTimezone(text2)),
					lang = text7,
					list = list2
				});
				if (num >= 250000)
				{
					break;
				}
			}
		}
		if (list.Count == 0)
		{
			return string.Empty;
		}
		string text8 = ((!string.IsNullOrWhiteSpace(AppVersionHelper.NumericVersion)) ? AppVersionHelper.NumericVersion : "1.0.0");
		if (text8.Length > 64)
		{
			text8 = text8.Substring(0, 64);
		}
		return JsonSerializer.Serialize(new
		{
			info = new
			{
				export_timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds(),
				export_app = "FufuLauncher",
				export_app_version = text8,
				version = "v4.0"
			},
			hk4e = list
		}, WriteJsonOptions);
	}

	private static int ResolveItemId(UIGFItem rec, (Dictionary<int, (string Name, string ItemType, string RankType)> ById, Dictionary<string, int> ByName) catalog)
	{
		if (int.TryParse((rec.ItemId ?? string.Empty).Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var result) && result > 0)
		{
			return result;
		}
		if (!string.IsNullOrWhiteSpace(rec.Name) && catalog.ByName.TryGetValue(rec.Name.Trim(), out var value))
		{
			return value;
		}
		return 0;
	}

	private static int ParseGachaTypeInt(string? primary, string? fallback)
	{
		if (int.TryParse((primary ?? string.Empty).Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var result) && ValidGachaTypes.Contains(result))
		{
			return result;
		}
		if (int.TryParse((fallback ?? string.Empty).Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var result2) && ValidGachaTypes.Contains(result2))
		{
			return result2;
		}
		return 0;
	}

	private static string? FormatUigfLocalTime(string? rawTime, int tzHours)
	{
		if (string.IsNullOrWhiteSpace(rawTime))
		{
			return null;
		}
		if (DateTimeOffset.TryParse(rawTime.Trim(), CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var result))
		{
			return result.ToOffset(TimeSpan.FromHours(tzHours)).ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
		}
		if (DateTime.TryParse(rawTime.Trim(), CultureInfo.InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out var result2))
		{
			return result2.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
		}
		return null;
	}

	private static string? NormalizeTimeForUigf(string? rawTime)
	{
		if (string.IsNullOrWhiteSpace(rawTime))
		{
			return null;
		}
		string text = rawTime.Trim();
		if (ValidTimeRegex().IsMatch(text))
		{
			return text;
		}
		if (!DateTime.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out var result))
		{
			return null;
		}
		return result.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
	}

	private static string? FormatHutaoIsoTime(string? rawTime, int tzHours)
	{
		if (string.IsNullOrWhiteSpace(rawTime))
		{
			return null;
		}
		string text = rawTime.Trim();
		TimeSpan offset = TimeSpan.FromHours(tzHours);
		if (DateTime.TryParseExact(text, ExactWishTimeFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out var result))
		{
			return new DateTimeOffset(DateTime.SpecifyKind(result, DateTimeKind.Unspecified), offset).ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture);
		}
		if (DateTimeOffset.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var result2))
		{
			return result2.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture);
		}
		if (DateTime.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out var result3))
		{
			return new DateTimeOffset(DateTime.SpecifyKind(result3, DateTimeKind.Unspecified), offset).ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture);
		}
		return null;
	}

	private static int ResolveDefaultTimezone(string uid)
	{
		if (uid.StartsWith('6'))
		{
			return -5;
		}
		if (uid.StartsWith('7'))
		{
			return 1;
		}
		return 8;
	}

	public async Task<HutaoOperationResult<HutaoStatisticsBundle>> GetHutaoStatisticsBundleAsync(bool lastPeriod, IReadOnlyList<string>? uids, CancellationToken cancellationToken = default(CancellationToken))
	{
		string text = (lastPeriod ? "?last=true" : "?last=false");
		Task<(int RetCode, string? Message, string? L10nKey, HutaoAbyssOverview? Data, HttpStatusCode HttpStatus)> overviewTask = SendRawRequestAsync<HutaoAbyssOverview>(HttpMethod.Get, "/Statistics/Overview" + text, null, requiresAuth: false, cancellationToken);
		Task<(int RetCode, string? Message, string? L10nKey, List<HutaoAbyssAvatarRateFloor>? Data, HttpStatusCode HttpStatus)> utilTask = SendRawRequestAsync<List<HutaoAbyssAvatarRateFloor>>(HttpMethod.Get, "/Statistics/Avatar/UtilizationRate" + text, null, requiresAuth: false, cancellationToken);
		Task<(int RetCode, string? Message, string? L10nKey, List<HutaoAbyssAvatarRateFloor>? Data, HttpStatusCode HttpStatus)> attendTask = SendRawRequestAsync<List<HutaoAbyssAvatarRateFloor>>(HttpMethod.Get, "/Statistics/Avatar/AttendanceRate" + text, null, requiresAuth: false, cancellationToken);
		Task<(int RetCode, string? Message, string? L10nKey, List<HutaoAbyssAvatarHolding>? Data, HttpStatusCode HttpStatus)> holdTask = SendRawRequestAsync<List<HutaoAbyssAvatarHolding>>(HttpMethod.Get, "/Statistics/Avatar/HoldingRate" + text, null, requiresAuth: false, cancellationToken);
		Task<(int RetCode, string? Message, string? L10nKey, List<HutaoAbyssTeamFloor>? Data, HttpStatusCode HttpStatus)> teamTask = SendRawRequestAsync<List<HutaoAbyssTeamFloor>>(HttpMethod.Get, "/Statistics/Team/Combination" + text, null, requiresAuth: false, cancellationToken);
		Task<(int RetCode, string? Message, string? L10nKey, HutaoRoleCombatStatistics? Data, HttpStatusCode HttpStatus)> theaterTask = SendRawRequestAsync<HutaoRoleCombatStatistics>(HttpMethod.Get, "/RoleCombat/Statistics", null, requiresAuth: false, cancellationToken);
		Task<(Dictionary<int, (string Name, string ItemType, string RankType)> ById, Dictionary<string, int> ByName)> catalogTask = ResolveItemCatalogAsync(cancellationToken);
		List<string> normalizedUids = (from u in uids ?? Array.Empty<string>()
			select (u ?? string.Empty).Trim() into u
			where !string.IsNullOrEmpty(u)
			select u).Distinct<string>(StringComparer.Ordinal).ToList();
		List<Task<(int RetCode, string Message, string L10nKey, HutaoRecordRankData Data, HttpStatusCode HttpStatus)>> rankTasks = ((!lastPeriod && normalizedUids.Count > 0) ? normalizedUids.Select((string targetUid) => SendRawRequestAsync<HutaoRecordRankData>(HttpMethod.Get, "/Record/Rank?Uid=" + Uri.EscapeDataString(targetUid), null, requiresAuth: false, cancellationToken)).ToList() : null);
		await Task.WhenAll(overviewTask, utilTask, attendTask, holdTask, teamTask, theaterTask, catalogTask);
		if (rankTasks != null && rankTasks.Count > 0)
		{
			await Task.WhenAll(rankTasks);
		}
		(int, string, string, HutaoAbyssOverview, HttpStatusCode) result = overviewTask.Result;
		(int, string, string, List<HutaoAbyssAvatarRateFloor>, HttpStatusCode) result2 = utilTask.Result;
		(int, string, string, List<HutaoAbyssAvatarRateFloor>, HttpStatusCode) result3 = attendTask.Result;
		(int, string, string, List<HutaoAbyssAvatarHolding>, HttpStatusCode) result4 = holdTask.Result;
		(int, string, string, List<HutaoAbyssTeamFloor>, HttpStatusCode) result5 = teamTask.Result;
		(int, string, string, HutaoRoleCombatStatistics, HttpStatusCode) result6 = theaterTask.Result;
		(Dictionary<int, (string, string, string)>, Dictionary<string, int>) result7 = catalogTask.Result;
		if (result.Item1 != 0 && result2.Item1 != 0 && result3.Item1 != 0 && result4.Item1 != 0 && result5.Item1 != 0 && result6.Item1 != 0)
		{
			return Fail<HutaoStatisticsBundle>(FormatFriendlyError(result.Item1, result.Item2, result.Item3, result.Item5));
		}
		Dictionary<int, (string, string, string)> item = result7.Item1;
		Dictionary<int, List<HutaoRankDisplayItem>> utilizationByFloor = BuildFloorRateRows(result2.Item4, item);
		Dictionary<int, List<HutaoRankDisplayItem>> attendanceByFloor = BuildFloorRateRows(result3.Item4, item);
		List<HutaoRankDisplayItem> holdingRates = BuildHoldingRows(result4.Item4, item);
		Dictionary<int, List<HutaoRankDisplayItem>> teamsByFloor = BuildTeamRows(result5.Item4, item);
		List<HutaoRankDisplayItem> roleCombatRates = BuildRoleCombatRows(result6.Item4, item);
		List<HutaoUidRankItem> list = new List<HutaoUidRankItem>(normalizedUids.Count);
		if (rankTasks != null)
		{
			for (int num = 0; num < normalizedUids.Count; num++)
			{
				(int, string, string, HutaoRecordRankData, HttpStatusCode) result8 = rankTasks[num].Result;
				HutaoRecordRankData hutaoRecordRankData = ((result8.Item1 == 0) ? result8.Item4 : null);
				HutaoRankValue hutaoRankValue = hutaoRecordRankData?.Damage;
				string damageAvatarName = ((hutaoRankValue != null && hutaoRankValue.Item > 0) ? ResolveAvatarName(hutaoRecordRankData.Damage.Item, item) : string.Empty);
				hutaoRankValue = hutaoRecordRankData?.TakeDamage;
				string takeDamageAvatarName = ((hutaoRankValue != null && hutaoRankValue.Item > 0) ? ResolveAvatarName(hutaoRecordRankData.TakeDamage.Item, item) : string.Empty);
				list.Add(new HutaoUidRankItem
				{
					Uid = normalizedUids[num],
					Rank = hutaoRecordRankData,
					DamageAvatarName = damageAvatarName,
					TakeDamageAvatarName = takeDamageAvatarName
				});
			}
		}
		return new HutaoOperationResult<HutaoStatisticsBundle>
		{
			Ok = true,
			Data = new HutaoStatisticsBundle
			{
				IsLastPeriod = lastPeriod,
				QueriedUids = normalizedUids,
				Overview = ((result.Item1 == 0) ? result.Item4 : null),
				RoleCombat = ((result6.Item1 == 0) ? result6.Item4 : null),
				UidRanks = list,
				UtilizationByFloor = utilizationByFloor,
				AttendanceByFloor = attendanceByFloor,
				HoldingRates = holdingRates,
				TeamsByFloor = teamsByFloor,
				RoleCombatRates = roleCombatRates
			}
		};
	}

	private static bool HasRequiredHutaoAvatars(IReadOnlyList<HutaoSimpleAvatar>? avatars)
	{
		if (avatars == null || avatars.Count <= 8)
		{
			return false;
		}
		HashSet<int> hashSet = avatars.Select((HutaoSimpleAvatar a) => a.AvatarId).ToHashSet();
		if ((hashSet.Contains(10000005) || hashSet.Contains(10000007)) && hashSet.Contains(10000021) && hashSet.Contains(10000015))
		{
			return hashSet.Contains(10000006);
		}
		return false;
	}

	private static string ExtractChallengeFailureReason(int retCode, string? message, string? l10nKey, HttpStatusCode httpStatus)
	{
		if (retCode == 500020 || (!string.IsNullOrWhiteSpace(message) && message.Contains("无效", StringComparison.OrdinalIgnoreCase)))
		{
			return "HutaoSync_ErrChallengeInvalidData".GetLocalized();
		}
		string text = FormatFriendlyError(retCode, message, l10nKey, httpStatus);
		string localized = "HutaoSync_ErrGeneric".GetLocalized();
		if (!string.Equals(text, localized, StringComparison.Ordinal))
		{
			return text;
		}
		if (string.IsNullOrWhiteSpace(message))
		{
			return localized;
		}
		return TruncateString(message, 48);
	}

	private static string ResolveAvatarName(int avatarId, Dictionary<int, (string Name, string ItemType, string RankType)> byId)
	{
		switch (avatarId)
		{
		case 10000005:
			return "HutaoSync_TravelerMaleName".GetLocalized();
		case 10000007:
			return "HutaoSync_TravelerFemaleName".GetLocalized();
		default:
		{
			if (!byId.TryGetValue(avatarId, out (string, string, string) value) || string.IsNullOrWhiteSpace(value.Item1))
			{
				return $"#{avatarId}";
			}
			return value.Item1;
		}
		}
	}

	private static Dictionary<int, List<HutaoRankDisplayItem>> BuildFloorRateRows(List<HutaoAbyssAvatarRateFloor>? floors, Dictionary<int, (string Name, string ItemType, string RankType)> byId)
	{
		Dictionary<int, List<HutaoRankDisplayItem>> dictionary = new Dictionary<int, List<HutaoRankDisplayItem>>();
		if (floors == null)
		{
			return dictionary;
		}
		foreach (HutaoAbyssAvatarRateFloor floor in floors)
		{
			List<HutaoItemRateIntDouble> list = (from r in floor.Ranks ?? new List<HutaoItemRateIntDouble>()
				where r.Item > 0
				orderby r.Rate descending
				select r).ToList();
			List<HutaoRankDisplayItem> list2 = new List<HutaoRankDisplayItem>(list.Count);
			for (int num = 0; num < list.Count; num++)
			{
				HutaoItemRateIntDouble hutaoItemRateIntDouble = list[num];
				list2.Add(new HutaoRankDisplayItem
				{
					RankNumberText = (num + 1).ToString(CultureInfo.InvariantCulture),
					PrimaryText = ResolveAvatarName(hutaoItemRateIntDouble.Item, byId),
					SecondaryText = string.Format("HutaoSync_StatsFloorFormat".GetLocalized(), floor.Floor),
					MetricText = $"{hutaoItemRateIntDouble.Rate * 100.0:0.0}%"
				});
			}
			dictionary[floor.Floor] = list2;
		}
		return dictionary;
	}

	private static List<HutaoRankDisplayItem> BuildHoldingRows(List<HutaoAbyssAvatarHolding>? holdings, Dictionary<int, (string Name, string ItemType, string RankType)> byId)
	{
		if (holdings == null)
		{
			return new List<HutaoRankDisplayItem>();
		}
		List<HutaoAbyssAvatarHolding> list = (from h in holdings
			where h.AvatarId > 0
			orderby h.HoldingRate descending
			select h).ToList();
		List<HutaoRankDisplayItem> list2 = new List<HutaoRankDisplayItem>(list.Count);
		for (int num = 0; num < list.Count; num++)
		{
			HutaoAbyssAvatarHolding hutaoAbyssAvatarHolding = list[num];
			List<string> list3 = (from c in hutaoAbyssAvatarHolding.Constellations ?? new List<HutaoItemRateIntDouble>()
				orderby c.Item
				select string.Format("HutaoSync_StatsConstellationFormat".GetLocalized(), c.Item, $"{c.Rate * 100.0:0.0}%")).ToList();
			list2.Add(new HutaoRankDisplayItem
			{
				RankNumberText = (num + 1).ToString(CultureInfo.InvariantCulture),
				PrimaryText = ResolveAvatarName(hutaoAbyssAvatarHolding.AvatarId, byId),
				SecondaryText = ((list3.Count > 0) ? string.Join(" · ", list3) : string.Empty),
				MetricText = $"{hutaoAbyssAvatarHolding.HoldingRate * 100.0:0.0}%"
			});
		}
		return list2;
	}

	private static Dictionary<int, List<HutaoRankDisplayItem>> BuildTeamRows(List<HutaoAbyssTeamFloor>? floors, Dictionary<int, (string Name, string ItemType, string RankType)> byId)
	{
		Dictionary<int, List<HutaoRankDisplayItem>> dictionary = new Dictionary<int, List<HutaoRankDisplayItem>>();
		if (floors == null)
		{
			return dictionary;
		}
		string upperLabel = "HutaoSync_StatsTeamUpperLabel".GetLocalized();
		string lowerLabel = "HutaoSync_StatsTeamLowerLabel".GetLocalized();
		foreach (HutaoAbyssTeamFloor floor in floors)
		{
			List<(string, string, int)> list = new List<(string, string, int)>();
			if (floor.Up != null)
			{
				list.AddRange(floor.Up.Select((HutaoTeamRateEntry t) => (upperLabel: upperLabel, Item: t.Item, Rate: t.Rate)));
			}
			if (floor.Down != null)
			{
				list.AddRange(floor.Down.Select((HutaoTeamRateEntry t) => (lowerLabel: lowerLabel, Item: t.Item, Rate: t.Rate)));
			}
			list.Sort(((string SideLabel, string ItemIds, int Rate) a, (string SideLabel, string ItemIds, int Rate) b) => b.Rate.CompareTo(a.Rate));
			List<HutaoRankDisplayItem> list2 = new List<HutaoRankDisplayItem>(list.Count);
			for (int num = 0; num < list.Count; num++)
			{
				(string, string, int) tuple = list[num];
				int result;
				List<string> list3 = (from rawId in (tuple.Item2 ?? string.Empty).Split(new char[2] { ',', '-' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
					select (!int.TryParse(rawId, NumberStyles.Integer, CultureInfo.InvariantCulture, out result)) ? rawId : ResolveAvatarName(result, byId)).ToList();
				list2.Add(new HutaoRankDisplayItem
				{
					RankNumberText = (num + 1).ToString(CultureInfo.InvariantCulture),
					PrimaryText = ((list3.Count > 0) ? string.Join(" / ", list3) : tuple.Item2),
					SecondaryText = tuple.Item1 + " · " + string.Format("HutaoSync_StatsFloorFormat".GetLocalized(), floor.Floor),
					MetricText = string.Format("HutaoSync_StatsTeamCountFormat".GetLocalized(), tuple.Item3)
				});
			}
			dictionary[floor.Floor] = list2;
		}
		return dictionary;
	}

	private static List<HutaoRankDisplayItem> BuildRoleCombatRows(HutaoRoleCombatStatistics? stats, Dictionary<int, (string Name, string ItemType, string RankType)> byId)
	{
		if (stats?.BackupAvatarRates == null)
		{
			return new List<HutaoRankDisplayItem>();
		}
		List<HutaoItemRateIntDouble> list = (from r in stats.BackupAvatarRates
			where r.Item > 0
			orderby r.Rate descending
			select r).ToList();
		List<HutaoRankDisplayItem> list2 = new List<HutaoRankDisplayItem>(list.Count);
		for (int num = 0; num < list.Count; num++)
		{
			HutaoItemRateIntDouble hutaoItemRateIntDouble = list[num];
			list2.Add(new HutaoRankDisplayItem
			{
				RankNumberText = (num + 1).ToString(CultureInfo.InvariantCulture),
				PrimaryText = ResolveAvatarName(hutaoItemRateIntDouble.Item, byId),
				SecondaryText = string.Format("HutaoSync_StatsRoleCombatRecordCountFormat".GetLocalized(), stats.RecordTotal),
				MetricText = $"{hutaoItemRateIntDouble.Rate * 100.0:0.0}%"
			});
		}
		return list2;
	}

	private async Task<HutaoOperationResult<T>> SendAuthenticatedAsync<T>(HttpMethod method, string path, object? payload, CancellationToken cancellationToken = default(CancellationToken))
	{
		if (!(await EnsureAuthenticatedAsync()))
		{
			return new HutaoOperationResult<T>
			{
				Ok = false,
				Message = "HutaoSync_ErrAuthExpired".GetLocalized(),
				AuthInvalidated = true
			};
		}
		(int, string, string, T, HttpStatusCode) tuple = await SendRawRequestWithRetryAsync<T>(method, path, payload, cancellationToken);
		if (tuple.Item1 == 0)
		{
			return new HutaoOperationResult<T>
			{
				Ok = true,
				Message = (tuple.Item2 ?? string.Empty),
				Data = tuple.Item4
			};
		}
		bool flag = tuple.Item1 == 514002 || tuple.Item5 == HttpStatusCode.Unauthorized;
		if (flag)
		{
			ClearSession();
		}
		return new HutaoOperationResult<T>
		{
			Ok = false,
			Message = FormatFriendlyError(tuple.Item1, tuple.Item2, tuple.Item3, tuple.Item5),
			AuthInvalidated = flag
		};
	}

	private async Task<(int RetCode, string? Message, string? L10nKey, T? Data, HttpStatusCode HttpStatus)> SendRawRequestWithRetryAsync<T>(HttpMethod method, string path, object? payload, CancellationToken cancellationToken)
	{
		(int RetCode, string? Message, string? L10nKey, T? Data, HttpStatusCode HttpStatus) raw = await SendRawRequestAsync<T>(method, path, payload, requiresAuth: true, cancellationToken);
		if (raw.RetCode == 514002 || raw.HttpStatus == HttpStatusCode.Unauthorized)
		{
			_accessTokenExpiresAtUnix = 0L;
			if (await EnsureAuthenticatedAsync())
			{
				raw = await SendRawRequestAsync<T>(method, path, payload, requiresAuth: true, cancellationToken);
			}
		}
		return raw;
	}

	private async Task<(int RetCode, string? Message, string? L10nKey, T? Data, HttpStatusCode HttpStatus)> SendRawRequestAsync<T>(HttpMethod method, string path, object? payload, bool requiresAuth, CancellationToken cancellationToken = default(CancellationToken))
	{
		_ = 1;
		try
		{
			using HttpRequestMessage req = new HttpRequestMessage(method, path.TrimStart('/'));
			if (requiresAuth && !string.IsNullOrEmpty(_accessToken))
			{
				req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _accessToken);
			}
			if (payload != null)
			{
				string content = JsonSerializer.Serialize(payload, WriteJsonOptions);
				req.Content = new StringContent(content, Encoding.UTF8, "application/json");
			}
			using HttpResponseMessage resp = await _hutaoHttpClient.SendAsync(req, cancellationToken);
			string text = await resp.Content.ReadAsStringAsync(cancellationToken);
			if (string.IsNullOrWhiteSpace(text))
			{
				if (!resp.IsSuccessStatusCode)
				{
					return (RetCode: 0 - resp.StatusCode, Message: null, L10nKey: null, Data: default(T), HttpStatus: resp.StatusCode);
				}
				return (RetCode: -1, Message: null, L10nKey: null, Data: default(T), HttpStatus: resp.StatusCode);
			}
			try
			{
				using JsonDocument jsonDocument = JsonDocument.Parse(text);
				if (jsonDocument.RootElement.ValueKind == JsonValueKind.Object && TryGetPropertyIgnoreCase(jsonDocument.RootElement, "retcode", out var value) && TryReadInt(value, out var result))
				{
					JsonElement value2;
					string item = ((!TryGetPropertyIgnoreCase(jsonDocument.RootElement, "message", out value2)) ? null : ((value2.ValueKind == JsonValueKind.String) ? value2.GetString() : ((value2.ValueKind == JsonValueKind.Null) ? null : value2.GetRawText())));
					JsonElement value3;
					string item2 = ((TryGetPropertyIgnoreCase(jsonDocument.RootElement, "l10nKey", out value3) && value3.ValueKind == JsonValueKind.String) ? value3.GetString() : null);
					if (result != 0)
					{
						return (RetCode: result, Message: item, L10nKey: item2, Data: default(T), HttpStatus: resp.StatusCode);
					}
					T item3 = default(T);
					JsonElement value4;
					bool flag = TryGetPropertyIgnoreCase(jsonDocument.RootElement, "data", out value4);
					if (flag)
					{
						JsonValueKind valueKind = value4.ValueKind;
						bool flag2 = ((valueKind == JsonValueKind.Undefined || valueKind == JsonValueKind.Null) ? true : false);
						flag = !flag2;
					}
					if (flag)
					{
						try
						{
							item3 = value4.Deserialize<T>(JsonOptions);
						}
						catch (JsonException ex)
						{
							return (RetCode: -1, Message: TruncateString(ex.Message, 120), L10nKey: item2, Data: default(T), HttpStatus: resp.StatusCode);
						}
					}
					return (RetCode: 0, Message: item, L10nKey: item2, Data: item3, HttpStatus: resp.StatusCode);
				}
				if (!resp.IsSuccessStatusCode)
				{
					string item4 = ExtractProblemDetail(jsonDocument.RootElement);
					return (RetCode: 0 - resp.StatusCode, Message: item4, L10nKey: null, Data: default(T), HttpStatus: resp.StatusCode);
				}
				T item5 = JsonSerializer.Deserialize<T>(text, JsonOptions);
				return (RetCode: 0, Message: null, L10nKey: null, Data: item5, HttpStatus: resp.StatusCode);
			}
			catch (JsonException)
			{
				if (!resp.IsSuccessStatusCode)
				{
					return (RetCode: 0 - resp.StatusCode, Message: TruncateString(text, 120), L10nKey: null, Data: default(T), HttpStatus: resp.StatusCode);
				}
			}
			return (RetCode: -1, Message: null, L10nKey: null, Data: default(T), HttpStatus: resp.StatusCode);
		}
		catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
		{
			return (RetCode: -3, Message: "HutaoSync_ErrTimeout".GetLocalized(), L10nKey: null, Data: default(T), HttpStatus: (HttpStatusCode)0);
		}
		catch (OperationCanceledException)
		{
			throw;
		}
		catch (HttpRequestException)
		{
			return (RetCode: -2, Message: "HutaoSync_ErrNetwork".GetLocalized(), L10nKey: null, Data: default(T), HttpStatus: (HttpStatusCode)0);
		}
		catch
		{
			return (RetCode: -1, Message: null, L10nKey: null, Data: default(T), HttpStatus: (HttpStatusCode)0);
		}
	}

	private void ApplyTokenSet(string email, HutaoTokenSet tokenSet)
	{
		_email = (string.IsNullOrWhiteSpace(email) ? _email : email.Trim());
		_accessToken = tokenSet.AccessToken;
		_refreshToken = (string.IsNullOrWhiteSpace(tokenSet.RefreshToken) ? _refreshToken : tokenSet.RefreshToken);
		_accessTokenExpiresAtUnix = DateTimeOffset.UtcNow.ToUnixTimeSeconds() + Math.Max(60, tokenSet.ExpiresIn);
		SaveSessionToDisk();
		this.SessionChanged?.Invoke(this, EventArgs.Empty);
	}

	private void ClearSession()
	{
		_email = string.Empty;
		_accessToken = string.Empty;
		_accessTokenExpiresAtUnix = 0L;
		_refreshToken = string.Empty;
		_currentUserInfo = null;
		try
		{
			if (File.Exists(_sessionFilePath))
			{
				File.Delete(_sessionFilePath);
			}
		}
		catch
		{
		}
		this.SessionChanged?.Invoke(this, EventArgs.Empty);
	}

	private void SaveSessionToDisk()
	{
		try
		{
			Directory.CreateDirectory(Path.GetDirectoryName(_sessionFilePath));
			HutaoPersistedSession value = new HutaoPersistedSession
			{
				Email = _email,
				AccessToken = _accessToken,
				AccessTokenExpiresAtUnix = _accessTokenExpiresAtUnix,
				RefreshToken = _refreshToken
			};
			byte[] bytes = ProtectedData.Protect(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(value)), DpapiEntropy, DataProtectionScope.CurrentUser);
			File.WriteAllBytes(_sessionFilePath, bytes);
		}
		catch
		{
		}
	}

	private void LoadSessionFromDisk()
	{
		try
		{
			if (File.Exists(_sessionFilePath))
			{
				byte[] bytes = ProtectedData.Unprotect(File.ReadAllBytes(_sessionFilePath), DpapiEntropy, DataProtectionScope.CurrentUser);
				HutaoPersistedSession hutaoPersistedSession = JsonSerializer.Deserialize<HutaoPersistedSession>(Encoding.UTF8.GetString(bytes), JsonOptions);
				if (hutaoPersistedSession != null && !string.IsNullOrWhiteSpace(hutaoPersistedSession.RefreshToken))
				{
					_email = hutaoPersistedSession.Email ?? string.Empty;
					_accessToken = hutaoPersistedSession.AccessToken ?? string.Empty;
					_accessTokenExpiresAtUnix = hutaoPersistedSession.AccessTokenExpiresAtUnix;
					_refreshToken = hutaoPersistedSession.RefreshToken ?? string.Empty;
				}
			}
		}
		catch
		{
			ClearSession();
		}
	}

	private string LoadOrCreateDeviceId()
	{
		try
		{
			Directory.CreateDirectory(Path.GetDirectoryName(_deviceIdFilePath));
			if (File.Exists(_deviceIdFilePath))
			{
				string text = File.ReadAllText(_deviceIdFilePath).Trim();
				if (!string.IsNullOrWhiteSpace(text) && text.Length <= 64)
				{
					return text;
				}
			}
			string text2 = Guid.NewGuid().ToString("D");
			File.WriteAllText(_deviceIdFilePath, text2);
			return text2;
		}
		catch
		{
			return Guid.NewGuid().ToString("D");
		}
	}

	private static string EncryptRsa(string plainText)
	{
		using RSA rSA = RSA.Create();
		rSA.ImportFromPem("-----BEGIN PUBLIC KEY-----\nMIIBIjANBgkqhkiG9w0BAQEFAAOCAQ8AMIIBCgKCAQEA5W2SEyZSlP2zBI1Sn8Gd\nTwbZoXlUGNKyoVrY8SVYu9GMefdGZCrUQNkCG/Np8pWPmSSEFGd5oeug/oIMtCZQ\nNOn0drlR+pul/XZ1KQhKmj/arWjN1XNok2qXF7uxhqD0JyNT/Fxy6QvzqIpBsM9S\n7ajm8/BOGlPG1SInDPaqTdTRTT30AuN+IhWEEFwT3Ctv1SmDupHs2Oan5qM7Y3uw\nb6K1rbnk5YokiV2FzHajGUymmSKXqtG1USZzwPqImpYb4Z0M/StPFWdsKqexBqMM\nmkXckI5O98GdlszEmQ0Ejv5Fx9fR2rXRwM76S4iZTfabYpiMbb4bM42mHMauupj6\n9QIDAQAB\n-----END PUBLIC KEY-----".AsSpan());
		byte[] bytes = Encoding.UTF8.GetBytes(plainText);
		return Convert.ToBase64String(rSA.Encrypt(bytes, RSAEncryptionPadding.OaepSHA1));
	}

	private static string TruncateString(string? value, int maxLen)
	{
		if (string.IsNullOrEmpty(value))
		{
			return string.Empty;
		}
		string text = value.Trim();
		if (text.Length > maxLen)
		{
			return text.Substring(0, maxLen);
		}
		return text;
	}

	private static string FormatFriendlyError(int retCode, string? message, string? l10nKey, HttpStatusCode httpStatus)
	{
		switch (retCode)
		{
		case -2:
			return "HutaoSync_ErrNetwork".GetLocalized();
		case -3:
			return "HutaoSync_ErrTimeout".GetLocalized();
		default:
			switch (httpStatus)
			{
			case HttpStatusCode.Unauthorized:
				break;
			case HttpStatusCode.TooManyRequests:
				return "HutaoSync_ErrRateLimited".GetLocalized();
			default:
			{
				string text = message + " " + l10nKey;
				if (text.Contains("频繁", StringComparison.OrdinalIgnoreCase) || text.Contains("TooMany", StringComparison.OrdinalIgnoreCase) || text.Contains("Rate", StringComparison.OrdinalIgnoreCase) || (text.Contains("60", StringComparison.OrdinalIgnoreCase) && text.Contains("秒", StringComparison.OrdinalIgnoreCase)))
				{
					return "HutaoSync_ErrRateLimited".GetLocalized();
				}
				if ((text.Contains("Uid", StringComparison.OrdinalIgnoreCase) || text.Contains("上限", StringComparison.OrdinalIgnoreCase) || text.Contains("5", StringComparison.OrdinalIgnoreCase)) && (text.Contains("Exceed", StringComparison.OrdinalIgnoreCase) || text.Contains("Limit", StringComparison.OrdinalIgnoreCase) || text.Contains("最多", StringComparison.OrdinalIgnoreCase) || text.Contains("超出", StringComparison.OrdinalIgnoreCase)))
				{
					return "HutaoSync_ErrUidLimit".GetLocalized();
				}
				if ((text.Contains("Gacha", StringComparison.OrdinalIgnoreCase) || text.Contains("祈愿", StringComparison.OrdinalIgnoreCase)) && (text.Contains("过期", StringComparison.OrdinalIgnoreCase) || text.Contains("未开通", StringComparison.OrdinalIgnoreCase) || text.Contains("Expire", StringComparison.OrdinalIgnoreCase) || text.Contains("Entitlement", StringComparison.OrdinalIgnoreCase) || text.Contains("Subscription", StringComparison.OrdinalIgnoreCase) || text.Contains("NotActivated", StringComparison.OrdinalIgnoreCase)))
				{
					return "HutaoSync_ErrNoGachaService".GetLocalized();
				}
				if (text.Contains("验证码", StringComparison.OrdinalIgnoreCase) || text.Contains("VerifyCode", StringComparison.OrdinalIgnoreCase))
				{
					return "HutaoSync_ErrInvalidVerifyCode".GetLocalized();
				}
				if (text.Contains("已存在", StringComparison.OrdinalIgnoreCase) || text.Contains("已注册", StringComparison.OrdinalIgnoreCase) || text.Contains("Duplicate", StringComparison.OrdinalIgnoreCase) || text.Contains("Already", StringComparison.OrdinalIgnoreCase))
				{
					return "HutaoSync_ErrAccountExists".GetLocalized();
				}
				if (text.Contains("密码", StringComparison.OrdinalIgnoreCase) || text.Contains("Password", StringComparison.OrdinalIgnoreCase) || text.Contains("UserName", StringComparison.OrdinalIgnoreCase) || text.Contains("邮箱", StringComparison.OrdinalIgnoreCase) || text.Contains("不存在", StringComparison.OrdinalIgnoreCase))
				{
					return "HutaoSync_ErrInvalidCredentials".GetLocalized();
				}
				if (text.Contains("兑换", StringComparison.OrdinalIgnoreCase) || text.Contains("Redeem", StringComparison.OrdinalIgnoreCase) || text.Contains("已使用", StringComparison.OrdinalIgnoreCase))
				{
					return "HutaoSync_ErrRedeemInvalid".GetLocalized();
				}
				if (IsNotCurrentPeriodError(message, l10nKey))
				{
					return "HutaoSync_ErrNotCurrentPeriod".GetLocalized();
				}
				if (!string.IsNullOrWhiteSpace(message))
				{
					return TruncateString(message, 120);
				}
				if (!string.IsNullOrWhiteSpace(l10nKey))
				{
					return TruncateString(l10nKey, 80);
				}
				if (httpStatus >= HttpStatusCode.BadRequest)
				{
					return string.Format("HutaoSync_ErrServerStatusFormat".GetLocalized(), (int)httpStatus);
				}
				return "HutaoSync_ErrGeneric".GetLocalized();
			}
			}
			break;
		case 514002:
			break;
		}
		return "HutaoSync_ErrAuthExpired".GetLocalized();
	}

	private static bool TryGetPropertyIgnoreCase(JsonElement obj, string name, out JsonElement value)
	{
		if (obj.TryGetProperty(name, out value))
		{
			return true;
		}
		foreach (JsonProperty item in obj.EnumerateObject())
		{
			if (string.Equals(item.Name, name, StringComparison.OrdinalIgnoreCase))
			{
				value = item.Value;
				return true;
			}
		}
		value = default(JsonElement);
		return false;
	}

	private static bool TryReadInt(JsonElement el, out int result)
	{
		if (el.ValueKind == JsonValueKind.Number && el.TryGetInt32(out result))
		{
			return true;
		}
		if (el.ValueKind == JsonValueKind.String && int.TryParse(el.GetString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out result))
		{
			return true;
		}
		result = 0;
		return false;
	}

	private static string? ExtractProblemDetail(JsonElement root)
	{
		if (root.ValueKind != JsonValueKind.Object)
		{
			return null;
		}
		string[] problemDetailKeys = ProblemDetailKeys;
		foreach (string name in problemDetailKeys)
		{
			if (TryGetPropertyIgnoreCase(root, name, out var value) && value.ValueKind == JsonValueKind.String)
			{
				string text = value.GetString();
				if (!string.IsNullOrWhiteSpace(text))
				{
					return text;
				}
			}
		}
		if (TryGetPropertyIgnoreCase(root, "errors", out var value2) && value2.ValueKind == JsonValueKind.Object)
		{
			foreach (JsonProperty item in value2.EnumerateObject())
			{
				if (item.Value.ValueKind == JsonValueKind.Array)
				{
					foreach (JsonElement item2 in item.Value.EnumerateArray())
					{
						if (item2.ValueKind == JsonValueKind.String && !string.IsNullOrWhiteSpace(item2.GetString()))
						{
							return item.Name + ": " + item2.GetString();
						}
					}
				}
				else if (item.Value.ValueKind == JsonValueKind.String && !string.IsNullOrWhiteSpace(item.Value.GetString()))
				{
					return item.Name + ": " + item.Value.GetString();
				}
			}
		}
		return null;
	}

	private static HutaoOperationResult<T> Fail<T>(string message)
	{
		return new HutaoOperationResult<T>
		{
			Ok = false,
			Message = message
		};
	}
}
