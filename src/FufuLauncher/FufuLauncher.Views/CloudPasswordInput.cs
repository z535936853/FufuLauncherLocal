using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using FufuLauncher.Helpers;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Markup;
using WinRT;
using WinRT.FufuLauncherVtableClasses;

namespace FufuLauncher.Views;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.IUIElementOverrides")]
[WinRTExposedType(typeof(FufuLauncher_Views_Controls_CycleChallenge_SpiralAbyssPanelWinRTTypeDetails))]
public sealed class CloudPasswordInput : UserControl, IComponentConnector
{
	private const string ShowPasswordGlyph = "\ue5f2";

	private const string HidePasswordGlyph = "\ue5f5";

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock InputLabel;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private PasswordBox Input;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button RevealButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private FontIcon RevealIcon;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private bool _contentLoaded;

	public string Label
	{
		get
		{
			return InputLabel.Text;
		}
		set
		{
			InputLabel.Text = value;
		}
	}

	public string PlaceholderText
	{
		get
		{
			return Input.PlaceholderText;
		}
		set
		{
			Input.PlaceholderText = value;
		}
	}

	public string Password
	{
		get
		{
			return Input.Password;
		}
		set
		{
			Input.Password = value;
		}
	}

	public CloudPasswordInput()
	{
		InitializeComponent();
		AutomationProperties.SetLabeledBy(Input, InputLabel);
		MaskPassword();
	}

	public void FocusInput()
	{
		Input.Focus(FocusState.Programmatic);
	}

	public void MaskPassword()
	{
		SetPasswordVisibility(visible: false);
	}

	private void OnRevealClick(object sender, RoutedEventArgs e)
	{
		SetPasswordVisibility(Input.PasswordRevealMode == PasswordRevealMode.Hidden);
	}

	private void SetPasswordVisibility(bool visible)
	{
		Input.PasswordRevealMode = ((!visible) ? PasswordRevealMode.Hidden : PasswordRevealMode.Visible);
		RevealIcon.Glyph = (visible ? "\ue5f5" : "\ue5f2");
		string localized = (visible ? "CloudSync_HidePassword" : "CloudSync_ShowPassword").GetLocalized();
		AutomationProperties.SetName(RevealButton, localized);
		ToolTipService.SetToolTip(RevealButton, localized);
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///Views/Controls/CloudPasswordInput.xaml");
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
			InputLabel = target.As<TextBlock>();
			break;
		case 3:
			Input = target.As<PasswordBox>();
			break;
		case 4:
			RevealButton = target.As<Button>();
			RevealButton.Click += OnRevealClick;
			break;
		case 5:
			RevealIcon = target.As<FontIcon>();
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
