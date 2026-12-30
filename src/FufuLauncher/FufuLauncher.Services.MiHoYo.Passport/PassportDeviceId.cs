using System;

namespace FufuLauncher.Services.MiHoYo.Passport;

public static class PassportDeviceId
{
	public static string Generate53()
	{
		return string.Create(53, "abcdefghijklmnopqrstuvwxyz0123456789", delegate(Span<char> span, string state)
		{
			for (int i = 0; i < span.Length; i++)
			{
				span[i] = state[Random.Shared.Next(state.Length)];
			}
		});
	}
}
