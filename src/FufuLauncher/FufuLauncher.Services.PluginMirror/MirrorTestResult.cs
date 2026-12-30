namespace FufuLauncher.Services.PluginMirror;

public class MirrorTestResult
{
	public string Domain { get; set; } = string.Empty;

	public bool IsSuccess { get; set; }

	public long ResponseTimeMs { get; set; } = long.MaxValue;

	public string StatusDesc { get; set; } = string.Empty;
}
