namespace FufuLauncher.Models.Miyoushe;

public sealed record MiyousheShopTarget(string Label, string Uid, string Region, string GameBiz, long AddressId)
{
	public override string ToString()
	{
		return Label;
	}
}
