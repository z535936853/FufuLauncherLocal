using System;
using System.Runtime.CompilerServices;
using Microsoft.Web.WebView2.Core;

namespace FufuLauncher;

internal static class LocalWebPolicy
{
	private static readonly ConditionalWeakTable<CoreWebView2, object> Attached = new ConditionalWeakTable<CoreWebView2, object>();

	private static bool Block(string value)
	{
		if (Uri.TryCreate(value, UriKind.Absolute, out Uri result))
		{
			return LocalNetworkPolicy.IsVendor(result);
		}
		return false;
	}

	public static void Attach(CoreWebView2? core)
	{
		if ((object)core == null || Attached.TryGetValue(core, out object _))
		{
			return;
		}
		core.NavigationStarting += delegate(CoreWebView2 _, CoreWebView2NavigationStartingEventArgs e)
		{
			if (Block(e.Uri))
			{
				e.Cancel = true;
			}
		};
		core.NewWindowRequested += delegate(CoreWebView2 _, CoreWebView2NewWindowRequestedEventArgs e)
		{
			if (Block(e.Uri))
			{
				e.Handled = true;
			}
		};
		string[] array = new string[3] { "fu1.fun", "fufu.skin", "fufu.invalid" };
		foreach (string text in array)
		{
			core.AddWebResourceRequestedFilter("*" + text + "*", CoreWebView2WebResourceContext.All);
		}
		core.WebResourceRequested += delegate(CoreWebView2 sender, CoreWebView2WebResourceRequestedEventArgs args)
		{
			if (Block(args.Request.Uri))
			{
				args.Response = sender.Environment.CreateWebResourceResponse(null, 403, "Local only", "");
			}
		};
		Attached.Add(core, new object());
	}
}
