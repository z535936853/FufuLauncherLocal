using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;
using WinRT;
using WinRT.FufuLauncherVtableClasses;
using Windows.Foundation;
using Windows.System;
using Windows.UI;

namespace FufuLauncher.Controls;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.IUIElementOverrides")]
[WinRTExposedType(typeof(FufuLauncher_Views_Controls_CycleChallenge_SpiralAbyssPanelWinRTTypeDetails))]
public sealed class ColorPickerButton : UserControl, IComponentConnector
{
	private static readonly string[] PaletteHexes = new string[16]
	{
		"#FF0078D7", "#FF00B7C3", "#FF00CC6A", "#FF107C10", "#FFFFB900", "#FFFF8C00", "#FFE81123", "#FFE3008C", "#FF8764B8", "#FF5C2D91",
		"#FF6B69D6", "#FF8E8E93", "#FFB4B4B4", "#FFFFFFFF", "#FF1F1F1F", "#FF000000"
	};

	private readonly SolidColorBrush _hueBrush = new SolidColorBrush();

	private readonly SolidColorBrush _previewBrush = new SolidColorBrush();

	private readonly SolidColorBrush _buttonSwatchBrush = new SolidColorBrush();

	private readonly List<Border> _paletteSwatches = new List<Border>();

	private readonly Style _swatchStyle;

	private readonly Style _swatchSelectedStyle;

	private Border? _selectedSwatch;

	private double _hue;

	private double _saturation;

	private double _value;

	private byte _alpha = byte.MaxValue;

	private bool _isSyncing;

	private bool _isUpdatingColor;

	private bool _isDraggingSpectrum;

	private bool _isDraggingHue;

	public static readonly DependencyProperty ColorProperty = DependencyProperty.Register("Color", typeof(Color), typeof(ColorPickerButton), new PropertyMetadata(Color.FromArgb(byte.MaxValue, 0, 120, 215), OnColorChanged));

	public static readonly DependencyProperty HeaderProperty = DependencyProperty.Register("Header", typeof(string), typeof(ColorPickerButton), new PropertyMetadata(string.Empty, OnHeaderChanged));

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button PickerButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBox HexBox;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ContentControl HueFocusTarget;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Border HueFocusRing;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid HueHost;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Canvas HueCanvas;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Ellipse HueThumb;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ContentControl SpectrumFocusTarget;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Border SpectrumFocusRing;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid SpectrumHost;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Rectangle HueBaseRect;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Canvas SpectrumCanvas;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Ellipse SpectrumThumb;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid PaletteGrid;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Border PreviewSwatch;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock PreviewHexText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock PreviewRgbText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Border ButtonSwatch;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock ButtonHexText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private bool _contentLoaded;

	public Color Color
	{
		get
		{
			return (Color)GetValue(ColorProperty);
		}
		set
		{
			SetValue(ColorProperty, value);
		}
	}

	public string Header
	{
		get
		{
			return (GetValue(HeaderProperty) as string) ?? string.Empty;
		}
		set
		{
			SetValue(HeaderProperty, value);
		}
	}

	public ColorPickerButton()
	{
		InitializeComponent();
		_swatchStyle = (Style)base.Resources["PaletteSwatchStyle"];
		_swatchSelectedStyle = (Style)base.Resources["PaletteSwatchSelectedStyle"];
		HueBaseRect.Fill = _hueBrush;
		PreviewSwatch.Background = _previewBrush;
		ButtonSwatch.Background = _buttonSwatchBrush;
		BuildPalette();
		base.Loaded += OnLoaded;
	}

