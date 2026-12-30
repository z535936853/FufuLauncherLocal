using FufuLauncher.Protobuf;

namespace FufuLauncher.Services.GameServer;

internal sealed record CutsceneVoiceManifestAsset(AssetProperty Asset, SophonBranchInfo Source, string LanguageFolder, string RelativePath, string LanguageKey);
