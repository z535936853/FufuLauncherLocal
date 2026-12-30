using System.Collections.Generic;
using Microsoft.UI.Xaml.Media;

namespace FufuLauncher.Views;

public class MaterialItem
{
	public string? Name { get; set; }

	public ImageSource IconImage { get; set; }

	public string? DomainName { get; set; }

	public List<ImageSource> Materials { get; set; } = new List<ImageSource>();
}
