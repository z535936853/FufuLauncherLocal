using System.Text.Json.Serialization;

namespace FufuLauncher.Models;

public class PlayerRecordResponse
{
	[JsonPropertyName("code")]
	public int Code { get; set; }

	[JsonPropertyName("result")]
	public PlayerRecordResult Result { get; set; }
}
