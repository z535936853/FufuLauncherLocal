using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;

namespace FufuLauncher.Services;

internal sealed record ScreenQrDetection(string Text, PointF[] Corners)
{
	internal bool Contains(PointF point)
	{
		if (Corners.Length < 3)
		{
			return false;
		}
		using GraphicsPath graphicsPath = new GraphicsPath();
		graphicsPath.AddPolygon(Corners);
		return graphicsPath.IsVisible(point);
	}

	internal bool IsSamePosition(ScreenQrDetection other)
	{
		if (Corners.Length == other.Corners.Length)
		{
			return Corners.Zip(other.Corners).All(((PointF First, PointF Second) pair) => Math.Abs(pair.First.X - pair.Second.X) < 4f && Math.Abs(pair.First.Y - pair.Second.Y) < 4f);
		}
		return false;
	}
}
