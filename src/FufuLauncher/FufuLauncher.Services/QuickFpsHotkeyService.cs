using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Messaging;
using FufuLauncher.Contracts.Services;
using FufuLauncher.Helpers;
using FufuLauncher.Messages;
using FufuLauncher.Models;
using FufuLauncher.ViewModels;

namespace FufuLauncher.Services;

public sealed class QuickFpsHotkeyService : IDisposable
{
	private readonly record struct KeyTrigger(int VkCode, string Source);

	private sealed class InputListenerSession
	{
		public readonly ManualResetEventSlim Ready = new ManualResetEventSlim(initialState: false);

		public Thread? Thread;

		public int StopRequested;

		public nint WindowHandle;
	}

	private delegate nint WndProcDelegate(nint hwnd, uint msg, nint wParam, nint lParam);

	private struct Point
	{
		public int X;

		public int Y;
	}

	private struct Msg
	{
		public nint hwnd;

		public uint message;

		public nint wParam;

		public nint lParam;

		public uint time;

		public Point pt;
	}

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	private struct WndClassEx
	{
		public uint cbSize;

		public uint style;

		public WndProcDelegate lpfnWndProc;

		public int cbClsExtra;

		public int cbWndExtra;

		public nint hInstance;

		public nint hIcon;

		public nint hCursor;

		public nint hbrBackground;

		public string? lpszMenuName;

		public string lpszClassName;

		public nint hIconSm;
	}

	private struct RawInputDevice
	{
		public ushort UsagePage;

		public ushort Usage;

		public uint Flags;

		public nint TargetWindow;
	}

	private struct RawInputHeader
	{
		public uint Type;

		public uint Size;

		public nint Device;

		public nint WParam;
	}

	private struct RawKeyboard
	{
		public ushort MakeCode;

		public ushort Flags;

		public ushort Reserved;

		public ushort VKey;

		public uint Message;

		public uint ExtraInformation;
	}

	private struct RawKeyboardInput
	{
		public RawInputHeader Header;

		public RawKeyboard Keyboard;
	}

	public const string SettingsKey = "QuickFpsSettings";

	private const string TargetFpsSection = "TargetFps";

	private const string TargetFpsValueKey = "Value";

	private const string MainPluginConfigName = "config.ini";

	private static readonly TimeSpan GameWatchInterval = TimeSpan.FromSeconds(3.0);

	private const uint KeyPollIntervalMs = 20u;

	private static readonly nint HwndMessage = new IntPtr(-3);

	private static readonly nint PollTimerId = new IntPtr(1);

	private const uint WmClose = 16u;

	private const uint WmDestroy = 2u;

	private const uint WmInput = 255u;

	private const uint WmTimer = 275u;

	private const uint WmKeyDown = 256u;

	private const uint WmKeyUp = 257u;

	private const uint WmSysKeyDown = 260u;

	private const uint WmSysKeyUp = 261u;

	private const uint RidInput = 268435459u;

	private const uint RimTypeKeyboard = 1u;

	private const uint RidevInputSink = 256u;

	private const uint RidevRemove = 1u;

	private const ushort RiKeyBreak = 1;

	private const ushort HidUsagePageGeneric = 1;

	private const ushort HidUsageGenericKeyboard = 6;

	private const uint MapVkVscToVkEx = 3u;

	private readonly ILocalSettingsService _settingsService;

	private readonly LightweightPluginService _lightweightPlugin;

	private readonly object _stateLock = new object();

	private readonly object _listenerLifecycleLock = new object();

	private readonly object _watcherLock = new object();

	private readonly QuickFpsKeyPressTracker _keyTracker = new QuickFpsKeyPressTracker(1500L);

	private readonly WndProcDelegate _wndProc;

	private readonly SemaphoreSlim _updateGate = new SemaphoreSlim(1, 1);

	private readonly Channel<KeyTrigger> _keyChannel;

	private readonly CancellationTokenSource _disposeCts = new CancellationTokenSource();

