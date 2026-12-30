namespace FufuLauncher.ViewModels;

public sealed class DcRankRow
{
	public int Position { get; init; }

	public string PositionText => Position.ToString();

	public string Name { get; init; } = string.Empty;

	public string? Avatar { get; init; }

	public int Star { get; init; }

	public double UseRate { get; init; }

	public string UseRateText { get; init; } = string.Empty;

	public string OwnRateText { get; init; } = string.Empty;

	public string FieldShareText { get; init; } = string.Empty;

	public string ConstellationText { get; init; } = string.Empty;

	public string ClearTimeText { get; init; } = string.Empty;

	public bool HasClearTime { get; init; }

	public string ChangeText { get; init; } = string.Empty;

	public string ChangeGlyph { get; init; } = "";

	public string ChangeTag { get; init; } = "flat";

	public bool HasChange { get; init; }

	public string TierText { get; init; } = string.Empty;

	public string TierTag { get; init; } = "f";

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
