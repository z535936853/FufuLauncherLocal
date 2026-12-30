using System;
using FufuLauncher.Models;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Media;
using Windows.Foundation;

namespace FufuLauncher.Converters;

public class GachaPieGeometryConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, string language)
	{
		if (!(value is GachaPieSlice gachaPieSlice))
		{
			return null;
		}
		double num = ((gachaPieSlice.SweepAngle >= 359.99) ? 359.99 : gachaPieSlice.SweepAngle);
		Point point = PointOnCircle(68.0, 64.0, gachaPieSlice.StartAngle);
		Point point2 = PointOnCircle(68.0, 64.0, gachaPieSlice.StartAngle + num);
		PathFigure pathFigure = new PathFigure
		{
			StartPoint = new Point(68.0, 68.0),
			IsClosed = true
		};
		pathFigure.Segments.Add(new LineSegment
		{
			Point = point
		});
		pathFigure.Segments.Add(new ArcSegment
		{
			Point = point2,
			Size = new Size(64.0, 64.0),
			SweepDirection = SweepDirection.Clockwise,
			IsLargeArc = (num > 180.0)
		});
		return new PathGeometry
		{
			Figures = { pathFigure }
		};
	}

	public object ConvertBack(object value, Type targetType, object parameter, string language)
	{
		throw new NotImplementedException();
	}

	private static Point PointOnCircle(double center, double radius, double angleInDegrees)
	{
		double num = (angleInDegrees - 90.0) * Math.PI / 180.0;
		return new Point(center + radius * Math.Cos(num), center + radius * Math.Sin(num));
	}
}
