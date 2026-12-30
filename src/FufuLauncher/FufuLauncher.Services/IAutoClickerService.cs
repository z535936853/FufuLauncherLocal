using System;
using Windows.System;

namespace FufuLauncher.Services;

public interface IAutoClickerService : IDisposable
{
	bool IsEnabled { get; set; }

	VirtualKey TriggerKey { get; set; }

	VirtualKey ClickKey { get; set; }

	VirtualKey StopKey { get; set; }

	AutoClickerMode Mode { get; set; }

	bool IsAutoClicking { get; }

	event EventHandler<bool> IsAutoClickingChanged;

	event EventHandler<bool> IsEnabledChanged;

	void Initialize();

	void Start();

	void Stop();
}
