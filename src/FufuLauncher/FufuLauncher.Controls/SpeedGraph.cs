using System;
using System.Numerics;
using Microsoft.Graphics.Canvas;
using Microsoft.Graphics.Canvas.UI.Xaml;
using Microsoft.UI;
using Microsoft.UI.Composition;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Hosting;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Animation;
using Microsoft.UI.Xaml.Shapes;
using Windows.Foundation;
using Windows.UI;

namespace FufuLauncher.Controls;

[TemplatePart(Name = "PART_Canvas", Type = typeof(CanvasControl))]
[TemplatePart(Name = "PART_SpeedGraphNoDataAvailableText", Type = typeof(TextBlock))]
[TemplatePart(Name = "PART_GraphGrid", Type = typeof(Grid))]
[TemplatePart(Name = "PART_HostGrid", Type = typeof(Grid))]
[TemplatePart(Name = "PART_GraphScale", Type = typeof(ScaleTransform))]
[TemplatePart(Name = "PART_Shape", Type = typeof(Path))]
[TemplatePart(Name = "PART_SpeedLine", Type = typeof(Path))]
public sealed class SpeedGraph : Control
{
	private const string PartCanvas = "PART_Canvas";

	private const string PartNoDataText = "PART_SpeedGraphNoDataAvailableText";

	private const string PartGraphGrid = "PART_GraphGrid";

	private const string PartHostGrid = "PART_HostGrid";

	private const string PartGraphScale = "PART_GraphScale";

	private const string PartShape = "PART_Shape";

	private const string PartSpeedLine = "PART_SpeedLine";

	private static readonly TimeSpan LineAndTextAnimationDuration = TimeSpan.FromMilliseconds(300.0);

	private CanvasControl? _canvas;

	private TextBlock? _noDataTextBlock;

	private Grid? _graphGrid;

	private Grid? _hostGrid;

	private ScaleTransform? _graphScale;

	private Path? _shapePath;

	private Path? _speedLinePath;

	private SpeedGraphData? _graphData;

	private bool _hasData;

	public static readonly DependencyProperty BackgroundModeProperty = DependencyProperty.Register("BackgroundMode", typeof(SpeedGraphBackgroundMode), typeof(SpeedGraph), new PropertyMetadata(SpeedGraphBackgroundMode.Dot, OnBackgroundModeChanged));

	public static readonly DependencyProperty BackgroundShapeDistanceProperty = DependencyProperty.Register("BackgroundShapeDistance", typeof(int), typeof(SpeedGraph), new PropertyMetadata(6, OnBackgroundShapeDistanceChanged));

	public static readonly DependencyProperty SpeedLineVisibilityProperty = DependencyProperty.Register("SpeedLineVisibility", typeof(Visibility), typeof(SpeedGraph), new PropertyMetadata(Visibility.Visible));

	public static readonly DependencyProperty SpeedTextVisibilityProperty = DependencyProperty.Register("SpeedTextVisibility", typeof(Visibility), typeof(SpeedGraph), new PropertyMetadata(Visibility.Visible));

	public static readonly DependencyProperty SpeedTextProperty = DependencyProperty.Register("SpeedText", typeof(string), typeof(SpeedGraph), new PropertyMetadata("--- MB/s"));

	public static readonly DependencyProperty NoDataTextProperty = DependencyProperty.Register("NoDataText", typeof(string), typeof(SpeedGraph), new PropertyMetadata("No speed data available!"));

	public static readonly DependencyProperty AutoUpdateSpeedTextProperty = DependencyProperty.Register("AutoUpdateSpeedText", typeof(bool), typeof(SpeedGraph), new PropertyMetadata(true));

	public SpeedGraphBackgroundMode BackgroundMode
	{
		get
		{
			return (SpeedGraphBackgroundMode)GetValue(BackgroundModeProperty);
		}
		set
		{
			SetValue(BackgroundModeProperty, value);
		}
	}

	public int BackgroundShapeDistance
	{
		get
		{
			return (int)GetValue(BackgroundShapeDistanceProperty);
		}
		set
		{
			SetValue(BackgroundShapeDistanceProperty, value);
		}
	}

