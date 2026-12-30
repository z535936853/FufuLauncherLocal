using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace FufuLauncher.Models;

public class PlayerRecordResult
{
	[JsonPropertyName("role_data")]
	public List<RoleData> RoleData { get; set; }
}
