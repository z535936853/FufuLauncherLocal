using Microsoft.UI.Xaml.Markup;

namespace FufuLauncher.Helpers;

[MarkupExtensionReturnType(ReturnType = typeof(string))]
public class Loc : MarkupExtension
{
	public string Key { get; set; } = string.Empty;

	protected override object ProvideValue()
	{
		if (!string.IsNullOrEmpty(Key))
		{
			return Key.GetLocalized();
		}
		return string.Empty;
	}
}
