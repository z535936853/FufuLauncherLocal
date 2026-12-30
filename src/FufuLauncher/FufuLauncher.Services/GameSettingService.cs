using System;
using System.Text;
using System.Text.Json.Nodes;
using Microsoft.Win32;

namespace FufuLauncher.Services;

internal static class GameSettingService
{
	private const string GENERAL_DATA_h2389025596 = "GENERAL_DATA_h2389025596";

	private const string WINDOWS_HDR_ON_h3132281285 = "WINDOWS_HDR_ON_h3132281285";

	private const string GenshinRegistryPath = "HKEY_CURRENT_USER\\Software\\miHoYo\\原神";

	public static void SetGenshinHDRState(bool isEnabled)
	{
		try
		{
			int num = (isEnabled ? 1 : 0);
			Registry.SetValue("HKEY_CURRENT_USER\\Software\\miHoYo\\原神", "WINDOWS_HDR_ON_h3132281285", num, RegistryValueKind.DWord);
		}
		catch (Exception)
		{
		}
	}

	public static bool GetGenshinHDRState()
	{
		try
		{
			if (Registry.GetValue("HKEY_CURRENT_USER\\Software\\miHoYo\\原神", "WINDOWS_HDR_ON_h3132281285", 0) is int num)
			{
				return num == 1;
			}
		}
		catch
		{
		}
		return false;
	}

	public static (int MaxLuminance, int SceneLuminance, int UILuminance) GetGenshinHDRLuminance()
	{
		int value = 1000;
		int value2 = 300;
		int value3 = 350;
		try
		{
			if (Registry.GetValue("HKEY_CURRENT_USER\\Software\\miHoYo\\原神", "GENERAL_DATA_h2389025596", null) is byte[] bytes)
			{
				string text = Encoding.UTF8.GetString(bytes).TrimEnd('\0');
				if (!string.IsNullOrWhiteSpace(text))
				{
					JsonNode jsonNode = JsonNode.Parse(text);
					if (jsonNode != null)
					{
						value = (int)(jsonNode["maxLuminosity"]?.GetValue<float>() ?? 1000f);
						value2 = (int)(jsonNode["scenePaperWhite"]?.GetValue<float>() ?? 300f);
						value3 = (int)(jsonNode["uiPaperWhite"]?.GetValue<float>() ?? 350f);
					}
				}
			}
		}
		catch
		{
		}
		value = Math.Clamp(value, 300, 2000);
		value2 = Math.Clamp(value2, 100, 500);
		value3 = Math.Clamp(value3, 150, 550);
		return (MaxLuminance: value, SceneLuminance: value2, UILuminance: value3);
	}

	public static void SetGenshinHDRLuminance(int maxLuminance, int sceneLuminance, int uiLuminance)
	{
		maxLuminance = Math.Clamp(maxLuminance, 300, 2000);
		sceneLuminance = Math.Clamp(sceneLuminance, 100, 500);
		uiLuminance = Math.Clamp(uiLuminance, 150, 550);
		byte[] array = Registry.GetValue("HKEY_CURRENT_USER\\Software\\miHoYo\\原神", "GENERAL_DATA_h2389025596", null) as byte[];
		JsonNode jsonNode = null;
		if (array != null)
		{
			try
			{
				string text = Encoding.UTF8.GetString(array).TrimEnd('\0');
				if (!string.IsNullOrWhiteSpace(text))
				{
					jsonNode = JsonNode.Parse(text);
				}
			}
			catch
			{
			}
		}
		if (jsonNode == null)
		{
			jsonNode = JsonNode.Parse("{}");
		}
		jsonNode["maxLuminosity"] = maxLuminance;
		jsonNode["scenePaperWhite"] = sceneLuminance;
		jsonNode["uiPaperWhite"] = uiLuminance;
		string s = jsonNode.ToJsonString() + "\0";
		Registry.SetValue("HKEY_CURRENT_USER\\Software\\miHoYo\\原神", "GENERAL_DATA_h2389025596", Encoding.UTF8.GetBytes(s));
	}
}
