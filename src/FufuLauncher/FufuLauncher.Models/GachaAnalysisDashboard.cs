using System.Collections.ObjectModel;
using FufuLauncher.Helpers;

namespace FufuLauncher.Models;

public class GachaAnalysisDashboard
{
	public ObservableCollection<GachaKpiItem> KpiItems { get; set; } = new ObservableCollection<GachaKpiItem>();

	public ObservableCollection<GachaChartPoint> PoolDistribution { get; set; } = new ObservableCollection<GachaChartPoint>();

	public ObservableCollection<GachaChartPoint> RarityDistribution { get; set; } = new ObservableCollection<GachaChartPoint>();

	public ObservableCollection<GachaPieSlice> PoolPieSlices { get; set; } = new ObservableCollection<GachaPieSlice>();

	public ObservableCollection<GachaPieSlice> RarityPieSlices { get; set; } = new ObservableCollection<GachaPieSlice>();

	public ObservableCollection<GachaChartPoint> RecentFiveStarPities { get; set; } = new ObservableCollection<GachaChartPoint>();

	public ObservableCollection<GachaChartPoint> FourStarTopItems { get; set; } = new ObservableCollection<GachaChartPoint>();

	public ObservableCollection<GachaChartPoint> PityBuckets { get; set; } = new ObservableCollection<GachaChartPoint>();

	public ObservableCollection<GachaChartPoint> MonthlyPulls { get; set; } = new ObservableCollection<GachaChartPoint>();

	public int TenPullCount { get; set; }

	public int TenPullGoldCount { get; set; }

	public string TenPullGoldRateText { get; set; } = "0%";

	public int SinglePullCount { get; set; }

	public int SinglePullGoldCount { get; set; }

	public string SinglePullGoldRateText { get; set; } = "0%";

	public double AverageFiveStarCharacterPulls { get; set; }

	public string AverageFiveStarCharacterPullsText { get; set; } = "0";

	public int AverageFiveStarCharacterPrimogems { get; set; }

	public string AverageFiveStarCharacterPrimogemsText { get; set; } = "0";

	public string AverageFiveStarPullsText { get; set; } = "0";

	public string CurrentDeepestPityText { get; set; } = "Gacha_ZeroPulls".GetLocalized();

	public string CurrentDeepestPityHint { get; set; } = "Gacha_No5StarPity".GetLocalized();

	public string BestFiveStarPityText { get; set; } = "Gacha_ZeroPulls".GetLocalized();

	public string BestFiveStarPityHint { get; set; } = "Gacha_No5StarRecord".GetLocalized();

	public string WorstFiveStarPityText { get; set; } = "Gacha_ZeroPulls".GetLocalized();

	public string WorstFiveStarPityHint { get; set; } = "Gacha_No5StarRecord".GetLocalized();

	public string ActiveMonthCountText { get; set; } = "0";

	public string MonthlyAveragePullsText { get; set; } = "0";

	public string BusiestMonthText { get; set; } = "Status_None".GetLocalized();

	public string BusiestMonthPullsText { get; set; } = "Gacha_ZeroPulls".GetLocalized();

	public string DateRangeText { get; set; } = "Gacha_NoRecords".GetLocalized();

	public static GachaAnalysisDashboard Empty()
	{
		return new GachaAnalysisDashboard
		{
			KpiItems = 
			{
				new GachaKpiItem
				{
					Glyph = "\ue8ef",
					Label = "Gacha_TotalPulls".GetLocalized(),
					Value = "0",
					Hint = "Gacha_NoWishRecord".GetLocalized()
				},
				new GachaKpiItem
				{
					Glyph = "\ue8c7",
					Label = "Gacha_PrimogemEstimate".GetLocalized(),
					Value = "0",
					Hint = "Gacha_PerPull".GetLocalized()
				},
				new GachaKpiItem
				{
					Glyph = "\ue735",
					Label = "Gacha_5StarDrop".GetLocalized(),
					Value = "0",
					Hint = "0%"
				},
				new GachaKpiItem
				{
					Glyph = "\ue734",
					Label = "Gacha_4StarDrop".GetLocalized(),
					Value = "0",
					Hint = "0%"
				},
				new GachaKpiItem
				{
					Glyph = "\ue7c1",
					Label = "Gacha_Avg5StarCharCost".GetLocalized(),
					Value = "Gacha_ZeroPulls".GetLocalized(),
					Hint = "Gacha_No5StarChar".GetLocalized()
				},
				new GachaKpiItem
				{
					Glyph = "\ue7c1",
					Label = "Gacha_Avg5StarPulls".GetLocalized(),
					Value = "Gacha_ZeroPulls".GetLocalized(),
					Hint = "Gacha_No5StarRecord".GetLocalized()
				},
				new GachaKpiItem
				{
					Glyph = "\ue8a5",
					Label = "Gacha_DeepestPity".GetLocalized(),
					Value = "Gacha_ZeroPulls".GetLocalized(),
					Hint = "Gacha_No5StarPity".GetLocalized()
				},
				new GachaKpiItem
				{
					Glyph = "\ue74c",
					Label = "Gacha_Best5Star".GetLocalized(),
					Value = "Gacha_ZeroPulls".GetLocalized(),
					Hint = "Gacha_No5StarRecord".GetLocalized()
				},
				new GachaKpiItem
				{
					Glyph = "\ue7ba",
					Label = "Gacha_Worst5Star".GetLocalized(),
					Value = "Gacha_ZeroPulls".GetLocalized(),
					Hint = "Gacha_No5StarRecord".GetLocalized()
				},
				new GachaKpiItem
				{
					Glyph = "\ue787",
					Label = "Gacha_ActiveMonths".GetLocalized(),
					Value = "0",
					Hint = "Gacha_MonthlyAvg0".GetLocalized()
				}
			}
		};
	}
}
