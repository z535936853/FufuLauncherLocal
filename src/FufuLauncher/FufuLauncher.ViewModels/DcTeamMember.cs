namespace FufuLauncher.ViewModels;

public sealed class DcTeamMember
{
	public string? Avatar { get; init; }

	public string Name { get; init; } = string.Empty;

	public int Star { get; init; }

	public string StarTag
	{
		get
		{
			if (Star != 5)
			{
				return "star4";
			}
			return "star5";
		}
	}
}
