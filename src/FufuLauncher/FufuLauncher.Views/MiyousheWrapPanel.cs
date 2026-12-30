using System;
using System.Linq;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Windows.Foundation;

namespace FufuLauncher.Views;

public sealed class MiyousheWrapPanel : Panel
{
	private const double Gap = 8.0;

	protected override Size MeasureOverride(Size availableSize)
	{
		double num = 0.0;
		double num2 = 0.0;
		double num3 = 0.0;
		double num4 = 0.0;
		foreach (UIElement item in base.Children.Where((UIElement c) => c.Visibility == Visibility.Visible))
		{
			item.Measure(new Size(availableSize.Width, double.PositiveInfinity));
			Size desiredSize = item.DesiredSize;
			if (num > 0.0 && num + desiredSize.Width > availableSize.Width)
			{
				num = 0.0;
				num2 += num3 + 8.0;
				num3 = 0.0;
			}
			num4 = Math.Max(num4, num + desiredSize.Width);
			num += desiredSize.Width + 8.0;
			num3 = Math.Max(num3, desiredSize.Height);
		}
		return new Size(Math.Ceiling(num4), Math.Ceiling(num2 + num3));
	}

	protected override Size ArrangeOverride(Size finalSize)
	{
		double num = 0.0;
		double num2 = 0.0;
		double num3 = 0.0;
		foreach (UIElement item in base.Children.Where((UIElement c) => c.Visibility == Visibility.Visible))
		{
			Size desiredSize = item.DesiredSize;
			if (num > 0.0 && num + desiredSize.Width > finalSize.Width + 0.5)
			{
				num = 0.0;
				num2 += num3 + 8.0;
				num3 = 0.0;
			}
			item.Arrange(new Rect(num, num2, desiredSize.Width, desiredSize.Height));
			num += desiredSize.Width + 8.0;
			num3 = Math.Max(num3, desiredSize.Height);
		}
		return finalSize;
	}
}
