using System;
using System.Collections.Generic;
using Microsoft.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Media;
using Windows.UI;

namespace FufuLauncher.Views;

public class DataCenterBrushConverter : IValueConverter
{
	private static readonly Dictionary<string, Brush> Cache = new Dictionary<string, Brush>(StringComparer.OrdinalIgnoreCase);

	private static readonly Dictionary<string, uint> Palette = new Dictionary<string, uint>(StringComparer.OrdinalIgnoreCase)
	{
		["up"] = 4281319275u,
		["down"] = 4292959330u,
		["flat"] = 4287468704u,
		["muted"] = 4287468704u,
		["s1"] = 4294929259u,
		["s"] = 4294942533u,
		["a"] = 4292913431u,
		["b"] = 4283280375u,
		["f"] = 4287468704u,
		["star5"] = 4294947131u,
		["star4"] = 4289627360u,
		["overdue"] = 4292959330u,
		["due"] = 4294942533u,
		["soon"] = 4283280375u,
		["fresh"] = 4287468704u
	};

	public object Convert(object value, Type targetType, object parameter, string language)
	{
		string text = value as string;
		if (string.IsNullOrEmpty(text))
		{
			text = "accent";
		}
		if (Cache.TryGetValue(text, out Brush value2))
		{
			return value2;
		}
		uint value3;
		object value4;
		Brush brush = ((!Palette.TryGetValue(text, out value3)) ? ((Application.Current.Resources.TryGetValue("AccentTextFillColorPrimaryBrush", out value4) && value4 is Brush brush2) ? brush2 : new SolidColorBrush(Colors.SteelBlue)) : new SolidColorBrush(Color.FromArgb((byte)(value3 >> 24), (byte)(value3 >> 16), (byte)(value3 >> 8), (byte)value3)));
		Cache[text] = brush;
		return brush;
	}

	public object ConvertBack(object value, Type targetType, object parameter, string language)
	{
		throw new NotSupportedException();
	}
}
