namespace MihoyoBBS;

public class Config
{
	public AccountConfig Account { get; set; } = new AccountConfig();

	public DeviceConfig Device { get; set; } = new DeviceConfig();

	public GamesConfig Games { get; set; } = new GamesConfig();

	public DisplayConfig Display { get; set; } = new DisplayConfig();
}
