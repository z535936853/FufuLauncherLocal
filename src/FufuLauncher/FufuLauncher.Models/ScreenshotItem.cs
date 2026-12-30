using System;
using Microsoft.UI.Xaml.Media.Imaging;

namespace FufuLauncher.Models;

public class ScreenshotItem
{
	public string FilePath { get; set; }

	public string FileName { get; set; }

	public DateTime CreationTime { get; set; }

	public BitmapImage ImageSource { get; set; }

	public string SourceLabel { get; set; } = "";
}
