using Microsoft.UI.Xaml;

namespace FufuLauncher.Models;

public sealed class HutaoUidRankDisplayItem
{
	public string RoleTitle { get; init; } = string.Empty;

	public string DamageLabel { get; init; } = string.Empty;

	public string DamageText { get; init; } = "-";

	public string TakeDamageLabel { get; init; } = string.Empty;

	public string TakeDamageText { get; init; } = "-";

	public bool HasRankData { get; init; }

	public string NoRecordHintText { get; init; } = string.Empty;

	public Visibility RankGridVisibility
	{
		get
		{
			if (!HasRankData)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public Visibility NoRecordVisibility
	{
		get
		{
			if (!HasRankData)
			{
				return Visibility.Visible;
			}
			return Visibility.Collapsed;
		}
	}
}
