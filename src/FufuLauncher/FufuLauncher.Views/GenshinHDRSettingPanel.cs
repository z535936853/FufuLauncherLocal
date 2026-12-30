using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;
using CommunityToolkit.Mvvm.Input;
using FufuLauncher.Contracts.Services;
using FufuLauncher.Helpers;
using FufuLauncher.Services;
using Microsoft.Graphics.Display;
using Microsoft.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.Media;
using WinRT;
using WinRT.FufuLauncherVtableClasses;
using WinRT.Interop;

namespace FufuLauncher.Views;

[INotifyPropertyChanged]
[WinRTRuntimeClassName("Microsoft.UI.Xaml.IUIElementOverrides")]
[WinRTExposedType(typeof(FufuLauncher_Views_Controls_CycleChallenge_SpiralAbyssPanelWinRTTypeDetails))]
public sealed class GenshinHDRSettingPanel : UserControl, IComponentConnector, INotifyPropertyChanged
{
	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private interface IGenshinHDRSettingPanel_Bindings
	{
		void Initialize();

		void Update();

		void StopTracking();

		void DisconnectUnloadedObject(int connectionId);
	}

	private interface IGenshinHDRSettingPanel_BindingsScopeConnector
	{
		WeakReference Parent { get; set; }

		bool ContainsElement(int connectionId);

