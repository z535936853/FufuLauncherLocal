using System;
using Microsoft.UI;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Media;

namespace FufuLauncher.Converters;

public class CountToColorConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, string language)
	{
		int result = 0;
		if (value is int num)
		{
			result = num;
		}
		else if (value is string s)
		{
			int.TryParse(s, out result);
		}
		if (result <= 30)
		{
			return new SolidColorBrush(Colors.LimeGreen);
		}
		if (result <= 60)
		{
			return new SolidColorBrush(Colors.Orange);
		}
		return new SolidColorBrush(Colors.Red);
	}

	public object ConvertBack(object value, Type targetType, object parameter, string language)
	{
		throw new NotImplementedException();
	}
}
