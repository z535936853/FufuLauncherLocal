using System.Runtime.InteropServices;
using ABI.System;

namespace WinRT.FufuLauncherVtableClasses;

internal sealed class FufuLauncher_Services_Miyoushe_MiyousheClientWinRTTypeDetails : IWinRTExposedTypeDetails
{
	public ComWrappers.ComInterfaceEntry[] GetExposedInterfaces()
	{
		return new ComWrappers.ComInterfaceEntry[1]
		{
			new ComWrappers.ComInterfaceEntry
			{
				IID = IDisposableMethods.IID,
				Vtable = IDisposableMethods.AbiToProjectionVftablePtr
			}
		};
	}
}
