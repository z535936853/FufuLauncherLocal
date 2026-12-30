using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using FufuLauncher.Services.CycleChallenge;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.Media.Imaging;
using WinRT;
using WinRT.FufuLauncherVtableClasses;

namespace FufuLauncher.Views.Controls.CycleChallenge;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.IUIElementOverrides")]
[WinRTExposedType(typeof(FufuLauncher_Views_Controls_CycleChallenge_SpiralAbyssPanelWinRTTypeDetails))]
public sealed class RemoteImage : UserControl, IComponentConnector
{
	public static readonly DependencyProperty SourceProperty = DependencyProperty.Register("Source", typeof(string), typeof(RemoteImage), new PropertyMetadata(string.Empty, OnSourceChanged));

	private CancellationTokenSource? _loadCts;

	private int _loadVersion;

	private string _displayedSource = string.Empty;

	private Uri? _currentRemoteUri;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid RootGrid;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Border PlaceholderBorder;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Image ContentImage;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private FontIcon PlaceholderGlyph;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private bool _contentLoaded;

	public string? Source
	{
		get
		{
			return (string)GetValue(SourceProperty);
		}
		set
		{
			SetValue(SourceProperty, value);
		}
	}

	public RemoteImage()
	{
		InitializeComponent();
		base.Loaded += OnLoaded;
		base.Unloaded += OnUnloaded;
		ContentImage.ImageOpened += OnImageOpened;
		ContentImage.ImageFailed += OnImageFailed;
		base.SizeChanged += OnSizeChanged;
		UpdatePlaceholderGlyphSize();
	}

	private static void OnSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (d is RemoteImage remoteImage)
		{
			remoteImage.Reload(e.NewValue as string);
		}
	}

	private void OnLoaded(object sender, RoutedEventArgs e)
	{
		string b = Source?.Trim() ?? string.Empty;
		if ((object)ContentImage.Source == null || !string.Equals(_displayedSource, b, StringComparison.Ordinal))
		{
			Reload(Source);
		}
	}

	private void OnUnloaded(object sender, RoutedEventArgs e)
	{
		CancelPending();
		_loadVersion++;
	}

	private void Reload(string? source)
	{
		CancelPending();
		int version = ++_loadVersion;
		string text = (_displayedSource = source?.Trim() ?? string.Empty);
		_currentRemoteUri = null;
		if (!base.IsLoaded)
		{
			ShowPlaceholder();
		}
		else if (text.Length == 0)
		{
			ShowPlaceholder();
		}
		else
		{
			LoadAsync(text, version);
		}
	}

	private async Task LoadAsync(string source, int version)
	{
		CancellationTokenSource cts = (_loadCts = new CancellationTokenSource());
		CancellationToken token = cts.Token;
		try
		{
			if (TryBuildLocalUri(source, out Uri uri))
			{
				if (version == _loadVersion && !token.IsCancellationRequested)
				{
					SetBitmap(uri, version);
				}
				return;
			}
			if (!Uri.TryCreate(source, UriKind.Absolute, out Uri result) || !IsHttpUri(result))
			{
				ShowPlaceholder();
				return;
			}
			_currentRemoteUri = result;
			string text = await RemoteImageCache.GetAsync(result, token);
			if (version == _loadVersion && !token.IsCancellationRequested)
			{
				if (string.IsNullOrEmpty(text))
				{
					ShowPlaceholder();
				}
				else
				{
					SetBitmap(new Uri(text), version);
				}
			}
		}
		catch (Exception)
		{
			if (version == _loadVersion)
			{
				ShowPlaceholder();
			}
		}
		finally
		{
			if (_loadCts == cts)
			{
				_loadCts = null;
			}
		}
	}

	private void SetBitmap(Uri uri, int version)
	{
		if (version != _loadVersion)
		{
			return;
		}
		try
		{
			PlaceholderBorder.Visibility = Visibility.Visible;
			ContentImage.Source = new BitmapImage(uri);
		}
		catch (Exception)
		{
			ShowPlaceholder();
		}
	}

	private void OnImageOpened(object sender, RoutedEventArgs e)
	{
		PlaceholderBorder.Visibility = Visibility.Collapsed;
	}

	private void OnImageFailed(object sender, ExceptionRoutedEventArgs e)
	{
		ShowPlaceholder();
		Uri currentRemoteUri = _currentRemoteUri;
		_currentRemoteUri = null;
		if ((object)currentRemoteUri != null)
		{
			RemoteImageCache.Invalidate(currentRemoteUri);
		}
	}

	private void ShowPlaceholder()
	{
		PlaceholderBorder.Visibility = Visibility.Visible;
		ContentImage.Source = null;
	}

	private void CancelPending()
	{
		CancellationTokenSource loadCts = _loadCts;
		_loadCts = null;
		if (loadCts == null)
		{
			return;
		}
		try
		{
			loadCts.Cancel();
		}
		catch (ObjectDisposedException)
		{
		}
	}

	private void OnSizeChanged(object sender, SizeChangedEventArgs e)
	{
		UpdatePlaceholderGlyphSize();
	}

	private void UpdatePlaceholderGlyphSize()
	{
		double num = Math.Min(base.ActualWidth, base.ActualHeight);
		if (double.IsNaN(num) || double.IsInfinity(num) || num <= 0.0)
		{
			num = 24.0;
		}
		PlaceholderGlyph.FontSize = Math.Clamp(num * 0.4, 10.0, 32.0);
	}

	private static bool TryBuildLocalUri(string source, out Uri? uri)
	{
		uri = null;
		if (!source.Contains("://", StringComparison.Ordinal))
		{
			if (source.Length >= 3 && source[1] == ':' && (source[2] == '\\' || source[2] == '/'))
			{
				return Uri.TryCreate(source, UriKind.Absolute, out uri);
			}
			if (source.Length > 2 && source[0] == '\\' && source[1] == '\\')
			{
				return Uri.TryCreate(source, UriKind.Absolute, out uri);
			}
			return Uri.TryCreate("ms-appx:///" + source.TrimStart('/'), UriKind.Absolute, out uri);
		}
		string text = source[..source.IndexOf("://", StringComparison.Ordinal)];
		if (text.Equals("ms-appx", StringComparison.OrdinalIgnoreCase) || text.Equals("ms-appx-web", StringComparison.OrdinalIgnoreCase) || text.Equals("ms-appdata", StringComparison.OrdinalIgnoreCase) || text.Equals("file", StringComparison.OrdinalIgnoreCase))
		{
			return Uri.TryCreate(source, UriKind.Absolute, out uri);
		}
		return false;
	}

	private static bool IsHttpUri(Uri uri)
	{
		if (!string.Equals(uri.Scheme, Uri.UriSchemeHttp, StringComparison.OrdinalIgnoreCase))
		{
			return string.Equals(uri.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///Views/Controls/CycleChallenge/RemoteImage.xaml");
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
			PlaceholderBorder = target.As<Border>();
			break;
		case 4:
			ContentImage = target.As<Image>();
			break;
		case 5:
			PlaceholderGlyph = target.As<FontIcon>();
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
