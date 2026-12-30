using System;
using System.Threading.Tasks;
using Microsoft.UI.Dispatching;

namespace FufuLauncher.Activation;

public static class DispatcherExtensions
{
	public static Task EnqueueAsync(this DispatcherQueue dispatcher, Func<Task> callback)
	{
		TaskCompletionSource tcs = new TaskCompletionSource();
		dispatcher.TryEnqueue(async delegate
		{
			try
			{
				await callback();
				tcs.SetResult();
			}
			catch (Exception exception)
			{
				tcs.SetException(exception);
			}
		});
		return tcs.Task;
	}

	public static Task<T> EnqueueAsync<T>(this DispatcherQueue dispatcher, Func<Task<T>> callback)
	{
		TaskCompletionSource<T> tcs = new TaskCompletionSource<T>();
		dispatcher.TryEnqueue(async delegate
		{
			try
			{
				T result = await callback();
				tcs.SetResult(result);
			}
			catch (Exception exception)
			{
				tcs.SetException(exception);
			}
		});
		return tcs.Task;
	}

	public static Task EnqueueAsync(this DispatcherQueue dispatcher, Action callback)
	{
		TaskCompletionSource tcs = new TaskCompletionSource();
		dispatcher.TryEnqueue(delegate
		{
			try
			{
				callback();
				tcs.SetResult();
			}
			catch (Exception exception)
			{
				tcs.SetException(exception);
			}
		});
		return tcs.Task;
	}
}
