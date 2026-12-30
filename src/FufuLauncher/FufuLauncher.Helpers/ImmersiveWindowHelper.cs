using System;
using System.Runtime.InteropServices;
using Microsoft.UI.Xaml;
using WinRT.Interop;

namespace FufuLauncher.Helpers;

public static class ImmersiveWindowHelper
{
	private const int DwmwaUseImmersiveDarkMode = 20;

	private const int DwmwaWindowCornerPreference = 33;

	private const int DwmwaBorderColor = 34;

	private const int DwmwcpRound = 2;

	private const int DwmColorNone = -2;

	private const int DwmColorDefault = -1;

	[DllImport("dwmapi.dll")]
	private static extern int DwmSetWindowAttribute(nint hwnd, int attribute, ref int attributeValue, int size);

	public static void ApplyImmersiveFrame(Window window, bool isDarkTheme, bool transparentBorder = true)
	{
		if (window == null)
		{
			return;
		}
		try
		{
			nint windowHandle = WindowNative.GetWindowHandle(window);
			if (windowHandle != IntPtr.Zero)
			{
				int attributeValue = (isDarkTheme ? 1 : 0);
				DwmSetWindowAttribute(windowHandle, 20, ref attributeValue, 4);
				int attributeValue2 = 2;
				DwmSetWindowAttribute(windowHandle, 33, ref attributeValue2, 4);
				int attributeValue3 = (transparentBorder ? (-2) : (-1));
				DwmSetWindowAttribute(windowHandle, 34, ref attributeValue3, 4);
			}
		}
		catch (Exception ex) when (((ex is DllNotFoundException || ex is EntryPointNotFoundException) ? 1 : 0) != 0)
		{
		}
	}
}
