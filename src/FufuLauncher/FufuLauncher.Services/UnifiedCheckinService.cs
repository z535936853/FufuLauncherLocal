using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using FufuLauncher.Contracts.Services;
using FufuLauncher.Helpers;
using FufuLauncher.Models;
using FufuLauncher.Models.MiHoYo.Identity;

namespace FufuLauncher.Services;

public class UnifiedCheckinService : IUnifiedCheckinService
{
	private readonly ILocalSettingsService _localSettingsService;

	private readonly IHoyoverseCheckinService _gameCheckinService;

	private readonly ICommunityCheckinService _communityCheckinService;

	private readonly ICloudGameCheckinService _cloudGameCheckinService;

	private readonly AccountManager _accountManager;

	private readonly IHoyolabRoleResolverService _hoyolabRoleResolverService;

	private readonly MiyousheGameCheckinService _miyousheGameCheckinService;

	private readonly SemaphoreSlim _executionGate = new SemaphoreSlim(1);

	public UnifiedCheckinService(ILocalSettingsService localSettingsService, IHoyoverseCheckinService gameCheckinService, ICommunityCheckinService communityCheckinService, ICloudGameCheckinService cloudGameCheckinService, AccountManager accountManager, IHoyolabRoleResolverService hoyolabRoleResolverService, MiyousheGameCheckinService miyousheGameCheckinService)
	{
		_localSettingsService = localSettingsService;
		_gameCheckinService = gameCheckinService;
		_communityCheckinService = communityCheckinService;
		_cloudGameCheckinService = cloudGameCheckinService;
		_accountManager = accountManager;
		_hoyolabRoleResolverService = hoyolabRoleResolverService;
		_miyousheGameCheckinService = miyousheGameCheckinService;
	}

	public async Task<UnifiedCheckinResult> ExecuteAllCheckinsAsync(IProgress<string>? progress = null)
	{
		await _executionGate.WaitAsync();
		try
		{
			return await ExecuteAllCoreAsync(progress);
		}
		finally
		{
			_executionGate.Release();
		}
	}

