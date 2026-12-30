using FufuLauncher.Models.GameServer;

namespace FufuLauncher.Services;

public sealed record GameSessionSnapshot(bool Configured, string GamePath, bool Installed, bool Running, GameServerScheme? Server, string? GameVersion);
