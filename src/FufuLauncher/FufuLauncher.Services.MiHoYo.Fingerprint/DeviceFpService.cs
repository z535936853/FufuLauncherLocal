using System;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using FufuLauncher.Helpers;
using FufuLauncher.Models.MiHoYo.Fingerprint;
using FufuLauncher.Models.MiHoYo.Identity;
using FufuLauncher.Services.Device;
using FufuLauncher.Services.MiHoYo.Networking;

namespace FufuLauncher.Services.MiHoYo.Fingerprint;

public sealed class DeviceFpService
{
	public enum FingerprintSyncOutcome
	{
		NotNeeded,
		Registered,
		Updated,
		Failed
	}

	public readonly record struct FingerprintSyncResult
	{
		public FingerprintSyncOutcome Outcome { get; init; }

		public string? Error { get; init; }

		public bool HadFingerprint { get; init; }

		public FingerprintSyncResult(FingerprintSyncOutcome Outcome, string? Error)
		{
			HadFingerprint = false;
			this.Outcome = Outcome;
			this.Error = Error;
		}

		[CompilerGenerated]
		public void Deconstruct(out FingerprintSyncOutcome Outcome, out string? Error)
		{
			Outcome = this.Outcome;
			Error = this.Error;
		}
	}

	private const string GetFpUrl = "https://public-data-api.mihoyo.com/device-fp/api/getFp";

	public const string AppName = "bbs_cn";

	public const string Platform = "2";

	private static readonly HttpClient _httpClient = new HttpClient
	{
		Timeout = TimeSpan.FromSeconds(5.0)
	};

	private static readonly JsonSerializerOptions _jsonOptions = new JsonSerializerOptions
	{
		PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
		Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
	};

	private readonly MiHoYoDeviceStore _store;

	private readonly MobileDeviceService _device;

	private readonly SemaphoreSlim _gate = new SemaphoreSlim(1, 1);

	private readonly object _startupSyncLock = new object();

	private Task<FingerprintSyncResult>? _startupSync;

	public DeviceFpService(MiHoYoDeviceStore store, MobileDeviceService device)
	{
		_store = store;
		_device = device;
	}

	public Task<MiHoYoDeviceIdentity> GetIdentityAsync(CancellationToken token = default(CancellationToken))
	{
		return _store.GetOrCreateAsync(ResolveInitialDeviceId(), token);
	}

	public async Task<string> GetBbsDeviceIdAsync(CancellationToken token = default(CancellationToken))
	{
		return (await GetIdentityAsync(token).ConfigureAwait(continueOnCapturedContext: false)).BbsDeviceId;
	}

	public async Task<string?> GetFingerprintAsync(CancellationToken token = default(CancellationToken))
	{
		MiHoYoDeviceIdentity miHoYoDeviceIdentity = await GetIdentityAsync(token).ConfigureAwait(continueOnCapturedContext: false);
		return string.IsNullOrEmpty(miHoYoDeviceIdentity.DeviceFp) ? null : miHoYoDeviceIdentity.DeviceFp;
	}

	public async Task<MiHoYoDeviceIdentity> GetOrRegisterAsync(CancellationToken token = default(CancellationToken))
	{
		return await GetIdentityAsync(token).ConfigureAwait(continueOnCapturedContext: false);
	}

	public async Task<FingerprintSyncResult> SyncOnStartupAsync(CancellationToken token = default(CancellationToken))
	{
		MiHoYoDeviceIdentity miHoYoDeviceIdentity = await GetIdentityAsync(token).ConfigureAwait(continueOnCapturedContext: false);
		if (HasFreshFingerprint(miHoYoDeviceIdentity))
		{
			return new FingerprintSyncResult(FingerprintSyncOutcome.NotNeeded, null);
		}
		bool hadFingerprint = !string.IsNullOrEmpty(miHoYoDeviceIdentity.DeviceFp);
		FingerprintSyncResult fingerprintSyncResult = await SyncOnStartupCoreAsync(token).ConfigureAwait(continueOnCapturedContext: false);
		return (fingerprintSyncResult.Outcome == FingerprintSyncOutcome.Failed) ? fingerprintSyncResult with
		{
			HadFingerprint = hadFingerprint
		} : fingerprintSyncResult;
	}

	public Task<FingerprintSyncResult> BeginStartupSync()
	{
		Task<FingerprintSyncResult> task = Volatile.Read(in _startupSync);
		if (task != null && !IsRetryable(task))
		{
			return task;
		}
		lock (_startupSyncLock)
		{
			Task<FingerprintSyncResult> startupSync = _startupSync;
			if (startupSync != null && !IsRetryable(startupSync))
			{
				return startupSync;
			}
			_startupSync = Task.Run(() => SyncOnStartupAsync(CancellationToken.None));
			return _startupSync;
		}
	}

	public Task<FingerprintSyncResult> WaitStartupSyncAsync()
	{
		return BeginStartupSync();
	}

	private static bool IsRetryable(Task<FingerprintSyncResult> task)
	{
		if (!task.IsCompleted)
		{
			return false;
		}
		if (task.IsFaulted || task.IsCanceled)
		{
			return true;
		}
		return task.Result.Outcome == FingerprintSyncOutcome.Failed;
	}

