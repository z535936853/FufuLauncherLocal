using System;
using FufuLauncher.ViewModels;
using Microsoft.UI.Xaml.Data;

namespace FufuLauncher.Helpers;

public class LanguageEnumToBooleanConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, string language)
	{
		if (value == null || parameter == null)
		{
			return false;
		}
		try
		{
			int num = (int)value;
			int num2 = System.Convert.ToInt32(parameter);
			return num == num2;
		}
		catch
		{
			return false;
		}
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
		if (((uint)num & (flag ? 1u : 0u)) != 0)
		{
			try
			{
				return (AppLanguage)System.Convert.ToInt32(parameter);
			}
			catch
			{
				return AppLanguage.Default;
			}
		}
		return null;
	}
}
