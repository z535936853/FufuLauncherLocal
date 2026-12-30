using System.Collections.Generic;

namespace FufuLauncher.Services.GameServer;

internal sealed record CutsceneVoicePack(string LanguageKey, IReadOnlyList<CutsceneVoicePackage> Packages);
