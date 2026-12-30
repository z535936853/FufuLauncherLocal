using System.Collections.Generic;

namespace FufuLauncher.Models.GameServer;

internal sealed record CutsceneVoiceGroup(string GroupId, IReadOnlyList<string> Packages, IReadOnlyList<string> Videos, IReadOnlyList<CutsceneVoiceQuestRef> Quests);
