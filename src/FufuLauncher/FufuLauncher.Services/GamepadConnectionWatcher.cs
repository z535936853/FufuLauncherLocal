using System;
using System.Linq;
using System.Runtime.InteropServices;
using FufuLauncher.Models;
using Windows.Gaming.Input;

namespace FufuLauncher.Services;

public sealed class GamepadConnectionWatcher : IDisposable
{
	private struct XInputGamepad
	{
		public ushort Buttons;

		public byte LeftTrigger;

		public byte RightTrigger;

		public short LeftX;

		public short LeftY;

		public short RightX;

		public short RightY;
	}

	private struct XInputCapabilities
	{
		public byte Type;

		public byte SubType;

		public ushort Flags;

		public XInputGamepad Gamepad;

		public ushort LeftMotorSpeed;

		public ushort RightMotorSpeed;
	}

	private readonly Action _onChanged;

	public GamepadConnectionWatcher(Action onChanged)
	{
		_onChanged = onChanged;
		RawGameController.RawGameControllerAdded += OnRawChanged;
		RawGameController.RawGameControllerRemoved += OnRawChanged;
		Gamepad.GamepadAdded += OnGamepadChanged;
		Gamepad.GamepadRemoved += OnGamepadChanged;
	}

	private void OnRawChanged(object? sender, RawGameController controller)
	{
		_onChanged();
	}

	private void OnGamepadChanged(object? sender, Gamepad controller)
	{
		_onChanged();
	}

	public static GamepadFamilies ReadConnectedFamilies()
	{
		GamepadFamilies gamepadFamilies = GamepadFamilies.None;
		try
		{
			for (uint num = 0u; num < 4; num++)
			{
				XInputCapabilities capabilities = default(XInputCapabilities);
				if (XInputGetCapabilities(num, 1u, ref capabilities) == 0)
				{
					gamepadFamilies |= GamepadFamilies.Xbox;
				}
			}
		}
		catch (Exception)
		{
		}
		try
		{
			RawGameController[] array = RawGameController.RawGameControllers.ToArray();
			foreach (RawGameController rawGameController in array)
			{
				try
				{
					if (GamepadButtonCatalog.IsDualSense(rawGameController.HardwareVendorId, rawGameController.HardwareProductId))
					{
						gamepadFamilies |= GamepadFamilies.DualSense;
					}
				}
				catch (Exception)
				{
				}
			}
		}
		catch (Exception)
		{
		}
		return gamepadFamilies;
	}

	public void Dispose()
	{
		RawGameController.RawGameControllerAdded -= OnRawChanged;
		RawGameController.RawGameControllerRemoved -= OnRawChanged;
		Gamepad.GamepadAdded -= OnGamepadChanged;
		Gamepad.GamepadRemoved -= OnGamepadChanged;
	}

	[DllImport("xinput1_4.dll", ExactSpelling = true)]
	[DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
	private static extern uint XInputGetCapabilities(uint index, uint flags, ref XInputCapabilities capabilities);
}
