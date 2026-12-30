using System;
using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Animation;
using Microsoft.UI.Xaml.Media.Imaging;
using Windows.UI.ViewManagement;

namespace FufuLauncher.Helpers;

public static class ImageFadeInHelper
{
	private sealed class ImageFadeInState
	{
		public bool IsAttached { get; set; }

		public object? LastSource { get; set; }

		public Uri? OriginalUri { get; set; }

		public bool IsPendingOpen { get; set; }

		public bool HasOpened { get; set; }

		public bool IsRetrying { get; set; }

		public int RetryCount { get; set; }

		public DispatcherTimer? SafetyTimer { get; set; }

		public DispatcherTimer? RetryTimer { get; set; }

		public long SourceCallbackToken { get; set; }

		public long VisibilityCallbackToken { get; set; }

		public Storyboard? CurrentStoryboard { get; set; }
	}

	public static readonly DependencyProperty IsFadeInEnabledProperty = DependencyProperty.RegisterAttached("IsFadeInEnabled", typeof(bool), typeof(ImageFadeInHelper), new PropertyMetadata(false, OnIsFadeInEnabledChanged));

	public static readonly DependencyProperty DurationMillisecondsProperty = DependencyProperty.RegisterAttached("DurationMilliseconds", typeof(int), typeof(ImageFadeInHelper), new PropertyMetadata(350));

	public static readonly DependencyProperty EnableRetryProperty = DependencyProperty.RegisterAttached("EnableRetry", typeof(bool), typeof(ImageFadeInHelper), new PropertyMetadata(true));

	public static readonly DependencyProperty MaxRetriesProperty = DependencyProperty.RegisterAttached("MaxRetries", typeof(int), typeof(ImageFadeInHelper), new PropertyMetadata(3));

	public static readonly DependencyProperty RetryDelayMillisecondsProperty = DependencyProperty.RegisterAttached("RetryDelayMilliseconds", typeof(int), typeof(ImageFadeInHelper), new PropertyMetadata(1200));

	public static readonly DependencyProperty FallbackSourceProperty = DependencyProperty.RegisterAttached("FallbackSource", typeof(ImageSource), typeof(ImageFadeInHelper), new PropertyMetadata(null));

	private static readonly ConditionalWeakTable<Image, ImageFadeInState> States = new ConditionalWeakTable<Image, ImageFadeInState>();

	private static UISettings? _uiSettings;

	public static bool GetIsFadeInEnabled(DependencyObject obj)
	{
		return (bool)obj.GetValue(IsFadeInEnabledProperty);
	}

	public static void SetIsFadeInEnabled(DependencyObject obj, bool value)
	{
		obj.SetValue(IsFadeInEnabledProperty, value);
	}

	public static int GetDurationMilliseconds(DependencyObject obj)
	{
		return (int)obj.GetValue(DurationMillisecondsProperty);
	}

	public static void SetDurationMilliseconds(DependencyObject obj, int value)
	{
		obj.SetValue(DurationMillisecondsProperty, value);
	}

	public static bool GetEnableRetry(DependencyObject obj)
	{
		return (bool)obj.GetValue(EnableRetryProperty);
	}

	public static void SetEnableRetry(DependencyObject obj, bool value)
	{
		obj.SetValue(EnableRetryProperty, value);
	}

	public static int GetMaxRetries(DependencyObject obj)
	{
		return (int)obj.GetValue(MaxRetriesProperty);
	}

	public static void SetMaxRetries(DependencyObject obj, int value)
	{
		obj.SetValue(MaxRetriesProperty, value);
	}

	public static int GetRetryDelayMilliseconds(DependencyObject obj)
	{
		return (int)obj.GetValue(RetryDelayMillisecondsProperty);
	}

	public static void SetRetryDelayMilliseconds(DependencyObject obj, int value)
	{
		obj.SetValue(RetryDelayMillisecondsProperty, value);
	}

	public static ImageSource? GetFallbackSource(DependencyObject obj)
	{
		return (ImageSource)obj.GetValue(FallbackSourceProperty);
	}

