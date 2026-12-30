using System;
using Microsoft.UI.Xaml.Data;

namespace FufuLauncher.Converters;

public class RatingToStarsConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, string language)
	{
		if (value is double num)
		{
			int num2 = (int)num;
			bool num3 = num - (double)num2 >= 0.5;
			string text = new string('★', num2);
			if (num3)
			{
				text += "½";
			}
			return text;
		}
		return "—";
	}

	public object ConvertBack(object value, Type targetType, object parameter, string language)
	{
		throw new NotImplementedException();
	}
}
