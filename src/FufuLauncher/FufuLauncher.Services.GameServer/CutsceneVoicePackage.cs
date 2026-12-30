using System.Collections.Generic;
using FufuLauncher.Models.GameServer;

namespace FufuLauncher.Services.GameServer;

internal sealed record CutsceneVoicePackage(long Bytes, long PersistentBytes, bool IsStubbedLocked, IReadOnlyList<CutsceneChapter> LinkedChapters);
