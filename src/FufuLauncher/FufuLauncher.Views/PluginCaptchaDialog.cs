using System;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using FufuLauncher.Helpers;
using Microsoft.UI;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.Web.WebView2.Core;
using Windows.Graphics;

namespace FufuLauncher.Views;

internal static class PluginCaptchaDialog
{
	private const int PollIntervalMs = 500;

	private const int PollAttempts = 120;

	public static async Task<string?> ShowAsync(string? verifyUrl, CancellationToken cancellationToken = default(CancellationToken))
	{
		if (string.IsNullOrWhiteSpace(verifyUrl) || cancellationToken.IsCancellationRequested)
		{
			return null;
		}
		DispatcherQueue dispatcherQueue = App.MainWindow?.DispatcherQueue;
		if ((object)dispatcherQueue == null)
		{
			return null;
		}
		TaskCompletionSource<string?> completion = new TaskCompletionSource<string>(TaskCreationOptions.RunContinuationsAsynchronously);
		if (!dispatcherQueue.TryEnqueue(async delegate
		{
			await RunAsync(verifyUrl, completion, cancellationToken).ConfigureAwait(continueOnCapturedContext: true);
		}))
		{
			return null;
		}
		using (cancellationToken.Register(delegate
		{
			completion.TrySetResult(null);
		}))
		{
			return await completion.Task.ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	private static async Task RunAsync(string verifyUrl, TaskCompletionSource<string?> completion, CancellationToken cancellationToken)
	{
		if (cancellationToken.IsCancellationRequested)
		{
			completion.TrySetResult(null);
			return;
		}
		Window window = null;
		CancellationTokenSource pollCts = null;
		CancellationTokenRegistration cancelRegistration = default(CancellationTokenRegistration);
		bool finished = false;
		try
		{
			window = new Window
			{
				Title = "PluginStore_CaptchaTitle".GetLocalized(),
				SystemBackdrop = new MicaBackdrop()
			};
			Grid grid = new Grid();
			grid.RowDefinitions.Add(new RowDefinition
			{
				Height = new GridLength(32.0)
			});
			grid.RowDefinitions.Add(new RowDefinition
			{
				Height = new GridLength(1.0, GridUnitType.Star)
			});
			Grid grid2 = new Grid
			{
				Height = 32.0
			};
			grid2.ColumnDefinitions.Add(new ColumnDefinition
			{
				Width = GridLength.Auto
			});
			grid2.ColumnDefinitions.Add(new ColumnDefinition
			{
				Width = new GridLength(1.0, GridUnitType.Star)
			});
			TextBlock textBlock = new TextBlock
			{
				Text = "PluginStore_DownloadVerification".GetLocalized(),
				VerticalAlignment = VerticalAlignment.Center,
				Margin = new Thickness(16.0, 0.0, 0.0, 0.0)
			};
			Grid.SetColumn(textBlock, 1);
			grid2.Children.Add(textBlock);
			Grid.SetRow(grid2, 0);
			grid.Children.Add(grid2);
			WebView2 webView = new WebView2
			{
				HorizontalAlignment = HorizontalAlignment.Stretch,
				VerticalAlignment = VerticalAlignment.Stretch
			};
			Grid.SetRow(webView, 1);
			grid.Children.Add(webView);
			window.Content = grid;
			AppWindow appWindow = window.AppWindow;
			if ((object)appWindow != null)
			{
				appWindow.TitleBar.ExtendsContentIntoTitleBar = true;
				appWindow.TitleBar.ButtonBackgroundColor = Colors.Transparent;
				appWindow.TitleBar.ButtonInactiveBackgroundColor = Colors.Transparent;
				appWindow.Resize(new SizeInt32(1280, 720));
				AppWindow appWindow2 = App.MainWindow?.AppWindow;
				if ((object)appWindow2 != null)
				{
					PointInt32 position = appWindow2.Position;
					SizeInt32 size = appWindow2.Size;
					appWindow.Move(new PointInt32(position.X + (size.Width - 1280) / 2, position.Y + (size.Height - 720) / 2));
				}
			}
			window.SetTitleBar(grid2);
			await webView.EnsureCoreWebView2Async();
			LocalWebPolicy.Attach(webView.CoreWebView2);
			CoreWebView2 coreWebView = webView.CoreWebView2;
			if ((object)coreWebView == null)
			{
				Finish(null);
				return;
			}
			coreWebView.Settings.AreDefaultContextMenusEnabled = false;
			coreWebView.Settings.IsStatusBarEnabled = false;
			pollCts = new CancellationTokenSource();
			CancellationToken pollToken = pollCts.Token;
			cancelRegistration = cancellationToken.Register(delegate
			{
				DispatcherQueue dispatcherQueue = window?.DispatcherQueue;
				if (dispatcherQueue == null)
				{
					Finish(null);
				}
				else
				{
					dispatcherQueue.TryEnqueue(delegate
					{
						Finish(null);
					});
				}
			});
			window.Closed += delegate
			{
				if (!finished)
				{
					finished = true;
					try
					{
						pollCts?.Cancel();
					}
					catch
					{
					}
					try
					{
						cancelRegistration.Dispose();
					}
					catch
					{
					}
					completion.TrySetResult(null);
				}
			};
			coreWebView.NavigationCompleted += async delegate(CoreWebView2 _, CoreWebView2NavigationCompletedEventArgs e)
			{
				if (!e.IsSuccess || finished)
				{
					return;
				}
				try
				{
					for (int attempt = 0; attempt < 120 && !pollToken.IsCancellationRequested && !finished; attempt++)
					{
						await Task.Delay(500, pollToken);
						string text;
						try
						{
							text = await coreWebView.ExecuteScriptAsync("document.body.textContent");
						}
						catch
						{
							continue;
						}
						if (!string.IsNullOrWhiteSpace(text))
						{
							string text2 = text.Trim('"').Replace("\\\"", "\"").Replace("\\\\", "\\");
							if (text2.StartsWith("{"))
							{
								try
								{
									using JsonDocument jsonDocument = JsonDocument.Parse(text2);
									JsonElement rootElement = jsonDocument.RootElement;
									if (rootElement.TryGetProperty("retcode", out var value) && value.GetInt32() == 0 && rootElement.TryGetProperty("data", out var value2) && value2.TryGetProperty("dl_token", out var value3))
									{
										string text3 = value3.GetString();
										if (!string.IsNullOrWhiteSpace(text3))
										{
											Finish(text3);
											return;
										}
									}
								}
								catch (JsonException)
								{
								}
							}
						}
					}
					Finish(null);
				}
				catch (TaskCanceledException)
				{
				}
			};
			coreWebView.Navigate(verifyUrl);
			window.Activate();
		}
		catch (Exception)
		{
			Finish(null);
		}
		void Finish(string? token)
		{
			if (finished)
			{
				return;
			}
			finished = true;
			try
			{
				pollCts?.Cancel();
			}
			catch
			{
			}
			try
			{
				cancelRegistration.Dispose();
			}
			catch
			{
			}
			completion.TrySetResult(token);
			try
			{
				window?.Close();
			}
			catch
			{
			}
		}
	}
}
