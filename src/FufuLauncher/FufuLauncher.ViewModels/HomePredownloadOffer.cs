using System;
using System.Threading.Tasks;

namespace FufuLauncher.ViewModels;

internal sealed class HomePredownloadOffer
{
	private int _cacheCheck;

	public Version Target { get; }

	public bool NeedsDownload { get; private set; }

	public HomePredownloadOffer(Version target, Func<bool> isCacheComplete)
	{
		_003CisCacheComplete_003EP = isCacheComplete;
		Target = target;
		base._002Ector();
	}

	public async Task RefreshCacheAsync()
	{
		int check = ++_cacheCheck;
		bool flag = await Task.Run(_003CisCacheComplete_003EP);
		if (check == _cacheCheck)
		{
			NeedsDownload = !flag;
		}
	}

	public void MarkComplete()
	{
		_cacheCheck++;
		NeedsDownload = false;
	}
}
