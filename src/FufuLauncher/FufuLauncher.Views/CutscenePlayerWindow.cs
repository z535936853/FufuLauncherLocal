using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FufuLauncher.Helpers;
using FufuLauncher.Services.GameServer;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Markup;
using WinRT;
using WinRT.FufuLauncherVtableClasses;
using Windows.Graphics;
using Windows.Media.Core;
using Windows.Media.Playback;
using Windows.Storage;
using Windows.System;

namespace FufuLauncher.Views;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.Markup.IComponentConnector")]
[WinRTExposedType(typeof(FufuLauncher_Views_AboutPage_AboutPage_obj1_BindingsWinRTTypeDetails))]
internal sealed class CutscenePlayerWindow : Window, IComponentConnector
{
	private readonly string _mkvPath;

	private readonly string _cacheDir;

	private readonly string? _ffmpegPath;

	private readonly IReadOnlyList<CutsceneAudioTrack> _audioTracks;

	private readonly IReadOnlyList<CutsceneExtractedSubtitleTrack> _subtitleTracks;

	private readonly Func<Task>? _onExportRequested;

	private MediaPlayer? _player;

	private MediaSource? _mediaSource;

	private MediaPlaybackItem? _playbackItem;

	private DispatcherTimer? _positionTimer;

	private DispatcherTimer? _hudHideTimer;

	private DispatcherTimer? _spaceHoldTimer;

	private CancellationTokenSource? _transcodeCts;

	private IReadOnlyList<CutsceneSubtitleCue> _activeCues = Array.Empty<CutsceneSubtitleCue>();

	private string _currentVideoPath;

	private bool _hasAttemptedMp4Fallback;

	private bool _closed;

	private bool _updatingTimeline;

	private bool _isFullscreen;

	private bool _isSpaceDown;

	private bool _isSpaceFastForward;

	private double _normalPlaybackRate = 1.0;

	private double _lastNonZeroVolume = 1.0;

	private int _preferredAudioIndex;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid RootGrid;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private MediaPlayerElement PlayerElement;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Border CanvasHitArea;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Border FastForwardBadge;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid SubtitleContainer;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Border StatusOverlay;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid HudOverlay;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid AppTitleBar;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ComboBox SpeedSelector;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ComboBox AudioTrackSelector;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ComboBox SubtitleTrackSelector;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button ExportButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button FullscreenButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private SymbolIcon FullscreenIcon;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button PlayPauseButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button MuteButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Slider VolumeSlider;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private SymbolIcon VolumeIcon;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private SymbolIcon PlayPauseIcon;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock CurrentTimeText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Slider TimelineSlider;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock DurationTimeText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock PlayerTitleText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock PlayerSubtitleText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ProgressRing StatusRing;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock StatusOverlayText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button RetryTranscodeButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock SubtitleShadowText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock SubtitleText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private bool _contentLoaded;

	public CutscenePlayerWindow(string title, string subtitle, string mkvPath, string cacheDir, string? ffmpegPath, IReadOnlyList<CutsceneAudioTrack> audioTracks, IReadOnlyList<CutsceneExtractedSubtitleTrack> subtitleTracks, Func<Task>? onExportRequested = null)
	{
		InitializeComponent();
		_mkvPath = mkvPath;
		_currentVideoPath = mkvPath;
		_cacheDir = cacheDir;
		_ffmpegPath = ffmpegPath;
		_audioTracks = audioTracks;
		_subtitleTracks = subtitleTracks;
		_onExportRequested = onExportRequested;
		base.Title = title;
		PlayerTitleText.Text = title;
		PlayerSubtitleText.Text = subtitle;
		RootGrid.RequestedTheme = ElementTheme.Dark;
		base.ExtendsContentIntoTitleBar = true;
		SetTitleBar(AppTitleBar);
		RectInt32 workArea = DisplayArea.GetFromWindowId(base.AppWindow.Id, DisplayAreaFallback.Primary).WorkArea;
		int num = Math.Min(1280, workArea.Width - 48);
		int num2 = Math.Min(760, workArea.Height - 48);
		base.AppWindow.MoveAndResize(new RectInt32(workArea.X + (workArea.Width - num) / 2, workArea.Y + (workArea.Height - num2) / 2, num, num2));
		ExportButton.Visibility = ((onExportRequested == null) ? Visibility.Collapsed : Visibility.Visible);
		InitializeSelectors();
		InitializeTimers();
		base.Closed += OnWindowClosed;
		LoadMediaAsync(_mkvPath);
	}

