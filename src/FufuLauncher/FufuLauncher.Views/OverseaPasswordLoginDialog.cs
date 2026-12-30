using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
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
public sealed class OverseaPasswordLoginDialog : ContentDialog, IPassportPasswordProvider, IAigisProvider, IVerifyProvider, IComponentConnector
{
	private const int MaxAttempts = 3;

	private readonly OverseaPassportClient _passportClient = App.GetService<OverseaPassportClient>();

	private readonly GeetestService _geetestService = App.GetService<GeetestService>();

	private readonly OverseaRiskVerificationService _riskVerificationService = App.GetService<OverseaRiskVerificationService>();

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBox AccountTextBox;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private PasswordBox PasswordBox;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private bool _contentLoaded;

	public string? Account => AccountTextBox?.Text?.Trim();

	public string? Password => PasswordBox?.Password;

	public string? Aigis { get; set; }

	public string? Verify { get; set; }

	public OverseaPasswordLoginDialog()
	{
		InitializeComponent();
		base.IsPrimaryButtonEnabled = false;
	}

	public async Task<(LoginResult? Result, string? Error)> ShowAndLoginAsync(XamlRoot xamlRoot)
	{
		base.XamlRoot = xamlRoot;
		if (await ShowAsync() != ContentDialogResult.Primary)
		{
			return (Result: null, Error: null);
		}
		for (int attempt = 0; attempt < 3; attempt++)
		{
			string rawSession;
			string rawRisk;
			PassportResponse<LoginResult> response;
			(rawSession, rawRisk, response) = await _passportClient.LoginByPasswordAsync(Account, Password, Aigis, Verify);
			if (await _geetestService.TryVerifyAigisSessionAsync(this, rawSession, isOversea: true))
			{
				continue;
			}
			if (!string.IsNullOrEmpty(rawRisk))
			{
				if (!(await _riskVerificationService.TryVerifyAsync(this, rawRisk, xamlRoot)))
				{
					return (Result: null, Error: "LoginQR_RiskVerifyIncomplete".GetLocalized());
				}
				continue;
			}
			if (response.IsSuccess && response.Data != null)
			{
				return (Result: response.Data, Error: null);
			}
			if (!string.IsNullOrEmpty(Aigis))
			{
				Aigis = null;
				continue;
			}
			return (Result: null, Error: $"[{response.RetCode}] {response.Message}");
		}
		return (Result: null, Error: "LoginQR_TooManyVerifyAttempts".GetLocalized());
	}

	private void AccountTextBox_TextChanged(object sender, TextChangedEventArgs e)
	{
		UpdatePrimaryButtonState();
	}

	private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
	{
		UpdatePrimaryButtonState();
	}

	private void UpdatePrimaryButtonState()
	{
		base.IsPrimaryButtonEnabled = !string.IsNullOrEmpty(Account) && !string.IsNullOrEmpty(Password);
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///Views/Dialogs/OverseaPasswordLoginDialog.xaml");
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
			AccountTextBox = target.As<TextBox>();
			AccountTextBox.TextChanged += AccountTextBox_TextChanged;
			break;
		case 3:
			PasswordBox = target.As<PasswordBox>();
			PasswordBox.PasswordChanged += PasswordBox_PasswordChanged;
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
