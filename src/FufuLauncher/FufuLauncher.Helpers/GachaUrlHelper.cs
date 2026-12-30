using System;
using System.Collections.Specialized;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using FufuLauncher.Constants;

namespace FufuLauncher.Helpers;

public static class GachaUrlHelper
{
	internal static readonly Regex UrlPattern = new Regex("https://[^\\x00-\\x20\\x7f-\\xff\"'<>\\\\]+", RegexOptions.CultureInvariant, TimeSpan.FromSeconds(1.0));

	public static GachaLink? Parse(string? text)
	{
		if (string.IsNullOrWhiteSpace(text))
		{
			return null;
		}
		foreach (Match item in UrlPattern.Matches(text))
		{
			GachaLink gachaLink = ParseUrl(item.Value);
			if (gachaLink != null)
			{
				return gachaLink;
			}
		}
		return null;
	}

	private static GachaLink? ParseUrl(string url)
	{
		if (!Uri.TryCreate(url, UriKind.Absolute, out Uri result) || result.Scheme != Uri.UriSchemeHttps || !result.IsDefaultPort || result.UserInfo.Length != 0)
		{
			return null;
		}
		string item = result.Host.ToLowerInvariant();
		bool flag = ApiEndpoints.GachaOverseaHosts.Contains(item);
		bool num = ApiEndpoints.GachaApiHosts.Contains(item);
		bool flag2 = ApiEndpoints.GachaPageHosts.Contains(item);
		string value;
		if (num && result.AbsolutePath.EndsWith("/gacha_info/api/getGachaLog", StringComparison.Ordinal))
		{
			value = result.GetLeftPart(UriPartial.Path);
		}
		else
		{
			if (!flag2 || !result.AbsolutePath.Contains("e20190909gacha-v", StringComparison.Ordinal) || !result.AbsolutePath.EndsWith("/index.html", StringComparison.Ordinal))
			{
				return null;
			}
			value = (flag ? "https://hk4e-api-os.hoyoverse.com/gacha_info/api/getGachaLog" : "https://public-operation-hk4e.mihoyo.com/gacha_info/api/getGachaLog");
		}
		NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(result.Query);
		string text = nameValueCollection["authkey"];
		string[]? values = nameValueCollection.GetValues("authkey");
		if (values == null || values.Length != 1 || string.IsNullOrWhiteSpace(text) || text.Any(char.IsControl))
		{
			return null;
		}
		string text2 = nameValueCollection["region"];
		if (!string.IsNullOrEmpty(text2))
		{
			string[]? values2 = nameValueCollection.GetValues("region");
			bool flag3 = values2 == null || values2.Length != 1;
			if (!flag3)
			{
				bool flag4;
				switch (text2)
				{
				case "cn_gf01":
				case "cn_qd01":
				case "os_usa":
				case "os_euro":
				case "os_asia":
				case "os_cht":
					flag4 = true;
					break;
				default:
					flag4 = false;
					break;
				}
				flag3 = !flag4;
			}
			if (flag3)
			{
				return null;
			}
			if (flag != text2.StartsWith("os_", StringComparison.Ordinal))
			{
				return null;
			}
		}
		string text3 = nameValueCollection["authkey_ver"] ?? "1";
		string text4 = nameValueCollection["sign_type"] ?? "2";
		if (!int.TryParse(text3, out var result2) || result2 <= 0 || !int.TryParse(text4, out var result3) || result3 <= 0)
		{
			return null;
		}
		NameValueCollection nameValueCollection2 = HttpUtility.ParseQueryString(string.Empty);
		nameValueCollection2["authkey"] = text;
		nameValueCollection2["authkey_ver"] = text3;
		nameValueCollection2["sign_type"] = text4;
		nameValueCollection2["lang"] = nameValueCollection["lang"] ?? "zh-cn";
		if (!string.IsNullOrEmpty(text2))
		{
			nameValueCollection2["region"] = text2;
		}
		DateTimeOffset? createdAt = null;
		if (long.TryParse(nameValueCollection["timestamp"], NumberStyles.None, CultureInfo.InvariantCulture, out var result4) && result4 > 0 && result4 <= 253402300799L)
		{
			createdAt = DateTimeOffset.FromUnixTimeSeconds(result4);
		}
		return new GachaLink
		{
			ApiUrl = $"{value}?{nameValueCollection2}",
			Region = text2,
			CreatedAt = createdAt
		};
	}
}
