using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml.Media;

namespace FufuLauncher.Services.Background;

internal static class BackgroundColorPaletteCache
{
	private static readonly ConditionalWeakTable<ImageSource, BackgroundColorPalette> Palettes = new ConditionalWeakTable<ImageSource, BackgroundColorPalette>();

	public static void Set(ImageSource? source, BackgroundColorPalette? palette)
	{
		if (!(source == null) && palette != null)
		{
			Palettes.AddOrUpdate(source, palette);
		}
	}

	public static BackgroundColorPalette? Get(ImageSource? source)
	{
		if (source == null)
		{
			return null;
		}
		if (!Palettes.TryGetValue(source, out BackgroundColorPalette value))
		{
			return null;
		}
		return value;
	}
}