	private void InitializeSelectors()
	{
		if (_audioTracks.Count > 0)
		{
			AudioTrackSelector.ItemsSource = _audioTracks.Select(CutsceneResourcesWindow.GetAudioTrackLabel).ToArray();
			_preferredAudioIndex = FindPreferredAudioIndex();
			AudioTrackSelector.SelectedIndex = _preferredAudioIndex;
			AudioTrackSelector.Visibility = ((_audioTracks.Count <= 1) ? Visibility.Collapsed : Visibility.Visible);
		}
		if (_subtitleTracks.Count > 0)
		{
			List<string> list = new List<string> { "Cutscene_PlayerSubtitleOff".GetLocalized() };
			list.AddRange(_subtitleTracks.Select((CutsceneExtractedSubtitleTrack t) => GetSubtitleLabel(t.Track)));
			SubtitleTrackSelector.ItemsSource = list;
			int num = FindPreferredSubtitleIndex();
			SubtitleTrackSelector.SelectedIndex = ((num >= 0) ? (num + 1) : 0);
			SubtitleTrackSelector.Visibility = Visibility.Visible;
			ApplySubtitleSelection();
		}
	}

	private void InitializeTimers()
	{
		_positionTimer = new DispatcherTimer
		{
			Interval = TimeSpan.FromMilliseconds(50.0)
		};
		_positionTimer.Tick += delegate
		{
			UpdatePlaybackProgress();
		};
		_positionTimer.Start();
		_hudHideTimer = new DispatcherTimer
		{
			Interval = TimeSpan.FromSeconds(3.0)
		};
		_hudHideTimer.Tick += delegate
		{
			_hudHideTimer?.Stop();
			if (!_closed)
			{
				MediaPlayer? player = _player;
				if ((object)player != null && player.PlaybackSession.PlaybackState == MediaPlaybackState.Playing)
				{
					HudOverlay.Opacity = 0.0;
				}
			}
		};
		_spaceHoldTimer = new DispatcherTimer
		{
			Interval = TimeSpan.FromMilliseconds(220.0)
		};
		_spaceHoldTimer.Tick += delegate
		{
			_spaceHoldTimer?.Stop();
			if (_isSpaceDown && (object)_player != null && !_closed)
			{
				_isSpaceFastForward = true;
				_player.PlaybackSession.PlaybackRate = 3.0;
				FastForwardBadge.Visibility = Visibility.Visible;
				if (_player.PlaybackSession.PlaybackState != MediaPlaybackState.Playing)
				{
					_player.Play();
				}
			}
		};
	}

	private async Task LoadMediaAsync(string path)
	{
		if (_closed)
		{
			return;
		}
		DisposePlayer();
		HideStatusOverlay();
		try
		{
			StorageFile file = await StorageFile.GetFileFromPathAsync(path);
			if (_closed)
			{
				return;
			}
			MediaSource mediaSource = MediaSource.CreateFromStorageFile(file);
			MediaPlaybackItem mediaPlaybackItem = new MediaPlaybackItem(mediaSource);
			MediaPlayer player = new MediaPlayer
			{
				AutoPlay = true,
				Volume = VolumeSlider.Value / 100.0
			};
			_mediaSource = mediaSource;
			_playbackItem = mediaPlaybackItem;
			_player = player;
			mediaPlaybackItem.AudioTracksChanged += delegate
			{
				base.DispatcherQueue.TryEnqueue(ApplySelectedAudioTrack);
			};
			player.MediaOpened += delegate
			{
				base.DispatcherQueue.TryEnqueue(delegate
				{
					if (!_closed)
					{
						ApplySelectedAudioTrack();
						player.PlaybackSession.PlaybackRate = _normalPlaybackRate;
						ResetHudTimer();
					}
				});
			};
			player.PlaybackSession.PlaybackStateChanged += delegate
			{
				base.DispatcherQueue.TryEnqueue(UpdatePlayStateUi);
			};
			player.MediaFailed += delegate
			{
				base.DispatcherQueue.TryEnqueue(delegate
				{
					HandleMediaFailedAsync();
				});
			};
			PlayerElement.SetMediaPlayer(player);
			player.Source = mediaPlaybackItem;
		}
		catch (Exception ex)
		{
			_ = ex;
			await HandleMediaFailedAsync();
		}
	}

