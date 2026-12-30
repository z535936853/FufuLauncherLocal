using CommunityToolkit.Mvvm.Messaging.Messages;

namespace FufuLauncher.Messages;

public class QuickFpsTargetFpsChangedMessage : ValueChangedMessage<int>
{
	public QuickFpsTargetFpsChangedMessage(int fps)
		: base(fps)
	{
	}
}
