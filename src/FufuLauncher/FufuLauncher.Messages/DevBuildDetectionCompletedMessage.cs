using CommunityToolkit.Mvvm.Messaging.Messages;

namespace FufuLauncher.Messages;

public class DevBuildDetectionCompletedMessage : ValueChangedMessage<bool>
{
	public DevBuildDetectionCompletedMessage(bool isDevBuild)
		: base(isDevBuild)
	{
	}
}
