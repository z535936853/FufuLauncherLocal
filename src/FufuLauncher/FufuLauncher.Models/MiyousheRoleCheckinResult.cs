using System.Collections.Generic;
using System.Linq;

namespace FufuLauncher.Models;

public sealed record MiyousheRoleCheckinResult(string GameBiz, string GameName, string Uid, bool? Success, string Message, int SignDays = 0, string RewardItem = "", bool NewlySigned = false)
{
	public static string GetFailureSummary(IEnumerable<MiyousheRoleCheckinResult> results)
	{
		return string.Join("; ", (from r in results
			where r.Success == false
			select r.GameName + ": " + r.Message.Trim()).Distinct());
	}
}
