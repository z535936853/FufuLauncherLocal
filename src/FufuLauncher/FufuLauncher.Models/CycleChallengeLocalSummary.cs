using System;
using System.Collections.Generic;

namespace FufuLauncher.Models;

public sealed class CycleChallengeLocalSummary
{
	public int UidCount { get; init; }

	public int TotalCount { get; init; }

	public int AbyssCount { get; init; }

	public int TheaterCount { get; init; }

	public int StygianCount { get; init; }

	public IReadOnlyList<CycleChallengeLocalUidSummary> Uids { get; init; } = Array.Empty<CycleChallengeLocalUidSummary>();
}
