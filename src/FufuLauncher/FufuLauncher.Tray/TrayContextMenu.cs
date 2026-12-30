using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Microsoft.UI;
using Microsoft.UI.Content;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Markup;
using WinRT;
using WinRT.FufuLauncherVtableClasses;
using WinRT.Interop;
using WinUIEx;

namespace FufuLauncher.Tray;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.Controls.Primitives.IFlyoutBaseOverrides")]
[WinRTExposedType(typeof(FufuLauncher_Tray_TrayContextMenuWinRTTypeDetails))]
internal sealed class TrayContextMenu : Flyout, IComponentConnector
{
	private const int DwmwaWindowCornerPreference = 33;

	private const int DwmwaBorderColor = 34;

	private const int DwmwcpRound = 2;

	private const int DwmwaColorNone = -2;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid Root;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private bool _contentLoaded;

	public TrayContextMenu(TrayContextMenuViewModel viewModel)
	{
		base.AllowFocusOnInteraction = false;
		InitializeComponent();
		Root.DataContext = viewModel;
		base.Opened += OnOpened;
	}

	public void ApplyTheme(ElementTheme theme)
	{
		Root.RequestedTheme = theme;
	}

	private void OnOpened(object? sender, object e)
	{
		Root.DispatcherQueue.TryEnqueue(ApplyRoundedCorners);
	}

	private void ApplyRoundedCorners()
	{
		try
		{
			WindowEx mainWindow = App.MainWindow;
			nint mainWindowHandle = (((object)mainWindow != null) ? WindowNative.GetWindowHandle(mainWindow) : IntPtr.Zero);
			ContentIslandEnvironment contentIslandEnvironment = Root.XamlRoot?.ContentIslandEnvironment;
			ApplyToWindow(((object)contentIslandEnvironment != null) ? Win32Interop.GetWindowFromWindowId(contentIslandEnvironment.AppWindowId) : IntPtr.Zero, mainWindowHandle);
			ApplyToWindow(GetForegroundWindow(), mainWindowHandle);
		}
		catch
		{
		}
	}

	private static void ApplyToWindow(nint hwnd, nint mainWindowHandle)
	{
		if (hwnd != IntPtr.Zero && hwnd != mainWindowHandle)
		{
			GetWindowThreadProcessId(hwnd, out var processId);
			if (processId == (uint)Environment.ProcessId)
			{
				int attributeValue = 2;
				DwmSetWindowAttribute(hwnd, 33, ref attributeValue, 4);
				int attributeValue2 = -2;
				DwmSetWindowAttribute(hwnd, 34, ref attributeValue2, 4);
			}
		}
	}

	[DllImport("dwmapi.dll")]
	private static extern int DwmSetWindowAttribute(nint hwnd, int attribute, ref int attributeValue, int attributeSize);

	[DllImport("user32.dll")]
	private static extern uint GetWindowThreadProcessId(nint hwnd, out uint processId);

	[DllImport("user32.dll")]
	private static extern nint GetForegroundWindow();

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///Tray/TrayContextMenu.xaml");
			Application.LoadComponent(this, resourceLocator, ComponentResourceLocation.Application);
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public void Connect(int connectionId, object target)
	{
		if (connectionId == 2)
		{
			Root = target.As<Grid>();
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
