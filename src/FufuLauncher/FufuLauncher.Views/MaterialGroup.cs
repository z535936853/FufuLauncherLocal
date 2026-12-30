using System.Collections.ObjectModel;

namespace FufuLauncher.Views;

public class MaterialGroup
{
	public string CategoryName { get; set; }

	public ObservableCollection<MaterialItem> Items { get; set; } = new ObservableCollection<MaterialItem>();
}