	private async Task<FingerprintSyncResult> SyncOnStartupCoreAsync(CancellationToken token)
	{
		await _gate.WaitAsync(token).ConfigureAwait(continueOnCapturedContext: false);
		try
		{
			MiHoYoDeviceIdentity identity = await GetIdentityAsync(token).ConfigureAwait(continueOnCapturedContext: false);
			if (HasFreshFingerprint(identity))
			{
				return new FingerprintSyncResult(FingerprintSyncOutcome.NotNeeded, null);
			}
			bool isUpdate = !string.IsNullOrEmpty(identity.DeviceFp);
			string text = await RegisterAsync(identity, token).ConfigureAwait(continueOnCapturedContext: false);
			if (string.IsNullOrEmpty(text))
			{
				return new FingerprintSyncResult(FingerprintSyncOutcome.Failed, "DeviceFp_RequestFailed".GetLocalized());
			}
			if ((object)(await _store.WithFingerprintAsync(identity.DeviceId, text, token).ConfigureAwait(continueOnCapturedContext: false)) == null)
			{
				return new FingerprintSyncResult(FingerprintSyncOutcome.Failed, "DeviceFp_RequestFailed".GetLocalized());
			}
			return new FingerprintSyncResult((!isUpdate) ? FingerprintSyncOutcome.Registered : FingerprintSyncOutcome.Updated, null);
		}
		finally
		{
			_gate.Release();
		}
	}

	private static bool HasFreshFingerprint(MiHoYoDeviceIdentity identity)
	{
		if (!string.IsNullOrEmpty(identity.DeviceFp))
		{
			return identity.FingerprintUpdatedAt?.LocalDateTime.Date == DateTime.Today;
		}
		return false;
	}

	public async Task<MiHoYoDeviceIdentity> ResetAndRegisterAsync(CancellationToken token = default(CancellationToken))
	{
		await _store.ResetAsync(ResolveInitialDeviceId(), token).ConfigureAwait(continueOnCapturedContext: false);
		FingerprintSyncResult fingerprintSyncResult = await SyncOnStartupCoreAsync(token).ConfigureAwait(continueOnCapturedContext: false);
		if (fingerprintSyncResult.Outcome == FingerprintSyncOutcome.Failed)
		{
			throw new InvalidOperationException(fingerprintSyncResult.Error ?? "DeviceFp_RequestFailed".GetLocalized());
		}
		return await GetIdentityAsync(token).ConfigureAwait(continueOnCapturedContext: false);
	}

	public Task SaveIdentityAsync(MiHoYoDeviceIdentity identity, CancellationToken token = default(CancellationToken))
	{
		return _store.SaveAsync(identity, token);
	}

	public string BuildExtFieldsJson()
	{
		return FpExtFieldsBuilder.BuildJson(_device.CaptureSnapshot());
	}

	private async Task<string?> RegisterAsync(MiHoYoDeviceIdentity identity, CancellationToken token)
	{
		_ = 1;
		try
		{
			string content = JsonSerializer.Serialize(CreateRequest(identity), _jsonOptions);
			using HttpRequestMessage req = new HttpRequestMessage(HttpMethod.Post, "https://public-data-api.mihoyo.com/device-fp/api/getFp");
			req.Content = new StringContent(content, Encoding.UTF8, "application/json");
			MiHoYoHeaderFactory.ApplyDeviceFpHeaders(req);
			using HttpResponseMessage resp = await _httpClient.SendAsync(req, token).ConfigureAwait(continueOnCapturedContext: false);
			return ParseFingerprint(await resp.Content.ReadAsStringAsync(token).ConfigureAwait(continueOnCapturedContext: false));
		}
		catch (OperationCanceledException) when (token.IsCancellationRequested)
		{
			throw;
		}
		catch (Exception)
		{
			return null;
		}
	}

	private DeviceFpRequest CreateRequest(MiHoYoDeviceIdentity identity)
	{
		return new DeviceFpRequest
		{
			DeviceId = identity.DeviceId,
			SeedId = identity.SeedId,
			SeedTime = identity.SeedTime,
			Platform = "2",
			DeviceFp = (string.IsNullOrEmpty(identity.DeviceFp) ? CreatePlaceholderFingerprint() : identity.DeviceFp),
			AppName = "bbs_cn",
			ExtFields = FpExtFieldsBuilder.BuildJson(_device.CaptureSnapshot()),
			BbsDeviceId = identity.BbsDeviceId
		};
	}

	private static string? ParseFingerprint(string json)
	{
		try
		{
			using JsonDocument jsonDocument = JsonDocument.Parse(json);
			JsonElement rootElement = jsonDocument.RootElement;
			if (rootElement.TryGetProperty("retcode", out var value) && value.GetInt32() != 0)
			{
				return null;
			}
			if (rootElement.TryGetProperty("data", out var value2) && value2.TryGetProperty("device_fp", out var value3))
			{
				string text = value3.GetString();
				return string.IsNullOrEmpty(text) ? null : text;
			}
			return null;
		}
		catch (JsonException)
		{
			return null;
		}
	}

	private string ResolveInitialDeviceId()
	{
		return _device.Device.AndroidId;
	}

	private static string CreatePlaceholderFingerprint()
	{
		Span<char> span = stackalloc char[10];
		span[0] = (char)(49 + Random.Shared.Next(9));
		for (int i = 1; i < span.Length; i++)
		{
			span[i] = (char)(48 + Random.Shared.Next(10));
		}
		return new string(span);
	}

	private static string Truncate(string s, int max)
	{
		if (s.Length > max)
		{
			return s.Substring(0, max);
		}
		return s;
	}
}
