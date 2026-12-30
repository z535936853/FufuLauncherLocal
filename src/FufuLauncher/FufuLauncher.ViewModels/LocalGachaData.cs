using System.Collections.Generic;
using FufuLauncher.Models;

namespace FufuLauncher.ViewModels;

public class LocalGachaData
{
	public string Url { get; set; }

	public List<GachaLogItem> CharacterLogs { get; set; } = new List<GachaLogItem>();

	public List<GachaLogItem> WeaponLogs { get; set; } = new List<GachaLogItem>();

	public List<GachaLogItem> StandardLogs { get; set; } = new List<GachaLogItem>();
}
