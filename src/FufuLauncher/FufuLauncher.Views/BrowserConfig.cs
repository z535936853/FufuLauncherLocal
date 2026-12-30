using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using FufuLauncher.Helpers;

namespace FufuLauncher.Views;

public class BrowserConfig
{
	public string HomePage { get; set; } = "https://www.bing.com";

	public double ZoomFactor { get; set; } = 1.0;

	public string FastForwardKey { get; set; } = "ArrowRight";

	public string RewindKey { get; set; } = "ArrowLeft";

	public bool EnableHighPriority { get; set; }

	[JsonIgnore]
	public static string ConfigPath => Path.Combine(AppPaths.DataDir, "browser_config.json");

	public static BrowserConfig Load()
	{
		try
		{
			if (File.Exists(ConfigPath))
			{
				return JsonSerializer.Deserialize<BrowserConfig>(File.ReadAllText(ConfigPath)) ?? new BrowserConfig();
			}
		}
		catch
		{
		}
		return new BrowserConfig();
	}

	public void Save()
	{
		try
		{
			JsonSerializerOptions options = new JsonSerializerOptions
			{
				WriteIndented = true
			};
			string contents = JsonSerializer.Serialize(this, options);
			File.WriteAllText(ConfigPath, contents);
		}
		catch
		{
		}
	}
}
