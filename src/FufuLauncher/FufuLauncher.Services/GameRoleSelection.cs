using System;
using System.Collections.Generic;
using System.Linq;
using FufuLauncher.Contracts.Services;
using FufuLauncher.Helpers;
using FufuLauncher.Models;
using FufuLauncher.Models.MiHoYo;

namespace FufuLauncher.Services;

public static class GameRoleSelection
{
	public static List<GameRoleInfo> Filter(IEnumerable<GameRoleInfo> roles, string serverType)
	{
		return roles.Where(delegate(GameRoleInfo r)
		{
			bool flag = r.game_biz == ((serverType == "os") ? "hk4e_global" : "hk4e_cn");
			bool flag2;
			if (flag)
			{
				string game_uid = r.game_uid;
				if (game_uid != null)
				{
					int length = game_uid.Length;
					if ((uint)(length - 9) <= 1u)
					{
						flag2 = true;
						goto IL_004d;
					}
				}
				flag2 = false;
				goto IL_004d;
			}
			goto IL_0050;
			IL_004d:
			flag = flag2;
			goto IL_0050;
			IL_0050:
			bool flag3 = flag && r.game_uid.All(char.IsAsciiDigit) && !string.IsNullOrEmpty(r.region);
			if (flag3)
			{
				if (serverType == "os")
				{
					flag2 = ServerRegion.IsOversea(r.region);
				}
				else
				{
					string game_uid = r.region;
					bool flag4 = ((game_uid == "cn_gf01" || game_uid == "cn_qd01") ? true : false);
					flag2 = flag4;
				}
				flag3 = flag2;
			}
			if (flag3)
			{
				return ServerRegion.Resolve(r.game_uid) == r.region;
			}
			return false;
		}).DistinctBy((GameRoleInfo r) => (game_uid: r.game_uid, region: r.region)).ToList();
	}

	public static GameRoleInfo? Current(AccountEntry account)
	{
		return Filter(account.GameRoles ?? new List<GameRoleInfo>(), account.ServerType).FirstOrDefault((GameRoleInfo r) => r.game_uid == account.GameUid && (string.IsNullOrEmpty(account.GameRegion) || r.region == account.GameRegion));
	}

	public static void UpdateBindings(AccountEntry account, IEnumerable<GameRoleInfo> roles)
	{
		account.GameRoles = Filter(roles, account.ServerType);
		if (string.IsNullOrEmpty(account.GameUid) && account.GameRoles.Count > 0)
		{
			account.GameUid = account.GameRoles[0].game_uid;
		}
		GameRoleInfo gameRoleInfo = Current(account);
		if ((object)gameRoleInfo != null)
		{
			account.GameRegion = gameRoleInfo.region;
		}
	}

	public static void Select(AccountEntry account, string uid, string region)
	{
		if (!Filter(account.GameRoles ?? new List<GameRoleInfo>(), account.ServerType).Any((GameRoleInfo r) => r.game_uid == uid && r.region == region))
		{
			throw new InvalidOperationException("Account_RoleNotBoundRefresh".GetLocalized());
		}
		account.GameUid = uid;
		account.GameRegion = region;
	}
}
