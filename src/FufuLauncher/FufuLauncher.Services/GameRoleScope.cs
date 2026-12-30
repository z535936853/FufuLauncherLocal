using System;
using System.Collections.Generic;
using System.Linq;
using FufuLauncher.Contracts.Services;
using FufuLauncher.Helpers;
using FufuLauncher.Models;

namespace FufuLauncher.Services;

public sealed class GameRoleScope
{
	private string? _accountId;

	private string? _uid;

	private string? _region;

	public bool HasOverride => _uid != null;

	public GameRoleInfo? Current(AccountEntry account)
	{
		if (_accountId != account.Id)
		{
			_accountId = account.Id;
			_uid = (_region = null);
		}
		if (_uid != null)
		{
			return GameRoleSelection.Filter(account.GameRoles ?? new List<GameRoleInfo>(), account.ServerType).FirstOrDefault((GameRoleInfo r) => r.game_uid == _uid && r.region == _region);
		}
		return GameRoleSelection.Current(account);
	}

	public void Select(AccountEntry account, GameRoleInfo role)
	{
		if (!GameRoleSelection.Filter(account.GameRoles ?? new List<GameRoleInfo>(), account.ServerType).Any((GameRoleInfo r) => r.game_uid == role.game_uid && r.region == role.region))
		{
			throw new InvalidOperationException("Account_RoleNotBoundRefresh".GetLocalized());
		}
		_accountId = account.Id;
		_uid = role.game_uid;
		_region = role.region;
	}

	public void Reset()
	{
		_accountId = (_uid = (_region = null));
	}
}
