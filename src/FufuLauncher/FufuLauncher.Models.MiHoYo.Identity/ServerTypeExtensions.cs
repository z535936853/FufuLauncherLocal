using System;

namespace FufuLauncher.Models.MiHoYo.Identity;

public static class ServerTypeExtensions
{
	public static string ToWire(this ServerType s)
	{
		return s switch
		{
			ServerType.Cn => "cn", 
			ServerType.Os => "os", 
			_ => throw new ArgumentOutOfRangeException("s", s, null), 
		};
	}

	public static ServerType ParseServerType(string? raw)
	{
		if (!string.Equals(raw, "os", StringComparison.OrdinalIgnoreCase))
		{
			return ServerType.Cn;
		}
		return ServerType.Os;
	}
}
