using System;
using System.Net;

namespace FufuLauncher;

internal sealed class LocalNetworkPolicy(IWebProxy original) : IWebProxy
{
	private static readonly Uri NoRoute = new Uri("http://127.0.0.1:0");

	public ICredentials? Credentials
	{
		get
		{
			return original.Credentials;
		}
		set
		{
			original.Credentials = value;
		}
	}

	internal static bool IsVendor(Uri uri)
	{
		if (uri.Scheme == "offline")
		{
			return true;
		}
		string text = uri.IdnHost.TrimEnd('.').ToLowerInvariant();
		bool flag;
		switch (text)
		{
		case "fufu.skin":
		case "fu1.fun":
		case "fufu.invalid":
			flag = true;
			break;
		default:
			flag = false;
			break;
		}
		if (!flag && !text.EndsWith(".fufu.skin", StringComparison.Ordinal) && !text.EndsWith(".fu1.fun", StringComparison.Ordinal))
		{
			return text.EndsWith(".fufu.invalid", StringComparison.Ordinal);
		}
		return true;
	}

	private static bool Denied(Uri uri)
	{
		if (!LocalProfile.Preview)
		{
			return IsVendor(uri);
		}
		return true;
	}

	public Uri? GetProxy(Uri destination)
	{
		if (!Denied(destination))
		{
			return original.GetProxy(destination);
		}
		return NoRoute;
	}

	public bool IsBypassed(Uri host)
	{
		if (!Denied(host))
		{
			return original.IsBypassed(host);
		}
		return false;
	}
}
