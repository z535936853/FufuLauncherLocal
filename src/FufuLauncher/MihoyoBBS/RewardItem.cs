using System.Text.Json.Serialization;

namespace MihoyoBBS;

public class RewardItem
{
	[JsonPropertyName("name")]
	public string Name { get; set; }

	[JsonPropertyName("cnt")]
	public int Count { get; set; }
}
