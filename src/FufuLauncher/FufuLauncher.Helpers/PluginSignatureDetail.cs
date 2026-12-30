namespace FufuLauncher.Helpers;

public sealed class PluginSignatureDetail
{
	public string Label { get; }

	public string Value { get; }

	public PluginSignatureDetail(string label, string value)
	{
		Label = label;
		Value = value;
	}
}
