using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;
using FufuLauncher.Constants;
using Microsoft.UI;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Markup;
using Microsoft.Web.WebView2.Core;
using WinRT;
using WinRT.FufuLauncherVtableClasses;
using WinRT.Interop;
using Windows.Graphics;

namespace FufuLauncher.Views;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.Markup.IComponentConnector")]
[WinRTExposedType(typeof(FufuLauncher_Views_AboutPage_AboutPage_obj1_BindingsWinRTTypeDetails))]
public sealed class HoyolabCheckinWindow : Window, IComponentConnector
{
	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private interface IHoyolabCheckinWindow_Bindings
	{
		void Initialize();

		void Update();

		void StopTracking();

		void DisconnectUnloadedObject(int connectionId);
	}

	private interface IHoyolabCheckinWindow_BindingsScopeConnector
	{
		WeakReference Parent { get; set; }

		bool ContainsElement(int connectionId);

		void RegisterForElementConnection(int connectionId, IComponentConnector connector);
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	private static class XamlBindingSetters
	{
		public static void Set_Microsoft_UI_Xaml_Controls_WebView2_Source(WebView2 obj, Uri value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = (Uri)XamlBindingHelper.ConvertValue(typeof(Uri), targetNullValue);
			}
			obj.Source = value;
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.Markup.IComponentConnector")]
	[WinRTExposedType(typeof(FufuLauncher_Views_AboutPage_AboutPage_obj1_BindingsWinRTTypeDetails))]
	private class HoyolabCheckinWindow_obj1_Bindings : IComponentConnector, IHoyolabCheckinWindow_Bindings
	{
		private delegate void InvokeFunctionDelegate(int phase);

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		private class HoyolabCheckinWindow_obj1_BindingsTracking
		{
			private WeakReference<HoyolabCheckinWindow_obj1_Bindings> weakRefToBindingObj;

			public HoyolabCheckinWindow_obj1_BindingsTracking(HoyolabCheckinWindow_obj1_Bindings obj)
			{
				weakRefToBindingObj = new WeakReference<HoyolabCheckinWindow_obj1_Bindings>(obj);
			}

			public HoyolabCheckinWindow_obj1_Bindings TryGetBindingObject()
			{
				HoyolabCheckinWindow_obj1_Bindings target = null;
				if (weakRefToBindingObj != null)
				{
					weakRefToBindingObj.TryGetTarget(out target);
					if (target == null)
					{
						weakRefToBindingObj = null;
						ReleaseAllListeners();
					}
				}
				return target;
			}

			public void ReleaseAllListeners()
			{
			}
		}

		private HoyolabCheckinWindow dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private WebView2 obj2;

		private HoyolabCheckinWindow_obj1_BindingsTracking bindingsTracking;

		private Dictionary<string, InvokeFunctionDelegate> PendingFunctionBindings = new Dictionary<string, InvokeFunctionDelegate>();

		public HoyolabCheckinWindow_obj1_Bindings()
		{
			bindingsTracking = new HoyolabCheckinWindow_obj1_BindingsTracking(this);
		}

		public void Connect(int connectionId, object target)
		{
			if (connectionId == 2)
			{
				obj2 = target.As<WebView2>();
			}
		}

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		public IComponentConnector GetBindingConnector(int connectionId, object target)
		{
			return null;
		}

		public void Initialize()
		{
			if (!initialized)
			{
				Update();
			}
		}

		public void Update()
		{
			Update_(dataRoot, int.MinValue);
			initialized = true;
		}

		public void StopTracking()
		{
			bindingsTracking.ReleaseAllListeners();
			initialized = false;
		}

		public void DisconnectUnloadedObject(int connectionId)
		{
			throw new ArgumentException("No unloadable elements to disconnect.");
		}

		public bool SetDataRoot(object newDataRoot)
		{
			bindingsTracking.ReleaseAllListeners();
			if (newDataRoot != null)
			{
				dataRoot = newDataRoot.As<HoyolabCheckinWindow>();
				return true;
			}
			return false;
		}

		public void Activated(object obj, WindowActivatedEventArgs data)
		{
			Initialize();
		}

		public void Loading(FrameworkElement src, object data)
		{
			Initialize();
		}

		private bool TryGet_FufuLauncher_Constants_ApiEndpoints_HoyolabSigninSeaFullscreenUrl(out string val)
		{
			val = "https://act.hoyolab.com/ys/event/signin-sea-v3/index.html?act_id=e202102251931481&hyl_auth_required=true&hyl_presentation_style=fullscreen&utm_source=hoyolab&utm_medium=tools&lang=zh-cn&bbs_theme=dark&bbs_theme_device=1";
			return true;
		}

		private void Invoke_FufuLauncher_Constants_ApiEndpoints_M_ToUri_1476609493(int phase)
		{
			if (TryGet_FufuLauncher_Constants_ApiEndpoints_HoyolabSigninSeaFullscreenUrl(out var val))
			{
				Uri value = ApiEndpoints.ToUri(val);
				if ((phase & -2147483647) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_WebView2_Source(obj2, value, null);
				}
			}
		}

		private void CompleteUpdate(int phase)
		{
			Dictionary<string, InvokeFunctionDelegate> pendingFunctionBindings = PendingFunctionBindings;
			PendingFunctionBindings = new Dictionary<string, InvokeFunctionDelegate>();
			foreach (InvokeFunctionDelegate value in pendingFunctionBindings.Values)
			{
				value(phase);
			}
		}

		private void Update_(HoyolabCheckinWindow obj, int phase)
		{
			Update_FufuLauncher_Constants_ApiEndpoints_HoyolabSigninSeaFullscreenUrl("https://act.hoyolab.com/ys/event/signin-sea-v3/index.html?act_id=e202102251931481&hyl_auth_required=true&hyl_presentation_style=fullscreen&utm_source=hoyolab&utm_medium=tools&lang=zh-cn&bbs_theme=dark&bbs_theme_device=1", phase);
			Update_FufuLauncher_Constants_ApiEndpoints_M_ToUri_1476609493(phase);
			CompleteUpdate(phase);
		}

		private void Update_FufuLauncher_Constants_ApiEndpoints_HoyolabSigninSeaFullscreenUrl(string obj, int phase)
		{
			if (obj != null)
			{
				Update_FufuLauncher_Constants_ApiEndpoints_M_ToUri_1476609493(phase);
			}
		}

		private void Update_FufuLauncher_Constants_ApiEndpoints_M_ToUri_1476609493(int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				PendingFunctionBindings["FufuLauncher_Constants_ApiEndpoints_M_ToUri_1476609493"] = Invoke_FufuLauncher_Constants_ApiEndpoints_M_ToUri_1476609493;
			}
		}
	}

