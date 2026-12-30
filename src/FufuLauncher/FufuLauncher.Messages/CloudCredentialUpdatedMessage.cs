using CommunityToolkit.Mvvm.Messaging.Messages;

namespace FufuLauncher.Messages;

public class CloudCredentialUpdatedMessage : ValueChangedMessage<string>
{
	public bool HasCredential { get; }

	public CloudCredentialUpdatedMessage(string uid, bool hasCredential)
		: base(uid)
	{
		HasCredential = hasCredential;
	}
}
