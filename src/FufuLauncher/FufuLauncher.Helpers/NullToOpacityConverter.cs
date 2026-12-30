using System;
using Microsoft.UI.Xaml.Data;

namespace FufuLauncher.Helpers;

public class NullToOpacityConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, string language)
	{
		return (value == null) ? 0.0 : 1.0;
	}

	public object ConvertBack(object value, Type targetType, object parameter, string language)
	{
		throw new NotImplementedException();
	}
}
