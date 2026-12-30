using System;

namespace FufuLauncher.Services.MiHoYo.DailyNote;

public sealed class DailyNoteApiException : InvalidOperationException
{
	public int Retcode { get; }

	public DailyNoteApiException(int retcode, string message)
	{
		Retcode = retcode;
		base._002Ector(message);
	}
}
