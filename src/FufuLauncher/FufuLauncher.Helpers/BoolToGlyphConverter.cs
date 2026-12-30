using System;
using Microsoft.UI.Xaml.Data;

namespace FufuLauncher.Helpers;

public class BoolToGlyphConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, string language)
	{
		if (!(bool)value)
		{
			return "\ue70e";
		}
		return "\ue70d";
	}

	public object ConvertBack(object value, Type targetType, object parameter, string language)
	{
		throw new NotImplementedException();
	}
}