	private async Task<UnifiedCheckinResult> ExecuteAllCoreAsync(IProgress<string>? progress)
	{
		UnifiedCheckinResult result = new UnifiedCheckinResult();
		CheckinSettingsStore store = new CheckinSettingsStore(_localSettingsService);
		CheckinOptions defaults = await store.LoadDefaultsAsync();
		bool isBatchCheckinEnabled = await store.ReadBoolAsync("IsBatchCheckinEnabled", defaultValue: false);
		List<AccountEntry> allAccounts = _accountManager.GetAllAccounts();
		List<AccountCredentials> credentialsList = new List<AccountCredentials>();
		foreach (AccountEntry entry in allAccounts)
		{
			Dictionary<string, string> dictionary = await _accountManager.LoadCookiesAsync(entry.Id);
			if (dictionary != null && dictionary.Count != 0)
			{
				string cookieStr = string.Join("; ", dictionary.Select((KeyValuePair<string, string> kv) => kv.Key + "=" + kv.Value));
				string key = "CloudComboToken_" + entry.Stuid;
				string cloudComboToken = (await _localSettingsService.ReadSettingAsync(key))?.ToString() ?? "";
				credentialsList.Add(new AccountCredentials
				{
					Uid = entry.Stuid,
					Cookie = cookieStr,
					Stuid = entry.Stuid,
					Nickname = (entry.Nickname ?? string.Format("Checkin_DefaultUser".GetLocalized(), entry.Stuid)),
					ConfigPath = entry.Id,
					CloudComboToken = cloudComboToken
				});
			}
		}
		if (credentialsList.Count == 0)
		{
			result.SummaryMessage = "Checkin_NoBoundAccount".GetLocalized();
			result.GameResult.Executed = true;
			return result;
		}
		HashSet<string> disabledUids = await LoadDisabledUidsAsync();
		List<AccountCredentials> activeAccounts;
		if (isBatchCheckinEnabled)
		{
			IEnumerable<AccountCredentials> accounts = credentialsList.Where((AccountCredentials a) => !disabledUids.Contains(a.Uid));
			activeAccounts = CheckinSettingsStore.ApplyOrder(accounts, await store.LoadOrderAsync(), (AccountCredentials a) => a.ConfigPath);
		}
		else
		{
			string activeId = _accountManager.ActiveAccountId;
			activeAccounts = credentialsList.Where((AccountCredentials a) => a.ConfigPath == activeId).ToList();
		}
		if (activeAccounts.Count == 0)
		{
			result.SummaryMessage = (isBatchCheckinEnabled ? "Checkin_AllDisabled".GetLocalized() : "Checkin_AccountNotFound".GetLocalized());
			result.GameResult.Message = result.SummaryMessage;
			result.GameResult.Executed = true;
			return result;
		}
		for (int i = 0; i < activeAccounts.Count; i++)
		{
			AccountCredentials account = activeAccounts[i];
			CheckinOptions checkinOptions = ((!isBatchCheckinEnabled) ? defaults : ((await store.LoadAccountAsync(account.ConfigPath)) ?? defaults));
			CheckinOptions options = checkinOptions;
			UnifiedCheckinResult unifiedCheckinResult = await ExecuteAccountCheckinsAsync(account, options, disabledUids, progress);
			MergeResult(result.GameResult, unifiedCheckinResult.GameResult);
			MergeResult(result.CommunityResult, unifiedCheckinResult.CommunityResult);
			MergeResult(result.CloudGameResult, unifiedCheckinResult.CloudGameResult);
			result.AccountResults.AddRange(unifiedCheckinResult.AccountResults);
			if (!string.IsNullOrEmpty(unifiedCheckinResult.GameSignDays))
			{
				result.GameSignDays = unifiedCheckinResult.GameSignDays;
				result.GameRewardItem = unifiedCheckinResult.GameRewardItem;
			}
			if (i < activeAccounts.Count - 1 && (unifiedCheckinResult.GameResult.Executed || unifiedCheckinResult.CommunityResult.Executed || unifiedCheckinResult.CloudGameResult.Executed))
			{
				await Task.Delay(Random.Shared.Next(2000, 5000));
			}
		}
		int num = result.AccountResults.Count((AccountCheckinDetail a) => a.Items.Any<(string, bool?, string)>(((string TypeName, bool? Success, string Message) tuple) => tuple.Success == true) && a.Items.All<(string, bool?, string)>(((string TypeName, bool? Success, string Message) tuple) => tuple.Success != false));
		int num2 = result.AccountResults.Count((AccountCheckinDetail a) => a.Items.Any<(string, bool?, string)>(((string TypeName, bool? Success, string Message) tuple) => tuple.Success == false));
		bool flag = result.GameResult.Executed || result.CommunityResult.Executed || result.CloudGameResult.Executed;
		result.SummaryMessage = ((!flag) ? "Checkin_NotEnabled".GetLocalized() : ((num2 == 0) ? string.Format("Checkin_AllAccountsSuccess".GetLocalized(), num) : ((num > 0) ? string.Format("Checkin_PartialSuccess".GetLocalized(), num, num2) : string.Format("Checkin_AllFailed".GetLocalized(), num2))));
		return result;
	}

	private static void MergeResult(CheckinTypeResult target, CheckinTypeResult source)
	{
		if (source.Executed)
		{
			target.Success = ((!target.Executed) ? source.Success : (target.Success && source.Success));
			target.Executed = true;
			target.SuccessCount += source.SuccessCount;
			target.FailCount += source.FailCount;
			target.SkippedCount += source.SkippedCount;
			target.Details.AddRange(source.Details);
			target.Message = string.Format("Checkin_SuccessFailCount".GetLocalized(), target.SuccessCount, target.FailCount);
		}
	}

