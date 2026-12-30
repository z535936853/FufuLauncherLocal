using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Messaging;
using FufuLauncher.Contracts.Services;
using FufuLauncher.Helpers;
using FufuLauncher.Messages;
using Microsoft.UI;
using WinRT;
using Windows.Graphics;
using Windows.Graphics.Capture;
using Windows.Graphics.DirectX;
using Windows.Graphics.DirectX.Direct3D11;
using Windows.Graphics.Imaging;
using Windows.Storage.Streams;
using Windows.System;
using Windows.UI;

namespace FufuLauncher.Services;

public class ScreenshotService : IScreenshotService, IDisposable
{
	[ComImport]
	[Guid("A9B3D012-3DF2-4EE3-B8D1-8695F457D3C1")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	private interface IDirect3DDxgiInterfaceAccess
	{
		nint GetInterface([In] ref Guid iid);
	}

	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	private delegate int CreateDirect3D11DeviceFromDXGIDeviceDelegate(nint dxgiDevice, out nint graphicsDevice);

	private delegate nint LowLevelKeyboardProc(int nCode, nint wParam, nint lParam);

	private delegate bool EnumWindowsProc(nint hWnd, nint lParam);

	private struct POINT
	{
		public int x;

		public int y;
	}

	private struct MSG
	{
		public nint hwnd;

		public uint message;

		public nint wParam;

		public nint lParam;

		public uint time;

		public POINT pt;
	}

	private readonly ILocalSettingsService _settingsService;

	private readonly INotificationService _notificationService;

	private const string ScreenshotEnabledKey = "IsScreenshotEnabled";

	private const string ScreenshotHotkeyKey = "ScreenshotHotkey";

	private const string ScreenshotSavePathKey = "ScreenshotSavePath";

	private const int WH_KEYBOARD_LL = 13;

	private const int WM_KEYDOWN = 256;

	private const int WM_SYSKEYDOWN = 260;

	private nint _keyboardHookId = IntPtr.Zero;

	private readonly LowLevelKeyboardProc _keyboardHookCallback;

	private Thread _hookThread;

	private int _gamePid;

	private nint _gameWindowHandle = IntPtr.Zero;

	private bool _isRunning;

	private bool _isCapturing;

	private VirtualKey _hotkey = VirtualKey.F12;

	private bool _hotkeyCtrl;

	private bool _hotkeyAlt;

	private bool _hotkeyShift;

	public bool IsRunning => _isRunning;

	public ScreenshotService(ILocalSettingsService settingsService, INotificationService notificationService)
	{
		_settingsService = settingsService;
		_notificationService = notificationService;
		_keyboardHookCallback = KeyboardHookCallback;
	}

	public async Task StartAsync(int gamePid)
	{
		if (_isRunning)
		{
			return;
		}
		object obj = await _settingsService.ReadSettingAsync("IsScreenshotEnabled");
		if (obj != null && Convert.ToBoolean(obj))
		{
			_gamePid = gamePid;
			await LoadHotkeySettingsAsync();
			_gameWindowHandle = FindMainWindowByPid(gamePid);
			if (_gameWindowHandle == IntPtr.Zero)
			{
				await Task.Delay(3000);
				_gameWindowHandle = FindMainWindowByPid(gamePid);
			}
			if (_gameWindowHandle != IntPtr.Zero)
			{
				_hookThread = new Thread(HookThreadProc)
				{
					IsBackground = true,
					Name = "ScreenshotHookThread"
				};
				_hookThread.Start();
				_isRunning = true;
			}
		}
	}

	public Task StopAsync()
	{
		if (!_isRunning)
		{
			return Task.CompletedTask;
		}
		try
		{
			if (_hookThread != null && _hookThread.IsAlive)
			{
				PostThreadMessage((uint)_hookThread.ManagedThreadId, 18u, IntPtr.Zero, IntPtr.Zero);
				_hookThread = null;
			}
		}
		catch (Exception)
		{
		}
		_isRunning = false;
		_gameWindowHandle = IntPtr.Zero;
		_gamePid = 0;
		return Task.CompletedTask;
	}

	private async Task LoadHotkeySettingsAsync()
	{
		try
		{
			string hotkeyStr = (await _settingsService.ReadSettingAsync("ScreenshotHotkey"))?.ToString() ?? "F12";
			ParseHotkey(hotkeyStr);
		}
		catch
		{
			_hotkey = VirtualKey.F12;
			_hotkeyCtrl = false;
			_hotkeyAlt = false;
			_hotkeyShift = false;
		}
	}

	private void ParseHotkey(string hotkeyStr)
	{
		_hotkeyCtrl = false;
		_hotkeyAlt = false;
		_hotkeyShift = false;
		_hotkey = VirtualKey.F12;
		if (string.IsNullOrWhiteSpace(hotkeyStr))
		{
			return;
		}
		string[] array = hotkeyStr.Split('+', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
		foreach (string text in array)
		{
			switch (text.ToUpperInvariant())
			{
			case "CTRL":
			case "CONTROL":
				_hotkeyCtrl = true;
				continue;
			case "ALT":
				_hotkeyAlt = true;
				continue;
			case "SHIFT":
				_hotkeyShift = true;
				continue;
			}
			int result2;
			if (Enum.TryParse<VirtualKey>(text, ignoreCase: true, out var result))
			{
				_hotkey = result;
			}
			else if (int.TryParse(text, out result2))
			{
				_hotkey = (VirtualKey)result2;
			}
		}
	}

	private void HookThreadProc()
	{
		try
		{
			using Process process = Process.GetCurrentProcess();
			using ProcessModule processModule = process.MainModule;
			nint moduleHandle = GetModuleHandle(processModule.ModuleName);
			_keyboardHookId = SetWindowsHookEx(13, _keyboardHookCallback, moduleHandle, 0u);
			if (_keyboardHookId == IntPtr.Zero)
			{
				return;
			}
			using (MemoryOptimizationService.RegisterActiveLowLevelHook())
			{
				MSG lpMsg;
				while (GetMessage(out lpMsg, IntPtr.Zero, 0u, 0u) > 0)
				{
					TranslateMessage(ref lpMsg);
					DispatchMessage(ref lpMsg);
				}
				UnhookWindowsHookEx(_keyboardHookId);
				_keyboardHookId = IntPtr.Zero;
			}
		}
		catch (Exception)
		{
		}
	}

	private nint KeyboardHookCallback(int nCode, nint wParam, nint lParam)
	{
		if (nCode >= 0 && _isRunning)
		{
			int num = Marshal.ReadInt32(lParam);
			if ((Marshal.ReadInt32(lParam, 8) & 0x10) == 0)
			{
				int num2 = ((IntPtr)wParam).ToInt32();
				if ((num2 == 256 || num2 == 260) && num == (int)_hotkey && CheckModifiers())
				{
					Task.Run((Func<Task?>)CaptureScreenshotAsync);
				}
			}
		}
		return CallNextHookEx(IntPtr.Zero, nCode, wParam, lParam);
	}

	private bool CheckModifiers()
	{
		bool num = (GetAsyncKeyState(17) & 0x8000) != 0;
		bool flag = (GetAsyncKeyState(18) & 0x8000) != 0;
		bool flag2 = (GetAsyncKeyState(16) & 0x8000) != 0;
		if (num == _hotkeyCtrl && flag == _hotkeyAlt)
		{
			return flag2 == _hotkeyShift;
		}
		return false;
	}

	private async Task CaptureScreenshotAsync()
	{
		if (_isCapturing)
		{
			return;
		}
		_isCapturing = true;
		try
		{
			try
			{
				if (Process.GetProcessById(_gamePid).HasExited)
				{
					await StopAsync();
					return;
				}
			}
			catch
			{
				await StopAsync();
				return;
			}
			if (!IsWindow(_gameWindowHandle))
			{
				_gameWindowHandle = FindMainWindowByPid(_gamePid);
				if (_gameWindowHandle == IntPtr.Zero)
				{
					return;
				}
			}
			string text = await GetSavePathAsync();
			Directory.CreateDirectory(text);
			string fileName = $"Screenshot_{DateTime.Now:yyyyMMdd_HHmmss_fff}.png";
			string filePath = Path.Combine(text, fileName);
			if (await CaptureWindowAsync(_gameWindowHandle, filePath))
			{
				WeakReferenceMessenger.Default.Send(new ScreenshotTakenMessage(filePath, success: true));
				_notificationService.Show("Screenshot_Saved".GetLocalized(), fileName, NotificationType.Success, 0);
			}
			else
			{
				WeakReferenceMessenger.Default.Send(new ScreenshotTakenMessage("", success: false, "Screenshot_CaptureFailed".GetLocalized()));
			}
		}
		catch (Exception ex)
		{
			WeakReferenceMessenger.Default.Send(new ScreenshotTakenMessage("", success: false, ex.Message));
		}
		finally
		{
			_isCapturing = false;
		}
	}

	private async Task<bool> CaptureWindowAsync(nint hwnd, string filePath)
	{
		IDirect3DDevice device = null;
		Direct3D11CaptureFramePool framePool = null;
		GraphicsCaptureSession session = null;
		Direct3D11CaptureFrame frame = null;
		try
		{
			GraphicsCaptureItem graphicsCaptureItem = GraphicsCaptureItem.TryCreateFromWindowId(new Windows.UI.WindowId(Win32Interop.GetWindowIdFromWindow(hwnd).Value));
			if (graphicsCaptureItem == null)
			{
				return false;
			}
			device = CreateDirect3DDevice();
			if (device == null)
			{
				return false;
			}
			framePool = Direct3D11CaptureFramePool.CreateFreeThreaded(device, DirectXPixelFormat.B8G8R8A8UIntNormalized, 1, graphicsCaptureItem.Size);
			session = framePool.CreateCaptureSession(graphicsCaptureItem);
			try
			{
				session.IsBorderRequired = false;
			}
			catch
			{
			}
			TaskCompletionSource<Direct3D11CaptureFrame> tcs = new TaskCompletionSource<Direct3D11CaptureFrame>();
			framePool.FrameArrived += delegate(Direct3D11CaptureFramePool pool, object _)
			{
				Direct3D11CaptureFrame result = pool.TryGetNextFrame();
				tcs.TrySetResult(result);
			};
			session.StartCapture();
			Task obj2 = await Task.WhenAny(tcs.Task, Task.Delay(2000));
			session.Dispose();
			session = null;
			if (obj2 != tcs.Task)
			{
				return false;
			}
			frame = tcs.Task.Result;
			SizeInt32 contentSize = frame.ContentSize;
			return await SaveFrameToFileAsync(frame, filePath, contentSize);
		}
		catch (Exception)
		{
			return false;
		}
		finally
		{
			try
			{
				frame?.Dispose();
			}
			catch
			{
			}
			try
			{
				framePool?.Dispose();
			}
			catch
			{
			}
			try
			{
				session?.Dispose();
			}
			catch
			{
			}
			if (device != null)
			{
				try
				{
					device.Dispose();
				}
				catch
				{
					Marshal.FinalReleaseComObject(device);
				}
			}
		}
	}

	private async Task<bool> SaveFrameToFileAsync(Direct3D11CaptureFrame frame, string filePath, SizeInt32 size)
	{
		_ = 4;
		try
		{
			SoftwareBitmap softwareBitmap = await SoftwareBitmap.CreateCopyFromSurfaceAsync(frame.Surface, BitmapAlphaMode.Premultiplied);
			using InMemoryRandomAccessStream stream = new InMemoryRandomAccessStream();
			BitmapEncoder bitmapEncoder = await BitmapEncoder.CreateAsync(BitmapEncoder.PngEncoderId, stream);
			bitmapEncoder.SetSoftwareBitmap(softwareBitmap);
			if (size.Width > 0 && size.Height > 0)
			{
				bitmapEncoder.BitmapTransform.Bounds = new BitmapBounds
				{
					X = 0u,
					Y = 0u,
					Width = (uint)size.Width,
					Height = (uint)size.Height
				};
			}
			await bitmapEncoder.FlushAsync();
			stream.Seek(0uL);
			byte[] buffer = new byte[stream.Size];
			DataReader reader = new DataReader(stream);
			await reader.LoadAsync((uint)stream.Size);
			reader.ReadBytes(buffer);
			await File.WriteAllBytesAsync(filePath, buffer);
			return true;
		}
		catch (Exception)
		{
			return false;
		}
	}

	private async Task<string> GetSavePathAsync()
	{
		try
		{
			string text = (await _settingsService.ReadSettingAsync("ScreenshotSavePath"))?.ToString()?.Trim('"')?.Trim();
			if (!string.IsNullOrEmpty(text))
			{
				return text;
			}
		}
		catch
		{
		}
		return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Personal), "FufuScreenshots");
	}

