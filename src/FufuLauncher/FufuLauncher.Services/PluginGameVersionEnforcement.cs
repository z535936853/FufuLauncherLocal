namespace FufuLauncher.Services;

public sealed record PluginGameVersionEnforcement(string PluginName, string DisabledPath, PluginGameVersionStatus Status);
