using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FufuLauncher.Contracts.Services;
using FufuLauncher.Helpers;
using FufuLauncher.Models;
using FufuLauncher.Models.MiHoYo;

namespace FufuLauncher.Services;

public sealed class GachaAccountResolver(Func<string, Task<Dictionary<string, string>?>> loadCookies, Func<string, Task<GameRolesResponse>> loadRoles)
{
	public static bool IsSupportedRole(GameRoleInfo role)
	{
		bool flag = role.game_biz == "hk4e_cn";
		if (flag)
		{
			string region = role.region;
			bool flag2 = ((region == "cn_gf01" || region == "cn_qd01") ? true : false);
			flag = flag2;
		}
		bool flag3 = flag && !string.IsNullOrEmpty(role.game_uid);
		if (flag3)
		{
			int length = role.game_uid.Length;
			bool flag2 = (uint)(length - 9) <= 1u;
			flag3 = flag2;
		}
		if (flag3 && role.game_uid.All(char.IsAsciiDigit))
		{
			return ServerRegion.Resolve(role.game_uid) == role.region;
		}
		return false;
	}

	public async Task<GachaAccountRolesResult> ResolveAsync(IEnumerable<AccountEntry> accounts, string? activeAccountId, string? targetUid = null)
	{
		List<GachaAccountRole> roles = new List<GachaAccountRole>();
		List<string> errors = new List<string>();
		foreach (AccountEntry account in from a in accounts
			where a.ServerType == "cn"
			orderby a.Id == activeAccountId descending
			select a)
		{
			string label = (string.IsNullOrWhiteSpace(account.Nickname) ? account.Stuid : account.Nickname);
			try
			{
				Dictionary<string, string> cookies = await loadCookies(account.Id);
				if (cookies == null || cookies.Count == 0)
				{
					errors.Add(string.Format("Gacha_Resolver_CookieUnreadable_Format".GetLocalized(), label));
					continue;
				}
				GameRolesResponse gameRolesResponse = await loadRoles(string.Join("; ", cookies.Select<KeyValuePair<string, string>, string>((KeyValuePair<string, string> c) => c.Key + "=" + c.Value)));
				if ((object)gameRolesResponse == null || gameRolesResponse.retcode != 0 || gameRolesResponse.data?.list == null)
				{
					errors.Add(string.Format("Gacha_Resolver_RoleQueryFailed_Format".GetLocalized(), label, gameRolesResponse?.retcode.ToString() ?? "Common_Unknown".GetLocalized()));
					continue;
				}
				IEnumerable<GameRoleInfo> source = gameRolesResponse.data.list.Where(IsSupportedRole).DistinctBy((GameRoleInfo r) => (game_uid: r.game_uid, region: r.region));
				if (!string.IsNullOrEmpty(targetUid))
				{
					source = source.Where((GameRoleInfo r) => r.game_uid == targetUid);
				}
				roles.AddRange(source.Select((GameRoleInfo r) => new GachaAccountRole(account, r, cookies)));
				if (string.IsNullOrEmpty(targetUid) || roles.Count <= 0)
				{
					continue;
				}
				break;
			}
			catch (Exception ex)
			{
				errors.Add(string.Format("Gacha_Resolver_RoleQueryIncomplete_Format".GetLocalized(), label, ex.GetType().Name));
			}
		}
		return new GachaAccountRolesResult(roles, errors);
	}
}
