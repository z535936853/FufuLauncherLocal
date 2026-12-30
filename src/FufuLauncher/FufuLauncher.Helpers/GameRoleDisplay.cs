using FufuLauncher.Contracts.Services;
using FufuLauncher.Models.MiHoYo;

namespace FufuLauncher.Helpers;

public static class GameRoleDisplay
{
	public static string ServerName(string region, string? regionName = null)
	{
		if (!(region == "cn_gf01"))
		{
			if (region == "cn_qd01")
			{
				return LocalizedName("GameRole_WorldTree", "世界树");
			}
			return regionName ?? region;
		}
		return LocalizedName("GameRole_SkyIsland", "天空岛");
	}

	public static string BoundRole(GameRoleInfo role)
	{
		return $"{role.nickname} · {role.game_uid} · {ServerName(role.region, role.region_name)} · Lv. {role.level}";
	}

	public static string Archive(string uid)
	{
		return uid + " · " + ServerName(ServerRegion.Resolve(uid));
	}

	private static string LocalizedName(string key, string fallback)
	{
		string localized = key.GetLocalized();
		if (!(localized == key))
		{
			return localized;
		}
		return fallback;
	}
}
