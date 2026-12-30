using System.Collections.Generic;

namespace FufuLauncher.Models.MiHoYo.Identity;

public sealed record AccountContext(string AccountId, ServerType ServerType, IReadOnlyDictionary<string, string> Cookies, AccountIdentity Identity, DeviceIdentity Device, UserAgent UserAgent)
{
	public string Stuid => Identity.Stuid;

	public string Mid => Identity.Mid;

	public string? Stoken => Cookies.GetValueOrDefault("stoken") ?? Cookies.GetValueOrDefault("stoken_v2");
}
