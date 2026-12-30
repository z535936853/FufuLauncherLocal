namespace FufuLauncher.Models;

public sealed class CycleChallengeLocalUidSummary
{
	public string Uid { get; init; } = string.Empty;

	public int TotalCount { get; init; }

	public int AbyssCount { get; init; }

	public int TheaterCount { get; init; }

	public int StygianCount { get; init; }
}
