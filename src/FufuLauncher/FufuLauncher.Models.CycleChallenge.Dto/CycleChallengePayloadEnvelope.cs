using System.Text.Json;

namespace FufuLauncher.Models.CycleChallenge.Dto;

public sealed record CycleChallengePayloadEnvelope(JsonElement? Entry, bool? IsUnlock);
