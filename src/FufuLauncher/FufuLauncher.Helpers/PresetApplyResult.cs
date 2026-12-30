namespace FufuLauncher.Helpers;

public readonly record struct PresetApplyResult(bool Applied, string PluginFolder, string PresetFilePath, string ConfigPath, string StateFilePath, string Reason);
