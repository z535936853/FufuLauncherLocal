using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.IO;
using System.Numerics;
using System.Threading;
using FufuLauncher.Services.GameAnnouncement;
using Microsoft.UI.Composition;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Hosting;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Animation;
using Microsoft.UI.Xaml.Media.Imaging;
using WinRT;
using WinRT.FufuLauncherVtableClasses;
using Windows.Storage.Streams;

namespace FufuLauncher.Views;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.IUIElementOverrides")]
[WinRTExposedType(typeof(FufuLauncher_Views_Controls_CycleChallenge_SpiralAbyssPanelWinRTTypeDetails))]
public sealed class GameAnnouncementBanner : UserControl, IComponentConnector
{
	private const float CornerRadiusValue = 8f;

	public static readonly DependencyProperty BannerUrlProperty = DependencyProperty.Register("BannerUrl", typeof(string), typeof(GameAnnouncementBanner), new PropertyMetadata(null, OnBannerUrlChanged));

	private int _loadVersion;

	private CancellationTokenSource? _loadCancellation;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid RootGrid;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid ZoomHost;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private FontIcon PlaceholderIcon;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ScaleTransform ZoomTransform;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Image InnerImage;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private bool _contentLoaded;

	public string? BannerUrl
	{
		get
		{
			return (string)GetValue(BannerUrlProperty);
		}
		set
		{
			SetValue(BannerUrlProperty, value);
		}
	}

	public GameAnnouncementBanner()
	{
		InitializeComponent();
		base.Loaded += GameAnnouncementBanner_Loaded;
		base.SizeChanged += GameAnnouncementBanner_SizeChanged;
		base.Unloaded += GameAnnouncementBanner_Unloaded;
	}

	public void AnimateZoom(double target)
	{
		Storyboard storyboard = new Storyboard();
		DoubleAnimation doubleAnimation = CreateScaleAnimation(target);
		Storyboard.SetTarget(doubleAnimation, ZoomTransform);
		Storyboard.SetTargetProperty(doubleAnimation, "ScaleX");
		storyboard.Children.Add(doubleAnimation);
		DoubleAnimation doubleAnimation2 = CreateScaleAnimation(target);
		Storyboard.SetTarget(doubleAnimation2, ZoomTransform);
		Storyboard.SetTargetProperty(doubleAnimation2, "ScaleY");
		storyboard.Children.Add(doubleAnimation2);
		storyboard.Begin();
	}

	private void GameAnnouncementBanner_Loaded(object sender, RoutedEventArgs e)
	{
		UpdateRoundedClip();
	}

	private void GameAnnouncementBanner_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		UpdateRoundedClip();
	}

	private void GameAnnouncementBanner_Unloaded(object sender, RoutedEventArgs e)
	{
		_loadCancellation?.Cancel();
	}

	private void UpdateRoundedClip()
	{
		try
		{
			Visual elementVisual = ElementCompositionPreview.GetElementVisual(RootGrid);
			Compositor compositor = elementVisual.Compositor;
			CompositionRoundedRectangleGeometry compositionRoundedRectangleGeometry = compositor.CreateRoundedRectangleGeometry();
			compositionRoundedRectangleGeometry.CornerRadius = new Vector2(8f, 8f);
			compositionRoundedRectangleGeometry.Size = new Vector2((float)base.ActualWidth, (float)base.ActualHeight);
			elementVisual.Clip = compositor.CreateGeometricClip(compositionRoundedRectangleGeometry);
		}
		catch (Exception)
		{
		}
	}

	private static void OnBannerUrlChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		((GameAnnouncementBanner)d).LoadBannerAsync((string)e.NewValue);
	}

	private async void LoadBannerAsync(string? url)
	{
		int version = ++_loadVersion;
		_loadCancellation?.Cancel();
		CancellationToken token = (_loadCancellation = new CancellationTokenSource()).Token;
		if (string.IsNullOrWhiteSpace(url))
		{
			ShowPlaceholder();
			return;
		}
		try
		{
			byte[] array = await App.GetService<IGameAnnouncementImageService>().GetImageBytesAsync(url, token);
			if (version != _loadVersion || token.IsCancellationRequested || array == null)
			{
				if (version == _loadVersion)
				{
					ShowPlaceholder();
				}
				return;
			}
			using IRandomAccessStream stream = new MemoryStream(array).AsRandomAccessStream();
			BitmapImage bitmap = new BitmapImage
			{
				DecodePixelType = DecodePixelType.Logical,
				DecodePixelWidth = 640
			};
			await bitmap.SetSourceAsync(stream);
			if (version != _loadVersion)
			{
				return;
			}
			InnerImage.Source = bitmap;
			InnerImage.Visibility = Visibility.Visible;
			PlaceholderIcon.Visibility = Visibility.Collapsed;
		}
		catch (OperationCanceledException)
		{
		}
		catch (Exception)
		{
			if (version == _loadVersion)
			{
				ShowPlaceholder();
			}
		}
	}

	private void ShowPlaceholder()
	{
		InnerImage.Visibility = Visibility.Collapsed;
		PlaceholderIcon.Visibility = Visibility.Visible;
	}

	private static DoubleAnimation CreateScaleAnimation(double target)
	{
		return new DoubleAnimation
		{
			To = target,
			Duration = new Duration(TimeSpan.FromMilliseconds(180.0)),
			EasingFunction = new CubicEase
			{
				EasingMode = EasingMode.EaseOut
			}
		};
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///Views/Controls/GameAnnouncementBanner.xaml");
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
			RootGrid = target.As<Grid>();
			break;
		case 3:
			ZoomHost = target.As<Grid>();
			break;
		case 4:
			PlaceholderIcon = target.As<FontIcon>();
			break;
		case 5:
			ZoomTransform = target.As<ScaleTransform>();
			break;
		case 6:
			InnerImage = target.As<Image>();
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
