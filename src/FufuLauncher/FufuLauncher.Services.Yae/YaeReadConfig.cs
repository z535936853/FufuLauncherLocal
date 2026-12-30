using System.IO;
using FufuLauncher.Services.Yae.Proto;

namespace FufuLauncher.Services.Yae;

internal sealed class YaeReadConfig
{
	public string GameExePath { get; set; } = string.Empty;

	public string DllPath { get; set; } = string.Empty;

	public string GameDir { get; set; } = string.Empty;

	public string ResultFilePath { get; set; } = string.Empty;

	public string ErrorFilePath { get; set; } = string.Empty;

	public YaeNativeConfiguration NativeConfig { get; set; } = new YaeNativeConfiguration();

	public AchievementProtoFieldInfo PbInfo { get; set; } = new AchievementProtoFieldInfo();

	public static void Write(string path, YaeReadConfig cfg)
	{
		YaeNativeConfiguration nativeConfig = cfg.NativeConfig;
		File.WriteAllLines(path, new string[22]
		{
			cfg.GameExePath,
			cfg.DllPath,
			cfg.GameDir,
			cfg.ResultFilePath,
			cfg.ErrorFilePath,
			nativeConfig.StoreCmdId.ToString(),
			nativeConfig.AchievementCmdId.ToString(),
			nativeConfig.DoCmd.ToString(),
			nativeConfig.UpdateNormalProperty.ToString(),
			nativeConfig.NewString.ToString(),
			nativeConfig.FindGameObject.ToString(),
			nativeConfig.EventSystemUpdate.ToString(),
			nativeConfig.SimulatePointerClick.ToString(),
			nativeConfig.ToInt32.ToString(),
			nativeConfig.TcpStatePtr.ToString(),
			nativeConfig.SharedInfoPtr.ToString(),
			nativeConfig.Decompress.ToString(),
			cfg.PbInfo.Id.ToString(),
			cfg.PbInfo.Status.ToString(),
			cfg.PbInfo.TotalProgress.ToString(),
			cfg.PbInfo.CurrentProgress.ToString(),
			cfg.PbInfo.FinishTimestamp.ToString()
		});
	}

	public static YaeReadConfig? Read(string[] lines)
	{
		if (lines.Length < 22)
		{
			return null;
		}
		YaeNativeConfiguration nativeConfig = new YaeNativeConfiguration
		{
			StoreCmdId = ParseUInt(lines[5]),
			AchievementCmdId = ParseUInt(lines[6]),
			DoCmd = ParseUInt(lines[7]),
			UpdateNormalProperty = ParseUInt(lines[8]),
			NewString = ParseUInt(lines[9]),
			FindGameObject = ParseUInt(lines[10]),
			EventSystemUpdate = ParseUInt(lines[11]),
			SimulatePointerClick = ParseUInt(lines[12]),
			ToInt32 = ParseUInt(lines[13]),
			TcpStatePtr = ParseUInt(lines[14]),
			SharedInfoPtr = ParseUInt(lines[15]),
			Decompress = ParseUInt(lines[16])
		};
		return new YaeReadConfig
		{
			GameExePath = lines[0],
			DllPath = lines[1],
			GameDir = lines[2],
			ResultFilePath = lines[3],
			ErrorFilePath = lines[4],
			NativeConfig = nativeConfig,
			PbInfo = new AchievementProtoFieldInfo
			{
				Id = ParseUInt(lines[17]),
				Status = ParseUInt(lines[18]),
				TotalProgress = ParseUInt(lines[19]),
				CurrentProgress = ParseUInt(lines[20]),
				FinishTimestamp = ParseUInt(lines[21])
			}
		};
		static uint ParseUInt(string s)
		{
			if (!uint.TryParse(s, out var result))
			{
				return 0u;
			}
			return result;
		}
	}
}
