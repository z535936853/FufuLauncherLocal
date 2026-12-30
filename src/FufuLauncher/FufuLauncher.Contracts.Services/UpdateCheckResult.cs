namespace FufuLauncher.Contracts.Services;

public class UpdateCheckResult
{
	public bool ShouldShowUpdate { get; set; }

	public bool IsPreview { get; set; }

	public bool IsDevBuild { get; set; }

	public string ServerVersion { get; set; } = string.Empty;

	public string UpdateInfoUrl { get; set; } = string.Empty;
}
