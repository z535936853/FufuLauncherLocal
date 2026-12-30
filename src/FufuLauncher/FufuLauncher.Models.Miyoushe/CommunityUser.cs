using System;
using System.Linq;
using System.Text.Json;

namespace FufuLauncher.Models.Miyoushe;

public static class CommunityUser
{
	public static bool IsValidId(string id)
	{
		int length = id.Length;
		if (length > 0 && length <= 20 && id.All(char.IsAsciiDigit))
		{
			return id.Any((char c) => c != '0');
		}
		return false;
	}

	internal static string AvatarUrl(JsonElement user)
	{
		string[] array = new string[3]
		{
			user.Text("avatar_url"),
			user.Text("avatar"),
			user.Get("avatar").Text("url")
		};
		for (int i = 0; i < array.Length; i++)
		{
			string text = array[i].Trim();
			if (text.StartsWith("//", StringComparison.Ordinal))
			{
				text = "https:" + text;
			}
			Uri result;
			bool flag = Uri.TryCreate(text, UriKind.Absolute, out result);
			if (flag)
			{
				string scheme = result.Scheme;
				bool flag2 = ((scheme == "https" || scheme == "http") ? true : false);
				flag = flag2;
			}
			if (flag && result.UserInfo.Length == 0)
			{
				return result.AbsoluteUri;
			}
		}
		return "";
	}
}
