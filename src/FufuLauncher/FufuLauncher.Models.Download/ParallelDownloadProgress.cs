using System;

namespace FufuLauncher.Models.Download;

public sealed record ParallelDownloadProgress
{
	public long BytesDownloaded { get; init; }

	public long TotalBytes { get; init; }

	public double BytesPerSecond { get; init; }

	public int CompletedChunks { get; init; }

	public int TotalChunks { get; init; }

	public int ActiveSegments { get; init; }

	public bool IsCompleted { get; init; }

	public double Percent
	{
		get
		{
			if (TotalBytes <= 0)
			{
				return 0.0;
			}
			return Math.Clamp((double)BytesDownloaded * 100.0 / (double)TotalBytes, 0.0, 100.0);
		}
	}

	public TimeSpan? Eta
	{
		get
		{
			if (!(BytesPerSecond > 1.0) || TotalBytes <= 0 || BytesDownloaded >= TotalBytes)
			{
				return null;
			}
			return TimeSpan.FromSeconds((double)(TotalBytes - BytesDownloaded) / BytesPerSecond);
		}
	}

	public DownloadProgressInfo ToProgressInfo(string? statusText = null)
	{
		return new DownloadProgressInfo
		{
			Percent = Percent,
			BytesDownloaded = BytesDownloaded,
			TotalBytes = TotalBytes,
			SpeedBytesPerSecond = (long)BytesPerSecond,
			StatusText = (statusText ?? string.Empty)
		};
	}
}
