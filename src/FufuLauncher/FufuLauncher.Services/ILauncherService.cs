namespace FufuLauncher.Services;

public interface ILauncherService
{
	bool ValidateGamePath(string gamePath);

	bool ValidateDllPath(string dllPath);

	int LaunchGameAndInject(string gamePath, string dllPath, string commandLineArgs, out string errorMessage, out int processId);

	string GetDefaultDllPath();

	void UpdateConfig(string gamePath, bool hideQuestBanner, bool disableDamageText, bool useTouchScreen, bool disableEventCameraMove, bool removeTeamProgress, bool redirectCombineEntry, bool resin106, bool resin201, bool resin107009, bool resin107012, bool resin220007);
}
