using System.Collections.Generic;

namespace FufuLauncher.Services.GameServer;

internal sealed record CutsceneMediaTracks(IReadOnlyList<CutsceneAudioTrack> AudioTracks, IReadOnlyList<CutsceneSubtitleTrack> SubtitleTracks);