	private async Task<UnifiedCheckinResult> ExecuteAccountCheckinsAsync(AccountCredentials credentials, CheckinOptions options, HashSet<string> disabledUids, IProgress<string>? progress)
	{
		UnifiedCheckinResult result = new UnifiedCheckinResult();
		List<AccountCredentials> activeAccounts = new List<AccountCredentials> { credentials };
		bool isGameCheckinEnabled = options.IsGameCheckinEnabled;
		bool communityEnabled = options.IsCommunityCheckinEnabled;
		bool cloudGameEnabled = options.IsCloudGameCheckinEnabled;
		HashSet<string> enabledGames = options.GetEnabledGames();
		if (isGameCheckinEnabled)
		{
			Stopwatch gameSw = Stopwatch.StartNew();
			result.GameResult.Executed = true;
			try
			{
				foreach (AccountCredentials account in activeAccounts)
				{
					Report("[" + account.Nickname + "] " + "Checkin_GameCheckinProgress".GetLocalized());
					try
					{
						bool num = account.ConfigPath.StartsWith("os_");
						bool newlySigned = false;
						if (num)
						{
							HoyolabRoleResolveResult hoyolabRoleResolveResult = await _hoyolabRoleResolverService.ResolveRolesAsync(account.Cookie);
							string message;
							bool flag;
							if (!hoyolabRoleResolveResult.HasRoles)
							{
								message = hoyolabRoleResolveResult.Message;
								flag = false;
							}
							else
							{
								HoyolabCheckinService os = new HoyolabCheckinService();
								await os.InitializeAsync(account.Cookie, hoyolabRoleResolveResult.Roles.Select(ToOsAccountItem).ToList());
								HoyolabSignResult hoyolabSignResult = await os.SignAccountWithResultAsync(account.Cookie, disabledUids);
								message = hoyolabSignResult.Message;
								flag = hoyolabSignResult.Success;
								newlySigned = hoyolabSignResult.NewlySignedCount > 0;
								result.GameSignDays = HoyolabCheckinService.LastSignDays.ToString();
								result.GameRewardItem = HoyolabCheckinService.LastRewardItem;
							}
							if (!flag)
							{
								result.GameResult.FailCount++;
							}
							else if (newlySigned)
							{
								result.GameResult.SuccessCount++;
							}
							else
							{
								result.GameResult.SkippedCount++;
							}
							result.AccountResults.Add(new AccountCheckinDetail
							{
								Nickname = account.Nickname,
								Items = { ("Checkin_GameCheckin".GetLocalized(), (bool?)flag, flag ? "Status_Completed".GetLocalized() : message) }
							});
						}
						else
						{
							List<MiyousheRoleCheckinResult> list = await _miyousheGameCheckinService.ExecuteAsync(account, disabledUids, () => RefreshCheckinCookieAsync(account), progress, enabledGames);
							bool flag = list.All((MiyousheRoleCheckinResult r) => r.Success != false);
							if (!flag)
							{
								result.GameResult.FailCount++;
							}
							else if (list.Any((MiyousheRoleCheckinResult r) => r.NewlySigned))
							{
								result.GameResult.SuccessCount++;
							}
							else
							{
								result.GameResult.SkippedCount++;
							}
							result.AccountResults.Add(new AccountCheckinDetail
							{
								Nickname = account.Nickname,
								Items = { ("Checkin_GameCheckin".GetLocalized(), (!flag) ? new bool?(false) : (list.Any((MiyousheRoleCheckinResult r) => r.Success == true) ? new bool?(true) : ((bool?)null)), MiyousheRoleCheckinResult.GetFailureSummary(list)) }
							});
							MiyousheRoleCheckinResult miyousheRoleCheckinResult = list.FirstOrDefault((MiyousheRoleCheckinResult r) => r.GameBiz == "hk4e_cn" && r.Success == true);
							if (miyousheRoleCheckinResult != null)
							{
								result.GameSignDays = miyousheRoleCheckinResult.SignDays.ToString();
								result.GameRewardItem = miyousheRoleCheckinResult.RewardItem;
							}
						}
					}
					catch (Exception ex)
					{
						result.GameResult.FailCount++;
						result.AccountResults.Add(new AccountCheckinDetail
						{
							Nickname = account.Nickname,
							Items = { ("Checkin_GameCheckin".GetLocalized(), (bool?)false, ex.Message) }
						});
					}
				}
				result.GameResult.Success = result.GameResult.FailCount == 0;
				result.GameResult.Message = string.Format("Checkin_SuccessFailCount".GetLocalized(), result.GameResult.SuccessCount, result.GameResult.FailCount);
			}
			catch (Exception ex2)
			{
				result.GameResult.Success = false;
				result.GameResult.Message = string.Format("CheckinGame_Exception".GetLocalized(), ex2.Message);
			}
			gameSw.Stop();
		}
		if (communityEnabled)
		{
			Stopwatch gameSw = Stopwatch.StartNew();
			result.CommunityResult.Executed = true;
			try
			{
				foreach (AccountCredentials account2 in activeAccounts)
				{
					if (account2.ConfigPath.StartsWith("os_"))
					{
						Report("[" + account2.Nickname + "] " + "Checkin_OSAccountSkippedCommunity".GetLocalized());
						AccountCheckinDetail accountCheckinDetail = result.AccountResults.FirstOrDefault((AccountCheckinDetail a) => a.Nickname == account2.Nickname);
						if (accountCheckinDetail != null)
						{
							accountCheckinDetail.Items.Add(("Checkin_CommunityCheckin".GetLocalized(), null, "Checkin_OSAccountSkipped".GetLocalized()));
							continue;
						}
						result.AccountResults.Add(new AccountCheckinDetail
						{
							Nickname = account2.Nickname,
							Items = { ("Checkin_CommunityCheckin".GetLocalized(), (bool?)null, "Checkin_OSAccountSkipped".GetLocalized()) }
						});
						continue;
					}
					Report("[" + account2.Nickname + "] " + "Checkin_CommunityCheckinProgress".GetLocalized());
					CheckinTypeResult checkinTypeResult = await _communityCheckinService.ExecuteCheckinAsync(account2);
					result.CommunityResult.SuccessCount += checkinTypeResult.SuccessCount;
					result.CommunityResult.FailCount += checkinTypeResult.FailCount;
					result.CommunityResult.SkippedCount += checkinTypeResult.SkippedCount;
					result.CommunityResult.Details.AddRange(checkinTypeResult.Details);
					bool flag2 = checkinTypeResult.Success || checkinTypeResult.SkippedCount > 0;
					if (!flag2 && checkinTypeResult.FailCount == 0)
					{
						result.CommunityResult.FailCount++;
					}
					AccountCheckinDetail accountCheckinDetail2 = result.AccountResults.FirstOrDefault((AccountCheckinDetail a) => a.Nickname == account2.Nickname);
					(string, bool?, string) item = ("Checkin_CommunityCheckin".GetLocalized(), flag2, checkinTypeResult.Message);
					if (accountCheckinDetail2 != null)
					{
						accountCheckinDetail2.Items.Add(item);
						continue;
					}
					result.AccountResults.Add(new AccountCheckinDetail
					{
						Nickname = account2.Nickname,
						Items = { item }
					});
				}
				result.CommunityResult.Success = result.CommunityResult.FailCount == 0;
				result.CommunityResult.Message = (result.CommunityResult.Success ? "Checkin_AllDone".GetLocalized() : string.Format("Checkin_CountFailed".GetLocalized(), result.CommunityResult.FailCount));
			}
			catch (Exception ex3)
			{
				result.CommunityResult.Success = false;
				result.CommunityResult.FailCount++;
				result.CommunityResult.Message = string.Format("CheckinCommunity_Exception".GetLocalized(), ex3.Message);
				AddAccountFailure(result, credentials, "Checkin_CommunityCheckin", ex3.Message);
			}
			gameSw.Stop();
		}
		if (cloudGameEnabled)
		{
			Stopwatch gameSw = Stopwatch.StartNew();
			result.CloudGameResult.Executed = true;
			try
			{
				if (!activeAccounts.Any((AccountCredentials a) => !string.IsNullOrEmpty(a.CloudComboToken)))
				{
					result.CloudGameResult.Success = false;
					result.CloudGameResult.FailCount++;
					result.CloudGameResult.Message = "Checkin_NoCloudCredential".GetLocalized();
					AddAccountFailure(result, credentials, "Checkin_CloudGameCheckin", "Checkin_NotConfiguredCredential".GetLocalized());
				}
				else
				{
					foreach (AccountCredentials account3 in activeAccounts)
					{
						if (account3.ConfigPath.StartsWith("os_"))
						{
							result.CloudGameResult.SkippedCount++;
							continue;
						}
						if (string.IsNullOrEmpty(account3.CloudComboToken))
						{
							result.CloudGameResult.SkippedCount++;
							result.AccountResults.FirstOrDefault((AccountCheckinDetail a) => a.Nickname == account3.Nickname)?.Items.Add(("Checkin_CloudGameCheckin".GetLocalized(), null, "Checkin_NotConfiguredCredential".GetLocalized()));
							continue;
						}
						Report("[" + account3.Nickname + "] " + "Checkin_CloudGameCheckinProgress".GetLocalized());
						CheckinTypeResult checkinTypeResult2 = await _cloudGameCheckinService.ExecuteCheckinAsync(account3.Uid, account3.CloudComboToken);
						result.CloudGameResult.SuccessCount += checkinTypeResult2.SuccessCount;
						result.CloudGameResult.FailCount += checkinTypeResult2.FailCount;
						result.CloudGameResult.SkippedCount += checkinTypeResult2.SkippedCount;
						result.CloudGameResult.Details.AddRange(checkinTypeResult2.Details);
						bool success = checkinTypeResult2.Success;
						if (!success && checkinTypeResult2.FailCount == 0)
						{
							result.CloudGameResult.FailCount++;
						}
						string item2 = (success ? "Status_Completed".GetLocalized() : checkinTypeResult2.Message);
						AccountCheckinDetail accountCheckinDetail3 = result.AccountResults.FirstOrDefault((AccountCheckinDetail a) => a.Nickname == account3.Nickname);
						if (accountCheckinDetail3 != null)
						{
							accountCheckinDetail3.Items.Add(("Checkin_CloudGameCheckin".GetLocalized(), success, item2));
							continue;
						}
						result.AccountResults.Add(new AccountCheckinDetail
						{
							Nickname = account3.Nickname,
							Items = { ("Checkin_CloudGameCheckin".GetLocalized(), (bool?)success, item2) }
						});
					}
					result.CloudGameResult.Success = result.CloudGameResult.FailCount == 0;
					result.CloudGameResult.Message = (result.CloudGameResult.Success ? "Checkin_AllDone".GetLocalized() : string.Format("Checkin_CountFailed".GetLocalized(), result.CloudGameResult.FailCount));
				}
			}
			catch (Exception ex4)
			{
				result.CloudGameResult.Success = false;
				result.CloudGameResult.FailCount++;
				result.CloudGameResult.Message = string.Format("CheckinCloud_Exception".GetLocalized(), ex4.Message);
				AddAccountFailure(result, credentials, "Checkin_CloudGameCheckin", ex4.Message);
			}
			gameSw.Stop();
		}
		return result;
		void Report(string msg)
		{
			progress?.Report(msg);
		}
	}

