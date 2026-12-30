using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Microsoft.UI;
using Microsoft.UI.Text;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using WinRT.Interop;
using Windows.Graphics;

namespace FufuLauncher.Helpers;

public static class MonitorHelper
{
	public sealed record GameMonitor(int Index, bool IsPrimary, int X, int Y, int Width, int Height, int WorkX, int WorkY, int WorkWidth, int WorkHeight);

	private struct Rect
	{
		public int Left;

		public int Top;

		public int Right;

		public int Bottom;
	}

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	private struct MonitorInfoEx
	{
		public int cbSize;

		public Rect rcMonitor;

		public Rect rcWork;

		public uint dwFlags;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
		public string szDevice;
	}

	private delegate bool MonitorEnumProc(nint hMonitor, nint hdc, ref Rect rect, nint data);

	private const uint MonitorInfoPrimary = 1u;

	[DllImport("user32.dll")]
	private static extern bool EnumDisplayMonitors(nint hdc, nint clip, MonitorEnumProc callback, nint data);

	[DllImport("user32.dll", CharSet = CharSet.Unicode, EntryPoint = "GetMonitorInfoW")]
	private static extern bool GetMonitorInfo(nint hMonitor, ref MonitorInfoEx info);

	public static IReadOnlyList<GameMonitor> GetAll()
	{
		List<MonitorInfoEx> monitors = new List<MonitorInfoEx>();
		try
		{
			EnumDisplayMonitors(IntPtr.Zero, IntPtr.Zero, delegate(nint hMonitor, nint hdc, ref Rect rect, nint data)
			{
				MonitorInfoEx info = new MonitorInfoEx
				{
					cbSize = Marshal.SizeOf<MonitorInfoEx>()
				};
				if (GetMonitorInfo(hMonitor, ref info))
				{
					monitors.Add(info);
				}
				return true;
			}, IntPtr.Zero);
		}
		catch
		{
		}
		List<GameMonitor> list = new List<GameMonitor>(monitors.Count);
		int num = 0;
		foreach (MonitorInfoEx item in monitors)
		{
			if ((item.dwFlags & 1) != 0)
			{
				list.Add(CreateMonitor(++num, isPrimary: true, item));
			}
		}
		foreach (MonitorInfoEx item2 in monitors)
		{
			if ((item2.dwFlags & 1) == 0)
			{
				list.Add(CreateMonitor(++num, isPrimary: false, item2));
			}
		}
		return list;
	}

	public static void IdentifyAll()
	{
		foreach (GameMonitor item2 in GetAll())
		{
			Window window = new Window();
			window.ExtendsContentIntoTitleBar = true;
			Grid grid = new Grid
			{
				Background = new SolidColorBrush(Colors.Black)
				{
					Opacity = 0.8
				},
				VerticalAlignment = VerticalAlignment.Stretch,
				HorizontalAlignment = HorizontalAlignment.Stretch
			};
			TextBlock item = new TextBlock
			{
				Text = item2.Index.ToString(),
				FontSize = 140.0,
				Foreground = new SolidColorBrush(Colors.White),
				HorizontalAlignment = HorizontalAlignment.Center,
				VerticalAlignment = VerticalAlignment.Center,
				FontWeight = FontWeights.Bold
			};
			grid.Children.Add(item);
			window.Content = grid;
			AppWindow fromWindowId = AppWindow.GetFromWindowId(Win32Interop.GetWindowIdFromWindow(WindowNative.GetWindowHandle(window)));
			if (fromWindowId != null)
			{
				OverlappedPresenter overlappedPresenter = fromWindowId.Presenter as OverlappedPresenter;
				if (overlappedPresenter != null)
				{
					overlappedPresenter.SetBorderAndTitleBar(hasBorder: false, hasTitleBar: false);
					overlappedPresenter.IsAlwaysOnTop = true;
				}
				SizeInt32 size = new SizeInt32(250, 250);
				fromWindowId.Resize(size);
				int x = item2.WorkX + (item2.WorkWidth - size.Width) / 2;
				int y = item2.WorkY + (item2.WorkHeight - size.Height) / 2;
				fromWindowId.Move(new PointInt32(x, y));
			}
			window.Activate();
			DispatcherTimer dispatcherTimer = new DispatcherTimer();
			dispatcherTimer.Interval = TimeSpan.FromSeconds(3.0);
			dispatcherTimer.Tick += delegate(object? s, object args)
			{
				window.Close();
				((DispatcherTimer)s).Stop();
			};
			dispatcherTimer.Start();
		}
	}

	private static GameMonitor CreateMonitor(int index, bool isPrimary, MonitorInfoEx info)
	{
		return new GameMonitor(index, isPrimary, info.rcMonitor.Left, info.rcMonitor.Top, info.rcMonitor.Right - info.rcMonitor.Left, info.rcMonitor.Bottom - info.rcMonitor.Top, info.rcWork.Left, info.rcWork.Top, info.rcWork.Right - info.rcWork.Left, info.rcWork.Bottom - info.rcWork.Top);
	}
}
