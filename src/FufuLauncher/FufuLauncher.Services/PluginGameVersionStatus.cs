using FufuLauncher.Helpers;

namespace FufuLauncher.Services;

public sealed record PluginGameVersionStatus(PluginGameVersionSupport Support, string GameVersion, string DeclaredRule, string InvalidSegment, bool Ignored = false)
{
	public bool IsBlocked
	{
		get
		{
			bool flag = !Ignored;
			if (flag)
			{
				PluginGameVersionSupport support = Support;
				bool flag2 = (uint)(support - 2) <= 1u;
				flag = flag2;
			}
			return flag;
		}
	}

	public string BlockMessage => Support switch
	{
		PluginGameVersionSupport.Unsupported => string.Format("PluginGameVersion_Blocked_Format".GetLocalized(), GameVersion, DeclaredRule), 
		PluginGameVersionSupport.Malformed => string.Format("PluginGameVersion_Malformed_Format".GetLocalized(), DeclaredRule, InvalidSegment), 
		_ => string.Empty, 
	};
}
