using System.Net;

namespace FufuLauncher.Services.Mcp;

internal sealed record McpIpRule(IPAddress Network, int PrefixLength)
{
	public bool Matches(IPAddress address)
	{
		if (address.IsIPv4MappedToIPv6)
		{
			address = address.MapToIPv4();
		}
		if (address.AddressFamily != Network.AddressFamily)
		{
			return false;
		}
		byte[] addressBytes = address.GetAddressBytes();
		byte[] addressBytes2 = Network.GetAddressBytes();
		int num = PrefixLength / 8;
		int num2 = PrefixLength % 8;
		for (int i = 0; i < num; i++)
		{
			if (addressBytes[i] != addressBytes2[i])
			{
				return false;
			}
		}
		if (num2 == 0)
		{
			return true;
		}
		byte b = (byte)(255 << 8 - num2);
		return (addressBytes[num] & b) == (addressBytes2[num] & b);
	}
}
