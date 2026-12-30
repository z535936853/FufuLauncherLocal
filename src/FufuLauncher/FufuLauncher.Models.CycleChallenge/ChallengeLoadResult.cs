using System;
using System.Collections.Generic;

namespace FufuLauncher.Models.CycleChallenge;

public sealed class ChallengeLoadResult
{
	public bool Success { get; init; }

	public ChallengeErrorKind Kind { get; init; } = ChallengeErrorKind.ServerError;

	public string? Message { get; init; }

	public IReadOnlyList<ChallengePeriod> Periods { get; init; } = Array.Empty<ChallengePeriod>();

	public string? Payload { get; init; }

	public string? ActiveScheduleId { get; init; }

	public bool IsFromCache { get; init; }

	public DateTimeOffset? FetchedAt { get; init; }
}
