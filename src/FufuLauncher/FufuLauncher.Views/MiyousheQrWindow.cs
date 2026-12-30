using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using FufuLauncher.Helpers;
using FufuLauncher.Models;
using FufuLauncher.Services;
using Microsoft.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.Media;
using WinRT;
using WinRT.FufuLauncherVtableClasses;
using WinUIEx;
using Windows.UI;

namespace FufuLauncher.Views;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.Markup.IComponentConnector")]
[WinRTExposedType(typeof(FufuLauncher_Views_AboutPage_AboutPage_obj1_BindingsWinRTTypeDetails))]
public sealed class MiyousheQrWindow : Window, IComponentConnector
{
	private readonly AccountManager _accounts = App.GetService<AccountManager>();

	private readonly MiyousheQrLoginService _login = new MiyousheQrLoginService();

	private readonly CancellationTokenSource _lifetime = new CancellationTokenSource();

	private readonly FrameworkElement? _launcherRoot;

	private ScreenScanRegionIndicator? _indicator;

	private System.Drawing.Color _accentColor;

	private CancellationTokenSource? _scanCts;

	private MiyousheLoginQr? _pending;

	private Rectangle? _region;

	private string? _accountId;

	private bool _closed;

	private bool _busy;

	private bool _confirming;

	private bool _restoreMainWindow;

	private bool _scanSucceeded;

	private bool _stopAfterLogin;

	private int _confirmedCount;

	private bool _uncertainAuthorization;

	private bool _scanFailureWasConfirmation;

	private bool _scanHadFailure;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid ScanRootGrid;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid AppTitleBar;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private CheckBox AutoConfirmCheckBox;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private CheckBox StopAfterLoginCheckBox;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private StackPanel TargetPanel;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ProgressRing Progress;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private InfoBar Status;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button CaptureButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button ContinuousButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock TargetText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button ConfirmButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock AccountText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private bool _contentLoaded;

	private bool IsScanning => _scanCts != null;

	public MiyousheQrWindow()
	{
		InitializeComponent();
		_launcherRoot = App.MainWindow?.Content as FrameworkElement;
		if (_launcherRoot != null)
		{
			_launcherRoot.ActualThemeChanged += LauncherThemeChanged;
		}
		ApplyLauncherTheme();
		base.ExtendsContentIntoTitleBar = true;
		SetTitleBar(AppTitleBar);
		WindowManagerHelper.ResizeWithDpi(base.AppWindow, this, 580, 620);
		WindowManagerHelper.CenterWindowOnScreen(base.AppWindow, 580.0, 620.0);
		string text = Path.Combine(AppContext.BaseDirectory, "Assets", "WindowIcon.ico");
		if (File.Exists(text))
		{
			base.AppWindow.SetIcon(text);
		}
		RefreshAccount();
		base.Closed += delegate
		{
			_closed = true;
			if (_launcherRoot != null)
			{
				_launcherRoot.ActualThemeChanged -= LauncherThemeChanged;
			}
			_pending = null;
			_lifetime.Cancel();
			RestoreMainWindow();
			_login.Dispose();
		};
		base.Activated += delegate(object _, WindowActivatedEventArgs args)
		{
			if (args.WindowActivationState != WindowActivationState.Deactivated && !_closed)
			{
				if ((_pending != null || IsScanning) && _accountId != _accounts.ActiveAccountId)
				{
					_scanCts?.Cancel();
					ResetTarget();
					ShowStatus("MiyousheQr_AccountChanged", InfoBarSeverity.Warning);
				}
				if (!_busy)
				{
					RefreshAccount();
				}
			}
		};
	}

	private void LauncherThemeChanged(FrameworkElement sender, object args)
	{
		ApplyLauncherTheme();
	}

