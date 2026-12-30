using System;
using System.IO;
using System.Runtime.InteropServices;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using WinRT.Interop;
using WinUIEx;
using Windows.Graphics;

namespace FufuLauncher.Tray;

internal sealed class TrayIconHostWindow : Window
{
	private const int GwlExStyle = -20;

	private const long WsExLayered = 524288L;

	private const long WsExToolWindow = 128L;

	private const uint LwaAlpha = 2u;

	private readonly DispatcherQueue _dispatcherQueue;

	private readonly DispatcherQueueTimer _retryTimer;

	private FlyoutBase? _pendingFlyout;

	private int _retryCount;

	public TrayIconHostWindow()
	{
		base.Content = new Border();
		if (base.Content is FrameworkElement frameworkElement)
		{
			frameworkElement.Loaded += OnContentLoaded;
		}
		_dispatcherQueue = DispatcherQueue.GetForCurrentThread();
		_retryTimer = _dispatcherQueue.CreateTimer();
		_retryTimer.Interval = TimeSpan.FromMilliseconds(50.0);
		_retryTimer.Tick += OnRetryTick;
		nint windowHandle = WindowNative.GetWindowHandle(this);
		long num = ((IntPtr)GetWindowLongPtr(windowHandle, -20)).ToInt64();
		SetWindowLongPtr(windowHandle, -20, new IntPtr(num | 0x80000 | 0x80));
		SetLayeredWindowAttributes(windowHandle, 0u, 0, 2u);
		base.AppWindow.Title = "FufuLauncherTrayHost";
		try
		{
			base.AppWindow.IsShownInSwitchers = false;
		}
		catch
		{
		}
		if (base.AppWindow.Presenter is OverlappedPresenter overlappedPresenter)
		{
			overlappedPresenter.IsMaximizable = false;
			overlappedPresenter.IsMinimizable = false;
			overlappedPresenter.IsResizable = false;
			overlappedPresenter.IsAlwaysOnTop = true;
			overlappedPresenter.SetBorderAndTitleBar(hasBorder: false, hasTitleBar: false);
		}
	}

	public void ApplyTheme(ElementTheme theme)
	{
		if (base.Content is FrameworkElement frameworkElement)
		{
			frameworkElement.RequestedTheme = theme;
		}
	}

	public void ShowFlyoutAt(FlyoutBase flyout, TrayNativeMethods.TrayRect icon)
	{
		icon.Left -= 8;
		icon.Top -= 8;
		icon.Right += 8;
		icon.Bottom += 8;
		MoveAndResize(icon);
		_pendingFlyout = flyout;
		_retryCount = 0;
		Trace("host show requested");
		Activate();
		this.SetForegroundWindow();
		_dispatcherQueue.TryEnqueue(TryShowPending);
	}

	public void MoveAndResize(TrayNativeMethods.TrayRect icon)
	{
		int width = Math.Max(1, icon.Right - icon.Left);
		int height = Math.Max(1, icon.Bottom - icon.Top);
		try
		{
			base.AppWindow.MoveAndResize(new RectInt32(icon.Left, icon.Top, width, height));
		}
		catch
		{
		}
	}

	private void OnContentLoaded(object sender, RoutedEventArgs e)
	{
		_dispatcherQueue.TryEnqueue(TryShowPending);
	}

	private void TryShowPending()
	{
		FlyoutBase pendingFlyout = _pendingFlyout;
		if ((object)pendingFlyout == null)
		{
			return;
		}
		if (!(base.Content is FrameworkElement { XamlRoot: not null } frameworkElement))
		{
			Trace($"host content not ready, retry {_retryCount}");
			if (_retryCount++ < 20)
			{
				_retryTimer.Start();
			}
			return;
		}
		try
		{
			Trace("showing flyout");
			pendingFlyout.ShowAt(frameworkElement, new FlyoutShowOptions
			{
				Placement = FlyoutPlacementMode.Auto,
				ShowMode = FlyoutShowMode.Standard
			});
			Trace("flyout shown");
			_pendingFlyout = null;
			_retryTimer.Stop();
		}
		catch (Exception value)
		{
			Trace($"flyout failed: {value}");
		}
	}

	private static void Trace(string message)
	{
		try
		{
			File.AppendAllText(Path.Combine(Path.GetTempPath(), "FufuLauncher-tray.log"), $"{DateTime.Now:HH:mm:ss.fff} host {message}{Environment.NewLine}");
		}
		catch
		{
		}
	}

	private void OnRetryTick(DispatcherQueueTimer sender, object args)
	{
		TryShowPending();
	}

	private static nint GetWindowLongPtr(nint hWnd, int nIndex)
	{
		if (IntPtr.Size != 8)
		{
			return new IntPtr(GetWindowLong32(hWnd, nIndex));
		}
		return GetWindowLongPtr64(hWnd, nIndex);
	}

	private static nint SetWindowLongPtr(nint hWnd, int nIndex, nint value)
	{
		if (IntPtr.Size != 8)
		{
			return new IntPtr(SetWindowLong32(hWnd, nIndex, ((IntPtr)value).ToInt32()));
		}
		return SetWindowLongPtr64(hWnd, nIndex, value);
	}

	[DllImport("user32.dll", EntryPoint = "GetWindowLongPtrW", SetLastError = true)]
	private static extern nint GetWindowLongPtr64(nint hWnd, int nIndex);

	[DllImport("user32.dll", EntryPoint = "GetWindowLongW", SetLastError = true)]
	private static extern int GetWindowLong32(nint hWnd, int nIndex);

	[DllImport("user32.dll", EntryPoint = "SetWindowLongPtrW", SetLastError = true)]
	private static extern nint SetWindowLongPtr64(nint hWnd, int nIndex, nint dwNewLong);

	[DllImport("user32.dll", EntryPoint = "SetWindowLongW", SetLastError = true)]
	private static extern int SetWindowLong32(nint hWnd, int nIndex, int dwNewLong);

	[DllImport("user32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool SetLayeredWindowAttributes(nint hWnd, uint crKey, byte bAlpha, uint dwFlags);
}
