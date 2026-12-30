using System;

namespace FufuLauncher.Services;

public sealed record PluginDllCandidate(string FilePath, DateTime LastWriteTime);
