using System;
using Microsoft.UI.Xaml.Data;

namespace FufuLauncher.Converters;

public class BoolInverterConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, string language)
	{
		if (value is bool flag)
		{
			return !flag;
		}
		return true;
	}

	public object ConvertBack(object value, Type targetType, object parameter, string language)
	{
		if (value is bool flag)
		{
			return !flag;
		}
		return true;
	}
}
