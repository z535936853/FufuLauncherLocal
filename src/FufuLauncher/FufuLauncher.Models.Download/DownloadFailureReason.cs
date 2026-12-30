namespace FufuLauncher.Models.Download;

public enum DownloadFailureReason
{
	Unknown,
	PreFlightFailed,
	ChunksFailed,
	RangeNotSupported,
	IntegrityMismatch,
	Stalled,
	TimedOut,
	Cancelled,
	TargetUnwritable
}
