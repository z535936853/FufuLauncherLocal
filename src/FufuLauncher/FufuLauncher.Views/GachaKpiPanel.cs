using System;
using System.Linq;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Windows.Foundation;

namespace FufuLauncher.Views;

public sealed class GachaKpiPanel : Panel
{
	public static readonly DependencyProperty ColumnsProperty = DependencyProperty.Register("Columns", typeof(int), typeof(GachaKpiPanel), new PropertyMetadata(5));

	public static readonly DependencyProperty ColumnSpacingProperty = DependencyProperty.Register("ColumnSpacing", typeof(double), typeof(GachaKpiPanel), new PropertyMetadata(10.0));

	public static readonly DependencyProperty RowSpacingProperty = DependencyProperty.Register("RowSpacing", typeof(double), typeof(GachaKpiPanel), new PropertyMetadata(10.0));

	public int Columns
	{
		get
		{
			return (int)GetValue(ColumnsProperty);
		}
		set
		{
			SetValue(ColumnsProperty, value);
		}
	}

	public double ColumnSpacing
	{
		get
		{
			return (double)GetValue(ColumnSpacingProperty);
		}
		set
		{
			SetValue(ColumnSpacingProperty, value);
		}
	}

	public double RowSpacing
	{
		get
		{
			return (double)GetValue(RowSpacingProperty);
		}
		set
		{
			SetValue(RowSpacingProperty, value);
		}
	}

	protected override Size MeasureOverride(Size availableSize)
	{
		int count = base.Children.Count;
		if (count == 0)
		{
			return new Size(double.IsInfinity(availableSize.Width) ? 0.0 : availableSize.Width, 0.0);
		}
		int num = Math.Max(1, Columns);
		double num2 = Math.Max(0.0, ColumnSpacing);
		double num3 = Math.Max(0.0, RowSpacing);
		int num4 = (int)Math.Ceiling((double)count / (double)num);
		double num5 = (double.IsInfinity(availableSize.Width) ? ((double)(num * 190) + (double)(num - 1) * num2) : availableSize.Width);
		double width = Math.Max(0.0, (num5 - (double)(num - 1) * num2) / (double)num);
		double[] array = new double[num4];
		for (int i = 0; i < count; i++)
		{
			int num6 = i / num;
			UIElement uIElement = base.Children[i];
			uIElement.Measure(new Size(width, availableSize.Height));
			array[num6] = Math.Max(array[num6], uIElement.DesiredSize.Height);
		}
		double height = array.Sum() + (double)Math.Max(0, num4 - 1) * num3;
		return new Size(num5, height);
	}

	protected override Size ArrangeOverride(Size finalSize)
	{
		int count = base.Children.Count;
		if (count == 0)
		{
			return finalSize;
		}
		int num = Math.Max(1, Columns);
		double num2 = Math.Max(0.0, ColumnSpacing);
		double num3 = Math.Max(0.0, RowSpacing);
		int num4 = (int)Math.Ceiling((double)count / (double)num);
		double num5 = Math.Max(0.0, (finalSize.Width - (double)(num - 1) * num2) / (double)num);
		double[] array = new double[num4];
		for (int i = 0; i < count; i++)
		{
			array[i / num] = Math.Max(array[i / num], base.Children[i].DesiredSize.Height);
		}
		double num6 = 0.0;
		for (int j = 0; j < num4; j++)
		{
			double num7 = 0.0;
			for (int k = 0; k < num; k++)
			{
				int num8 = j * num + k;
				if (num8 >= count)
				{
					break;
				}
				base.Children[num8].Arrange(new Rect(num7, num6, num5, array[j]));
				num7 += num5 + num2;
			}
			num6 += array[j] + num3;
		}
		return finalSize;
	}
}
