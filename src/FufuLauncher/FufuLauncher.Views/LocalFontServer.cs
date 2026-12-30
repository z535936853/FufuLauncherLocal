using System;
using System.IO;
using System.Net;

namespace FufuLauncher.Views;

public class LocalFontServer
{
	private HttpListener _listener;

	private readonly string _fontFilePath;

	private bool _isRunning;

	private const string ServerUrl = "http://127.0.0.1:1221/";

	public LocalFontServer(string fontFilePath)
	{
		_fontFilePath = fontFilePath;
	}

	public async void Start()
	{
		Stop();
		try
		{
			_listener = new HttpListener();
			_listener.Prefixes.Add("http://127.0.0.1:1221/");
			_listener.Start();
			_isRunning = true;
			while (_isRunning && _listener.IsListening)
			{
				try
				{
					ProcessRequest(await _listener.GetContextAsync());
				}
				catch (HttpListenerException)
				{
					break;
				}
				catch (ObjectDisposedException)
				{
					break;
				}
				catch (Exception)
				{
					break;
				}
			}
		}
		catch (Exception)
		{
			_isRunning = false;
		}
	}

	public void Stop()
	{
		_isRunning = false;
		if (_listener == null)
		{
			return;
		}
		try
		{
			if (_listener.IsListening)
			{
				_listener.Stop();
			}
			_listener.Close();
		}
		catch
		{
		}
		finally
		{
			_listener = null;
		}
	}

	private async void ProcessRequest(HttpListenerContext context)
	{
		_ = 1;
		try
		{
			HttpListenerResponse response = context.Response;
			string text = context.Request.Url.AbsolutePath.ToLower();
			response.AppendHeader("Access-Control-Allow-Origin", "*");
			response.AppendHeader("Access-Control-Allow-Methods", "GET");
			if (text.Contains("zh-cn.ttf"))
			{
				byte[] array = await File.ReadAllBytesAsync(_fontFilePath);
				response.ContentType = "font/ttf";
				response.ContentLength64 = array.Length;
				await response.OutputStream.WriteAsync(array, 0, array.Length);
			}
			else
			{
				response.StatusCode = 404;
			}
			response.OutputStream.Close();
		}
		catch
		{
			try
			{
				context.Response.Abort();
			}
			catch
			{
			}
		}
	}
}
