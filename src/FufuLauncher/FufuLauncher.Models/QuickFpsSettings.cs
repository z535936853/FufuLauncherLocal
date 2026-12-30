using System;

namespace FufuLauncher.Models;

public sealed class QuickFpsSettings
{
	public const int SlotCount = 5;

	public const int MinHotkeyFps = 60;

	public const int MaxFps = 100000;

	private static readonly int[] DefaultSlotFps = new int[5] { 30, 60, 90, 120, 144 };

	public bool Enabled { get; set; }

	public bool SwitchPresetsEnabled { get; set; } = true;

	public bool AdjustEnabled { get; set; } = true;

	public bool ListenOnlyWhileGameRunning { get; set; } = true;

	public int AdjustStep { get; set; } = 10;

	public int IncreaseKey { get; set; } = 38;

	public int DecreaseKey { get; set; } = 40;

	public int[] SlotFps { get; set; } = new int[5] { 30, 60, 90, 120, 144 };

	public int[] SlotKeys { get; set; } = new int[5];

	public void Normalize()
	{
		AdjustStep = Math.Clamp(AdjustStep, 1, 100000);
		IncreaseKey = NormalizeKey(IncreaseKey, 38);
		DecreaseKey = NormalizeKey(DecreaseKey, 40);
		int[] array = new int[5];
		int[] array2 = new int[5];
		for (int i = 0; i < 5; i++)
		{
			array[i] = ((SlotFps != null && i < SlotFps.Length) ? Math.Clamp(SlotFps[i], 1, 100000) : DefaultSlotFps[i]);
			array2[i] = ((SlotKeys != null && i < SlotKeys.Length) ? NormalizeKey(SlotKeys[i], 0) : 0);
		}
		SlotFps = array;
		SlotKeys = array2;
	}

	public QuickFpsSettings Clone()
	{
		return new QuickFpsSettings
		{
			Enabled = Enabled,
			SwitchPresetsEnabled = SwitchPresetsEnabled,
			AdjustEnabled = AdjustEnabled,
			ListenOnlyWhileGameRunning = ListenOnlyWhileGameRunning,
			AdjustStep = AdjustStep,
			IncreaseKey = IncreaseKey,
			DecreaseKey = DecreaseKey,
			SlotFps = (int[])SlotFps.Clone(),
			SlotKeys = (int[])SlotKeys.Clone()
		};
	}

	private static int NormalizeKey(int key, int fallback)
	{
		if (key < 0 || key >= 256)
		{
			return fallback;
		}
		return key;
	}
}
