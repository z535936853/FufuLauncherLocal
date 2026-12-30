using System.Collections.Generic;

namespace FufuLauncher.Services;

internal sealed class QrScanTicketCache
{
	private readonly HashSet<(string? Biz, string Ticket, string Types)> _seen = new HashSet<(string, string, string)>();

	internal bool TryAdd(MiyousheLoginQr qr)
	{
		(string, string, string) item = (qr.GameBiz, qr.Ticket, qr.TokenTypes);
		if (_seen.Contains(item))
		{
			return false;
		}
		if (_seen.Count >= 1024)
		{
			throw new MiyousheQrException("MiyousheQr_SessionLimit");
		}
		return _seen.Add(item);
	}
}
