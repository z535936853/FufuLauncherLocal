using System.Collections.Generic;
using System.Linq;

namespace FufuLauncher.Models;

public sealed class CheckinOptions
{
	public bool IsGameCheckinEnabled { get; set; } = true;

	public bool IsCommunityCheckinEnabled { get; set; } = true;

	public bool IsCloudGameCheckinEnabled { get; set; }

	public Dictionary<string, bool> Games { get; set; } = new Dictionary<string, bool>();

	public bool IsGameEnabled(string gameBiz)
	{
		bool value;
		return !Games.TryGetValue(gameBiz, out value) || value;
	}

	public HashSet<string> GetEnabledGames()
	{
		return (from g in MiyousheCheckinGame.SupportedGames
			where g.GameBiz == "hk4e_cn" || IsGameEnabled(g.GameBiz)
			select g.GameBiz).ToHashSet();
	}
}
