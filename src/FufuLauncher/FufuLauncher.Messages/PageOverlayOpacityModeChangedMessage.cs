using CommunityToolkit.Mvvm.Messaging.Messages;

namespace FufuLauncher.Messages;

public class PageOverlayOpacityModeChangedMessage : ValueChangedMessage<bool>
{
	public PageOverlayOpacityModeChangedMessage(bool isSemiTransparent)
		: base(isSemiTransparent)
	{
	}
}
