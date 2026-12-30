using System.Collections.Generic;
using System.Runtime.CompilerServices;
using FufuLauncher.Helpers;

namespace FufuLauncher.Models;

public sealed record MiyousheCheckinGame(string GameBiz, string Name, string ActId, string ApiBase, string Referer, string? SignGame = null)
{
	public string SettingKey => "GameCheckinEnabled_" + GameBiz;

	public string LocalizedName => ("Checkin_Game_" + GameBiz).GetLocalized();

	public static IReadOnlyList<MiyousheCheckinGame> SupportedGames { get; } = new global::_003C_003Ez__ReadOnlyArray<MiyousheCheckinGame>(new MiyousheCheckinGame[7]
	{
		new MiyousheCheckinGame("hk4e_cn", "原神", "e202311201442471", "https://api-takumi.mihoyo.com/event/luna", "https://act.mihoyo.com/", "hk4e"),
		new MiyousheCheckinGame("hkrpg_cn", "崩坏：星穹铁道", "e202304121516551", "https://api-takumi.mihoyo.com/event/luna", "https://act.mihoyo.com/"),
		new MiyousheCheckinGame("nap_cn", "绝区零", "e202406242138391", "https://act-nap-api.mihoyo.com/event/luna/zzz", "https://act.mihoyo.com/", "zzz"),
		new MiyousheCheckinGame("bh3_cn", "崩坏3", "e202306201626331", "https://api-takumi.mihoyo.com/event/luna", "https://webstatic.mihoyo.com/bbs/event/signin/bh3/index.html?act_id=e202306201626331"),
		new MiyousheCheckinGame("bh2_cn", "崩坏学园2", "e202203291431091", "https://api-takumi.mihoyo.com/event/luna", "https://webstatic.mihoyo.com/bbs/event/signin/bh2/index.html?act_id=e202203291431091"),
		new MiyousheCheckinGame("nxx_cn", "未定事件簿", "e202202251749321", "https://api-takumi.mihoyo.com/event/luna", "https://webstatic.mihoyo.com/bbs/event/signin/nxx/index.html?act_id=e202202251749321"),
		new MiyousheCheckinGame("hyg_cn", "星布谷地", "e202611241658231", "https://api-takumi.mihoyo.com/event/luna/hyg", "https://act.mihoyo.com/", "hyg")
	});

	private const string LunaApi = "https://api-takumi.mihoyo.com/event/luna";

	public static bool IsLoginExpired(int retCode)
	{
		if (retCode == -100 || retCode == 10001)
		{
			return true;
		}
		return false;
	}

	[CompilerGenerated]
	private MiyousheCheckinGame(MiyousheCheckinGame original)
	{
		GameBiz = original.GameBiz;
		Name = original.Name;
		ActId = original.ActId;
		ApiBase = original.ApiBase;
		Referer = original.Referer;
		SignGame = original.SignGame;
	}
}
