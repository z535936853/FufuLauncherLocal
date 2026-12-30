using FufuLauncher.Models.CycleChallenge;

namespace FufuLauncher.Services.CycleChallenge;

public sealed record RawChallengeResponse(bool Success, ChallengeErrorKind Kind, int Retcode, string Message, string? DataJson, string RawJson);
