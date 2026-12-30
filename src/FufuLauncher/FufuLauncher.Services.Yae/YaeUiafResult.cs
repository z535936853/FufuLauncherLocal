using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace FufuLauncher.Services.Yae;

public sealed class YaeUiafResult
{
	[JsonPropertyName("info")]
	public YaeUiafInfo Info { get; set; } = new YaeUiafInfo();

	[JsonPropertyName("list")]
	public List<YaeUiafItem> List { get; set; } = new List<YaeUiafItem>();
}