		void RegisterForElementConnection(int connectionId, IComponentConnector connector);
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	private static class XamlBindingSetters
	{
		public static void Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_Command(ButtonBase obj, ICommand value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = (ICommand)XamlBindingHelper.ConvertValue(typeof(ICommand), targetNullValue);
			}
			obj.Command = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_Primitives_RangeBase_Value(RangeBase obj, double value)
		{
			obj.Value = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_NumberBox_Value(NumberBox obj, double value)
		{
			obj.Value = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_ToggleSwitch_IsOn(ToggleSwitch obj, bool value)
		{
			obj.IsOn = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_InfoBar_IsOpen(InfoBar obj, bool value)
		{
			obj.IsOpen = value;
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
	private class GenshinHDRSettingPanel_obj1_Bindings : IComponentConnector, IGenshinHDRSettingPanel_Bindings
	{
		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		private class GenshinHDRSettingPanel_obj1_BindingsTracking
		{
			private WeakReference<GenshinHDRSettingPanel_obj1_Bindings> weakRefToBindingObj;

			public GenshinHDRSettingPanel_obj1_BindingsTracking(GenshinHDRSettingPanel_obj1_Bindings obj)
			{
				weakRefToBindingObj = new WeakReference<GenshinHDRSettingPanel_obj1_Bindings>(obj);
			}

			public GenshinHDRSettingPanel_obj1_Bindings TryGetBindingObject()
			{
				GenshinHDRSettingPanel_obj1_Bindings target = null;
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
				UpdateChildListeners_(null);
			}

			public void PropertyChanged_(object sender, PropertyChangedEventArgs e)
			{
				GenshinHDRSettingPanel_obj1_Bindings genshinHDRSettingPanel_obj1_Bindings = TryGetBindingObject();
				if (genshinHDRSettingPanel_obj1_Bindings == null)
				{
					return;
				}
				string propertyName = e.PropertyName;
				GenshinHDRSettingPanel genshinHDRSettingPanel = sender as GenshinHDRSettingPanel;
				if (string.IsNullOrEmpty(propertyName))
				{
					if (genshinHDRSettingPanel != null)
					{
						genshinHDRSettingPanel_obj1_Bindings.Update_ResetCommand(genshinHDRSettingPanel.ResetCommand, 1073741824);
						genshinHDRSettingPanel_obj1_Bindings.Update_AutoAdjustCommand(genshinHDRSettingPanel.AutoAdjustCommand, 1073741824);
						genshinHDRSettingPanel_obj1_Bindings.Update_UILuminance(genshinHDRSettingPanel.UILuminance, 1073741824);
						genshinHDRSettingPanel_obj1_Bindings.Update_SceneLuminance(genshinHDRSettingPanel.SceneLuminance, 1073741824);
						genshinHDRSettingPanel_obj1_Bindings.Update_MaxLuminance(genshinHDRSettingPanel.MaxLuminance, 1073741824);
						genshinHDRSettingPanel_obj1_Bindings.Update_IsGenshinHDRForceEnabled(genshinHDRSettingPanel.IsGenshinHDRForceEnabled, 1073741824);
						genshinHDRSettingPanel_obj1_Bindings.Update_HDRNotSupported(genshinHDRSettingPanel.HDRNotSupported, 1073741824);
						genshinHDRSettingPanel_obj1_Bindings.Update_HDRNotEnabled(genshinHDRSettingPanel.HDRNotEnabled, 1073741824);
						genshinHDRSettingPanel_obj1_Bindings.Update_DisplayColorSpace(genshinHDRSettingPanel.DisplayColorSpace, 1073741824);
						genshinHDRSettingPanel_obj1_Bindings.Update_DisplayMaxLuminance(genshinHDRSettingPanel.DisplayMaxLuminance, 1073741824);
						genshinHDRSettingPanel_obj1_Bindings.Update_DisplayFullFrameLuminance(genshinHDRSettingPanel.DisplayFullFrameLuminance, 1073741824);
						genshinHDRSettingPanel_obj1_Bindings.Update_DisplaySdrWhiteLevel(genshinHDRSettingPanel.DisplaySdrWhiteLevel, 1073741824);
						genshinHDRSettingPanel_obj1_Bindings.Update_SystemHDRStatusText(genshinHDRSettingPanel.SystemHDRStatusText, 1073741824);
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
					case 12:
						switch (propertyName[0])
						{
						case 'R':
							if (propertyName == "ResetCommand" && genshinHDRSettingPanel != null)
							{
								genshinHDRSettingPanel_obj1_Bindings.Update_ResetCommand(genshinHDRSettingPanel.ResetCommand, 1073741824);
							}
							break;
						case 'M':
							if (propertyName == "MaxLuminance" && genshinHDRSettingPanel != null)
							{
								genshinHDRSettingPanel_obj1_Bindings.Update_MaxLuminance(genshinHDRSettingPanel.MaxLuminance, 1073741824);
							}
							break;
						}
						break;
					case 17:
						switch (propertyName[0])
						{
						case 'A':
							if (propertyName == "AutoAdjustCommand" && genshinHDRSettingPanel != null)
							{
								genshinHDRSettingPanel_obj1_Bindings.Update_AutoAdjustCommand(genshinHDRSettingPanel.AutoAdjustCommand, 1073741824);
							}
							break;
						case 'D':
							if (propertyName == "DisplayColorSpace" && genshinHDRSettingPanel != null)
							{
								genshinHDRSettingPanel_obj1_Bindings.Update_DisplayColorSpace(genshinHDRSettingPanel.DisplayColorSpace, 1073741824);
							}
							break;
						}
						break;
					case 19:
						switch (propertyName[0])
						{
						case 'D':
							if (propertyName == "DisplayMaxLuminance" && genshinHDRSettingPanel != null)
							{
								genshinHDRSettingPanel_obj1_Bindings.Update_DisplayMaxLuminance(genshinHDRSettingPanel.DisplayMaxLuminance, 1073741824);
							}
							break;
						case 'S':
							if (propertyName == "SystemHDRStatusText" && genshinHDRSettingPanel != null)
							{
								genshinHDRSettingPanel_obj1_Bindings.Update_SystemHDRStatusText(genshinHDRSettingPanel.SystemHDRStatusText, 1073741824);
							}
							break;
						}
						break;
					case 11:
						if (propertyName == "UILuminance" && genshinHDRSettingPanel != null)
						{
							genshinHDRSettingPanel_obj1_Bindings.Update_UILuminance(genshinHDRSettingPanel.UILuminance, 1073741824);
						}
						break;
					case 14:
						if (propertyName == "SceneLuminance" && genshinHDRSettingPanel != null)
						{
							genshinHDRSettingPanel_obj1_Bindings.Update_SceneLuminance(genshinHDRSettingPanel.SceneLuminance, 1073741824);
						}
						break;
					case 24:
						if (propertyName == "IsGenshinHDRForceEnabled" && genshinHDRSettingPanel != null)
						{
							genshinHDRSettingPanel_obj1_Bindings.Update_IsGenshinHDRForceEnabled(genshinHDRSettingPanel.IsGenshinHDRForceEnabled, 1073741824);
						}
						break;
					case 15:
						if (propertyName == "HDRNotSupported" && genshinHDRSettingPanel != null)
						{
							genshinHDRSettingPanel_obj1_Bindings.Update_HDRNotSupported(genshinHDRSettingPanel.HDRNotSupported, 1073741824);
						}
						break;
					case 13:
						if (propertyName == "HDRNotEnabled" && genshinHDRSettingPanel != null)
						{
							genshinHDRSettingPanel_obj1_Bindings.Update_HDRNotEnabled(genshinHDRSettingPanel.HDRNotEnabled, 1073741824);
						}
						break;
					case 25:
						if (propertyName == "DisplayFullFrameLuminance" && genshinHDRSettingPanel != null)
						{
							genshinHDRSettingPanel_obj1_Bindings.Update_DisplayFullFrameLuminance(genshinHDRSettingPanel.DisplayFullFrameLuminance, 1073741824);
						}
						break;
					case 20:
						if (propertyName == "DisplaySdrWhiteLevel" && genshinHDRSettingPanel != null)
						{
							genshinHDRSettingPanel_obj1_Bindings.Update_DisplaySdrWhiteLevel(genshinHDRSettingPanel.DisplaySdrWhiteLevel, 1073741824);
						}
						break;
					case 16:
					case 18:
					case 21:
					case 22:
					case 23:
						break;
					}
				}
			}

			public void UpdateChildListeners_(GenshinHDRSettingPanel obj)
			{
				GenshinHDRSettingPanel_obj1_Bindings genshinHDRSettingPanel_obj1_Bindings = TryGetBindingObject();
				if (genshinHDRSettingPanel_obj1_Bindings != null)
				{
					if (genshinHDRSettingPanel_obj1_Bindings.dataRoot != null)
					{
						((INotifyPropertyChanged)genshinHDRSettingPanel_obj1_Bindings.dataRoot).PropertyChanged -= PropertyChanged_;
					}
					if (obj != null)
					{
						genshinHDRSettingPanel_obj1_Bindings.dataRoot = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_;
					}
				}
			}

			public void RegisterTwoWayListener_4(Slider sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(RangeBase.ValueProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_4_Value();
				});
			}

			public void RegisterTwoWayListener_5(NumberBox sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(NumberBox.ValueProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_5_Value();
				});
			}

			public void RegisterTwoWayListener_6(Slider sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(RangeBase.ValueProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_6_Value();
				});
			}

			public void RegisterTwoWayListener_7(NumberBox sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(NumberBox.ValueProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_7_Value();
				});
			}

			public void RegisterTwoWayListener_8(Slider sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(RangeBase.ValueProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_8_Value();
				});
			}

			public void RegisterTwoWayListener_9(NumberBox sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(NumberBox.ValueProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_9_Value();
				});
			}

			public void RegisterTwoWayListener_10(ToggleSwitch sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(ToggleSwitch.IsOnProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_10_IsOn();
				});
			}
		}

