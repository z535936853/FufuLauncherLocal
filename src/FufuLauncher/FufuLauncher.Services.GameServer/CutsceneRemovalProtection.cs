namespace FufuLauncher.Services.GameServer;

internal enum CutsceneRemovalProtection
{
	None,
	Unclassified,
	HistoryUnavailable,
	MissingInHistory,
	LinkedVideo,
	CurrentChapter
}