	private QuickFpsSettings _settings = new QuickFpsSettings();

	private QuickFpsSettings _activeSettings = new QuickFpsSettings();

	private InputListenerSession? _listenerSession;

	private CancellationTokenSource? _gameWatchCts;

	private volatile bool _gameRunning;

	private volatile bool _disposed;

	public QuickFpsSettings Settings
	{
		get
		{
			lock (_stateLock)
			{
				return _settings.Clone();
			}
		}
	}

	public bool IsMainPluginInstalled
	{
		get
		{
			if (!File.Exists(LightweightPluginService.MainPluginDllPath))
			{
				return LightweightPluginService.FindMainPluginDisabledPath() != null;
			}
			return true;
		}
	}

	public bool IsMainPluginConfigAvailable => File.Exists(GetMainPluginConfigPath());

	private bool IsListenerAlive
	{
		get
		{
			lock (_listenerLifecycleLock)
			{
				InputListenerSession listenerSession = _listenerSession;
				int result;
				if (listenerSession != null)
				{
					Thread thread = listenerSession.Thread;
					if (thread != null)
					{
						result = (thread.IsAlive ? 1 : 0);
						goto IL_002e;
					}
				}
				result = 0;
				goto IL_002e;
				IL_002e:
				return (byte)result != 0;
			}
		}
	}

	public QuickFpsHotkeyService(ILocalSettingsService settingsService, LightweightPluginService lightweightPlugin)
	{
		_settingsService = settingsService;
		_lightweightPlugin = lightweightPlugin;
		_wndProc = ListenerWndProc;
		_keyChannel = Channel.CreateBounded<KeyTrigger>(new BoundedChannelOptions(32)
		{
			SingleReader = true,
			SingleWriter = false,
			FullMode = BoundedChannelFullMode.DropOldest
		});
		Task.Run(() => ProcessKeyEventsAsync(_disposeCts.Token));
	}

	public async Task InitializeAsync()
	{
		await _updateGate.WaitAsync().ConfigureAwait(continueOnCapturedContext: false);
		try
		{
			await LoadSettingsAsync().ConfigureAwait(continueOnCapturedContext: false);
			ApplyListeningState();
			_ = Settings;
		}
		catch (Exception)
		{
		}
		finally
		{
			_updateGate.Release();
		}
	}

	public async Task UpdateSettingsAsync(QuickFpsSettings settings)
	{
		bool applied = false;
		await _updateGate.WaitAsync().ConfigureAwait(continueOnCapturedContext: false);
		try
		{
			settings.Normalize();
			QuickFpsSettings quickFpsSettings = settings.Clone();
			lock (_stateLock)
			{
				_settings = quickFpsSettings;
			}
			Volatile.Write(ref _activeSettings, quickFpsSettings);
			await _settingsService.SaveSettingAsync("QuickFpsSettings", settings).ConfigureAwait(continueOnCapturedContext: false);
			ApplyListeningState();
			applied = true;
		}
		catch (Exception)
		{
		}
		finally
		{
			_updateGate.Release();
		}
		if (!applied)
		{
			return;
		}
		try
		{
			WeakReferenceMessenger.Default.Send(new QuickFpsSettingsChangedMessage(Settings));
		}
		catch (Exception)
		{
		}
	}

	public void NotifyGameStarted()
	{
		if (!_disposed && Settings.Enabled)
		{
			_gameRunning = true;
			_keyTracker.Clear();
			StartListener();
		}
	}

	private void ApplyListeningState()
	{
		QuickFpsSettings settings = Settings;
		if (!settings.Enabled)
		{
			StopGameWatcher();
			StopListener();
			_gameRunning = false;
			return;
		}
		StartGameWatcher();
		if (settings.ListenOnlyWhileGameRunning)
		{
			if (_gameRunning)
			{
				StartListener();
			}
			else
			{
				StopListener();
			}
		}
		else
		{
			_gameRunning = true;
			StartListener();
		}
	}

