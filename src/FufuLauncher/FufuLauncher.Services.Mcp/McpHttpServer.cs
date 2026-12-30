using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace FufuLauncher.Services.Mcp;

internal sealed class McpHttpServer
{
	private const int MaxHeaderBytes = 32768;

	private const int MaxBodyBytes = 4194304;

	private const int RequestTimeoutMs = 15000;

	private readonly object _gate = new object();

	private TcpListener? _listener;

	private CancellationTokenSource? _cts;

	public int Port { get; private set; }

	public bool IsRunning
	{
		get
		{
			lock (_gate)
			{
				return _listener != null;
			}
		}
	}

	public event Action<string>? Diagnostic;

	public Task StartAsync(int port, Func<McpHttpRequest, CancellationToken, Task<McpHttpResponse>> handler)
	{
		lock (_gate)
		{
			if (_listener != null)
			{
				throw new InvalidOperationException("MCP server is already running.");
			}
			TcpListener listener = new TcpListener(IPAddress.Any, port);
			listener.Server.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, optionValue: true);
			listener.Start(128);
			_listener = listener;
			Port = port;
			_cts = new CancellationTokenSource();
			CancellationToken token = _cts.Token;
			Task.Run(() => AcceptLoopAsync(listener, token, handler), CancellationToken.None);
		}
		return Task.CompletedTask;
	}

	public async Task StopAsync()
	{
		TcpListener listener;
		CancellationTokenSource cts;
		lock (_gate)
		{
			listener = _listener;
			cts = _cts;
			_listener = null;
			_cts = null;
		}
		if (listener != null)
		{
			try
			{
				cts?.Cancel();
			}
			catch
			{
			}
			try
			{
				listener.Stop();
			}
			catch
			{
			}
			cts?.Dispose();
			await Task.CompletedTask;
		}
	}

	private async Task AcceptLoopAsync(TcpListener listener, CancellationToken token, Func<McpHttpRequest, CancellationToken, Task<McpHttpResponse>> handler)
	{
		while (!token.IsCancellationRequested)
		{
			TcpClient client;
			try
			{
				client = await listener.AcceptTcpClientAsync(token).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (OperationCanceledException)
			{
				break;
			}
			catch (ObjectDisposedException)
			{
				break;
			}
			catch (SocketException ex3)
			{
				if (!token.IsCancellationRequested)
				{
					this.Diagnostic?.Invoke("Failed to accept connection: " + ex3.Message);
					await Task.Delay(100, CancellationToken.None).ConfigureAwait(continueOnCapturedContext: false);
					continue;
				}
				break;
			}
			Task.Run(() => HandleClientAsync(client, handler, token), CancellationToken.None);
		}
	}

	private async Task HandleClientAsync(TcpClient client, Func<McpHttpRequest, CancellationToken, Task<McpHttpResponse>> handler, CancellationToken token)
	{
		using (client)
		{
			_ = 2;
			try
			{
				client.NoDelay = true;
				using CancellationTokenSource readCancellation = CancellationTokenSource.CreateLinkedTokenSource(token);
				readCancellation.CancelAfter(15000);
				using NetworkStream stream = client.GetStream();
				IPAddress remoteAddress = (client.Client.RemoteEndPoint as IPEndPoint)?.Address;
				McpHttpRequest mcpHttpRequest = await ReadRequestAsync(stream, remoteAddress, readCancellation.Token).ConfigureAwait(continueOnCapturedContext: false);
				McpHttpResponse response;
				if (mcpHttpRequest == null)
				{
					response = McpHttpResponse.Text(400, "Bad Request");
				}
				else
				{
					try
					{
						response = await handler(mcpHttpRequest, token).ConfigureAwait(continueOnCapturedContext: false);
					}
					catch (Exception ex)
					{
						this.Diagnostic?.Invoke("Failed to process request: " + ex.Message);
						response = McpHttpResponse.Json(500, McpJson.Serialize(new
						{
							error = "internal_error",
							message = ex.Message
						}));
					}
				}
				await WriteResponseAsync(stream, response, CancellationToken.None).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (OperationCanceledException)
			{
			}
			catch (IOException)
			{
			}
			catch (SocketException)
			{
			}
			catch (Exception ex5)
			{
				this.Diagnostic?.Invoke("Failed to handle connection: " + ex5.Message);
			}
		}
	}

	private static async Task<McpHttpRequest?> ReadRequestAsync(NetworkStream stream, IPAddress? remoteAddress, CancellationToken cancellationToken)
	{
		byte[] buffer = new byte[8192];
		using MemoryStream received = new MemoryStream();
		int headerEnd;
		for (headerEnd = -1; headerEnd < 0; headerEnd = FindHeaderEnd(received.GetBuffer(), (int)received.Length))
		{
			int num = await stream.ReadAsync(buffer.AsMemory(), cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			if (num <= 0)
			{
				return null;
			}
			received.Write(buffer, 0, num);
			if (received.Length > 32768)
			{
				throw new IOException("Request headers are too large.");
			}
		}
		string[] array = Encoding.ASCII.GetString(received.GetBuffer(), 0, headerEnd).Split("\r\n");
		if (array.Length == 0)
		{
			return null;
		}
		string[] requestLine = array[0].Split(' ', StringSplitOptions.RemoveEmptyEntries);
		if (requestLine.Length < 2)
		{
			return null;
		}
		Dictionary<string, string> headers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		for (int i = 1; i < array.Length; i++)
		{
			string text = array[i];
			int num2 = text.IndexOf(':');
			if (num2 > 0)
			{
				headers[text.Substring(0, num2).Trim()] = text.Substring(num2 + 1).Trim();
			}
		}
		if (headers.TryGetValue("Expect", out string value) && value.Contains("100-continue", StringComparison.OrdinalIgnoreCase))
		{
			await stream.WriteAsync(Encoding.ASCII.GetBytes("HTTP/1.1 100 Continue\r\n\r\n"), cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			await stream.FlushAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		}
		string text2 = requestLine[1];
		int num3 = text2.IndexOf('?');
		string path = ((num3 < 0) ? text2 : text2.Substring(0, num3));
		string query = ((num3 < 0) ? string.Empty : text2.Substring(num3 + 1));
		if (!headers.TryGetValue("Content-Length", out string value2))
		{
			value2 = "0";
		}
		if (!int.TryParse(value2, out var contentLength))
		{
			throw new IOException("Invalid Content-Length header.");
		}
		if (contentLength < 0 || contentLength > 4194304)
		{
			throw new IOException("Request body is too large.");
		}
		byte[] body = new byte[contentLength];
		int num4 = headerEnd + 4;
		int num5 = (int)received.Length - num4;
		if (num5 > 0)
		{
			int length = Math.Min(num5, contentLength);
			Array.Copy(received.GetBuffer(), num4, body, 0, length);
		}
		int num6;
		for (int written = Math.Max(0, Math.Min(num5, contentLength)); written < contentLength; written += num6)
		{
			num6 = await stream.ReadAsync(body.AsMemory(written, contentLength - written), cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			if (num6 <= 0)
			{
				break;
			}
		}
		return new McpHttpRequest
		{
			Method = requestLine[0].ToUpperInvariant(),
			Path = path,
			RawQuery = query,
			Headers = headers,
			Body = body,
			RemoteAddress = remoteAddress
		};
	}

	private static int FindHeaderEnd(byte[] data, int length)
	{
		for (int i = 0; i + 3 < length; i++)
		{
			if (data[i] == 13 && data[i + 1] == 10 && data[i + 2] == 13 && data[i + 3] == 10)
			{
				return i;
			}
		}
		return -1;
	}

	private static async Task WriteResponseAsync(NetworkStream stream, McpHttpResponse response, CancellationToken cancellationToken)
	{
		byte[] body = Encoding.UTF8.GetBytes(response.Body ?? string.Empty);
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("HTTP/1.1 ").Append(response.StatusCode).Append(' ')
			.Append(ReasonPhrase(response.StatusCode))
			.Append("\r\n");
		stringBuilder.Append("Content-Type: ").Append(response.ContentType).Append("\r\n");
		stringBuilder.Append("Content-Length: ").Append(body.Length).Append("\r\n");
		stringBuilder.Append("Cache-Control: no-store\r\n");
		stringBuilder.Append("Connection: close\r\n");
		foreach (KeyValuePair<string, string> header in response.Headers)
		{
			stringBuilder.Append(header.Key).Append(": ").Append(header.Value)
				.Append("\r\n");
		}
		stringBuilder.Append("\r\n");
		await stream.WriteAsync(Encoding.UTF8.GetBytes(stringBuilder.ToString()), cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		if (body.Length != 0)
		{
			await stream.WriteAsync(body, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		}
		await stream.FlushAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
	}

	private static string ReasonPhrase(int statusCode)
	{
		return statusCode switch
		{
			200 => "OK", 
			202 => "Accepted", 
			204 => "No Content", 
			400 => "Bad Request", 
			401 => "Unauthorized", 
			404 => "Not Found", 
			405 => "Method Not Allowed", 
			413 => "Payload Too Large", 
			431 => "Request Header Fields Too Large", 
			500 => "Internal Server Error", 
			503 => "Service Unavailable", 
			_ => "OK", 
		};
	}
}
