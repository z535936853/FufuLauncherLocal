namespace FufuLauncher.Services.Mcp;

public sealed record McpToolResult(string Text, bool IsError = false)
{
	public static McpToolResult Success(object payload)
	{
		return new McpToolResult(McpJson.Serialize(payload));
	}
}
