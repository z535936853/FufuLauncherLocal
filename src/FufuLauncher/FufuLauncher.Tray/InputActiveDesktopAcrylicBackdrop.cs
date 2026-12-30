using System.Collections.Concurrent;
using Microsoft.UI.Composition;
using Microsoft.UI.Composition.SystemBackdrops;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;
using WinRT;
using WinRT.FufuLauncherVtableClasses;

namespace FufuLauncher.Tray;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.Media.ISystemBackdropOverrides")]
[WinRTExposedType(typeof(FufuLauncher_Tray_InputActiveDesktopAcrylicBackdropWinRTTypeDetails))]
internal sealed class InputActiveDesktopAcrylicBackdrop : SystemBackdrop
{
	private readonly ConcurrentDictionary<ICompositionSupportsSystemBackdrop, DesktopAcrylicController> _controllers = new ConcurrentDictionary<ICompositionSupportsSystemBackdrop, DesktopAcrylicController>();

	protected override void OnTargetConnected(ICompositionSupportsSystemBackdrop target, XamlRoot xamlRoot)
	{
		base.OnTargetConnected(target, xamlRoot);
		SystemBackdropConfiguration defaultSystemBackdropConfiguration = GetDefaultSystemBackdropConfiguration(target, xamlRoot);
		defaultSystemBackdropConfiguration.IsInputActive = true;
		DesktopAcrylicController desktopAcrylicController = new DesktopAcrylicController();
		desktopAcrylicController.AddSystemBackdropTarget(target);
		desktopAcrylicController.SetSystemBackdropConfiguration(defaultSystemBackdropConfiguration);
		_controllers.TryAdd(target, desktopAcrylicController);
	}

	protected override void OnTargetDisconnected(ICompositionSupportsSystemBackdrop target)
	{
		base.OnTargetDisconnected(target);
		if (_controllers.TryRemove(target, out DesktopAcrylicController value) && (object)value != null)
		{
			value.RemoveSystemBackdropTarget(target);
			value.Dispose();
		}
	}
}
