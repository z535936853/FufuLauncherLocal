using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows.Input;
using CommunityToolkit.Mvvm.Input;
using FufuLauncher.ViewModels;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Animation;
using WinRT;
using WinRT.FufuLauncherVtableClasses;
using Windows.System;

namespace FufuLauncher.Views;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.IUIElementOverrides")]
[WinRTExposedType(typeof(FufuLauncher_Views_PluginPageWinRTTypeDetails))]
public sealed class OtherPage : Page, IComponentConnector
{
	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private interface IOtherPage_Bindings
	{
		void Initialize();

		void Update();

		void StopTracking();

		void DisconnectUnloadedObject(int connectionId);
	}

	private interface IOtherPage_BindingsScopeConnector
	{
		WeakReference Parent { get; set; }

		bool ContainsElement(int connectionId);

		void RegisterForElementConnection(int connectionId, IComponentConnector connector);
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	private static class XamlBindingSetters
	{
		public static void Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(TextBlock obj, string value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = targetNullValue;
			}
			obj.Text = value ?? string.Empty;
		}

		public static void Set_Microsoft_UI_Xaml_UIElement_Visibility(UIElement obj, Visibility value)
		{
			obj.Visibility = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_Command(ButtonBase obj, ICommand value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = (ICommand)XamlBindingHelper.ConvertValue(typeof(ICommand), targetNullValue);
			}
			obj.Command = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_TextBox_Text(TextBox obj, string value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = targetNullValue;
			}
			obj.Text = value ?? string.Empty;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_ToggleSwitch_IsOn(ToggleSwitch obj, bool value)
		{
			obj.IsOn = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_Control_IsEnabled(Control obj, bool value)
		{
			obj.IsEnabled = value;
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.Markup.IComponentConnector")]
	[WinRTExposedType(typeof(FufuLauncher_Views_AboutPage_AboutPage_obj1_BindingsWinRTTypeDetails))]
	private class OtherPage_obj1_Bindings : IComponentConnector, IOtherPage_Bindings
	{
		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		private class OtherPage_obj1_BindingsTracking
		{
			private WeakReference<OtherPage_obj1_Bindings> weakRefToBindingObj;

			private OtherViewModel cache_ViewModel;

			public OtherPage_obj1_BindingsTracking(OtherPage_obj1_Bindings obj)
			{
				weakRefToBindingObj = new WeakReference<OtherPage_obj1_Bindings>(obj);
			}

			public OtherPage_obj1_Bindings TryGetBindingObject()
			{
				OtherPage_obj1_Bindings target = null;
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
			}

			public void PropertyChanged_ViewModel(object sender, PropertyChangedEventArgs e)
			{
				OtherPage_obj1_Bindings otherPage_obj1_Bindings = TryGetBindingObject();
				if (otherPage_obj1_Bindings == null)
				{
					return;
				}
				string propertyName = e.PropertyName;
				OtherViewModel otherViewModel = sender as OtherViewModel;
				if (string.IsNullOrEmpty(propertyName))
				{
					if (otherViewModel != null)
					{
						otherPage_obj1_Bindings.Update_ViewModel_StatusMessage(otherViewModel.StatusMessage, 1073741824);
						otherPage_obj1_Bindings.Update_ViewModel_ClickKey(otherViewModel.ClickKey, 1073741824);
						otherPage_obj1_Bindings.Update_ViewModel_StopKey(otherViewModel.StopKey, 1073741824);
						otherPage_obj1_Bindings.Update_ViewModel_TriggerKey(otherViewModel.TriggerKey, 1073741824);
						otherPage_obj1_Bindings.Update_ViewModel_IsMouseLeftClickerEnabled(otherViewModel.IsMouseLeftClickerEnabled, 1073741824);
						otherPage_obj1_Bindings.Update_ViewModel_IsMouseRightClickerEnabled(otherViewModel.IsMouseRightClickerEnabled, 1073741824);
						otherPage_obj1_Bindings.Update_ViewModel_IsAutoClickerEnabled(otherViewModel.IsAutoClickerEnabled, 1073741824);
						otherPage_obj1_Bindings.Update_ViewModel_IsAdditionalProgramEnabled(otherViewModel.IsAdditionalProgramEnabled, 1073741824);
						otherPage_obj1_Bindings.Update_ViewModel_AdditionalProgramPath(otherViewModel.AdditionalProgramPath, 1073741824);
						otherPage_obj1_Bindings.Update_ViewModel_IsApplyButtonEnabled(otherViewModel.IsApplyButtonEnabled, 1073741824);
					}
				}
				else
				{
					if (propertyName == null)
					{
						return;
					}
					switch (propertyName.Length)
					{
					case 26:
						switch (propertyName[2])
						{
						case 'M':
							if (propertyName == "IsMouseRightClickerEnabled" && otherViewModel != null)
							{
								otherPage_obj1_Bindings.Update_ViewModel_IsMouseRightClickerEnabled(otherViewModel.IsMouseRightClickerEnabled, 1073741824);
							}
							break;
						case 'A':
							if (propertyName == "IsAdditionalProgramEnabled" && otherViewModel != null)
							{
								otherPage_obj1_Bindings.Update_ViewModel_IsAdditionalProgramEnabled(otherViewModel.IsAdditionalProgramEnabled, 1073741824);
							}
							break;
						}
						break;
					case 20:
						switch (propertyName[3])
						{
						case 'u':
							if (propertyName == "IsAutoClickerEnabled" && otherViewModel != null)
							{
								otherPage_obj1_Bindings.Update_ViewModel_IsAutoClickerEnabled(otherViewModel.IsAutoClickerEnabled, 1073741824);
							}
							break;
						case 'p':
							if (propertyName == "IsApplyButtonEnabled" && otherViewModel != null)
							{
								otherPage_obj1_Bindings.Update_ViewModel_IsApplyButtonEnabled(otherViewModel.IsApplyButtonEnabled, 1073741824);
							}
							break;
						}
						break;
					case 13:
						if (propertyName == "StatusMessage" && otherViewModel != null)
						{
							otherPage_obj1_Bindings.Update_ViewModel_StatusMessage(otherViewModel.StatusMessage, 1073741824);
						}
						break;
					case 8:
						if (propertyName == "ClickKey" && otherViewModel != null)
						{
							otherPage_obj1_Bindings.Update_ViewModel_ClickKey(otherViewModel.ClickKey, 1073741824);
						}
						break;
					case 7:
						if (propertyName == "StopKey" && otherViewModel != null)
						{
							otherPage_obj1_Bindings.Update_ViewModel_StopKey(otherViewModel.StopKey, 1073741824);
						}
						break;
					case 10:
						if (propertyName == "TriggerKey" && otherViewModel != null)
						{
							otherPage_obj1_Bindings.Update_ViewModel_TriggerKey(otherViewModel.TriggerKey, 1073741824);
						}
						break;
					case 25:
						if (propertyName == "IsMouseLeftClickerEnabled" && otherViewModel != null)
						{
							otherPage_obj1_Bindings.Update_ViewModel_IsMouseLeftClickerEnabled(otherViewModel.IsMouseLeftClickerEnabled, 1073741824);
						}
						break;
					case 21:
						if (propertyName == "AdditionalProgramPath" && otherViewModel != null)
						{
							otherPage_obj1_Bindings.Update_ViewModel_AdditionalProgramPath(otherViewModel.AdditionalProgramPath, 1073741824);
						}
						break;
					}
				}
			}

			public void UpdateChildListeners_ViewModel(OtherViewModel obj)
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

			public void RegisterTwoWayListener_9(TextBox sourceObject)
			{
				sourceObject.LostFocus += delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_9_Text();
				};
			}

			public void RegisterTwoWayListener_11(TextBox sourceObject)
			{
				sourceObject.LostFocus += delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_11_Text();
				};
			}

			public void RegisterTwoWayListener_13(TextBox sourceObject)
			{
				sourceObject.LostFocus += delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_13_Text();
				};
			}

			public void RegisterTwoWayListener_15(ToggleSwitch sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(ToggleSwitch.IsOnProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_15_IsOn();
				});
			}

			public void RegisterTwoWayListener_16(ToggleSwitch sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(ToggleSwitch.IsOnProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_16_IsOn();
				});
			}

