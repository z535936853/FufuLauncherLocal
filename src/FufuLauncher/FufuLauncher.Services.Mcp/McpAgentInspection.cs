namespace FufuLauncher.Services.Mcp;

public sealed record McpAgentInspection(McpAgentInstallState State, string FilePath, string? ErrorMessage = null);
