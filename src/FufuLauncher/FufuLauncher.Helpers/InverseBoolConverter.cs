using System;
using Microsoft.UI.Xaml.Data;

namespace FufuLauncher.Helpers;

public class InverseBoolConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, string language)
	{
		return value is bool flag && !flag;
	}

	public object ConvertBack(object value, Type targetType, object parameter, string language)
	{
		return value is bool flag && !flag;
	}
}
