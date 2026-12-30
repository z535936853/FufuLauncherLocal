using CommunityToolkit.Mvvm.Messaging.Messages;

namespace FufuLauncher.Messages;

public class HamburgerButtonVisibilityChangedMessage : ValueChangedMessage<bool>
{
	public HamburgerButtonVisibilityChangedMessage(bool isEnabled)
		: base(isEnabled)
	{
	}
}
