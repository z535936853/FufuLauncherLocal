using System;
using System.Threading;
using System.Threading.Tasks;

namespace FufuLauncher.Services;

internal static class ContinuousQrScanService
{
	internal static async Task ScanAsync(Func<CancellationToken, Task<string[]>> readFrame, Func<MiyousheLoginQr, CancellationToken, Task> onCode, Func<bool> isPaused, Func<bool> isCurrentAccount, Action<string> reportStatus, CancellationToken cancellationToken, TimeSpan? interval = null)
	{
		QrScanTicketCache tickets = new QrScanTicketCache();
		TimeSpan delay = interval ?? TimeSpan.FromMilliseconds(200.0);
		while (true)
		{
			cancellationToken.ThrowIfCancellationRequested();
			if (!isCurrentAccount())
			{
				throw new MiyousheQrException("MiyousheQr_AccountChanged");
			}
			if (!isPaused())
			{
				string[] array = await readFrame(cancellationToken);
				cancellationToken.ThrowIfCancellationRequested();
				if (!isCurrentAccount())
				{
					break;
				}
				if (array.Length > 1)
				{
					reportStatus("MiyousheQr_Multiple");
				}
				else if (array.Length == 1)
				{
					if (!MiyousheLoginQr.TryParse(array[0], out MiyousheLoginQr qr))
					{
						reportStatus("MiyousheQr_Unsupported");
					}
					else if (tickets.TryAdd(qr))
					{
						if (!qr.IsExpired)
						{
							await onCode(qr, cancellationToken);
						}
						else
						{
							reportStatus("MiyousheQr_Expired");
						}
					}
				}
			}
			await Task.Delay(delay, cancellationToken);
		}
		throw new MiyousheQrException("MiyousheQr_AccountChanged");
	}
}
