using System;
using System.Linq;
using FufuLauncher.Helpers;
using FufuLauncher.Models.MiHoYo;
using Microsoft.UI.Xaml.Data;

namespace FufuLauncher.Converters;

public class GachaUidDisplayConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, string language)
	{
		string text = value as string;
		bool flag = text == null;
		if (!flag)
		{
			int length = text.Length;
			bool flag2 = (uint)(length - 9) <= 1u;
			flag = !flag2;
		}
		if (flag || !text.All(char.IsAsciiDigit))
		{
			return value;
		}
		if (!ServerRegion.IsOversea(ServerRegion.Resolve(text)))
		{
			return GameRoleDisplay.Archive(text);
		}
		return text;
	}

	public object ConvertBack(object value, Type targetType, object parameter, string language)
	{
		throw new NotImplementedException();
	}
}
