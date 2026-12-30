using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Text.RegularExpressions;
using FufuLauncher.Helpers;
using FufuLauncher.Models.MiHoYo.Passport;
using FufuLauncher.Services;
using FufuLauncher.Services.MiHoYo.Passport;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Markup;
using WinRT;
using WinRT.FufuLauncherVtableClasses;

namespace FufuLauncher.Views;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.IUIElementOverrides")]
[WinRTExposedType(typeof(FufuLauncher_Views_GachaDialogWinRTTypeDetails))]
public sealed class MobileCaptchaDialog : ContentDialog, IPassportMobileCaptchaProvider, IAigisProvider, IComponentConnector
{
	private static readonly Regex _mobileRegex = new Regex("^\\d{11}$", RegexOptions.Compiled);

	private readonly PassportClient _passportClient = App.GetService<PassportClient>();

	private readonly GeetestService _geetestService = App.GetService<GeetestService>();

	private readonly DispatcherTimer _countdownTimer = new DispatcherTimer();

	private int _countdownSeconds;

	private bool _isSending;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBox MobileTextBox;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock ErrorTextBlock;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBox CaptchaTextBox;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button SendCaptchaButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private bool _contentLoaded;

	public string? Mobile => MobileTextBox?.Text?.Trim();

	public string? Captcha => CaptchaTextBox?.Text?.Trim();

	public string? ActionType { get; private set; }

	public string? Aigis { get; set; }

	public MobileCaptchaDialog()
	{
		InitializeComponent();
		_countdownTimer.Interval = TimeSpan.FromSeconds(1.0);
		_countdownTimer.Tick += CountdownTimer_Tick;
		base.Closed += delegate
		{
			_countdownTimer.Stop();
		};
		base.IsPrimaryButtonEnabled = false;
	}

	private async void SendCaptchaButton_Click(object sender, RoutedEventArgs e)
	{
		string mobile = Mobile ?? string.Empty;
		if (!_mobileRegex.IsMatch(mobile))
		{
			ShowError("LoginQR_InvalidMobileLength".GetLocalized());
		}
		else
		{
			if (_isSending)
			{
				return;
			}
			_isSending = true;
			HideError();
			try
			{
				string rawSession;
				PassportResponse<MobileCaptcha> response;
				(rawSession, response) = await _passportClient.CreateLoginCaptchaAsync(mobile, null);
				if (await _geetestService.TryVerifyAigisSessionAsync(this, rawSession, isOversea: false))
				{
					response = (await _passportClient.CreateLoginCaptchaAsync(mobile, Aigis)).Item2;
				}
				if (response.IsSuccess && response.Data != null)
				{
					ActionType = response.Data.ActionType;
					StartCountdown((response.Data.Countdown > 0) ? response.Data.Countdown : 60);
				}
				else
				{
					ShowError(string.Format("LoginQR_SendCaptchaFailed_Format".GetLocalized(), response.RetCode, response.Message));
				}
			}
			catch (Exception ex)
			{
				ShowError(string.Format("LoginQR_SendCaptchaException_Format".GetLocalized(), ex.Message));
			}
			finally
			{
				_isSending = false;
			}
		}
	}

	private void StartCountdown(int seconds)
	{
		_countdownSeconds = seconds;
		SendCaptchaButton.IsEnabled = false;
		SendCaptchaButton.Content = $"{seconds}s";
		_countdownTimer.Start();
	}

	private void CountdownTimer_Tick(object? sender, object e)
	{
		_countdownSeconds--;
		if (_countdownSeconds <= 0)
		{
			_countdownTimer.Stop();
			SendCaptchaButton.IsEnabled = true;
			SendCaptchaButton.Content = "LoginQR_SendCaptcha".GetLocalized();
		}
		else
		{
			SendCaptchaButton.Content = $"{_countdownSeconds}s";
		}
	}

	private void MobileTextBox_TextChanged(object sender, TextChangedEventArgs e)
	{
		UpdatePrimaryButtonState();
	}

	private void CaptchaTextBox_TextChanged(object sender, TextChangedEventArgs e)
	{
		UpdatePrimaryButtonState();
	}

	private void UpdatePrimaryButtonState()
	{
		base.IsPrimaryButtonEnabled = _mobileRegex.IsMatch(Mobile ?? string.Empty) && !string.IsNullOrEmpty(Captcha);
	}

	private void ShowError(string message)
	{
		ErrorTextBlock.Text = message;
		ErrorTextBlock.Visibility = Visibility.Visible;
	}

	private void HideError()
	{
		ErrorTextBlock.Text = string.Empty;
		ErrorTextBlock.Visibility = Visibility.Collapsed;
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///Views/Dialogs/MobileCaptchaDialog.xaml");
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
			MobileTextBox = target.As<TextBox>();
			MobileTextBox.TextChanged += MobileTextBox_TextChanged;
			break;
		case 3:
			ErrorTextBlock = target.As<TextBlock>();
			break;
		case 4:
			CaptchaTextBox = target.As<TextBox>();
			CaptchaTextBox.TextChanged += CaptchaTextBox_TextChanged;
			break;
		case 5:
			SendCaptchaButton = target.As<Button>();
			SendCaptchaButton.Click += SendCaptchaButton_Click;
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
