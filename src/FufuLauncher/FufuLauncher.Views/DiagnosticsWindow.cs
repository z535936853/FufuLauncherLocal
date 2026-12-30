using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using FufuLauncher.Models;
using FufuLauncher.ViewModels;
using Microsoft.UI;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Markup;
using WinRT;
using WinRT.FufuLauncherVtableClasses;
using WinRT.Interop;
using Windows.Graphics;

namespace FufuLauncher.Views;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.Markup.IComponentConnector")]
[WinRTExposedType(typeof(FufuLauncher_Views_AboutPage_AboutPage_obj1_BindingsWinRTTypeDetails))]
public sealed class DiagnosticsWindow : Window, IComponentConnector
{
	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private interface IDiagnosticsWindow_Bindings
	{
		void Initialize();

		void Update();

		void StopTracking();

		void DisconnectUnloadedObject(int connectionId);
	}

	private interface IDiagnosticsWindow_BindingsScopeConnector
	{
		WeakReference Parent { get; set; }

		bool ContainsElement(int connectionId);

		void RegisterForElementConnection(int connectionId, IComponentConnector connector);
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	private static class XamlBindingSetters
	{
		public static void Set_Microsoft_UI_Xaml_UIElement_Visibility(UIElement obj, Visibility value)
		{
			obj.Visibility = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_InfoBar_Message(InfoBar obj, string value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = targetNullValue;
			}
			obj.Message = value ?? string.Empty;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(TextBlock obj, string value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = targetNullValue;
			}
			obj.Text = value ?? string.Empty;
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.Markup.IComponentConnector")]
	[WinRTExposedType(typeof(FufuLauncher_Views_AboutPage_AboutPage_obj1_BindingsWinRTTypeDetails))]
	private class DiagnosticsWindow_obj1_Bindings : IComponentConnector, IDiagnosticsWindow_Bindings
	{
		private delegate void InvokeFunctionDelegate(int phase);

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		private class DiagnosticsWindow_obj1_BindingsTracking
		{
			private WeakReference<DiagnosticsWindow_obj1_Bindings> weakRefToBindingObj;

			private DiagnosticsViewModel cache_ViewModel;

			private SystemDiagnosticsInfo cache_ViewModel_Info;

			public DiagnosticsWindow_obj1_BindingsTracking(DiagnosticsWindow_obj1_Bindings obj)
			{
				weakRefToBindingObj = new WeakReference<DiagnosticsWindow_obj1_Bindings>(obj);
			}

			public DiagnosticsWindow_obj1_Bindings TryGetBindingObject()
			{
				DiagnosticsWindow_obj1_Bindings target = null;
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
				UpdateChildListeners_ViewModel(null);
				UpdateChildListeners_ViewModel_Info(null);
			}

			public void PropertyChanged_ViewModel(object sender, PropertyChangedEventArgs e)
			{
				DiagnosticsWindow_obj1_Bindings diagnosticsWindow_obj1_Bindings = TryGetBindingObject();
				if (diagnosticsWindow_obj1_Bindings == null)
				{
					return;
				}
				string propertyName = e.PropertyName;
				DiagnosticsViewModel diagnosticsViewModel = sender as DiagnosticsViewModel;
				if (string.IsNullOrEmpty(propertyName))
				{
					if (diagnosticsViewModel != null)
					{
						diagnosticsWindow_obj1_Bindings.Update_ViewModel_IsLoading(diagnosticsViewModel.IsLoading, 1073741824);
						diagnosticsWindow_obj1_Bindings.Update_ViewModel_Info(diagnosticsViewModel.Info, 1073741824);
					}
				}
				else if (!(propertyName == "IsLoading"))
				{
					if (propertyName == "Info" && diagnosticsViewModel != null)
					{
						diagnosticsWindow_obj1_Bindings.Update_ViewModel_Info(diagnosticsViewModel.Info, 1073741824);
					}
				}
				else if (diagnosticsViewModel != null)
				{
					diagnosticsWindow_obj1_Bindings.Update_ViewModel_IsLoading(diagnosticsViewModel.IsLoading, 1073741824);
				}
				diagnosticsWindow_obj1_Bindings.CompleteUpdate(1073741824);
			}

			public void UpdateChildListeners_ViewModel(DiagnosticsViewModel obj)
			{
				if (obj != cache_ViewModel)
				{
					if (cache_ViewModel != null)
					{
						((INotifyPropertyChanged)cache_ViewModel).PropertyChanged -= PropertyChanged_ViewModel;
						cache_ViewModel = null;
					}
					if (obj != null)
					{
						cache_ViewModel = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_ViewModel;
					}
				}
			}

			public void PropertyChanged_ViewModel_Info(object sender, PropertyChangedEventArgs e)
			{
				DiagnosticsWindow_obj1_Bindings diagnosticsWindow_obj1_Bindings = TryGetBindingObject();
				if (diagnosticsWindow_obj1_Bindings == null)
				{
					return;
				}
				string propertyName = e.PropertyName;
				SystemDiagnosticsInfo systemDiagnosticsInfo = sender as SystemDiagnosticsInfo;
				if (string.IsNullOrEmpty(propertyName))
				{
					if (systemDiagnosticsInfo != null)
					{
						diagnosticsWindow_obj1_Bindings.Update_ViewModel_Info_Suggestion(systemDiagnosticsInfo.Suggestion, 1073741824);
						diagnosticsWindow_obj1_Bindings.Update_ViewModel_Info_NetworkRegion(systemDiagnosticsInfo.NetworkRegion, 1073741824);
						diagnosticsWindow_obj1_Bindings.Update_ViewModel_Info_NetworkStatus(systemDiagnosticsInfo.NetworkStatus, 1073741824);
						diagnosticsWindow_obj1_Bindings.Update_ViewModel_Info_DiskSpace(systemDiagnosticsInfo.DiskSpace, 1073741824);
						diagnosticsWindow_obj1_Bindings.Update_ViewModel_Info_SecurityCenterStatus(systemDiagnosticsInfo.SecurityCenterStatus, 1073741824);
						diagnosticsWindow_obj1_Bindings.Update_ViewModel_Info_TotalMemory(systemDiagnosticsInfo.TotalMemory, 1073741824);
						diagnosticsWindow_obj1_Bindings.Update_ViewModel_Info_GpuName(systemDiagnosticsInfo.GpuName, 1073741824);
						diagnosticsWindow_obj1_Bindings.Update_ViewModel_Info_CpuName(systemDiagnosticsInfo.CpuName, 1073741824);
						diagnosticsWindow_obj1_Bindings.Update_ViewModel_Info_OsVersion(systemDiagnosticsInfo.OsVersion, 1073741824);
						diagnosticsWindow_obj1_Bindings.Update_ViewModel_Info_CurrentRefreshRate(systemDiagnosticsInfo.CurrentRefreshRate, 1073741824);
						diagnosticsWindow_obj1_Bindings.Update_ViewModel_Info_ScreenResolution(systemDiagnosticsInfo.ScreenResolution, 1073741824);
					}
				}
				else
				{
					switch (propertyName)
					{
					case "Suggestion":
						if (systemDiagnosticsInfo != null)
						{
							diagnosticsWindow_obj1_Bindings.Update_ViewModel_Info_Suggestion(systemDiagnosticsInfo.Suggestion, 1073741824);
						}
						break;
					case "NetworkRegion":
						if (systemDiagnosticsInfo != null)
						{
							diagnosticsWindow_obj1_Bindings.Update_ViewModel_Info_NetworkRegion(systemDiagnosticsInfo.NetworkRegion, 1073741824);
						}
						break;
					case "NetworkStatus":
						if (systemDiagnosticsInfo != null)
						{
							diagnosticsWindow_obj1_Bindings.Update_ViewModel_Info_NetworkStatus(systemDiagnosticsInfo.NetworkStatus, 1073741824);
						}
						break;
					case "DiskSpace":
						if (systemDiagnosticsInfo != null)
						{
							diagnosticsWindow_obj1_Bindings.Update_ViewModel_Info_DiskSpace(systemDiagnosticsInfo.DiskSpace, 1073741824);
						}
						break;
					case "SecurityCenterStatus":
						if (systemDiagnosticsInfo != null)
						{
							diagnosticsWindow_obj1_Bindings.Update_ViewModel_Info_SecurityCenterStatus(systemDiagnosticsInfo.SecurityCenterStatus, 1073741824);
						}
						break;
					case "TotalMemory":
						if (systemDiagnosticsInfo != null)
						{
							diagnosticsWindow_obj1_Bindings.Update_ViewModel_Info_TotalMemory(systemDiagnosticsInfo.TotalMemory, 1073741824);
						}
						break;
					case "GpuName":
						if (systemDiagnosticsInfo != null)
						{
							diagnosticsWindow_obj1_Bindings.Update_ViewModel_Info_GpuName(systemDiagnosticsInfo.GpuName, 1073741824);
						}
						break;
					case "CpuName":
						if (systemDiagnosticsInfo != null)
						{
							diagnosticsWindow_obj1_Bindings.Update_ViewModel_Info_CpuName(systemDiagnosticsInfo.CpuName, 1073741824);
						}
						break;
					case "OsVersion":
						if (systemDiagnosticsInfo != null)
						{
							diagnosticsWindow_obj1_Bindings.Update_ViewModel_Info_OsVersion(systemDiagnosticsInfo.OsVersion, 1073741824);
						}
						break;
					case "CurrentRefreshRate":
						if (systemDiagnosticsInfo != null)
						{
							diagnosticsWindow_obj1_Bindings.Update_ViewModel_Info_CurrentRefreshRate(systemDiagnosticsInfo.CurrentRefreshRate, 1073741824);
						}
						break;
					case "ScreenResolution":
						if (systemDiagnosticsInfo != null)
						{
							diagnosticsWindow_obj1_Bindings.Update_ViewModel_Info_ScreenResolution(systemDiagnosticsInfo.ScreenResolution, 1073741824);
						}
						break;
					}
				}
				diagnosticsWindow_obj1_Bindings.CompleteUpdate(1073741824);
			}

			public void UpdateChildListeners_ViewModel_Info(SystemDiagnosticsInfo obj)
			{
				if (obj != cache_ViewModel_Info)
				{
					if (cache_ViewModel_Info != null)
					{
						((INotifyPropertyChanged)cache_ViewModel_Info).PropertyChanged -= PropertyChanged_ViewModel_Info;
						cache_ViewModel_Info = null;
					}
					if (obj != null)
					{
						cache_ViewModel_Info = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_ViewModel_Info;
					}
				}
			}
		}

		private DiagnosticsWindow dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private StackPanel obj3;

		private ScrollViewer obj4;

		private InfoBar obj5;

		private TextBlock obj6;

		private TextBlock obj7;

		private TextBlock obj8;

		private TextBlock obj9;

		private TextBlock obj10;

		private TextBlock obj11;

		private TextBlock obj12;

		private TextBlock obj13;

		private TextBlock obj14;

		private TextBlock obj15;

		private DiagnosticsWindow_obj1_BindingsTracking bindingsTracking;

		private Dictionary<string, InvokeFunctionDelegate> PendingFunctionBindings = new Dictionary<string, InvokeFunctionDelegate>();

		public DiagnosticsWindow_obj1_Bindings()
		{
			bindingsTracking = new DiagnosticsWindow_obj1_BindingsTracking(this);
		}

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 3:
				obj3 = target.As<StackPanel>();
				break;
			case 4:
				obj4 = target.As<ScrollViewer>();
				break;
			case 5:
				obj5 = target.As<InfoBar>();
				break;
			case 6:
				obj6 = target.As<TextBlock>();
				break;
			case 7:
				obj7 = target.As<TextBlock>();
				break;
			case 8:
				obj8 = target.As<TextBlock>();
				break;
			case 9:
				obj9 = target.As<TextBlock>();
				break;
			case 10:
				obj10 = target.As<TextBlock>();
				break;
			case 11:
				obj11 = target.As<TextBlock>();
				break;
			case 12:
				obj12 = target.As<TextBlock>();
				break;
			case 13:
				obj13 = target.As<TextBlock>();
				break;
			case 14:
				obj14 = target.As<TextBlock>();
				break;
			case 15:
				obj15 = target.As<TextBlock>();
				break;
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
				dataRoot = newDataRoot.As<DiagnosticsWindow>();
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

		private bool TryGet_ViewModel_IsLoading(out bool val)
		{
			if (TryGet_ViewModel(out var val2) && val2 != null)
			{
				val = val2.IsLoading;
				return true;
			}
			val = false;
			return false;
		}

		private bool TryGet_ViewModel(out DiagnosticsViewModel val)
		{
			if (TryGet_(out var val2) && val2 != null)
			{
				val = val2.ViewModel;
				return true;
			}
			val = null;
			return false;
		}

		private bool TryGet_(out DiagnosticsWindow val)
		{
			val = dataRoot;
			return true;
		}

		private void Invoke_M_ToVisible_3991729169(int phase)
		{
			if (TryGet_ViewModel_IsLoading(out var val))
			{
				Visibility value = dataRoot.ToVisible(val);
				if ((phase & -1073741823) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj3, value);
				}
			}
		}

		private void Invoke_M_ToCollapsed_3991729169(int phase)
		{
			if (TryGet_ViewModel_IsLoading(out var val))
			{
				Visibility value = dataRoot.ToCollapsed(val);
				if ((phase & -1073741823) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj4, value);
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

		private void Update_(DiagnosticsWindow obj, int phase)
		{
			if (obj != null && (phase & -1073741823) != 0)
			{
				Update_ViewModel(obj.ViewModel, phase);
				Update_M_ToVisible_3991729169(phase);
				Update_M_ToCollapsed_3991729169(phase);
			}
			CompleteUpdate(phase);
		}

		private void Update_ViewModel(DiagnosticsViewModel obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_ViewModel(obj);
			if (obj != null && (phase & -1073741823) != 0)
			{
				Update_ViewModel_IsLoading(obj.IsLoading, phase);
				Update_ViewModel_Info(obj.Info, phase);
			}
		}

		private void Update_ViewModel_IsLoading(bool obj, int phase)
		{
			Update_M_ToVisible_3991729169(phase);
			Update_M_ToCollapsed_3991729169(phase);
		}

		private void Update_M_ToVisible_3991729169(int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				PendingFunctionBindings["M_ToVisible_3991729169"] = Invoke_M_ToVisible_3991729169;
			}
		}

		private void Update_M_ToCollapsed_3991729169(int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				PendingFunctionBindings["M_ToCollapsed_3991729169"] = Invoke_M_ToCollapsed_3991729169;
			}
		}

		private void Update_ViewModel_Info(SystemDiagnosticsInfo obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_ViewModel_Info(obj);
			if (obj != null && (phase & -1073741823) != 0)
			{
				Update_ViewModel_Info_Suggestion(obj.Suggestion, phase);
				Update_ViewModel_Info_NetworkRegion(obj.NetworkRegion, phase);
				Update_ViewModel_Info_NetworkStatus(obj.NetworkStatus, phase);
				Update_ViewModel_Info_DiskSpace(obj.DiskSpace, phase);
				Update_ViewModel_Info_SecurityCenterStatus(obj.SecurityCenterStatus, phase);
				Update_ViewModel_Info_TotalMemory(obj.TotalMemory, phase);
				Update_ViewModel_Info_GpuName(obj.GpuName, phase);
				Update_ViewModel_Info_CpuName(obj.CpuName, phase);
				Update_ViewModel_Info_OsVersion(obj.OsVersion, phase);
				Update_ViewModel_Info_CurrentRefreshRate(obj.CurrentRefreshRate, phase);
				Update_ViewModel_Info_ScreenResolution(obj.ScreenResolution, phase);
			}
		}

		private void Update_ViewModel_Info_Suggestion(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_InfoBar_Message(obj5, obj, null);
			}
		}

		private void Update_ViewModel_Info_NetworkRegion(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj6, obj, null);
			}
		}