	private readonly string _rawCookie;

	private AppWindow _appWindow;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private WebView2 CheckinWebView;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private bool _contentLoaded;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private IHoyolabCheckinWindow_Bindings Bindings;

	public HoyolabCheckinWindow(string cookie)
	{
		InitializeComponent();
		_rawCookie = cookie;
		WindowId windowIdFromWindow = Win32Interop.GetWindowIdFromWindow(WindowNative.GetWindowHandle(this));
		_appWindow = AppWindow.GetFromWindowId(windowIdFromWindow);
		_appWindow.IsShownInSwitchers = false;
		_appWindow.MoveAndResize(new RectInt32(-10000, -10000, 1, 1));
		base.Activated += delegate
		{
			if (_appWindow.Presenter is OverlappedPresenter overlappedPresenter)
			{
				overlappedPresenter.Minimize();
			}
		};
		InitializeAsync();
	}

	private async Task InitializeAsync()
	{
		await CheckinWebView.EnsureCoreWebView2Async();
		LocalWebPolicy.Attach(CheckinWebView.CoreWebView2);
		if (!string.IsNullOrEmpty(_rawCookie))
		{
			CoreWebView2CookieManager cookieManager = CheckinWebView.CoreWebView2.CookieManager;
			string[] overseaCookieDomains = ApiEndpoints.OverseaCookieDomains;
			string[] array = _rawCookie.Split(';', StringSplitOptions.RemoveEmptyEntries);
			string[] array2 = overseaCookieDomains;
			foreach (string domain in array2)
			{
				string[] array3 = array;
				for (int j = 0; j < array3.Length; j++)
				{
					string[] array4 = array3[j].Trim().Split('=', 2);
					if (array4.Length == 2)
					{
						CoreWebView2Cookie cookie = cookieManager.CreateCookie(array4[0], array4[1], domain, "/");
						cookieManager.AddOrUpdateCookie(cookie);
					}
				}
			}
		}
		CheckinWebView.CoreWebView2.Navigate("https://act.hoyolab.com/ys/event/signin-sea-v3/index.html?act_id=e202102251931481&lang=zh-cn");
		CheckinWebView.NavigationCompleted += OnNavigationCompleted;
	}

	private async void OnNavigationCompleted(object sender, CoreWebView2NavigationCompletedEventArgs args)
	{
		if (!args.IsSuccess)
		{
			return;
		}
		WebView2 webView = sender as WebView2;
		if (!(webView == null))
		{
			await Task.Delay(5000);
			string javaScript = "(async function() { \r\n                const divs = document.querySelectorAll('div');\r\n                for (const el of divs) {\r\n                    const dot = el.querySelector('span');\r\n                    if (dot && window.getComputedStyle(dot).display !== 'none') {\r\n                        let p = dot.parentElement;\r\n                        while (p && p !== document.body) {\r\n                            if (p.textContent.includes('第') && p.querySelector('img')) {\r\n                                p.click();\r\n                                return 'SUCCESS';\r\n                            }\r\n                            p = p.parentElement;\r\n                        }\r\n                    }\r\n                }\r\n                return 'NOT_FOUND';\r\n            })()";
			try
			{
				await webView.CoreWebView2.ExecuteScriptAsync(javaScript);
			}
			catch
			{
			}
			await Task.Delay(3000);
			Close();
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///Views/Windows/HoyolabCheckinWindow.xaml");
			Application.LoadComponent(this, resourceLocator, ComponentResourceLocation.Application);
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public void Connect(int connectionId, object target)
	{
		if (connectionId == 2)
		{
			CheckinWebView = target.As<WebView2>();
		}
		_contentLoaded = true;
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public IComponentConnector GetBindingConnector(int connectionId, object target)
	{
		IComponentConnector result = null;
		if (connectionId == 1)
		{
			Window obj = (Window)target;
			HoyolabCheckinWindow_obj1_Bindings hoyolabCheckinWindow_obj1_Bindings = new HoyolabCheckinWindow_obj1_Bindings();
			result = hoyolabCheckinWindow_obj1_Bindings;
			hoyolabCheckinWindow_obj1_Bindings.SetDataRoot(this);
			Bindings = hoyolabCheckinWindow_obj1_Bindings;
			obj.Activated += hoyolabCheckinWindow_obj1_Bindings.Activated;
		}
		return result;
	}
}
