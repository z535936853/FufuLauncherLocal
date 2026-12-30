namespace FufuLauncher.Services.Yae;

public enum YaeCommandKind : byte
{
	None = 0,
	ResponseAchievement = 1,
	ResponsePlayerStore = 2,
	ResponsePlayerProp = 3,
	RequestCmdId = 252,
	RequestRva = 253,
	RequestResumeThread = 254,
	SessionEnd = byte.MaxValue
}
