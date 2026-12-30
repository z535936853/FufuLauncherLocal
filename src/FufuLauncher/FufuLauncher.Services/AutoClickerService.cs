using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using FufuLauncher.Contracts.Services;
using Windows.System;

namespace FufuLauncher.Services;

public class AutoClickerService : IAutoClickerService, IDisposable
{
	private struct MSLLHOOKSTRUCT
	{
		public POINT pt;

		public uint mouseData;

		public uint flags;

		public uint time;

		public nint dwExtraInfo;
	}

	private struct INPUT
	{
		public uint type;

		public InputUnion u;
	}

	[StructLayout(LayoutKind.Explicit)]
	private struct InputUnion
	{
		[FieldOffset(0)]
		public MOUSEINPUT mi;

		[FieldOffset(0)]
		public KEYBDINPUT ki;

		[FieldOffset(0)]
		public HARDWAREINPUT hi;
	}

	private struct KEYBDINPUT
	{
		public ushort wVk;

		public ushort wScan;

		public uint dwFlags;

		public uint time;

		public nint dwExtraInfo;
	}

	private struct MOUSEINPUT
	{
		public int dx;

		public int dy;

		public uint mouseData;

		public uint dwFlags;

		public uint time;

		public nint dwExtraInfo;
	}

	private struct HARDWAREINPUT
	{
		public uint uMsg;

		public ushort wParamL;

		public ushort wParamH;
	}

	private delegate nint LowLevelKeyboardProc(int nCode, nint wParam, nint lParam);

	private delegate nint LowLevelMouseProc(int nCode, nint wParam, nint lParam);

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

	private const int WH_KEYBOARD_LL = 13;

	private const int WH_MOUSE_LL = 14;

	private const int WM_KEYDOWN = 256;

	private const int WM_KEYUP = 257;

	private const int WM_SYSKEYDOWN = 260;

	private const int WM_SYSKEYUP = 261;

	private const int WM_LBUTTONDOWN = 513;

	private const int WM_LBUTTONUP = 514;

	private const int WM_RBUTTONDOWN = 516;

	private const int WM_RBUTTONUP = 517;

	private nint _keyboardHookId = IntPtr.Zero;

	private nint _mouseHookId = IntPtr.Zero;

	private readonly LowLevelKeyboardProc _keyboardHookCallback;

	private readonly LowLevelMouseProc _mouseHookCallback;

	private CancellationTokenSource _clickCts;

	private bool _isTriggerKeyPressed;

	private bool _isMouseTriggerPressed;

	private bool _isEnabled;

	private VirtualKey _triggerKey = VirtualKey.F8;

	private VirtualKey _clickKey = VirtualKey.F;

	private VirtualKey _stopKey;

	private AutoClickerMode _mode;

	private readonly object _stateLock = new object();

	private Thread _hookThread;

	private volatile uint _nativeHookThreadId;

	private const int INPUT_MOUSE = 0;

	private const int INPUT_KEYBOARD = 1;

	private const uint KEYEVENTF_SCANCODE = 8u;

	private const uint KEYEVENTF_KEYUP = 2u;

	private const uint MOUSEEVENTF_LEFTDOWN = 2u;

	private const uint MOUSEEVENTF_LEFTUP = 4u;

	private const uint MOUSEEVENTF_RIGHTDOWN = 8u;

	private const uint MOUSEEVENTF_RIGHTUP = 16u;

	private const uint MAPVK_VK_TO_VSC = 0u;

	public bool IsEnabled
	{
		get
		{
			return _isEnabled;
		}
		set
		{
			if (_isEnabled != value)
			{
				_isEnabled = value;
				if (value)
				{
					Start();
				}
				else
				{
					Stop();
				}
				this.IsEnabledChanged?.Invoke(this, value);
				SaveSettingsAsync();
			}
		}
	}

	public VirtualKey TriggerKey
	{
		get
		{
			return _triggerKey;
		}
		set
		{
			_triggerKey = value;
			_isTriggerKeyPressed = false;
			SaveSettingsAsync();
		}
	}

