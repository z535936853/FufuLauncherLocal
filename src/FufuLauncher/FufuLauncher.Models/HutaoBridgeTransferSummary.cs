namespace FufuLauncher.Models;

public sealed class HutaoBridgeTransferSummary
{
	public string TargetSlot { get; init; } = string.Empty;

	public int UidCount { get; init; }

	public int TransferredRecords { get; init; }

	public int TotalMergedRecords { get; init; }

	public int SkippedRecords { get; init; }
}
