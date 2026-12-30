using System;

namespace FufuLauncher.Models.CycleChallenge;

public sealed record ChallengePeriod(string Uid, ChallengeMode Mode, string ScheduleId, string? StartUtc, string? EndUtc, string? Summary, DateTimeOffset FetchedAt);
