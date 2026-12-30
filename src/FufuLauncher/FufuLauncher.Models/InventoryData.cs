using System.Collections.Generic;

namespace FufuLauncher.Models;

public class InventoryData
{
	public List<InventoryItemModel> Items { get; set; } = new List<InventoryItemModel>();

	public long LastUpdateTime { get; set; }
}
