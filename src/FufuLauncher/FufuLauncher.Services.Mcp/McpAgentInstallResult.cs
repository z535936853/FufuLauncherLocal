namespace FufuLauncher.Services.Mcp;

public sealed record McpAgentInstallResult(bool Succeeded, string FilePath, string? ErrorMessage = null);
