using CommunityToolkit.Mvvm.Messaging.Messages;

namespace FufuLauncher.Messages;

public class ConstraintStateChangedMessage : ValueChangedMessage<bool>
{
	public ConstraintStateChangedMessage(bool isRestricted)
		: base(isRestricted)
	{
	}
}
