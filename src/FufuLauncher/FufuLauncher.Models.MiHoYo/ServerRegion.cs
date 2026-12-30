using System;

namespace FufuLauncher.Models.MiHoYo;

public static class ServerRegion
{
	public const string CnGf01 = "cn_gf01";

	public const string CnQd01 = "cn_qd01";

	public const string OsUsa = "os_usa";

	public const string OsEuro = "os_euro";

	public const string OsAsia = "os_asia";

	public const string OsCht = "os_cht";

	public static string Resolve(string uid)
	{
		if (string.IsNullOrEmpty(uid) || uid.Length < 9)
		{
			return "cn_gf01";
		}
		ReadOnlySpan<char> readOnlySpan = uid.AsSpan();
		switch (readOnlySpan[readOnlySpan.Length - 9])
		{
		case '1':
		case '2':
		case '3':
		case '4':
			return "cn_gf01";
		case '5':
			return "cn_qd01";
		case '6':
			return "os_usa";
		case '7':
			return "os_euro";
		case '8':
			return "os_asia";
		case '9':
			return "os_cht";
		default:
			return "cn_gf01";
		}
	}

	public static bool IsOversea(string server)
	{
		return server.StartsWith("os_", StringComparison.OrdinalIgnoreCase);
	}
}
