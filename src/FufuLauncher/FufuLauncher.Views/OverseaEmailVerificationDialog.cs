using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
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
public sealed class OverseaEmailVerificationDialog : ContentDialog, IAigisProvider, IComponentConnector
{
	private const int MaxAttempts = 3;

	private readonly OverseaPassportClient _passportClient = App.GetService<OverseaPassportClient>();

	private readonly GeetestService _geetestService = App.GetService<GeetestService>();

	private readonly DispatcherTimer _countdownTimer = new DispatcherTimer();

	private int _countdownSeconds;

	private string? _ticket;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock EmailTextBlock;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock InfoTextBlock;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock ErrorTextBlock;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBox CaptchaTextBox;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button SendEmailCaptchaButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private bool _contentLoaded;

	public string? Aigis { get; set; }

	public OverseaEmailVerificationDialog()
	{
		InitializeComponent();
		_countdownTimer.Interval = TimeSpan.FromSeconds(1.0);
		_countdownTimer.Tick += CountdownTimer_Tick;
		base.Closed += delegate
		{
			_countdownTimer.Stop();
		};
	}

	public async Task<bool> TryValidateAsync(string ticket, CancellationToken token = default(CancellationToken))
	{
		_ticket = ticket;
		PassportResponse<ActionTicketInfo> passportResponse = await _passportClient.GetActionTicketInfoAsync(ticket, token);
		if (!passportResponse.IsSuccess || passportResponse.Data == null)
		{
			return false;
		}
		EmailTextBlock.Text = (string.IsNullOrEmpty(passportResponse.Data.UserInfo.Email) ? "LoginQR_UnknownEmail".GetLocalized() : passportResponse.Data.UserInfo.Email);
		if (passportResponse.Data.CaptchaSent)
		{
			InfoTextBlock.Text = "LoginQR_EmailCaptchaSent".GetLocalized();
			InfoTextBlock.Visibility = Visibility.Visible;
		}
		base.IsPrimaryButtonEnabled = false;
		for (int attempt = 0; attempt < 3; attempt++)
		{
			if (await ShowAsync() != ContentDialogResult.Primary)
			{
				return false;
			}
			string text = CaptchaTextBox?.Text?.Trim() ?? string.Empty;
			if (string.IsNullOrEmpty(text))
			{
				return false;
			}
			PassportResponse passportResponse2 = await _passportClient.VerifyActionTicketPartlyAsync(ticket, text, token);
			if (!passportResponse2.IsSuccess)
			{
				ShowError($"[{passportResponse2.RetCode}] {passportResponse2.Message}");
				continue;
			}
			PassportResponse<ActionTicketInfo> passportResponse3 = await _passportClient.GetActionTicketInfoAsync(ticket, token);
			if (passportResponse3.IsSuccess && passportResponse3.Data != null)
			{
				return passportResponse3.Data.VerifyInfo.Status == VerifyStatus.StatusVerified;
			}
			ShowError($"[{passportResponse3.RetCode}] {passportResponse3.Message}");
		}
		return false;
	}

	private async void SendEmailCaptchaButton_Click(object sender, RoutedEventArgs e)
	{
		if (string.IsNullOrEmpty(_ticket))
		{
			return;
		}
		SendEmailCaptchaButton.IsEnabled = false;
		HideError();
		try
		{
			bool aigisWasUsed = false;
			PassportResponse response = new PassportResponse
			{
				Message = "Checkin_RequestSignStatusException".GetLocalized()
			};
			for (int attempt = 0; attempt < 3; attempt++)
			{
				(string, PassportResponse) obj = await _passportClient.CreateEmailCaptchaByActionTicketAsync(_ticket, Aigis);
				string item = obj.Item1;
				PassportResponse item2 = obj.Item2;
				response = item2;
				if (item2.IsSuccess)
				{
					InfoTextBlock.Text = "LoginQR_EmailCaptchaSent".GetLocalized();
					InfoTextBlock.Visibility = Visibility.Visible;
					StartCountdown(60);
					return;
				}
				if (item != null)
				{
					if (!(await _geetestService.TryVerifyAigisSessionAsync(this, item, isOversea: true)))
					{
						ShowError("LoginQR_CaptchaNotCompleted".GetLocalized());
						return;
					}
					aigisWasUsed = true;
				}
				else
				{
					if (!aigisWasUsed)
					{
						break;
					}
					aigisWasUsed = false;
					Aigis = null;
				}
			}
			ShowError($"[{response.RetCode}] {response.Message}");
		}
		catch (Exception ex)
		{
			ShowError(string.Format("LoginQR_SendCaptchaException_Format".GetLocalized(), ex.Message));
		}
		finally
		{
			if (!_countdownTimer.IsEnabled)
			{
				SendEmailCaptchaButton.IsEnabled = true;
			}
		}
	}

	private void StartCountdown(int seconds)
	{
		_countdownSeconds = seconds;
		SendEmailCaptchaButton.IsEnabled = false;
		SendEmailCaptchaButton.Content = $"{seconds}s";
		_countdownTimer.Start();
	}

	private void CountdownTimer_Tick(object? sender, object e)
	{
		_countdownSeconds--;
		if (_countdownSeconds <= 0)
		{
			_countdownTimer.Stop();
			SendEmailCaptchaButton.IsEnabled = true;
			SendEmailCaptchaButton.Content = "LoginQR_SendEmailCaptcha".GetLocalized();
		}
		else
		{
			SendEmailCaptchaButton.Content = $"{_countdownSeconds}s";
		}
	}

	private void CaptchaTextBox_TextChanged(object sender, TextChangedEventArgs e)
	{
		base.IsPrimaryButtonEnabled = !string.IsNullOrEmpty(CaptchaTextBox?.Text?.Trim());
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
			Uri resourceLocator = new Uri("ms-appx:///Views/Dialogs/OverseaEmailVerificationDialog.xaml");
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
			EmailTextBlock = target.As<TextBlock>();
			break;
		case 3:
			InfoTextBlock = target.As<TextBlock>();
			break;
		case 4:
			ErrorTextBlock = target.As<TextBlock>();
			break;
		case 5:
			CaptchaTextBox = target.As<TextBox>();
			CaptchaTextBox.TextChanged += CaptchaTextBox_TextChanged;
			break;
		case 6:
			SendEmailCaptchaButton = target.As<Button>();
			SendEmailCaptchaButton.Click += SendEmailCaptchaButton_Click;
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
