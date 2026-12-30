using System.Collections.Generic;
using FufuLauncher.Models.GameServer;

namespace FufuLauncher.Services.GameServer;

internal sealed record CutsceneCatalog(string GameDirectory, string VideoDirectory, string PersistentVideoDirectory, string AudioDirectory, string PersistentAudioDirectory, string PersistentRootDirectory, string Version, string? EarlierVersion, GameServerScheme Scheme, SophonBranchInfo Source, IReadOnlyList<CutsceneAsset> Videos, IReadOnlyList<CutsceneAudioAsset> Audios, IReadOnlyList<CutsceneVoiceManifestAsset> VoiceAssets, Dictionary<string, string>? EarlierVideoHashes, Dictionary<string, string>? EarlierAudioHashes, bool HasHistory);
