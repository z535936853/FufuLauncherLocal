using System;
using Microsoft.UI.Xaml.Data;

namespace FufuLauncher.Helpers;

public class StringFormatConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, string language)
	{
		if (value == null)
		{
			return "";
		}
		string text = parameter as string;
		if (string.IsNullOrEmpty(text))
		{
			return value.ToString();
		}
		return string.Format(text, value);
	}

	public object ConvertBack(object value, Type targetType, object parameter, string language)
	{
		throw new NotImplementedException();
	}
}
