using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using FufuLauncher.Contracts.Services;
using FufuLauncher.Helpers;
using FufuLauncher.Models;
using MihoyoBBS;

namespace FufuLauncher.Services;

public class HoyoverseCheckinService : IHoyoverseCheckinService
{
	private readonly ILocalSettingsService _localSettingsService;

	private readonly IHoyolabRoleResolverService _hoyolabRoleResolverService;

	public HoyoverseCheckinService(ILocalSettingsService localSettingsService, IHoyolabRoleResolverService hoyolabRoleResolverService)
	{
		_localSettingsService = localSettingsService;
		_hoyolabRoleResolverService = hoyolabRoleResolverService;
	}

	private static Config BuildConfigFromCookies(Dictionary<string, string> cookies, string serverType)
	{
		string cookie = string.Join("; ", cookies.Select<KeyValuePair<string, string>, string>((KeyValuePair<string, string> kv) => kv.Key + "=" + kv.Value));
		Config config = new Config
		{
			Account = new AccountConfig
			{
				Cookie = cookie
			}
		};
		if (serverType == "os")
		{
			cookies.TryGetValue("ltuid_v2", out string value);
			config.Account.Stuid = value;
		}
		else
		{
			cookies.TryGetValue("stuid", out string value2);
			cookies.TryGetValue("ltuid", out string value3);
			config.Account.Stuid = value2 ?? value3;
		}
		cookies.TryGetValue("stoken", out string value4);
		config.Account.Stoken = value4;
		cookies.TryGetValue("mid", out string value5);
		config.Account.Mid = value5;
		return config;
	}

	public async Task<List<string>> GetBoundUidsAsync(Dictionary<string, string> cookies, string serverType)
	{
		if (serverType == "os")
		{
			string cookie = string.Join("; ", cookies.Select<KeyValuePair<string, string>, string>((KeyValuePair<string, string> kv) => kv.Key + "=" + kv.Value));
			return (await _hoyolabRoleResolverService.ResolveRolesAsync(cookie)).Roles.Select((GameRoleInfo a) => a.game_uid).ToList();
		}
		Config config = BuildConfigFromCookies(cookies, serverType);
		if (!config.Games.Cn.Enable)
		{
			return new List<string>();
		}
		Genshin genshin = new Genshin();
		await genshin.InitializeAsync(config).ConfigureAwait(continueOnCapturedContext: false);
		return genshin.AccountList.Select((AccountItem a) => a.GameUid).ToList();
	}

	private async Task<HashSet<string>> GetDisabledUidsAsync()
	{
		object obj = await _localSettingsService.ReadSettingAsync("CheckinDisabledUids");
		if (obj != null)
		{
			try
			{
				List<string> list = JsonSerializer.Deserialize<List<string>>(obj.ToString() ?? "[]");
				if (list != null)
				{
					return new HashSet<string>(list);
				}
			}
			catch
			{
			}
		}
		return new HashSet<string>();
	}