		private GenshinHDRSettingPanel dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private Button obj2;

		private Button obj3;

		private Slider obj4;

		private NumberBox obj5;

		private Slider obj6;

		private NumberBox obj7;

		private Slider obj8;

		private NumberBox obj9;

		private ToggleSwitch obj10;

		private InfoBar obj11;

		private InfoBar obj12;

		private TextBlock obj13;

		private TextBlock obj14;

		private TextBlock obj15;

		private TextBlock obj16;

		private TextBlock obj17;

		private GenshinHDRSettingPanel_obj1_BindingsTracking bindingsTracking;

		public GenshinHDRSettingPanel_obj1_Bindings()
		{
			bindingsTracking = new GenshinHDRSettingPanel_obj1_BindingsTracking(this);
		}

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 2:
				obj2 = target.As<Button>();
				break;
			case 3:
				obj3 = target.As<Button>();
				break;
			case 4:
				obj4 = target.As<Slider>();
				bindingsTracking.RegisterTwoWayListener_4(obj4);
				break;
			case 5:
				obj5 = target.As<NumberBox>();
				bindingsTracking.RegisterTwoWayListener_5(obj5);
				break;
			case 6:
				obj6 = target.As<Slider>();
				bindingsTracking.RegisterTwoWayListener_6(obj6);
				break;
			case 7:
				obj7 = target.As<NumberBox>();
				bindingsTracking.RegisterTwoWayListener_7(obj7);
				break;
			case 8:
				obj8 = target.As<Slider>();
				bindingsTracking.RegisterTwoWayListener_8(obj8);
				break;
			case 9:
				obj9 = target.As<NumberBox>();
				bindingsTracking.RegisterTwoWayListener_9(obj9);
				break;
			case 10:
				obj10 = target.As<ToggleSwitch>();
				bindingsTracking.RegisterTwoWayListener_10(obj10);
				break;
			case 11:
				obj11 = target.As<InfoBar>();
				break;
			case 12:
				obj12 = target.As<InfoBar>();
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
			case 16:
				obj16 = target.As<TextBlock>();
				break;
			case 17:
				obj17 = target.As<TextBlock>();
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
				dataRoot = newDataRoot.As<GenshinHDRSettingPanel>();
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

		private void Update_(GenshinHDRSettingPanel obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_(obj);
			if (obj != null && (phase & -1073741823) != 0)
			{
				Update_ResetCommand(obj.ResetCommand, phase);
				Update_AutoAdjustCommand(obj.AutoAdjustCommand, phase);
				Update_UILuminance(obj.UILuminance, phase);
				Update_SceneLuminance(obj.SceneLuminance, phase);
				Update_MaxLuminance(obj.MaxLuminance, phase);
				Update_IsGenshinHDRForceEnabled(obj.IsGenshinHDRForceEnabled, phase);
				Update_HDRNotSupported(obj.HDRNotSupported, phase);
				Update_HDRNotEnabled(obj.HDRNotEnabled, phase);
				Update_DisplayColorSpace(obj.DisplayColorSpace, phase);
				Update_DisplayMaxLuminance(obj.DisplayMaxLuminance, phase);
				Update_DisplayFullFrameLuminance(obj.DisplayFullFrameLuminance, phase);
				Update_DisplaySdrWhiteLevel(obj.DisplaySdrWhiteLevel, phase);
				Update_SystemHDRStatusText(obj.SystemHDRStatusText, phase);
			}
		}

