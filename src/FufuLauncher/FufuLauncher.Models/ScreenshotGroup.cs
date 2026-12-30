using System.Collections.ObjectModel;

namespace FufuLauncher.Models;

public class ScreenshotGroup
{
	public string DateKey { get; set; }

	public ObservableCollection<ScreenshotItem> Items { get; set; } = new ObservableCollection<ScreenshotItem>();
}
