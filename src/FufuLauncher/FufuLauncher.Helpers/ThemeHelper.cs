using System;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;
using Windows.UI;
using Windows.UI.ViewManagement;

namespace FufuLauncher.Helpers;

public static class ThemeHelper
{
	public static void ApplyThemeColor(string hexColor)
	{
		try
		{
			if (!string.IsNullOrWhiteSpace(hexColor))
			{
				Color color = ParseColor(hexColor);
				Application.Current.Resources["SystemAccentColor"] = color;
				Application.Current.Resources["SystemAccentColorLight1"] = ChangeColorLightness(color, 0.15f);
				Application.Current.Resources["SystemAccentColorLight2"] = ChangeColorLightness(color, 0.3f);
				Application.Current.Resources["SystemAccentColorLight3"] = ChangeColorLightness(color, 0.45f);
				Application.Current.Resources["SystemAccentColorDark1"] = ChangeColorLightness(color, -0.15f);
				Application.Current.Resources["SystemAccentColorDark2"] = ChangeColorLightness(color, -0.3f);
				Application.Current.Resources["SystemAccentColorDark3"] = ChangeColorLightness(color, -0.45f);
				Application.Current.Resources["AccentFillColorDefaultBrush"] = new SolidColorBrush(color);
				if (App.MainWindow?.Content is FrameworkElement { RequestedTheme: var requestedTheme } frameworkElement)
				{
					frameworkElement.RequestedTheme = ElementTheme.Light;
					frameworkElement.RequestedTheme = ElementTheme.Dark;
					frameworkElement.RequestedTheme = requestedTheme;
				}
			}
		}
		catch (Exception)
		{
		}
	}

	public static Color GetSystemAccentColor()
	{
		try
		{
			return new UISettings().GetColorValue(UIColorType.Accent);
		}
		catch
		{
			return Color.FromArgb(byte.MaxValue, 0, 120, 215);
		}
	}

	public static string ToHexColor(Color color)
	{
		if (color.A == byte.MaxValue)
		{
			return $"#{color.R:X2}{color.G:X2}{color.B:X2}";
		}
		return $"#{color.A:X2}{color.R:X2}{color.G:X2}{color.B:X2}";
	}

	private static Color ParseColor(string hex)
	{
		hex = hex.Replace("#", "");
		byte a = byte.MaxValue;
		byte r = 0;
		byte g = 0;
		byte b = 0;
		if (hex.Length == 8)
		{
			a = Convert.ToByte(hex.Substring(0, 2), 16);
			r = Convert.ToByte(hex.Substring(2, 2), 16);
			g = Convert.ToByte(hex.Substring(4, 2), 16);
			b = Convert.ToByte(hex.Substring(6, 2), 16);
		}
		else if (hex.Length == 6)
		{
			r = Convert.ToByte(hex.Substring(0, 2), 16);
			g = Convert.ToByte(hex.Substring(2, 2), 16);
			b = Convert.ToByte(hex.Substring(4, 2), 16);
		}
		return Color.FromArgb(a, r, g, b);
	}

	private static Color ChangeColorLightness(Color color, float factor)
	{
		float num = (int)color.R;
		float num2 = (int)color.G;
		float num3 = (int)color.B;
		if (factor < 0f)
		{
			factor = 1f + factor;
			num *= factor;
			num2 *= factor;
			num3 *= factor;
		}
		else
		{
			num = (255f - num) * factor + num;
			num2 = (255f - num2) * factor + num2;
			num3 = (255f - num3) * factor + num3;
		}
		return Color.FromArgb(color.A, (byte)Math.Clamp(num, 0f, 255f), (byte)Math.Clamp(num2, 0f, 255f), (byte)Math.Clamp(num3, 0f, 255f));
	}
}
