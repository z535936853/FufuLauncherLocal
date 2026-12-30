using System;
using System.Runtime.InteropServices;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using WinRT.Interop;
using Windows.Graphics;

namespace FufuLauncher.Helpers;

public static class WindowManagerHelper
{
	[DllImport("user32.dll")]
	private static extern uint GetDpiForWindow(nint hwnd);

	public static double GetScaleFactor(Window window)
	{
		return (double)GetDpiForWindow(WindowNative.GetWindowHandle(window)) / 96.0;
	}

	public static void ResizeWithDpi(AppWindow appWindow, Window window, int logicalWidth, int logicalHeight)
	{
		double num = (double)GetDpiForWindow(WindowNative.GetWindowHandle(window)) / 96.0;
		int width = (int)Math.Round((double)logicalWidth * num);
		int height = (int)Math.Round((double)logicalHeight * num);
		appWindow.Resize(new SizeInt32(width, height));
	}

	public static void CenterWindowOnScreen(AppWindow appWindow, double currentWidth, double currentHeight)
	{
		try
		{
			DisplayArea fromWindowId = DisplayArea.GetFromWindowId(appWindow.Id, DisplayAreaFallback.Primary);
			if (!(fromWindowId == null))
			{
				RectInt32 workArea = fromWindowId.WorkArea;
				SizeInt32 sizeInt = appWindow.Size;
				if (sizeInt.Width <= 0 || sizeInt.Height <= 0)
				{
					sizeInt = new SizeInt32((int)Math.Round(currentWidth), (int)Math.Round(currentHeight));
				}
				int x = workArea.X + Math.Max(0, (workArea.Width - sizeInt.Width) / 2);
				int y = workArea.Y + Math.Max(0, (workArea.Height - sizeInt.Height) / 2);
				string[] array = Environment.GetEnvironmentVariable("FUFU_TEST_RECT")?.Split(',');
				if (array != null && array.Length == 4 && int.TryParse(array[0], out var result) && int.TryParse(array[1], out var result2) && int.TryParse(array[2], out var result3) && int.TryParse(array[3], out var result4))
				{
					sizeInt = new SizeInt32(Math.Min(result3, sizeInt.Width), Math.Min(result4, sizeInt.Height));
					appWindow.Resize(sizeInt);
					x = result + Math.Max(0, (result3 - sizeInt.Width) / 2);
					y = result2 + Math.Max(0, (result4 - sizeInt.Height) / 2);
				}
				appWindow.Move(new PointInt32(x, y));
			}
		}
		catch
		{
		}
	}
}