	private static nint FindMainWindowByPid(int pid)
	{
		nint foundHwnd = IntPtr.Zero;
		EnumWindows(delegate(nint hwnd, nint _)
		{
			GetWindowThreadProcessId(hwnd, out var lpdwProcessId);
			if (lpdwProcessId == pid && IsWindowVisible(hwnd) && (GetWindowLong(hwnd, -16) & 0x40000000) == 0 && GetWindowTextLength(hwnd) > 0)
			{
				foundHwnd = hwnd;
				return false;
			}
			return true;
		}, IntPtr.Zero);
		return foundHwnd;
	}

	[DllImport("d3d11.dll")]
	private static extern int D3D11CreateDevice(nint pAdapter, int DriverType, nint Software, uint Flags, int[] pFeatureLevels, uint FeatureLevels, uint SDKVersion, out nint ppDevice, out int pFeatureLevel, out nint ppImmediateContext);

	private static IDirect3DDevice CreateDirect3DDevice()
	{
		try
		{
			if ((D3D11CreateDevice(IntPtr.Zero, 1, IntPtr.Zero, 32u, null, 0u, 7u, out var ppDevice, out var pFeatureLevel, out var ppImmediateContext) != 0 || ppDevice == IntPtr.Zero) && (D3D11CreateDevice(IntPtr.Zero, 5, IntPtr.Zero, 32u, null, 0u, 7u, out ppDevice, out pFeatureLevel, out ppImmediateContext) != 0 || ppDevice == IntPtr.Zero))
			{
				return null;
			}
			if (ppImmediateContext != IntPtr.Zero)
			{
				Marshal.Release(ppImmediateContext);
			}
			Guid iid = new Guid("54ec77fa-1377-44e6-8c32-88fd5f44c84c");
			nint ppv;
			int num = Marshal.QueryInterface(ppDevice, in iid, out ppv);
			Marshal.Release(ppDevice);
			if (num != 0 || ppv == IntPtr.Zero)
			{
				return null;
			}
			nint graphicsDevice = IntPtr.Zero;
			nint createDirect3DDeviceFuncPtr = GetCreateDirect3DDeviceFuncPtr();
			if (createDirect3DDeviceFuncPtr != IntPtr.Zero)
			{
				num = Marshal.GetDelegateForFunctionPointer<CreateDirect3D11DeviceFromDXGIDeviceDelegate>(createDirect3DDeviceFuncPtr)(ppv, out graphicsDevice);
			}
			Marshal.Release(ppv);
			if (num != 0 || graphicsDevice == IntPtr.Zero)
			{
				return null;
			}
			IDirect3DDevice result = MarshalIDirect3DDevice(graphicsDevice);
			Marshal.Release(graphicsDevice);
			return result;
		}
		catch (Exception)
		{
			return null;
		}
	}

