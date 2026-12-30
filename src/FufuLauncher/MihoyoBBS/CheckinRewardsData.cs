using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace MihoyoBBS;

public class CheckinRewardsData
{
	[JsonPropertyName("awards")]
	public List<RewardItem> Awards { get; set; }
}
