using System;
using System.Text.Json.Serialization;

namespace FufuLauncher.Models;

public class CheckinResignInfo
{
	[JsonPropertyName("resign_cnt_daily")]
	public int ResignCountDaily { get; set; }

	[JsonPropertyName("resign_cnt_monthly")]
	public int ResignCountMonthly { get; set; }

	[JsonPropertyName("resign_limit_daily")]
	public int ResignLimitDaily { get; set; }

	[JsonPropertyName("resign_limit_monthly")]
	public int ResignLimitMonthly { get; set; }

	[JsonPropertyName("sign_cnt_missed")]
	public int SignCountMissed { get; set; }

	[JsonPropertyName("coin_cnt")]
	public int CoinCount { get; set; }

	[JsonPropertyName("coin_cost")]
	public int CoinCost { get; set; }

	[JsonPropertyName("rule")]
	public string Rule { get; set; } = "";

	[JsonPropertyName("signed")]
	public bool Signed { get; set; }

	[JsonPropertyName("sign_days")]
	public int SignDays { get; set; }

	[JsonPropertyName("cost")]
	public int Cost { get; set; }

	[JsonPropertyName("month_quality_cnt")]
	public int MonthQualityCount { get; set; }

	[JsonPropertyName("quality_cnt")]
	public int QualityCount { get; set; }

	public int RemainingMonthly => Math.Max(0, ResignLimitMonthly - ResignCountMonthly);
}
