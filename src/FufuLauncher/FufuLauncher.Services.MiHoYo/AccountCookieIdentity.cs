using System;
using System.Collections.Generic;
using System.Linq;

namespace FufuLauncher.Services.MiHoYo;

internal static class AccountCookieIdentity
{
	internal static string? GetUid(IEnumerable<KeyValuePair<string, string>> cookies)
	{
		string[] array = (from cookie in cookies.Where<KeyValuePair<string, string>>(delegate(KeyValuePair<string, string> cookie)
			{
				switch (cookie.Key)
				{
				case "stuid":
				case "account_id_v2":
				case "account_id":
				case "ltuid_v2":
				case "ltuid":
					return true;
				default:
					return false;
				}
			})
			select cookie.Value into value
			where !string.IsNullOrWhiteSpace(value)
			select value).Distinct<string>(StringComparer.Ordinal).Take(2).ToArray();
		if (array.Length != 1)
		{
			return null;
		}
		return array[0];
	}
}