	public Visibility SpeedLineVisibility
	{
		get
		{
			return (Visibility)GetValue(SpeedLineVisibilityProperty);
		}
		set
		{
			SetValue(SpeedLineVisibilityProperty, value);
		}
	}

	public Visibility SpeedTextVisibility
	{
		get
		{
			return (Visibility)GetValue(SpeedTextVisibilityProperty);
		}
		set
		{
			SetValue(SpeedTextVisibilityProperty, value);
		}
	}

	public string SpeedText
	{
		get
		{
			return (string)GetValue(SpeedTextProperty);
		}
		set
		{
			SetValue(SpeedTextProperty, value);
		}
	}

	public string NoDataText
	{
		get
		{
			return (string)GetValue(NoDataTextProperty);
		}
		set
		{
			SetValue(NoDataTextProperty, value);
		}
	}

	public bool AutoUpdateSpeedText
	{
		get
		{
			return (bool)GetValue(AutoUpdateSpeedTextProperty);
		}
		set
		{
			SetValue(AutoUpdateSpeedTextProperty, value);
		}
	}

	public SpeedGraph()
	{
		base.DefaultStyleKey = typeof(SpeedGraph);
	}

	protected override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		_canvas = GetTemplateChild("PART_Canvas") as CanvasControl;
		_noDataTextBlock = GetTemplateChild("PART_SpeedGraphNoDataAvailableText") as TextBlock;
		_graphGrid = GetTemplateChild("PART_GraphGrid") as Grid;
		_hostGrid = GetTemplateChild("PART_HostGrid") as Grid;
		_graphScale = GetTemplateChild("PART_GraphScale") as ScaleTransform;
		_shapePath = GetTemplateChild("PART_Shape") as Path;
		_speedLinePath = GetTemplateChild("PART_SpeedLine") as Path;
		if ((object)_shapePath != null && (object)_speedLinePath != null)
		{
			_graphData = new SpeedGraphData(_shapePath, _speedLinePath);
			if ((object)_canvas != null)
			{
				_canvas.Draw -= OnCanvasDraw;
				_canvas.Draw += OnCanvasDraw;
				_canvas.ActualThemeChanged -= OnCanvasActualThemeChanged;
				_canvas.ActualThemeChanged += OnCanvasActualThemeChanged;
			}
			base.SizeChanged -= OnSizeChanged;
			base.SizeChanged += OnSizeChanged;
			UpdateBackgroundShape();
		}
	}

	public void SetSpeed(double percent, ulong speed)
	{
		if (_graphData == null || (object)_shapePath == null)
		{
			return;
		}
		SpeedGraphData.SetSpeedResult setSpeedResult = _graphData.SetSpeed(percent, speed);
		if (setSpeedResult.NewScaleRatio != 1f)
		{
			ResizeGraphPoint(setSpeedResult.NewScaleRatio);
		}
		if (setSpeedResult.NeedAnimation)
		{
			if (AutoUpdateSpeedText)
			{
				SpeedText = GetSpeedReadable(speed);
			}
			MakeAnimation();
		}
		if (!_hasData && (object)_graphGrid != null && (object)_noDataTextBlock != null)
		{
			_graphGrid.Visibility = Visibility.Visible;
			_noDataTextBlock.Visibility = Visibility.Collapsed;
			_graphData.NewSize(new Size(base.ActualSize.X, base.ActualSize.Y));
			_hasData = true;
		}
	}

	public void ResetGraph()
	{
		_graphData?.Reset();
		SetSpeed(0.0, 0uL);
	}

	public void NormalGraph()
	{
		VisualStateManager.GoToState(this, "Normal", useTransitions: false);
	}

	public void PauseGraph()
	{
		VisualStateManager.GoToState(this, "Pause", useTransitions: false);
	}

	public void ErrorGraph()
	{
		VisualStateManager.GoToState(this, "Error", useTransitions: false);
	}

	private void OnSizeChanged(object sender, SizeChangedEventArgs e)
	{
		if (_graphData != null && (object)_shapePath != null)
		{
			_graphData.NewSize(e.NewSize);
		}
	}

	private void OnCanvasActualThemeChanged(FrameworkElement sender, object args)
	{
		((CanvasControl)sender).Invalidate();
	}

	private void OnCanvasDraw(CanvasControl sender, CanvasDrawEventArgs args)
	{
		CanvasDrawingSession drawingSession = args.DrawingSession;
		float num = (float)sender.ActualWidth;
		float num2 = (float)sender.ActualHeight;
		Color color = ((base.ActualTheme == ElementTheme.Light) ? ColorHelper.FromArgb(32, 0, 0, 0) : ColorHelper.FromArgb(32, byte.MaxValue, byte.MaxValue, byte.MaxValue));
		switch (BackgroundMode)
		{
		case SpeedGraphBackgroundMode.Dot:
		{
			for (int k = 0; (float)k < num; k += BackgroundShapeDistance)
			{
				for (int l = 0; (float)l < num2; l += BackgroundShapeDistance)
				{
					drawingSession.FillCircle(k, l, 1f, color);
				}
			}
			break;
		}
		case SpeedGraphBackgroundMode.Cross:
		{
			for (int i = 0; (float)i < num; i += BackgroundShapeDistance)
			{
				drawingSession.DrawLine(i, 0f, i, num2, color, 1f);
			}
			for (int j = 0; (float)j < num2; j += BackgroundShapeDistance)
			{
				drawingSession.DrawLine(0f, j, num, j, color, 1f);
			}
			break;
		}
		}
	}

	private void ResizeGraphPoint(float ratio)
	{
		if (_graphData != null)
		{
			_graphData.SetRatio(ratio);
			CreateScaleAnimation().Begin();
		}
	}

	private Storyboard CreateScaleAnimation()
	{
		Storyboard storyboard = new Storyboard();
		ExponentialEase easingFunction = new ExponentialEase
		{
			EasingMode = EasingMode.EaseInOut,
			Exponent = 6.0
		};
		DoubleAnimation doubleAnimation = new DoubleAnimation
		{
			To = _graphData.GetRatio(),
			Duration = new Duration(TimeSpan.FromMilliseconds(300.0)),
			EasingFunction = easingFunction
		};
		Storyboard.SetTarget(doubleAnimation, _graphScale);
		Storyboard.SetTargetProperty(doubleAnimation, "ScaleY");
		storyboard.Children.Add(doubleAnimation);
		return storyboard;
	}

	private void MakeAnimation()
	{
		if (_graphData != null && (object)_hostGrid != null)
		{
			Point lastPoint = _graphData.GetLastPoint();
			double num = (double)_graphData.Height - ((double)_graphData.Height - lastPoint.Y) * (double)_graphData.GetRatio();
			Compositor compositorForCurrentThread = CompositionTarget.GetCompositorForCurrentThread();
			ScalarKeyFrameAnimation scalarKeyFrameAnimation = compositorForCurrentThread.CreateScalarKeyFrameAnimation();
			scalarKeyFrameAnimation.InsertKeyFrame(1f, (float)num, compositorForCurrentThread.CreateCubicBezierEasingFunction(new Vector2(0f, 0f), new Vector2(0.2f, 1f)));
			scalarKeyFrameAnimation.Duration = LineAndTextAnimationDuration;
			ElementCompositionPreview.GetElementVisual(_hostGrid).StartAnimation("Offset.Y", scalarKeyFrameAnimation);
		}
	}

	private void UpdateBackgroundShape()
	{
		_canvas?.Invalidate();
	}

	private static string GetSpeedReadable(ulong bytesPerSecond)
	{
		string[] array = new string[5] { "B/s", "KB/s", "MB/s", "GB/s", "TB/s" };
		double num = bytesPerSecond;
		int num2 = 0;
		while (num >= 1024.0 && num2 < array.Length - 1)
		{
			num /= 1024.0;
			num2++;
		}
		return $"{num:0.##} {array[num2]}";
	}

	private static void OnBackgroundModeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		((SpeedGraph)d).UpdateBackgroundShape();
	}

	private static void OnBackgroundShapeDistanceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		((SpeedGraph)d)._canvas?.Invalidate();
	}
}
