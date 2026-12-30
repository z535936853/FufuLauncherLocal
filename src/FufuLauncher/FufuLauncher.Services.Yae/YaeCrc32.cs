using System;

namespace FufuLauncher.Services.Yae;

public static class YaeCrc32
{
	private const uint Polynomial = 3988292384u;

	private static readonly uint[] Table;

	static YaeCrc32()
	{
		Table = new uint[256];
		for (uint num = 0u; num < Table.Length; num++)
		{
			uint num2 = num;
			for (int i = 0; i < 8; i++)
			{
				num2 = (num2 >> 1) ^ (uint)((int)(num2 & 1) * -306674912);
			}
			Table[num] = num2;
		}
	}

	public static uint Compute(ReadOnlySpan<byte> buffer)
	{
		uint num = uint.MaxValue;
		ReadOnlySpan<byte> readOnlySpan = buffer;
		for (int i = 0; i < readOnlySpan.Length; i++)
		{
			byte b = readOnlySpan[i];
			num = (num >> 8) ^ Table[(b ^ num) & 0xFF];
		}
		return ~num;
	}
}
