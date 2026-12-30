using System;
using System.Collections.Generic;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;
using Windows.Foundation;

namespace FufuLauncher.Controls;

public sealed class SpeedGraphData
{
	public sealed class SetSpeedResult
	{
		public float NewScaleRatio { get; set; } = 1f;

		public bool NeedAnimation { get; set; }
	}

	private const ulong InitialMaxSpeed = 1048576uL;

	private const double MinSampleGapPercent = 0.2;

	private readonly Path _shapePath;

	private readonly Path _speedLinePath;

	private readonly List<Point> _samples = new List<Point>();

	private Size _graphSize;

	private ulong _currentMax = 1048576uL;

	private float _ratio = 1f;

	public float Height => (float)_graphSize.Height;

	public SpeedGraphData(Path shapePath, Path speedLinePath)
	{
		_shapePath = shapePath;
		_speedLinePath = speedLinePath;
	}

	public SetSpeedResult SetSpeed(double percent, ulong speed)
	{
		SetSpeedResult setSpeedResult = new SetSpeedResult();
		if (_currentMax == 0L && speed == 0L)
		{
			return setSpeedResult;
		}
		if (_currentMax < speed)
		{
			setSpeedResult.NewScaleRatio = (float)_currentMax / (float)speed;
			_currentMax = speed;
		}
		double num = Math.Clamp(percent, 0.0, 100.0);
		float num2 = 1f - (float)speed / (float)_currentMax / _ratio;
		bool num3 = _samples.Count == 0;
		if (num3)
		{
			_samples.Add(new Point(num, num2));
		}
		else
		{
			List<Point> samples = _samples;
			Point point = samples[samples.Count - 1];
			if (num - point.X >= 0.2)
			{
				_samples.Add(new Point(num, num2));
			}
			else
			{
				List<Point> samples2 = _samples;
				samples2[samples2.Count - 1] = new Point(point.X, num2);
			}
		}
		if (!num3)
		{
			setSpeedResult.NeedAnimation = true;
		}
		RebuildGeometry();
		return setSpeedResult;
	}

	public void Reset()
	{
		_samples.Clear();
		RebuildGeometry();
	}

	public void SetRatio(float ratio)
	{
		_ratio *= ratio;
	}

	public float GetRatio()
	{
		return _ratio;
	}

	public Point GetLastPoint()
	{
		if (_samples.Count != 0)
		{
			List<Point> samples = _samples;
			return ToPixel(samples[samples.Count - 1]);
		}
		return new Point(0f, 0f);
	}

	public void NewSize(Size size)
	{
		_graphSize = size;
		RebuildGeometry();
	}

	private void RebuildGeometry()
	{
		PathFigure pathFigure = new PathFigure
		{
			IsClosed = true,
			IsFilled = true
		};
		PathFigure pathFigure2 = new PathFigure
		{
			IsClosed = false,
			IsFilled = false
		};
		if (_samples.Count > 0)
		{
			double width = _graphSize.Width;
			double height = _graphSize.Height;
			Point[] array = new Point[_samples.Count];
			for (int i = 0; i < _samples.Count; i++)
			{
				array[i] = ToPixel(_samples[i]);
			}
			if (array.Length == 1)
			{
				Point startPoint = array[0];
				double x = Math.Max(0.0, startPoint.X - 1.5);
				double x2 = startPoint.X + 1.5;
				pathFigure2.StartPoint = startPoint;
				pathFigure.StartPoint = new Point(x, height);
				pathFigure.Segments.Add(new LineSegment
				{
					Point = new Point(x, startPoint.Y)
				});
				pathFigure.Segments.Add(new LineSegment
				{
					Point = new Point(x2, startPoint.Y)
				});
				pathFigure.Segments.Add(new LineSegment
				{
					Point = new Point(x2, height)
				});
			}
			else
			{
				pathFigure2.StartPoint = array[0];
				AddSmoothSegments(pathFigure2.Segments, array, width, height);
				pathFigure.StartPoint = new Point(array[0].X, height);
				pathFigure.Segments.Add(new LineSegment
				{
					Point = array[0]
				});
				AddSmoothSegments(pathFigure.Segments, array, width, height);
				pathFigure.Segments.Add(new LineSegment
				{
					Point = new Point(array[^1].X, height)
				});
			}
		}
		PathGeometry pathGeometry = new PathGeometry();
		pathGeometry.Figures.Add(pathFigure);
		_shapePath.Data = pathGeometry;
		PathGeometry pathGeometry2 = new PathGeometry();
		pathGeometry2.Figures.Add(pathFigure2);
		_speedLinePath.Data = pathGeometry2;
	}

	private static void AddSmoothSegments(PathSegmentCollection segments, IReadOnlyList<Point> points, double maxX, double maxY)
	{
		if (points.Count == 2)
		{
			segments.Add(new LineSegment
			{
				Point = points[1]
			});
			return;
		}
		for (int i = 0; i < points.Count - 1; i++)
		{
			Point point = points[Math.Max(i - 1, 0)];
			Point point2 = points[i];
			Point point3 = points[i + 1];
			Point point4 = points[Math.Min(i + 2, points.Count - 1)];
			Point point5 = new Point(Math.Clamp(point2.X + (point3.X - point.X) / 6.0, 0.0, maxX), Math.Clamp(point2.Y + (point3.Y - point.Y) / 6.0, 0.0, maxY));
			Point point6 = new Point(Math.Clamp(point3.X - (point4.X - point2.X) / 6.0, 0.0, maxX), Math.Clamp(point3.Y - (point4.Y - point2.Y) / 6.0, 0.0, maxY));
			segments.Add(new BezierSegment
			{
				Point1 = point5,
				Point2 = point6,
				Point3 = point3
			});
		}
	}

	private Point ToPixel(Point sample)
	{
		return new Point(sample.X / 100.0 * _graphSize.Width, sample.Y * _graphSize.Height);
	}
}
