using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using FufuLauncher.Contracts.Services;
using FufuLauncher.Helpers;
using FufuLauncher.Models;
using FufuLauncher.Services;
using FufuLauncher.ViewModels;
using Microsoft.UI;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using WinRT;
using WinRT.FufuLauncherVtableClasses;
using Windows.UI;

namespace FufuLauncher.Views;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.Markup.IComponentConnector")]
[WinRTExposedType(typeof(FufuLauncher_Views_AboutPage_AboutPage_obj1_BindingsWinRTTypeDetails))]
public sealed class PluginInstallWindow : Window, IComponentConnector
{
	private readonly PluginStoreItem _item;

	private readonly LuaPluginInstaller _installer;

	private readonly bool _isUninstall;

	private readonly Action? _cancelRequested;

	private readonly DispatcherQueue _dispatcherQueue;

	private bool _isDarkTheme;

	private bool _isClosed;

	private bool _isFinished;

	private bool _cancelInvoked;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid RootGrid;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid AppTitleBar;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button CancelButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button CloseButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ProgressBar InstallProgressBar;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock DetailText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock ErrorText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock StatusText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock PercentText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock PluginNameText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock PluginMetaText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Image PluginIcon;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock TitleBarText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private bool _contentLoaded;

	public PluginInstallWindow(PluginStoreItem item, LuaPluginInstaller installer, bool isUninstall, Action? cancelRequested)
	{
		_item = item;
		_installer = installer;
		_isUninstall = isUninstall;
		_cancelRequested = cancelRequested;
		InitializeComponent();
		_dispatcherQueue = base.DispatcherQueue;
		base.Title = GetWindowTitle();
		TitleBarText.Text = _item.Name;
		base.ExtendsContentIntoTitleBar = true;
		SetTitleBar(AppTitleBar);
		ApplyTheme();
		ApplyWindow();
		try
		{
			base.SystemBackdrop = new DesktopAcrylicBackdrop();
		}
		catch
		{
			RootGrid.Background = new SolidColorBrush(_isDarkTheme ? Color.FromArgb(byte.MaxValue, 32, 32, 32) : Color.FromArgb(byte.MaxValue, 243, 243, 243));
		}
		LoadPluginInfo();
		ApplyInitialState();
		_installer.ProgressChanged += OnInstallerProgressChanged;
		_item.PropertyChanged += OnItemPropertyChanged;
		base.Closed += OnWindowClosed;
	}

	public void NotifyFinished(PluginInstallOutcome outcome, string? statusText, string? detail)
	{
		_dispatcherQueue.TryEnqueue(delegate
		{
			ApplyFinished(outcome, statusText, detail);
		});
	}

	private string GetWindowTitle()
	{
		return (_isUninstall ? "PluginInstallWindowUninstallTitle" : "PluginInstallWindowTitle").GetLocalized();
	}

	private void ApplyTheme()
	{
		ElementTheme elementTheme = ElementTheme.Default;
		try
		{
			elementTheme = App.GetService<IThemeSelectorService>().Theme;
		}
		catch (Exception)
		{
		}
		RootGrid.RequestedTheme = elementTheme;
		_isDarkTheme = elementTheme switch
		{
			ElementTheme.Default => Application.Current.RequestedTheme == ApplicationTheme.Dark, 
			ElementTheme.Dark => true, 
			_ => false, 
		};
	}

