using System;
using System.Collections.Generic;
using System.Linq;

namespace FufuLauncher.Models;

public static class GamepadButtonCatalog
{
	private sealed record Button(string Xbox, string DualSense);

	private static readonly Button[] Buttons = new Button[17]
	{
		new Button("None", "None"),
		new Button("View", "Create"),
		new Button("Menu", "Options"),
		new Button("A", "Cross"),
		new Button("B", "Circle"),
		new Button("X", "Square"),
		new Button("Y", "Triangle"),
		new Button("LB", "L1"),
		new Button("RB", "R1"),
		new Button("LT", "L2"),
		new Button("RT", "R2"),
		new Button("LS", "L3"),
		new Button("RS", "R3"),
		new Button("Up", "Up"),
		new Button("Down", "Down"),
		new Button("Left", "Left"),
		new Button("Right", "Right")
	};

	public static bool IsDualSense(ushort vendor, ushort product)
	{
		if (vendor == 1356)
		{
			return product == 3302;
		}
		return false;
	}

	public static string Role(string value)
	{
		string text = value.Trim();
		if (text.Length == 0)
		{
			return "None";
		}
		Button[] buttons = Buttons;
		foreach (Button button in buttons)
		{
			if (text.Equals(button.Xbox, StringComparison.OrdinalIgnoreCase) || text.Equals(button.DualSense, StringComparison.OrdinalIgnoreCase))
			{
				return button.Xbox;
			}
		}
		switch (text.ToUpperInvariant())
		{
		case "SHARE":
		case "BACK":
			return "View";
		case "START":
			return "Menu";
		case "DPADUP":
			return "Up";
		case "DPADDOWN":
			return "Down";
		case "DPADLEFT":
			return "Left";
		case "DPADRIGHT":
			return "Right";
		case "TOUCHPAD":
			return "Touchpad";
		default:
			return text;
		}
	}

	public static IReadOnlyList<PluginConfigChoice> Create(GamepadFamilies families)
	{
		bool dsOnly = families == GamepadFamilies.DualSense;
		bool combined = families == GamepadFamilies.None || families == (GamepadFamilies.Xbox | GamepadFamilies.DualSense);
		List<PluginConfigChoice> list = Buttons.Select((Button button) => new PluginConfigChoice(dsOnly ? button.DualSense : button.Xbox, (combined && button.Xbox != button.DualSense) ? (button.Xbox + " / " + button.DualSense) : (dsOnly ? button.DualSense : button.Xbox))).ToList();
		if (families != GamepadFamilies.Xbox)
		{
			list.Add(new PluginConfigChoice("Touchpad", "Touchpad"));
		}
		return list;
	}
}
