using System.Collections.Generic;

namespace FufuLauncher.Services;

public sealed record PluginDllConflict(string DllName, IReadOnlyList<PluginDllCandidate> Candidates);