			public void RegisterTwoWayListener_17(ToggleSwitch sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(ToggleSwitch.IsOnProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_17_IsOn();
				});
			}

			public void RegisterTwoWayListener_19(TextBox sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(TextBox.TextProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_19_Text();
				});
			}

			public void RegisterTwoWayListener_22(ToggleSwitch sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(ToggleSwitch.IsOnProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_22_IsOn();
				});
			}
		}

		private OtherPage dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private ResourceDictionary localResources;

		private WeakReference<FrameworkElement> converterLookupRoot;

		private TextBlock obj6;

		private Button obj7;

		private Button obj8;

		private TextBox obj9;

		private Button obj10;

		private TextBox obj11;

		private Button obj12;

		private TextBox obj13;

		private Button obj14;

		private ToggleSwitch obj15;

		private ToggleSwitch obj16;

		private ToggleSwitch obj17;

		private ContentControl obj18;

		private TextBox obj19;

		private Button obj20;

		private Button obj21;

		private ToggleSwitch obj22;

		private OtherPage_obj1_BindingsTracking bindingsTracking;

		public OtherPage_obj1_Bindings()
		{
			bindingsTracking = new OtherPage_obj1_BindingsTracking(this);
		}

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 6:
				obj6 = target.As<TextBlock>();
				break;
			case 7:
				obj7 = target.As<Button>();
				break;
			case 8:
				obj8 = target.As<Button>();
				break;
			case 9:
				obj9 = target.As<TextBox>();
				bindingsTracking.RegisterTwoWayListener_9(obj9);
				break;
			case 10:
				obj10 = target.As<Button>();
				break;
			case 11:
				obj11 = target.As<TextBox>();
				bindingsTracking.RegisterTwoWayListener_11(obj11);
				break;
			case 12:
				obj12 = target.As<Button>();
				break;
			case 13:
				obj13 = target.As<TextBox>();
				bindingsTracking.RegisterTwoWayListener_13(obj13);
				break;
			case 14:
				obj14 = target.As<Button>();
				break;
			case 15:
				obj15 = target.As<ToggleSwitch>();
				bindingsTracking.RegisterTwoWayListener_15(obj15);
				break;
			case 16:
				obj16 = target.As<ToggleSwitch>();
				bindingsTracking.RegisterTwoWayListener_16(obj16);
				break;
			case 17:
				obj17 = target.As<ToggleSwitch>();
				bindingsTracking.RegisterTwoWayListener_17(obj17);
				break;
			case 18:
				obj18 = target.As<ContentControl>();
				break;
			case 19:
				obj19 = target.As<TextBox>();
				bindingsTracking.RegisterTwoWayListener_19(obj19);
				break;
			case 20:
				obj20 = target.As<Button>();
				break;
			case 21:
				obj21 = target.As<Button>();
				break;
			case 22:
				obj22 = target.As<ToggleSwitch>();
				bindingsTracking.RegisterTwoWayListener_22(obj22);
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
				dataRoot = newDataRoot.As<OtherPage>();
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

		public void SetConverterLookupRoot(FrameworkElement rootElement)
		{
			converterLookupRoot = new WeakReference<FrameworkElement>(rootElement);
		}

		public IValueConverter LookupConverter(string key)
		{
			if (localResources == null)
			{
				converterLookupRoot.TryGetTarget(out var target);
				localResources = target.Resources;
				converterLookupRoot = null;
			}
			return (IValueConverter)(localResources.ContainsKey(key) ? localResources[key] : Application.Current.Resources[key]);
		}

		private void Update_(OtherPage obj, int phase)
		{
			if (obj != null && (phase & -1073741823) != 0)
			{
				Update_ViewModel(obj.ViewModel, phase);
			}
		}

		private void Update_ViewModel(OtherViewModel obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_ViewModel(obj);
			if (obj != null)
			{
				if ((phase & -1073741823) != 0)
				{
					Update_ViewModel_StatusMessage(obj.StatusMessage, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_ViewModel_SaveSettingsCommand(obj.SaveSettingsCommand, phase);
					Update_ViewModel_OpenBrowserCommand(obj.OpenBrowserCommand, phase);
				}
				if ((phase & -1073741823) != 0)
				{
					Update_ViewModel_ClickKey(obj.ClickKey, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_ViewModel_RecordClickKeyCommand(obj.RecordClickKeyCommand, phase);
				}
				if ((phase & -1073741823) != 0)
				{
					Update_ViewModel_StopKey(obj.StopKey, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_ViewModel_RecordStopKeyCommand(obj.RecordStopKeyCommand, phase);
				}
				if ((phase & -1073741823) != 0)
				{
					Update_ViewModel_TriggerKey(obj.TriggerKey, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_ViewModel_RecordTriggerKeyCommand(obj.RecordTriggerKeyCommand, phase);
				}
				if ((phase & -1073741823) != 0)
				{
					Update_ViewModel_IsMouseLeftClickerEnabled(obj.IsMouseLeftClickerEnabled, phase);
					Update_ViewModel_IsMouseRightClickerEnabled(obj.IsMouseRightClickerEnabled, phase);
					Update_ViewModel_IsAutoClickerEnabled(obj.IsAutoClickerEnabled, phase);
					Update_ViewModel_IsAdditionalProgramEnabled(obj.IsAdditionalProgramEnabled, phase);
					Update_ViewModel_AdditionalProgramPath(obj.AdditionalProgramPath, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_ViewModel_BrowseProgramCommand(obj.BrowseProgramCommand, phase);
					Update_ViewModel_ApplyProgramPathCommand(obj.ApplyProgramPathCommand, phase);
				}
				if ((phase & -1073741823) != 0)
				{
					Update_ViewModel_IsApplyButtonEnabled(obj.IsApplyButtonEnabled, phase);
				}
			}
		}

		private void Update_ViewModel_StatusMessage(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj6, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj6, (Visibility)LookupConverter("NullToVisibilityConverter").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_ViewModel_SaveSettingsCommand(IAsyncRelayCommand obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_Command(obj7, obj, null);
			}
		}

		private void Update_ViewModel_OpenBrowserCommand(IRelayCommand obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_Command(obj8, obj, null);
			}
		}

		private void Update_ViewModel_ClickKey(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBox_Text(obj9, obj, null);
			}
		}

		private void Update_ViewModel_RecordClickKeyCommand(IRelayCommand obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_Command(obj10, obj, null);
			}
		}

		private void Update_ViewModel_StopKey(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBox_Text(obj11, obj, null);
			}
		}

		private void Update_ViewModel_RecordStopKeyCommand(IRelayCommand obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_Command(obj12, obj, null);
			}
		}

		private void Update_ViewModel_TriggerKey(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBox_Text(obj13, obj, null);
			}
		}

		private void Update_ViewModel_RecordTriggerKeyCommand(IRelayCommand obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_Command(obj14, obj, null);
			}
		}

		private void Update_ViewModel_IsMouseLeftClickerEnabled(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToggleSwitch_IsOn(obj15, obj);
			}
		}

		private void Update_ViewModel_IsMouseRightClickerEnabled(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToggleSwitch_IsOn(obj16, obj);
			}
		}

		private void Update_ViewModel_IsAutoClickerEnabled(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToggleSwitch_IsOn(obj17, obj);
			}
		}

		private void Update_ViewModel_IsAdditionalProgramEnabled(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Control_IsEnabled(obj18, obj);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToggleSwitch_IsOn(obj22, obj);
			}
		}

		private void Update_ViewModel_AdditionalProgramPath(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBox_Text(obj19, obj, null);
			}
		}

		private void Update_ViewModel_BrowseProgramCommand(IAsyncRelayCommand obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_Command(obj20, obj, null);
			}
		}

		private void Update_ViewModel_ApplyProgramPathCommand(IAsyncRelayCommand obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_Command(obj21, obj, null);
			}
		}

		private void Update_ViewModel_IsApplyButtonEnabled(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Control_IsEnabled(obj21, obj);
			}
		}

		private void UpdateTwoWay_9_Text()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.ClickKey = obj9.Text;
			}
		}

		private void UpdateTwoWay_11_Text()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.StopKey = obj11.Text;
			}
		}

		private void UpdateTwoWay_13_Text()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.TriggerKey = obj13.Text;
			}
		}

		private void UpdateTwoWay_15_IsOn()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.IsMouseLeftClickerEnabled = obj15.IsOn;
			}
		}

		private void UpdateTwoWay_16_IsOn()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.IsMouseRightClickerEnabled = obj16.IsOn;
			}
		}

		private void UpdateTwoWay_17_IsOn()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.IsAutoClickerEnabled = obj17.IsOn;
			}
		}

		private void UpdateTwoWay_19_Text()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.AdditionalProgramPath = obj19.Text;
			}
		}

		private void UpdateTwoWay_22_IsOn()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.IsAdditionalProgramEnabled = obj22.IsOn;
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Storyboard EntranceStoryboard;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Storyboard ExitStoryboard;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid RootLayoutGrid;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ScaleTransform RootLayoutScale;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private bool _contentLoaded;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private IOtherPage_Bindings Bindings;

	public OtherViewModel ViewModel { get; }

	public OtherPage()
	{
		ViewModel = App.GetService<OtherViewModel>();
		InitializeComponent();
		ViewModel.PropertyChanged += ViewModel_PropertyChanged;
		base.Unloaded += OtherPage_Unloaded;
	}

	private void ViewModel_PropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "IsRecordingTriggerKey" || e.PropertyName == "IsRecordingClickKey" || e.PropertyName == "IsRecordingStopKey")
		{
			UpdateKeyRegistration();
		}
	}

	private void UpdateKeyRegistration()
	{
		try
		{
			UIElement uIElement = App.MainWindow?.Content;
			if ((object)uIElement != null)
			{
				uIElement.KeyDown -= GlobalKeyDown;
				if (ViewModel.IsRecordingTriggerKey || ViewModel.IsRecordingClickKey || ViewModel.IsRecordingStopKey)
				{
					uIElement.KeyDown += GlobalKeyDown;
				}
			}
		}
		catch (Exception)
		{
		}
	}

	private void OtherPage_Unloaded(object sender, RoutedEventArgs e)
	{
		ViewModel.PropertyChanged -= ViewModel_PropertyChanged;
		try
		{
			UIElement uIElement = App.MainWindow?.Content;
			if ((object)uIElement != null)
			{
				uIElement.KeyDown -= GlobalKeyDown;
			}
		}
		catch (Exception)
		{
		}
	}

	private void TextBox_LostFocus(object sender, RoutedEventArgs e)
	{
		if (sender is TextBox textBox)
		{
			textBox.Text = textBox.Text.Trim('"');
		}
	}

	private void ProgramPath_KeyDown(object sender, KeyRoutedEventArgs e)
	{
		if (e.Key == VirtualKey.Enter)
		{
			e.Handled = true;
			ViewModel.ApplyProgramPathCommand.ExecuteAsync(null);
		}
	}

	private void Page_Loaded(object sender, RoutedEventArgs e)
	{
		EntranceStoryboard.Begin();
	}

	private void GlobalKeyDown(object sender, KeyRoutedEventArgs args)
	{
		try
		{
			if (!ViewModel.IsRecordingTriggerKey && !ViewModel.IsRecordingClickKey && !ViewModel.IsRecordingStopKey)
			{
				return;
			}
			VirtualKey key = args.Key;
			if (key != VirtualKey.None)
			{
				if (ViewModel.IsRecordingTriggerKey)
				{
					ViewModel.UpdateKey("Trigger", key);
				}
				else if (ViewModel.IsRecordingClickKey)
				{
					ViewModel.UpdateKey("Click", key);
				}
				else if (ViewModel.IsRecordingStopKey)
				{
					ViewModel.UpdateKey("Stop", key);
				}
				args.Handled = true;
			}
		}
		catch (Exception)
		{
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///Views/Pages/OtherPage.xaml");
			Application.LoadComponent(this, resourceLocator, ComponentResourceLocation.Application);
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public void Connect(int connectionId, object target)
	{
		switch (connectionId)
		{
		case 1:
			target.As<Page>().Loaded += Page_Loaded;
			break;
		case 2:
			EntranceStoryboard = target.As<Storyboard>();
			break;
		case 3:
			ExitStoryboard = target.As<Storyboard>();
			break;
		case 4:
			RootLayoutGrid = target.As<Grid>();
			break;
		case 5:
			RootLayoutScale = target.As<ScaleTransform>();
			break;
		case 19:
		{
			TextBox textBox = target.As<TextBox>();
			textBox.LostFocus += TextBox_LostFocus;
			textBox.KeyDown += ProgramPath_KeyDown;
			break;
		}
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
			Page obj = (Page)target;
			OtherPage_obj1_Bindings otherPage_obj1_Bindings = new OtherPage_obj1_Bindings();
			result = otherPage_obj1_Bindings;
			otherPage_obj1_Bindings.SetDataRoot(this);
			otherPage_obj1_Bindings.SetConverterLookupRoot(this);
			Bindings = otherPage_obj1_Bindings;
			obj.Loading += otherPage_obj1_Bindings.Loading;
		}
		return result;
	}
}
