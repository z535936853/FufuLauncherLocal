using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace FufuLauncher.Models;

public class OsAccountInfoData
{
	[JsonPropertyName("list")]
	public List<OsAccountItem> List { get; set; }
}
