namespace FufuLauncher.Models.Miyoushe;

public sealed record CommunityGame(int Id, string Name, string Slug)
{
	public override string ToString()
	{
		return Name;
	}
}
