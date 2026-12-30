using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.IO;
using FufuLauncher.Helpers;
using Microsoft.UI;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.Navigation;
using WinRT;
using WinRT.FufuLauncherVtableClasses;
using WinRT.Interop;
using Windows.ApplicationModel;
using Windows.Graphics;

namespace FufuLauncher.Views;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.Markup.IComponentConnector")]
[WinRTExposedType(typeof(FufuLauncher_Views_AboutPage_AboutPage_obj1_BindingsWinRTTypeDetails))]
public sealed class AnnouncementWindow : Window, IComponentConnector
{
	private LocalFontServer _fontServer;

	private AppWindow _appWindow;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid AppTitleBar;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Frame ContentFrame;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private bool _contentLoaded;

	public AnnouncementWindow()
	{
		InitializeComponent();
		InitializeAppWindow();
		base.ExtendsContentIntoTitleBar = true;
		SetTitleBar(AppTitleBar);
		base.Title = "AnnouncementWindow_GameAnnouncement".GetLocalized();
		StartFontServer();
		base.Closed += delegate
		{
			_fontServer?.Stop();
		};
		ContentFrame.Navigated += ContentFrame_Navigated;
		ContentFrame.Navigate(typeof(AnnouncementPage));
	}

	private void InitializeAppWindow()
	{
		WindowId windowIdFromWindow = Win32Interop.GetWindowIdFromWindow(WindowNative.GetWindowHandle(this));
		_appWindow = AppWindow.GetFromWindowId(windowIdFromWindow);
	}

	private void ContentFrame_Navigated(object sender, NavigationEventArgs e)
	{
		if (e.Content is AnnouncementPage announcementPage)
		{
			announcementPage.ResizeRequested += OnResizeRequested;
			announcementPage.CloseRequested += delegate
			{
				Close();
			};
		}
	}

	private void OnResizeRequested(double contentWidth, double contentHeight)
	{
		if (_appWindow == null)
		{
			return;
		}
		double rasterizationScale = base.Content.XamlRoot.RasterizationScale;
		int width = (int)(Math.Max(contentWidth, 800.0) * rasterizationScale);
		int num = (int)((contentHeight + 32.0) * rasterizationScale);
		DisplayArea fromWindowId = DisplayArea.GetFromWindowId(_appWindow.Id, DisplayAreaFallback.Primary);
		if (fromWindowId != null)
		{
			int num2 = (int)((double)fromWindowId.WorkArea.Height * 0.9);
			if (num > num2)
			{
				num = num2;
			}
		}
		_appWindow.Resize(new SizeInt32(width, num));
		CenterAppWindow(fromWindowId);
	}

	private void CenterAppWindow(DisplayArea displayArea)
	{
		if (!(displayArea == null))
		{
			PointInt32 position = _appWindow.Position;
			position.X = (displayArea.WorkArea.Width - _appWindow.Size.Width) / 2;
			position.Y = (displayArea.WorkArea.Height - _appWindow.Size.Height) / 2;
			_appWindow.Move(position);
		}
	}

	private void StartFontServer()
	{
		try
		{
			string text = Path.Combine(AppContext.BaseDirectory, "Assets", "zh-cn.ttf");
			try
			{
				if (!File.Exists(text))
				{
					text = Path.Combine(Package.Current.InstalledLocation.Path, "Assets", "zh-cn.ttf");
				}
			}
			catch
			{
			}
			if (File.Exists(text))
			{
				_fontServer = new LocalFontServer(text);
				_fontServer.Start();
			}
		}
		catch (Exception)
		{
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///Views/Windows/AnnouncementWindow.xaml");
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
			ContentFrame = target.As<Frame>();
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
