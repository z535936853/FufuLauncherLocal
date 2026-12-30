using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;
using FufuLauncher.Helpers;
using FufuLauncher.Services.EasterEgg;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.Media.Animation;
using Microsoft.UI.Xaml.Media.Imaging;
using WinRT;
using WinRT.FufuLauncherVtableClasses;
using Windows.Foundation;
using Windows.Graphics.Imaging;
using Windows.Media.Core;
using Windows.Media.Editing;
using Windows.Media.Playback;
using Windows.Storage;

namespace FufuLauncher.Views;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.IUIElementOverrides")]
[WinRTExposedType(typeof(FufuLauncher_Views_PluginPageWinRTTypeDetails))]
public sealed class EasterEggPage : Page, IComponentConnector
{
	private const string HardcodedName = "■■■■■";

	private readonly List<string> _welcomeLines = new List<string>
	{
		"EasterEgg_Welcome_1".GetLocalized(),
		"EasterEgg_Welcome_2".GetLocalized(),
		"EasterEgg_Welcome_3".GetLocalized(),
		"EasterEgg_Welcome_4".GetLocalized(),
		"EasterEgg_Welcome_5".GetLocalized(),
		"EasterEgg_Welcome_6".GetLocalized(),
		"EasterEgg_Welcome_7".GetLocalized(),
		"EasterEgg_Welcome_8".GetLocalized()
	};

	private readonly List<string> _syaLines = new List<string>
	{
		"EasterEgg_Sya_1".GetLocalized(),
		"EasterEgg_Sya_2".GetLocalized(),
		string.Format("EasterEgg_Sya_3_Format".GetLocalized(), "■■■■■"),
		"EasterEgg_Sya_4".GetLocalized(),
		"EasterEgg_Sya_5".GetLocalized(),
		"EasterEgg_Sya_6".GetLocalized(),
		string.Format("EasterEgg_Sya_7_Format".GetLocalized(), "■■■■■"),
		string.Format("EasterEgg_Sya_8_Format".GetLocalized(), "■■■■■"),
		"EasterEgg_Sya_9".GetLocalized(),
		string.Format("EasterEgg_Sya_10_Format".GetLocalized(), "■■■■■")
	};

	private DispatcherTimer _typewriterTimer;

	private MediaPlayer? _musicPlayer;

	private MediaPlayer? _videoPlayer;

	private TypedEventHandler<MediaPlayer, object>? _mediaOpenedHandler;

	private TypedEventHandler<MediaPlayer, MediaPlayerFailedEventArgs>? _mediaFailedHandler;

	private int _currentWelcomeIndex;

	private int _charIndex;

	private bool _isDeleting;

	private bool _isPaused;

	private int _pauseTicks;

	private bool _cleaned;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private MediaPlayerElement BgVideoPlayer;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Image BgFallbackImage;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid AppTitleBar;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock WelcomeText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock SyaShortText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private bool _contentLoaded;

	public UIElement AppTitleBarElement => AppTitleBar;

	public EasterEggPage()
	{
		InitializeComponent();
		InitializeMedia();
		StartTypewriter();
		ShowRandomSyaLine();
	}

	private void Page_Loaded(object sender, RoutedEventArgs e)
	{
		if (_videoPlayer != null && _videoPlayer.PlaybackSession.PlaybackState != MediaPlaybackState.Playing)
		{
			_videoPlayer.IsLoopingEnabled = true;
			_videoPlayer.Play();
		}
	}

	private void Page_Unloaded(object sender, RoutedEventArgs e)
	{
		Cleanup();
	}

	private void InitializeMedia()
	{
		InitializeVideoAsync();
		InitializeMusicAsync();
	}

	private async Task InitializeVideoAsync()
	{
		try
		{
			string videoPath = await EasterEggMediaCache.GetVideoAsync();
			if (videoPath == null || _cleaned)
			{
				return;
			}
			base.DispatcherQueue.TryEnqueue(delegate
			{
				if (!_cleaned)
				{
					CreateVideoPlayer(videoPath);
				}
			});
		}
		catch (Exception)
		{
		}
	}

	private async Task InitializeMusicAsync()
	{
		try
		{
			string musicPath = await EasterEggMediaCache.GetMusicAsync();
			if (musicPath == null || _cleaned)
			{
				return;
			}
			base.DispatcherQueue.TryEnqueue(delegate
			{
				if (!_cleaned)
				{
					CreateMusicPlayer(musicPath);
				}
			});
		}
		catch (Exception)
		{
		}
	}

	private void CreateVideoPlayer(string videoPath)
	{
		try
		{
			_videoPlayer = new MediaPlayer();
			MediaPlayerHelper.DisableSystemMediaControls(_videoPlayer);
			_videoPlayer.Source = MediaSource.CreateFromUri(new Uri(videoPath));
			_videoPlayer.IsLoopingEnabled = true;
			BgVideoPlayer.SetMediaPlayer(_videoPlayer);
			_mediaOpenedHandler = delegate
			{
				base.DispatcherQueue.TryEnqueue(delegate
				{
					if (!_cleaned && _videoPlayer != null)
					{
						_videoPlayer.Play();
					}
				});
			};
			_videoPlayer.MediaOpened += _mediaOpenedHandler;
			_mediaFailedHandler = delegate
			{
				base.DispatcherQueue.TryEnqueue(delegate
				{
					ShowVideoFallbackFrame(videoPath);
				});
			};
			_videoPlayer.MediaFailed += _mediaFailedHandler;
			_videoPlayer.Play();
		}
		catch (Exception)
		{
		}
	}

