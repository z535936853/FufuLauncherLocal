using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Messaging;
using FufuLauncher.Contracts.Services;
using FufuLauncher.Helpers;
using FufuLauncher.Messages;
using FufuLauncher.Models;

namespace FufuLauncher.Services;

public sealed class GameRoleService(AccountManager accounts, IUserInfoService userInfo)
{
	private readonly SemaphoreSlim _refreshLock = new SemaphoreSlim(1, 1);

	public async Task RefreshAsync()
	{
		AccountEntry account = accounts.GetActiveAccountEntry();
		if (account == null)
		{
			return;
		}
		string accountId = account.Id;
		await _refreshLock.WaitAsync();
		try
		{
			if (!(accounts.ActiveAccountId != accountId))
			{
				Dictionary<string, string> dictionary = await accounts.LoadCookiesAsync(accountId);
				if (dictionary == null || dictionary.Count == 0)
				{
					throw new InvalidOperationException("Account_CannotReadLoginInfo".GetLocalized());
				}
				GameRolesResponse gameRolesResponse = await userInfo.GetUserGameRolesAsync(string.Join("; ", dictionary.Select((KeyValuePair<string, string> kv) => kv.Key + "=" + kv.Value)), account.ServerType);
				if (gameRolesResponse.retcode != 0 || gameRolesResponse.data?.list == null)
				{
					throw new InvalidOperationException(string.Format("Account_FetchRolesFailed_Format".GetLocalized(), gameRolesResponse.retcode));
				}
				if (!(accounts.ActiveAccountId != accountId))
				{
					await UpdateBindingsAsync(accountId, gameRolesResponse.data.list);
				}
			}
		}
		finally
		{
			_refreshLock.Release();
		}
	}

	public async Task UpdateBindingsAsync(string accountId, IEnumerable<GameRoleInfo> roles)
	{
		List<GameRoleInfo> roleList = roles.ToList();
		AccountEntry accountEntry = accounts.GetAllAccounts().FirstOrDefault((AccountEntry a) => a.Id == accountId);
		GameRoleInfo oldRole = ((accountEntry != null) ? GameRoleSelection.Current(accountEntry) : null);
		await accounts.UpdateGameRolesAsync(accountId, roleList);
		accounts.CacheSessionGameRoles(accountId, roleList);
		WeakReferenceMessenger.Default.Send(new GameRolesUpdatedMessage(accountId));
		AccountEntry activeAccountEntry = accounts.GetActiveAccountEntry();
		if (activeAccountEntry != null && activeAccountEntry.Id == accountId && oldRole != null)
		{
			GameRoleInfo gameRoleInfo = GameRoleSelection.Current(activeAccountEntry);
			if (gameRoleInfo == null || gameRoleInfo.game_uid != oldRole.game_uid || gameRoleInfo.region != oldRole.region)
			{
				WeakReferenceMessenger.Default.Send(new GameRoleChangedMessage(accountId, activeAccountEntry.GameUid, activeAccountEntry.GameRegion));
			}
		}
	}

	public async Task<SelectedGameRole?> GetCurrentAsync(GameRoleScope? scope = null)
	{
		AccountEntry account = accounts.GetActiveAccountEntry();
		if (account == null)
		{
			return null;
		}
		string accountId = account.Id;
		if (account.GameRoles == null)
		{
			await RefreshAsync();
		}
		if (accounts.ActiveAccountId != accountId)
		{
			return null;
		}
		GameRoleInfo role = ((scope == null) ? GameRoleSelection.Current(account) : scope.Current(account));
		if (role == null)
		{
			throw new InvalidOperationException("Account_RoleNotBoundPrompt".GetLocalized());
		}
		Dictionary<string, string> dictionary = await accounts.LoadCookiesAsync(accountId);
		if (dictionary == null || dictionary.Count == 0)
		{
			throw new InvalidOperationException("Account_InvalidLoginRelogin".GetLocalized());
		}
		SelectedGameRole selectedGameRole = new SelectedGameRole(accountId, account.ServerType, role, dictionary);
		return IsCurrent(selectedGameRole, scope) ? selectedGameRole : null;
	}

	public bool IsCurrent(SelectedGameRole selected, GameRoleScope? scope = null)
	{
		AccountEntry activeAccountEntry = accounts.GetActiveAccountEntry();
		if (activeAccountEntry != null && activeAccountEntry.Id == selected.AccountId)
		{
			GameRoleInfo gameRoleInfo = ((scope == null) ? GameRoleSelection.Current(activeAccountEntry) : scope.Current(activeAccountEntry));
			if ((object)gameRoleInfo != null && gameRoleInfo.game_uid == selected.Role.game_uid)
			{
				return gameRoleInfo.region == selected.Role.region;
			}
		}
		return false;
	}

	public async Task SelectAsync(string accountId, GameRoleInfo role, GameRoleScope? scope = null)
	{
		AccountEntry activeAccountEntry = accounts.GetActiveAccountEntry();
		if (scope != null)
		{
			if (activeAccountEntry?.Id != accountId)
			{
				throw new InvalidOperationException("Account_SwitchedReselectRole".GetLocalized());
			}
			scope.Select(activeAccountEntry, role);
			WeakReferenceMessenger.Default.Send(new FeatureGameRoleChangedMessage(scope));
			return;
		}
		if (activeAccountEntry?.Id == accountId)
		{
			GameRoleInfo gameRoleInfo = GameRoleSelection.Current(activeAccountEntry);
			if ((object)gameRoleInfo != null && gameRoleInfo.game_uid == role.game_uid && gameRoleInfo.region == role.region)
			{
				return;
			}
		}
		await accounts.SelectGameRoleAsync(accountId, role.game_uid, role.region);
		WeakReferenceMessenger.Default.Send(new GameRoleChangedMessage(accountId, role.game_uid, role.region));
	}
}
