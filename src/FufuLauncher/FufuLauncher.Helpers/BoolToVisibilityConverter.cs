using System;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Data;

namespace FufuLauncher.Helpers;

public class BoolToVisibilityConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, string language)
	{
		if (value is bool flag)
		{
			string text = parameter?.ToString().ToLower();
			bool flag2 = ((text == "inverse" || text == "true") ? true : false);
			bool flag3 = flag2;
			return (!(flag ^ flag3)) ? Visibility.Collapsed : Visibility.Visible;
		}
		return Visibility.Collapsed;
	}

	public object ConvertBack(object value, Type targetType, object parameter, string language)
	{
		if (value is Visibility visibility)
		{
			string text = parameter?.ToString().ToLower();
			bool flag = ((text == "inverse" || text == "true") ? true : false);
			bool flag2 = flag;
			return (visibility == Visibility.Visible) ^ flag2;
		}
		return false;
	}
}
