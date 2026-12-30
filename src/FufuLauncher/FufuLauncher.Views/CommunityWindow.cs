using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text.Json;
using System.Threading.Tasks;
using FufuLauncher.Constants;
using FufuLauncher.Contracts.Services;
using FufuLauncher.Helpers;
using FufuLauncher.Models;
using FufuLauncher.Services;
using Microsoft.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Markup;
using Microsoft.Web.WebView2.Core;
using WinRT;
using WinRT.FufuLauncherVtableClasses;

namespace FufuLauncher.Views;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.Markup.IComponentConnector")]
[WinRTExposedType(typeof(FufuLauncher_Views_AboutPage_AboutPage_obj1_BindingsWinRTTypeDetails))]
public sealed class CommunityWindow : Window, IComponentConnector
{
	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private interface ICommunityWindow_Bindings
	{
		void Initialize();

		void Update();

		void StopTracking();

		void DisconnectUnloadedObject(int connectionId);
	}

	private interface ICommunityWindow_BindingsScopeConnector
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
	private class CommunityWindow_obj1_Bindings : IComponentConnector, ICommunityWindow_Bindings
	{
		private delegate void InvokeFunctionDelegate(int phase);

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		private class CommunityWindow_obj1_BindingsTracking
		{
			private WeakReference<CommunityWindow_obj1_Bindings> weakRefToBindingObj;

			public CommunityWindow_obj1_BindingsTracking(CommunityWindow_obj1_Bindings obj)
			{
				weakRefToBindingObj = new WeakReference<CommunityWindow_obj1_Bindings>(obj);
			}

			public CommunityWindow_obj1_Bindings TryGetBindingObject()
			{
				CommunityWindow_obj1_Bindings target = null;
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

		private CommunityWindow dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private WebView2 obj4;

		private CommunityWindow_obj1_BindingsTracking bindingsTracking;

		private Dictionary<string, InvokeFunctionDelegate> PendingFunctionBindings = new Dictionary<string, InvokeFunctionDelegate>();

		public CommunityWindow_obj1_Bindings()
		{
			bindingsTracking = new CommunityWindow_obj1_BindingsTracking(this);
		}

		public void Connect(int connectionId, object target)
		{
			if (connectionId == 4)
			{
				obj4 = target.As<WebView2>();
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
				dataRoot = newDataRoot.As<CommunityWindow>();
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

		private bool TryGet_FufuLauncher_Constants_ApiEndpoints_CommunityForumUrl(out string val)
		{
			val = "https://bbs.xcnahida.cn/";
			return true;
		}

		private void Invoke_FufuLauncher_Constants_ApiEndpoints_M_ToUri_1265776279(int phase)
		{
			if (TryGet_FufuLauncher_Constants_ApiEndpoints_CommunityForumUrl(out var val))
			{
				Uri value = ApiEndpoints.ToUri(val);
				if ((phase & -2147483647) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_WebView2_Source(obj4, value, null);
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

		private void Update_(CommunityWindow obj, int phase)
		{
			Update_FufuLauncher_Constants_ApiEndpoints_CommunityForumUrl("https://bbs.xcnahida.cn/", phase);
			Update_FufuLauncher_Constants_ApiEndpoints_M_ToUri_1265776279(phase);
			CompleteUpdate(phase);
		}

		private void Update_FufuLauncher_Constants_ApiEndpoints_CommunityForumUrl(string obj, int phase)
		{
			if (obj != null)
			{
				Update_FufuLauncher_Constants_ApiEndpoints_M_ToUri_1265776279(phase);
			}
		}

		private void Update_FufuLauncher_Constants_ApiEndpoints_M_ToUri_1265776279(int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				PendingFunctionBindings["FufuLauncher_Constants_ApiEndpoints_M_ToUri_1265776279"] = Invoke_FufuLauncher_Constants_ApiEndpoints_M_ToUri_1265776279;
			}
		}
	}

	private const string CommunityNoticeKey = "HasShownCommunityNotice";

	private const string UserDataBridgeScript = "\r\n            window.fufuApp = {\r\n                requestUserData: function() {\r\n                    return new Promise((resolve, reject) => {\r\n                        const callbackId = 'cb_' + Date.now() + '_' + Math.random().toString(36).substring(2, 11);\r\n                        \r\n                        const listener = (event) => {\r\n                            if (event.data && event.data.callbackId === callbackId) {\r\n                                window.chrome.webview.removeEventListener('message', listener);\r\n                                if (event.data.success) {\r\n                                    resolve(event.data.data);\r\n                                } else {\r\n                                    reject(new Error(event.data.error));\r\n                                }\r\n                            }\r\n                        };\r\n                        window.chrome.webview.addEventListener('message', listener);\r\n                        \r\n                        const requestPayload = {\r\n                            type: 'requestUserData',\r\n                            callbackId: callbackId\r\n                        };\r\n                        window.chrome.webview.postMessage(JSON.stringify(requestPayload));\r\n                    });\r\n                }\r\n            };\r\n        ";

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid RootGrid;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid AppTitleBar;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private WebView2 CommunityWebView;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ProgressBar LoadingBar;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button BackButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button ForwardButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button RefreshButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private bool _contentLoaded;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ICommunityWindow_Bindings Bindings;

	public CommunityWindow()
	{
		InitializeComponent();
		base.ExtendsContentIntoTitleBar = true;
		base.AppWindow.TitleBar.ButtonBackgroundColor = Colors.Transparent;
		base.AppWindow.TitleBar.ButtonInactiveBackgroundColor = Colors.Transparent;
		SetTitleBar(AppTitleBar);
		WindowManagerHelper.ResizeWithDpi(base.AppWindow, this, 1200, 800);
		WindowManagerHelper.CenterWindowOnScreen(base.AppWindow, 1200.0, 800.0);
	}

	private async void CommunityWebView_Loaded(object sender, RoutedEventArgs e)
	{
		try
		{
			await CheckAndShowFirstTimeNoticeAsync();
		}
		catch (Exception)
		{
		}
		await CommunityWebView.EnsureCoreWebView2Async();
		LocalWebPolicy.Attach(CommunityWebView.CoreWebView2);
		if (!(CommunityWebView.CoreWebView2 == null))
		{
			CommunityWebView.CoreWebView2.Settings.AreDevToolsEnabled = false;
			try
			{
				CommunityWebView.CoreWebView2.ContextMenuRequested += CoreWebView2_ContextMenuRequested;
			}
			catch (InvalidCastException)
			{
			}
			CommunityWebView.CoreWebView2.WebMessageReceived += CoreWebView2_WebMessageReceived;
			await CommunityWebView.CoreWebView2.AddScriptToExecuteOnDocumentCreatedAsync("\r\n            window.fufuApp = {\r\n                requestUserData: function() {\r\n                    return new Promise((resolve, reject) => {\r\n                        const callbackId = 'cb_' + Date.now() + '_' + Math.random().toString(36).substring(2, 11);\r\n                        \r\n                        const listener = (event) => {\r\n                            if (event.data && event.data.callbackId === callbackId) {\r\n                                window.chrome.webview.removeEventListener('message', listener);\r\n                                if (event.data.success) {\r\n                                    resolve(event.data.data);\r\n                                } else {\r\n                                    reject(new Error(event.data.error));\r\n                                }\r\n                            }\r\n                        };\r\n                        window.chrome.webview.addEventListener('message', listener);\r\n                        \r\n                        const requestPayload = {\r\n                            type: 'requestUserData',\r\n                            callbackId: callbackId\r\n                        };\r\n                        window.chrome.webview.postMessage(JSON.stringify(requestPayload));\r\n                    });\r\n                }\r\n            };\r\n        ");
			UpdateNavigationState();
		}
	}

	private async Task CheckAndShowFirstTimeNoticeAsync()
	{
		_ = 2;
		try
		{
			ILocalSettingsService localSettingsService = App.GetService<ILocalSettingsService>();
			object obj = await localSettingsService.ReadSettingAsync("HasShownCommunityNotice");
			if ((obj == null || !Convert.ToBoolean(obj)) && !(base.Content?.XamlRoot == null))
			{
				await new ContentDialog
				{
					Title = "CommunityPage_WelcomeTitle".GetLocalized(),
					Content = "CommunityPage_WelcomeDesc".GetLocalized(),
					CloseButtonText = "GotItBtn".GetLocalized(),
					XamlRoot = base.Content.XamlRoot
				}.ShowAsync();
				await localSettingsService.SaveSettingAsync("HasShownCommunityNotice", value: true);
			}
		}
		catch (Exception)
		{
		}
	}

	private async void CoreWebView2_WebMessageReceived(object sender, CoreWebView2WebMessageReceivedEventArgs e)
	{
		_ = 1;
		try
		{
			string text = e.TryGetWebMessageAsString();
			if (string.IsNullOrEmpty(text))
			{
				return;
			}
			JsonElement jsonElement = JsonSerializer.Deserialize<JsonElement>(text);
			if (!jsonElement.TryGetProperty("type", out var value) || !(value.GetString() == "requestUserData"))
			{
				return;
			}
			string callbackId = jsonElement.GetProperty("callbackId").GetString() ?? string.Empty;
			(string Mid, string Uid, string Nickname) userData = await RetrieveUserDataAsync();
			string localized = "CommunityPage_Unknown".GetLocalized();
			string[] obj = new string[9]
			{
				"CommunityPage_DataRequest".GetLocalized(),
				"\n\nMID: ",
				null,
				null,
				null,
				null,
				null,
				null,
				null
			};
			string text2;
			if (!string.IsNullOrEmpty(userData.Mid))
			{
				(text2, _, _) = userData;
			}
			else
			{
				text2 = localized;
			}
			obj[2] = text2;
			obj[3] = "\nUID: ";
			obj[4] = (string.IsNullOrEmpty(userData.Uid) ? localized : userData.Uid);
			obj[5] = "\n";
			obj[6] = string.Format("CommunityPage_AccountNickname_Format".GetLocalized(), string.IsNullOrEmpty(userData.Nickname) ? localized : userData.Nickname);
			obj[7] = "\n\n";
			obj[8] = "CommunityPage_ConsentPrompt".GetLocalized();
			string content = string.Concat(obj);
			if (!(base.Content?.XamlRoot == null))
			{
				if (await new ContentDialog
				{
					Title = "CommunityPage_AuthTitle".GetLocalized(),
					Content = content,
					PrimaryButtonText = "CommunityPage_Agree".GetLocalized(),
					CloseButtonText = "CommunityPage_Deny".GetLocalized(),
					XamlRoot = base.Content.XamlRoot
				}.ShowAsync() == ContentDialogResult.Primary)
				{
					var value2 = new
					{
						callbackId = callbackId,
						success = true,
						data = new
						{
							mid = userData.Mid,
							uid = userData.Uid,
							nickname = userData.Nickname
						}
					};
					CommunityWebView.CoreWebView2.PostWebMessageAsJson(JsonSerializer.Serialize(value2));
				}
				else
				{
					var value3 = new
					{
						callbackId = callbackId,
						success = false,
						error = "User denied the authorization request."
					};
					CommunityWebView.CoreWebView2.PostWebMessageAsJson(JsonSerializer.Serialize(value3));
				}
			}
		}
		catch (Exception)
		{
		}
	}

	private async Task<(string Mid, string Uid, string Nickname)> RetrieveUserDataAsync()
	{
		string mid = string.Empty;
		string uid = string.Empty;
		string nickname = string.Empty;
		try
		{
			AccountManager service = App.GetService<AccountManager>();
			AccountEntry activeAccountEntry = service.GetActiveAccountEntry();
			if (activeAccountEntry != null)
			{
				uid = activeAccountEntry.GameUid ?? string.Empty;
				nickname = activeAccountEntry.Nickname ?? string.Empty;
				Dictionary<string, string> dictionary = await service.LoadCookiesAsync(activeAccountEntry.Id);
				if (dictionary != null && dictionary.TryGetValue("mid", out var value))
				{
					mid = value ?? string.Empty;
				}
			}
		}
		catch (Exception)
		{
		}
		return (Mid: mid, Uid: uid, Nickname: nickname);
	}

	private void CommunityWebView_NavigationStarting(WebView2 sender, CoreWebView2NavigationStartingEventArgs args)
	{
		LoadingBar.Visibility = Visibility.Visible;
	}

	private void CommunityWebView_NavigationCompleted(WebView2 sender, CoreWebView2NavigationCompletedEventArgs args)
	{
		LoadingBar.Visibility = Visibility.Collapsed;
		UpdateNavigationState();
	}

	private void UpdateNavigationState()
	{
		CoreWebView2 coreWebView = CommunityWebView.CoreWebView2;
		BackButton.IsEnabled = coreWebView != null && coreWebView.CanGoBack;
		ForwardButton.IsEnabled = coreWebView != null && coreWebView.CanGoForward;
	}

	private void CoreWebView2_ContextMenuRequested(CoreWebView2 sender, CoreWebView2ContextMenuRequestedEventArgs args)
	{
		IList<CoreWebView2ContextMenuItem> menuItems = args.MenuItems;
		List<CoreWebView2ContextMenuItem> list = new List<CoreWebView2ContextMenuItem>();
		foreach (CoreWebView2ContextMenuItem item in menuItems)
		{
			if (item.Name == "copy" || item.Name == "paste" || item.Name == "cut" || item.Name == "selectAll")
			{
				list.Add(item);
			}
		}
		menuItems.Clear();
		foreach (CoreWebView2ContextMenuItem item2 in list)
		{
			menuItems.Add(item2);
		}
	}

	private void BackButton_Click(object sender, RoutedEventArgs e)
	{
		if (CommunityWebView.CanGoBack)
		{
			CommunityWebView.GoBack();
		}
	}

	private void ForwardButton_Click(object sender, RoutedEventArgs e)
	{
		if (CommunityWebView.CanGoForward)
		{
			CommunityWebView.GoForward();
		}
	}

	private async void RefreshButton_Click(object sender, RoutedEventArgs e)
	{
		if (CommunityWebView.CoreWebView2 == null)
		{
			await CommunityWebView.EnsureCoreWebView2Async();
			LocalWebPolicy.Attach(CommunityWebView.CoreWebView2);
		}
		CommunityWebView.Reload();
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///Views/Windows/CommunityWindow.xaml");
			Application.LoadComponent(this, resourceLocator, ComponentResourceLocation.Application);
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public void Connect(int connectionId, object target)
	{
		switch (connectionId)
		{
		case 2:
			RootGrid = target.As<Grid>();
			break;
		case 3:
			AppTitleBar = target.As<Grid>();
			break;
		case 4:
			CommunityWebView = target.As<WebView2>();
			CommunityWebView.Loaded += CommunityWebView_Loaded;
			CommunityWebView.NavigationStarting += CommunityWebView_NavigationStarting;
			CommunityWebView.NavigationCompleted += CommunityWebView_NavigationCompleted;
			break;
		case 5:
			LoadingBar = target.As<ProgressBar>();
			break;
		case 6:
			BackButton = target.As<Button>();
			BackButton.Click += BackButton_Click;
			break;
		case 7:
			ForwardButton = target.As<Button>();
			ForwardButton.Click += ForwardButton_Click;
			break;
		case 8:
			RefreshButton = target.As<Button>();
			RefreshButton.Click += RefreshButton_Click;
			break;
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
			CommunityWindow_obj1_Bindings communityWindow_obj1_Bindings = new CommunityWindow_obj1_Bindings();
			result = communityWindow_obj1_Bindings;
			communityWindow_obj1_Bindings.SetDataRoot(this);
			Bindings = communityWindow_obj1_Bindings;
			obj.Activated += communityWindow_obj1_Bindings.Activated;
		}
		return result;
	}
}
