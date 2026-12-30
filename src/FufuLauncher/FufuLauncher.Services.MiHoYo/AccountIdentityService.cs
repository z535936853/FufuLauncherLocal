using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FufuLauncher.Helpers;
using FufuLauncher.Models.MiHoYo.Identity;
using FufuLauncher.Services.Device;
using FufuLauncher.Services.MiHoYo.Fingerprint;

namespace FufuLauncher.Services.MiHoYo;

public sealed class AccountIdentityService
{
	private readonly AccountManager _accountManager;

	private readonly DeviceFpService _deviceFpService;

	private readonly MobileDeviceService _deviceService;

	public AccountIdentityService(AccountManager accountManager, DeviceFpService deviceFpService, MobileDeviceService deviceService)
	{
		_accountManager = accountManager;
		_deviceFpService = deviceFpService;
		_deviceService = deviceService;
	}

	public async Task<AccountContext> BuildAsync(string accountId, CancellationToken token = default(CancellationToken))
	{
		Dictionary<string, string> cookies = await _accountManager.LoadCookiesAsync(accountId);
		if (cookies == null)
		{
			cookies = new Dictionary<string, string>();
		}
		DeviceIdentity deviceIdentity = await GetDeviceAsync(token).ConfigureAwait(continueOnCapturedContext: false);
		if (string.IsNullOrEmpty(deviceIdentity.DeviceFp))
		{
			throw new InvalidOperationException("Account_DeviceFpUnavailable".GetLocalized());
		}
		MobileDeviceDefinition device = _deviceService.Device;
		ServerType serverType = ServerTypeExtensions.ParseServerType(ExtractServerType(accountId));
		AccountIdentity identity = new AccountIdentity(AccountCookieIdentity.GetUid(cookies) ?? "", cookies.GetValueOrDefault("mid") ?? cookies.GetValueOrDefault("account_mid_v2") ?? cookies.GetValueOrDefault("ltmid_v2") ?? "");
		UserAgent userAgent = new UserAgent(string.Format("Mozilla/5.0 (Linux; Android {0}; {1} Build/{2}; wv) AppleWebKit/537.36 (KHTML, like Gecko) Version/4.0 Chrome/110.0.5481.154 Safari/537.36 miHoYoBBS/{3}", device.OsVersion, device.Model, device.BuildId, "2.112.0"), "okhttp/4.9.3");
		return new AccountContext(accountId, serverType, cookies, identity, deviceIdentity, userAgent);
	}

	internal async Task<DeviceIdentity> GetDeviceAsync(CancellationToken token = default(CancellationToken))
	{
		MiHoYoDeviceIdentity miHoYoDeviceIdentity = await _deviceFpService.GetOrRegisterAsync(token).ConfigureAwait(continueOnCapturedContext: false);
		MobileDeviceDefinition device = _deviceService.Device;
		return new DeviceIdentity(miHoYoDeviceIdentity.DeviceId, miHoYoDeviceIdentity.BbsDeviceId, miHoYoDeviceIdentity.DeviceFp, device.ResolvedDisplayName, device.OsVersion, device.Model, DateTimeOffset.UtcNow);
	}

	private static string ExtractServerType(string accountId)
	{
		int num = accountId.IndexOf('_');
		if (num <= 0)
		{
			return "cn";
		}
		return accountId.Substring(0, num);
	}
}
