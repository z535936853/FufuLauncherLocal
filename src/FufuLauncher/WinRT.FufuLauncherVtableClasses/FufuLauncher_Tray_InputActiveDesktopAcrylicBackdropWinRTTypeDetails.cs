using System.Runtime.InteropServices;
using ABI.Microsoft.UI.Xaml.Media;

namespace WinRT.FufuLauncherVtableClasses;

internal sealed class FufuLauncher_Tray_InputActiveDesktopAcrylicBackdropWinRTTypeDetails : IWinRTExposedTypeDetails
{
	public ComWrappers.ComInterfaceEntry[] GetExposedInterfaces()
	{
		return new ComWrappers.ComInterfaceEntry[1]
		{
			new ComWrappers.ComInterfaceEntry
			{
				IID = ISystemBackdropOverridesMethods.IID,
				Vtable = ISystemBackdropOverridesMethods.AbiToProjectionVftablePtr
			}
		};
	}
}
