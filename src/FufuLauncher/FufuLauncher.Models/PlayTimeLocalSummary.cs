namespace FufuLauncher.Models;

public sealed class PlayTimeLocalSummary
{
	public int TotalDays { get; init; }

	public long TotalSeconds { get; init; }

	public int SegmentCount { get; init; }

	public long SegmentedSeconds { get; init; }

	public long LegacySeconds { get; init; }
}
