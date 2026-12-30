using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using FufuLauncher.Helpers;

namespace FufuLauncher.Services.Mcp;

internal sealed class McpProtocolHandler
{
	private const string LatestProtocolVersion = "2025-06-18";

	private static readonly string[] SupportedProtocolVersions = new string[3] { "2024-11-05", "2025-03-26", "2025-06-18" };

	private readonly McpHostService _host;

	private readonly McpToolInvoker _invoker;

	private readonly ConcurrentDictionary<string, DateTimeOffset> _sessions = new ConcurrentDictionary<string, DateTimeOffset>(StringComparer.Ordinal);

	private readonly SemaphoreSlim _concurrency = new SemaphoreSlim(8, 8);

	public McpProtocolHandler(McpHostService host, McpToolInvoker invoker)
	{
		_host = host;
		_invoker = invoker;
	}

	public async Task<McpHttpResponse> HandleAsync(McpHttpRequest request, CancellationToken cancellationToken)
	{
		if (!string.Equals(request.Path, "/mcp", StringComparison.OrdinalIgnoreCase))
		{
			return McpHttpResponse.Json(404, PlainError(-32601, "Not Found. The MCP endpoint is POST /mcp."));
		}
		string remoteAddress = McpIpFilter.Describe(request.RemoteAddress);
		if (!_host.IsConnectionAllowed(request.RemoteAddress))
		{
			_host.Audit.Record(McpAuditKind.Connection, remoteAddress, "ip_blocked", success: false, 0);
			return McpHttpResponse.Json(403, PlainError(-32003, "Forbidden. This address is not allowed."));
		}
		if (!_host.ValidateToken(ExtractToken(request)))
		{
			_host.Audit.Record(McpAuditKind.Connection, remoteAddress, "auth_failed", success: false, 0);
			return McpHttpResponse.Json(401, PlainError(-32001, "Unauthorized. Provide the launcher MCP access token."), new Dictionary<string, string> { ["WWW-Authenticate"] = "Bearer" });
		}
		switch (request.Method)
		{
		case "POST":
			return await HandlePostAsync(request, remoteAddress, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		case "DELETE":
		{
			string text = request.Header("Mcp-Session-Id");
			if (!string.IsNullOrEmpty(text))
			{
				_sessions.TryRemove(text, out var _);
			}
			return McpHttpResponse.Empty(204);
		}
		case "GET":
		case "OPTIONS":
			return McpHttpResponse.Empty(405, new Dictionary<string, string> { ["Allow"] = "POST, DELETE" });
		default:
			return McpHttpResponse.Empty(405, new Dictionary<string, string> { ["Allow"] = "POST, DELETE" });
		}
	}

	private async Task<McpHttpResponse> HandlePostAsync(McpHttpRequest request, string remoteAddress, CancellationToken cancellationToken)
	{
		string text;
		try
		{
			text = Encoding.UTF8.GetString(request.Body);
		}
		catch (Exception ex)
		{
			return McpHttpResponse.Json(400, PlainError(-32700, "Parse error: " + ex.Message));
		}
		if (string.IsNullOrWhiteSpace(text))
		{
			return McpHttpResponse.Empty(202);
		}
		JsonDocument jsonDocument;
		try
		{
			jsonDocument = JsonDocument.Parse(text);
		}
		catch (JsonException ex2)
		{
			return McpHttpResponse.Json(400, PlainError(-32700, "Parse error: " + ex2.Message));
		}
		using (jsonDocument)
		{
			bool isBatch = jsonDocument.RootElement.ValueKind == JsonValueKind.Array;
			List<JsonElement> messages = (isBatch ? (from element in jsonDocument.RootElement.EnumerateArray()
				select element.Clone()).ToList() : new List<JsonElement> { jsonDocument.RootElement.Clone() });
			string sessionId = request.Header("Mcp-Session-Id");
			if (string.IsNullOrWhiteSpace(sessionId))
			{
				sessionId = Guid.NewGuid().ToString("N");
			}
			List<JsonElement> responses = new List<JsonElement>();
			await _concurrency.WaitAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			try
			{
				foreach (JsonElement item in messages)
				{
					JsonElement? jsonElement = await ProcessMessageAsync(item, sessionId, remoteAddress, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
					if (jsonElement.HasValue)
					{
						responses.Add(jsonElement.Value);
					}
				}
			}
			finally
			{
				_concurrency.Release();
			}
			PruneSessions();
			Dictionary<string, string> headers = new Dictionary<string, string>(StringComparer.Ordinal) { ["Mcp-Session-Id"] = sessionId };
			if (responses.Count == 0)
			{
				return McpHttpResponse.Empty(202, headers);
			}
			string text2 = (isBatch ? McpJson.Serialize(responses) : responses[0].GetRawText());
			string text3 = request.Header("Accept") ?? string.Empty;
			return (text3.Contains("text/event-stream", StringComparison.OrdinalIgnoreCase) && !text3.Contains("application/json", StringComparison.OrdinalIgnoreCase)) ? McpHttpResponse.EventStream(200, "event: message\ndata: " + text2 + "\n\n", headers) : McpHttpResponse.Json(200, text2, headers);
		}
	}

	private async Task<JsonElement?> ProcessMessageAsync(JsonElement message, string? sessionId, string remoteAddress, CancellationToken cancellationToken)
	{
		if (message.ValueKind != JsonValueKind.Object)
		{
			return BuildError(null, -32600, "Invalid Request");
		}
		if (!message.TryGetProperty("method", out var value) || value.ValueKind != JsonValueKind.String)
		{
			return BuildError(null, -32600, "Invalid Request: missing method");
		}
		string text = value.GetString() ?? string.Empty;
		JsonElement value2;
		bool flag = message.TryGetProperty("id", out value2);
		if (flag)
		{
			JsonValueKind valueKind = value2.ValueKind;
			bool flag2 = ((valueKind == JsonValueKind.Undefined || valueKind == JsonValueKind.Null) ? true : false);
			flag = !flag2;
		}
		JsonElement? id = (flag ? new JsonElement?(value2.Clone()) : ((JsonElement?)null));
		bool isNotification = !id.HasValue;
		JsonElement value3;
		JsonElement parameters = (message.TryGetProperty("params", out value3) ? value3.Clone() : JsonSerializer.SerializeToElement(new Dictionary<string, object>(), McpJson.Options));
		try
		{
			if (text != null)
			{
				int length = text.Length;
				if (length <= 16)
				{
					switch (length)
					{
					case 10:
						switch (text[8])
						{
						case 'z':
							if (!(text == "initialize"))
							{
								break;
							}
							_sessions[sessionId] = DateTimeOffset.UtcNow;
							_host.Audit.Record(McpAuditKind.Connection, remoteAddress, "connect", success: true, 0);
							return BuildResult(id, BuildInitializeResult(parameters));
						case 's':
							if (!(text == "tools/list"))
							{
								break;
							}
							return BuildResult(id, BuildToolList());
						case 'l':
							if (!(text == "tools/call"))
							{
								break;
							}
							return await CallToolAsync(id, parameters, remoteAddress, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
						}
						break;
					case 4:
						if (!(text == "ping"))
						{
							break;
						}
						return BuildResult(id, new Dictionary<string, object>());
					case 16:
						if (!(text == "logging/setLevel"))
						{
							break;
						}
						return BuildResult(id, new Dictionary<string, object>());
					}
				}
				else if (length != 23)
				{
					if (length != 25)
					{
						if (length == 32 && text == "notifications/roots/list_changed")
						{
							goto IL_02ac;
						}
					}
					else if (text == "notifications/initialized")
					{
						goto IL_02ac;
					}
				}
				else if (text == "notifications/cancelled")
				{
					goto IL_02ac;
				}
			}
			return isNotification ? ((JsonElement?)null) : new JsonElement?(BuildError(id, -32601, "Method not found: " + text));
			IL_02ac:
			return null;
		}
		catch (McpToolException ex)
		{
			return isNotification ? ((JsonElement?)null) : new JsonElement?(BuildError(id, -32603, ex.Message));
		}
		catch (Exception ex2)
		{
			return isNotification ? ((JsonElement?)null) : new JsonElement?(BuildError(id, -32603, "Internal error: " + ex2.Message));
		}
	}

	private object BuildInitializeResult(JsonElement parameters)
	{
		JsonElement value;
		string text = ((parameters.ValueKind == JsonValueKind.Object && parameters.TryGetProperty("protocolVersion", out value) && value.ValueKind == JsonValueKind.String) ? value.GetString() : null);
		string value2 = ((text != null && ((ReadOnlySpan<string>)SupportedProtocolVersions).Contains(text)) ? text : "2025-06-18");
		return new Dictionary<string, object>
		{
			["protocolVersion"] = value2,
			["capabilities"] = new Dictionary<string, object> { ["tools"] = new Dictionary<string, object> { ["listChanged"] = false } },
			["serverInfo"] = new Dictionary<string, object>
			{
				["name"] = "fufu-launcher",
				["title"] = "FufuLauncher MCP",
				["version"] = AppVersionHelper.FullVersion
			},
			["instructions"] = "FufuLauncher MCP endpoint. Only tools enabled in the launcher settings are listed and callable. Plugin configuration can only be read with get_plugin_config and changed with set_plugin_config for options that already exist; the config file must not be edited directly. Tools such as start_game, stop_game, switch_server and install_plugin change the user environment; confirm the user intent before calling them. The player data tools (get_gacha_records, get_gacha_overview, search_gacha_pools, get_gacha_pool_records, get_achievement_overview, get_achievement_categories, search_achievements) only read the launcher local wish history and achievement save; they never contact the game servers and never change the data."
		};
	}

	private object BuildToolList()
	{
		List<Dictionary<string, object>> value = (from definition in McpToolCatalog.All
			where _host.IsToolEnabled(definition.Id)
			select new Dictionary<string, object>
			{
				["name"] = definition.Id,
				["title"] = definition.TitleKey.GetLocalized(),
				["description"] = definition.Description,
				["inputSchema"] = JsonSerializer.Deserialize<JsonElement>(definition.InputSchemaJson, McpJson.Options)
			}).ToList();
		return new Dictionary<string, object> { ["tools"] = value };
	}

	private async Task<JsonElement?> CallToolAsync(JsonElement? id, JsonElement parameters, string remoteAddress, CancellationToken cancellationToken)
	{
		if (parameters.ValueKind != JsonValueKind.Object || !parameters.TryGetProperty("name", out var value) || value.ValueKind != JsonValueKind.String)
		{
			return BuildError(id, -32602, "Invalid params: missing tool name");
		}
		string text = value.GetString() ?? string.Empty;
		McpToolDefinition definition = McpToolCatalog.Find(text);
		if (definition == null)
		{
			_host.Audit.Record(McpAuditKind.ToolCall, remoteAddress, text, success: false, 0);
			return BuildError(id, -32602, "Unknown tool: " + text);
		}
		if (!_host.IsToolEnabled(definition.Id))
		{
			_host.Audit.Record(McpAuditKind.ToolCall, remoteAddress, definition.Id, success: false, 0);
			return BuildError(id, -32602, "Tool is disabled in the launcher settings: " + definition.Id);
		}
		JsonElement value2;
		JsonElement arguments = ((parameters.TryGetProperty("arguments", out value2) && value2.ValueKind == JsonValueKind.Object) ? value2.Clone() : JsonSerializer.SerializeToElement(new Dictionary<string, object>(), McpJson.Options));
		long startedAt = Environment.TickCount64;
		try
		{
			McpToolResult mcpToolResult = await _invoker.InvokeAsync(definition.Id, arguments, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			_host.Audit.Record(McpAuditKind.ToolCall, remoteAddress, definition.Id, !mcpToolResult.IsError, Elapsed(startedAt), mcpToolResult.IsError ? Truncate(mcpToolResult.Text, 300) : null);
			return BuildResult(id, BuildContent(mcpToolResult.Text, mcpToolResult.IsError));
		}
		catch (McpToolException ex)
		{
			_host.Audit.Record(McpAuditKind.ToolCall, remoteAddress, definition.Id, success: false, Elapsed(startedAt), Truncate(ex.Message, 300));
			return BuildResult(id, BuildContent(ex.Message, isError: true));
		}
		catch (OperationCanceledException)
		{
			_host.Audit.Record(McpAuditKind.ToolCall, remoteAddress, definition.Id, success: false, Elapsed(startedAt), "Cancelled");
			return BuildResult(id, BuildContent("Tool invocation was cancelled.", isError: true));
		}
		catch (Exception ex3)
		{
			_host.Audit.Record(McpAuditKind.ToolCall, remoteAddress, definition.Id, success: false, Elapsed(startedAt), Truncate(ex3.Message, 300));
			return BuildResult(id, BuildContent("Tool execution failed: " + ex3.Message, isError: true));
		}
	}

	private static int Elapsed(long startedAt)
	{
		return (int)Math.Clamp(Environment.TickCount64 - startedAt, 0L, 2147483647L);
	}

	private static string? Truncate(string? text, int maxLength)
	{
		if (string.IsNullOrEmpty(text) || text.Length <= maxLength)
		{
			return text;
		}
		return text.Substring(0, maxLength);
	}

	private static object BuildContent(string text, bool isError)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary["content"] = new Dictionary<string, object>[1]
		{
			new Dictionary<string, object>
			{
				["type"] = "text",
				["text"] = text
			}
		};
		dictionary["isError"] = isError;
		return dictionary;
	}

	private static JsonElement BuildResult(JsonElement? id, object result)
	{
		object value = (id.HasValue ? ((object)id.Value) : null);
		return McpJson.ToElement(new Dictionary<string, object>
		{
			["jsonrpc"] = "2.0",
			["id"] = value,
			["result"] = result
		});
	}

	private static JsonElement BuildError(JsonElement? id, int code, string message)
	{
		object value = (id.HasValue ? ((object)id.Value) : null);
		return McpJson.ToElement(new Dictionary<string, object>
		{
			["jsonrpc"] = "2.0",
			["id"] = value,
			["error"] = new Dictionary<string, object>
			{
				["code"] = code,
				["message"] = message
			}
		});
	}

	private static string PlainError(int code, string message)
	{
		return McpJson.Serialize(new Dictionary<string, object>
		{
			["jsonrpc"] = "2.0",
			["id"] = null,
			["error"] = new Dictionary<string, object>
			{
				["code"] = code,
				["message"] = message
			}
		});
	}

	private static string? ExtractToken(McpHttpRequest request)
	{
		string text = request.Header("Authorization");
		if (!string.IsNullOrWhiteSpace(text))
		{
			if (!text.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
			{
				return text.Trim();
			}
			return text.Substring(7).Trim();
		}
		string text2 = request.Header("X-Mcp-Token");
		if (!string.IsNullOrWhiteSpace(text2))
		{
			return text2.Trim();
		}
		return request.QueryValue("token");
	}

	private void PruneSessions()
	{
		if (_sessions.Count <= 64)
		{
			return;
		}
		DateTimeOffset value = DateTimeOffset.UtcNow;
		DateTimeOffset dateTimeOffset = value.AddHours(-2.0);
		foreach (KeyValuePair<string, DateTimeOffset> session in _sessions)
		{
			if (session.Value < dateTimeOffset)
			{
				_sessions.TryRemove(session.Key, out value);
			}
		}
	}
}
