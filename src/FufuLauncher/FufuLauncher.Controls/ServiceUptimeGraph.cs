using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using FufuLauncher.Helpers;
using FufuLauncher.Models;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.Media;
using WinRT;
using WinRT.FufuLauncherVtableClasses;
using Windows.UI;

namespace FufuLauncher.Controls;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.IUIElementOverrides")]
[WinRTExposedType(typeof(FufuLauncher_Views_Controls_CycleChallenge_SpiralAbyssPanelWinRTTypeDetails))]
public sealed class ServiceUptimeGraph : UserControl, IComponentConnector
{
	private const double Gap = 2.0;

	private const double StripHeight = 26.0;

	private static readonly SolidColorBrush DarkStrongGreen = new SolidColorBrush(Color.FromArgb(byte.MaxValue, 57, 211, 83));

	private static readonly SolidColorBrush DarkMidGreen = new SolidColorBrush(Color.FromArgb(byte.MaxValue, 46, 160, 67));

	private static readonly SolidColorBrush DarkAmber = new SolidColorBrush(Color.FromArgb(byte.MaxValue, 210, 153, 34));

	private static readonly SolidColorBrush DarkRed = new SolidColorBrush(Color.FromArgb(byte.MaxValue, 248, 81, 73));

	private static readonly SolidColorBrush DarkDeepRed = new SolidColorBrush(Color.FromArgb(byte.MaxValue, 218, 54, 51));

	private static readonly SolidColorBrush DarkEmpty = new SolidColorBrush(Color.FromArgb(byte.MaxValue, 48, 54, 61));

	private static readonly SolidColorBrush LightStrongGreen = new SolidColorBrush(Color.FromArgb(byte.MaxValue, 45, 164, 78));

	private static readonly SolidColorBrush LightMidGreen = new SolidColorBrush(Color.FromArgb(byte.MaxValue, 74, 194, 107));

	private static readonly SolidColorBrush LightAmber = new SolidColorBrush(Color.FromArgb(byte.MaxValue, 191, 135, 0));

	private static readonly SolidColorBrush LightRed = new SolidColorBrush(Color.FromArgb(byte.MaxValue, 207, 34, 46));

	private static readonly SolidColorBrush LightDeepRed = new SolidColorBrush(Color.FromArgb(byte.MaxValue, 164, 14, 38));

	private static readonly SolidColorBrush LightEmpty = new SolidColorBrush(Color.FromArgb(byte.MaxValue, 234, 238, 242));

	private static readonly SolidColorBrush DarkSecondary = new SolidColorBrush(Color.FromArgb(179, byte.MaxValue, byte.MaxValue, byte.MaxValue));

	private static readonly SolidColorBrush LightSecondary = new SolidColorBrush(Color.FromArgb(153, 0, 0, 0));

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid RootGrid;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private bool _contentLoaded;

