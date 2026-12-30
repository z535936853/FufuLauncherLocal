namespace FufuLauncher.Models;

public sealed class CycleChallengeMergeResult
{
	public bool Ok { get; init; }

	public string? ErrorCode { get; init; }

	public int IncomingCount { get; init; }

	public int AddedCount { get; init; }

	public int UpgradedCount { get; init; }

	public int KeptLocalCount { get; init; }

	public int BeforeTotalCount { get; init; }

	public int AfterTotalCount { get; init; }

	public int AddedAbyssCount { get; init; }

	public int AddedTheaterCount { get; init; }

	public int AddedStygianCount { get; init; }

	public int UpgradedAbyssCount { get; init; }

	public int UpgradedTheaterCount { get; init; }

	public int UpgradedStygianCount { get; init; }
}
