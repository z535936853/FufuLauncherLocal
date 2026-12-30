using System.Collections.Generic;

namespace FufuLauncher.ViewModels;

public sealed class DcTierGroup
{
	public string RankName { get; init; } = string.Empty;

	public string TierTag { get; init; } = "f";

	public string CountText { get; init; } = string.Empty;

	public string Description { get; init; } = string.Empty;

	public List<DcTierMember> Members { get; init; } = new List<DcTierMember>();
}
