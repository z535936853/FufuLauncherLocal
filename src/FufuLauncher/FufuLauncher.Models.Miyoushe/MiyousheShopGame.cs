namespace FufuLauncher.Models.Miyoushe;

public sealed record MiyousheShopGame(string Key, string Name)
{
	public override string ToString()
	{
		return Name;
	}
}
