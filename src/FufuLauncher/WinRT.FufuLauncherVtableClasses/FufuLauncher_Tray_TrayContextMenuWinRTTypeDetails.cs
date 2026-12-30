using System.Runtime.InteropServices;
using ABI.Microsoft.UI.Xaml.Controls.Primitives;
using ABI.Microsoft.UI.Xaml.Markup;

namespace WinRT.FufuLauncherVtableClasses;

internal sealed class FufuLauncher_Tray_TrayContextMenuWinRTTypeDetails : IWinRTExposedTypeDetails
{
	public ComWrappers.ComInterfaceEntry[] GetExposedInterfaces()
	{
		return new ComWrappers.ComInterfaceEntry[2]
		{
			new ComWrappers.ComInterfaceEntry
			{
				IID = IFlyoutBaseOverridesMethods.IID,
				Vtable = IFlyoutBaseOverridesMethods.AbiToProjectionVftablePtr
			},
			new ComWrappers.ComInterfaceEntry
			{
				IID = IComponentConnectorMethods.IID,
				Vtable = IComponentConnectorMethods.AbiToProjectionVftablePtr
			}
		};
	}
}