	public async Task<(string status, string summary)> GetCheckinStatusAsync(string targetUid, Dictionary<string, string> cookies, string serverType)
	{
		if (serverType == "os")
		{
			string cookieStr = string.Join("; ", cookies.Select<KeyValuePair<string, string>, string>((KeyValuePair<string, string> kv) => kv.Key + "=" + kv.Value));
			HoyolabRoleResolveResult hoyolabRoleResolveResult = await _hoyolabRoleResolverService.ResolveRolesAsync(cookieStr);
			if (!hoyolabRoleResolveResult.HasRoles)
			{
				return (status: "Checkin_NotDetected".GetLocalized(), summary: hoyolabRoleResolveResult.Message);
			}
			GameRoleInfo role = SelectRole(hoyolabRoleResolveResult.Roles, targetUid);
			if (role == null)
			{
				return (status: "Checkin_NotDetected".GetLocalized(), summary: "Checkin_NoBoundAccount".GetLocalized());
			}
			HoyolabCheckinService os = new HoyolabCheckinService();
			await os.InitializeAsync(cookieStr, hoyolabRoleResolveResult.Roles.Select(ToOsAccountItem).ToList());
			OsIsSignData osIsSignData = await os.IsSignAsync(role.region, role.game_uid);
			if (osIsSignData == null || !osIsSignData.IsSign.HasValue)
			{
				return (status: "Checkin_GetStatusFailed".GetLocalized(), summary: HoyolabCheckinService.LastApiError);
			}
			return (status: (osIsSignData.IsSign == true) ? "Checkin_SignedToday".GetLocalized() : "Checkin_UnsignedToday".GetLocalized(), summary: "HoYoLAB: " + role.nickname);
		}
		Config config = BuildConfigFromCookies(cookies, serverType);
		if (!config.Games.Cn.Enable || !config.Games.Cn.Genshin.Checkin)
		{
			return (status: "Checkin_NotEnabled".GetLocalized(), summary: "Checkin_EnableInConfig".GetLocalized());
		}
		Genshin genshin = new Genshin();
		await genshin.InitializeAsync(config);
		if (genshin.AccountList.Count == 0)
		{
			return (status: "Checkin_NotDetectedAccount".GetLocalized(), summary: GameCheckin.LastApiError);
		}
		AccountItem cnAccount = SelectCnAccount(genshin.AccountList, targetUid);
		if (cnAccount == null)
		{
			return (status: "Checkin_NotDetectedAccount".GetLocalized(), summary: "Checkin_NoBoundAccount".GetLocalized());
		}
		IsSignData isSignData = await genshin.IsSignAsync(cnAccount.Region, cnAccount.GameUid);
		if (isSignData == null || !isSignData.IsSign.HasValue)
		{
			return (status: "Checkin_GetStatusFailed".GetLocalized(), summary: GameCheckin.LastApiError);
		}
		return (status: (isSignData.IsSign == true) ? "Checkin_SignedToday".GetLocalized() : "Checkin_UnsignedToday".GetLocalized(), summary: string.Format("Checkin_AccountLabel".GetLocalized(), cnAccount.Nickname));
	}

	public async Task<(bool success, string message)> ExecuteCheckinAsync(string targetUid, Dictionary<string, string> cookies, string serverType)
	{
		if (serverType == "os")
		{
			string cookieStr = string.Join("; ", cookies.Select<KeyValuePair<string, string>, string>((KeyValuePair<string, string> kv) => kv.Key + "=" + kv.Value));
			HoyolabRoleResolveResult hoyolabRoleResolveResult = await _hoyolabRoleResolverService.ResolveRolesAsync(cookieStr);
			if (!hoyolabRoleResolveResult.HasRoles)
			{
				return (success: false, message: hoyolabRoleResolveResult.Message);
			}
			HoyolabCheckinService os = new HoyolabCheckinService();
			await os.InitializeAsync(cookieStr, hoyolabRoleResolveResult.Roles.Select(ToOsAccountItem).ToList());
			HoyolabSignResult hoyolabSignResult = await os.SignAccountWithResultAsync(cookieStr, new HashSet<string>(), targetUid);
			return (success: hoyolabSignResult.Success, message: hoyolabSignResult.Message);
		}
		Config config = BuildConfigFromCookies(cookies, serverType);
		if (!config.Games.Cn.Enable || !config.Games.Cn.Genshin.Checkin)
		{
			return (success: false, message: "Checkin_FeatureNotEnabled".GetLocalized());
		}
		Genshin genshin = new Genshin();
		await genshin.InitializeAsync(config);
		string text = await genshin.SignAccountAsync(config, targetUid, await GetDisabledUidsAsync());
		string localized = "Status_Failure".GetLocalized();
		string localized2 = "Status_Exception".GetLocalized();
		return (success: !text.Contains(localized) && !text.Contains(localized2), message: text);
	}

	public async Task<CheckinCalendarData?> GetCalendarDataAsync(Dictionary<string, string> cookies, string serverType)
	{
		if (serverType == "os")
		{
			string cookieStr = string.Join("; ", cookies.Select<KeyValuePair<string, string>, string>((KeyValuePair<string, string> kv) => kv.Key + "=" + kv.Value));
			HoyolabRoleResolveResult hoyolabRoleResolveResult = await _hoyolabRoleResolverService.ResolveRolesAsync(cookieStr);
			HoyolabCheckinService os = new HoyolabCheckinService();
			await os.InitializeAsync(cookieStr, hoyolabRoleResolveResult.Roles.Select(ToOsAccountItem).ToList());
			return await os.GetCheckinCalendarAsync();
		}
		Config config = BuildConfigFromCookies(cookies, serverType);
		Genshin genshin = new Genshin();
		await genshin.InitializeAsync(config);
		return await genshin.GetCheckinCalendarAsync();
	}

