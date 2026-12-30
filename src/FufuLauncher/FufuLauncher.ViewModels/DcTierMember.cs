namespace FufuLauncher.ViewModels;

public sealed class DcTierMember
{
	public string Name { get; init; } = string.Empty;

	public string? Avatar { get; init; }

	public int Star { get; init; }

	public string UseRateText { get; init; } = string.Empty;

	public string DetailText { get; init; } = string.Empty;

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
