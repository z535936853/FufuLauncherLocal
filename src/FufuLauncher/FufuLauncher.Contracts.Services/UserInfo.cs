using System.Collections.Generic;

namespace FufuLauncher.Contracts.Services;

public record UserInfo(string uid, string nickname, string introduce, string avatar_url, int gender, string ip_region, Dictionary<string, string> achieve, string? pendant = null);
