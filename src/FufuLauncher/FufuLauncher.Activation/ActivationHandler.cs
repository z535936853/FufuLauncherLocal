using System.Threading.Tasks;

namespace FufuLauncher.Activation;

public abstract class ActivationHandler<T> : IActivationHandler where T : class
{
	protected virtual bool CanHandleInternal(T args)
	{
		return true;
	}

	protected abstract Task HandleInternalAsync(T args);

	public bool CanHandle(object args)
	{
		if (args is T)
		{
			return CanHandleInternal(args as T);
		}
		return false;
	}

	public async Task HandleAsync(object args)
	{
		await HandleInternalAsync(args as T);
	}
}
