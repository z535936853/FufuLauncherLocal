using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Linq;
using FufuLauncher.Helpers;
using FufuLauncher.Models;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;
using WinRT;
using WinRT.FufuLauncherVtableClasses;
using Windows.Foundation;
using Windows.UI;

namespace FufuLauncher.Controls;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.IUIElementOverrides")]
[WinRTExposedType(typeof(FufuLauncher_Views_Controls_CycleChallenge_SpiralAbyssPanelWinRTTypeDetails))]
public sealed class ServiceResponseTimeGraph : UserControl, IComponentConnector
{
	private static readonly SolidColorBrush DarkLine = new SolidColorBrush(Color.FromArgb(byte.MaxValue, 63, 185, 80));

	private static readonly SolidColorBrush LightLine = new SolidColorBrush(Color.FromArgb(byte.MaxValue, 45, 164, 78));

	private static readonly SolidColorBrush DarkSecondary = new SolidColorBrush(Color.FromArgb(179, byte.MaxValue, byte.MaxValue, byte.MaxValue));

	private static readonly SolidColorBrush LightSecondary = new SolidColorBrush(Color.FromArgb(153, 0, 0, 0));

	private static readonly SolidColorBrush DarkGrid = new SolidColorBrush(Color.FromArgb(51, byte.MaxValue, byte.MaxValue, byte.MaxValue));

	private static readonly SolidColorBrush LightGrid = new SolidColorBrush(Color.FromArgb(31, 0, 0, 0));

	private bool _rendering;

	private double _lastWidth = -1.0;

	private double _lastHeight = -1.0;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid RootGrid;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private bool _contentLoaded;

	public ServiceResponseTimeGraph()
	{
		InitializeComponent();
		base.Loaded += delegate
		{
			Render();
		};
		base.DataContextChanged += delegate
		{
			Render();
		};
		base.ActualThemeChanged += delegate
		{
			Render();
		};
		base.SizeChanged += delegate(object _, SizeChangedEventArgs e)
		{
			if (!(Math.Abs(e.NewSize.Width - _lastWidth) < 0.5) || !(Math.Abs(e.NewSize.Height - _lastHeight) < 0.5))
			{
				_lastWidth = e.NewSize.Width;
				_lastHeight = e.NewSize.Height;
				Render();
			}
		};
	}

