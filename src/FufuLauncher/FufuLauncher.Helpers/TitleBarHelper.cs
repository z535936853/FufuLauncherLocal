using System;
using System.Runtime.InteropServices;
using Microsoft.UI;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using WinRT.Interop;
using Windows.UI;
using Windows.UI.ViewManagement;

namespace FufuLauncher.Helpers;

internal class TitleBarHelper
{
	private const int WAINACTIVE = 0;

	private const int WAACTIVE = 1;

	private const int WMACTIVATE = 6;

	[DllImport("user32.dll")]
	private static extern nint GetActiveWindow();

	[DllImport("user32.dll", CharSet = CharSet.Auto)]
	private static extern nint SendMessage(nint hWnd, int msg, int wParam, nint lParam);

	public static void UpdateTitleBar(ElementTheme theme)
	{
		if (App.MainWindow.ExtendsContentIntoTitleBar)
		{
			if (theme == ElementTheme.Default)
			{
				theme = ((new UISettings().GetColorValue(UIColorType.Background) == Colors.White) ? ElementTheme.Light : ElementTheme.Dark);
			}
			if (theme == ElementTheme.Default)
			{
				theme = ((Application.Current.RequestedTheme == ApplicationTheme.Light) ? ElementTheme.Light : ElementTheme.Dark);
			}
			AppWindowTitleBar titleBar = App.MainWindow.AppWindow.TitleBar;
			titleBar.ButtonForegroundColor = theme switch
			{
				ElementTheme.Dark => Colors.White, 
				ElementTheme.Light => Colors.Black, 
				_ => Colors.Transparent, 
			};
			titleBar = App.MainWindow.AppWindow.TitleBar;
			titleBar.ButtonHoverForegroundColor = theme switch
			{
				ElementTheme.Dark => Colors.White, 
				ElementTheme.Light => Colors.Black, 
				_ => Colors.Transparent, 
			};
			titleBar = App.MainWindow.AppWindow.TitleBar;
			titleBar.ButtonHoverBackgroundColor = theme switch
			{
				ElementTheme.Dark => Color.FromArgb(51, byte.MaxValue, byte.MaxValue, byte.MaxValue), 
				ElementTheme.Light => Color.FromArgb(51, 0, 0, 0), 
				_ => Colors.Transparent, 
			};
			titleBar = App.MainWindow.AppWindow.TitleBar;
			titleBar.ButtonPressedBackgroundColor = theme switch
			{
				ElementTheme.Dark => Color.FromArgb(102, byte.MaxValue, byte.MaxValue, byte.MaxValue), 
				ElementTheme.Light => Color.FromArgb(102, 0, 0, 0), 
				_ => Colors.Transparent, 
			};
			App.MainWindow.AppWindow.TitleBar.BackgroundColor = Colors.Transparent;
			nint windowHandle = WindowNative.GetWindowHandle(App.MainWindow);
			if (windowHandle == GetActiveWindow())
			{
				SendMessage(windowHandle, 6, 0, IntPtr.Zero);
				SendMessage(windowHandle, 6, 1, IntPtr.Zero);
			}
			else
			{
				SendMessage(windowHandle, 6, 1, IntPtr.Zero);
				SendMessage(windowHandle, 6, 0, IntPtr.Zero);
			}
		}
	}

	public static void ApplySystemThemeToCaptionButtons()
	{
		FrameworkElement frameworkElement = App.AppTitlebar as FrameworkElement;
		if (frameworkElement != null)
		{
			UpdateTitleBar(frameworkElement.ActualTheme);
		}
	}
}
