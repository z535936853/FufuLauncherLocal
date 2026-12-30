using System.Collections.Generic;
using System.Threading.Tasks;

namespace MihoyoBBS;

public class Genshin : GameCheckin
{
	public Genshin()
		: base("hk4e_cn", "原神", "e202311201442471", "旅行者")
	{
	}

	public override async Task InitializeAsync(Config config)
	{
		SetHeaders(config);
		Headers["Origin"] = "https://act.mihoyo.com";
		Headers["x-rpc-signgame"] = "hk4e";
		Headers["Referer"] = "https://act.mihoyo.com/";
		base.AccountList = await GetAccountListAsync(config).ConfigureAwait(continueOnCapturedContext: false);
		List<AccountItem> accountList = base.AccountList;
		if (accountList != null && accountList.Count > 0)
		{
			CheckinRewards = await GetCheckinRewardsAsync().ConfigureAwait(continueOnCapturedContext: false);
		}
	}
}
