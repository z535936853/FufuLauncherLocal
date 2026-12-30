namespace FufuLauncher.Services.GameServer;

internal sealed record CutsceneChange(CutsceneAsset Video, bool Keep, bool RemoveUnusedTraveler = false);
