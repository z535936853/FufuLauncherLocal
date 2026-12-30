using System;
using FufuLauncher.ViewModels;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Data;

namespace FufuLauncher.Helpers;

public class EnumToBooleanConverter : IValueConverter
{
	private static readonly Type[] _knownEnumTypes = new Type[2]
	{
		typeof(WindowBackdropType),
		typeof(NotificationPosition)
	};

	public object Convert(object value, Type targetType, object parameter, string language)
	{
		if (parameter is string value2 && value != null)
		{
			if (value.GetType().IsEnum)
			{
				try
				{
					return Enum.Parse(value.GetType(), value2).Equals(value);
				}
				catch
				{
					return false;
				}
			}
			if (value is int num)
			{
				Type[] knownEnumTypes = _knownEnumTypes;
				for (int i = 0; i < knownEnumTypes.Length; i++)
				{
					if (Enum.TryParse(knownEnumTypes[i], value2, out object result))
					{
						return (int)result == num;
					}
				}
				return false;
			}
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
		if (((uint)num & (flag ? 1u : 0u)) != 0 && parameter is string value2)
		{
			try
			{
				if (targetType.IsEnum)
				{
					return Enum.Parse(targetType, value2);
				}
				if (targetType == typeof(int) || targetType == typeof(object))
				{
					Type[] knownEnumTypes = _knownEnumTypes;
					for (int i = 0; i < knownEnumTypes.Length; i++)
					{
						if (Enum.TryParse(knownEnumTypes[i], value2, out object result))
						{
							return (int)result;
						}
					}
				}
			}
			catch
			{
				return DependencyProperty.UnsetValue;
			}
		}
		return DependencyProperty.UnsetValue;
	}
}