		private void Update_ResetCommand(IRelayCommand obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_Command(obj2, obj, null);
			}
		}

		private void Update_AutoAdjustCommand(IRelayCommand obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_Command(obj3, obj, null);
			}
		}

		private void Update_UILuminance(int obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_RangeBase_Value(obj4, obj);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_NumberBox_Value(obj5, obj);
			}
		}

		private void Update_SceneLuminance(int obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_RangeBase_Value(obj6, obj);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_NumberBox_Value(obj7, obj);
			}
		}

		private void Update_MaxLuminance(int obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_RangeBase_Value(obj8, obj);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_NumberBox_Value(obj9, obj);
			}
		}

		private void Update_IsGenshinHDRForceEnabled(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToggleSwitch_IsOn(obj10, obj);
			}
		}

		private void Update_HDRNotSupported(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_InfoBar_IsOpen(obj11, obj);
			}
		}

		private void Update_HDRNotEnabled(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_InfoBar_IsOpen(obj12, obj);
			}
		}

		private void Update_DisplayColorSpace(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj13, obj, null);
			}
		}

		private void Update_DisplayMaxLuminance(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj14, obj, null);
			}
		}

		private void Update_DisplayFullFrameLuminance(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj15, obj, null);
			}
		}

		private void Update_DisplaySdrWhiteLevel(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj16, obj, null);
			}
		}

		private void Update_SystemHDRStatusText(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj17, obj, null);
			}
		}

		private void UpdateTwoWay_4_Value()
		{
			if (initialized && dataRoot != null)
			{
				dataRoot.UILuminance = (int)obj4.Value;
			}
		}

		private void UpdateTwoWay_5_Value()
		{
			if (initialized && dataRoot != null)
			{
				dataRoot.UILuminance = (int)obj5.Value;
			}
		}

		private void UpdateTwoWay_6_Value()
		{
			if (initialized && dataRoot != null)
			{
				dataRoot.SceneLuminance = (int)obj6.Value;
			}
		}

		private void UpdateTwoWay_7_Value()
		{
			if (initialized && dataRoot != null)
			{
				dataRoot.SceneLuminance = (int)obj7.Value;
			}
		}

		private void UpdateTwoWay_8_Value()
		{
			if (initialized && dataRoot != null)
			{
				dataRoot.MaxLuminance = (int)obj8.Value;
			}
		}

		private void UpdateTwoWay_9_Value()
		{
			if (initialized && dataRoot != null)
			{
				dataRoot.MaxLuminance = (int)obj9.Value;
			}
		}

		private void UpdateTwoWay_10_IsOn()
		{
			if (initialized && dataRoot != null)
			{
				dataRoot.IsGenshinHDRForceEnabled = obj10.IsOn;
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.INotifyPropertyChangedGenerator", "8.4.0.0")]
	private interface ITaskNotifier<TTask> where TTask : Task
	{
		TTask? Task { get; set; }
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.INotifyPropertyChangedGenerator", "8.4.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	private sealed class TaskNotifier : ITaskNotifier<Task>
	{
		private Task? task;

		Task? ITaskNotifier<Task>.Task
		{
			get
			{
				return task;
			}
			set
			{
				task = value;
			}
		}

		internal TaskNotifier()
		{
		}

		public static implicit operator Task?(TaskNotifier? notifier)
		{
			return notifier?.task;
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.INotifyPropertyChangedGenerator", "8.4.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	private sealed class TaskNotifier<T> : ITaskNotifier<Task<T>>
	{
		private Task<T>? task;

		Task<T>? ITaskNotifier<Task<T>>.Task
		{
			get
			{
				return task;
			}
			set
			{
				task = value;
			}
		}

		internal TaskNotifier()
		{
		}

		public static implicit operator Task<T>?(TaskNotifier<T>? notifier)
		{
			return notifier?.task;
		}
	}

	private DisplayInformation? _displayInformation;

	private Flyout? _hostFlyout;

	private bool _isLoaded;

	private CancellationTokenSource? _saveDebounceCts;

	[CompilerGenerated]
	private string _003CSystemHDRStatusText_003Ek__BackingField = "HDR_Status_Detecting".GetLocalized();

	[CompilerGenerated]
	private string _003CDisplayColorSpace_003Ek__BackingField = "-";

	[CompilerGenerated]
	private string _003CDisplayMaxLuminance_003Ek__BackingField = "-";

	[CompilerGenerated]
	private string _003CDisplayFullFrameLuminance_003Ek__BackingField = "-";

	[CompilerGenerated]
	private string _003CDisplaySdrWhiteLevel_003Ek__BackingField = "-";

	[CompilerGenerated]
	private string _003CDisplayInfomation_003Ek__BackingField = "";

	[CompilerGenerated]
	private int _003CMaxLuminance_003Ek__BackingField = 1000;

	[CompilerGenerated]
	private int _003CSceneLuminance_003Ek__BackingField = 300;

	[CompilerGenerated]
	private int _003CUILuminance_003Ek__BackingField = 350;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private bool _contentLoaded;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private IGenshinHDRSettingPanel_Bindings Bindings;

	[CompilerGenerated]
	private bool _003CHDRNotSupported_003Ek__BackingField;

	[CompilerGenerated]
	private bool _003CHDRNotEnabled_003Ek__BackingField;

	[CompilerGenerated]
	private bool _003CHDREnabled_003Ek__BackingField;

	[CompilerGenerated]
	private bool _003CIsGenshinHDRForceEnabled_003Ek__BackingField;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private RelayCommand? resetCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private RelayCommand? autoAdjustCommand;

	[ObservableProperty]
	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool HDRNotSupported
	{
		get
		{
			return _003CHDRNotSupported_003Ek__BackingField;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_003CHDRNotSupported_003Ek__BackingField, value))
			{
				_003CHDRNotSupported_003Ek__BackingField = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.HDRNotSupported);
			}
		}
	}

	[ObservableProperty]
	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool HDRNotEnabled
	{
		get
		{
			return _003CHDRNotEnabled_003Ek__BackingField;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_003CHDRNotEnabled_003Ek__BackingField, value))
			{
				_003CHDRNotEnabled_003Ek__BackingField = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.HDRNotEnabled);
			}
		}
	}

	[ObservableProperty]
	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool HDREnabled
	{
		get
		{
			return _003CHDREnabled_003Ek__BackingField;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_003CHDREnabled_003Ek__BackingField, value))
			{
				_003CHDREnabled_003Ek__BackingField = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.HDREnabled);
			}
		}
	}

	[ObservableProperty]
	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string SystemHDRStatusText
	{
		get
		{
			return _003CSystemHDRStatusText_003Ek__BackingField;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_003CSystemHDRStatusText_003Ek__BackingField, value))
			{
				_003CSystemHDRStatusText_003Ek__BackingField = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SystemHDRStatusText);
			}
		}
	}

	[ObservableProperty]
	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string DisplayColorSpace
	{
		get
		{
			return _003CDisplayColorSpace_003Ek__BackingField;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_003CDisplayColorSpace_003Ek__BackingField, value))
			{
				_003CDisplayColorSpace_003Ek__BackingField = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.DisplayColorSpace);
			}
		}
	}

	[ObservableProperty]
	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string DisplayMaxLuminance
	{
		get
		{
			return _003CDisplayMaxLuminance_003Ek__BackingField;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_003CDisplayMaxLuminance_003Ek__BackingField, value))
			{
				_003CDisplayMaxLuminance_003Ek__BackingField = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.DisplayMaxLuminance);
			}
		}
	}

	[ObservableProperty]
	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string DisplayFullFrameLuminance
	{
		get
		{
			return _003CDisplayFullFrameLuminance_003Ek__BackingField;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_003CDisplayFullFrameLuminance_003Ek__BackingField, value))
			{
				_003CDisplayFullFrameLuminance_003Ek__BackingField = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.DisplayFullFrameLuminance);
			}
		}
	}

	[ObservableProperty]
	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string DisplaySdrWhiteLevel
	{
		get
		{
			return _003CDisplaySdrWhiteLevel_003Ek__BackingField;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_003CDisplaySdrWhiteLevel_003Ek__BackingField, value))
			{
				_003CDisplaySdrWhiteLevel_003Ek__BackingField = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.DisplaySdrWhiteLevel);
			}
		}
	}

	[ObservableProperty]
	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string DisplayInfomation
	{
		get
		{
			return _003CDisplayInfomation_003Ek__BackingField;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_003CDisplayInfomation_003Ek__BackingField, value))
			{
				_003CDisplayInfomation_003Ek__BackingField = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.DisplayInfomation);
			}
		}
	}

	[ObservableProperty]
	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public int MaxLuminance
	{
		get
		{
			return _003CMaxLuminance_003Ek__BackingField;
		}
		set
		{
			if (!EqualityComparer<int>.Default.Equals(_003CMaxLuminance_003Ek__BackingField, value))
			{
				_003CMaxLuminance_003Ek__BackingField = value;
				OnMaxLuminanceChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.MaxLuminance);
			}
		}
	}

	[ObservableProperty]
	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public int SceneLuminance
	{
		get
		{
			return _003CSceneLuminance_003Ek__BackingField;
		}
		set
		{
			if (!EqualityComparer<int>.Default.Equals(_003CSceneLuminance_003Ek__BackingField, value))
			{
				_003CSceneLuminance_003Ek__BackingField = value;
				OnSceneLuminanceChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SceneLuminance);
			}
		}
	}

	[ObservableProperty]
	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public int UILuminance
	{
		get
		{
			return _003CUILuminance_003Ek__BackingField;
		}
		set
		{
			if (!EqualityComparer<int>.Default.Equals(_003CUILuminance_003Ek__BackingField, value))
			{
				_003CUILuminance_003Ek__BackingField = value;
				OnUILuminanceChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.UILuminance);
			}
		}
	}

	[ObservableProperty]
	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsGenshinHDRForceEnabled
	{
		get
		{
			return _003CIsGenshinHDRForceEnabled_003Ek__BackingField;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_003CIsGenshinHDRForceEnabled_003Ek__BackingField, value))
			{
				_003CIsGenshinHDRForceEnabled_003Ek__BackingField = value;
				OnIsGenshinHDRForceEnabledChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsGenshinHDRForceEnabled);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand ResetCommand => resetCommand ?? (resetCommand = new RelayCommand(Reset));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand AutoAdjustCommand => autoAdjustCommand ?? (autoAdjustCommand = new RelayCommand(AutoAdjust));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.INotifyPropertyChangedGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public event PropertyChangedEventHandler? PropertyChanged;

	public GenshinHDRSettingPanel()
	{
		InitializeComponent();
		base.Loaded += GenshinHDRSettingPanel_Loaded;
		base.Unloaded += GenshinHDRSettingPanel_Unloaded;
	}

	public static void ShowAt(FrameworkElement target, FlyoutPlacementMode placement = FlyoutPlacementMode.Bottom)
	{
		GenshinHDRSettingPanel genshinHDRSettingPanel = new GenshinHDRSettingPanel();
		Flyout flyout = new Flyout
		{
			Content = genshinHDRSettingPanel,
			Placement = placement,
			ShouldConstrainToRootBounds = false,
			AreOpenCloseAnimationsEnabled = true
		};
		flyout.FlyoutPresenterStyle = new Style(typeof(FlyoutPresenter))
		{
			Setters = 
			{
				(SetterBase)new Setter(Control.PaddingProperty, new Thickness(16.0)),
				(SetterBase)new Setter(Control.CornerRadiusProperty, new CornerRadius(8.0)),
				(SetterBase)new Setter(FrameworkElement.MaxWidthProperty, 480.0),
				(SetterBase)new Setter(FrameworkElement.MaxHeightProperty, 620.0)
			}
		};
		genshinHDRSettingPanel._hostFlyout = flyout;
		flyout.ShowAt(target);
	}

	private async void GenshinHDRSettingPanel_Loaded(object sender, RoutedEventArgs e)
	{
		_isLoaded = false;
		try
		{
			base.XamlRoot.Changed -= XamlRoot_Changed;
			base.XamlRoot.Changed += XamlRoot_Changed;
			WindowId windowIdFromWindow = Win32Interop.GetWindowIdFromWindow(WindowNative.GetWindowHandle(App.MainWindow));
			_displayInformation = DisplayInformation.CreateForWindowId(windowIdFromWindow);
			if (_displayInformation != null)
			{
				_displayInformation.AdvancedColorInfoChanged += _displayInformation_AdvancedColorInfoChanged;
				UpdateDisplayInfomation(_displayInformation);
			}
			(int, int, int) genshinHDRLuminance = GameSettingService.GetGenshinHDRLuminance();
			MaxLuminance = genshinHDRLuminance.Item1;
			SceneLuminance = genshinHDRLuminance.Item2;
			UILuminance = genshinHDRLuminance.Item3;
			ILocalSettingsService service = App.GetService<ILocalSettingsService>();
			if (service != null)
			{
				object obj = await service.ReadSettingAsync("IsGenshinHDRForcedEnabled");
				if (obj != null)
				{
					IsGenshinHDRForceEnabled = Convert.ToBoolean(obj);
				}
				else
				{
					IsGenshinHDRForceEnabled = GameSettingService.GetGenshinHDRState();
				}
			}
			else
			{
				IsGenshinHDRForceEnabled = GameSettingService.GetGenshinHDRState();
			}
		}
		catch (Exception)
		{
		}
		finally
		{
			_isLoaded = true;
		}
	}

	private void XamlRoot_Changed(XamlRoot sender, XamlRootChangedEventArgs args)
	{
		if (_displayInformation != null)
		{
			UpdateDisplayInfomation(_displayInformation);
		}
	}

	private void GenshinHDRSettingPanel_Unloaded(object sender, RoutedEventArgs e)
	{
		try
		{
			if (_isLoaded)
			{
				SaveSettings();
			}
			if (_displayInformation != null)
			{
				_displayInformation.AdvancedColorInfoChanged -= _displayInformation_AdvancedColorInfoChanged;
			}
			if (base.XamlRoot != null)
			{
				base.XamlRoot.Changed -= XamlRoot_Changed;
			}
		}
		catch (Exception)
		{
		}
	}

	private void TriggerAutoSave()
	{
		if (!_isLoaded)
		{
			return;
		}
		_saveDebounceCts?.Cancel();
		_saveDebounceCts = new CancellationTokenSource();
		CancellationToken token = _saveDebounceCts.Token;
		Task.Run(async delegate
		{
			try
			{
				await Task.Delay(300, token);
				if (!token.IsCancellationRequested)
				{
					SaveSettings();
				}
			}
			catch
			{
			}
		});
	}

	private void SaveSettings()
	{
		GameSettingService.SetGenshinHDRLuminance(MaxLuminance, SceneLuminance, UILuminance);
		GameSettingService.SetGenshinHDRState(IsGenshinHDRForceEnabled);
		App.GetService<ILocalSettingsService>()?.SaveSettingAsync("IsGenshinHDRForcedEnabled", IsGenshinHDRForceEnabled);
	}

	private void _displayInformation_AdvancedColorInfoChanged(DisplayInformation sender, object args)
	{
		base.DispatcherQueue.TryEnqueue(delegate
		{
			UpdateDisplayInfomation(sender);
		});
	}

	private void UpdateDisplayInfomation(DisplayInformation display)
	{
		if (display == null)
		{
			return;
		}
		try
		{
			DisplayAdvancedColorInfo advancedColorInfo = display.GetAdvancedColorInfo();
			if (!(advancedColorInfo == null))
			{
				HDRNotSupported = !advancedColorInfo.IsAdvancedColorKindAvailable(DisplayAdvancedColorKind.HighDynamicRange);
				HDRNotEnabled = advancedColorInfo.CurrentAdvancedColorKind != DisplayAdvancedColorKind.HighDynamicRange;
				HDREnabled = !HDRNotEnabled;
				if (HDREnabled)
				{
					SystemHDRStatusText = "HDR_Status_Enabled".GetLocalized();
				}
				else if (HDRNotSupported)
				{
					SystemHDRStatusText = "HDR_Status_NotSupported".GetLocalized();
				}
				else
				{
					SystemHDRStatusText = "HDR_Status_NotEnabled".GetLocalized();
				}
				DisplayColorSpace = advancedColorInfo.CurrentAdvancedColorKind switch
				{
					DisplayAdvancedColorKind.StandardDynamicRange => "HDR_ColorSpace_SDR".GetLocalized(), 
					DisplayAdvancedColorKind.WideColorGamut => "HDR_ColorSpace_WCG".GetLocalized(), 
					DisplayAdvancedColorKind.HighDynamicRange => "HDR_ColorSpace_HDR".GetLocalized(), 
					_ => "HDR_ColorSpace_Unknown".GetLocalized(), 
				};
				DisplayMaxLuminance = $"{advancedColorInfo.MaxLuminanceInNits:F0} nits";
				DisplayFullFrameLuminance = $"{advancedColorInfo.MaxAverageFullFrameLuminanceInNits:F0} nits";
				DisplaySdrWhiteLevel = $"{advancedColorInfo.SdrWhiteLevelInNits:F0} nits";
				DisplayInfomation = $"色彩空间: {DisplayColorSpace}\n峰值亮度: {DisplayMaxLuminance}\n最大全屏亮度: {DisplayFullFrameLuminance}\nSDR白色亮度: {DisplaySdrWhiteLevel}";
			}
		}
		catch
		{
			SystemHDRStatusText = "HDR_Status_Unavailable".GetLocalized();
			DisplayColorSpace = "HDR_UnableToRead".GetLocalized();
			DisplayMaxLuminance = "-";
			DisplayFullFrameLuminance = "-";
			DisplaySdrWhiteLevel = "-";
		}
	}

	[RelayCommand]
	private void Reset()
	{
		MaxLuminance = 1000;
		SceneLuminance = 300;
		UILuminance = 350;
		IsGenshinHDRForceEnabled = false;
		SaveSettings();
	}

	[RelayCommand]
	private void AutoAdjust()
	{
		if (_displayInformation == null)
		{
			return;
		}
		try
		{
			DisplayAdvancedColorInfo advancedColorInfo = _displayInformation.GetAdvancedColorInfo();
			if (advancedColorInfo != null)
			{
				double value = ((advancedColorInfo.MaxLuminanceInNits > 0.0) ? advancedColorInfo.MaxLuminanceInNits : 1000.0);
				double num = ((advancedColorInfo.SdrWhiteLevelInNits > 0.0) ? advancedColorInfo.SdrWhiteLevelInNits : 200.0);
				MaxLuminance = (int)Math.Clamp(value, 300.0, 2000.0);
				SceneLuminance = (int)Math.Clamp(num + 20.0, 100.0, 500.0);
				UILuminance = Math.Clamp(SceneLuminance + 50, 150, 550);
				SaveSettings();
			}
		}
		catch
		{
		}
	}

	public void Close()
	{
		if (_hostFlyout != null)
		{
			_hostFlyout.Hide();
			return;
		}
		DependencyObject dependencyObject = this;
		while (dependencyObject != null)
		{
			if (dependencyObject is Popup popup)
			{
				popup.IsOpen = false;
				break;
			}
			dependencyObject = VisualTreeHelper.GetParent(dependencyObject);
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///Views/Controls/GenshinHDRSettingPanel.xaml");
			Application.LoadComponent(this, resourceLocator, ComponentResourceLocation.Application);
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public void Connect(int connectionId, object target)
	{
		_contentLoaded = true;
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public IComponentConnector GetBindingConnector(int connectionId, object target)
	{
		IComponentConnector result = null;
		if (connectionId == 1)
		{
			UserControl obj = (UserControl)target;
			GenshinHDRSettingPanel_obj1_Bindings genshinHDRSettingPanel_obj1_Bindings = new GenshinHDRSettingPanel_obj1_Bindings();
			result = genshinHDRSettingPanel_obj1_Bindings;
			genshinHDRSettingPanel_obj1_Bindings.SetDataRoot(this);
			Bindings = genshinHDRSettingPanel_obj1_Bindings;
			obj.Loading += genshinHDRSettingPanel_obj1_Bindings.Loading;
		}
		return result;
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.INotifyPropertyChangedGenerator", "8.4.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	private void OnPropertyChanged(PropertyChangedEventArgs e)
	{
		this.PropertyChanged?.Invoke(this, e);
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.INotifyPropertyChangedGenerator", "8.4.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
	{
		OnPropertyChanged(new PropertyChangedEventArgs(propertyName));
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.INotifyPropertyChangedGenerator", "8.4.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	private bool SetProperty<T>([NotNullIfNotNull("newValue")] ref T field, T newValue, [CallerMemberName] string? propertyName = null)
	{
		if (EqualityComparer<T>.Default.Equals(field, newValue))
		{
			return false;
		}
		field = newValue;
		OnPropertyChanged(propertyName);
		return true;
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.INotifyPropertyChangedGenerator", "8.4.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	private bool SetProperty<T>([NotNullIfNotNull("newValue")] ref T field, T newValue, IEqualityComparer<T> comparer, [CallerMemberName] string? propertyName = null)
	{
		if (comparer.Equals(field, newValue))
		{
			return false;
		}
		field = newValue;
		OnPropertyChanged(propertyName);
		return true;
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.INotifyPropertyChangedGenerator", "8.4.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	private bool SetProperty<T>(T oldValue, T newValue, Action<T> callback, [CallerMemberName] string? propertyName = null)
	{
		if (EqualityComparer<T>.Default.Equals(oldValue, newValue))
		{
			return false;
		}
		callback(newValue);
		OnPropertyChanged(propertyName);
		return true;
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.INotifyPropertyChangedGenerator", "8.4.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	private bool SetProperty<T>(T oldValue, T newValue, IEqualityComparer<T> comparer, Action<T> callback, [CallerMemberName] string? propertyName = null)
	{
		if (comparer.Equals(oldValue, newValue))
		{
			return false;
		}
		callback(newValue);
		OnPropertyChanged(propertyName);
		return true;
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.INotifyPropertyChangedGenerator", "8.4.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	private bool SetProperty<TModel, T>(T oldValue, T newValue, TModel model, Action<TModel, T> callback, [CallerMemberName] string? propertyName = null) where TModel : class
	{
		if (EqualityComparer<T>.Default.Equals(oldValue, newValue))
		{
			return false;
		}
		callback(model, newValue);
		OnPropertyChanged(propertyName);
		return true;
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.INotifyPropertyChangedGenerator", "8.4.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	private bool SetProperty<TModel, T>(T oldValue, T newValue, IEqualityComparer<T> comparer, TModel model, Action<TModel, T> callback, [CallerMemberName] string? propertyName = null) where TModel : class
	{
		if (comparer.Equals(oldValue, newValue))
		{
			return false;
		}
		callback(model, newValue);
		OnPropertyChanged(propertyName);
		return true;
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.INotifyPropertyChangedGenerator", "8.4.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	private bool SetPropertyAndNotifyOnCompletion([NotNull] ref TaskNotifier? taskNotifier, Task? newValue, [CallerMemberName] string? propertyName = null)
	{
		return SetPropertyAndNotifyOnCompletion(taskNotifier ?? (taskNotifier = new TaskNotifier()), newValue, null, propertyName);
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.INotifyPropertyChangedGenerator", "8.4.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	private bool SetPropertyAndNotifyOnCompletion([NotNull] ref TaskNotifier? taskNotifier, Task? newValue, Action<Task?> callback, [CallerMemberName] string? propertyName = null)
	{
		return SetPropertyAndNotifyOnCompletion(taskNotifier ?? (taskNotifier = new TaskNotifier()), newValue, callback, propertyName);
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.INotifyPropertyChangedGenerator", "8.4.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	private bool SetPropertyAndNotifyOnCompletion<T>([NotNull] ref TaskNotifier<T>? taskNotifier, Task<T>? newValue, [CallerMemberName] string? propertyName = null)
	{
		return SetPropertyAndNotifyOnCompletion(taskNotifier ?? (taskNotifier = new TaskNotifier<T>()), newValue, null, propertyName);
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.INotifyPropertyChangedGenerator", "8.4.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	private bool SetPropertyAndNotifyOnCompletion<T>([NotNull] ref TaskNotifier<T>? taskNotifier, Task<T>? newValue, Action<Task<T>?> callback, [CallerMemberName] string? propertyName = null)
	{
		return SetPropertyAndNotifyOnCompletion(taskNotifier ?? (taskNotifier = new TaskNotifier<T>()), newValue, callback, propertyName);
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.INotifyPropertyChangedGenerator", "8.4.0.0")]
	[DebuggerNonUserCode]
	[ExcludeFromCodeCoverage]
	private bool SetPropertyAndNotifyOnCompletion<TTask>(ITaskNotifier<TTask> taskNotifier, TTask? newValue, Action<TTask?>? callback, [CallerMemberName] string? propertyName = null) where TTask : Task
	{
		if (taskNotifier.Task == newValue)
		{
			return false;
		}
		bool num = newValue?.IsCompleted ?? true;
		taskNotifier.Task = newValue;
		OnPropertyChanged(propertyName);
		if (num)
		{
			if (callback != null)
			{
				callback(newValue);
			}
			return true;
		}
		MonitorTask();
		return true;
		async void MonitorTask()
		{
			await newValue.GetAwaitableWithoutEndValidation();
			if (taskNotifier.Task == newValue)
			{
				OnPropertyChanged(propertyName);
			}
			if (callback != null)
			{
				callback(newValue);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnMaxLuminanceChanged(int value)
	{
		TriggerAutoSave();
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnSceneLuminanceChanged(int value)
	{
		TriggerAutoSave();
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnUILuminanceChanged(int value)
	{
		TriggerAutoSave();
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnIsGenshinHDRForceEnabledChanged(bool value)
	{
		TriggerAutoSave();
	}
}
