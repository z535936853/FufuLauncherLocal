using System;

namespace FufuLauncher.Services.Mcp;

public sealed record McpInstallJobSnapshot(string JobId, string Status, int ProgressPercent, string Message, string? PluginId, string? PluginName, string? CaptchaUrl, string? Error, DateTimeOffset StartedAt, DateTimeOffset UpdatedAt);
