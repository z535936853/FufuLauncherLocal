using System;
using Microsoft.UI.Xaml.Data;

namespace FufuLauncher.Converters;

public class TotalToPrimogemsConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, string language)
	{
		if (value == null)
		{
			return "0";
		}
		int result = 0;
		if (value is int num)
		{
			result = num;
		}
		else if (value is string s)
		{
			int.TryParse(s, out result);
		}
		return (result * 160).ToString();
	}

	public object ConvertBack(object value, Type targetType, object parameter, string language)
	{
		throw new NotImplementedException();
	}
}
