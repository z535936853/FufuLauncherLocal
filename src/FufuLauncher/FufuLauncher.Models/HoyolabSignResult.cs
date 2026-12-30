namespace FufuLauncher.Models;

public class HoyolabSignResult
{
	internal int NewlySignedCount { get; set; }

	public bool Success { get; set; }

	public string Message { get; set; } = string.Empty;

	public int SuccessCount { get; set; }

	public int FailCount { get; set; }

	public int SkippedCount { get; set; }
}
