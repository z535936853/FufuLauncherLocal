using System;

namespace FufuLauncher.Models.CycleChallenge;

public readonly record struct CycleChallengeTimeContext(TimeSpan SourceOffset, TimeSpan DisplayOffset)
{
	public static CycleChallengeTimeContext Default { get; } = new CycleChallengeTimeContext(CycleChallengeTime.Utc8, CycleChallengeTime.Utc8);
}
