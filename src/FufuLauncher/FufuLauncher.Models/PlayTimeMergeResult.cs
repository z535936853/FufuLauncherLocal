namespace FufuLauncher.Models;

public sealed class PlayTimeMergeResult
{
	public bool Ok { get; init; }

	public string? ErrorCode { get; init; }

	public long BeforeTotalSeconds { get; init; }

	public long AfterTotalSeconds { get; init; }

	public long AddedSeconds { get; init; }

	public long IncomingSegmentSeconds { get; init; }

	public long OverlapDeduplicatedSeconds { get; init; }

	public int ResultingSegmentCount { get; init; }

	public int UpdatedDaysCount { get; init; }
}