	private void StartGameWatcher()
	{
		lock (_watcherLock)
		{
			if (_gameWatchCts == null && !_disposed)
			{
				CancellationTokenSource cancellation = new CancellationTokenSource();
				_gameWatchCts = cancellation;
				Task.Run(() => WatchGameAsync(cancellation));
			}
		}
	}

	private void StopGameWatcher()
	{
		CancellationTokenSource gameWatchCts;
		lock (_watcherLock)
		{
			gameWatchCts = _gameWatchCts;
			_gameWatchCts = null;
		}
		if (gameWatchCts == null)
		{
			return;
		}
		try
		{
			gameWatchCts.Cancel();
			gameWatchCts.Dispose();
		}
		catch
		{
		}
	}

	private async Task WatchGameAsync(CancellationTokenSource cancellation)
	{
		CancellationToken token = cancellation.Token;
		bool? previousDetectedRunning = null;
		while (!token.IsCancellationRequested && !_disposed)
		{
			bool isRunning = false;
			try
			{
				isRunning = await GameProcessHelper.IsGameRunningAsync().ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (Exception)
			{
			}
			if (token.IsCancellationRequested || _disposed)
			{
				break;
			}
			QuickFpsSettings settings = Settings;
			if (!settings.Enabled)
			{
				break;
			}
			if (isRunning)
			{
				if (previousDetectedRunning != true)
				{
					_gameRunning = true;
					_keyTracker.Clear();
					StartListener();
				}
				else if (!IsListenerAlive)
				{
					RestartListener();
				}
			}
			else
			{
				if (previousDetectedRunning == true)
				{
					_keyTracker.Clear();
				}
				if (settings.ListenOnlyWhileGameRunning)
				{
					_gameRunning = false;
					StopListener();
				}
				else
				{
					_gameRunning = true;
					StartListener();
				}
			}
			previousDetectedRunning = isRunning;
			try
			{
				await Task.Delay(GameWatchInterval, token).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (OperationCanceledException)
			{
				break;
			}
		}
	}

	private async Task ProcessKeyEventsAsync(CancellationToken token)
	{
		_ = 1;
		try
		{
			await foreach (KeyTrigger item in _keyChannel.Reader.ReadAllAsync(token).ConfigureAwait(continueOnCapturedContext: false))
			{
				try
				{
					HandleKeyPress(item.VkCode, item.Source);
				}
				catch (Exception)
				{
				}
			}
		}
		catch (OperationCanceledException)
		{
		}
	}

	private async Task LoadSettingsAsync()
	{
		QuickFpsSettings loaded = null;
		try
		{
			object obj = await _settingsService.ReadSettingAsync("QuickFpsSettings").ConfigureAwait(continueOnCapturedContext: false);
			string text2;
			if (!(obj is JsonElement jsonElement))
			{
				if (!(obj is string text))
				{
					goto IL_00e7;
				}
				text2 = text;
			}
			else if (jsonElement.ValueKind == JsonValueKind.Object)
			{
				text2 = jsonElement.GetRawText();
			}
			else
			{
				JsonElement jsonElement2 = jsonElement;
				if (jsonElement2.ValueKind != JsonValueKind.String)
				{
					goto IL_00e7;
				}
				text2 = jsonElement2.GetString();
			}
			goto IL_00ea;
			IL_00ea:
			string text3 = text2;
			if (!string.IsNullOrWhiteSpace(text3))
			{
				loaded = JsonSerializer.Deserialize<QuickFpsSettings>(text3);
			}
			goto end_IL_001c;
			IL_00e7:
			text2 = null;
			goto IL_00ea;
			end_IL_001c:;
		}
		catch (Exception)
		{
		}
		if (loaded == null)
		{
			loaded = new QuickFpsSettings();
		}
		loaded.Normalize();
		QuickFpsSettings quickFpsSettings = loaded.Clone();
		lock (_stateLock)
		{
			_settings = quickFpsSettings;
		}
		Volatile.Write(ref _activeSettings, quickFpsSettings);
	}

	private void RestartListener()
	{
		lock (_listenerLifecycleLock)
		{
			if (!_disposed)
			{
				StopListenerLocked();
				StartListenerLocked();
			}
		}
	}

	private void StartListener()
	{
		lock (_listenerLifecycleLock)
		{
			StartListenerLocked();
		}
	}

	private void StartListenerLocked()
	{
		if (_disposed)
		{
			return;
		}
		InputListenerSession listenerSession = _listenerSession;
		if (listenerSession != null)
		{
			Thread thread = listenerSession.Thread;
			if (thread != null && thread.IsAlive)
			{
				return;
			}
		}
		InputListenerSession session = new InputListenerSession();
		Thread thread2 = new Thread((ThreadStart)delegate
		{
			ListenerThreadProc(session);
		})
		{
			IsBackground = true,
			Name = "QuickFpsInputThread"
		};
		session.Thread = thread2;
		_listenerSession = session;
		thread2.Start();
	}

	private void StopListener()
	{
		lock (_listenerLifecycleLock)
		{
			StopListenerLocked();
		}
	}

	private void StopListenerLocked()
	{
		InputListenerSession listenerSession = _listenerSession;
		_listenerSession = null;
		_keyTracker.Clear();
		if (listenerSession == null)
		{
			return;
		}
		Interlocked.Exchange(ref listenerSession.StopRequested, 1);
		Thread thread = listenerSession.Thread;
		if (thread != null && thread.IsAlive)
		{
			listenerSession.Ready.Wait(500);
			nint num = Volatile.Read(in listenerSession.WindowHandle);
			if (num != IntPtr.Zero)
			{
				PostMessage(num, 16u, IntPtr.Zero, IntPtr.Zero);
			}
			if (Thread.CurrentThread != thread)
			{
				thread.Join(500);
			}
		}
	}

	private void ListenerThreadProc(InputListenerSession session)
	{
		nint moduleHandle = GetModuleHandle(null);
		string text = $"FufuQuickFpsInput_{Guid.NewGuid():N}";
		ushort num = 0;
		try
		{
			WndClassEx lpwcx = new WndClassEx
			{
				cbSize = (uint)Marshal.SizeOf<WndClassEx>(),
				lpfnWndProc = _wndProc,
				hInstance = moduleHandle,
				lpszClassName = text
			};
			num = RegisterClassEx(ref lpwcx);
			if (num == 0)
			{
				Marshal.GetLastWin32Error();
				session.Ready.Set();
				RunFallbackPollingLoop(session);
				return;
			}
			nint num2 = CreateWindowEx(0u, text, string.Empty, 0u, 0, 0, 0, 0, HwndMessage, IntPtr.Zero, moduleHandle, IntPtr.Zero);
			if (num2 == IntPtr.Zero)
			{
				Marshal.GetLastWin32Error();
				session.Ready.Set();
				RunFallbackPollingLoop(session);
				return;
			}
			Volatile.Write(ref session.WindowHandle, num2);
			RawInputDevice rawInputDevice = new RawInputDevice
			{
				UsagePage = 1,
				Usage = 6,
				Flags = 256u,
				TargetWindow = num2
			};
			if (!RegisterRawInputDevices(new RawInputDevice[1] { rawInputDevice }, 1u, (uint)Marshal.SizeOf<RawInputDevice>()))
			{
				Marshal.GetLastWin32Error();
			}
			SeedCurrentlyPressedConfiguredKeys();
			SetTimer(num2, PollTimerId, 20u, IntPtr.Zero);
			session.Ready.Set();
			if (Volatile.Read(in session.StopRequested) != 0)
			{
				DestroyWindow(num2);
				return;
			}
			Msg lpMsg;
			while (GetMessage(out lpMsg, IntPtr.Zero, 0u, 0u) > 0)
			{
				TranslateMessage(ref lpMsg);
				DispatchMessage(ref lpMsg);
			}
		}
		catch (Exception)
		{
			session.Ready.Set();
		}
		finally
		{
			Volatile.Write(ref session.WindowHandle, IntPtr.Zero);
			if (num != 0)
			{
				UnregisterClass(text, moduleHandle);
			}
			session.Ready.Set();
		}
	}

	private void RunFallbackPollingLoop(InputListenerSession session)
	{
		SeedCurrentlyPressedConfiguredKeys();
		while (Volatile.Read(in session.StopRequested) == 0 && !_disposed)
		{
			PollConfiguredKeys();
			Thread.Sleep(20);
		}
	}

	private nint ListenerWndProc(nint hwnd, uint msg, nint wParam, nint lParam)
	{
		switch (msg)
		{
		case 255u:
			ProcessRawInputMessage(lParam);
			return IntPtr.Zero;
		case 275u:
			if (wParam == PollTimerId)
			{
				PollConfiguredKeys();
			}
			return IntPtr.Zero;
		case 16u:
			DestroyWindow(hwnd);
			return IntPtr.Zero;
		case 2u:
			try
			{
				KillTimer(hwnd, PollTimerId);
				RawInputDevice rawInputDevice = new RawInputDevice
				{
					UsagePage = 1,
					Usage = 6,
					Flags = 1u,
					TargetWindow = IntPtr.Zero
				};
				RegisterRawInputDevices(new RawInputDevice[1] { rawInputDevice }, 1u, (uint)Marshal.SizeOf<RawInputDevice>());
			}
			catch
			{
			}
			PostQuitMessage(0);
			return IntPtr.Zero;
		default:
			return DefWindowProc(hwnd, msg, wParam, lParam);
		}
	}

	private void ProcessRawInputMessage(nint rawInputHandle)
	{
		try
		{
			QuickFpsSettings quickFpsSettings = Volatile.Read(in _activeSettings);
			if (!quickFpsSettings.Enabled)
			{
				return;
			}
			uint num = (uint)Marshal.SizeOf<RawInputHeader>();
			uint pcbSize = 0u;
			if (GetRawInputData(rawInputHandle, 268435459u, IntPtr.Zero, ref pcbSize, num) != 0 || pcbSize < Marshal.SizeOf<RawKeyboardInput>() || pcbSize > 1024)
			{
				return;
			}
			nint num2 = Marshal.AllocHGlobal((int)pcbSize);
			try
			{
				if (GetRawInputData(rawInputHandle, 268435459u, num2, ref pcbSize, num) != pcbSize || Marshal.PtrToStructure<RawInputHeader>(num2).Type != 1)
				{
					return;
				}
				RawKeyboard rawKeyboard = Marshal.PtrToStructure<RawKeyboard>(IntPtr.Add(num2, (int)num));
				bool flag = (rawKeyboard.Flags & 1) != 0;
				if (!flag)
				{
					uint message = rawKeyboard.Message;
					bool flag2 = ((message == 257 || message == 261) ? true : false);
					flag = flag2;
				}
				bool flag3 = flag;
				flag = !flag3;
				if (flag)
				{
					uint message = rawKeyboard.Message;
					bool flag2 = ((message == 0 || message == 256 || message == 260) ? true : false);
					flag = flag2;
				}
				bool flag4 = flag;
				if (!flag4 && !flag3)
				{
					return;
				}
				int num3 = QuickFpsKeyPressTracker.NormalizeRawInputVirtualKey(rawKeyboard.VKey, rawKeyboard.MakeCode, rawKeyboard.Flags, (uint code) => MapVirtualKey(code, 3u));
				if (num3 == 0)
				{
					return;
				}
				int num4 = ResolveConfiguredKey(quickFpsSettings, num3, rawKeyboard.VKey);
				if (num4 == 0)
				{
					return;
				}
				if (flag4)
				{
					if (_keyTracker.TryAcceptKeyDown(num4, Environment.TickCount64))
					{
						_keyChannel.Writer.TryWrite(new KeyTrigger(num4, "RawInput"));
					}
				}
				else
				{
					_keyTracker.ReleaseKey(num4);
				}
			}
			finally
			{
				Marshal.FreeHGlobal(num2);
			}
		}
		catch
		{
		}
	}

	private void SeedCurrentlyPressedConfiguredKeys()
	{
		QuickFpsSettings quickFpsSettings = Volatile.Read(in _activeSettings);
		if (!quickFpsSettings.Enabled)
		{
			return;
		}
		long tickCount = Environment.TickCount64;
		int[] array = EnumerateConfiguredKeys(quickFpsSettings);
		foreach (int num in array)
		{
			if ((GetAsyncKeyState(num) & 0x8000) != 0)
			{
				_keyTracker.TryAcceptKeyDown(num, tickCount);
			}
		}
	}

	private void PollConfiguredKeys()
	{
		QuickFpsSettings quickFpsSettings = Volatile.Read(in _activeSettings);
		if (!quickFpsSettings.Enabled || (quickFpsSettings.ListenOnlyWhileGameRunning && !_gameRunning))
		{
			return;
		}
		long tickCount = Environment.TickCount64;
		int[] array = EnumerateConfiguredKeys(quickFpsSettings);
		foreach (int num in array)
		{
			if ((GetAsyncKeyState(num) & 0x8000) != 0)
			{
				if (_keyTracker.TryAcceptKeyDown(num, tickCount))
				{
					_keyChannel.Writer.TryWrite(new KeyTrigger(num, "AsyncKeyState"));
				}
			}
			else
			{
				_keyTracker.ReleaseKey(num);
			}
		}
	}

	private static int[] EnumerateConfiguredKeys(QuickFpsSettings settings)
	{
		Span<int> buffer = stackalloc int[7];
		int length = 0;
		if (settings.SwitchPresetsEnabled)
		{
			for (int i = 0; i < 5; i++)
			{
				AddUnique(buffer, ref length, settings.SlotKeys[i]);
			}
		}
		if (settings.AdjustEnabled)
		{
			AddUnique(buffer, ref length, settings.IncreaseKey);
			AddUnique(buffer, ref length, settings.DecreaseKey);
		}
		int[] array = new int[length];
		for (int j = 0; j < length; j++)
		{
			array[j] = buffer[j];
		}
		return array;
		static void AddUnique(Span<int> span, ref int reference, int vk)
		{
			if (vk > 0 && vk < 256)
			{
				for (int k = 0; k < reference; k++)
				{
					if (span[k] == vk)
					{
						return;
					}
				}
				span[reference++] = vk;
			}
		}
	}

	private static int ResolveConfiguredKey(QuickFpsSettings settings, int normalizedVk, ushort rawVk)
	{
		if (IsConfiguredKey(settings, normalizedVk))
		{
			return normalizedVk;
		}
		if (rawVk != normalizedVk && IsConfiguredKey(settings, rawVk))
		{
			return rawVk;
		}
		return 0;
	}

	private void HandleKeyPress(int vkCode, string source)
	{
		QuickFpsSettings settings = Settings;
		if (!IsConfiguredKey(settings, vkCode) || !settings.Enabled || (settings.ListenOnlyWhileGameRunning && !_gameRunning))
		{
			return;
		}
		if (settings.SwitchPresetsEnabled)
		{
			for (int i = 0; i < 5; i++)
			{
				if (vkCode == settings.SlotKeys[i])
				{
					if (settings.SlotFps[i] >= 1)
					{
						ApplyTargetFps(settings.SlotFps[i]);
					}
					return;
				}
			}
		}
		if (!settings.AdjustEnabled)
		{
			return;
		}
		bool flag = settings.IncreaseKey != 0 && vkCode == settings.IncreaseKey;
		bool flag2 = settings.DecreaseKey != 0 && vkCode == settings.DecreaseKey;
		if (!flag && !flag2)
		{
			return;
		}
		int num = ReadTargetFps(GetMainPluginConfigPath());
		if (num >= 1)
		{
			if (flag)
			{
				ApplyTargetFps(Math.Clamp(num + settings.AdjustStep, 60, 100000));
			}
			else if (num > 60)
			{
				ApplyTargetFps(Math.Max(60, num - settings.AdjustStep));
			}
		}
	}

	private static bool IsConfiguredKey(QuickFpsSettings settings, int vkCode)
	{
		if (settings.AdjustEnabled)
		{
			if (settings.IncreaseKey != 0 && vkCode == settings.IncreaseKey)
			{
				return true;
			}
			if (settings.DecreaseKey != 0 && vkCode == settings.DecreaseKey)
			{
				return true;
			}
		}
		if (!settings.SwitchPresetsEnabled)
		{
			return false;
		}
		for (int i = 0; i < 5; i++)
		{
			if (settings.SlotKeys[i] != 0 && vkCode == settings.SlotKeys[i])
			{
				return true;
			}
		}
		return false;
	}

	private void ApplyTargetFps(int fps)
	{
		try
		{
			if (_lightweightPlugin.IsLightweightMode)
			{
				return;
			}
			string mainPluginConfigPath = GetMainPluginConfigPath();
			if (File.Exists(mainPluginConfigPath))
			{
				fps = Math.Clamp(fps, 1, 100000);
				if (ReadTargetFps(mainPluginConfigPath) != fps)
				{
					new IniFile(mainPluginConfigPath).WriteValue("TargetFps", "Value", fps.ToString(CultureInfo.InvariantCulture));
					UpdateActivePresetTargetFps(fps);
					WeakReferenceMessenger.Default.Send(new QuickFpsTargetFpsChangedMessage(fps));
				}
			}
		}
		catch (Exception)
		{
		}
	}

	private static void UpdateActivePresetTargetFps(int fps)
	{
		try
		{
			string text = PluginPresetStorage.GetDirectory("FuFuPlugin");
			string activeId = PluginPresetStorage.ReadActivePresetId(text);
			if (string.IsNullOrWhiteSpace(activeId))
			{
				string fallbackDirectory = PluginPresetStorage.GetFallbackDirectory("FuFuPlugin");
				if (!string.Equals(text, fallbackDirectory, StringComparison.OrdinalIgnoreCase))
				{
					text = fallbackDirectory;
					activeId = PluginPresetStorage.ReadActivePresetId(text);
				}
			}
			if (string.IsNullOrWhiteSpace(activeId))
			{
				return;
			}
			PresetModel presetModel = PluginPresetStorage.ReadPresets(text).FirstOrDefault((PresetModel item) => string.Equals(item.Id, activeId, StringComparison.OrdinalIgnoreCase));
			if (presetModel != null && !string.IsNullOrEmpty(presetModel.FilePath))
			{
				Dictionary<string, string> dictionary = presetModel.ConfigData.FirstOrDefault<KeyValuePair<string, Dictionary<string, string>>>((KeyValuePair<string, Dictionary<string, string>> item) => item.Key.Equals("TargetFps", StringComparison.OrdinalIgnoreCase)).Value;
				if (dictionary == null)
				{
					dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
					presetModel.ConfigData["TargetFps"] = dictionary;
				}
				string key = dictionary.Keys.FirstOrDefault((string text2) => text2.Equals("Value", StringComparison.OrdinalIgnoreCase)) ?? "Value";
				dictionary[key] = fps.ToString(CultureInfo.InvariantCulture);
				JsonSerializerOptions options = new JsonSerializerOptions
				{
					WriteIndented = true
				};
				File.WriteAllText(presetModel.FilePath, JsonSerializer.Serialize(presetModel, options));
			}
		}
		catch (Exception)
		{
		}
	}

	private static int ReadTargetFps(string configPath)
	{
		try
		{
			if (!File.Exists(configPath))
			{
				return 0;
			}
			if (new IniFile(configPath).ReadAll().TryGetValue("TargetFps", out Dictionary<string, string> value) && value.TryGetValue("Value", out var value2) && int.TryParse(value2, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result) && result >= 1)
			{
				return Math.Min(result, 100000);
			}
		}
		catch (Exception)
		{
		}
		return 0;
	}

	private static string GetMainPluginConfigPath()
	{
		return Path.Combine(LightweightPluginService.MainPluginDir, "config.ini");
	}

	private static string Describe(QuickFpsSettings settings)
	{
		string value = string.Join(", ", from i in Enumerable.Range(0, 5)
			select $"{i + 1}:{settings.SlotFps[i]}/key={settings.SlotKeys[i]}");
		return $"enabled={settings.Enabled}, gameOnly={settings.ListenOnlyWhileGameRunning}, switch={settings.SwitchPresetsEnabled}, adjust={settings.AdjustEnabled}, step={settings.AdjustStep}, inc={settings.IncreaseKey}, dec={settings.DecreaseKey}, slots=[{value}]";
	}

	public void Dispose()
	{
		if (_disposed)
		{
			return;
		}
		_disposed = true;
		StopGameWatcher();
		StopListener();
		_keyChannel.Writer.TryComplete();
		try
		{
			_disposeCts.Cancel();
			_disposeCts.Dispose();
		}
		catch
		{
		}
	}

	[DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern ushort RegisterClassEx(ref WndClassEx lpwcx);

	[DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern bool UnregisterClass(string lpClassName, nint hInstance);

	[DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern nint CreateWindowEx(uint dwExStyle, string lpClassName, string lpWindowName, uint dwStyle, int x, int y, int nWidth, int nHeight, nint hWndParent, nint hMenu, nint hInstance, nint lpParam);

	[DllImport("user32.dll", SetLastError = true)]
	private static extern bool DestroyWindow(nint hWnd);

	[DllImport("user32.dll", CharSet = CharSet.Unicode)]
	private static extern nint DefWindowProc(nint hWnd, uint uMsg, nint wParam, nint lParam);

	[DllImport("user32.dll")]
	private static extern void PostQuitMessage(int nExitCode);

	[DllImport("user32.dll", SetLastError = true)]
	private static extern bool PostMessage(nint hWnd, uint msg, nint wParam, nint lParam);

	[DllImport("user32.dll")]
	private static extern int GetMessage(out Msg lpMsg, nint hWnd, uint wMsgFilterMin, uint wMsgFilterMax);

	[DllImport("user32.dll")]
	private static extern bool TranslateMessage(ref Msg lpMsg);

	[DllImport("user32.dll")]
	private static extern nint DispatchMessage(ref Msg lpMsg);

	[DllImport("user32.dll", SetLastError = true)]
	private static extern nint SetTimer(nint hWnd, nint nIDEvent, uint uElapse, nint lpTimerFunc);

	[DllImport("user32.dll", SetLastError = true)]
	private static extern bool KillTimer(nint hWnd, nint uIDEvent);

	[DllImport("user32.dll", SetLastError = true)]
	private static extern bool RegisterRawInputDevices([MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 1)] RawInputDevice[] pRawInputDevices, uint uiNumDevices, uint cbSize);

	[DllImport("user32.dll", SetLastError = true)]
	private static extern uint GetRawInputData(nint hRawInput, uint uiCommand, nint pData, ref uint pcbSize, uint cbSizeHeader);

	[DllImport("user32.dll", SetLastError = true)]
	private static extern short GetAsyncKeyState(int vKey);

	[DllImport("user32.dll", SetLastError = true)]
	private static extern uint MapVirtualKey(uint uCode, uint uMapType);

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern nint GetModuleHandle(string? lpModuleName);
}