	private void ApplyLauncherTheme()
	{
		if (_closed)
		{
			return;
		}
		string[] array = new string[8] { "SystemAccentColor", "SystemAccentColorLight1", "SystemAccentColorLight2", "SystemAccentColorLight3", "SystemAccentColorDark1", "SystemAccentColorDark2", "SystemAccentColorDark3", "AccentFillColorDefaultBrush" };
		foreach (string key in array)
		{
			if (Application.Current.Resources.TryGetValue(key, out var value))
			{
				ScanRootGrid.Resources[key] = value;
			}
		}
		Windows.UI.Color color = ((SolidColorBrush)Application.Current.Resources["AccentFillColorDefaultBrush"]).Color;
		_accentColor = System.Drawing.Color.FromArgb(255, color.R, color.G, color.B);
		_indicator?.SetAccentColor(_accentColor);
		ElementTheme elementTheme = _launcherRoot?.ActualTheme ?? ElementTheme.Default;
		if (elementTheme == ElementTheme.Default)
		{
			elementTheme = ((Application.Current.RequestedTheme != ApplicationTheme.Dark) ? ElementTheme.Light : ElementTheme.Dark);
		}
		ScanRootGrid.RequestedTheme = elementTheme;
		Windows.UI.Color color2 = ((elementTheme == ElementTheme.Dark) ? Windows.UI.Color.FromArgb(byte.MaxValue, 32, 32, 32) : Windows.UI.Color.FromArgb(byte.MaxValue, 243, 243, 243));
		ScanRootGrid.Background = new SolidColorBrush(color2);
		base.AppWindow.TitleBar.ButtonBackgroundColor = Colors.Transparent;
		base.AppWindow.TitleBar.ButtonInactiveBackgroundColor = Colors.Transparent;
		base.AppWindow.TitleBar.ButtonForegroundColor = ((elementTheme == ElementTheme.Dark) ? Colors.White : Colors.Black);
		base.AppWindow.TitleBar.ButtonInactiveForegroundColor = ((elementTheme == ElementTheme.Dark) ? Colors.LightGray : Colors.Gray);
	}

	private bool RefreshAccount()
	{
		AccountEntry activeAccountEntry = _accounts.GetActiveAccountEntry();
		AccountText.Text = ((activeAccountEntry == null) ? "MiyousheQr_NoAccount".GetLocalized() : (activeAccountEntry.Nickname + " · " + activeAccountEntry.Stuid));
		int num;
		if (activeAccountEntry != null)
		{
			num = ((activeAccountEntry.ServerType == "cn") ? 1 : 0);
			if (num != 0)
			{
				goto IL_006b;
			}
		}
		else
		{
			num = 0;
		}
		ShowStatus((activeAccountEntry == null) ? "MiyousheQr_NoAccount" : "MiyousheQr_CnOnly", InfoBarSeverity.Warning);
		goto IL_006b;
		IL_006b:
		return (byte)num != 0;
	}

	private async void Capture_Click(object sender, RoutedEventArgs e)
	{
		if (_busy || IsScanning || !RefreshAccount())
		{
			return;
		}
		bool automatic = AutoConfirmCheckBox.IsChecked == true;
		bool attemptedConfirmation = false;
		ResetTarget();
		_accountId = _accounts.ActiveAccountId;
		SetBusy(busy: true);
		try
		{
			ScreenRegionSelection selection = await SelectRegionAsync(keepMainHidden: false, _lifetime.Token);
			try
			{
				if (selection == null)
				{
					ShowStatus("MiyousheQr_Cancelled", InfoBarSeverity.Informational);
					return;
				}
				_region = selection.Bounds;
				ShowStatus("MiyousheQr_Recognizing", InfoBarSeverity.Informational);
				ScreenQrDetection[] array = await Task.Run(() => ScreenQrDecoder.DecodeRegions(selection.Image), _lifetime.Token);
				if (array.Length == 0)
				{
					throw new MiyousheQrException("MiyousheQr_NotFound");
				}
				ScreenQrDetection screenQrDetection = await ChooseCodeAsync(selection.Image, selection.Bounds, array, _lifetime.Token);
				if (screenQrDetection == null)
				{
					ShowStatus("MiyousheQr_Cancelled", InfoBarSeverity.Informational);
					return;
				}
				if (!MiyousheLoginQr.TryParse(screenQrDetection.Text, out MiyousheLoginQr qr))
				{
					throw new MiyousheQrException("MiyousheQr_Unsupported");
				}
				await PrepareCodeAsync(qr, _lifetime.Token);
				if (automatic)
				{
					attemptedConfirmation = true;
					await AuthorizePendingAsync(_lifetime.Token);
				}
			}
			finally
			{
				if (selection != null)
				{
					((IDisposable)selection).Dispose();
				}
			}
		}
		catch (OperationCanceledException)
		{
			if (!_closed)
			{
				ShowStatus(attemptedConfirmation ? "MiyousheQr_ResultUnknown" : "MiyousheQr_HttpError", InfoBarSeverity.Error);
			}
		}
		catch (Exception ex2)
		{
			ShowError(ex2, attemptedConfirmation);
		}
		finally
		{
			if (!_closed)
			{
				SetBusy(busy: false);
			}
		}
	}