	private void Render()
	{
		if (_rendering)
		{
			return;
		}
		_rendering = true;
		try
		{
			RootGrid.Children.Clear();
			bool num = base.ActualTheme == ElementTheme.Dark;
			SolidColorBrush solidColorBrush = (num ? DarkLine : LightLine);
			SolidColorBrush foreground = (num ? DarkSecondary : LightSecondary);
			SolidColorBrush stroke = (num ? DarkGrid : LightGrid);
			if (!(base.DataContext is ServiceMonitorDetail serviceMonitorDetail) || serviceMonitorDetail.ResponseTimes.Count == 0)
			{
				TextBlock item = new TextBlock
				{
					Text = "ServiceDetail_NoResponseTime".GetLocalized(),
					FontSize = 12.0,
					Foreground = foreground,
					HorizontalAlignment = HorizontalAlignment.Center,
					VerticalAlignment = VerticalAlignment.Center
				};
				RootGrid.Children.Add(item);
				return;
			}
			double actualWidth = base.ActualWidth;
			double actualHeight = base.ActualHeight;
			if (actualWidth <= 0.0 || actualHeight <= 0.0)
			{
				return;
			}
			double num2 = Math.Max(1.0, actualHeight - 18.0 - 4.0);
			double[] array = serviceMonitorDetail.ResponseTimes.Select((ServiceResponseTimePoint point) => point.Value).ToArray();
			double num3 = array.Max();
			if (num3 <= 0.0)
			{
				num3 = 1.0;
			}
			Canvas canvas = new Canvas
			{
				Width = actualWidth,
				Height = actualHeight,
				HorizontalAlignment = HorizontalAlignment.Stretch,
				VerticalAlignment = VerticalAlignment.Stretch
			};
			RootGrid.Children.Add(canvas);
			PointCollection pointCollection = new PointCollection();
			DateTime?[] array2 = serviceMonitorDetail.ResponseTimes.Select((ServiceResponseTimePoint point) => point.Time).ToArray();
			bool flag = array2.Length > 1 && array2.All((DateTime? time) => time.HasValue);
			DateTime dateTime = (flag ? array2[0].Value : default(DateTime));
			double num4 = (flag ? (array2[^1].Value - dateTime).TotalSeconds : 0.0);
			if (num4 <= 0.0)
			{
				flag = false;
			}
			for (int num5 = 0; num5 < array.Length; num5++)
			{
				double x = ((array.Length == 1) ? (actualWidth / 2.0) : (flag ? ((array2[num5].Value - dateTime).TotalSeconds / num4 * actualWidth) : (actualWidth * (double)num5 / (double)(array.Length - 1))));
				double y = 18.0 + (1.0 - array[num5] / num3) * num2;
				pointCollection.Add(new Point(x, y));
			}
			PointCollection pointCollection2 = new PointCollection
			{
				new Point(0.0, actualHeight - 4.0)
			};
			foreach (Point item5 in pointCollection)
			{
				pointCollection2.Add(item5);
			}
			pointCollection2.Add(new Point(actualWidth, actualHeight - 4.0));
			Color color = solidColorBrush.Color;
			Polygon item2 = new Polygon
			{
				Points = pointCollection2,
				Fill = new LinearGradientBrush
				{
					StartPoint = new Point(0f, 0f),
					EndPoint = new Point(0f, 1f),
					GradientStops = 
					{
						new GradientStop
						{
							Color = Color.FromArgb(56, color.R, color.G, color.B),
							Offset = 0.0
						},
						new GradientStop
						{
							Color = Color.FromArgb(0, color.R, color.G, color.B),
							Offset = 1.0
						}
					}
				},
				IsHitTestVisible = false
			};
			canvas.Children.Add(item2);
			Polyline item3 = new Polyline
			{
				Points = pointCollection,
				Stroke = solidColorBrush,
				StrokeThickness = 2.0,
				StrokeLineJoin = PenLineJoin.Round,
				IsHitTestVisible = false
			};
			canvas.Children.Add(item3);
			if (array.Length == 1)
			{
				Ellipse ellipse = new Ellipse
				{
					Width = 6.0,
					Height = 6.0,
					Fill = solidColorBrush
				};
				Canvas.SetLeft(ellipse, pointCollection[0].X - 3.0);
				Canvas.SetTop(ellipse, pointCollection[0].Y - 3.0);
				canvas.Children.Add(ellipse);
			}
			Line item4 = new Line
			{
				X1 = 0.0,
				Y1 = 18.0,
				X2 = actualWidth,
				Y2 = 18.0,
				Stroke = stroke,
				StrokeThickness = 1.0,
				StrokeDashArray = new DoubleCollection { 2.0, 3.0 },
				IsHitTestVisible = false
			};
			canvas.Children.Add(item4);
			TextBlock textBlock = new TextBlock
			{
				Text = $"{num3:0}ms",
				FontSize = 9.0,
				Foreground = foreground
			};
			Canvas.SetLeft(textBlock, 0.0);
			Canvas.SetTop(textBlock, 0.0);
			canvas.Children.Add(textBlock);
		}
		finally
		{
			_rendering = false;
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///Controls/ServiceResponseTimeGraph.xaml");
			Application.LoadComponent(this, resourceLocator, ComponentResourceLocation.Application);
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public void Connect(int connectionId, object target)
	{
		if (connectionId == 2)
		{
			RootGrid = target.As<Grid>();
		}
		_contentLoaded = true;
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public IComponentConnector GetBindingConnector(int connectionId, object target)
	{
		return null;
	}
}
