using System;

namespace FufuLauncher.Services.Download;

public sealed record ParallelDownloadResult(string Url, string? Path, Exception? Error)
{
	public bool IsSuccess
	{
		get
		{
			if (Error == null)
			{
				return Path != null;
			}
			return false;
		}
	}
}
