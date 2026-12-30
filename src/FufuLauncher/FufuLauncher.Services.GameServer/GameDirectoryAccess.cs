using System;

namespace FufuLauncher.Services.GameServer;

[Flags]
internal enum GameDirectoryAccess
{
	GameFiles = 1,
	ChunkCache = 2,
	All = 3
}
