using System;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Data;

namespace FufuLauncher.Helpers;

public class IntToGridLengthConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, string language)
	{
		if (value is int num)
		{
			return new GridLength(num, GridUnitType.Star);
		}
		if (value is double value2)
		{
			return new GridLength(value2, GridUnitType.Star);
		}
		return new GridLength(1.0, GridUnitType.Star);
	}

	public object ConvertBack(object value, Type targetType, object parameter, string language)
	{
		throw new NotImplementedException();
	}
}
