using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using FufuLauncher.Contracts.Services;
using FufuLauncher.Helpers;
using FufuLauncher.Models;
using Microsoft.UI;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.Media;
using Microsoft.Web.WebView2.Core;
using WinRT;
using WinRT.FufuLauncherVtableClasses;
using Windows.Graphics;
using Windows.UI;

namespace FufuLauncher.Views;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.Markup.IComponentConnector")]
[WinRTExposedType(typeof(FufuLauncher_Views_AboutPage_AboutPage_obj1_BindingsWinRTTypeDetails))]
public sealed class CloudCaptchaWindow : Window, IComponentConnector
{
	private readonly Uri _captchaUri;

	private readonly string _resultPathHint;

	private readonly SemaphoreSlim _pollSemaphore = new SemaphoreSlim(1, 1);

	private readonly CancellationTokenSource _cts = new CancellationTokenSource();

	private readonly Func<Task<bool>> _tryConsumePollAsync;

	private bool _finished;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid RootGrid;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Border AppTitleBar;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ProgressRing LoadingRing;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private WebView2 CaptchaWebView;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock StatusTextBlock;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button OpenExternalBtn;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private bool _contentLoaded;

	private CloudCaptchaWindow(Uri captchaUri, string resultPathHint, Func<Task<bool>> tryConsumePollAsync)
	{
		_captchaUri = captchaUri;
		_resultPathHint = (string.IsNullOrWhiteSpace(resultPathHint) ? "/api/auth/result" : resultPathHint);
		_tryConsumePollAsync = tryConsumePollAsync;
		InitializeComponent();
		base.ExtendsContentIntoTitleBar = true;
		SetTitleBar(AppTitleBar);
		ConfigureWindow();
		ApplyTheme();
		base.Closed += delegate
		{
			_finished = true;
			_cts.Cancel();
		};
		InitializeAsync();
	}

	public static Task<CloudApiResult<T>?> ShowChallengeAsync<T>(ICloudSyncService cloudSync, CloudChallengeInfo challenge)
	{
		return ShowExternalChallengeAsync(cloudSync.ResolveServiceUri(challenge.CaptchaUrl), "/api/auth/result", async delegate
		{
			CloudApiResult<T> cloudApiResult = await cloudSync.PollChallengeAsync<T>(challenge.PollUrl, challenge.ChallengeSecret);
			return cloudApiResult.IsPending ? (Done: false, Result: null) : (Done: true, Result: cloudApiResult);
		});
	}

	public static async Task<TResult?> ShowExternalChallengeAsync<TResult>(Uri captchaUri, string resultPathHint, Func<Task<(bool Done, TResult? Result)>> pollOnceAsync)
	{
		TaskCompletionSource<TResult?> tcs = new TaskCompletionSource<TResult>(TaskCreationOptions.RunContinuationsAsynchronously);
		CloudCaptchaWindow window = null;
		window = new CloudCaptchaWindow(captchaUri, resultPathHint, PollOnceAsync);
		window.Closed += delegate
		{
			tcs.TrySetResult(default(TResult));
		};
		window.Activate();
		return await tcs.Task;
		async Task<bool> PollOnceAsync()
		{
			var (flag, result) = await pollOnceAsync();
			if (!flag)
			{
				return false;
			}
			tcs.TrySetResult(result);
			window?.DispatcherQueue.TryEnqueue(delegate
			{
				try
				{
					window.Close();
				}
				catch
				{
				}
			});
			return true;
		}
	}

	private void ConfigureWindow()
	{
		try
		{
			AppWindow appWindow = base.AppWindow;
			if (!(appWindow == null))
			{
				string text = Path.Combine(AppContext.BaseDirectory, "Assets", "WindowIcon.ico");
				if (File.Exists(text))
				{
					appWindow.SetIcon(text);
				}
				SizeInt32 size = new SizeInt32(520, 620);
				appWindow.Resize(size);
				WindowManagerHelper.CenterWindowOnScreen(appWindow, size.Width, size.Height);
				base.SystemBackdrop = new MicaBackdrop();
			}
		}
		catch (Exception)
		{
		}
	}

