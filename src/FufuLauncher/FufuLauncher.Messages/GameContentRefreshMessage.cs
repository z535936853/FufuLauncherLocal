using CommunityToolkit.Mvvm.Messaging.Messages;

namespace FufuLauncher.Messages;

public sealed class GameContentRefreshMessage : ValueChangedMessage<bool>
{
	public GameContentRefreshMessage()
		: base(value: true)
	{
	}
}