	public ServiceUptimeGraph()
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
	}

	private void Render()
	{
		RootGrid.Children.Clear();
		RootGrid.ColumnDefinitions.Clear();
		RootGrid.RowDefinitions.Clear();
		RootGrid.ColumnSpacing = 2.0;
		RootGrid.RowSpacing = 4.0;
		bool flag = base.ActualTheme == ElementTheme.Dark;
		SolidColorBrush foreground = (flag ? DarkSecondary : LightSecondary);
		object dataContext = base.DataContext;
		IReadOnlyList<ServiceStatusDay> readOnlyList = ((dataContext is ServiceStatusMonitor serviceStatusMonitor) ? serviceStatusMonitor.Days : ((!(dataContext is ServiceMonitorDetail serviceMonitorDetail)) ? null : serviceMonitorDetail.Days));
		IReadOnlyList<ServiceStatusDay> readOnlyList2 = readOnlyList;
		if (readOnlyList2 == null || readOnlyList2.Count == 0)
		{
			RootGrid.RowDefinitions.Add(new RowDefinition
			{
				Height = new GridLength(26.0)
			});
			TextBlock textBlock = new TextBlock
			{
				Text = "ServiceStatus_NoData".GetLocalized(),
				FontSize = 12.0,
				Foreground = foreground,
				VerticalAlignment = VerticalAlignment.Center
			};
			Grid.SetRow(textBlock, 0);
			RootGrid.Children.Add(textBlock);
			return;
		}
		CultureInfo culture = GetCulture();
		RootGrid.RowDefinitions.Add(new RowDefinition
		{
			Height = new GridLength(12.0)
		});
		RootGrid.RowDefinitions.Add(new RowDefinition
		{
			Height = new GridLength(26.0)
		});
		for (int i = 0; i < readOnlyList2.Count; i++)
		{
			RootGrid.ColumnDefinitions.Add(new ColumnDefinition
			{
				Width = new GridLength(1.0, GridUnitType.Star)
			});
		}
		int num = -1;
		for (int j = 0; j < readOnlyList2.Count; j++)
		{
			ServiceStatusDay serviceStatusDay = readOnlyList2[j];
			if ((j == 0 || serviceStatusDay.Date.Day == 1) && serviceStatusDay.Date.Month != num)
			{
				num = serviceStatusDay.Date.Month;
				TextBlock textBlock2 = new TextBlock
				{
					Text = serviceStatusDay.Date.ToString("MMM", culture),
					FontSize = 9.0,
					Foreground = foreground,
					VerticalAlignment = VerticalAlignment.Bottom,
					HorizontalAlignment = HorizontalAlignment.Left,
					IsHitTestVisible = false
				};
				Grid.SetRow(textBlock2, 0);
				Grid.SetColumn(textBlock2, j);
				Grid.SetColumnSpan(textBlock2, Math.Min(6, readOnlyList2.Count - j));
				RootGrid.Children.Add(textBlock2);
			}
		}
		for (int k = 0; k < readOnlyList2.Count; k++)
		{
			ServiceStatusDay serviceStatusDay2 = readOnlyList2[k];
			string text = serviceStatusDay2.Ratio.ToString("0.00", CultureInfo.InvariantCulture);
			string text2 = serviceStatusDay2.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
			string value = (serviceStatusDay2.HasData ? (text2 + " · " + text + "%") : (text2 + " · " + "ServiceStatus_NoData".GetLocalized()));
			Border border = new Border
			{
				Background = BrushFor(serviceStatusDay2, flag),
				CornerRadius = new CornerRadius(2.0),
				Height = 26.0,
				HorizontalAlignment = HorizontalAlignment.Stretch,
				VerticalAlignment = VerticalAlignment.Stretch
			};
			ToolTipService.SetToolTip(border, value);
			AutomationProperties.SetName(border, value);
			Grid.SetColumn(border, k);
			Grid.SetRow(border, 1);
			RootGrid.Children.Add(border);
		}
	}

	private static Brush BrushFor(ServiceStatusDay day, bool isDark)
	{
		if (!day.HasData)
		{
			if (!isDark)
			{
				return LightEmpty;
			}
			return DarkEmpty;
		}
		if (day.Ratio >= 99.5)
		{
			if (!isDark)
			{
				return LightStrongGreen;
			}
			return DarkStrongGreen;
		}
		if (day.Ratio >= 99.0)
		{
			if (!isDark)
			{
				return LightMidGreen;
			}
			return DarkMidGreen;
		}
		if (day.Ratio >= 95.0)
		{
			if (!isDark)
			{
				return LightAmber;
			}
			return DarkAmber;
		}
		if (day.Ratio > 0.0)
		{
			if (!isDark)
			{
				return LightRed;
			}
			return DarkRed;
		}
		if (!isDark)
		{
			return LightDeepRed;
		}
		return DarkDeepRed;
	}

	private static CultureInfo GetCulture()
	{
		string currentCulture = ResourceExtensions.CurrentCulture;
		if (string.IsNullOrEmpty(currentCulture))
		{
			return CultureInfo.CurrentUICulture;
		}
		try
		{
			return CultureInfo.GetCultureInfo(currentCulture);
		}
		catch
		{
			return CultureInfo.CurrentUICulture;
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///Controls/ServiceUptimeGraph.xaml");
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
