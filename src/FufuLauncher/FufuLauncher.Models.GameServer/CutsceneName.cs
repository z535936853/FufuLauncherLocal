using System.Collections.Generic;

namespace FufuLauncher.Models.GameServer;

internal sealed record CutsceneName(CutsceneChapter Chapter, IReadOnlyDictionary<string, string> Titles);
