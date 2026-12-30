using System;
using FufuLauncher.ViewModels;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Data;

namespace FufuLauncher.Helpers;

public class WindowModeEnumToBooleanConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, string language)
	{
		if (value is WindowModeType windowModeType && parameter is string value2 && Enum.TryParse<WindowModeType>(value2, ignoreCase: true, out var result))
		{
			return windowModeType == result;
		}
		return false;
	}

	public object ConvertBack(object value, Type targetType, object parameter, string language)
	{
		bool flag = default(bool);
		int num;
		if (value is bool)
		{
			flag = (bool)value;
			num = 1;
		}
		else
		{
			num = 0;
		}
		if (((uint)num & (flag ? 1u : 0u)) != 0 && parameter is string value2 && Enum.TryParse<WindowModeType>(value2, ignoreCase: true, out var result))
		{
			return result;
		}
		return DependencyProperty.UnsetValue;
	}
}