	public static void SetFallbackSource(DependencyObject obj, ImageSource? value)
	{
		obj.SetValue(FallbackSourceProperty, value);
	}

	private static void OnIsFadeInEnabledChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (d is Image image)
		{
			if (!(bool)e.NewValue)
			{
				Detach(image);
			}
			else
			{
				Attach(image);
			}
		}
	}

	private static void Attach(Image image)
	{
		if (IsSpecialImage(image))
		{
			image.Opacity = 1.0;
			return;
		}
		ImageFadeInState orCreateValue = States.GetOrCreateValue(image);
		if (!orCreateValue.IsAttached)
		{
			orCreateValue.IsAttached = true;
			image.Loaded += OnImageLoaded;
			image.Unloaded += OnImageUnloaded;
			image.ImageOpened += OnImageOpened;
			image.ImageFailed += OnImageFailed;
			orCreateValue.SourceCallbackToken = image.RegisterPropertyChangedCallback(Image.SourceProperty, OnSourceChanged);
			orCreateValue.VisibilityCallbackToken = image.RegisterPropertyChangedCallback(UIElement.VisibilityProperty, OnVisibilityChanged);
			if (image.Source != null)
			{
				PrepareImageForLoading(image, orCreateValue);
			}
		}
	}

	private static void Detach(Image image)
	{
		if (States.TryGetValue(image, out ImageFadeInState value))
		{
			value.IsAttached = false;
			value.SafetyTimer?.Stop();
			value.SafetyTimer = null;
			value.RetryTimer?.Stop();
			value.RetryTimer = null;
			value.CurrentStoryboard?.Stop();
			value.CurrentStoryboard = null;
			image.Loaded -= OnImageLoaded;
			image.Unloaded -= OnImageUnloaded;
			image.ImageOpened -= OnImageOpened;
			image.ImageFailed -= OnImageFailed;
			if (value.SourceCallbackToken != 0L)
			{
				image.UnregisterPropertyChangedCallback(Image.SourceProperty, value.SourceCallbackToken);
				value.SourceCallbackToken = 0L;
			}
			if (value.VisibilityCallbackToken != 0L)
			{
				image.UnregisterPropertyChangedCallback(UIElement.VisibilityProperty, value.VisibilityCallbackToken);
				value.VisibilityCallbackToken = 0L;
			}
			States.Remove(image);
		}
		image.Opacity = 1.0;
	}

	private static void OnSourceChanged(DependencyObject d, DependencyProperty dp)
	{
		if (d is Image image && GetIsFadeInEnabled(image))
		{
			ImageFadeInState value;
			if (IsSpecialImage(image))
			{
				image.Opacity = 1.0;
			}
			else if (States.TryGetValue(image, out value))
			{
				PrepareImageForLoading(image, value);
			}
		}
	}

	private static void OnVisibilityChanged(DependencyObject d, DependencyProperty dp)
	{
		if (d is Image image && GetIsFadeInEnabled(image) && image.Visibility == Visibility.Visible && States.TryGetValue(image, out ImageFadeInState value) && value.HasOpened && image.Opacity < 1.0)
		{
			StartFadeInAnimation(image, value);
		}
	}

	private static Uri? ExtractUri(ImageSource? source)
	{
		if (source is BitmapImage bitmapImage)
		{
			return bitmapImage.UriSource;
		}
		if (source is SvgImageSource svgImageSource)
		{
			return svgImageSource.UriSource;
		}
		return null;
	}

	private static void PrepareImageForLoading(Image image, ImageFadeInState state)
	{
		if (IsSpecialImage(image))
		{
			image.Opacity = 1.0;
			state.IsPendingOpen = false;
		}
		else if (image.Source == null)
		{
			image.Opacity = 1.0;
			state.IsPendingOpen = false;
			state.HasOpened = false;
			state.RetryTimer?.Stop();
			state.RetryTimer = null;
		}
		else
		{
			if (state.LastSource == image.Source)
			{
				return;
			}
			state.LastSource = image.Source;
			state.HasOpened = false;
			state.IsPendingOpen = true;
			if (!state.IsRetrying)
			{
				state.RetryCount = 0;
				state.RetryTimer?.Stop();
				state.RetryTimer = null;
				state.OriginalUri = ExtractUri(image.Source);
			}
			state.IsRetrying = false;
			image.Opacity = 0.0;
			state.SafetyTimer?.Stop();
			DispatcherTimer timer = new DispatcherTimer
			{
				Interval = TimeSpan.FromSeconds(3.5)
			};
			timer.Tick += delegate
			{
				timer.Stop();
				if ((object)state.SafetyTimer == timer)
				{
					state.SafetyTimer = null;
					if (state.IsPendingOpen && state.RetryTimer == null)
					{
						state.IsPendingOpen = false;
						image.Opacity = 1.0;
					}
				}
			};
			state.SafetyTimer = timer;
			timer.Start();
			if (image.Source is BitmapImage { PixelWidth: >0 })
			{
				state.HasOpened = true;
				if (image.IsLoaded && image.Visibility == Visibility.Visible)
				{
					StartFadeInAnimation(image, state);
				}
				else
				{
					image.Opacity = 1.0;
				}
			}
		}
	}

	private static void OnImageOpened(object sender, RoutedEventArgs e)
	{
		if (!(sender is Image image))
		{
			return;
		}
		ImageFadeInState value;
		if (IsSpecialImage(image))
		{
			image.Opacity = 1.0;
		}
		else if (States.TryGetValue(image, out value))
		{
			value.SafetyTimer?.Stop();
			value.SafetyTimer = null;
			value.RetryTimer?.Stop();
			value.RetryTimer = null;
			value.IsPendingOpen = false;
			value.HasOpened = true;
			value.RetryCount = 0;
			value.IsRetrying = false;
			if (image.IsLoaded && image.Visibility == Visibility.Visible)
			{
				StartFadeInAnimation(image, value);
			}
			else
			{
				image.Opacity = 1.0;
			}
		}
		else
		{
			image.Opacity = 1.0;
		}
	}

	private static void OnImageFailed(object sender, ExceptionRoutedEventArgs e)
	{
		Image image = sender as Image;
		if ((object)image == null)
		{
			return;
		}
		if (!States.TryGetValue(image, out ImageFadeInState state))
		{
			image.Opacity = 1.0;
			return;
		}
		state.SafetyTimer?.Stop();
		state.SafetyTimer = null;
		Uri uri = state.OriginalUri ?? ExtractUri(image.Source);
		bool flag = uri != null && uri.IsAbsoluteUri && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);
		if (GetEnableRetry(image) && flag && state.RetryCount < GetMaxRetries(image))
		{
			state.RetryCount++;
			int num = GetRetryDelayMilliseconds(image) * state.RetryCount;
			state.RetryTimer?.Stop();
			DispatcherTimer timer = new DispatcherTimer
			{
				Interval = TimeSpan.FromMilliseconds(num)
			};
			timer.Tick += delegate
			{
				timer.Stop();
				if (!state.IsAttached || state.HasOpened || (object)state.RetryTimer != timer)
				{
					return;
				}
				state.RetryTimer = null;
				try
				{
					state.IsRetrying = true;
					BitmapImage bitmapImage = new BitmapImage
					{
						CreateOptions = BitmapCreateOptions.IgnoreImageCache,
						UriSource = uri
					};
					state.LastSource = bitmapImage;
					image.Opacity = 0.0;
					image.Source = bitmapImage;
				}
				catch
				{
					state.IsRetrying = false;
				}
			};
			state.RetryTimer = timer;
			timer.Start();
		}
		else
		{
			state.IsPendingOpen = false;
			state.HasOpened = false;
			ImageSource fallbackSource = GetFallbackSource(image);
			if (fallbackSource != null && (object)image.Source != fallbackSource)
			{
				state.LastSource = fallbackSource;
				image.Source = fallbackSource;
				StartFadeInAnimation(image, state);
			}
			else
			{
				image.Opacity = 1.0;
			}
		}
	}

	private static void OnImageLoaded(object sender, RoutedEventArgs e)
	{
		if (!(sender is Image image))
		{
			return;
		}
		if (IsSpecialImage(image))
		{
			image.Opacity = 1.0;
		}
		else
		{
			if (!States.TryGetValue(image, out ImageFadeInState value))
			{
				return;
			}
			if (value.HasOpened && image.Visibility == Visibility.Visible && image.Opacity < 1.0)
			{
				StartFadeInAnimation(image, value);
			}
			else if (value.IsPendingOpen && image.Source is BitmapImage { PixelWidth: >0 })
			{
				value.HasOpened = true;
				if (image.Visibility == Visibility.Visible)
				{
					StartFadeInAnimation(image, value);
				}
			}
		}
	}

	private static void OnImageUnloaded(object sender, RoutedEventArgs e)
	{
		if (sender is Image key && States.TryGetValue(key, out ImageFadeInState value))
		{
			value.SafetyTimer?.Stop();
			value.SafetyTimer = null;
			value.RetryTimer?.Stop();
			value.RetryTimer = null;
			value.CurrentStoryboard?.Stop();
			value.CurrentStoryboard = null;
		}
	}

	private static void StartFadeInAnimation(Image image, ImageFadeInState state)
	{
		state.SafetyTimer?.Stop();
		state.SafetyTimer = null;
		state.RetryTimer?.Stop();
		state.RetryTimer = null;
		state.CurrentStoryboard?.Stop();
		state.CurrentStoryboard = null;
		if (!IsAnimationEnabled())
		{
			image.Opacity = 1.0;
			return;
		}
		int durationMilliseconds = GetDurationMilliseconds(image);
		if (durationMilliseconds <= 0)
		{
			image.Opacity = 1.0;
			return;
		}
		DoubleAnimation doubleAnimation = new DoubleAnimation
		{
			From = 0.0,
			To = 1.0,
			Duration = TimeSpan.FromMilliseconds(durationMilliseconds),
			EasingFunction = new CubicEase
			{
				EasingMode = EasingMode.EaseOut
			}
		};
		Storyboard.SetTarget(doubleAnimation, image);
		Storyboard.SetTargetProperty(doubleAnimation, "Opacity");
		Storyboard storyboard = new Storyboard();
		storyboard.Children.Add(doubleAnimation);
		state.CurrentStoryboard = storyboard;
		storyboard.Completed += delegate
		{
			image.Opacity = 1.0;
			if ((object)state.CurrentStoryboard == storyboard)
			{
				state.CurrentStoryboard = null;
			}
		};
		storyboard.Begin();
	}

	private static bool IsAnimationEnabled()
	{
		try
		{
			if ((object)_uiSettings == null)
			{
				_uiSettings = new UISettings();
			}
			return _uiSettings.AnimationsEnabled;
		}
		catch
		{
			return true;
		}
	}

	public static bool IsSpecialImage(Image image)
	{
		if (!GetIsFadeInEnabled(image))
		{
			return true;
		}
		string name = image.Name;
		if (!string.IsNullOrEmpty(name))
		{
			bool flag;
			switch (name)
			{
			case "TitleBarIcon":
			case "GlobalBackgroundImage":
			case "QrCodeImage":
			case "BannerCurrentImage":
			case "BannerIncomingImage":
			case "BgFallbackImage":
				flag = true;
				break;
			default:
				flag = false;
				break;
			}
			if (flag)
			{
				return true;
			}
		}
		if (image.Source is RenderTargetBitmap)
		{
			return true;
		}
		if (image.Source is BitmapImage bitmapImage && bitmapImage.UriSource != null)
		{
			string originalString = bitmapImage.UriSource.OriginalString;
			if (originalString.Contains("WindowIcon.ico", StringComparison.OrdinalIgnoreCase) || originalString.Contains("WindowIcon.png", StringComparison.OrdinalIgnoreCase) || originalString.EndsWith("WindowIcon", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
		}
		return false;
	}
}
