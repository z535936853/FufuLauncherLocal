using System;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Windows.Foundation;

namespace FufuLauncher.Views;

public sealed class GachaChartPanel : Panel
{
	public static readonly DependencyProperty MinSlotWidthProperty = DependencyProperty.Register("MinSlotWidth", typeof(double), typeof(GachaChartPanel), new PropertyMetadata(72.0));

	public static readonly DependencyProperty ChartHeightProperty = DependencyProperty.Register("ChartHeight", typeof(double), typeof(GachaChartPanel), new PropertyMetadata(174.0));

	public double MinSlotWidth
	{
		get
		{
			return (double)GetValue(MinSlotWidthProperty);
		}
		set
		{
			SetValue(MinSlotWidthProperty, value);
		}
	}

	public double ChartHeight
	{
		get
		{
			return (double)GetValue(ChartHeightProperty);
		}
		set
		{
			SetValue(ChartHeightProperty, value);
		}
	}

	protected override Size MeasureOverride(Size availableSize)
	{
		int count = base.Children.Count;
		double num = Math.Max(1.0, ChartHeight);
		if (!double.IsInfinity(availableSize.Height))
		{
			num = Math.Max(num, availableSize.Height);
		}
		if (count == 0)
		{
			return new Size(double.IsInfinity(availableSize.Width) ? 0.0 : availableSize.Width, num);
		}
		double num2 = Math.Max(1.0, MinSlotWidth);
		double width = num2 * (double)count;
		for (int i = 0; i < count; i++)
		{
			base.Children[i].Measure(new Size(num2, num));
		}
		return new Size(width, num);
	}

	protected override Size ArrangeOverride(Size finalSize)
	{
		int count = base.Children.Count;
		if (count == 0)
		{
			return finalSize;
		}
		double num = ((count > 0) ? (finalSize.Width / (double)count) : finalSize.Width);
		if (num < MinSlotWidth)
		{
			num = MinSlotWidth;
		}
		for (int i = 0; i < count; i++)
		{
			double x = (double)i * num;
			base.Children[i].Arrange(new Rect(x, 0.0, num, finalSize.Height));
		}
		return new Size(Math.Max(finalSize.Width, num * (double)count), finalSize.Height);
	}
}
