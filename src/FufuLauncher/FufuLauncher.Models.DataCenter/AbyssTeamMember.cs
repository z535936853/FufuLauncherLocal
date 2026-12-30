using System.Text.Json.Serialization;

namespace FufuLauncher.Models.DataCenter;

public sealed class AbyssTeamMember
{
	[JsonPropertyName("avatar")]
	public string? Avatar { get; set; }

	[JsonPropertyName("star")]
	public int? Star { get; set; }
}
