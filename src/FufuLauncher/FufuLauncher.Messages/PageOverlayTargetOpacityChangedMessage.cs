using CommunityToolkit.Mvvm.Messaging.Messages;

namespace FufuLauncher.Messages;

public class PageOverlayTargetOpacityChangedMessage : ValueChangedMessage<double>
{
	public PageOverlayTargetOpacityChangedMessage(double opacity)
		: base(opacity)
	{
	}
}
