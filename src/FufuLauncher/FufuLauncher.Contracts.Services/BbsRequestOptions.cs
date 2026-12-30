namespace FufuLauncher.Contracts.Services;

public sealed class BbsRequestOptions
{
	public string? AppId { get; init; }

	public string? ClientType { get; init; }

	public string? SdkVersion { get; init; }

	public string? Cookie { get; init; }

	public string? Referer { get; init; }

	public string? LifecycleId { get; init; }

	public string? ChallengeGame { get; init; }

	public string? ChallengePath { get; init; }

	public bool IncludeDs { get; init; }

	public bool Minimal { get; init; }
}
