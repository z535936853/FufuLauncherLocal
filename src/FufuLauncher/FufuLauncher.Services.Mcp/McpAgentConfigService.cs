using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization.Metadata;
using YamlDotNet.Core;
using YamlDotNet.RepresentationModel;

namespace FufuLauncher.Services.Mcp;

public sealed class McpAgentConfigService
{
	private sealed record TomlScanResult(bool FoundFufuEntry, string? FoundUrl, string? FoundAuth, HashSet<int> SkippedLineIndices);

	public const string ServerName = "fufu-launcher";

	public const string DefaultDshProfile = "web";

	private const string DshPluginId = "mcp-fufu-launcher";

	private const string DshPluginPackage = "@deepseek-ai/dsh-mcp-client";

	private static readonly UTF8Encoding Utf8NoBom = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);

	private static readonly JsonSerializerOptions JsonWriteOptions = new JsonSerializerOptions
	{
		WriteIndented = true,
		Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
		TypeInfoResolver = new DefaultJsonTypeInfoResolver()
	};

	private static readonly JsonDocumentOptions JsonReadOptions = new JsonDocumentOptions
	{
		AllowTrailingCommas = true,
		CommentHandling = JsonCommentHandling.Skip
	};

	private static readonly JsonDocumentOptions StrictJsonReadOptions = new JsonDocumentOptions
	{
		AllowTrailingCommas = false,
		CommentHandling = JsonCommentHandling.Disallow
	};

	private readonly string _userProfileDir;

	private readonly string _appDataDir;

	private readonly Func<string, string?> _getEnvironmentVariable;

	public static IReadOnlyList<McpAgentDescriptor> Agents { get; } = new global::_003C_003Ez__ReadOnlyArray<McpAgentDescriptor>(new McpAgentDescriptor[6]
	{
		new McpAgentDescriptor(McpAgentId.Antigravity, "Antigravity", McpConfigFormat.Json, SupportsDshProfile: false, null),
		new McpAgentDescriptor(McpAgentId.ClaudeCode, "Claude Code", McpConfigFormat.Json, SupportsDshProfile: false, null),
		new McpAgentDescriptor(McpAgentId.Codex, "OpenAI Codex", McpConfigFormat.Toml, SupportsDshProfile: false, null),
		new McpAgentDescriptor(McpAgentId.ClaudeDesktop, "Claude Desktop", McpConfigFormat.Json, SupportsDshProfile: false, "Mcp_ClientNote_ClaudeDesktop"),
		new McpAgentDescriptor(McpAgentId.DeepSeekHarness, "DeepSeek Harness (cordis.patch.yml)", McpConfigFormat.CordisYaml, SupportsDshProfile: true, "Mcp_ClientNote_DshCordis"),
		new McpAgentDescriptor(McpAgentId.DeepSeekHarnessMcpCenter, "DeepSeek Harness (mcp-center.json)", McpConfigFormat.Json, SupportsDshProfile: false, null)
	});

	public McpAgentConfigService()
		: this(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), Environment.GetEnvironmentVariable)
	{
	}

	public McpAgentConfigService(string userProfileDir, string appDataDir, Func<string, string?>? getEnvironmentVariable = null)
	{
		_userProfileDir = userProfileDir;
		_appDataDir = appDataDir;
		_getEnvironmentVariable = getEnvironmentVariable ?? new Func<string, string>(Environment.GetEnvironmentVariable);
	}

	public static McpAgentDescriptor GetDescriptor(McpAgentId agentId)
	{
		return Agents.First((McpAgentDescriptor agent) => agent.Id == agentId);
	}

	public IReadOnlyList<string> DiscoverDshProfiles()
	{
		string path = Path.Combine(ResolveDshHome(), "profiles");
		List<string> list = new List<string>();
		try
		{
			if (Directory.Exists(path))
			{
				string[] directories = Directory.GetDirectories(path);
				for (int i = 0; i < directories.Length; i++)
				{
					string fileName = Path.GetFileName(directories[i]);
					if (!string.IsNullOrWhiteSpace(fileName))
					{
						list.Add(fileName);
					}
				}
				list.Sort(StringComparer.OrdinalIgnoreCase);
			}
		}
		catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException) ? 1 : 0) != 0)
		{
		}
		if (list.Count == 0)
		{
			list.Add("web");
		}
		return list;
	}

	public string ResolveConfigPath(McpAgentId agentId, string? dshProfile = null)
	{
		return agentId switch
		{
			McpAgentId.Antigravity => Path.Combine(_userProfileDir, ".gemini", "config", "mcp_config.json"), 
			McpAgentId.ClaudeCode => Path.Combine(ResolveClaudeConfigDir(), ".claude.json"), 
			McpAgentId.Codex => Path.Combine(ResolveCodexHome(), "config.toml"), 
			McpAgentId.ClaudeDesktop => Path.Combine(_appDataDir, "Claude", "claude_desktop_config.json"), 
			McpAgentId.DeepSeekHarness => Path.Combine(ResolveDshHome(), "profiles", SanitizeProfileName(dshProfile), "cordis.patch.yml"), 
			McpAgentId.DeepSeekHarnessMcpCenter => Path.Combine(_userProfileDir, ".dsh", "mcp-center.json"), 
			_ => throw new ArgumentOutOfRangeException("agentId", agentId, null), 
		};
	}

	public string BuildSnippet(McpAgentId agentId, string endpointUrl, string? bearerToken)
	{
		string bearerToken2 = NormalizeToken(bearerToken);
		return agentId switch
		{
			McpAgentId.Codex => BuildCodexTomlBlock(endpointUrl, bearerToken2, "\n"), 
			McpAgentId.DeepSeekHarness => SerializeCordisYamlStream(new YamlStream(new YamlDocument(new YamlSequenceNode(BuildCordisPatchBlock(endpointUrl, bearerToken2))))), 
			McpAgentId.DeepSeekHarnessMcpCenter => MergeMcpCenterJsonContent(null, endpointUrl, bearerToken2), 
			_ => MergeJsonMapContent(null, "mcpServers", BuildJsonServerEntry(agentId, endpointUrl, bearerToken2)), 
		};
	}

	public McpAgentInspection Inspect(McpAgentId agentId, string endpointUrl, string? bearerToken, string? dshProfile = null)
	{
		string text = ResolveConfigPath(agentId, dshProfile);
		if (!File.Exists(text))
		{
			return new McpAgentInspection(McpAgentInstallState.FileMissing, text);
		}
		string content;
		try
		{
			content = File.ReadAllText(text, Encoding.UTF8);
		}
		catch (Exception ex)
		{
			return new McpAgentInspection(McpAgentInstallState.InvalidFile, text, ex.Message);
		}
		string bearerToken2 = NormalizeToken(bearerToken);
		try
		{
			return new McpAgentInspection(agentId switch
			{
				McpAgentId.Codex => InspectTomlState(content, endpointUrl, bearerToken2), 
				McpAgentId.DeepSeekHarness => InspectCordisYamlState(content, endpointUrl, bearerToken2), 
				McpAgentId.DeepSeekHarnessMcpCenter => InspectMcpCenterJsonState(content, endpointUrl, bearerToken2), 
				_ => InspectJsonMapState(content, "mcpServers", BuildJsonServerEntry(agentId, endpointUrl, bearerToken2)), 
			}, text);
		}
		catch (Exception ex2)
		{
			return new McpAgentInspection(McpAgentInstallState.InvalidFile, text, ex2.Message);
		}
	}

	public McpAgentInstallResult InstallOrUpdate(McpAgentId agentId, string endpointUrl, string? bearerToken, string? dshProfile = null)
	{
		string text = string.Empty;
		try
		{
			text = ResolveConfigPath(agentId, dshProfile);
			string text2 = (File.Exists(text) ? File.ReadAllText(text, Encoding.UTF8) : null);
			for (int i = 0; i < 2; i++)
			{
				string content = MergeContent(agentId, text2, endpointUrl, bearerToken);
				string text3 = (File.Exists(text) ? File.ReadAllText(text, Encoding.UTF8) : null);
				if (!string.Equals(text3, text2, StringComparison.Ordinal))
				{
					if (i == 0)
					{
						text2 = text3;
						continue;
					}
					throw new IOException("Configuration file changed concurrently while saving.");
				}
				WriteFileAtomically(text, content, text2 != null);
				return new McpAgentInstallResult(Succeeded: true, text);
			}
			throw new IOException("Configuration file changed concurrently while saving.");
		}
		catch (Exception ex)
		{
			return new McpAgentInstallResult(Succeeded: false, text, ex.Message);
		}
	}

	internal static string MergeContent(McpAgentId agentId, string? existingContent, string endpointUrl, string? bearerToken)
	{
		string bearerToken2 = NormalizeToken(bearerToken);
		return agentId switch
		{
			McpAgentId.Codex => MergeCodexTomlContent(existingContent, endpointUrl, bearerToken2), 
			McpAgentId.DeepSeekHarness => MergeCordisYamlContent(existingContent, endpointUrl, bearerToken2), 
			McpAgentId.DeepSeekHarnessMcpCenter => MergeMcpCenterJsonContent(existingContent, endpointUrl, bearerToken2), 
			_ => MergeJsonMapContent(existingContent, "mcpServers", BuildJsonServerEntry(agentId, endpointUrl, bearerToken2)), 
		};
	}

	private string ResolveClaudeConfigDir()
	{
		return ResolveDirectoryOverride("CLAUDE_CONFIG_DIR") ?? _userProfileDir;
	}

	private string ResolveCodexHome()
	{
		return ResolveDirectoryOverride("CODEX_HOME") ?? Path.Combine(_userProfileDir, ".codex");
	}

	private string ResolveDshHome()
	{
		return ResolveDirectoryOverride("DSH_HOME") ?? Path.Combine(_userProfileDir, ".dsh");
	}

	private string? ResolveDirectoryOverride(string variableName)
	{
		string text = _getEnvironmentVariable(variableName);
		if (string.IsNullOrWhiteSpace(text))
		{
			return null;
		}
		return Path.GetFullPath(text.Trim());
	}

	private static string SanitizeProfileName(string? profile)
	{
		if (string.IsNullOrWhiteSpace(profile))
		{
			return "web";
		}
		string text = profile.Trim();
		bool flag = ((text == "." || text == "..") ? true : false);
		if (flag || text.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 || text.Contains(Path.DirectorySeparatorChar) || text.Contains(Path.AltDirectorySeparatorChar))
		{
			throw new ArgumentException("Invalid DeepSeek Harness profile name: '" + profile + "'.");
		}
		return text;
	}

	private static string? NormalizeToken(string? bearerToken)
	{
		if (!string.IsNullOrWhiteSpace(bearerToken))
		{
			return bearerToken.Trim();
		}
		return null;
	}

	private static JsonObject BuildJsonServerEntry(McpAgentId agentId, string endpointUrl, string? bearerToken)
	{
		JsonObject jsonObject = new JsonObject();
		switch (agentId)
		{
		case McpAgentId.Antigravity:
			jsonObject["url"] = endpointUrl;
			AddHeadersIfNeeded(jsonObject, bearerToken);
			break;
		case McpAgentId.ClaudeCode:
			jsonObject["type"] = "http";
			jsonObject["url"] = endpointUrl;
			AddHeadersIfNeeded(jsonObject, bearerToken);
			break;
		case McpAgentId.ClaudeDesktop:
		{
			jsonObject["command"] = "npx";
			_003C_003Ey__InlineArray3<JsonNode> buffer = default(_003C_003Ey__InlineArray3<JsonNode>);
			global::_003CPrivateImplementationDetails_003E.InlineArrayElementRef<_003C_003Ey__InlineArray3<JsonNode>, JsonNode>(ref buffer, 0) = "-y";
			global::_003CPrivateImplementationDetails_003E.InlineArrayElementRef<_003C_003Ey__InlineArray3<JsonNode>, JsonNode>(ref buffer, 1) = "mcp-remote";
			global::_003CPrivateImplementationDetails_003E.InlineArrayElementRef<_003C_003Ey__InlineArray3<JsonNode>, JsonNode>(ref buffer, 2) = endpointUrl;
			JsonArray jsonArray = new JsonArray(global::_003CPrivateImplementationDetails_003E.InlineArrayAsReadOnlySpan<_003C_003Ey__InlineArray3<JsonNode>, JsonNode>(in buffer, 3));
			if (endpointUrl.StartsWith("http://", StringComparison.OrdinalIgnoreCase))
			{
				jsonArray.Add((JsonNode?)"--allow-http");
			}
			if (bearerToken != null)
			{
				jsonArray.Add((JsonNode?)"--header");
				jsonArray.Add((JsonNode?)("Authorization: Bearer " + bearerToken));
			}
			jsonObject["args"] = jsonArray;
			break;
		}
		default:
			throw new ArgumentOutOfRangeException("agentId", agentId, null);
		}
		return jsonObject;
	}

	private static void AddHeadersIfNeeded(JsonObject entry, string? bearerToken)
	{
		if (bearerToken != null)
		{
			entry["headers"] = new JsonObject { ["Authorization"] = "Bearer " + bearerToken };
		}
	}

	private static McpAgentInstallState InspectJsonMapState(string content, string mapKey, JsonObject expectedEntry)
	{
		if (!ParseJsonRoot(content).TryGetPropertyValue(mapKey, out JsonNode jsonNode) || jsonNode == null)
		{
			return McpAgentInstallState.NotConfigured;
		}
		if (!((jsonNode as JsonObject) ?? throw new InvalidDataException("Expected '" + mapKey + "' to be a JSON object.")).TryGetPropertyValue("fufu-launcher", out JsonNode jsonNode2) || jsonNode2 == null)
		{
			return McpAgentInstallState.NotConfigured;
		}
		if (!JsonNode.DeepEquals(jsonNode2, expectedEntry))
		{
			return McpAgentInstallState.NeedsUpdate;
		}
		return McpAgentInstallState.Configured;
	}

	private static string MergeJsonMapContent(string? existingContent, string mapKey, JsonObject entry)
	{
		JsonObject jsonObject = (string.IsNullOrWhiteSpace(existingContent) ? new JsonObject() : ParseJsonRoot(existingContent));
		JsonObject jsonObject2;
		if (!jsonObject.TryGetPropertyValue(mapKey, out JsonNode jsonNode) || jsonNode == null)
		{
			jsonObject2 = (JsonObject)(jsonObject[mapKey] = new JsonObject());
		}
		else
		{
			if (!(jsonNode is JsonObject jsonObject3))
			{
				throw new InvalidDataException("Expected '" + mapKey + "' to be a JSON object.");
			}
			jsonObject2 = jsonObject3;
		}
		jsonObject2["fufu-launcher"] = entry;
		return SerializeJsonRoot(jsonObject, existingContent);
	}

	private static McpAgentInstallState InspectMcpCenterJsonState(string content, string endpointUrl, string? bearerToken)
	{
		if (!ParseJsonRoot(content, strict: true).TryGetPropertyValue("servers", out JsonNode jsonNode) || jsonNode == null)
		{
			return McpAgentInstallState.NotConfigured;
		}
		int index;
		JsonObject jsonObject = FindMcpCenterEntry((jsonNode as JsonArray) ?? throw new InvalidDataException("Expected 'servers' to be a JSON array."), out index);
		if (jsonObject == null)
		{
			return McpAgentInstallState.NotConfigured;
		}
		string existingId = jsonObject["id"]?.GetValue<string>();
		bool enabled = jsonObject["enabled"]?.GetValue<bool?>() ?? true;
		JsonObject node = BuildMcpCenterServerEntry(endpointUrl, bearerToken, existingId, enabled);
		if (!JsonNode.DeepEquals(jsonObject, node))
		{
			return McpAgentInstallState.NeedsUpdate;
		}
		return McpAgentInstallState.Configured;
	}

	private static string MergeMcpCenterJsonContent(string? existingContent, string endpointUrl, string? bearerToken)
	{
		JsonObject jsonObject = (string.IsNullOrWhiteSpace(existingContent) ? new JsonObject() : ParseJsonRoot(existingContent, strict: true));
		JsonArray jsonArray;
		if (!jsonObject.TryGetPropertyValue("servers", out JsonNode jsonNode) || jsonNode == null)
		{
			jsonArray = (JsonArray)(jsonObject["servers"] = new JsonArray());
		}
		else
		{
			if (!(jsonNode is JsonArray jsonArray2))
			{
				throw new InvalidDataException("Expected 'servers' to be a JSON array.");
			}
			jsonArray = jsonArray2;
		}
		int index;
		JsonObject? jsonObject2 = FindMcpCenterEntry(jsonArray, out index);
		string existingId = jsonObject2?["id"]?.GetValue<string>();
		bool enabled = jsonObject2?["enabled"]?.GetValue<bool?>() ?? true;
		JsonObject jsonObject3 = BuildMcpCenterServerEntry(endpointUrl, bearerToken, existingId, enabled);
		if (index >= 0)
		{
			jsonArray[index] = jsonObject3;
		}
		else
		{
			jsonArray.Add((JsonNode?)jsonObject3);
		}
		return SerializeJsonRoot(jsonObject, existingContent);
	}

	private static JsonObject? FindMcpCenterEntry(JsonArray servers, out int index)
	{
		for (int i = 0; i < servers.Count; i++)
		{
			if (servers[i] is JsonObject jsonObject)
			{
				string a = jsonObject["id"]?.GetValue<string>();
				string a2 = jsonObject["name"]?.GetValue<string>();
				if (string.Equals(a, "fufu-launcher", StringComparison.Ordinal) || string.Equals(a2, "fufu-launcher", StringComparison.Ordinal))
				{
					index = i;
					return jsonObject;
				}
			}
		}
		index = -1;
		return null;
	}

	private static JsonObject BuildMcpCenterServerEntry(string endpointUrl, string? bearerToken, string? existingId = null, bool enabled = true)
	{
		JsonObject jsonObject = new JsonObject
		{
			["id"] = (string.IsNullOrWhiteSpace(existingId) ? "fufu-launcher" : existingId),
			["name"] = "fufu-launcher",
			["type"] = "http",
			["url"] = endpointUrl,
			["authMode"] = ((bearerToken != null) ? "bearer" : "none")
		};
		if (bearerToken != null)
		{
			jsonObject["token"] = bearerToken;
		}
		jsonObject["enabled"] = enabled;
		return jsonObject;
	}

	private static string SerializeJsonRoot(JsonObject root, string? existingContent)
	{
		string text = DetectNewline(existingContent, "\n");
		return NormalizeNewline(root.ToJsonString(JsonWriteOptions), text) + text;
	}

	private static JsonObject ParseJsonRoot(string content, bool strict = false)
	{
		if (string.IsNullOrWhiteSpace(content))
		{
			return new JsonObject();
		}
		JsonDocumentOptions documentOptions = (strict ? StrictJsonReadOptions : JsonReadOptions);
		return (JsonNode.Parse(content, null, documentOptions) as JsonObject) ?? throw new InvalidDataException("Configuration root must be a JSON object.");
	}

	private static McpAgentInstallState InspectTomlState(string content, string endpointUrl, string? bearerToken)
	{
		TomlScanResult tomlScanResult = ScanToml(content);
		if (!tomlScanResult.FoundFufuEntry)
		{
			return McpAgentInstallState.NotConfigured;
		}
		bool num = string.Equals(tomlScanResult.FoundUrl, endpointUrl, StringComparison.Ordinal);
		bool flag = ((bearerToken == null) ? (tomlScanResult.FoundAuth == null) : string.Equals(tomlScanResult.FoundAuth, "Bearer " + bearerToken, StringComparison.Ordinal));
		if (!(num && flag))
		{
			return McpAgentInstallState.NeedsUpdate;
		}
		return McpAgentInstallState.Configured;
	}

	private static string MergeCodexTomlContent(string? existingContent, string endpointUrl, string? bearerToken)
	{
		string text = DetectNewline(existingContent, "\n");
		List<string> list = new List<string>();
		if (!string.IsNullOrWhiteSpace(existingContent))
		{
			TomlScanResult tomlScanResult = ScanToml(existingContent);
			string[] array = SplitLines(existingContent);
			for (int i = 0; i < array.Length; i++)
			{
				if (!tomlScanResult.SkippedLineIndices.Contains(i))
				{
					list.Add(array[i]);
				}
			}
		}
		while (list.Count > 0)
		{
			if (!string.IsNullOrWhiteSpace(list[list.Count - 1]))
			{
				break;
			}
			list.RemoveAt(list.Count - 1);
		}
		string text2 = BuildCodexTomlBlock(endpointUrl, bearerToken, text);
		string obj = ((list.Count == 0) ? text2 : (string.Join(text, list) + text + text + text2));
		ScanToml(obj);
		return obj;
	}

	private static TomlScanResult ScanToml(string content)
	{
		HashSet<int> hashSet = new HashSet<int>();
		HashSet<string> hashSet2 = new HashSet<string>(StringComparer.Ordinal);
		HashSet<string> hashSet3 = new HashSet<string>(StringComparer.Ordinal);
		List<string> list = new List<string>();
		bool flag = false;
		bool flag2 = false;
		string multilineQuote = null;
		int bracketDepth = 0;
		int braceDepth = 0;
		bool foundFufuEntry = false;
		string foundUrl = null;
		string foundAuth = null;
		string[] array = SplitLines(content);
		for (int i = 0; i < array.Length; i++)
		{
			string line = array[i];
			if (multilineQuote != null || bracketDepth > 0 || braceDepth > 0)
			{
				if (flag || flag2)
				{
					hashSet.Add(i);
				}
				if (!UpdateTomlDelimiters(line, ref multilineQuote, ref bracketDepth, ref braceDepth))
				{
					throw new InvalidDataException($"Malformed TOML string at line {i + 1}.");
				}
				if (multilineQuote == null && bracketDepth == 0 && braceDepth == 0)
				{
					flag2 = false;
				}
				continue;
			}
			string text = StripTomlComment(line).Trim();
			if (string.IsNullOrEmpty(text))
			{
				continue;
			}
			if (text.StartsWith('['))
			{
				if (!TryParseTomlTableHeader(text, out List<string> segments, out bool isArray))
				{
					throw new InvalidDataException($"Malformed TOML table header at line {i + 1}.");
				}
				string text2 = string.Join('\0', segments);
				if (isArray)
				{
					if (hashSet2.Contains(text2))
					{
						throw new InvalidDataException($"Conflicting TOML array header at line {i + 1}.");
					}
					hashSet3.Add(text2);
					string subtablePrefix = text2 + "\0";
					hashSet2.RemoveWhere((string existingKey) => existingKey.StartsWith(subtablePrefix, StringComparison.Ordinal));
				}
				else if (hashSet3.Contains(text2) || !hashSet2.Add(text2))
				{
					throw new InvalidDataException($"Duplicate TOML table header at line {i + 1}.");
				}
				list = segments;
				flag = !isArray && IsFufuTomlSection(segments);
				if (flag)
				{
					hashSet.Add(i);
					foundFufuEntry = true;
				}
				continue;
			}
			if (!TryParseTomlAssignmentLine(text, out List<string> keySegments, out string rawValue))
			{
				throw new InvalidDataException($"Malformed TOML assignment at line {i + 1}.");
			}
			if (!UpdateTomlDelimiters(rawValue, ref multilineQuote, ref bracketDepth, ref braceDepth))
			{
				throw new InvalidDataException($"Malformed TOML value at line {i + 1}.");
			}
			List<string> list2 = new List<string>(list.Count + keySegments.Count);
			list2.AddRange(list);
			list2.AddRange(keySegments);
			if (list2.Count == 1 && string.Equals(list2[0], "mcp_servers", StringComparison.Ordinal) && rawValue.TrimStart().StartsWith('{'))
			{
				throw new InvalidDataException("Inline 'mcp_servers' tables are not supported.");
			}
			if (!flag && !IsFufuTomlSection(list2))
			{
				continue;
			}
			hashSet.Add(i);
			flag2 = !flag && (multilineQuote != null || bracketDepth > 0 || braceDepth > 0);
			foundFufuEntry = true;
			if (TryDecodeTomlScalarString(rawValue, out string value))
			{
				if (list2.Count == 3 && string.Equals(list2[2], "url", StringComparison.Ordinal))
				{
					foundUrl = value;
				}
				else if (list2.Count == 4 && string.Equals(list2[2], "http_headers", StringComparison.Ordinal) && string.Equals(list2[3], "Authorization", StringComparison.OrdinalIgnoreCase))
				{
					foundAuth = value;
				}
			}
			else if (list2.Count == 3 && string.Equals(list2[2], "http_headers", StringComparison.Ordinal) && rawValue.TrimStart().StartsWith('{'))
			{
				foundAuth = ExtractAuthorizationFromInlineTomlTable(rawValue) ?? string.Empty;
			}
		}
		if (multilineQuote != null || bracketDepth != 0 || braceDepth != 0)
		{
			throw new InvalidDataException("Malformed TOML: unclosed multiline string, array, or inline table.");
		}
		return new TomlScanResult(foundFufuEntry, foundUrl, foundAuth, hashSet);
	}

	private static string? ExtractAuthorizationFromInlineTomlTable(string rawValue)
	{
		string text = rawValue.Trim();
		if (!text.StartsWith('{') || !text.EndsWith('}'))
		{
			return null;
		}
		string text2 = text;
		foreach (string item in SplitTopLevelTomlCommas(text2.Substring(1, text2.Length - 1 - 1)))
		{
			if (TryParseTomlAssignmentLine(item.Trim(), out List<string> keySegments, out string rawValue2) && keySegments.Count == 1 && string.Equals(keySegments[0], "Authorization", StringComparison.OrdinalIgnoreCase) && TryDecodeTomlScalarString(rawValue2, out string value))
			{
				return value;
			}
		}
		return null;
	}

	private static IEnumerable<string> SplitTopLevelTomlCommas(string text)
	{
		int num = 0;
		char? quote = null;
		int depth = 0;
		for (int i = 0; i < text.Length; i++)
		{
			char c = text[i];
			if (quote.HasValue)
			{
				if (quote == '"' && c == '\\')
				{
					i++;
				}
				else if (c == quote)
				{
					quote = null;
				}
			}
			else if ((c == '"' || c == '\'') ? true : false)
			{
				quote = c;
			}
			else if ((c == '[' || c == '{') ? true : false)
			{
				depth++;
			}
			else if ((c == ']' || c == '}') ? true : false)
			{
				depth--;
			}
			else if (c == ',' && depth == 0)
			{
				int num2 = num;
				yield return text.Substring(num2, i - num2);
				num = i + 1;
			}
		}
		if (num <= text.Length)
		{
			yield return text.Substring(num);
		}
	}

	private static string BuildCodexTomlBlock(string endpointUrl, string? bearerToken, string newline)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("[mcp_servers.").Append("fufu-launcher").Append(']')
			.Append(newline);
		stringBuilder.Append("url = ").Append(FormatTomlBasicString(endpointUrl)).Append(newline);
		if (bearerToken != null)
		{
			stringBuilder.Append(newline);
			stringBuilder.Append("[mcp_servers.").Append("fufu-launcher").Append(".http_headers]")
				.Append(newline);
			stringBuilder.Append("Authorization = ").Append(FormatTomlBasicString("Bearer " + bearerToken)).Append(newline);
		}
		return stringBuilder.ToString();
	}

	private static bool IsFufuTomlSection(IReadOnlyList<string> segments)
	{
		if (segments.Count >= 2 && string.Equals(segments[0], "mcp_servers", StringComparison.Ordinal))
		{
			return string.Equals(segments[1], "fufu-launcher", StringComparison.Ordinal);
		}
		return false;
	}

	private static bool TryParseTomlTableHeader(string strippedLine, out List<string> segments, out bool isArray)
	{
		segments = new List<string>();
		isArray = false;
		if (!strippedLine.StartsWith('['))
		{
			return false;
		}
		string keyText;
		if (strippedLine.StartsWith("[[", StringComparison.Ordinal))
		{
			if (!strippedLine.EndsWith("]]", StringComparison.Ordinal) || strippedLine.Length < 4)
			{
				return false;
			}
			isArray = true;
			string text = strippedLine;
			keyText = text.Substring(2, text.Length - 2 - 2).Trim();
		}
		else
		{
			if (!strippedLine.EndsWith(']') || strippedLine.Length < 2)
			{
				return false;
			}
			string text = strippedLine;
			keyText = text.Substring(1, text.Length - 1 - 1).Trim();
		}
		return TryParseTomlKeyPath(keyText, out segments);
	}

	private static bool TryParseTomlAssignmentLine(string strippedLine, out List<string> keySegments, out string rawValue)
	{
		keySegments = new List<string>();
		rawValue = string.Empty;
		int num = FindUnquotedEquals(strippedLine);
		if (num <= 0)
		{
			return false;
		}
		string keyText = strippedLine.Substring(0, num).Trim();
		rawValue = strippedLine.Substring(num + 1).Trim();
		if (string.IsNullOrEmpty(rawValue))
		{
			return false;
		}
		return TryParseTomlKeyPath(keyText, out keySegments);
	}

	private static int FindUnquotedEquals(string line)
	{
		char? c = null;
		for (int i = 0; i < line.Length; i++)
		{
			char c2 = line[i];
			if (!c.HasValue)
			{
				bool flag;
				switch (c2)
				{
				case '=':
					return i;
				case '"':
				case '\'':
					flag = true;
					break;
				default:
					flag = false;
					break;
				}
				if (flag)
				{
					c = c2;
				}
			}
			else if (c == '"' && c2 == '\\')
			{
				i++;
			}
			else if (c2 == c)
			{
				c = null;
			}
		}
		return -1;
	}

	private static bool TryParseTomlKeyPath(string keyText, out List<string> segments)
	{
		segments = new List<string>();
		if (string.IsNullOrWhiteSpace(keyText))
		{
			return false;
		}
		int i = 0;
		while (i < keyText.Length)
		{
			for (; i < keyText.Length && char.IsWhiteSpace(keyText[i]); i++)
			{
			}
			if (i >= keyText.Length)
			{
				return false;
			}
			char c = keyText[i];
			if ((c == '"' || c == '\'') ? true : false)
			{
				char c2 = keyText[i++];
				StringBuilder stringBuilder = new StringBuilder();
				bool flag = false;
				while (i < keyText.Length)
				{
					char c3 = keyText[i++];
					if (c2 == '"' && c3 == '\\' && i < keyText.Length)
					{
						stringBuilder.Append(UnescapeTomlChar(keyText[i++]));
						continue;
					}
					if (c3 == c2)
					{
						flag = true;
						break;
					}
					stringBuilder.Append(c3);
				}
				if (!flag)
				{
					return false;
				}
				segments.Add(stringBuilder.ToString());
			}
			else
			{
				int num = i;
				for (; i < keyText.Length && IsTomlBareKeyChar(keyText[i]); i++)
				{
				}
				if (i == num)
				{
					return false;
				}
				List<string> obj = segments;
				int num2 = num;
				obj.Add(keyText.Substring(num2, i - num2));
			}
			for (; i < keyText.Length && char.IsWhiteSpace(keyText[i]); i++)
			{
			}
			if (i < keyText.Length)
			{
				if (keyText[i] != '.')
				{
					return false;
				}
				i++;
				if (i >= keyText.Length)
				{
					return false;
				}
			}
		}
		return segments.Count > 0;
	}

	private static bool IsTomlBareKeyChar(char ch)
	{
		bool flag = char.IsAsciiLetterOrDigit(ch);
		if (!flag)
		{
			bool flag2 = ((ch == '-' || ch == '_') ? true : false);
			flag = flag2;
		}
		return flag;
	}

	private static bool TryDecodeTomlScalarString(string rawValue, out string? value)
	{
		value = null;
		if (rawValue.Length >= 2 && rawValue[0] == '"')
		{
			if (rawValue[rawValue.Length - 1] == '"' && !rawValue.StartsWith("\"\"\"", StringComparison.Ordinal))
			{
				StringBuilder stringBuilder = new StringBuilder();
				for (int i = 1; i < rawValue.Length - 1; i++)
				{
					char c = rawValue[i];
					if (c == '\\' && i + 1 < rawValue.Length - 1)
					{
						stringBuilder.Append(UnescapeTomlChar(rawValue[++i]));
					}
					else
					{
						stringBuilder.Append(c);
					}
				}
				value = stringBuilder.ToString();
				return true;
			}
		}
		if (rawValue.Length >= 2 && rawValue[0] == '\'')
		{
			if (rawValue[rawValue.Length - 1] == '\'' && !rawValue.StartsWith("'''", StringComparison.Ordinal))
			{
				value = rawValue.Substring(1, rawValue.Length - 1 - 1);
				return true;
			}
		}
		return false;
	}

	private static string StripTomlComment(string line)
	{
		char? c = null;
		for (int i = 0; i < line.Length; i++)
		{
			char c2 = line[i];
			if (!c.HasValue)
			{
				bool flag;
				switch (c2)
				{
				case '#':
					return line.Substring(0, i);
				case '"':
				case '\'':
					flag = true;
					break;
				default:
					flag = false;
					break;
				}
				if (flag)
				{
					c = c2;
				}
			}
			else if (c == '"' && c2 == '\\')
			{
				i++;
			}
			else if (c2 == c)
			{
				c = null;
			}
		}
		return line;
	}

	private static bool UpdateTomlDelimiters(string line, ref string? multilineQuote, ref int bracketDepth, ref int braceDepth)
	{
		int num = 0;
		while (num < line.Length)
		{
			if (multilineQuote != null)
			{
				if (multilineQuote == "\"\"\"" && line[num] == '\\')
				{
					num += 2;
				}
				else if (num <= line.Length - 3 && line.AsSpan(num, 3).SequenceEqual(multilineQuote.AsSpan()))
				{
					multilineQuote = null;
					num += 3;
				}
				else
				{
					num++;
				}
				continue;
			}
			if (num <= line.Length - 3 && line.AsSpan(num, 3).SequenceEqual("\"\"\"".AsSpan()))
			{
				multilineQuote = "\"\"\"";
				num += 3;
				continue;
			}
			if (num <= line.Length - 3 && line.AsSpan(num, 3).SequenceEqual("'''".AsSpan()))
			{
				multilineQuote = "'''";
				num += 3;
				continue;
			}
			char c = line[num];
			bool flag;
			switch (c)
			{
			case '#':
				return true;
			case '"':
			case '\'':
				flag = true;
				break;
			default:
				flag = false;
				break;
			}
			if (flag)
			{
				char c2 = c;
				num++;
				bool flag2 = false;
				while (num < line.Length)
				{
					if (c2 == '"' && line[num] == '\\')
					{
						num += 2;
						continue;
					}
					if (line[num] == c2)
					{
						flag2 = true;
						num++;
						break;
					}
					num++;
				}
				if (flag2)
				{
					continue;
				}
				return false;
			}
			switch (c)
			{
			case '[':
				bracketDepth++;
				break;
			case ']':
				bracketDepth--;
				if (bracketDepth < 0)
				{
					return false;
				}
				break;
			case '{':
				braceDepth++;
				break;
			case '}':
				braceDepth--;
				if (braceDepth < 0)
				{
					return false;
				}
				break;
			}
			num++;
		}
		return true;
	}

	private static string FormatTomlBasicString(string value)
	{
		StringBuilder stringBuilder = new StringBuilder(value.Length + 2);
		stringBuilder.Append('"');
		foreach (char c in value)
		{
			StringBuilder stringBuilder2 = stringBuilder;
			stringBuilder2.Append(c switch
			{
				'\\' => "\\\\", 
				'"' => "\\\"", 
				'\r' => "\\r", 
				'\n' => "\\n", 
				'\t' => "\\t", 
				_ => c, 
			});
		}
		stringBuilder.Append('"');
		return stringBuilder.ToString();
	}

	private static char UnescapeTomlChar(char escaped)
	{
		return escaped switch
		{
			'r' => '\r', 
			'n' => '\n', 
			't' => '\t', 
			'\\' => '\\', 
			'"' => '"', 
			_ => escaped, 
		};
	}

	private static McpAgentInstallState InspectCordisYamlState(string content, string endpointUrl, string? bearerToken)
	{
		if (string.IsNullOrWhiteSpace(content))
		{
			return McpAgentInstallState.NotConfigured;
		}
		YamlStream yamlStream = LoadCordisStream(content);
		if (yamlStream.Documents.Count == 0)
		{
			return McpAgentInstallState.NotConfigured;
		}
		YamlMappingNode yamlMappingNode = FindCordisPluginEntry((yamlStream.Documents[0].RootNode as YamlSequenceNode) ?? throw new InvalidDataException("Expected cordis.patch.yml root to be a YAML sequence."));
		if (yamlMappingNode == null)
		{
			return McpAgentInstallState.NotConfigured;
		}
		if (!TryGetMappingChild<YamlScalarNode>(yamlMappingNode, "name", out YamlScalarNode node) || !string.Equals(node.Value, "@deepseek-ai/dsh-mcp-client", StringComparison.Ordinal) || !TryGetMappingChild<YamlMappingNode>(yamlMappingNode, "config", out YamlMappingNode node2))
		{
			return McpAgentInstallState.NeedsUpdate;
		}
		YamlScalarNode node3;
		bool num = TryGetMappingChild<YamlScalarNode>(node2, "serverName", out node3) && string.Equals(node3.Value, "fufu-launcher", StringComparison.Ordinal);
		YamlScalarNode node4;
		bool flag = TryGetMappingChild<YamlScalarNode>(node2, "transport", out node4) && string.Equals(node4.Value, "streamable-http", StringComparison.Ordinal);
		YamlScalarNode node5;
		bool flag2 = TryGetMappingChild<YamlScalarNode>(node2, "url", out node5) && string.Equals(node5.Value, endpointUrl, StringComparison.Ordinal);
		string text = null;
		if (TryGetMappingChild<YamlMappingNode>(node2, "headers", out YamlMappingNode node6) && TryGetMappingChild<YamlScalarNode>(node6, "Authorization", out YamlScalarNode node7))
		{
			text = node7.Value;
		}
		bool flag3 = ((bearerToken == null) ? (text == null) : string.Equals(text, "Bearer " + bearerToken, StringComparison.Ordinal));
		if (!(num && flag && flag2 && flag3))
		{
			return McpAgentInstallState.NeedsUpdate;
		}
		return McpAgentInstallState.Configured;
	}

	private static string MergeCordisYamlContent(string? existingContent, string endpointUrl, string? bearerToken)
	{
		string newline = DetectNewline(existingContent, "\n");
		YamlStream yamlStream = (string.IsNullOrWhiteSpace(existingContent) ? new YamlStream() : LoadCordisStream(existingContent));
		YamlSequenceNode yamlSequenceNode;
		if (yamlStream.Documents.Count == 0)
		{
			yamlSequenceNode = new YamlSequenceNode();
			yamlStream.Add(new YamlDocument(yamlSequenceNode));
		}
		else
		{
			yamlSequenceNode = (yamlStream.Documents[0].RootNode as YamlSequenceNode) ?? throw new InvalidDataException("Expected cordis.patch.yml root to be a YAML sequence.");
		}
		YamlMappingNode yamlMappingNode = BuildCordisPluginEntry(endpointUrl, bearerToken);
		bool flag = false;
		foreach (YamlNode child in yamlSequenceNode.Children)
		{
			if (!(child is YamlMappingNode mapping) || !TryGetMappingChild<YamlSequenceNode>(mapping, "insert", out YamlSequenceNode node))
			{
				continue;
			}
			for (int i = 0; i < node.Children.Count; i++)
			{
				if (IsFufuCordisEntry(node.Children[i]))
				{
					node.Children[i] = yamlMappingNode;
					flag = true;
					break;
				}
			}
			if (flag)
			{
				break;
			}
		}
		if (!flag)
		{
			YamlSequenceNode yamlSequenceNode2 = null;
			foreach (YamlNode child2 in yamlSequenceNode.Children)
			{
				if (child2 is YamlMappingNode mapping2 && TryGetMappingChild<YamlSequenceNode>(mapping2, "insert", out YamlSequenceNode node2))
				{
					yamlSequenceNode2 = node2;
					break;
				}
			}
			if (yamlSequenceNode2 != null)
			{
				yamlSequenceNode2.Add(yamlMappingNode);
			}
			else
			{
				yamlSequenceNode.Add(BuildCordisPatchBlock(endpointUrl, bearerToken));
			}
		}
		return NormalizeNewline(SerializeCordisYamlStream(yamlStream), newline);
	}

	private static YamlStream LoadCordisStream(string content)
	{
		YamlStream yamlStream = new YamlStream();
		using StringReader input = new StringReader(content);
		yamlStream.Load(input);
		return yamlStream;
	}

	private static YamlMappingNode BuildCordisPatchBlock(string endpointUrl, string? bearerToken)
	{
		YamlMappingNode yamlMappingNode = new YamlMappingNode();
		yamlMappingNode.Add(new YamlScalarNode("insert"), new YamlSequenceNode(BuildCordisPluginEntry(endpointUrl, bearerToken)));
		return yamlMappingNode;
	}

	private static YamlMappingNode BuildCordisPluginEntry(string endpointUrl, string? bearerToken)
	{
		YamlMappingNode yamlMappingNode = new YamlMappingNode
		{
			{
				new YamlScalarNode("serverName"),
				new YamlScalarNode("fufu-launcher")
			},
			{
				new YamlScalarNode("transport"),
				new YamlScalarNode("streamable-http")
			},
			{
				new YamlScalarNode("url"),
				new YamlScalarNode(endpointUrl)
			}
		};
		if (bearerToken != null)
		{
			yamlMappingNode.Add(new YamlScalarNode("headers"), new YamlMappingNode { 
			{
				new YamlScalarNode("Authorization"),
				new YamlScalarNode("Bearer " + bearerToken)
			} });
		}
		return new YamlMappingNode
		{
			{
				new YamlScalarNode("id"),
				new YamlScalarNode("mcp-fufu-launcher")
			},
			{
				new YamlScalarNode("name"),
				new YamlScalarNode("@deepseek-ai/dsh-mcp-client")
				{
					Style = ScalarStyle.SingleQuoted
				}
			},
			{
				new YamlScalarNode("config"),
				yamlMappingNode
			}
		};
	}

	private static YamlMappingNode? FindCordisPluginEntry(YamlSequenceNode root)
	{
		foreach (YamlNode child in root.Children)
		{
			if (!(child is YamlMappingNode mapping) || !TryGetMappingChild<YamlSequenceNode>(mapping, "insert", out YamlSequenceNode node))
			{
				continue;
			}
			foreach (YamlNode child2 in node.Children)
			{
				if (IsFufuCordisEntry(child2))
				{
					return (YamlMappingNode)child2;
				}
			}
		}
		return null;
	}

	private static bool IsFufuCordisEntry(YamlNode node)
	{
		if (!(node is YamlMappingNode mapping))
		{
			return false;
		}
		if (TryGetMappingChild<YamlScalarNode>(mapping, "id", out YamlScalarNode node2) && string.Equals(node2.Value, "mcp-fufu-launcher", StringComparison.Ordinal))
		{
			return true;
		}
		if (TryGetMappingChild<YamlScalarNode>(mapping, "name", out YamlScalarNode node3) && string.Equals(node3.Value, "@deepseek-ai/dsh-mcp-client", StringComparison.Ordinal) && TryGetMappingChild<YamlMappingNode>(mapping, "config", out YamlMappingNode node4) && TryGetMappingChild<YamlScalarNode>(node4, "serverName", out YamlScalarNode node5))
		{
			return string.Equals(node5.Value, "fufu-launcher", StringComparison.Ordinal);
		}
		return false;
	}

	private static bool TryGetMappingChild<TNode>(YamlMappingNode mapping, string key, [NotNullWhen(true)] out TNode? node) where TNode : YamlNode
	{
		foreach (KeyValuePair<YamlNode, YamlNode> child in mapping.Children)
		{
			if (child.Key is YamlScalarNode yamlScalarNode && string.Equals(yamlScalarNode.Value, key, StringComparison.Ordinal) && child.Value is TNode val)
			{
				node = val;
				return true;
			}
		}
		node = null;
		return false;
	}

	private static string SerializeCordisYamlStream(YamlStream stream)
	{
		using StringWriter stringWriter = new StringWriter();
		stream.Save(stringWriter, assignAnchors: false);
		string text = stringWriter.ToString().Replace("\r\n", "\n");
		if (stream.Documents.Count <= 1)
		{
			if (text.EndsWith("\n...\n", StringComparison.Ordinal))
			{
				string text2 = text;
				text = text2.Substring(0, text2.Length - 4);
			}
			else if (text.EndsWith("...", StringComparison.Ordinal))
			{
				string text2 = text;
				text = text2.Substring(0, text2.Length - 3);
			}
		}
		return text.TrimEnd('\n') + "\n";
	}

	private static void WriteFileAtomically(string targetPath, string content, bool hadExistingFile)
	{
		string directoryName = Path.GetDirectoryName(targetPath);
		if (!string.IsNullOrEmpty(directoryName))
		{
			Directory.CreateDirectory(directoryName);
		}
		string text = Path.Combine(directoryName ?? ".", $".{Path.GetFileName(targetPath)}.{Guid.NewGuid():N}.tmp");
		try
		{
			File.WriteAllText(text, content, Utf8NoBom);
			if (hadExistingFile && File.Exists(targetPath))
			{
				File.Replace(text, targetPath, null, ignoreMetadataErrors: true);
			}
			else
			{
				File.Move(text, targetPath, overwrite: false);
			}
		}
		finally
		{
			if (File.Exists(text))
			{
				try
				{
					File.Delete(text);
				}
				catch
				{
				}
			}
		}
	}

	private static string[] SplitLines(string text)
	{
		return text.Replace("\r\n", "\n").Split('\n');
	}

	private static string DetectNewline(string? text, string fallback)
	{
		if (string.IsNullOrEmpty(text) || !text.Contains("\r\n", StringComparison.Ordinal))
		{
			return fallback;
		}
		return "\r\n";
	}

	private static string NormalizeNewline(string text, string newline)
	{
		if (!(newline == "\r\n"))
		{
			return text.Replace("\r\n", "\n");
		}
		return text.Replace("\r\n", "\n").Replace("\n", "\r\n");
	}
}