	private async void Continuous_Click(object sender, RoutedEventArgs e)
	{
		if (_scanCts != null)
		{
			_scanCts.Cancel();
			ResetTarget();
			UpdateControls();
		}
		else
		{
			if (_busy || !RefreshAccount())
			{
				return;
			}
			bool automatic = AutoConfirmCheckBox.IsChecked == true;
			ResetTarget();
			_stopAfterLogin = StopAfterLoginCheckBox.IsChecked == true;
			_accountId = _accounts.ActiveAccountId;
			_scanSucceeded = false;
			_confirmedCount = 0;
			_uncertainAuthorization = false;
			_scanFailureWasConfirmation = false;
			_scanHadFailure = false;
			CancellationTokenSource scanCts = CancellationTokenSource.CreateLinkedTokenSource(_lifetime.Token);
			try
			{
				_scanCts = scanCts;
				SetBusy(busy: true);
				try
				{
					using ScreenRegionSelection selection = await SelectRegionAsync(keepMainHidden: true, scanCts.Token);
					if (selection == null)
					{
						ShowStatus("MiyousheQr_Cancelled", InfoBarSeverity.Informational);
						return;
					}
					_region = selection.Bounds;
					EnsureCurrentAccount();
					await using ScreenScanRegionIndicator indicator = await ScreenScanRegionIndicator.ShowAsync(_region.Value, scanCts.Token, _accentColor);
					_indicator = indicator;
					SetBusy(busy: false);
					ShowScanningStatus();
					await ContinuousQrScanService.ScanAsync(async delegate(CancellationToken token)
					{
						Bitmap frame = await Task.Run(() => ScreenRegionCaptureService.CaptureRegion(_region.Value), token);
						try
						{
							ScreenQrDetection[] decoded = await Task.Run(() => ScreenQrDecoder.DecodeRegions(frame), token);
							ScreenQrDetection screenQrDetection = await ChooseCodeAsync(frame, _region.Value, decoded, token);
							if (decoded.Length > 1 && screenQrDetection == null)
							{
								scanCts.Cancel();
							}
							return (screenQrDetection == null) ? Array.Empty<string>() : new string[1] { screenQrDetection.Text };
						}
						finally
						{
							if (frame != null)
							{
								((IDisposable)frame).Dispose();
							}
						}
					}, async delegate(MiyousheLoginQr qr, CancellationToken token)
					{
						SetBusy(busy: true);
						_scanFailureWasConfirmation = false;
						try
						{
							await PrepareCodeAsync(qr, token);
							if (automatic)
							{
								_scanFailureWasConfirmation = true;
								await AuthorizePendingAsync(token);
							}
						}
						catch (MiyousheQrException ex3) when (((Func<bool>)delegate
						{
							// Could not convert BlockContainer to single expression
							string resourceKey = ex3.ResourceKey;
							return ((resourceKey == "MiyousheQr_Expired" || resourceKey == "MiyousheQr_Rejected") ? 1 : 0) != 0;
						}).Invoke())
						{
							ShowError(ex3, confirming: false);
							if (ex3.Code == -100)
							{
								throw;
							}
						}
						finally
						{
							if (!_closed)
							{
								SetBusy(busy: false);
							}
						}
					}, () => _busy || _pending != null, () => _accountId == _accounts.ActiveAccountId, delegate(string key)
					{
						ShowStatus(key, InfoBarSeverity.Warning);
					}, scanCts.Token);
				}
				catch (OperationCanceledException)
				{
					if (!_closed && !_scanHadFailure)
					{
						string text = ((_accountId != _accounts.ActiveAccountId) ? "MiyousheQr_AccountChanged" : (_scanSucceeded ? "MiyousheQr_Success" : ((_confirming || _uncertainAuthorization) ? "MiyousheQr_ResultUnknown" : (scanCts.IsCancellationRequested ? "MiyousheQr_Stopped" : "MiyousheQr_HttpError"))));
						ShowStatus(text, (text == "MiyousheQr_Success") ? InfoBarSeverity.Success : InfoBarSeverity.Informational);
					}
				}
				catch (Exception ex2)
				{
					ShowError(ex2, _scanFailureWasConfirmation);
				}
				finally
				{
					_indicator = null;
					_scanCts = null;
					ResetTarget();
					RestoreMainWindow();
					if (!_closed)
					{
						if (_confirming)
						{
							UpdateControls();
						}
						else
						{
							SetBusy(busy: false);
						}
					}
				}
			}
			finally
			{
				if (scanCts != null)
				{
					((IDisposable)scanCts).Dispose();
				}
			}
		}
	}

