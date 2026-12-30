using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using FufuLauncher.Constants;
using FufuLauncher.Contracts.Services;
using FufuLauncher.Helpers;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.Media;
using WinRT;
using WinRT.FufuLauncherVtableClasses;
using WinUIEx;

namespace FufuLauncher.Views;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.Markup.IComponentConnector")]
[WinRTExposedType(typeof(FufuLauncher_Views_AboutPage_AboutPage_obj1_BindingsWinRTTypeDetails))]
public sealed class StarPromptWindow : WindowEx, IComponentConnector
{
	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private interface IStarPromptWindow_Bindings
	{
		void Initialize();

		void Update();

		void StopTracking();

		void DisconnectUnloadedObject(int connectionId);
	}

	private interface IStarPromptWindow_BindingsScopeConnector
	{
		WeakReference Parent { get; set; }

		bool ContainsElement(int connectionId);

		void RegisterForElementConnection(int connectionId, IComponentConnector connector);
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	private static class XamlBindingSetters
	{
		public static void Set_Microsoft_UI_Xaml_Controls_HyperlinkButton_NavigateUri(HyperlinkButton obj, Uri value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = (Uri)XamlBindingHelper.ConvertValue(typeof(Uri), targetNullValue);
			}
			obj.NavigateUri = value;
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.Markup.IComponentConnector")]
	[WinRTExposedType(typeof(FufuLauncher_Views_AboutPage_AboutPage_obj1_BindingsWinRTTypeDetails))]
	private class StarPromptWindow_obj1_Bindings : IComponentConnector, IStarPromptWindow_Bindings
	{
		private delegate void InvokeFunctionDelegate(int phase);

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		private class StarPromptWindow_obj1_BindingsTracking
		{
			private WeakReference<StarPromptWindow_obj1_Bindings> weakRefToBindingObj;

			public StarPromptWindow_obj1_BindingsTracking(StarPromptWindow_obj1_Bindings obj)
			{
				weakRefToBindingObj = new WeakReference<StarPromptWindow_obj1_Bindings>(obj);
			}

			public StarPromptWindow_obj1_Bindings TryGetBindingObject()
			{
				StarPromptWindow_obj1_Bindings target = null;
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

		private StarPromptWindow dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private HyperlinkButton obj5;

		private StarPromptWindow_obj1_BindingsTracking bindingsTracking;

		private Dictionary<string, InvokeFunctionDelegate> PendingFunctionBindings = new Dictionary<string, InvokeFunctionDelegate>();

		public StarPromptWindow_obj1_Bindings()
		{
			bindingsTracking = new StarPromptWindow_obj1_BindingsTracking(this);
		}

		public void Connect(int connectionId, object target)
		{
			if (connectionId == 5)
			{
				obj5 = target.As<HyperlinkButton>();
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
				dataRoot = newDataRoot.As<StarPromptWindow>();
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

		private bool TryGet_FufuLauncher_Constants_ApiEndpoints_GithubRepoUrl(out string val)
		{
			val = "https://github.com/FufuLauncher/FufuLauncher";
			return true;
		}

		private void Invoke_FufuLauncher_Constants_ApiEndpoints_M_ToUri_4050798548(int phase)
		{
			if (TryGet_FufuLauncher_Constants_ApiEndpoints_GithubRepoUrl(out var val))
			{
				Uri value = ApiEndpoints.ToUri(val);
				if ((phase & -2147483647) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_HyperlinkButton_NavigateUri(obj5, value, null);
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

		private void Update_(StarPromptWindow obj, int phase)
		{
			Update_FufuLauncher_Constants_ApiEndpoints_GithubRepoUrl("https://github.com/FufuLauncher/FufuLauncher", phase);
			Update_FufuLauncher_Constants_ApiEndpoints_M_ToUri_4050798548(phase);
			CompleteUpdate(phase);
		}

		private void Update_FufuLauncher_Constants_ApiEndpoints_GithubRepoUrl(string obj, int phase)
		{
			if (obj != null)
			{
				Update_FufuLauncher_Constants_ApiEndpoints_M_ToUri_4050798548(phase);
			}
		}

		private void Update_FufuLauncher_Constants_ApiEndpoints_M_ToUri_4050798548(int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				PendingFunctionBindings["FufuLauncher_Constants_ApiEndpoints_M_ToUri_4050798548"] = Invoke_FufuLauncher_Constants_ApiEndpoints_M_ToUri_4050798548;
			}
		}
	}

	private readonly ILocalSettingsService _settingsService;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid AppTitleBar;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private bool _contentLoaded;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private IStarPromptWindow_Bindings Bindings;

	public StarPromptWindow(ILocalSettingsService settingsService)
	{
		InitializeComponent();
		_settingsService = settingsService;
		base.ExtendsContentIntoTitleBar = true;
		SetTitleBar(AppTitleBar);
		base.SystemBackdrop = new MicaBackdrop();
		base.Width = 500.0;
		base.Height = 320.0;
		WindowManagerHelper.CenterWindowOnScreen(base.AppWindow, base.Width, base.Height);
	}

	private async void RemindLater_Click(object sender, RoutedEventArgs e)
	{
		await _settingsService.SaveSettingAsync("NextStarPromptDate", DateTime.Now.AddDays(1.0).ToString("O"));
		Close();
	}

	private async void GotIt_Click(object sender, RoutedEventArgs e)
	{
		await _settingsService.SaveSettingAsync("StarPromptDismissed", value: true);
		Close();
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///Views/Windows/StarPromptWindow.xaml");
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
			AppTitleBar = target.As<Grid>();
			break;
		case 3:
			target.As<Button>().Click += RemindLater_Click;
			break;
		case 4:
			target.As<Button>().Click += GotIt_Click;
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
			WindowEx obj = (WindowEx)target;
			StarPromptWindow_obj1_Bindings starPromptWindow_obj1_Bindings = new StarPromptWindow_obj1_Bindings();
			result = starPromptWindow_obj1_Bindings;
			starPromptWindow_obj1_Bindings.SetDataRoot(this);
			Bindings = starPromptWindow_obj1_Bindings;
			obj.Activated += starPromptWindow_obj1_Bindings.Activated;
		}
		return result;
	}
}
