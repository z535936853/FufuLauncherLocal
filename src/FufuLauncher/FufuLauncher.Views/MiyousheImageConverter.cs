using System;
using FufuLauncher.Services.Miyoushe;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Media.Imaging;

namespace FufuLauncher.Views;

public sealed class MiyousheImageConverter : IValueConverter
{
	public object? Convert(object value, Type targetType, object parameter, string language)
	{
		if (!(value is string value2) || !CommunityContent.TryWebUri(value2, out Uri uri))
		{
			return null;
		}
		return new BitmapImage(uri);
	}

	public object ConvertBack(object value, Type targetType, object parameter, string language)
	{
		throw new NotSupportedException();
	}
}
