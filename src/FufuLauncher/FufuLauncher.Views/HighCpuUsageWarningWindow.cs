using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using FufuLauncher.Helpers;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Markup;
using WinRT;
using WinRT.FufuLauncherVtableClasses;
using Windows.Graphics;

namespace FufuLauncher.Views;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.Markup.IComponentConnector")]
[WinRTExposedType(typeof(FufuLauncher_Views_AboutPage_AboutPage_obj1_BindingsWinRTTypeDetails))]
public sealed class HighCpuUsageWarningWindow : Window, IComponentConnector
{
	private FeedbackWindow? _feedbackWindow;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid AppTitleBar;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock UsageText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private bool _contentLoaded;

	public HighCpuUsageWarningWindow(double cpuUsage)
	{
		InitializeComponent();
		base.ExtendsContentIntoTitleBar = true;
		SetTitleBar(AppTitleBar);
		UsageText.Text = string.Format("HighCpuUsage_SampleUsage_Format".GetLocalized(), cpuUsage);
		SizeInt32 size = new SizeInt32(620, 430);
		base.AppWindow.Resize(size);
		CenterWindow(size);
		if (base.AppWindow.Presenter is OverlappedPresenter overlappedPresenter)
		{
			overlappedPresenter.IsAlwaysOnTop = true;
			overlappedPresenter.IsResizable = false;
			overlappedPresenter.IsMaximizable = false;
		}
	}

	private void CenterWindow(SizeInt32 size)
	{
		DisplayArea fromWindowId = DisplayArea.GetFromWindowId(base.AppWindow.Id, DisplayAreaFallback.Primary);
		if (!(fromWindowId == null))
		{
			base.AppWindow.Move(new PointInt32(fromWindowId.WorkArea.X + (fromWindowId.WorkArea.Width - size.Width) / 2, fromWindowId.WorkArea.Y + (fromWindowId.WorkArea.Height - size.Height) / 2));
		}
	}

	private void OnDismissClick(object sender, RoutedEventArgs e)
	{
		Close();
	}

	private void OnFeedbackClick(object sender, RoutedEventArgs e)
	{
		if ((object)_feedbackWindow == null)
		{
			_feedbackWindow = new FeedbackWindow();
		}
		_feedbackWindow.Closed += delegate
		{
			_feedbackWindow = null;
		};
		_feedbackWindow.Activate();
	}

	private void OnExitClick(object sender, RoutedEventArgs e)
	{
		Application.Current.Exit();
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///Views/Windows/HighCpuUsageWarningWindow.xaml");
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
			target.As<Button>().Click += OnDismissClick;
			break;
		case 4:
			target.As<Button>().Click += OnFeedbackClick;
			break;
		case 5:
			target.As<Button>().Click += OnExitClick;
			break;
		case 6:
			UsageText = target.As<TextBlock>();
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
