using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace FufuLauncher.Models;

public class OsCheckinRewardsData
{
	[JsonPropertyName("awards")]
	public List<OsRewardItem> Awards { get; set; }
}
