using System;
using System.Drawing;

namespace FufuLauncher.Services;

internal sealed class ScreenRegionSelection(Bitmap image, Rectangle bounds) : IDisposable
{
	internal Bitmap Image { get; } = image;

	internal Rectangle Bounds { get; } = bounds;

	public void Dispose()
	{
		Image.Dispose();
	}
}
