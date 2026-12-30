namespace FufuLauncher.Models;

public sealed class HutaoChallengeUploadSummary
{
	public int UploadedCount { get; init; }

	public int GachaExtendedCount { get; init; }

	public int SkippedPastCount { get; init; }

	public int SkippedIncompleteCount { get; init; }

	public int FailedCount { get; init; }

	public string DetailMessage { get; init; } = string.Empty;
}
