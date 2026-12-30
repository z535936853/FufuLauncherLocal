using System;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;

namespace FufuLauncher.Helpers;

public static class EndpointImage
{
	public static ImageSource Create(string url)
	{
		return new BitmapImage(new Uri(url));
	}
}
