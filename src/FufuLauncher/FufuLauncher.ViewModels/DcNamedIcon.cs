namespace FufuLauncher.ViewModels;

public sealed class DcNamedIcon
{
	public string Name { get; init; } = string.Empty;

	public string? Icon { get; init; }

	public int Star { get; init; } = 5;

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

	public bool HasIcon => !string.IsNullOrEmpty(Icon);
}
