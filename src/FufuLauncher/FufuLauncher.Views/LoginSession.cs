using System;
using System.Threading;

namespace FufuLauncher.Views;

internal class LoginSession
{
	public CancellationTokenSource Cts { get; } = new CancellationTokenSource();

	public string Ticket { get; set; }

	public string GameAppId { get; set; }

	public string GameDevice { get; set; }

	public LoginType Type { get; set; }

	public DateTimeOffset QrCreatedAt { get; set; }

	public bool FlowStarted { get; set; }

	public void Cancel()
	{
		Cts.Cancel();
	}
}