	public VirtualKey ClickKey
	{
		get
		{
			return _clickKey;
		}
		set
		{
			_clickKey = value;
			SaveSettingsAsync();
		}
	}

	public VirtualKey StopKey
	{
		get
		{
			return _stopKey;
		}
		set
		{
			_stopKey = value;
			SaveSettingsAsync();
		}
	}

	public AutoClickerMode Mode
	{
		get
		{
			return _mode;
		}
		set
		{
			if (_mode != value)
			{
				StopClicking();
				_isTriggerKeyPressed = false;
				_isMouseTriggerPressed = false;
				_mode = value;
				SaveSettingsAsync();
			}
		}
	}

	public bool IsAutoClicking { get; private set; }

	public event EventHandler<bool> IsAutoClickingChanged;

	public event EventHandler<bool> IsEnabledChanged;

	public AutoClickerService(ILocalSettingsService settingsService)
	{
		_settingsService = settingsService;
		_keyboardHookCallback = KeyboardHookCallback;
		_mouseHookCallback = MouseHookCallback;
	}

	public void Initialize()
	{
		LoadSettings();
	}

	private void LoadSettings()
	{
		try
		{
			object result = _settingsService.ReadSettingAsync("AutoClickerEnabled").Result;
			object? result2 = _settingsService.ReadSettingAsync("AutoClickerTriggerKey").Result;
			object result3 = _settingsService.ReadSettingAsync("AutoClickerClickKey").Result;
			object result4 = _settingsService.ReadSettingAsync("AutoClickerStopKey").Result;
			object result5 = _settingsService.ReadSettingAsync("AutoClickerMode").Result;
			if (result != null)
			{
				_isEnabled = Convert.ToBoolean(result);
			}
			string value = result2?.ToString()?.Trim('"');
			string value2 = result3?.ToString()?.Trim('"');
			string value3 = result4?.ToString()?.Trim('"');
			string value4 = result5?.ToString()?.Trim('"');
			if (!string.IsNullOrEmpty(value) && Enum.TryParse<VirtualKey>(value, out var result6))
			{
				_triggerKey = result6;
			}
			if (!string.IsNullOrEmpty(value2) && Enum.TryParse<VirtualKey>(value2, out var result7))
			{
				_clickKey = result7;
			}
			if (!string.IsNullOrEmpty(value3) && Enum.TryParse<VirtualKey>(value3, out var result8))
			{
				_stopKey = result8;
			}
			if (!string.IsNullOrEmpty(value4) && Enum.TryParse<AutoClickerMode>(value4, out var result9))
			{
				_mode = result9;
			}
			_isTriggerKeyPressed = false;
			_isMouseTriggerPressed = false;
			IsAutoClicking = false;
			if (_isEnabled)
			{
				Start();
			}
		}
		catch
		{
		}
	}

	private async Task SaveSettingsAsync()
	{
		_ = 4;
		try
		{
			await _settingsService.SaveSettingAsync("AutoClickerEnabled", _isEnabled);
			await _settingsService.SaveSettingAsync("AutoClickerTriggerKey", _triggerKey.ToString());
			await _settingsService.SaveSettingAsync("AutoClickerClickKey", _clickKey.ToString());
			await _settingsService.SaveSettingAsync("AutoClickerStopKey", _stopKey.ToString());
			await _settingsService.SaveSettingAsync("AutoClickerMode", _mode.ToString());
		}
		catch
		{
		}
	}

	public void Start()
	{
		if (_hookThread != null && _hookThread.IsAlive)
		{
			return;
		}
		try
		{
			_hookThread = new Thread(HookThreadProc)
			{
				IsBackground = true,
				Name = "AutoClickerHookThread"
			};
			_hookThread.Start();
		}
		catch (Exception)
		{
		}
	}

