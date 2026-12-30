using FufuLauncher.Models;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace FufuLauncher.Selectors;

public sealed class PluginConfigTemplateSelector : DataTemplateSelector
{
	public DataTemplate? BooleanTemplate { get; set; }

	public DataTemplate? NumberTemplate { get; set; }

	public DataTemplate? TextTemplate { get; set; }

	public DataTemplate? ChoiceTemplate { get; set; }

	protected override DataTemplate SelectTemplateCore(object item)
	{
		return GetTemplate(item) ?? base.SelectTemplateCore(item);
	}

	protected override DataTemplate SelectTemplateCore(object item, DependencyObject container)
	{
		return GetTemplate(item) ?? base.SelectTemplateCore(item, container);
	}

	private DataTemplate? GetTemplate(object item)
	{
		if (item is PluginConfigOption pluginConfigOption)
		{
			DataTemplate result;
			switch (pluginConfigOption.Kind)
			{
			case PluginConfigValueKind.Boolean:
				result = BooleanTemplate;
				break;
			case PluginConfigValueKind.Integer:
			case PluginConfigValueKind.Number:
				result = NumberTemplate;
				break;
			case PluginConfigValueKind.Key:
			case PluginConfigValueKind.Enumeration:
				result = ChoiceTemplate;
				break;
			default:
				result = TextTemplate;
				break;
			}
			return result;
		}
		return null;
	}
}