		private void Update_ViewModel_Info_NetworkStatus(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj7, obj, null);
			}
		}

		private void Update_ViewModel_Info_DiskSpace(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj8, obj, null);
			}
		}

		private void Update_ViewModel_Info_SecurityCenterStatus(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj9, obj, null);
			}
		}

		private void Update_ViewModel_Info_TotalMemory(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj10, obj, null);
			}
		}

		private void Update_ViewModel_Info_GpuName(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj11, obj, null);
			}
		}

		private void Update_ViewModel_Info_CpuName(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj12, obj, null);
			}
		}

		private void Update_ViewModel_Info_OsVersion(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj13, obj, null);
			}
		}

		private void Update_ViewModel_Info_CurrentRefreshRate(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj14, obj, null);
			}
		}

		private void Update_ViewModel_Info_ScreenResolution(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj15, obj, null);
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid AppTitleBar;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private bool _contentLoaded;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private IDiagnosticsWindow_Bindings Bindings;

	public DiagnosticsViewModel ViewModel { get; }

	public DiagnosticsWindow()
	{
		InitializeComponent();
		ViewModel = new DiagnosticsViewModel();
		base.ExtendsContentIntoTitleBar = true;
		SetTitleBar(AppTitleBar);
		try
		{
			AppWindow fromWindowId = AppWindow.GetFromWindowId(Win32Interop.GetWindowIdFromWindow(WindowNative.GetWindowHandle(this)));
			if (fromWindowId != null)
			{
				fromWindowId.Resize(new SizeInt32(600, 750));
				if (fromWindowId.Presenter is OverlappedPresenter overlappedPresenter)
				{
					overlappedPresenter.IsMaximizable = false;
				}
			}
		}
		catch
		{
		}
		ViewModel.InitializeAsync();
	}

	public Visibility ToVisible(bool isLoading)
	{
		if (!isLoading)
		{
			return Visibility.Collapsed;
		}
		return Visibility.Visible;
	}

	public Visibility ToCollapsed(bool isLoading)
	{
		if (!isLoading)
		{
			return Visibility.Visible;
		}
		return Visibility.Collapsed;
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///Views/Windows/DiagnosticsWindow.xaml");
			Application.LoadComponent(this, resourceLocator, ComponentResourceLocation.Application);
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public void Connect(int connectionId, object target)
	{
		if (connectionId == 2)
		{
			AppTitleBar = target.As<Grid>();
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
			DiagnosticsWindow_obj1_Bindings diagnosticsWindow_obj1_Bindings = new DiagnosticsWindow_obj1_Bindings();
			result = diagnosticsWindow_obj1_Bindings;
			diagnosticsWindow_obj1_Bindings.SetDataRoot(this);
			Bindings = diagnosticsWindow_obj1_Bindings;
			obj.Activated += diagnosticsWindow_obj1_Bindings.Activated;
		}
		return result;
	}
}
