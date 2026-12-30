using System.Collections.Generic;

namespace FufuLauncher.ViewModels;

public sealed class DcTeamCard
{
	public int Position { get; init; }

	public string PositionText => "#" + Position;

	public List<DcTeamMember> Members { get; init; } = new List<DcTeamMember>();

	public string TeamNames { get; init; } = string.Empty;

	public double UseRate { get; init; }

	public string UseRateText { get; init; } = string.Empty;

	public string HasRateText { get; init; } = string.Empty;

	public string AttendRateText { get; init; } = string.Empty;

	public string UseCountText { get; init; } = string.Empty;

	public string ClearTimeText { get; init; } = string.Empty;

	public bool HasClearTime { get; init; }

	public List<DcBar> HalfSplit { get; init; } = new List<DcBar>();
}
