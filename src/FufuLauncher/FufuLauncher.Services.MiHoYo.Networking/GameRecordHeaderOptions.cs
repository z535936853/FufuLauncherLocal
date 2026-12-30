namespace FufuLauncher.Services.MiHoYo.Networking;

public sealed record GameRecordHeaderOptions(string AppVersion, string UserAgent, string DeviceId, string DeviceFp, string DeviceName, string SysVersion, string Cookie, string DsSalt, string SortedQuery, string Body = "", string? Challenge = null, int? ChallengeGame = null, string? ChallengePath = null, string? ToolVersion = null, string? Page = null);
