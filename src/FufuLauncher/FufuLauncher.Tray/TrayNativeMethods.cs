using System;
using System.Runtime.InteropServices;

namespace FufuLauncher.Tray;

internal static class TrayNativeMethods
{
	internal struct TrayRect
	{
		public int Left;

		public int Top;

		public int Right;

		public int Bottom;
	}

	internal struct TrayPoint
	{
		public int X;

		public int Y;
	}

	internal struct NotifyIconIdentifier
	{
		public uint cbSize;

		public nint hWnd;

		public uint uID;

		public Guid guidItem;
	}

	[DllImport("shell32.dll")]
	internal static extern int Shell_NotifyIconGetRect(ref NotifyIconIdentifier identifier, out TrayRect iconLocation);

	[DllImport("user32.dll")]
	[return: MarshalAs(UnmanagedType.Bool)]
	internal static extern bool GetCursorPos(out TrayPoint point);
}
