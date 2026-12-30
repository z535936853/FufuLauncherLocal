using CommunityToolkit.Mvvm.Messaging.Messages;

namespace FufuLauncher.Messages;

public class NotificationMessage : ValueChangedMessage<NotificationMessage>
{
	public string Title { get; }

	public string Message { get; }

	public NotificationType Type { get; }

	public int Duration { get; }

	public bool IsPersistent => Duration == 0;

	public string CopyText { get; }

	public NotificationMessage(string title, string message, NotificationType type, int duration = 5000, string copyText = "")
		: base((NotificationMessage)null)
	{
		Title = title;
		Message = message;
		Type = type;
		Duration = duration;
		CopyText = copyText ?? string.Empty;
	}
}