	public async Task<CheckinResignInfo?> GetResignInfoAsync(string targetUid, Dictionary<string, string> cookies, string serverType)
	{
		if (serverType == "os")
		{
			string cookieStr = string.Join("; ", cookies.Select<KeyValuePair<string, string>, string>((KeyValuePair<string, string> kv) => kv.Key + "=" + kv.Value));
			HoyolabRoleResolveResult hoyolabRoleResolveResult = await _hoyolabRoleResolverService.ResolveRolesAsync(cookieStr);
			if (!hoyolabRoleResolveResult.HasRoles)
			{
				return null;
			}
			GameRoleInfo role = SelectRole(hoyolabRoleResolveResult.Roles, targetUid);
			if (role == null)
			{
				return null;
			}
			HoyolabCheckinService os = new HoyolabCheckinService();
			await os.InitializeAsync(cookieStr, hoyolabRoleResolveResult.Roles.Select(ToOsAccountItem).ToList());
			return await os.GetResignInfoAsync(role.region, role.game_uid);
		}
		Config config = BuildConfigFromCookies(cookies, serverType);
		Genshin genshin = new Genshin();
		await genshin.InitializeAsync(config);
		AccountItem accountItem = SelectCnAccount(genshin.AccountList, targetUid);
		if (accountItem == null)
		{
			return null;
		}
		return await genshin.GetResignInfoAsync(accountItem.Region, accountItem.GameUid);
	}

	public async Task<(bool success, string message)> ExecuteResignAsync(string targetUid, Dictionary<string, string> cookies, string serverType)
	{
		if (serverType == "os")
		{
			string cookieStr = string.Join("; ", cookies.Select<KeyValuePair<string, string>, string>((KeyValuePair<string, string> kv) => kv.Key + "=" + kv.Value));
			HoyolabRoleResolveResult hoyolabRoleResolveResult = await _hoyolabRoleResolverService.ResolveRolesAsync(cookieStr);
			if (!hoyolabRoleResolveResult.HasRoles)
			{
				return (success: false, message: hoyolabRoleResolveResult.Message);
			}
			GameRoleInfo role = SelectRole(hoyolabRoleResolveResult.Roles, targetUid);
			if (role == null)
			{
				return (success: false, message: "Checkin_NoBoundAccount".GetLocalized());
			}
			HoyolabCheckinService os = new HoyolabCheckinService();
			await os.InitializeAsync(cookieStr, hoyolabRoleResolveResult.Roles.Select(ToOsAccountItem).ToList());
			return await os.ResignAsync(role.region, role.game_uid);
		}
		Config config = BuildConfigFromCookies(cookies, serverType);
		Genshin genshin = new Genshin();
		await genshin.InitializeAsync(config);
		AccountItem accountItem = SelectCnAccount(genshin.AccountList, targetUid);
		if (accountItem == null)
		{
			return (success: false, message: "Checkin_NoBoundAccount".GetLocalized());
		}
		var (flag, text, num) = await genshin.ResignAsync(accountItem.Region, accountItem.GameUid);
		if (flag)
		{
			return (success: true, message: text);
		}
		return (success: false, message: num switch
		{
			-5003 => "Checkin_AlreadySignedToday".GetLocalized(), 
			-5005 => "Checkin_ResignLimitExceeded".GetLocalized(), 
			-5007 => "Checkin_ResignNotSigned".GetLocalized(), 
			-5008 => "Checkin_ResignNoDate".GetLocalized(), 
			-5014 => "Checkin_ResignInsufficientCoinCn".GetLocalized(), 
			_ => string.Format("Checkin_ResignFailed".GetLocalized(), num, text), 
		});
	}

	private static AccountItem? SelectCnAccount(List<AccountItem> accounts, string targetUid)
	{
		if (accounts.Count == 0)
		{
			return null;
		}
		if (!string.IsNullOrEmpty(targetUid))
		{
			return accounts.FirstOrDefault((AccountItem a) => a.GameUid == targetUid);
		}
		return accounts[0];
	}

	private static GameRoleInfo? SelectRole(List<GameRoleInfo> roles, string targetUid)
	{
		if (string.IsNullOrWhiteSpace(targetUid))
		{
			return roles[0];
		}
		return roles.FirstOrDefault((GameRoleInfo r) => r.game_uid == targetUid);
	}

	private static OsAccountItem ToOsAccountItem(GameRoleInfo role)
	{
		return new OsAccountItem
		{
			GameUid = role.game_uid,
			Region = role.region,
			Nickname = role.nickname
		};
	}
}
