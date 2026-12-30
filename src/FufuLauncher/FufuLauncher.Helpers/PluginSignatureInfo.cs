using System.Collections.Generic;

namespace FufuLauncher.Helpers;

public sealed class PluginSignatureInfo
{
	public string DisplayName { get; set; } = string.Empty;

	public string FilePath { get; set; } = string.Empty;

	public bool IsSigned { get; set; }

	public bool IsTrusted { get; set; }

	public string TrustStatus { get; set; } = string.Empty;

	public List<PluginSignatureDetail> Details { get; } = new List<PluginSignatureDetail>();
}