	private static void OnColorChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ColorPickerButton colorPickerButton = (ColorPickerButton)d;
		if (!colorPickerButton._isUpdatingColor && e.NewValue is Color color)
		{
			colorPickerButton.ApplyColor(color);
		}
	}

	private static void OnHeaderChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		((ColorPickerButton)d).ApplyHeader(e.NewValue as string);
	}

	private void OnLoaded(object sender, RoutedEventArgs e)
	{
		ApplyHeader(Header);
		ApplyColor(Color);
		base.DispatcherQueue.TryEnqueue(UpdateThumbPositions);
	}

	private void ApplyHeader(string? header)
	{
		string value = header ?? string.Empty;
		AutomationProperties.SetName(PickerButton, value);
		AutomationProperties.SetName(SpectrumFocusTarget, value);
		AutomationProperties.SetName(HueFocusTarget, value);
	}

	private void ApplyColor(Color color)
	{
		_alpha = color.A;
		RgbToHsv(color, out _hue, out _saturation, out _value);
		RefreshVisuals(color, isPreview: false);
	}

	private void RefreshVisuals(Color color, bool isPreview)
	{
		Color color2 = HsvToRgb(_hue, 1.0, 1.0, byte.MaxValue);
		if (_hueBrush.Color != color2)
		{
			_hueBrush.Color = color2;
		}
		if (_previewBrush.Color != color)
		{
			_previewBrush.Color = color;
		}
		if (!isPreview)
		{
			_isSyncing = true;
			try
			{
				_buttonSwatchBrush.Color = color;
				string text = ToHex(color);
				PreviewHexText.Text = text;
				PreviewRgbText.Text = $"RGB({color.R}, {color.G}, {color.B})";
				ButtonHexText.Text = text;
				if (HexBox.FocusState == FocusState.Unfocused)
				{
					HexBox.Text = text;
				}
			}
			finally
			{
				_isSyncing = false;
			}
			UpdatePaletteSelection(color);
		}
		UpdateThumbPositions();
	}

	private void CommitHsvColor()
	{
		Color color = HsvToRgb(_hue, _saturation, _value, _alpha);
		_isUpdatingColor = true;
		try
		{
			Color = color;
		}
		finally
		{
			_isUpdatingColor = false;
		}
		RefreshVisuals(color, isPreview: false);
	}

	private void PreviewHsvColor()
	{
		RefreshVisuals(HsvToRgb(_hue, _saturation, _value, _alpha), isPreview: true);
	}

	private void UpdateSpectrum(Point position)
	{
		double actualWidth = SpectrumCanvas.ActualWidth;
		double actualHeight = SpectrumCanvas.ActualHeight;
		if (!(actualWidth <= 0.0) && !(actualHeight <= 0.0))
		{
			_saturation = Math.Clamp(position.X / actualWidth, 0.0, 1.0);
			_value = 1.0 - Math.Clamp(position.Y / actualHeight, 0.0, 1.0);
			PreviewHsvColor();
		}
	}

	private void UpdateHue(Point position)
	{
		double actualWidth = HueCanvas.ActualWidth;
		if (!(actualWidth <= 0.0))
		{
			_hue = Math.Clamp(position.X / actualWidth, 0.0, 1.0) * 360.0;
			PreviewHsvColor();
		}
	}

	private void UpdateThumbPositions()
	{
		double actualWidth = SpectrumCanvas.ActualWidth;
		double actualHeight = SpectrumCanvas.ActualHeight;
		if (actualWidth > 0.0 && actualHeight > 0.0)
		{
			double num = Math.Clamp(_saturation, 0.0, 1.0) * actualWidth;
			double num2 = (1.0 - Math.Clamp(_value, 0.0, 1.0)) * actualHeight;
			Canvas.SetLeft(SpectrumThumb, num - SpectrumThumb.Width / 2.0);
			Canvas.SetTop(SpectrumThumb, num2 - SpectrumThumb.Height / 2.0);
		}
		double actualWidth2 = HueCanvas.ActualWidth;
		double actualHeight2 = HueCanvas.ActualHeight;
		if (actualWidth2 > 0.0 && actualHeight2 > 0.0)
		{
			double num3 = Math.Clamp(_hue / 360.0, 0.0, 1.0) * actualWidth2;
			Canvas.SetLeft(HueThumb, num3 - HueThumb.Width / 2.0);
			Canvas.SetTop(HueThumb, (actualHeight2 - HueThumb.Height) / 2.0);
		}
	}

	private void UpdatePaletteSelection(Color color)
	{
		Border border = null;
		foreach (Border paletteSwatch in _paletteSwatches)
		{
			if (paletteSwatch.Tag is Color color2 && color2 == color)
			{
				border = paletteSwatch;
				break;
			}
		}
		if ((object)border != _selectedSwatch)
		{
			if ((object)_selectedSwatch != null)
			{
				_selectedSwatch.Style = _swatchStyle;
			}
			_selectedSwatch = border;
			if ((object)_selectedSwatch != null)
			{
				_selectedSwatch.Style = _swatchSelectedStyle;
			}
		}
	}

	private void BuildPalette()
	{
		int num = (PaletteHexes.Length + 8 - 1) / 8;
		for (int i = 0; i < 8; i++)
		{
			PaletteGrid.ColumnDefinitions.Add(new ColumnDefinition
			{
				Width = GridLength.Auto
			});
		}
		for (int j = 0; j < num; j++)
		{
			PaletteGrid.RowDefinitions.Add(new RowDefinition
			{
				Height = GridLength.Auto
			});
		}
		for (int k = 0; k < PaletteHexes.Length; k++)
		{
			if (TryParseHex(PaletteHexes[k], out var color))
			{
				Border border = new Border
				{
					Style = _swatchStyle,
					Background = new SolidColorBrush(color),
					Tag = color
				};
				Button button = new Button
				{
					Style = (Style)base.Resources["PaletteButtonStyle"],
					Content = border,
					Tag = color
				};
				AutomationProperties.SetName(button, ToHex(color));
				button.Click += OnPaletteClick;
				Grid.SetColumn(button, k % 8);
				Grid.SetRow(button, k / 8);
				PaletteGrid.Children.Add(button);
				_paletteSwatches.Add(border);
			}
		}
	}

	private void OnPaletteClick(object sender, RoutedEventArgs e)
	{
		if (sender is Button { Tag: var tag } && tag is Color color)
		{
			Color = color;
		}
	}

	private void OnSpectrumPointerPressed(object sender, PointerRoutedEventArgs e)
	{
		_isDraggingSpectrum = true;
		SpectrumFocusTarget.Focus(FocusState.Pointer);
		SpectrumCanvas.CapturePointer(e.Pointer);
		UpdateSpectrum(e.GetCurrentPoint(SpectrumCanvas).Position);
		e.Handled = true;
	}

	private void OnSpectrumPointerMoved(object sender, PointerRoutedEventArgs e)
	{
		if (_isDraggingSpectrum)
		{
			UpdateSpectrum(e.GetCurrentPoint(SpectrumCanvas).Position);
			e.Handled = true;
		}
	}

	private void OnSpectrumPointerReleased(object sender, PointerRoutedEventArgs e)
	{
		if (_isDraggingSpectrum)
		{
			_isDraggingSpectrum = false;
			SpectrumCanvas.ReleasePointerCapture(e.Pointer);
			CommitHsvColor();
			e.Handled = true;
		}
	}

	private void OnSpectrumPointerCaptureLost(object sender, PointerRoutedEventArgs e)
	{
		if (_isDraggingSpectrum)
		{
			_isDraggingSpectrum = false;
			CommitHsvColor();
		}
	}

	private void OnHuePointerPressed(object sender, PointerRoutedEventArgs e)
	{
		_isDraggingHue = true;
		HueFocusTarget.Focus(FocusState.Pointer);
		HueCanvas.CapturePointer(e.Pointer);
		UpdateHue(e.GetCurrentPoint(HueCanvas).Position);
		e.Handled = true;
	}

	private void OnHuePointerMoved(object sender, PointerRoutedEventArgs e)
	{
		if (_isDraggingHue)
		{
			UpdateHue(e.GetCurrentPoint(HueCanvas).Position);
			e.Handled = true;
		}
	}

	private void OnHuePointerReleased(object sender, PointerRoutedEventArgs e)
	{
		if (_isDraggingHue)
		{
			_isDraggingHue = false;
			HueCanvas.ReleasePointerCapture(e.Pointer);
			CommitHsvColor();
			e.Handled = true;
		}
	}

	private void OnHuePointerCaptureLost(object sender, PointerRoutedEventArgs e)
	{
		if (_isDraggingHue)
		{
			_isDraggingHue = false;
			CommitHsvColor();
		}
	}

	private void OnSpectrumKeyDown(object sender, KeyRoutedEventArgs e)
	{
		switch (e.Key)
		{
		default:
			return;
		case VirtualKey.Left:
			_saturation = Math.Clamp(_saturation - 0.01, 0.0, 1.0);
			break;
		case VirtualKey.Right:
			_saturation = Math.Clamp(_saturation + 0.01, 0.0, 1.0);
			break;
		case VirtualKey.Up:
			_value = Math.Clamp(_value + 0.01, 0.0, 1.0);
			break;
		case VirtualKey.Down:
			_value = Math.Clamp(_value - 0.01, 0.0, 1.0);
			break;
		}
		CommitHsvColor();
		e.Handled = true;
	}

	private void OnHueKeyDown(object sender, KeyRoutedEventArgs e)
	{
		switch (e.Key)
		{
		default:
			return;
		case VirtualKey.Left:
			_hue = (_hue - 1.0 + 360.0) % 360.0;
			break;
		case VirtualKey.Right:
			_hue = (_hue + 1.0) % 360.0;
			break;
		}
		CommitHsvColor();
		e.Handled = true;
	}

	private void OnSpectrumGotFocus(object sender, RoutedEventArgs e)
	{
		SpectrumFocusRing.Opacity = 1.0;
	}

	private void OnSpectrumLostFocus(object sender, RoutedEventArgs e)
	{
		SpectrumFocusRing.Opacity = 0.0;
	}

	private void OnHueGotFocus(object sender, RoutedEventArgs e)
	{
		HueFocusRing.Opacity = 1.0;
	}

	private void OnHueLostFocus(object sender, RoutedEventArgs e)
	{
		HueFocusRing.Opacity = 0.0;
	}

	private void OnPickerHostSizeChanged(object sender, SizeChangedEventArgs e)
	{
		UpdateThumbPositions();
	}

	private void OnHexTextChanged(object sender, TextChangedEventArgs e)
	{
		if (!_isSyncing && TryParseHex(HexBox.Text, out var color))
		{
			Color = color;
		}
	}

	private void OnHexLostFocus(object sender, RoutedEventArgs e)
	{
		if (TryParseHex(HexBox.Text, out var color))
		{
			Color = color;
		}
		SetHexText(ToHex(Color));
	}

	private void SetHexText(string text)
	{
		_isSyncing = true;
		try
		{
			HexBox.Text = text;
		}
		finally
		{
			_isSyncing = false;
		}
	}

	private void OnFlyoutOpened(object sender, object e)
	{
		ApplyHeader(Header);
		ApplyColor(Color);
		base.DispatcherQueue.TryEnqueue(UpdateThumbPositions);
	}

	private void OnFlyoutClosed(object sender, object e)
	{
		if (TryParseHex(HexBox.Text, out var color))
		{
			Color = color;
		}
		SetHexText(ToHex(Color));
	}

	private static void RgbToHsv(Color color, out double hue, out double saturation, out double value)
	{
		double num = (double)(int)color.R / 255.0;
		double num2 = (double)(int)color.G / 255.0;
		double num3 = (double)(int)color.B / 255.0;
		double num4 = Math.Max(num, Math.Max(num2, num3));
		double num5 = Math.Min(num, Math.Min(num2, num3));
		double num6 = num4 - num5;
		hue = 0.0;
		if (num6 > 0.0)
		{
			if (num4 == num)
			{
				hue = 60.0 * ((num2 - num3) / num6 % 6.0);
			}
			else if (num4 == num2)
			{
				hue = 60.0 * ((num3 - num) / num6 + 2.0);
			}
			else
			{
				hue = 60.0 * ((num - num2) / num6 + 4.0);
			}
		}
		if (hue < 0.0)
		{
			hue += 360.0;
		}
		saturation = ((num4 <= 0.0) ? 0.0 : (num6 / num4));
		value = num4;
	}

	private static Color HsvToRgb(double hue, double saturation, double value, byte alpha)
	{
		hue = (hue % 360.0 + 360.0) % 360.0;
		saturation = Math.Clamp(saturation, 0.0, 1.0);
		value = Math.Clamp(value, 0.0, 1.0);
		double num = value * saturation;
		double num2 = num * (1.0 - Math.Abs(hue / 60.0 % 2.0 - 1.0));
		double num3 = value - num;
		double num4;
		double num5;
		double num6;
		if (hue < 60.0)
		{
			num4 = num;
			num5 = num2;
			num6 = 0.0;
		}
		else if (hue < 120.0)
		{
			num4 = num2;
			num5 = num;
			num6 = 0.0;
		}
		else if (hue < 180.0)
		{
			num4 = 0.0;
			num5 = num;
			num6 = num2;
		}
		else if (hue < 240.0)
		{
			num4 = 0.0;
			num5 = num2;
			num6 = num;
		}
		else if (hue < 300.0)
		{
			num4 = num2;
			num5 = 0.0;
			num6 = num;
		}
		else
		{
			num4 = num;
			num5 = 0.0;
			num6 = num2;
		}
		return Color.FromArgb(alpha, (byte)Math.Round(Math.Clamp((num4 + num3) * 255.0, 0.0, 255.0)), (byte)Math.Round(Math.Clamp((num5 + num3) * 255.0, 0.0, 255.0)), (byte)Math.Round(Math.Clamp((num6 + num3) * 255.0, 0.0, 255.0)));
	}

	private static bool TryParseHex(string? text, out Color color)
	{
		color = default(Color);
		if (string.IsNullOrWhiteSpace(text))
		{
			return false;
		}
		string text2 = text.Trim();
		if (text2.StartsWith("#"))
		{
			text2 = text2.Substring(1);
		}
		if (text2.Length == 3)
		{
			text2 = $"{text2[0]}{text2[0]}{text2[1]}{text2[1]}{text2[2]}{text2[2]}";
		}
		if (text2.Length != 6 && text2.Length != 8)
		{
			return false;
		}
		try
		{
			int num = 0;
			byte a = byte.MaxValue;
			if (text2.Length == 8)
			{
				a = Convert.ToByte(text2.Substring(0, 2), 16);
				num = 2;
			}
			color = Color.FromArgb(a, Convert.ToByte(text2.Substring(num, 2), 16), Convert.ToByte(text2.Substring(num + 2, 2), 16), Convert.ToByte(text2.Substring(num + 4, 2), 16));
			return true;
		}
		catch
		{
			return false;
		}
	}

	private static string ToHex(Color color)
	{
		if (color.A == byte.MaxValue)
		{
			return $"#{color.R:X2}{color.G:X2}{color.B:X2}";
		}
		return $"#{color.A:X2}{color.R:X2}{color.G:X2}{color.B:X2}";
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///Controls/ColorPickerButton.xaml");
			Application.LoadComponent(this, resourceLocator, ComponentResourceLocation.Application);
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public void Connect(int connectionId, object target)
	{
		switch (connectionId)
		{
		case 2:
			PickerButton = target.As<Button>();
			break;
		case 3:
		{
			Flyout flyout = target.As<Flyout>();
			flyout.Opened += OnFlyoutOpened;
			flyout.Closed += OnFlyoutClosed;
			break;
		}
		case 4:
			HexBox = target.As<TextBox>();
			HexBox.LostFocus += OnHexLostFocus;
			HexBox.TextChanged += OnHexTextChanged;
			break;
		case 5:
			HueFocusTarget = target.As<ContentControl>();
			HueFocusTarget.GotFocus += OnHueGotFocus;
			HueFocusTarget.KeyDown += OnHueKeyDown;
			HueFocusTarget.LostFocus += OnHueLostFocus;
			break;
		case 6:
			HueFocusRing = target.As<Border>();
			break;
		case 7:
			HueHost = target.As<Grid>();
			break;
		case 8:
			HueCanvas = target.As<Canvas>();
			HueCanvas.PointerCanceled += OnHuePointerCaptureLost;
			HueCanvas.PointerCaptureLost += OnHuePointerCaptureLost;
			HueCanvas.PointerMoved += OnHuePointerMoved;
			HueCanvas.PointerPressed += OnHuePointerPressed;
			HueCanvas.PointerReleased += OnHuePointerReleased;
			HueCanvas.SizeChanged += OnPickerHostSizeChanged;
			break;
		case 9:
			HueThumb = target.As<Ellipse>();
			break;
		case 10:
			SpectrumFocusTarget = target.As<ContentControl>();
			SpectrumFocusTarget.GotFocus += OnSpectrumGotFocus;
			SpectrumFocusTarget.KeyDown += OnSpectrumKeyDown;
			SpectrumFocusTarget.LostFocus += OnSpectrumLostFocus;
			break;
		case 11:
			SpectrumFocusRing = target.As<Border>();
			break;
		case 12:
			SpectrumHost = target.As<Grid>();
			break;
		case 13:
			HueBaseRect = target.As<Rectangle>();
			break;
		case 14:
			SpectrumCanvas = target.As<Canvas>();
			SpectrumCanvas.PointerCanceled += OnSpectrumPointerCaptureLost;
			SpectrumCanvas.PointerCaptureLost += OnSpectrumPointerCaptureLost;
			SpectrumCanvas.PointerMoved += OnSpectrumPointerMoved;
			SpectrumCanvas.PointerPressed += OnSpectrumPointerPressed;
			SpectrumCanvas.PointerReleased += OnSpectrumPointerReleased;
			SpectrumCanvas.SizeChanged += OnPickerHostSizeChanged;
			break;
		case 15:
			SpectrumThumb = target.As<Ellipse>();
			break;
		case 16:
			PaletteGrid = target.As<Grid>();
			break;
		case 17:
			PreviewSwatch = target.As<Border>();
			break;
		case 18:
			PreviewHexText = target.As<TextBlock>();
			break;
		case 19:
			PreviewRgbText = target.As<TextBlock>();
			break;
		case 20:
			ButtonSwatch = target.As<Border>();
			break;
		case 21:
			ButtonHexText = target.As<TextBlock>();
			break;
		}
		_contentLoaded = true;
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public IComponentConnector GetBindingConnector(int connectionId, object target)
	{
		return null;
	}
}
