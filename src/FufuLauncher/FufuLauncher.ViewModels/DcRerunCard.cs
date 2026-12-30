using System.Collections.Generic;

namespace FufuLauncher.ViewModels;

public sealed class DcRerunCard
{
	public string Name { get; init; } = string.Empty;

	public string? Avatar { get; init; }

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

	public string DaysText { get; init; } = string.Empty;

	public string DaysCaption { get; init; } = string.Empty;

	public string AvgDaysText { get; init; } = string.Empty;

	public string UpTimesText { get; init; } = string.Empty;

	public string MaxGapText { get; init; } = string.Empty;

	public string MinGapText { get; init; } = string.Empty;

	public string UrgencyText { get; init; } = string.Empty;

	public string UrgencyTag { get; init; } = "flat";

	public string ForecastText { get; init; } = string.Empty;

	public double ProgressValue { get; init; }

	public List<string> History { get; init; } = new List<string>();

	public bool HasHistory => History.Count > 0;

	public string HistoryText => string.Join(" · ", History);

	public double SortUrgency { get; init; }

	public double SortDays { get; init; }

	public double SortInterval { get; init; }
}
