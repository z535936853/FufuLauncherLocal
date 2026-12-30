using System.Collections.Generic;

namespace FufuLauncher.Services.Mcp;

internal sealed class McpHttpResponse
{
	private static readonly IReadOnlyDictionary<string, string> NoExtraHeaders = new Dictionary<string, string>();

	public int StatusCode { get; init; } = 200;

	public string ContentType { get; init; } = "application/json; charset=utf-8";

	public string Body { get; init; } = string.Empty;

	public IReadOnlyDictionary<string, string> Headers { get; init; } = NoExtraHeaders;

	public static McpHttpResponse Json(int statusCode, string body, IReadOnlyDictionary<string, string>? headers = null)
	{
		return new McpHttpResponse
		{
			StatusCode = statusCode,
			Body = body,
			Headers = (headers ?? NoExtraHeaders)
		};
	}

	public static McpHttpResponse Text(int statusCode, string text)
	{
		return new McpHttpResponse
		{
			StatusCode = statusCode,
			ContentType = "text/plain; charset=utf-8",
			Body = text
		};
	}

	public static McpHttpResponse Empty(int statusCode, IReadOnlyDictionary<string, string>? headers = null)
	{
		return new McpHttpResponse
		{
			StatusCode = statusCode,
			Body = string.Empty,
			Headers = (headers ?? NoExtraHeaders)
		};
	}

	public static McpHttpResponse EventStream(int statusCode, string body, IReadOnlyDictionary<string, string>? headers = null)
	{
		return new McpHttpResponse
		{
			StatusCode = statusCode,
			ContentType = "text/event-stream; charset=utf-8",
			Body = body,
			Headers = (headers ?? NoExtraHeaders)
		};
	}
}
