using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace FufuLauncher.Models.DataCenter;

public sealed class RoleAvgEntry
{
	[JsonPropertyName("role")]
	public string? Role { get; set; }

	[JsonPropertyName("ename")]
	public string? Ename { get; set; }

	[JsonPropertyName("role_sum")]
	public double? RoleSum { get; set; }

	[JsonPropertyName("star")]
	public int? Star { get; set; }

	[JsonPropertyName("avatar")]
	public string? Avatar { get; set; }

	[JsonPropertyName("avg_level")]
	public double? AvgLevel { get; set; }

	[JsonPropertyName("avg_class")]
	public double? AvgConstellation { get; set; }

	[JsonPropertyName("ability1")]
	public double? Ability1 { get; set; }

	[JsonPropertyName("ability2")]
	public double? Ability2 { get; set; }

	[JsonPropertyName("ability3")]
	public double? Ability3 { get; set; }

	[JsonPropertyName("c0")]
	public double? C0 { get; set; }

	[JsonPropertyName("c1")]
	public double? C1 { get; set; }

	[JsonPropertyName("c2")]
	public double? C2 { get; set; }

	[JsonPropertyName("c3")]
	public double? C3 { get; set; }

	[JsonPropertyName("c4")]
	public double? C4 { get; set; }

	[JsonPropertyName("c5")]
	public double? C5 { get; set; }

	[JsonPropertyName("c6")]
	public double? C6 { get; set; }

	[JsonPropertyName("artifacts")]
	public double? ArtifactScore { get; set; }

	[JsonPropertyName("damage")]
	public double? Damage { get; set; }

	[JsonPropertyName("damage_name")]
	public string? DamageName { get; set; }

	[JsonPropertyName("weapon")]
	public List<WeaponUsageEntry>? Weapons { get; set; }

	[JsonPropertyName("artifacts_set")]
	public List<ArtifactUsageEntry>? ArtifactSets { get; set; }
}