	private static IDirect3DDevice MarshalIDirect3DDevice(nint inspectable)
	{
		try
		{
			Guid iid = new Guid("A37624AB-8D5F-4650-9D3E-9EAE3D9BC670");
			Marshal.QueryInterface(inspectable, in iid, out var ppv);
			if (ppv != IntPtr.Zero)
			{
				IDirect3DDevice result = MarshalInterface<IDirect3DDevice>.FromAbi(ppv);
				Marshal.Release(ppv);
				return result;
			}
		}
		catch (Exception)
		{
		}
		return null;
	}

	private static nint GetCreateDirect3DDeviceFuncPtr()
	{
		string[] array = new string[2] { "d3d11.dll", "api-ms-win-gaming-deviceinformation-l1-1-0.dll" };
		for (int i = 0; i < array.Length; i++)
		{
			nint num = LoadLibraryEx(array[i], IntPtr.Zero, 0u);
			if (num != IntPtr.Zero)
			{
				nint procAddress = GetProcAddress(num, "CreateDirect3D11DeviceFromDXGIDevice");
				if (procAddress != IntPtr.Zero)
				{
					return procAddress;
				}
			}
		}
		return IntPtr.Zero;
	}

	[DllImport("kernel32.dll", CharSet = CharSet.Ansi, SetLastError = true)]
	private static extern nint LoadLibraryEx(string lpFileName, nint hFile, uint dwFlags);

