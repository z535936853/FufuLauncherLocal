using System.Text.RegularExpressions;

namespace FufuLauncher.Services.GameAnnouncement;

public static class GameAnnouncementRegex
{
	public static readonly Regex XmlTimeTagRegex = new Regex("&lt;t class=\"t_(?:gl|lc)\".*?&gt;(?:<span .*?>)?(.*?)(?:</span>)?&lt;/t&gt;", RegexOptions.Multiline);
}