	private void CreateMusicPlayer(string musicPath)
	{
		try
		{
			_musicPlayer = new MediaPlayer();
			MediaPlayerHelper.DisableSystemMediaControls(_musicPlayer);
			_musicPlayer.Source = MediaSource.CreateFromUri(new Uri(musicPath));
			_musicPlayer.IsLoopingEnabled = true;
			_musicPlayer.Play();
		}
		catch (Exception)
		{
		}
	}

	private void StartTypewriter()
	{
		_typewriterTimer = new DispatcherTimer();
		_typewriterTimer.Interval = TimeSpan.FromMilliseconds(100.0);
		_typewriterTimer.Tick += TypewriterTimer_Tick;
		_typewriterTimer.Start();
	}

	private void TypewriterTimer_Tick(object sender, object e)
	{
		string text = _welcomeLines[_currentWelcomeIndex];
		if (_isPaused)
		{
			_pauseTicks++;
			if (_pauseTicks > 25)
			{
				_isPaused = false;
				_isDeleting = true;
				_pauseTicks = 0;
			}
		}
		else if (!_isDeleting)
		{
			if (_charIndex < text.Length)
			{
				_charIndex++;
				WelcomeText.Text = text.Substring(0, _charIndex) + "_";
			}
			else
			{
				WelcomeText.Text = text;
				_isPaused = true;
			}
		}
		else if (_charIndex > 0)
		{
			_charIndex--;
			WelcomeText.Text = text.Substring(0, _charIndex) + "_";
		}
		else
		{
			_isDeleting = false;
			_currentWelcomeIndex = (_currentWelcomeIndex + 1) % _welcomeLines.Count;
			_charIndex = 0;
			WelcomeText.Text = "";
		}
	}

	private void ShowRandomSyaLine()
	{
		Random random = new Random();
		string text = _syaLines[random.Next(_syaLines.Count)];
		if (string.IsNullOrWhiteSpace(text))
		{
			text = _syaLines[0];
		}
		SyaShortText.Text = text;
		DoubleAnimation doubleAnimation = new DoubleAnimation
		{
			From = 0.0,
			To = 1.0,
			Duration = new Duration(TimeSpan.FromSeconds(3.0)),
			EasingFunction = new SineEase()
		};
		Storyboard storyboard = new Storyboard();
		Storyboard.SetTarget(doubleAnimation, SyaShortText);
		Storyboard.SetTargetProperty(doubleAnimation, "Opacity");
		storyboard.Children.Add(doubleAnimation);
		storyboard.Begin();
	}

	private async void ShowVideoFallbackFrame(string videoPath)
	{
		if (_cleaned)
		{
			return;
		}
		try
		{
			MediaClip mediaClip = await MediaClip.CreateFromFileAsync(await StorageFile.GetFileFromPathAsync(videoPath));
			MediaComposition obj = new MediaComposition
			{
				Clips = { mediaClip }
			};
			TimeSpan originalDuration = mediaClip.OriginalDuration;
			TimeSpan timeFromStart = TimeSpan.FromMilliseconds(new Random().NextDouble() * originalDuration.TotalMilliseconds);
			ImageStream sourceAsync = await obj.GetThumbnailAsync(timeFromStart, 1920, 1080, VideoFramePrecision.NearestKeyFrame);
			BitmapImage bitmap = new BitmapImage();
			await bitmap.SetSourceAsync(sourceAsync);
			BgVideoPlayer.Visibility = Visibility.Collapsed;
			BgFallbackImage.Source = bitmap;
			BgFallbackImage.Visibility = Visibility.Visible;
		}
		catch (Exception)
		{
		}
	}

	public void Cleanup()
	{
		if (_cleaned)
		{
			return;
		}
		_cleaned = true;
		try
		{
			_typewriterTimer?.Stop();
			_typewriterTimer = null;
			MediaPlayer music = _musicPlayer;
			_musicPlayer = null;
			MediaPlayer videoPlayer = _videoPlayer;
			_videoPlayer = null;
			if (videoPlayer != null && _mediaOpenedHandler != null)
			{
				videoPlayer.MediaOpened -= _mediaOpenedHandler;
				_mediaOpenedHandler = null;
			}
			if (videoPlayer != null && _mediaFailedHandler != null)
			{
				videoPlayer.MediaFailed -= _mediaFailedHandler;
				_mediaFailedHandler = null;
			}
			if (BgVideoPlayer != null)
			{
				BgVideoPlayer.SetMediaPlayer(null);
			}
			Task.Run(delegate
			{
				try
				{
					music?.Pause();
					music?.Dispose();
					videoPlayer?.Pause();
					videoPlayer?.Dispose();
				}
				catch
				{
				}
			});
		}
		catch (Exception)
		{
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///Views/Pages/EasterEggPage.xaml");
			Application.LoadComponent(this, resourceLocator, ComponentResourceLocation.Application);
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public void Connect(int connectionId, object target)
	{
		switch (connectionId)
		{
		case 1:
		{
			Page page = target.As<Page>();
			page.Loaded += Page_Loaded;
			page.Unloaded += Page_Unloaded;
			break;
		}
		case 2:
			BgVideoPlayer = target.As<MediaPlayerElement>();
			break;
		case 3:
			BgFallbackImage = target.As<Image>();
			break;
		case 4:
			AppTitleBar = target.As<Grid>();
			break;
		case 5:
			WelcomeText = target.As<TextBlock>();
			break;
		case 6:
			SyaShortText = target.As<TextBlock>();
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