	[DllImport("kernel32.dll", CharSet = CharSet.Ansi, SetLastError = true)]
	private static extern nint GetProcAddress(nint hModule, string lpProcName);

	public void Dispose()
	{
		StopAsync();
	}

	[DllImport("user32.dll")]
	private static extern int GetMessage(out MSG lpMsg, nint hWnd, uint wMsgFilterMin, uint wMsgFilterMax);

	[DllImport("user32.dll")]
	private static extern bool TranslateMessage(ref MSG lpMsg);

	[DllImport("user32.dll")]
	private static extern nint DispatchMessage(ref MSG lpMsg);

	[DllImport("user32.dll")]
	private static extern bool PostThreadMessage(uint idThread, uint Msg, nint wParam, nint lParam);

	[DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	private static extern nint SetWindowsHookEx(int idHook, LowLevelKeyboardProc lpfn, nint hMod, uint dwThreadId);

	[DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	private static extern bool UnhookWindowsHookEx(nint hhk);

	[DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	private static extern nint CallNextHookEx(nint hhk, int nCode, nint wParam, nint lParam);

	[DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	private static extern nint GetModuleHandle(string lpModuleName);

	[DllImport("user32.dll")]
	private static extern short GetAsyncKeyState(int vKey);

	[DllImport("user32.dll")]
	private static extern bool EnumWindows(EnumWindowsProc lpEnumFunc, nint lParam);

	[DllImport("user32.dll")]
	private static extern uint GetWindowThreadProcessId(nint hWnd, out uint lpdwProcessId);

	[DllImport("user32.dll")]
	private static extern bool IsWindowVisible(nint hWnd);

	[DllImport("user32.dll")]
	private static extern bool IsWindow(nint hWnd);

	[DllImport("user32.dll")]
	private static extern int GetWindowLong(nint hWnd, int nIndex);

	[DllImport("user32.dll", CharSet = CharSet.Auto)]
	private static extern int GetWindowTextLength(nint hWnd);
}
