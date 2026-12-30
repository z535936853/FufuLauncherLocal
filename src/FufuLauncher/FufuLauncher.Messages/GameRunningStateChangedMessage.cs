namespace FufuLauncher.Messages;

public class GameRunningStateChangedMessage
{
	public bool IsRunning { get; }

	public GameRunningStateChangedMessage(bool isRunning)
	{
		IsRunning = isRunning;
	}
}