	private void ApplyTheme()
	{
		try
		{
			ElementTheme theme = App.GetService<IThemeSelectorService>().Theme;
			RootGrid.RequestedTheme = theme;
			bool flag = theme switch
			{
				ElementTheme.Default => Application.Current.RequestedTheme == ApplicationTheme.Dark, 
				ElementTheme.Dark => true, 
				_ => false, 
			};
			AppWindowTitleBar appWindowTitleBar = base.AppWindow?.TitleBar;
			if (!(appWindowTitleBar == null))
			{
				appWindowTitleBar.BackgroundColor = Colors.Transparent;
				appWindowTitleBar.ButtonBackgroundColor = Colors.Transparent;
				appWindowTitleBar.ButtonInactiveBackgroundColor = Colors.Transparent;
				appWindowTitleBar.ButtonForegroundColor = (flag ? Colors.White : Colors.Black);
				appWindowTitleBar.ButtonInactiveForegroundColor = (flag ? Colors.White : Colors.Black);
				appWindowTitleBar.ButtonHoverForegroundColor = (flag ? Colors.White : Colors.Black);
				appWindowTitleBar.ButtonHoverBackgroundColor = (flag ? Color.FromArgb(51, byte.MaxValue, byte.MaxValue, byte.MaxValue) : Color.FromArgb(51, 0, 0, 0));
			}
		}
		catch
		{
		}
	}

	private async Task InitializeAsync()
	{
		try
		{
			await CaptchaWebView.EnsureCoreWebView2Async();
			LocalWebPolicy.Attach(CaptchaWebView.CoreWebView2);
			CaptchaWebView.CoreWebView2.NavigationStarting += OnNavigationStarting;
			CaptchaWebView.CoreWebView2.NavigationCompleted += delegate
			{
				LoadingRing.IsActive = false;
			};
			CaptchaWebView.Source = _captchaUri;
		}
		catch (Exception)
		{
			LoadingRing.IsActive = false;
			StatusTextBlock.Text = "CloudSync_CaptchaLoadError".GetLocalized();
		}
		RunPollLoopAsync(_cts.Token);
	}

	private async void OnNavigationStarting(CoreWebView2 sender, CoreWebView2NavigationStartingEventArgs args)
	{
		if (args.Uri.Contains(_resultPathHint, StringComparison.OrdinalIgnoreCase))
		{
			args.Cancel = true;
			StatusTextBlock.Text = "CloudSync_CaptchaSubmitting".GetLocalized();
			await TrySinglePollAsync();
		}
	}

	private async Task RunPollLoopAsync(CancellationToken ct)
	{
		_ = 1;
		try
		{
			while (!ct.IsCancellationRequested && !_finished)
			{
				await Task.Delay(1200, ct);
				if (await TrySinglePollAsync())
				{
					break;
				}
			}
		}
		catch (OperationCanceledException)
		{
		}
	}

	private async Task<bool> TrySinglePollAsync()
	{
		if (_finished)
		{
			return true;
		}
		await _pollSemaphore.WaitAsync();
		try
		{
			if (_finished)
			{
				return true;
			}
			bool num = await _tryConsumePollAsync();
			if (num)
			{
				_finished = true;
			}
			return num;
		}
		finally
		{
			_pollSemaphore.Release();
		}
	}

	private void OnOpenInBrowserClick(object sender, RoutedEventArgs e)
	{
		try
		{
			Process.Start(new ProcessStartInfo
			{
				FileName = _captchaUri.ToString(),
				UseShellExecute = true
			});
			StatusTextBlock.Text = "CloudSync_CaptchaBrowserOpened".GetLocalized();
		}
		catch (Exception)
		{
			StatusTextBlock.Text = "CloudSync_CaptchaBrowserOpenFailed".GetLocalized();
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///Views/Windows/CloudCaptchaWindow.xaml");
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
			AppTitleBar = target.As<Border>();
			break;
		case 4:
			LoadingRing = target.As<ProgressRing>();
			break;
		case 5:
			CaptchaWebView = target.As<WebView2>();
			break;
		case 6:
			StatusTextBlock = target.As<TextBlock>();
			break;
		case 7:
			OpenExternalBtn = target.As<Button>();
			OpenExternalBtn.Click += OnOpenInBrowserClick;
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
