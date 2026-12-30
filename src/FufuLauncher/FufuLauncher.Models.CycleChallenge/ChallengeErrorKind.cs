namespace FufuLauncher.Models.CycleChallenge;

public enum ChallengeErrorKind
{
	Success,
	NotParticipated,
	NotUnlocked,
	LoginExpired,
	RiskControlRequired,
	RateLimited,
	NetworkError,
	ServerError,
	Unsupported
}