	private async Task HandleMediaFailedAsync()
	{
		if (_closed)
		{
			return;
		}
		if (!_hasAttemptedMp4Fallback && _ffmpegPath != null)
		{
			_hasAttemptedMp4Fallback = true;
			string text = Path.Combine(_cacheDir, Path.GetFileNameWithoutExtension(_mkvPath) + ".preview.mp4");
			if (!File.Exists(text) || new FileInfo(text).Length <= 0)
			{
				await TranscodeAndPlayMp4Async(text);
				return;
			}
			_currentVideoPath = text;
			await LoadMediaAsync(text);
		}
		else
		{
			ShowStatusOverlay("Cutscene_PlayCodecFailed".GetLocalized(), showRing: false, _ffmpegPath != null && !_hasAttemptedMp4Fallback);
		}
	}

	private async Task TranscodeAndPlayMp4Async(string cachedMp4)
	{
		if (_ffmpegPath == null || _closed)
		{
			return;
		}
		_transcodeCts?.Cancel();
		_transcodeCts?.Dispose();
		_transcodeCts = new CancellationTokenSource();
		CancellationToken token = _transcodeCts.Token;
		ShowStatusOverlay("Cutscene_AutoTranscoding".GetLocalized(), showRing: true, showRetryButton: false);
		string tempMp4 = Path.Combine(_cacheDir, $".preview-{Guid.NewGuid():N}.mp4");
		try
		{
			await CutsceneMediaService.ConvertToMp4Async(_ffmpegPath, _mkvPath, tempMp4, token);
			token.ThrowIfCancellationRequested();
			if (File.Exists(tempMp4) && new FileInfo(tempMp4).Length > 0)
			{
				File.Move(tempMp4, cachedMp4, overwrite: true);
				_currentVideoPath = cachedMp4;
				await LoadMediaAsync(cachedMp4);
				return;
			}
		}
		catch (OperationCanceledException) when (token.IsCancellationRequested)
		{
			return;
		}
		catch (Exception)
		{
		}
		finally
		{
			try
			{
				if (File.Exists(tempMp4))
				{
					File.Delete(tempMp4);
				}
			}
			catch
			{
			}
		}
		if (!_closed)
		{
			ShowStatusOverlay("Cutscene_Mp4Unavailable".GetLocalized(), showRing: false, showRetryButton: false);
		}
	}

	private void ApplySelectedAudioTrack()
	{
		if ((object)_playbackItem != null)
		{
			int num = ((AudioTrackSelector.SelectedIndex >= 0) ? AudioTrackSelector.SelectedIndex : _preferredAudioIndex);
			if (num >= 0 && num < _playbackItem.AudioTracks.Count)
			{
				_playbackItem.AudioTracks.SelectedIndex = num;
			}
		}
	}

	private void UpdatePlaybackProgress()
	{
		if (!_closed && (object)_player != null)
		{
			TimeSpan naturalDuration = _player.PlaybackSession.NaturalDuration;
			TimeSpan position = _player.PlaybackSession.Position;
			if (naturalDuration.TotalSeconds > 0.0)
			{
				_updatingTimeline = true;
				TimelineSlider.Maximum = naturalDuration.TotalSeconds;
				TimelineSlider.Value = Math.Clamp(position.TotalSeconds, 0.0, naturalDuration.TotalSeconds);
				_updatingTimeline = false;
				CurrentTimeText.Text = FormatTime(position);
				DurationTimeText.Text = FormatTime(naturalDuration);
			}
			UpdateSubtitleOverlay(position);
		}
	}

	private void UpdateSubtitleOverlay(TimeSpan position)
	{
		if (_activeCues.Count == 0)
		{
			if (SubtitleContainer.Visibility != Visibility.Collapsed)
			{
				SubtitleContainer.Visibility = Visibility.Collapsed;
			}
			return;
		}
		string text = FindCueText(_activeCues, position);
		if (string.IsNullOrEmpty(text))
		{
			SubtitleContainer.Visibility = Visibility.Collapsed;
			return;
		}
		SubtitleText.Text = text;
		SubtitleShadowText.Text = text;
		SubtitleContainer.Visibility = Visibility.Visible;
	}

