using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace MihoyoBBS;

public class AccountInfoData
{
	[JsonPropertyName("list")]
	public List<AccountItem> List { get; set; }
}
