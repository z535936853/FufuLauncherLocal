using System;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Data;

namespace FufuLauncher.Helpers;

public class IntInverseToGridLengthConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, string language)
	{
		double num = 0.0;
		if (value is int num2)
		{
			num = num2;
		}
		if (value is double num3)
		{
			num = num3;
		}
		double num4 = 100.0 - num;
		if (num4 < 0.0)
		{
			num4 = 0.0;
		}
		return new GridLength(num4, GridUnitType.Star);
	}

	public object ConvertBack(object value, Type targetType, object parameter, string language)
	{
		throw new NotImplementedException();
	}
}
