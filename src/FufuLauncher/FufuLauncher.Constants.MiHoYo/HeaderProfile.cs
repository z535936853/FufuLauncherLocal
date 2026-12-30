namespace FufuLauncher.Constants.MiHoYo;

public sealed record HeaderProfile(HeaderProfileKind Kind, string AppVersion, string UserAgent, string ClientType, string? GameBiz, string? AppId, string? Channel, string? Referer, string SaltType);
