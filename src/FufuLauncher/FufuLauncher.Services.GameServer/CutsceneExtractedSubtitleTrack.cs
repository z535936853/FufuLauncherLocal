using System.Collections.Generic;

namespace FufuLauncher.Services.GameServer;

internal sealed record CutsceneExtractedSubtitleTrack(CutsceneSubtitleTrack Track, string FilePath, IReadOnlyList<CutsceneSubtitleCue> Cues);