	private async Task<ScreenQrDetection?> ChooseCodeAsync(Bitmap frame, Rectangle bounds, ScreenQrDetection[] codes, CancellationToken token)
	{
		token.ThrowIfCancellationRequested();
		EnsureCurrentAccount();
		if (codes.Length == 0)
		{
			return null;
		}
		if (codes.Length == 1)
		{
			return codes[0];
		}
		ShowStatus("MiyousheQr_Multiple", InfoBarSeverity.Informational);
		ScreenQrDetection result = await ScreenQrChoiceService.ChooseAsync(frame, bounds, codes, token);
		token.ThrowIfCancellationRequested();
		EnsureCurrentAccount();
		if (!_closed)
		{
			Activate();
		}
		return result;
	}

	private async Task<ScreenRegionSelection?> SelectRegionAsync(bool keepMainHidden, CancellationToken token)
	{
		HideMainWindow();
		try
		{
			base.AppWindow.Hide();
			await Task.Delay(250, token);
			return await ScreenRegionCaptureService.CaptureAsync("MiyousheQr_SelectionHint".GetLocalized(), token, _accentColor);
		}
		finally
		{
			if (!keepMainHidden)
			{
				RestoreMainWindow();
			}
			if (!_closed)
			{
				base.AppWindow.Show();
				Activate();
			}
		}
	}

	private async Task PrepareCodeAsync(MiyousheLoginQr qr, CancellationToken token)
	{
		token.ThrowIfCancellationRequested();
		EnsureCurrentAccount();
		MiyousheLoginQr pending = await _login.PrepareAsync(qr, token);
		token.ThrowIfCancellationRequested();
		EnsureCurrentAccount();
		if (!_closed)
		{
			_pending = pending;
			TargetText.Text = qr.TargetKey.GetLocalized();
			TargetPanel.Visibility = Visibility.Visible;
			ShowStatus("MiyousheQr_Ready", InfoBarSeverity.Informational);
			UpdateControls();
		}
	}

	private async void Confirm_Click(object sender, RoutedEventArgs e)
	{
		if (_busy || _pending == null)
		{
			return;
		}
		CancellationToken token = _scanCts?.Token ?? _lifetime.Token;
		SetBusy(busy: true);
		try
		{
			await AuthorizePendingAsync(token);
		}
		catch (Exception ex)
		{
			_scanHadFailure = IsScanning;
			ShowError(ex, confirming: true);
			_scanCts?.Cancel();
		}
		finally
		{
			if (!_closed)
			{
				SetBusy(busy: false);
			}
		}
	}

	private async Task AuthorizePendingAsync(CancellationToken token)
	{
		MiyousheLoginQr pending = _pending;
		if (pending == null)
		{
			return;
		}
		_pending = null;
		_confirming = true;
		UpdateControls();
		ShowStatus("MiyousheQr_Confirming", InfoBarSeverity.Informational);
		try
		{
			token.ThrowIfCancellationRequested();
			EnsureCurrentAccount();
			Dictionary<string, string> dictionary = await _accounts.LoadCookiesAsync(_accountId);
			if (dictionary == null)
			{
				throw new MiyousheQrException("MiyousheQr_CredentialsMissing");
			}
			await _login.ConfirmAsync(pending, dictionary, () => _accountId == _accounts.ActiveAccountId, token);
			_confirmedCount++;
			ShowStatus("MiyousheQr_Success", InfoBarSeverity.Success);
			ResetTarget();
			if (IsScanning && _stopAfterLogin)
			{
				_scanSucceeded = true;
				_scanCts?.Cancel();
			}
			else if (IsScanning)
			{
				ShowScanningStatus();
			}
		}
		catch (OperationCanceledException)
		{
			_uncertainAuthorization = true;
			if (!_closed)
			{
				ShowStatus("MiyousheQr_ResultUnknown", InfoBarSeverity.Warning);
			}
			_scanCts?.Cancel();
			throw;
		}
		catch (Exception ex2)
		{
			if (!(ex2 is MiyousheQrException))
			{
				_uncertainAuthorization = true;
			}
			throw;
		}
		finally
		{
			_confirming = false;
		}
	}