	private void HookThreadProc()
	{
		try
		{
			_nativeHookThreadId = GetCurrentThreadId();
			using Process process = Process.GetCurrentProcess();
			using ProcessModule processModule = process.MainModule;
			nint hMod = ((processModule != null) ? GetModuleHandle(processModule.ModuleName) : IntPtr.Zero);
			_keyboardHookId = SetWindowsHookEx(13, _keyboardHookCallback, hMod, 0u);
			_mouseHookId = SetWindowsHookEx(14, _mouseHookCallback, hMod, 0u);
			if (_keyboardHookId == IntPtr.Zero && _mouseHookId == IntPtr.Zero)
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
			}
		}
		catch (Exception)
		{
		}
		finally
		{
			if (_keyboardHookId != IntPtr.Zero)
			{
				UnhookWindowsHookEx(_keyboardHookId);
				_keyboardHookId = IntPtr.Zero;
			}
			if (_mouseHookId != IntPtr.Zero)
			{
				UnhookWindowsHookEx(_mouseHookId);
				_mouseHookId = IntPtr.Zero;
			}
			_nativeHookThreadId = 0u;
		}
	}

	public void Stop()
	{
		try
		{
			Thread hookThread = _hookThread;
			if (hookThread != null && hookThread.IsAlive)
			{
				uint nativeHookThreadId = _nativeHookThreadId;
				if (nativeHookThreadId != 0)
				{
					PostThreadMessage(nativeHookThreadId, 18u, IntPtr.Zero, IntPtr.Zero);
				}
				if (!hookThread.Join(1000))
				{
					if (_keyboardHookId != IntPtr.Zero)
					{
						UnhookWindowsHookEx(_keyboardHookId);
						_keyboardHookId = IntPtr.Zero;
					}
					if (_mouseHookId != IntPtr.Zero)
					{
						UnhookWindowsHookEx(_mouseHookId);
						_mouseHookId = IntPtr.Zero;
					}
				}
				_hookThread = null;
			}
			StopClicking();
			_isTriggerKeyPressed = false;
			_isMouseTriggerPressed = false;
		}
		catch
		{
		}
	}

	private nint KeyboardHookCallback(int nCode, nint wParam, nint lParam)
	{
		if (nCode >= 0 && _isEnabled)
		{
			int num = Marshal.ReadInt32(lParam);
			if ((Marshal.ReadInt32(lParam, 8) & 0x10) == 0)
			{
				VirtualKey virtualKey = (VirtualKey)num;
				int num2 = ((IntPtr)wParam).ToInt32();
				bool flag = num2 == 256 || num2 == 260;
				bool flag2 = num2 == 257 || num2 == 261;
				if (flag && _stopKey != VirtualKey.None && virtualKey == _stopKey)
				{
					IsEnabled = false;
					return CallNextHookEx(IntPtr.Zero, nCode, wParam, lParam);
				}
				if (_mode == AutoClickerMode.Keyboard && virtualKey == _triggerKey)
				{
					if (flag && !_isTriggerKeyPressed)
					{
						_isTriggerKeyPressed = true;
						Task.Run(delegate
						{
							StartClicking();
						});
					}
					else if (flag2)
					{
						_isTriggerKeyPressed = false;
						Task.Run(delegate
						{
							StopClicking();
						});
					}
				}
			}
		}
		return CallNextHookEx(IntPtr.Zero, nCode, wParam, lParam);
	}

	private nint MouseHookCallback(int nCode, nint wParam, nint lParam)
	{
		if (nCode >= 0 && _isEnabled && _mode != AutoClickerMode.Keyboard && (Marshal.PtrToStructure<MSLLHOOKSTRUCT>(lParam).flags & 1) == 0)
		{
			int num = ((IntPtr)wParam).ToInt32();
			bool num2 = (_mode == AutoClickerMode.MouseLeft && num == 513) || (_mode == AutoClickerMode.MouseRight && num == 516);
			bool flag = (_mode == AutoClickerMode.MouseLeft && num == 514) || (_mode == AutoClickerMode.MouseRight && num == 517);
			if (num2 && !_isMouseTriggerPressed)
			{
				_isMouseTriggerPressed = true;
				Task.Run(delegate
				{
					StartClicking();
				});
			}
			else if (flag)
			{
				_isMouseTriggerPressed = false;
				Task.Run(delegate
				{
					StopClicking();
				});
			}
		}
		return CallNextHookEx(IntPtr.Zero, nCode, wParam, lParam);
	}

	private void StartClicking()
	{
		lock (_stateLock)
		{
			if (IsAutoClicking)
			{
				return;
			}
			IsAutoClicking = true;
			_clickCts = new CancellationTokenSource();
			Task.Run(() => ClickLoop(_clickCts.Token), _clickCts.Token);
		}
		this.IsAutoClickingChanged?.Invoke(this, e: true);
	}

	private void StopClicking()
	{
		lock (_stateLock)
		{
			if (!IsAutoClicking)
			{
				return;
			}
			_clickCts?.Cancel();
			_clickCts?.Dispose();
			_clickCts = null;
			IsAutoClicking = false;
		}
		this.IsAutoClickingChanged?.Invoke(this, e: false);
	}

	private async Task ClickLoop(CancellationToken token)
	{
		ushort scanCode = (ushort)MapVirtualKey((uint)_clickKey, 0u);
		try
		{
			while (!token.IsCancellationRequested)
			{
				if (_mode == AutoClickerMode.Keyboard)
				{
					SendKeyboardInput(scanCode);
				}
				else
				{
					SendMouseInput(_mode == AutoClickerMode.MouseLeft);
				}
				await Task.Delay(50, token);
			}
		}
		catch (TaskCanceledException)
		{
		}
		catch (Exception)
		{
		}
	}

	private void SendKeyboardInput(ushort scanCode)
	{
		INPUT[] array = new INPUT[2];
		array[0].type = 1u;
		array[0].u.ki.wVk = 0;
		array[0].u.ki.wScan = scanCode;
		array[0].u.ki.dwFlags = 8u;
		array[0].u.ki.time = 0u;
		array[0].u.ki.dwExtraInfo = IntPtr.Zero;
		array[1].type = 1u;
		array[1].u.ki.wVk = 0;
		array[1].u.ki.wScan = scanCode;
		array[1].u.ki.dwFlags = 10u;
		array[1].u.ki.time = 0u;
		array[1].u.ki.dwExtraInfo = IntPtr.Zero;
		SendInput(2u, array, Marshal.SizeOf(typeof(INPUT)));
	}

	private void SendMouseInput(bool leftButton)
	{
		INPUT[] array = new INPUT[2];
		uint dwFlags = (leftButton ? 2u : 8u);
		uint dwFlags2 = (leftButton ? 4u : 16u);
		array[0].type = 0u;
		array[0].u.mi.dwFlags = dwFlags;
		array[0].u.mi.dwExtraInfo = IntPtr.Zero;
		array[1].type = 0u;
		array[1].u.mi.dwFlags = dwFlags2;
		array[1].u.mi.dwExtraInfo = IntPtr.Zero;
		SendInput(2u, array, Marshal.SizeOf(typeof(INPUT)));
	}

	public void Dispose()
	{
		Stop();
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
	private static extern nint SetWindowsHookEx(int idHook, LowLevelMouseProc lpfn, nint hMod, uint dwThreadId);

	[DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	private static extern bool UnhookWindowsHookEx(nint hhk);

	[DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	private static extern nint CallNextHookEx(nint hhk, int nCode, nint wParam, nint lParam);

	[DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	private static extern nint GetModuleHandle(string lpModuleName);

	[DllImport("kernel32.dll")]
	private static extern uint GetCurrentThreadId();

	[DllImport("user32.dll")]
	private static extern uint SendInput(uint nInputs, INPUT[] pInputs, int cbSize);

	[DllImport("user32.dll")]
	private static extern uint MapVirtualKey(uint uCode, uint uMapType);
}
