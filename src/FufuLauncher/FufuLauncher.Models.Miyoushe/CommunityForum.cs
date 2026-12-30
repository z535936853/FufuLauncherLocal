namespace FufuLauncher.Models.Miyoushe;

public sealed record CommunityForum(int Id, int GameId, string Name)
{
	public override string ToString()
	{
		return Name;
	}
}
