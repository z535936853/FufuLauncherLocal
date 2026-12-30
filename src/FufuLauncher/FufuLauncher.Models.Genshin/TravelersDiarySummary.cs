using System.Text.Json.Serialization;

namespace FufuLauncher.Models.Genshin;

public class TravelersDiarySummary
{
	[JsonPropertyName("retcode")]
	public int Retcode { get; set; }

	[JsonPropertyName("message")]
	public string Message { get; set; } = "";

	[JsonPropertyName("data")]
	public TravelersDiaryData Data { get; set; } = new TravelersDiaryData();
}
