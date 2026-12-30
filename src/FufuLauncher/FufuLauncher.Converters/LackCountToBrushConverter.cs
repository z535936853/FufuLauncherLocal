using System;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Media;
using Windows.UI;

namespace FufuLauncher.Converters;

public class LackCountToBrushConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, string language)
	{
		if (value is int num && num > 0)
		{
			return new SolidColorBrush(Color.FromArgb(byte.MaxValue, byte.MaxValue, 150, 100));
		}
		return new SolidColorBrush(Color.FromArgb(byte.MaxValue, 150, byte.MaxValue, 150));
	}

	public object ConvertBack(object value, Type targetType, object parameter, string language)
	{
		throw new NotImplementedException();
	}
}
