using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using ABI.System;
using ABI.System.Collections;

namespace WinRT.FufuLauncherGenericHelpers;

internal static class GlobalVtableLookup
{
	[ModuleInitializer]
	internal static void InitializeGlobalVtableLookup()
	{
		ComWrappersSupport.RegisterTypeComInterfaceEntriesLookup(LookupVtableEntries);
		ComWrappersSupport.RegisterTypeRuntimeClassNameLookup(LookupRuntimeClassName);
	}

	private static ComWrappers.ComInterfaceEntry[] LookupVtableEntries(System.Type type)
	{
		switch (type.ToString())
		{
		case "System.Collections.Specialized.ReadOnlyList":
		case "System.Collections.Specialized.SingleItemReadOnlyList":
			return new ComWrappers.ComInterfaceEntry[2]
			{
				new ComWrappers.ComInterfaceEntry
				{
					IID = IListMethods.IID,
					Vtable = IListMethods.AbiToProjectionVftablePtr
				},
				new ComWrappers.ComInterfaceEntry
				{
					IID = IEnumerableMethods.IID,
					Vtable = IEnumerableMethods.AbiToProjectionVftablePtr
				}
			};
		case "H.NotifyIcon.Core.TrayIcon":
		case "System.Net.Http.HttpRequestMessage":
		case "System.Threading.Tasks.Task`1[System.Boolean]":
		case "System.Net.Http.SocketsHttpHandler":
		case "System.Net.Http.HttpResponseMessage":
		case "ZstdSharp.DecompressionStream":
		case "System.IO.FileStream":
		case "System.Text.Json.JsonDocument":
		case "System.IO.MemoryStream":
		case "WinUIEx.Icon":
		case "System.Drawing.Icon":
			return new ComWrappers.ComInterfaceEntry[1]
			{
				new ComWrappers.ComInterfaceEntry
				{
					IID = IDisposableMethods.IID,
					Vtable = IDisposableMethods.AbiToProjectionVftablePtr
				}
			};
		default:
			return null;
		}
	}

	private static string LookupRuntimeClassName(System.Type type)
	{
		switch (type.ToString())
		{
		case "System.Collections.Specialized.ReadOnlyList":
		case "System.Collections.Specialized.SingleItemReadOnlyList":
			return "Microsoft.UI.Xaml.Interop.IBindableVector";
		case "H.NotifyIcon.Core.TrayIcon":
		case "System.Net.Http.HttpRequestMessage":
		case "System.Threading.Tasks.Task`1[System.Boolean]":
		case "System.Net.Http.SocketsHttpHandler":
		case "System.Net.Http.HttpResponseMessage":
		case "ZstdSharp.DecompressionStream":
		case "System.IO.FileStream":
		case "System.Text.Json.JsonDocument":
		case "System.IO.MemoryStream":
		case "WinUIEx.Icon":
		case "System.Drawing.Icon":
			return "Windows.Foundation.IClosable";
		default:
			return null;
		}
	}
}
