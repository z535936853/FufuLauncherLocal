using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Principal;
using System.Threading;
using Microsoft.Diagnostics.Tracing;
using Microsoft.Diagnostics.Tracing.Session;

namespace FufuLauncher.Services;

public class FpsOverlayService
{
	private struct RECT
	{
		public int Left;

		public int Top;

		public int Right;

		public int Bottom;
	}

	private struct MSG
	{
		public nint hwnd;

		public uint message;

		public nint wParam;

		public nint lParam;

		public uint time;

		public int pt_x;

		public int pt_y;
	}

	private struct PAINTSTRUCT
	{
		public nint hdc;

		public bool fErase;

		public RECT rcPaint;

		public bool fRestore;

		public bool fIncUpdate;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)]
		public byte[] rgbReserved;
	}

	private struct WNDCLASSEX
	{
		public uint cbSize;

		public uint style;

		public nint lpfnWndProc;

		public int cbClsExtra;

		public int cbWndExtra;

		public nint hInstance;

		public nint hIcon;

		public nint hCursor;

		public nint hbrBackground;

		public string lpszMenuName;

		public string lpszClassName;

		public nint hIconSm;
	}

	private struct FILETIME
	{
		public uint dwLowDateTime;

		public uint dwHighDateTime;

		public ulong ToUInt64()
		{
			return ((ulong)dwHighDateTime << 32) | dwLowDateTime;
		}
	}

	private delegate nint WndProcDelegate(nint hWnd, uint msg, nint wParam, nint lParam);

	private static FpsOverlayService _instance;

	private bool _isRunning;

	private nint _overlayHwnd = IntPtr.Zero;

	private Thread _overlayThread;

	private Thread _statsThread;

	private Thread _etwThread;

	private int _targetPid;

	private TraceEventSession _etwSession;

	private int _currentFps;

	private int _etwFrameCount;

	private float _currentCpu;

	private float _currentGpu;

	private readonly string _logFilePath = Path.Combine(AppContext.BaseDirectory, "fps_overlay_debug.log");

	private const uint WS_EX_LAYERED = 524288u;

	private const uint WS_EX_TRANSPARENT = 32u;

	private const uint WS_EX_TOPMOST = 8u;

	private const uint WS_POPUP = 2147483648u;

	private const uint WS_VISIBLE = 268435456u;

	private const uint LWA_COLORKEY = 1u;

	private const int TRANSPARENT = 1;

	private const int SM_CXSCREEN = 0;

	private const int SM_CYSCREEN = 1;

	private const uint WM_DESTROY = 2u;

	private const uint WM_PAINT = 15u;

	private const uint WM_CLOSE = 16u;

	private const uint WM_TIMER = 275u;

	private WndProcDelegate _wndProcDelegate;

	public static FpsOverlayService Instance => _instance ?? (_instance = new FpsOverlayService());

	[DllImport("user32.dll", SetLastError = true)]
	private static extern nint CreateWindowEx(uint dwExStyle, string lpClassName, string lpWindowName, uint dwStyle, int x, int y, int nWidth, int nHeight, nint hWndParent, nint hMenu, nint hInstance, nint lpParam);

	[DllImport("user32.dll", SetLastError = true)]
	private static extern bool SetLayeredWindowAttributes(nint hwnd, uint crKey, byte bAlpha, uint dwFlags);

	[DllImport("gdi32.dll")]
	private static extern nint CreateFont(int cHeight, int cWidth, int cEscapement, int cOrientation, int cWeight, uint bItalic, uint bUnderline, uint bStrikeOut, uint iCharSet, uint iOutPrecision, uint iClipPrecision, uint iQuality, uint iPitchAndFamily, string pszFaceName);

	[DllImport("gdi32.dll")]
	private static extern nint SelectObject(nint hdc, nint h);

	[DllImport("gdi32.dll")]
	private static extern bool DeleteObject(nint ho);

	[DllImport("gdi32.dll")]
	private static extern uint SetTextColor(nint hdc, int crColor);

	[DllImport("gdi32.dll")]
	private static extern int SetBkMode(nint hdc, int iBkMode);

	[DllImport("gdi32.dll")]
	private static extern nint CreateSolidBrush(uint crColor);

	[DllImport("user32.dll")]
	private static extern bool DrawText(nint hDC, string lpString, int nCount, ref RECT lpRect, uint uFormat);

	[DllImport("user32.dll")]
	private static extern int GetSystemMetrics(int nIndex);

	[DllImport("user32.dll", SetLastError = true)]
	private static extern ushort RegisterClassEx(ref WNDCLASSEX lpwcx);

	[DllImport("user32.dll")]
	private static extern nint DefWindowProc(nint hWnd, uint uMsg, nint wParam, nint lParam);

	[DllImport("user32.dll")]
	private static extern sbyte GetMessage(out MSG lpMsg, nint hWnd, uint wMsgFilterMin, uint wMsgFilterMax);

	[DllImport("user32.dll")]
	private static extern bool TranslateMessage(ref MSG lpMsg);

	[DllImport("user32.dll")]
	private static extern nint DispatchMessage(ref MSG lpMsg);

	[DllImport("user32.dll")]
	private static extern nint SetTimer(nint hWnd, nint nIDEvent, uint uElapse, nint lpTimerFunc);

	[DllImport("user32.dll")]
	private static extern bool KillTimer(nint hWnd, nint uIDEvent);

	[DllImport("user32.dll")]
	private static extern nint BeginPaint(nint hwnd, out PAINTSTRUCT lpPaint);

	[DllImport("user32.dll")]
	private static extern bool EndPaint(nint hWnd, ref PAINTSTRUCT lpPaint);

	[DllImport("user32.dll")]
	private static extern bool InvalidateRect(nint hWnd, nint lpRect, bool bErase);

	[DllImport("user32.dll")]
	private static extern void PostQuitMessage(int nExitCode);

	[DllImport("user32.dll")]
	private static extern bool PostMessage(nint hWnd, uint Msg, nint wParam, nint lParam);

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool GetSystemTimes(out FILETIME lpIdleTime, out FILETIME lpKernelTime, out FILETIME lpUserTime);

	private void Log(string message)
	{
		string text = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}] {message}";
		try
		{
			File.AppendAllText(_logFilePath, text + Environment.NewLine);
		}
		catch
		{
		}
	}

	public bool IsAdministrator()
	{
		using WindowsIdentity ntIdentity = WindowsIdentity.GetCurrent();
		return new WindowsPrincipal(ntIdentity).IsInRole(WindowsBuiltInRole.Administrator);
	}

	public void StartOverlay(int targetProcessId)
	{
		if (!_isRunning)
		{
			if (!IsAdministrator())
			{
				throw new UnauthorizedAccessException("StartOverlay requires Administrator privileges.");
			}
			try
			{
				File.WriteAllText(_logFilePath, $"--- Log Initialization (Target PID: {targetProcessId}) ---{Environment.NewLine}");
			}
			catch
			{
			}
			_targetPid = targetProcessId;
			_isRunning = true;
			Log($"StartOverlay triggered, Target PID: {_targetPid}");
			_overlayThread = new Thread(InitializeAndRunOverlay);
			_overlayThread.SetApartmentState(ApartmentState.STA);
			_overlayThread.IsBackground = true;
			_overlayThread.Start();
			_etwThread = new Thread(MonitorEtwEvents);
			_etwThread.IsBackground = true;
			_etwThread.Start();
			_statsThread = new Thread(MonitorSystemStats);
			_statsThread.IsBackground = true;
			_statsThread.Start();
		}
	}

	public void StopOverlay()
	{
		if (!_isRunning)
		{
			return;
		}
		Log("StopOverlay triggered, cleaning up resources.");
		_isRunning = false;
		if (_overlayHwnd != IntPtr.Zero)
		{
			PostMessage(_overlayHwnd, 16u, IntPtr.Zero, IntPtr.Zero);
		}
		try
		{
			_etwSession?.Stop();
			_etwSession?.Dispose();
		}
		catch (Exception ex)
		{
			Log("ETW Session cleanup exception: " + ex.Message);
		}
	}

	private void MonitorEtwEvents()
	{
		Log("ETW DXGI Monitor Thread Started.");
		try
		{
			string text = "FufuFpsEtwSession_" + Guid.NewGuid().ToString("N");
			if (TraceEventSession.GetActiveSessionNames().Contains(text))
			{
				new TraceEventSession(text).Stop();
			}
			_etwSession = new TraceEventSession(text);
			Guid providerGuid = new Guid("CA11C036-0102-4A2D-A6AD-F03CFED5D3C9");
			_etwSession.EnableProvider(providerGuid, TraceEventLevel.Verbose, ulong.MaxValue);
			_etwSession.Source.Dynamic.All += delegate(TraceEvent data)
			{
				try
				{
					if (data.ProcessID == _targetPid && (data.ID == (TraceEventID)42 || string.Equals(data.EventName, "DXGIPresent/Start", StringComparison.OrdinalIgnoreCase)))
					{
						Interlocked.Increment(ref _etwFrameCount);
					}
				}
				catch
				{
				}
			};
			_etwSession.Source.Process();
		}
		catch (Exception ex)
		{
			Log("ETW Monitor initialization failed: " + ex.Message);
		}
		Log("ETW DXGI Monitor Thread Exited.");
	}

	private void MonitorSystemStats()
	{
		Log("Hardware Stats Monitor Thread Started.");
		Dictionary<string, PerformanceCounter> dictionary = new Dictionary<string, PerformanceCounter>();
		PerformanceCounterCategory performanceCounterCategory = null;
		ulong num = 0uL;
		ulong num2 = 0uL;
		try
		{
			performanceCounterCategory = new PerformanceCounterCategory("GPU Engine");
			Log("GPU Engine Category initialized.");
		}
		catch (Exception ex)
		{
			Log("GPU Engine initialization exception (Platform unsupported, GPU will show N/A): " + ex.Message);
		}
		while (_isRunning)
		{
			try
			{
				if (_targetPid > 0)
				{
					Process processById = Process.GetProcessById(_targetPid);
					if (processById == null || processById.HasExited)
					{
						Log("Target process exited, terminating monitor.");
						StopOverlay();
						break;
					}
				}
				if (GetSystemTimes(out var lpIdleTime, out var lpKernelTime, out var lpUserTime))
				{
					ulong num3 = lpIdleTime.ToUInt64();
					ulong num4 = lpKernelTime.ToUInt64() + lpUserTime.ToUInt64();
					if (num2 != 0L)
					{
						ulong num5 = num4 - num2;
						ulong num6 = num3 - num;
						if (num5 != 0)
						{
							_currentCpu = (float)((double)(num5 - num6) * 100.0 / (double)num5);
						}
					}
					num = num3;
					num2 = num4;
				}
				if (performanceCounterCategory != null)
				{
					try
					{
						List<string> list = (from x in performanceCounterCategory.GetInstanceNames()
							where x.Contains($"pid_{_targetPid}_") && x.EndsWith("engtype_3D")
							select x).ToList();
						float num7 = 0f;
						foreach (string item in dictionary.Keys.Except(list).ToList())
						{
							dictionary[item].Dispose();
							dictionary.Remove(item);
						}
						foreach (string item2 in list)
						{
							if (!dictionary.ContainsKey(item2))
							{
								PerformanceCounter performanceCounter = new PerformanceCounter("GPU Engine", "Utilization Percentage", item2, readOnly: true);
								performanceCounter.NextValue();
								dictionary[item2] = performanceCounter;
							}
							else
							{
								num7 += dictionary[item2].NextValue();
							}
						}
						_currentGpu = num7;
					}
					catch
					{
						_currentGpu = -1f;
					}
				}
				Thread.Sleep(1000);
			}
			catch
			{
				StopOverlay();
				break;
			}
		}
		foreach (PerformanceCounter value in dictionary.Values)
		{
			value.Dispose();
		}
	}

	private void InitializeAndRunOverlay()
	{
		Log("Window Render Thread Started.");
		string text = "FufuFpsOverlayClass_" + Guid.NewGuid().ToString("N");
		_wndProcDelegate = WndProc;
		WNDCLASSEX lpwcx = new WNDCLASSEX
		{
			cbSize = (uint)Marshal.SizeOf(typeof(WNDCLASSEX)),
			style = 3u,
			lpfnWndProc = Marshal.GetFunctionPointerForDelegate(_wndProcDelegate),
			hInstance = Process.GetCurrentProcess().Handle,
			lpszClassName = text,
			hbrBackground = CreateSolidBrush(0u)
		};
		RegisterClassEx(ref lpwcx);
		int systemMetrics = GetSystemMetrics(0);
		int systemMetrics2 = GetSystemMetrics(1);
		_overlayHwnd = CreateWindowEx(524328u, text, "FufuFpsOverlay", 2415919104u, 0, 0, systemMetrics, systemMetrics2, IntPtr.Zero, IntPtr.Zero, lpwcx.hInstance, IntPtr.Zero);
		if (_overlayHwnd != IntPtr.Zero)
		{
			SetLayeredWindowAttributes(_overlayHwnd, 0u, 0, 1u);
			SetTimer(_overlayHwnd, 1, 1000u, IntPtr.Zero);
			MSG lpMsg;
			while (GetMessage(out lpMsg, IntPtr.Zero, 0u, 0u) > 0)
			{
				TranslateMessage(ref lpMsg);
				DispatchMessage(ref lpMsg);
			}
		}
	}

	private nint WndProc(nint hWnd, uint msg, nint wParam, nint lParam)
	{
		switch (msg)
		{
		case 275u:
			_currentFps = Interlocked.Exchange(ref _etwFrameCount, 0);
			InvalidateRect(hWnd, IntPtr.Zero, bErase: true);
			return IntPtr.Zero;
		case 15u:
		{
			PAINTSTRUCT lpPaint;
			nint num = BeginPaint(hWnd, out lpPaint);
			nint num2 = CreateFont(24, 0, 0, 0, 700, 0u, 0u, 0u, 1u, 0u, 0u, 5u, 0u, "Consolas");
			nint h = SelectObject(num, num2);
			SetBkMode(num, 1);
			SetTextColor(num, 65280);
			RECT lpRect = new RECT
			{
				Left = 20,
				Top = 20,
				Right = 400,
				Bottom = 200
			};
			string value = ((_currentGpu < 0f) ? "N/A" : $"{_currentGpu:F1}%");
			string text = $"FPS: {_currentFps}\nCPU: {_currentCpu:F1}%\nGPU: {value}";
			DrawText(num, text, text.Length, ref lpRect, 256u);
			SelectObject(num, h);
			DeleteObject(num2);
			EndPaint(hWnd, ref lpPaint);
			return IntPtr.Zero;
		}
		case 2u:
			KillTimer(hWnd, 1);
			PostQuitMessage(0);
			return IntPtr.Zero;
		default:
			return DefWindowProc(hWnd, msg, wParam, lParam);
		}
	}
}
