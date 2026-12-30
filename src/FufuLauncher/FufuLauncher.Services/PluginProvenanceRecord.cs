namespace FufuLauncher.Services;

public sealed record PluginProvenanceRecord(string Source, string Sha256, string Version, long RecordedAt);
