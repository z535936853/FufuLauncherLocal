namespace FufuLauncher.Models;

public class DownloadProgressInfo
{
	public double Percent { get; set; }

	public long BytesDownloaded { get; set; }

	public long TotalBytes { get; set; }

	public long SpeedBytesPerSecond { get; set; }

	public string StatusText { get; set; } = string.Empty;

	public bool HasTotalSize => TotalBytes > 0;

	public string DownloadedSizeDisplay => FormatSize(BytesDownloaded);

	public string TotalSizeDisplay
	{
		get
		{
			if (!HasTotalSize)
			{
				return "???";
			}
			return FormatSize(TotalBytes);
		}
	}

	public string SpeedDisplay => FormatSpeed(SpeedBytesPerSecond);

	public string PercentDisplay => $"{Percent:F1}%";

	private static string FormatSize(long bytes)
	{
		if (bytes >= 1048576)
		{
			if (bytes >= 1073741824)
			{
				return $"{(double)bytes / 1073741824.0:F2} GB";
			}
			return $"{(double)bytes / 1048576.0:F1} MB";
		}
		if (bytes >= 1024)
		{
			return $"{(double)bytes / 1024.0:F1} KB";
		}
		return $"{bytes} B";
	}

	private static string FormatSpeed(long bytesPerSecond)
	{
		if (bytesPerSecond <= 0)
		{
			return "—";
		}
		if (bytesPerSecond < 1048576)
		{
			if (bytesPerSecond >= 1024)
			{
				return $"{(double)bytesPerSecond / 1024.0:F1} KB/s";
			}
			return $"{bytesPerSecond} B/s";
		}
		return $"{(double)bytesPerSecond / 1048576.0:F1} MB/s";
	}
}