	private static string? FindCueText(IReadOnlyList<CutsceneSubtitleCue> cues, TimeSpan position)
	{
		int num = 0;
		int num2 = cues.Count - 1;
		int num3 = -1;
		while (num <= num2)
		{
			int num4 = num + (num2 - num) / 2;
			if (cues[num4].Start <= position)
			{
				num3 = num4;
				num = num4 + 1;
			}
			else
			{
				num2 = num4 - 1;
			}
		}
		if (num3 < 0)
		{
			return null;
		}
		for (int num5 = num3; num5 >= Math.Max(0, num3 - 4); num5--)
		{
			if (cues[num5].Start <= position && position <= cues[num5].End)
			{
				return cues[num5].Text;
			}
		}
		return null;
	}

	private void UpdatePlayStateUi()
	{
		if ((object)_player != null)
		{
			bool flag = _player.PlaybackSession.PlaybackState == MediaPlaybackState.Playing;
			PlayPauseIcon.Symbol = (flag ? Symbol.Pause : Symbol.Play);
			if (!flag)
			{
				ShowHud();
			}
			else
			{
				ResetHudTimer();
			}
		}
	}

	private void OnPlayPauseClick(object sender, RoutedEventArgs e)
	{
		TogglePlayPause();
	}

	private void OnCanvasTapped(object sender, TappedRoutedEventArgs e)
	{
		RootGrid.Focus(FocusState.Programmatic);
		TogglePlayPause();
	}

	private void OnCanvasDoubleTapped(object sender, DoubleTappedRoutedEventArgs e)
	{
		ToggleFullscreen();
	}

	private void TogglePlayPause()
	{
		if ((object)_player != null)
		{
			if (_player.PlaybackSession.PlaybackState == MediaPlaybackState.Playing)
			{
				_player.Pause();
			}
			else
			{
				_player.Play();
			}
			ResetHudTimer();
		}
	}

	private void OnSeekBackClick(object sender, RoutedEventArgs e)
	{
		SeekBy(TimeSpan.FromSeconds(-5.0));
	}

	private void OnSeekForwardClick(object sender, RoutedEventArgs e)
	{
		SeekBy(TimeSpan.FromSeconds(5.0));
	}

	private void SeekBy(TimeSpan delta)
	{
		if ((object)_player != null)
		{
			TimeSpan naturalDuration = _player.PlaybackSession.NaturalDuration;
			TimeSpan timeSpan = _player.PlaybackSession.Position + delta;
			if (timeSpan < TimeSpan.Zero)
			{
				timeSpan = TimeSpan.Zero;
			}
			if (naturalDuration > TimeSpan.Zero && timeSpan > naturalDuration)
			{
				timeSpan = naturalDuration;
			}
			_player.PlaybackSession.Position = timeSpan;
			ResetHudTimer();
		}
	}

	private void OnTimelineValueChanged(object sender, RangeBaseValueChangedEventArgs e)
	{
		if (!_updatingTimeline && (object)_player != null)
		{
			_player.PlaybackSession.Position = TimeSpan.FromSeconds(e.NewValue);
			ResetHudTimer();
		}
	}

	private void OnTimelinePointerReleased(object sender, PointerRoutedEventArgs e)
	{
		ResetHudTimer();
	}

	private void OnVolumeChanged(object sender, RangeBaseValueChangedEventArgs e)
	{
		if ((object)_player != null)
		{
			double num = Math.Clamp(e.NewValue / 100.0, 0.0, 1.0);
			_player.Volume = num;
			_player.IsMuted = num <= 0.001;
			if (num > 0.001)
			{
				_lastNonZeroVolume = num;
			}
			VolumeIcon.Symbol = (_player.IsMuted ? Symbol.Mute : Symbol.Volume);
		}
	}

	private void OnMuteClick(object sender, RoutedEventArgs e)
	{
		if ((object)_player != null)
		{
			if (_player.IsMuted || _player.Volume <= 0.001)
			{
				double num = ((_lastNonZeroVolume > 0.05) ? _lastNonZeroVolume : 1.0);
				VolumeSlider.Value = num * 100.0;
			}
			else
			{
				_lastNonZeroVolume = _player.Volume;
				VolumeSlider.Value = 0.0;
			}
		}
	}

