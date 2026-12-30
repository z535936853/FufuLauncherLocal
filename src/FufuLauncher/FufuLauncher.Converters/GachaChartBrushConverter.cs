using System;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Media;
using Windows.UI;

namespace FufuLauncher.Converters;

public class GachaChartBrushConverter : IValueConverter
{
	private static readonly Color[] ChartPalette = new Color[10]
	{
		Color.FromArgb(byte.MaxValue, 76, 154, byte.MaxValue),
		Color.FromArgb(byte.MaxValue, 116, 201, 127),
		Color.FromArgb(byte.MaxValue, byte.MaxValue, 181, 71),
		Color.FromArgb(byte.MaxValue, 217, 118, 224),
		Color.FromArgb(byte.MaxValue, byte.MaxValue, 126, 103),
		Color.FromArgb(byte.MaxValue, 93, 207, 200),
		Color.FromArgb(byte.MaxValue, 155, 138, byte.MaxValue),
		Color.FromArgb(byte.MaxValue, 184, 196, 102),
		Color.FromArgb(byte.MaxValue, 232, 140, 177),
		Color.FromArgb(byte.MaxValue, 117, 174, 194)
	};

	public object Convert(object value, Type targetType, object parameter, string language)
	{
		int value2 = ((value is int num) ? num : 0);
		return new SolidColorBrush(ChartPalette[Math.Abs(value2) % ChartPalette.Length]);
	}

	public object ConvertBack(object value, Type targetType, object parameter, string language)
	{
		throw new NotImplementedException();
	}
}
