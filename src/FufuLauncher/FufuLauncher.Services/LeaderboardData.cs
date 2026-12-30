using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace FufuLauncher.Services;

public class LeaderboardData
{
	[JsonPropertyName("leaderboard")]
	public List<LeaderboardEntry> Leaderboard { get; set; } = new List<LeaderboardEntry>();
}