	private void OnSpeedChanged(object sender, SelectionChangedEventArgs e)
	{
		if (SpeedSelector.SelectedItem is ComboBoxItem { Tag: string tag } && double.TryParse(tag, NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
		{
			_normalPlaybackRate = result;
			if ((object)_player != null && !_isSpaceFastForward)
			{
				_player.PlaybackSession.PlaybackRate = result;
			}
		}
	}

	private void OnAudioTrackChanged(object sender, SelectionChangedEventArgs e)
	{
		ApplySelectedAudioTrack();
	}

	private void OnSubtitleTrackChanged(object sender, SelectionChangedEventArgs e)
	{
		ApplySubtitleSelection();
	}

	private void ApplySubtitleSelection()
	{
		int selectedIndex = SubtitleTrackSelector.SelectedIndex;
		if (selectedIndex <= 0 || selectedIndex - 1 >= _subtitleTracks.Count)
		{
			_activeCues = Array.Empty<CutsceneSubtitleCue>();
			SubtitleContainer.Visibility = Visibility.Collapsed;
			return;
		}
		_activeCues = _subtitleTracks[selectedIndex - 1].Cues;
		if ((object)_player != null)
		{
			UpdateSubtitleOverlay(_player.PlaybackSession.Position);
		}
	}

	private void OnFullscreenClick(object sender, RoutedEventArgs e)
	{
		ToggleFullscreen();
	}

	private void ToggleFullscreen()
	{
		_isFullscreen = !_isFullscreen;
		base.AppWindow.SetPresenter(_isFullscreen ? AppWindowPresenterKind.FullScreen : AppWindowPresenterKind.Overlapped);
		FullscreenIcon.Symbol = (_isFullscreen ? Symbol.BackToWindow : Symbol.FullScreen);
		ResetHudTimer();
	}

	private async void OnExportClick(object sender, RoutedEventArgs e)
	{
		if (_onExportRequested != null)
		{
			MediaPlayer? player = _player;
			if ((object)player != null && player.PlaybackSession.PlaybackState == MediaPlaybackState.Playing)
			{
				_player.Pause();
			}
			await _onExportRequested();
		}
	}

	private void OnRetryTranscodeClick(object sender, RoutedEventArgs e)
	{
		string cachedMp = Path.Combine(_cacheDir, Path.GetFileNameWithoutExtension(_mkvPath) + ".preview.mp4");
		_hasAttemptedMp4Fallback = true;
		TranscodeAndPlayMp4Async(cachedMp);
	}

	private void OnRootPointerMoved(object sender, PointerRoutedEventArgs e)
	{
		ResetHudTimer();
	}

	private void OnRootKeyDown(object sender, KeyRoutedEventArgs e)
	{
		switch (e.Key)
		{
		case VirtualKey.Space:
			if (!_isSpaceDown)
			{
				_isSpaceDown = true;
				_isSpaceFastForward = false;
				_spaceHoldTimer?.Start();
			}
			e.Handled = true;
			break;
		case VirtualKey.Left:
			SeekBy(TimeSpan.FromSeconds(-5.0));
			e.Handled = true;
			break;
		case VirtualKey.Right:
			SeekBy(TimeSpan.FromSeconds(5.0));
			e.Handled = true;
			break;
		case VirtualKey.Up:
			VolumeSlider.Value = Math.Min(100.0, VolumeSlider.Value + 5.0);
			e.Handled = true;
			break;
		case VirtualKey.Down:
			VolumeSlider.Value = Math.Max(0.0, VolumeSlider.Value - 5.0);
			e.Handled = true;
			break;
		case VirtualKey.F:
		case VirtualKey.F11:
			ToggleFullscreen();
			e.Handled = true;
			break;
		case VirtualKey.Escape:
			if (_isFullscreen)
			{
				ToggleFullscreen();
			}
			else
			{
				Close();
			}
			e.Handled = true;
			break;
		}
	}

	private void OnRootKeyUp(object sender, KeyRoutedEventArgs e)
	{
		if (e.Key != VirtualKey.Space)
		{
			return;
		}
		_spaceHoldTimer?.Stop();
		_isSpaceDown = false;
		if (_isSpaceFastForward)
		{
			_isSpaceFastForward = false;
			FastForwardBadge.Visibility = Visibility.Collapsed;
			if ((object)_player != null)
			{
				_player.PlaybackSession.PlaybackRate = _normalPlaybackRate;
			}
		}
		else
		{
			TogglePlayPause();
		}
		e.Handled = true;
	}

	private void ShowHud()
	{
		_hudHideTimer?.Stop();
		HudOverlay.Opacity = 1.0;
	}

	private void ResetHudTimer()
	{
		HudOverlay.Opacity = 1.0;
		_hudHideTimer?.Stop();
		MediaPlayer? player = _player;
		if ((object)player != null && player.PlaybackSession.PlaybackState == MediaPlaybackState.Playing)
		{
			_hudHideTimer?.Start();
		}
	}

	private void ShowStatusOverlay(string message, bool showRing, bool showRetryButton)
	{
		StatusOverlayText.Text = message;
		StatusRing.IsActive = showRing;
		StatusRing.Visibility = ((!showRing) ? Visibility.Collapsed : Visibility.Visible);
		RetryTranscodeButton.Visibility = ((!showRetryButton) ? Visibility.Collapsed : Visibility.Visible);
		StatusOverlay.Visibility = Visibility.Visible;
	}

	private void HideStatusOverlay()
	{
		StatusRing.IsActive = false;
		StatusOverlay.Visibility = Visibility.Collapsed;
	}

	private int FindPreferredAudioIndex()
	{
		string? currentCulture = ResourceExtensions.CurrentCulture;
		string text = ((currentCulture != null) ? currentCulture.Split('-')[0].ToLowerInvariant() : null) ?? "zh";
		for (int i = 0; i < _audioTracks.Count; i++)
		{
			string? language = _audioTracks[i].Language;
			string text2 = ((language != null) ? language.Split('-')[0].ToLowerInvariant() : null);
			bool flag = text2 != null;
			if (flag)
			{
				bool flag2 = text == "zh";
				if (flag2)
				{
					bool flag3;
					switch (text2)
					{
					case "zh":
					case "zho":
					case "chi":
						flag3 = true;
						break;
					default:
						flag3 = false;
						break;
					}
					flag2 = flag3;
				}
				bool flag4 = flag2;
				if (!flag4)
				{
					bool flag3 = text == "en";
					if (flag3)
					{
						bool flag5 = ((text2 == "en" || text2 == "eng") ? true : false);
						flag3 = flag5;
					}
					flag4 = flag3;
				}
				bool flag6 = flag4;
				if (!flag6)
				{
					bool flag3 = text == "ja";
					if (flag3)
					{
						bool flag5 = ((text2 == "ja" || text2 == "jpn") ? true : false);
						flag3 = flag5;
					}
					flag6 = flag3;
				}
				bool flag7 = flag6;
				if (!flag7)
				{
					bool flag3 = text == "ko";
					if (flag3)
					{
						bool flag5 = ((text2 == "ko" || text2 == "kor") ? true : false);
						flag3 = flag5;
					}
					flag7 = flag3;
				}
				flag = flag7;
			}
			if (flag)
			{
				return i;
			}
		}
		return 0;
	}

	private int FindPreferredSubtitleIndex()
	{
		string[] array = (ResourceExtensions.CurrentCulture ?? "zh-CN") switch
		{
			"zh-TW" => new string[3] { "cht", "zh-hant", "zh" }, 
			"zh-CN" => new string[3] { "chs", "zh-hans", "zh" }, 
			"ja-JP" => new string[3] { "jp", "ja", "jpn" }, 
			"ko-KR" => new string[3] { "kr", "ko", "kor" }, 
			_ => new string[2] { "en", "eng" }, 
		};
		foreach (string text in array)
		{
			for (int j = 0; j < _subtitleTracks.Count; j++)
			{
				string text2 = _subtitleTracks[j].Track.Language?.ToLowerInvariant();
				if (text2 != null && (text2 == text || text2.StartsWith(text, StringComparison.Ordinal)))
				{
					return j;
				}
			}
		}
		if (_subtitleTracks.Count <= 0)
		{
			return -1;
		}
		return 0;
	}

	private static string GetSubtitleLabel(CutsceneSubtitleTrack track)
	{
		string text;
		switch (track.Language?.ToLowerInvariant())
		{
		case "chs":
		case "zh-hans":
		case "zh-cn":
			text = "简体中文";
			break;
		case "cht":
		case "zh-hant":
		case "zh-tw":
			text = "繁體中文";
			break;
		case "zho":
		case "chi":
		case "zh":
			text = "Cutscene_VoiceChinese".GetLocalized();
			break;
		case "eng":
		case "en-us":
		case "en":
			text = "Cutscene_VoiceEnglish".GetLocalized();
			break;
		case "jpn":
		case "ja":
		case "jp":
			text = "Cutscene_VoiceJapanese".GetLocalized();
			break;
		case "kor":
		case "ko":
		case "kr":
			text = "Cutscene_VoiceKorean".GetLocalized();
			break;
		default:
			text = null;
			break;
		}
		return text ?? track.Name ?? track.Language ?? $"字幕 {track.Index + 1}";
	}

	private static string FormatTime(TimeSpan time)
	{
		if (!(time.TotalHours >= 1.0))
		{
			return time.ToString("mm\\:ss");
		}
		return time.ToString("h\\:mm\\:ss");
	}

	private void DisposePlayer()
	{
		PlayerElement.SetMediaPlayer(null);
		_player?.Dispose();
		_player = null;
		_playbackItem = null;
		_mediaSource?.Dispose();
		_mediaSource = null;
	}

	private void OnWindowClosed(object sender, WindowEventArgs args)
	{
		_closed = true;
		_transcodeCts?.Cancel();
		_transcodeCts?.Dispose();
		_positionTimer?.Stop();
		_hudHideTimer?.Stop();
		_spaceHoldTimer?.Stop();
		DisposePlayer();
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///Views/Windows/CutscenePlayerWindow.xaml");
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
			RootGrid.PointerMoved += OnRootPointerMoved;
			RootGrid.KeyDown += OnRootKeyDown;
			RootGrid.KeyUp += OnRootKeyUp;
			break;
		case 3:
			PlayerElement = target.As<MediaPlayerElement>();
			break;
		case 4:
			CanvasHitArea = target.As<Border>();
			CanvasHitArea.Tapped += OnCanvasTapped;
			CanvasHitArea.DoubleTapped += OnCanvasDoubleTapped;
			break;
		case 5:
			FastForwardBadge = target.As<Border>();
			break;
		case 6:
			SubtitleContainer = target.As<Grid>();
			break;
		case 7:
			StatusOverlay = target.As<Border>();
			break;
		case 8:
			HudOverlay = target.As<Grid>();
			break;
		case 9:
			AppTitleBar = target.As<Grid>();
			break;
		case 10:
			SpeedSelector = target.As<ComboBox>();
			SpeedSelector.SelectionChanged += OnSpeedChanged;
			break;
		case 11:
			AudioTrackSelector = target.As<ComboBox>();
			AudioTrackSelector.SelectionChanged += OnAudioTrackChanged;
			break;
		case 12:
			SubtitleTrackSelector = target.As<ComboBox>();
			SubtitleTrackSelector.SelectionChanged += OnSubtitleTrackChanged;
			break;
		case 13:
			ExportButton = target.As<Button>();
			ExportButton.Click += OnExportClick;
			break;
		case 14:
			FullscreenButton = target.As<Button>();
			FullscreenButton.Click += OnFullscreenClick;
			break;
		case 15:
			FullscreenIcon = target.As<SymbolIcon>();
			break;
		case 16:
			PlayPauseButton = target.As<Button>();
			PlayPauseButton.Click += OnPlayPauseClick;
			break;
		case 17:
			target.As<Button>().Click += OnSeekBackClick;
			break;
		case 18:
			target.As<Button>().Click += OnSeekForwardClick;
			break;
		case 19:
			MuteButton = target.As<Button>();
			MuteButton.Click += OnMuteClick;
			break;
		case 20:
			VolumeSlider = target.As<Slider>();
			VolumeSlider.ValueChanged += OnVolumeChanged;
			break;
		case 21:
			VolumeIcon = target.As<SymbolIcon>();
			break;
		case 22:
			PlayPauseIcon = target.As<SymbolIcon>();
			break;
		case 23:
			CurrentTimeText = target.As<TextBlock>();
			break;
		case 24:
			TimelineSlider = target.As<Slider>();
			TimelineSlider.PointerCaptureLost += OnTimelinePointerReleased;
			TimelineSlider.ValueChanged += OnTimelineValueChanged;
			break;
		case 25:
			DurationTimeText = target.As<TextBlock>();
			break;
		case 26:
			PlayerTitleText = target.As<TextBlock>();
			break;
		case 27:
			PlayerSubtitleText = target.As<TextBlock>();
			break;
		case 28:
			StatusRing = target.As<ProgressRing>();
			break;
		case 29:
			StatusOverlayText = target.As<TextBlock>();
			break;
		case 30:
			RetryTranscodeButton = target.As<Button>();
			RetryTranscodeButton.Click += OnRetryTranscodeClick;
			break;
		case 31:
			SubtitleShadowText = target.As<TextBlock>();
			break;
		case 32:
			SubtitleText = target.As<TextBlock>();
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
