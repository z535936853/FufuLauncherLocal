using System.Collections.Generic;

namespace FufuLauncher.Models;

public class GachaStatistic
{
	public string PoolName { get; set; }

	public int TotalCount { get; set; }

	public int FiveStarCount { get; set; }

	public int FourStarCount { get; set; }

	public int CurrentPity { get; set; }

	public int CurrentPity4 { get; set; }

	public List<FiveStarRecord> FiveStarRecords { get; set; } = new List<FiveStarRecord>();

	public List<FiveStarRecord> FourStarRecords { get; set; } = new List<FiveStarRecord>();
}