	private static void AddAccountFailure(UnifiedCheckinResult result, AccountCredentials account, string typeKey, string message)
	{
		AccountCheckinDetail accountCheckinDetail = result.AccountResults.FirstOrDefault();
		if (accountCheckinDetail == null)
		{
			accountCheckinDetail = new AccountCheckinDetail
			{
				Nickname = account.Nickname
			};
			result.AccountResults.Add(accountCheckinDetail);
		}
		accountCheckinDetail.Items.Add((typeKey.GetLocalized(), false, message));
	}

	private async Task<string?> RefreshCheckinCookieAsync(AccountCredentials account)
	{
		Dictionary<string, string> cookies = await _accountManager.LoadCookiesAsync(account.ConfigPath);
		if (cookies == null || cookies.Count == 0)
		{
			return null;
		}
		using TokenRefreshService refreshService = new TokenRefreshService();
		Dictionary<string, string> refreshed = await refreshService.RefreshCookieAsync(cookies, FufuLauncher.Models.MiHoYo.Identity.ServerType.Cn, isManual: false, forceRefresh: true);
		if (refreshed == null)
		{
			return null;
		}
		if (!(await _accountManager.UpdateCookiesAsync(account.ConfigPath, cookies, refreshed)))
		{
			refreshed = await _accountManager.LoadCookiesAsync(account.ConfigPath);
			if (refreshed == null || refreshed.Count == 0)
			{
				return null;
			}
		}
		account.Cookie = string.Join("; ", refreshed.Select<KeyValuePair<string, string>, string>((KeyValuePair<string, string> kv) => kv.Key + "=" + kv.Value));
		return account.Cookie;
	}

	private async Task<HashSet<string>> LoadDisabledUidsAsync()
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
