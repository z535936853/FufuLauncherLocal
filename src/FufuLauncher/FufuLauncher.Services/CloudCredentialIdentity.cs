using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using FufuLauncher.Services.MiHoYo;

namespace FufuLauncher.Services;

public static class CloudCredentialIdentity
{
	public static string CreateProfileName(string accountUid)
	{
		return "CloudCredential_" + Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(accountUid)).AsSpan(0, 16));
	}

	public static string? GetAccountUid(IEnumerable<KeyValuePair<string, string>> cookies)
	{
		return AccountCookieIdentity.GetUid(cookies);
	}
}