	private void ApplyWindow()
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
				AppWindowTitleBar titleBar = appWindow.TitleBar;
				if (titleBar != null)
				{
					titleBar.BackgroundColor = Colors.Transparent;
					titleBar.ButtonBackgroundColor = Colors.Transparent;
					titleBar.ButtonInactiveBackgroundColor = Colors.Transparent;
					titleBar.ButtonForegroundColor = (_isDarkTheme ? Colors.White : Colors.Black);
					titleBar.ButtonInactiveForegroundColor = (_isDarkTheme ? Color.FromArgb(byte.MaxValue, 154, 154, 154) : Color.FromArgb(byte.MaxValue, 107, 107, 107));
					titleBar.ButtonHoverBackgroundColor = (_isDarkTheme ? Color.FromArgb(51, byte.MaxValue, byte.MaxValue, byte.MaxValue) : Color.FromArgb(26, 0, 0, 0));
					titleBar.ButtonPressedBackgroundColor = (_isDarkTheme ? Color.FromArgb(102, byte.MaxValue, byte.MaxValue, byte.MaxValue) : Color.FromArgb(51, 0, 0, 0));
					titleBar.ButtonHoverForegroundColor = (_isDarkTheme ? Colors.White : Colors.Black);
					titleBar.ButtonPressedForegroundColor = (_isDarkTheme ? Colors.White : Colors.Black);
				}
				if (appWindow.Presenter is OverlappedPresenter overlappedPresenter)
				{
					overlappedPresenter.IsResizable = false;
					overlappedPresenter.IsMaximizable = false;
				}
				WindowManagerHelper.ResizeWithDpi(appWindow, this, 520, 320);
				WindowManagerHelper.CenterWindowOnScreen(appWindow, 520.0, 320.0);
				ImmersiveWindowHelper.ApplyImmersiveFrame(this, _isDarkTheme);
			}
		}
		catch (Exception)
		{
		}
	}

	private void LoadPluginInfo()
	{
		PluginNameText.Text = _item.Name;
		List<string> list = new List<string>();
		if (!string.IsNullOrWhiteSpace(_item.Developer))
		{
			list.Add(_item.Developer);
		}
		if (!string.IsNullOrWhiteSpace(_item.VersionDisplay))
		{
			list.Add(_item.VersionDisplay);
		}
		if (!string.IsNullOrWhiteSpace(_item.SizeDisplay))
		{
			list.Add(_item.SizeDisplay);
		}
		PluginMetaText.Text = string.Join(" · ", list);
		if (!string.IsNullOrWhiteSpace(_item.IconUrl) && Uri.TryCreate(_item.IconUrl, UriKind.Absolute, out Uri result))
		{
			try
			{
				PluginIcon.Source = new BitmapImage(result);
			}
			catch (Exception)
			{
			}
		}
	}

	private void ApplyInitialState()
	{
		PercentText.Text = "0%";
		PercentText.Visibility = (_isUninstall ? Visibility.Collapsed : Visibility.Visible);
		InstallProgressBar.Value = 0.0;
		InstallProgressBar.IsIndeterminate = _isUninstall;
		StatusText.Text = ((!string.IsNullOrWhiteSpace(_item.InstallStatusText)) ? _item.InstallStatusText : (_isUninstall ? "PluginStoreUninstalling".GetLocalized() : "PluginStoreVerifying".GetLocalized()));
		CancelButton.Visibility = (_isUninstall ? Visibility.Collapsed : Visibility.Visible);
		CloseButton.Visibility = Visibility.Collapsed;
		DetailText.Visibility = Visibility.Collapsed;
		ErrorText.Visibility = Visibility.Collapsed;
	}

	private void OnInstallerProgressChanged(DownloadProgressInfo info)
	{
		if (!_isClosed && !_isFinished && !_isUninstall)
		{
			_dispatcherQueue.TryEnqueue(delegate
			{
				ApplyProgress(info);
			});
		}
	}

	private void ApplyProgress(DownloadProgressInfo info)
	{
		if (!_isClosed && !_isFinished && !_isUninstall)
		{
			double value = Math.Clamp(info.Percent, 0.0, 100.0);
			PercentText.Text = $"{value:0}%";
			InstallProgressBar.IsIndeterminate = false;
			InstallProgressBar.Value = value;
			if (!string.IsNullOrWhiteSpace(info.StatusText))
			{
				StatusText.Text = info.StatusText;
			}
			List<string> list = new List<string>();
			if (info.HasTotalSize)
			{
				list.Add(info.DownloadedSizeDisplay + " / " + info.TotalSizeDisplay);
			}
			if (info.SpeedBytesPerSecond > 0)
			{
				list.Add(info.SpeedDisplay);
			}
			DetailText.Text = string.Join("  ·  ", list);
			DetailText.Visibility = ((list.Count <= 0) ? Visibility.Collapsed : Visibility.Visible);
		}
	}

	private void OnItemPropertyChanged(object? sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName != "InstallStatusText")
		{
			return;
		}
		string statusText = _item.InstallStatusText;
		if (string.IsNullOrWhiteSpace(statusText))
		{
			return;
		}
		_dispatcherQueue.TryEnqueue(delegate
		{
			if (!_isClosed && !_isFinished)
			{
				StatusText.Text = statusText;
			}
		});
	}

	private void ApplyFinished(PluginInstallOutcome outcome, string? statusText, string? detail)
	{
		if (_isClosed)
		{
			return;
		}
		_isFinished = true;
		switch (outcome)
		{
		case PluginInstallOutcome.Succeeded:
			InstallProgressBar.IsIndeterminate = false;
			InstallProgressBar.Value = 100.0;
			PercentText.Text = "100%";
			StatusText.Text = (_isUninstall ? "PluginStoreUninstallComplete" : "PluginStoreInstallComplete").GetLocalized();
			ShowFinishedButtons();
			return;
		case PluginInstallOutcome.Cancelled:
			InstallProgressBar.IsIndeterminate = false;
			StatusText.Text = "PluginStoreCancelled".GetLocalized();
			ShowFinishedButtons();
			CloseAfterDelayAsync(1200);
			return;
		}
		InstallProgressBar.IsIndeterminate = false;
		StatusText.Text = (string.IsNullOrWhiteSpace(statusText) ? (_isUninstall ? "PluginStoreUninstallFailed" : "PluginStoreInstallFailedShort").GetLocalized() : statusText);
		if (!string.IsNullOrWhiteSpace(detail))
		{
			ErrorText.Text = detail;
			ErrorText.Visibility = Visibility.Visible;
		}
		ShowFinishedButtons();
	}

	private void ShowFinishedButtons()
	{
		CancelButton.Visibility = Visibility.Collapsed;
		CloseButton.Visibility = Visibility.Visible;
	}

	private async Task CloseAfterDelayAsync(int milliseconds)
	{
		try
		{
			await Task.Delay(milliseconds);
			if (!_isClosed)
			{
				Close();
			}
		}
		catch (Exception)
		{
		}
	}

	private void OnCancelClick(object sender, RoutedEventArgs e)
	{
		if (!_isClosed && !_isFinished && !_cancelInvoked)
		{
			_cancelInvoked = true;
			CancelButton.IsEnabled = false;
			StatusText.Text = "PluginStoreCancelling".GetLocalized();
			InstallProgressBar.IsIndeterminate = true;
			_cancelRequested?.Invoke();
		}
	}

	private void OnCloseClick(object sender, RoutedEventArgs e)
	{
		Close();
	}

	private void OnWindowClosed(object sender, WindowEventArgs args)
	{
		_isClosed = true;
		_installer.ProgressChanged -= OnInstallerProgressChanged;
		_item.PropertyChanged -= OnItemPropertyChanged;
		if (!_isFinished && !_isUninstall && !_cancelInvoked)
		{
			_cancelInvoked = true;
			_cancelRequested?.Invoke();
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///Views/Windows/PluginInstallWindow.xaml");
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
			AppTitleBar = target.As<Grid>();
			break;
		case 4:
			CancelButton = target.As<Button>();
			CancelButton.Click += OnCancelClick;
			break;
		case 5:
			CloseButton = target.As<Button>();
			CloseButton.Click += OnCloseClick;
			break;
		case 6:
			InstallProgressBar = target.As<ProgressBar>();
			break;
		case 7:
			DetailText = target.As<TextBlock>();
			break;
		case 8:
			ErrorText = target.As<TextBlock>();
			break;
		case 9:
			StatusText = target.As<TextBlock>();
			break;
		case 10:
			PercentText = target.As<TextBlock>();
			break;
		case 11:
			PluginNameText = target.As<TextBlock>();
			break;
		case 12:
			PluginMetaText = target.As<TextBlock>();
			break;
		case 13:
			PluginIcon = target.As<Image>();
			break;
		case 14:
			TitleBarText = target.As<TextBlock>();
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
