using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Globalization;
using System.Threading.Tasks;
using Microsoft.UI;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.Media;
using WinRT;
using WinRT.FufuLauncherVtableClasses;
using WinRT.Interop;
using Windows.Graphics;
using Windows.System;

namespace FufuLauncher.Views;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.Markup.IComponentConnector")]
[WinRTExposedType(typeof(FufuLauncher_Views_AboutPage_AboutPage_obj1_BindingsWinRTTypeDetails))]
public sealed class BrowserWindow : Window, IComponentConnector
{
	private AppWindow _appWindow;

	private BrowserConfig _config;

	private string _currentScriptId;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid AppTitleBar;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private WebView2 WebView;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ProgressBar LoadingBar;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ContentDialog SettingsDialog;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ToggleSwitch SettingHighPriorityToggle;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBox SettingRewindBox;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBox SettingForwardBox;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Slider SettingZoomSlider;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBox SettingUrlBox;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBox UrlTextBox;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ToggleButton PinButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private bool _contentLoaded;

	public BrowserWindow()
	{
		InitializeComponent();
		_config = BrowserConfig.Load();
		InitializeWindow();
		InitializeWebView();
		ApplyProcessPriority();
	}

	private void ApplyProcessPriority()
	{
		try
		{
			using Process process = Process.GetCurrentProcess();
			process.PriorityClass = (_config.EnableHighPriority ? ProcessPriorityClass.High : ProcessPriorityClass.Normal);
		}
		catch
		{
		}
	}

	private void InitializeWindow()
	{
		WindowId windowIdFromWindow = Win32Interop.GetWindowIdFromWindow(WindowNative.GetWindowHandle(this));
		_appWindow = AppWindow.GetFromWindowId(windowIdFromWindow);
		base.ExtendsContentIntoTitleBar = true;
		SetTitleBar(AppTitleBar);
		_appWindow.Resize(new SizeInt32(800, 600));
	}

	private async void InitializeWebView()
	{
		await WebView.EnsureCoreWebView2Async();
		LocalWebPolicy.Attach(WebView.CoreWebView2);
		WebView.NavigationStarting += delegate
		{
			LoadingBar.Visibility = Visibility.Visible;
		};
		WebView.NavigationCompleted += async delegate
		{
			LoadingBar.Visibility = Visibility.Collapsed;
			UrlTextBox.Text = WebView.Source.ToString();
			await SetWebZoomAsync(_config.ZoomFactor);
		};
		ApplyScriptsToWebView();
		if (Uri.TryCreate(_config.HomePage, UriKind.Absolute, out Uri result))
		{
			WebView.Source = result;
		}
	}

	private async void ApplyScriptsToWebView()
	{
		if (!(WebView.CoreWebView2 == null))
		{
			if (!string.IsNullOrEmpty(_currentScriptId))
			{
				WebView.CoreWebView2.RemoveScriptToExecuteOnDocumentCreated(_currentScriptId);
			}
			string javaScript = $"\r\n                document.addEventListener('keydown', (e) => {{\r\n                    const videos = document.getElementsByTagName('video');\r\n                    if (videos.length > 0) {{\r\n                        if (e.code === '{_config.RewindKey}') {{\r\n                            for(let v of videos) v.currentTime -= 5;\r\n                        }}\r\n                        else if (e.code === '{_config.FastForwardKey}') {{\r\n                            for(let v of videos) v.currentTime += 5;\r\n                        }}\r\n                    }}\r\n                }});\r\n            ";
			_currentScriptId = await WebView.CoreWebView2.AddScriptToExecuteOnDocumentCreatedAsync(javaScript);
			await SetWebZoomAsync(_config.ZoomFactor);
		}
	}

	private async Task SetWebZoomAsync(double zoom)
	{
		if (WebView.CoreWebView2 != null)
		{
			string javaScript = "if (document.body) document.body.style.zoom = '" + zoom.ToString(CultureInfo.InvariantCulture) + "';";
			try
			{
				await WebView.CoreWebView2.ExecuteScriptAsync(javaScript);
			}
			catch
			{
			}
		}
	}

	private async void Settings_Click(object sender, RoutedEventArgs e)
	{
		SettingUrlBox.Text = _config.HomePage;
		SettingZoomSlider.Value = _config.ZoomFactor;
		SettingRewindBox.Text = _config.RewindKey;
		SettingForwardBox.Text = _config.FastForwardKey;
		SettingHighPriorityToggle.IsOn = _config.EnableHighPriority;
		SettingsDialog.XamlRoot = base.Content.XamlRoot;
		if (await SettingsDialog.ShowAsync() == ContentDialogResult.Primary)
		{
			_config.HomePage = SettingUrlBox.Text;
			_config.ZoomFactor = SettingZoomSlider.Value;
			_config.RewindKey = SettingRewindBox.Text;
			_config.FastForwardKey = SettingForwardBox.Text;
			_config.EnableHighPriority = SettingHighPriorityToggle.IsOn;
			_config.Save();
			ApplyProcessPriority();
			ApplyScriptsToWebView();
		}
	}

	private void PinButton_Click(object sender, RoutedEventArgs e)
	{
		if (_appWindow.Presenter is OverlappedPresenter overlappedPresenter)
		{
			overlappedPresenter.IsAlwaysOnTop = (sender as ToggleButton).IsChecked == true;
			PinButton.Background = (overlappedPresenter.IsAlwaysOnTop ? ((Brush)Application.Current.Resources["AccentFillColorDefaultBrush"]) : ((Brush)Application.Current.Resources["SubtleFillColorTransparentBrush"]));
		}
	}

	private void UrlTextBox_KeyDown(object sender, KeyRoutedEventArgs e)
	{
		if (e.Key == VirtualKey.Enter)
		{
			string text = UrlTextBox.Text;
			if (!text.StartsWith("http") && !text.StartsWith("https"))
			{
				text = "https://" + text;
			}
			try
			{
				WebView.Source = new Uri(text);
			}
			catch
			{
			}
		}
	}

	private void Refresh_Click(object sender, RoutedEventArgs e)
	{
		WebView.Reload();
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///Views/Windows/BrowserWindow.xaml");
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
			AppTitleBar = target.As<Grid>();
			break;
		case 3:
			WebView = target.As<WebView2>();
			break;
		case 4:
			LoadingBar = target.As<ProgressBar>();
			break;
		case 5:
			SettingsDialog = target.As<ContentDialog>();
			break;
		case 6:
			SettingHighPriorityToggle = target.As<ToggleSwitch>();
			break;
		case 7:
			SettingRewindBox = target.As<TextBox>();
			break;
		case 8:
			SettingForwardBox = target.As<TextBox>();
			break;
		case 9:
			SettingZoomSlider = target.As<Slider>();
			break;
		case 10:
			SettingUrlBox = target.As<TextBox>();
			break;
		case 11:
			UrlTextBox = target.As<TextBox>();
			UrlTextBox.KeyDown += UrlTextBox_KeyDown;
			break;
		case 12:
			target.As<Button>().Click += Refresh_Click;
			break;
		case 13:
			target.As<Button>().Click += Settings_Click;
			break;
		case 14:
			PinButton = target.As<ToggleButton>();
			PinButton.Click += PinButton_Click;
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
