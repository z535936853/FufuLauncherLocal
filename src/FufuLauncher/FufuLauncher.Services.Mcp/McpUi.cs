using System;
using System.Threading.Tasks;
using Microsoft.UI.Dispatching;
using WinUIEx;

namespace FufuLauncher.Services.Mcp;

internal static class McpUi
{
	private const int DefaultTimeoutMs = 20000;

	public static DispatcherQueue GetDispatcherQueue()
	{
		WindowEx mainWindow = App.MainWindow;
		if (mainWindow == null)
		{
			throw new McpToolException("Launcher main window is not ready yet.");
		}
		return mainWindow.DispatcherQueue ?? throw new McpToolException("Unable to obtain the launcher UI thread.");
	}

	public static Task<T> InvokeAsync<T>(Func<Task<T>> action, int timeoutMs = 20000)
	{
		DispatcherQueue dispatcherQueue = GetDispatcherQueue();
		TaskCompletionSource<T> completion = new TaskCompletionSource<T>(TaskCreationOptions.RunContinuationsAsynchronously);
		if (!dispatcherQueue.TryEnqueue(async delegate
		{
			try
			{
				TaskCompletionSource<T> taskCompletionSource = completion;
				taskCompletionSource.TrySetResult(await action());
			}
			catch (Exception exception)
			{
				completion.TrySetException(exception);
			}
		}))
		{
			throw new McpToolException("Unable to dispatch the operation to the launcher UI thread.");
		}
		return completion.Task.WaitAsync(TimeSpan.FromMilliseconds(timeoutMs));
	}

	public static Task InvokeAsync(Func<Task> action, int timeoutMs = 20000)
	{
		return InvokeAsync(async delegate
		{
			await action();
			return true;
		}, timeoutMs);
	}
}
