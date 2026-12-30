using System;

namespace FufuLauncher.Services.GameServer;

internal sealed record CutsceneSubtitleCue(TimeSpan Start, TimeSpan End, string Text);