	private void HideMainWindow()
	{
		WindowEx mainWindow = App.MainWindow;
		if ((object)mainWindow != null && mainWindow.AppWindow.IsVisible)
		{
			_restoreMainWindow = true;
			App.MainWindow.AppWindow.Hide();
		}
	}

	private void RestoreMainWindow()
	{
		if (_restoreMainWindow)
		{
			_restoreMainWindow = false;
			App.MainWindow?.AppWindow.Show();
		}
	}

	private void EnsureCurrentAccount()
	{
		if (_accountId == null || _accountId != _accounts.ActiveAccountId)
		{
			throw new MiyousheQrException("MiyousheQr_AccountChanged");
		}
	}

	private void ResetTarget()
	{
		_pending = null;
		if (!_closed)
		{
			TargetPanel.Visibility = Visibility.Collapsed;
			ConfirmButton.IsEnabled = false;
		}
	}

	private void SetBusy(bool busy)
	{
		_busy = busy;
		if (!_closed)
		{
			UpdateControls();
		}
	}

	private void UpdateControls()
	{
		bool isScanning = IsScanning;
		Progress.IsActive = _busy || isScanning;
		Progress.Visibility = ((!(_busy || isScanning)) ? Visibility.Collapsed : Visibility.Visible);
		CaptureButton.IsEnabled = !_busy && !isScanning;
		ContinuousButton.IsEnabled = (isScanning ? (!_scanCts.IsCancellationRequested) : (!_busy));
		ContinuousButton.Content = (isScanning ? "MiyousheQr_Stop" : "MiyousheQr_Continuous").GetLocalized();
		AutoConfirmCheckBox.IsEnabled = !_busy && !isScanning && _pending == null;
		StopAfterLoginCheckBox.IsEnabled = !_busy && !isScanning && _pending == null;
		ConfirmButton.IsEnabled = !_busy && _pending != null;
	}

	private void ShowScanningStatus()
	{
		ShowStatus("MiyousheQr_Scanning", InfoBarSeverity.Informational);
		if (!_closed)
		{
			Status.Message = string.Format("MiyousheQr_Scanning".GetLocalized(), _confirmedCount);
		}
	}

	private void ShowStatus(string key, InfoBarSeverity severity)
	{
		if (!_closed)
		{
			Status.Message = key.GetLocalized();
			Status.Severity = severity;
			Status.IsOpen = true;
		}
	}

	private void ShowError(Exception ex, bool confirming)
	{
		if (_closed)
		{
			return;
		}
		ResetTarget();
		string text;
		if (ex is MiyousheQrException ex2)
		{
			text = ex2.ResourceKey;
		}
		else
		{
			string text2;
			if (confirming)
			{
				text2 = "MiyousheQr_ResultUnknown";
			}
			else
			{
				bool flag = ((ex is HttpRequestException || ex is OperationCanceledException) ? true : false);
				text2 = (flag ? "MiyousheQr_HttpError" : ((ex is JsonException) ? "MiyousheQr_ResponseError" : "MiyousheQr_CaptureFailed"));
			}
			text = text2;
		}
		string key = text;
		ShowStatus(key, InfoBarSeverity.Error);
		if (ex is MiyousheQrException { Code: { } code })
		{
			Status.Message += $" ({code})";
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///Views/Windows/MiyousheQrWindow.xaml");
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
			ScanRootGrid = target.As<Grid>();
			break;
		case 3:
			AppTitleBar = target.As<Grid>();
			break;
		case 4:
			AutoConfirmCheckBox = target.As<CheckBox>();
			break;
		case 5:
			StopAfterLoginCheckBox = target.As<CheckBox>();
			break;
		case 6:
			TargetPanel = target.As<StackPanel>();
			break;
		case 7:
			Progress = target.As<ProgressRing>();
			break;
		case 8:
			Status = target.As<InfoBar>();
			break;
		case 9:
			CaptureButton = target.As<Button>();
			CaptureButton.Click += Capture_Click;
			break;
		case 10:
			ContinuousButton = target.As<Button>();
			ContinuousButton.Click += Continuous_Click;
			break;
		case 11:
			TargetText = target.As<TextBlock>();
			break;
		case 12:
			ConfirmButton = target.As<Button>();
			ConfirmButton.Click += Confirm_Click;
			break;
		case 13:
			AccountText = target.As<TextBlock>();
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
