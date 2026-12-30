using System;
using Microsoft.UI.Xaml.Data;

namespace FufuLauncher.Views;

public class StringToInitialConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, string language)
	{
		if (value is string text && !string.IsNullOrEmpty(text))
		{
			return text.Substring(0, 1).ToUpper();
		}
		return "?";
	}

	public object ConvertBack(object value, Type targetType, object parameter, string language)
	{
		throw new NotImplementedException();
	}
}
