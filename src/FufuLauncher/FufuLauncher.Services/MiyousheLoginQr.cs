using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;

namespace FufuLauncher.Services;

internal sealed record MiyousheLoginQr(string Ticket, string TokenTypes, string? GameBiz, int AppId, long? ExpiresAt)
{
	internal string TargetKey => GameBiz switch
	{
		"hk4e_cn" => "MiyousheQr_Genshin", 
		"hkrpg_cn" => "MiyousheQr_StarRail", 
		"nap_cn" => "MiyousheQr_Zzz", 
		"bh3_cn" => "MiyousheQr_Honkai3", 
		"hyg_cn" => "MiyousheQr_PetitPlanet", 
		_ => "MiyousheQr_Passport", 
	};

	internal bool IsExpired
	{
		get
		{
			if (ExpiresAt.HasValue)
			{
				return ExpiresAt.Value <= DateTimeOffset.UtcNow.ToUnixTimeSeconds();
			}
			return false;
		}
	}

	internal static bool TryParse(string text, out MiyousheLoginQr? qr)
	{
		qr = null;
		if (text.Length > 4096 || text.Any(char.IsControl) || !Uri.TryCreate(text, UriKind.Absolute, out Uri result) || result.Scheme != "https" || !result.IsDefaultPort || result.UserInfo.Length != 0 || !result.Host.Equals("user.mihoyo.com", StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.Ordinal);
		string[] array = result.Query.TrimStart('?').Split('&', StringSplitOptions.RemoveEmptyEntries);
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split('=', 2);
			string key = Uri.UnescapeDataString(array2[0]);
			string text2 = ((array2.Length == 2) ? Uri.UnescapeDataString(array2[1]) : "");
			if (text2.Any(char.IsControl) || !dictionary.TryAdd(key, text2))
			{
				return false;
			}
		}
		long? expiresAt = null;
		if (dictionary.TryGetValue("expire", out var value))
		{
			if (!long.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out var result2))
			{
				return false;
			}
			expiresAt = result2;
		}
		if (result.AbsolutePath == "/login-platform/mobile.html")
		{
			if (!dictionary.TryGetValue("tk", out var value2) || !IsTicket(value2) || !dictionary.TryGetValue("token_types", out var value3) || value3.Length > 32 || value3.Split(',').Any(delegate(string t)
			{
				bool flag = t.Length != 1;
				if (!flag)
				{
					char c = t[0];
					bool flag2 = ((c < '1' || c > '9') ? true : false);
					flag = flag2;
				}
				return flag;
			}))
			{
				return false;
			}
			qr = new MiyousheLoginQr(value2, value3, null, 0, expiresAt);
			return true;
		}
		if (result.AbsolutePath != "/qr_code_in_game.html" || !dictionary.TryGetValue("ticket", out var value4) || !IsTicket(value4) || !dictionary.TryGetValue("app_id", out var value5) || !int.TryParse(value5, out var result3) || !dictionary.TryGetValue("biz_key", out var value6))
		{
			return false;
		}
		int num = value6 switch
		{
			"bh3_cn" => 1, 
			"hk4e_cn" => 4, 
			"hkrpg_cn" => 8, 
			"nap_cn" => 12, 
			"hyg_cn" => 13, 
			_ => 0, 
		};
		if (num == 0 || result3 != num)
		{
			return false;
		}
		qr = new MiyousheLoginQr(value4, "", value6, result3, expiresAt);
		return true;
	}

	private static bool IsTicket(string ticket)
	{
		int length = ticket.Length;
		if (length >= 8 && length <= 256)
		{
			return ticket.All(delegate(char c)
			{
				bool flag = char.IsAsciiLetterOrDigit(c);
				if (!flag)
				{
					bool flag2 = ((c == '-' || c == '_') ? true : false);
					flag = flag2;
				}
				return flag;
			});
		}
		return false;
	}

	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		builder.Append("Ticket = ");
		builder.Append((object?)Ticket);
		builder.Append(", TokenTypes = ");
		builder.Append((object?)TokenTypes);
		builder.Append(", GameBiz = ");
		builder.Append((object?)GameBiz);
		builder.Append(", AppId = ");
		builder.Append(AppId.ToString());
		builder.Append(", ExpiresAt = ");
		builder.Append(ExpiresAt.ToString());
		return true;
	}
}
