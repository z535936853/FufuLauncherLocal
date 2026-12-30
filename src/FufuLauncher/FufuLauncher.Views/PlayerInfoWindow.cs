using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text.Json;
using System.Threading.Tasks;
using FufuLauncher.Helpers;
using FufuLauncher.Models;
using Microsoft.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Documents;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using MihoyoBBS;
using WinRT;
using WinRT.FufuLauncherVtableClasses;
using Windows.Foundation;
using Windows.Graphics.Imaging;
using Windows.Storage.Streams;
using Windows.System;
using Windows.UI;

namespace FufuLauncher.Views;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.Data.INotifyPropertyChanged")]
[WinRTExposedType(typeof(FufuLauncher_Views_AchievementWindowWinRTTypeDetails))]
public sealed class PlayerInfoWindow : Window, INotifyPropertyChanged, IComponentConnector
{
	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private interface IPlayerInfoWindow_Bindings
	{
		void Initialize();

		void Update();

		void StopTracking();

		void DisconnectUnloadedObject(int connectionId);
	}

	private interface IPlayerInfoWindow_BindingsScopeConnector
	{
		WeakReference Parent { get; set; }

		bool ContainsElement(int connectionId);

		void RegisterForElementConnection(int connectionId, IComponentConnector connector);
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	private static class XamlBindingSetters
	{
		public static void Set_Microsoft_UI_Xaml_Controls_Panel_Background(Panel obj, Brush value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = (Brush)XamlBindingHelper.ConvertValue(typeof(Brush), targetNullValue);
			}
			obj.Background = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(TextBlock obj, string value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = targetNullValue;
			}
			obj.Text = value ?? string.Empty;
		}

		public static void Set_Microsoft_UI_Xaml_Documents_Run_Text(Run obj, string value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = targetNullValue;
			}
			obj.Text = value ?? string.Empty;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(ItemsControl obj, object value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = XamlBindingHelper.ConvertValue(typeof(object), targetNullValue);
			}
			obj.ItemsSource = value;
		}

		public static void Set_Microsoft_UI_Xaml_UIElement_Visibility(UIElement obj, Visibility value)
		{
			obj.Visibility = value;
		}

		public static void Set_Microsoft_UI_Xaml_Media_ImageBrush_ImageSource(ImageBrush obj, ImageSource value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = (ImageSource)XamlBindingHelper.ConvertValue(typeof(ImageSource), targetNullValue);
			}
			obj.ImageSource = value;
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(FufuLauncher_Views_GachaAnalysisWindow_GachaAnalysisWindow_obj30_BindingsWinRTTypeDetails))]
	private class PlayerInfoWindow_obj15_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, IPlayerInfoWindow_Bindings
	{
		private ArtifactDetail dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private bool removedDataContextHandler;

		private WeakReference obj15;

		private TextBlock obj16;

		private TextBlock obj17;

		private TextBlock obj18;

		private TextBlock obj19;

		private TextBlock obj20;

		private TextBlock obj21;

		private TextBlock obj22;

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 15:
				obj15 = new WeakReference(target.As<Grid>());
				break;
			case 16:
				obj16 = target.As<TextBlock>();
				break;
			case 17:
				obj17 = target.As<TextBlock>();
				break;
			case 18:
				obj18 = target.As<TextBlock>();
				break;
			case 19:
				obj19 = target.As<TextBlock>();
				break;
			case 20:
				obj20 = target.As<TextBlock>();
				break;
			case 21:
				obj21 = target.As<TextBlock>();
				break;
			case 22:
				obj22 = target.As<TextBlock>();
				break;
			}
		}

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		public IComponentConnector GetBindingConnector(int connectionId, object target)
		{
			return null;
		}

		public void DataContextChangedHandler(FrameworkElement sender, DataContextChangedEventArgs args)
		{
			if (SetDataRoot(args.NewValue))
			{
				Update();
			}
		}

		public bool ProcessBinding(uint phase)
		{
			throw new NotImplementedException();
		}

		public int ProcessBindings(ContainerContentChangingEventArgs args)
		{
			int nextPhase = -1;
			ProcessBindings(args.Item, args.ItemIndex, (int)args.Phase, out nextPhase);
			return nextPhase;
		}

		public void ResetTemplate()
		{
			Recycle();
		}

		public void ProcessBindings(object item, int itemIndex, int phase, out int nextPhase)
		{
			nextPhase = -1;
			if (phase == 0)
			{
				nextPhase = -1;
				SetDataRoot(item);
				if (!removedDataContextHandler)
				{
					removedDataContextHandler = true;
					Grid grid = obj15.Target as Grid;
					if (grid != null)
					{
						grid.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<ArtifactDetail>(), 1 << phase);
		}

		public void Recycle()
		{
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
		}

		public void DisconnectUnloadedObject(int connectionId)
		{
			throw new ArgumentException("No unloadable elements to disconnect.");
		}

		public bool SetDataRoot(object newDataRoot)
		{
			if (newDataRoot != null)
			{
				dataRoot = newDataRoot.As<ArtifactDetail>();
				return true;
			}
			return false;
		}

		private void Update_(ArtifactDetail obj, int phase)
		{
			if (obj != null && (phase & -2147483647) != 0)
			{
				Update_Name(obj.Name, phase);
				Update_SubStat1(obj.SubStat1, phase);
				Update_SubStat2(obj.SubStat2, phase);
				Update_SubStat3(obj.SubStat3, phase);
				Update_SubStat4(obj.SubStat4, phase);
				Update_MainStatDisplay(obj.MainStatDisplay, phase);
				Update_Type(obj.Type, phase);
			}
		}

		private void Update_Name(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj16, obj, null);
			}
		}

		private void Update_SubStat1(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj17, obj, null);
			}
		}

		private void Update_SubStat2(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj18, obj, null);
			}
		}

		private void Update_SubStat3(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj19, obj, null);
			}
		}

		private void Update_SubStat4(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj20, obj, null);
			}
		}

		private void Update_MainStatDisplay(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj21, obj, null);
			}
		}

		private void Update_Type(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj22, obj, null);
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(FufuLauncher_Views_GachaAnalysisWindow_GachaAnalysisWindow_obj30_BindingsWinRTTypeDetails))]
	private class PlayerInfoWindow_obj40_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, IPlayerInfoWindow_Bindings
	{
		private RoleData dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private bool removedDataContextHandler;

		private WeakReference obj40;

		private TextBlock obj41;

		private TextBlock obj42;

		private ImageBrush obj43;

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 40:
				obj40 = new WeakReference(target.As<Grid>());
				break;
			case 41:
				obj41 = target.As<TextBlock>();
				break;
			case 42:
				obj42 = target.As<TextBlock>();
				break;
			case 43:
				obj43 = target.As<ImageBrush>();
				break;
			}
		}

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		public IComponentConnector GetBindingConnector(int connectionId, object target)
		{
			return null;
		}

		public void DataContextChangedHandler(FrameworkElement sender, DataContextChangedEventArgs args)
		{
			if (SetDataRoot(args.NewValue))
			{
				Update();
			}
		}

		public bool ProcessBinding(uint phase)
		{
			throw new NotImplementedException();
		}

		public int ProcessBindings(ContainerContentChangingEventArgs args)
		{
			int nextPhase = -1;
			ProcessBindings(args.Item, args.ItemIndex, (int)args.Phase, out nextPhase);
			return nextPhase;
		}

		public void ResetTemplate()
		{
			Recycle();
		}

		public void ProcessBindings(object item, int itemIndex, int phase, out int nextPhase)
		{
			nextPhase = -1;
			if (phase == 0)
			{
				nextPhase = -1;
				SetDataRoot(item);
				if (!removedDataContextHandler)
				{
					removedDataContextHandler = true;
					Grid grid = obj40.Target as Grid;
					if (grid != null)
					{
						grid.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<RoleData>(), 1 << phase);
		}

		public void Recycle()
		{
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
		}

		public void DisconnectUnloadedObject(int connectionId)
		{
			throw new ArgumentException("No unloadable elements to disconnect.");
		}

		public bool SetDataRoot(object newDataRoot)
		{
			if (newDataRoot != null)
			{
				dataRoot = newDataRoot.As<RoleData>();
				return true;
			}
			return false;
		}

		private void Update_(RoleData obj, int phase)
		{
			if (obj != null && (phase & -2147483647) != 0)
			{
				Update_Name(obj.Name, phase);
				Update_LevelDisplay(obj.LevelDisplay, phase);
				Update_SafeIconImage(obj.SafeIconImage, phase);
			}
		}

		private void Update_Name(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj41, obj, null);
			}
		}

		private void Update_LevelDisplay(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj42, obj, null);
			}
		}

		private void Update_SafeIconImage(BitmapImage obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Media_ImageBrush_ImageSource(obj43, obj, null);
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.Markup.IComponentConnector")]
	[WinRTExposedType(typeof(FufuLauncher_Views_AboutPage_AboutPage_obj1_BindingsWinRTTypeDetails))]
	private class PlayerInfoWindow_obj1_Bindings : IComponentConnector, IPlayerInfoWindow_Bindings
	{
		private delegate void InvokeFunctionDelegate(int phase);

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		private class PlayerInfoWindow_obj1_BindingsTracking
		{
			private WeakReference<PlayerInfoWindow_obj1_Bindings> weakRefToBindingObj;

			public PlayerInfoWindow_obj1_BindingsTracking(PlayerInfoWindow_obj1_Bindings obj)
			{
				weakRefToBindingObj = new WeakReference<PlayerInfoWindow_obj1_Bindings>(obj);
			}

			public PlayerInfoWindow_obj1_Bindings TryGetBindingObject()
			{
				PlayerInfoWindow_obj1_Bindings target = null;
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
				PlayerInfoWindow_obj1_Bindings playerInfoWindow_obj1_Bindings = TryGetBindingObject();
				if (playerInfoWindow_obj1_Bindings == null)
				{
					return;
				}
				string propertyName = e.PropertyName;
				PlayerInfoWindow playerInfoWindow = sender as PlayerInfoWindow;
				if (string.IsNullOrEmpty(propertyName))
				{
					if (playerInfoWindow != null)
					{
						playerInfoWindow_obj1_Bindings.Update_CurrentRoleGradient(playerInfoWindow.CurrentRoleGradient, 1073741824);
						playerInfoWindow_obj1_Bindings.Update_CurrentRole(playerInfoWindow.CurrentRole, 1073741824);
						playerInfoWindow_obj1_Bindings.Update_M_IsNotZero_1732571409(1073741824);
						playerInfoWindow_obj1_Bindings.Update_M_IsNotZero_1869537253(1073741824);
						playerInfoWindow_obj1_Bindings.Update_M_IsNotZero_2213763796(1073741824);
					}
				}
				else
				{
					switch (propertyName)
					{
					case "CurrentRoleGradient":
						if (playerInfoWindow != null)
						{
							playerInfoWindow_obj1_Bindings.Update_CurrentRoleGradient(playerInfoWindow.CurrentRoleGradient, 1073741824);
						}
						break;
					case "CurrentRole":
						if (playerInfoWindow != null)
						{
							playerInfoWindow_obj1_Bindings.Update_CurrentRole(playerInfoWindow.CurrentRole, 1073741824);
						}
						break;
					case "IsNotZero":
						if (playerInfoWindow != null)
						{
							playerInfoWindow_obj1_Bindings.Update_M_IsNotZero_1732571409(1073741824);
							playerInfoWindow_obj1_Bindings.Update_M_IsNotZero_1869537253(1073741824);
							playerInfoWindow_obj1_Bindings.Update_M_IsNotZero_2213763796(1073741824);
						}
						break;
					}
				}
				playerInfoWindow_obj1_Bindings.CompleteUpdate(1073741824);
			}

			public void UpdateChildListeners_(PlayerInfoWindow obj)
			{
				PlayerInfoWindow_obj1_Bindings playerInfoWindow_obj1_Bindings = TryGetBindingObject();
				if (playerInfoWindow_obj1_Bindings != null)
				{
					if (playerInfoWindow_obj1_Bindings.dataRoot != null)
					{
						((INotifyPropertyChanged)playerInfoWindow_obj1_Bindings.dataRoot).PropertyChanged -= PropertyChanged_;
					}
					if (obj != null)
					{
						playerInfoWindow_obj1_Bindings.dataRoot = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_;
					}
				}
			}
		}

		private PlayerInfoWindow dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private Grid obj5;

		private TextBlock obj7;

		private TextBlock obj8;

		private TextBlock obj9;

		private TextBlock obj10;

		private Run obj11;

		private Run obj12;

		private GridView obj13;

		private TextBlock obj24;

		private TextBlock obj25;

		private TextBlock obj26;

		private TextBlock obj27;

		private TextBlock obj28;

		private TextBlock obj29;

		private TextBlock obj30;

		private TextBlock obj31;

		private TextBlock obj32;

		private TextBlock obj33;

		private TextBlock obj34;

		private TextBlock obj35;

		private TextBlock obj36;

		private PlayerInfoWindow_obj1_BindingsTracking bindingsTracking;

		private Dictionary<string, InvokeFunctionDelegate> PendingFunctionBindings = new Dictionary<string, InvokeFunctionDelegate>();

		public PlayerInfoWindow_obj1_Bindings()
		{
			bindingsTracking = new PlayerInfoWindow_obj1_BindingsTracking(this);
		}

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 5:
				obj5 = target.As<Grid>();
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
				obj11 = target.As<Run>();
				break;
			case 12:
				obj12 = target.As<Run>();
				break;
			case 13:
				obj13 = target.As<GridView>();
				break;
			case 24:
				obj24 = target.As<TextBlock>();
				break;
			case 25:
				obj25 = target.As<TextBlock>();
				break;
			case 26:
				obj26 = target.As<TextBlock>();
				break;
			case 27:
				obj27 = target.As<TextBlock>();
				break;
			case 28:
				obj28 = target.As<TextBlock>();
				break;
			case 29:
				obj29 = target.As<TextBlock>();
				break;
			case 30:
				obj30 = target.As<TextBlock>();
				break;
			case 31:
				obj31 = target.As<TextBlock>();
				break;
			case 32:
				obj32 = target.As<TextBlock>();
				break;
			case 33:
				obj33 = target.As<TextBlock>();
				break;
			case 34:
				obj34 = target.As<TextBlock>();
				break;
			case 35:
				obj35 = target.As<TextBlock>();
				break;
			case 36:
				obj36 = target.As<TextBlock>();
				break;
			case 6:
			case 14:
			case 15:
			case 16:
			case 17:
			case 18:
			case 19:
			case 20:
			case 21:
			case 22:
			case 23:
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
				dataRoot = newDataRoot.As<PlayerInfoWindow>();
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

		private bool TryGet_CurrentRole_PhysicalDmg(out string val)
		{
			if (TryGet_CurrentRole(out var val2) && val2 != null)
			{
				val = val2.PhysicalDmg;
				return true;
			}
			val = null;
			return false;
		}

		private bool TryGet_CurrentRole(out RoleData val)
		{
			if (TryGet_(out var val2) && val2 != null)
			{
				val = val2.CurrentRole;
				return true;
			}
			val = null;
			return false;
		}

		private bool TryGet_(out PlayerInfoWindow val)
		{
			val = dataRoot;
			return true;
		}

		private bool TryGet_CurrentRole_WaterDmg(out string val)
		{
			if (TryGet_CurrentRole(out var val2) && val2 != null)
			{
				val = val2.WaterDmg;
				return true;
			}
			val = null;
			return false;
		}

		private bool TryGet_CurrentRole_FireDmg(out string val)
		{
			if (TryGet_CurrentRole(out var val2) && val2 != null)
			{
				val = val2.FireDmg;
				return true;
			}
			val = null;
			return false;
		}

		private void Invoke_M_IsNotZero_1732571409(int phase)
		{
			if (TryGet_CurrentRole_PhysicalDmg(out var val))
			{
				Visibility value = dataRoot.IsNotZero(val);
				if ((phase & -1073741823) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj24, value);
				}
			}
		}

		private void Invoke_M_IsNotZero_1869537253(int phase)
		{
			if (TryGet_CurrentRole_WaterDmg(out var val))
			{
				Visibility value = dataRoot.IsNotZero(val);
				if ((phase & -1073741823) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj25, value);
				}
			}
		}

		private void Invoke_M_IsNotZero_2213763796(int phase)
		{
			if (TryGet_CurrentRole_FireDmg(out var val))
			{
				Visibility value = dataRoot.IsNotZero(val);
				if ((phase & -1073741823) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj26, value);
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

		private void Update_(PlayerInfoWindow obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_(obj);
			if (obj != null && (phase & -1073741823) != 0)
			{
				Update_CurrentRoleGradient(obj.CurrentRoleGradient, phase);
				Update_CurrentRole(obj.CurrentRole, phase);
				Update_M_IsNotZero_1732571409(phase);
				Update_M_IsNotZero_1869537253(phase);
				Update_M_IsNotZero_2213763796(phase);
			}
			CompleteUpdate(phase);
		}

		private void Update_CurrentRoleGradient(Brush obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Panel_Background(obj5, obj, null);
			}
		}

		private void Update_CurrentRole(RoleData obj, int phase)
		{
			if (obj != null && (phase & -1073741823) != 0)
			{
				Update_CurrentRole_SkillQ(obj.SkillQ, phase);
				Update_CurrentRole_SkillE(obj.SkillE, phase);
				Update_CurrentRole_SkillA(obj.SkillA, phase);
				Update_CurrentRole_WeaponName(obj.WeaponName, phase);
				Update_CurrentRole_WeaponLevel(obj.WeaponLevel, phase);
				Update_CurrentRole_WeaponRefinement(obj.WeaponRefinement, phase);
				Update_CurrentRole_Artifacts(obj.Artifacts, phase);
				Update_CurrentRole_PhysicalDmg(obj.PhysicalDmg, phase);
				Update_CurrentRole_WaterDmg(obj.WaterDmg, phase);
				Update_CurrentRole_FireDmg(obj.FireDmg, phase);
				Update_CurrentRole_Recharge(obj.Recharge, phase);
				Update_CurrentRole_CritDmg(obj.CritDmg, phase);
				Update_CurrentRole_CritRate(obj.CritRate, phase);
				Update_CurrentRole_ElementMastery(obj.ElementMastery, phase);
				Update_CurrentRole_Defend(obj.Defend, phase);
				Update_CurrentRole_Attack(obj.Attack, phase);
				Update_CurrentRole_Hp(obj.Hp, phase);
				Update_CurrentRole_Name(obj.Name, phase);
				Update_CurrentRole_ArtifactsSetSummary(obj.ArtifactsSetSummary, phase);
			}
		}

		private void Update_CurrentRole_SkillQ(int obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj7, obj.ToString(), null);
			}
		}

		private void Update_CurrentRole_SkillE(int obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj8, obj.ToString(), null);
			}
		}

		private void Update_CurrentRole_SkillA(int obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj9, obj.ToString(), null);
			}
		}

		private void Update_CurrentRole_WeaponName(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj10, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj36, obj, null);
			}
		}

		private void Update_CurrentRole_WeaponLevel(int obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Documents_Run_Text(obj11, obj.ToString(), null);
			}
		}

		private void Update_CurrentRole_WeaponRefinement(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Documents_Run_Text(obj12, obj, null);
			}
		}

		private void Update_CurrentRole_Artifacts(List<ArtifactDetail> obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj13, obj, null);
			}
		}

		private void Update_CurrentRole_PhysicalDmg(string obj, int phase)
		{
			if (obj != null)
			{
				Update_M_IsNotZero_1732571409(phase);
			}
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj24, obj, null);
			}
		}

		private void Update_M_IsNotZero_1732571409(int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				PendingFunctionBindings["M_IsNotZero_1732571409"] = Invoke_M_IsNotZero_1732571409;
			}
		}

		private void Update_CurrentRole_WaterDmg(string obj, int phase)
		{
			if (obj != null)
			{
				Update_M_IsNotZero_1869537253(phase);
			}
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj25, obj, null);
			}
		}

		private void Update_M_IsNotZero_1869537253(int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				PendingFunctionBindings["M_IsNotZero_1869537253"] = Invoke_M_IsNotZero_1869537253;
			}
		}

		private void Update_CurrentRole_FireDmg(string obj, int phase)
		{
			if (obj != null)
			{
				Update_M_IsNotZero_2213763796(phase);
			}
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj26, obj, null);
			}
		}

		private void Update_M_IsNotZero_2213763796(int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				PendingFunctionBindings["M_IsNotZero_2213763796"] = Invoke_M_IsNotZero_2213763796;
			}
		}

		private void Update_CurrentRole_Recharge(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj27, obj, null);
			}
		}

		private void Update_CurrentRole_CritDmg(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj28, obj, null);
			}
		}

		private void Update_CurrentRole_CritRate(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj29, obj, null);
			}
		}

		private void Update_CurrentRole_ElementMastery(int obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj30, obj.ToString(), null);
			}
		}

		private void Update_CurrentRole_Defend(double obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj31, obj.ToString(), null);
			}
		}

		private void Update_CurrentRole_Attack(double obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj32, obj.ToString(), null);
			}
		}

		private void Update_CurrentRole_Hp(double obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj33, obj.ToString(), null);
			}
		}

		private void Update_CurrentRole_Name(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj34, obj, null);
			}
		}

		private void Update_CurrentRole_ArtifactsSetSummary(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj35, obj, null);
			}
		}
	}

	private readonly HttpClient _httpClient = new HttpClient();

	private readonly string _cacheFilePath;

	private readonly string _userConfigPath;

	private string _myUid;

	private RoleData _currentRole;

	private Brush _currentRoleGradient;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid AppTitleBar;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock EmptyTipText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid DetailContainer;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ListView RoleListView;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ProgressRing LoadingRing;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBox UidTextBox;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private bool _contentLoaded;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private IPlayerInfoWindow_Bindings Bindings;

	public RoleData CurrentRole
	{
		get
		{
			return _currentRole;
		}
		set
		{
			if (_currentRole != value)
			{
				_currentRole = value;
				this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("CurrentRole"));
				if (_currentRole != null)
				{
					CurrentRoleGradient = new SolidColorBrush(Colors.Transparent);
					UpdateRoleGradientAsync(_currentRole.PortraitUrl);
				}
			}
		}
	}

	public Brush CurrentRoleGradient
	{
		get
		{
			return _currentRoleGradient;
		}
		set
		{
			_currentRoleGradient = value;
			this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("CurrentRoleGradient"));
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public PlayerInfoWindow()
	{
		InitializeComponent();
		base.ExtendsContentIntoTitleBar = true;
		SetTitleBar(AppTitleBar);
		_userConfigPath = Path.Combine(AppPaths.DataDir, "config.json");
		string dataDir = AppPaths.DataDir;
		_cacheFilePath = Path.Combine(dataDir, "player_roles.json");
		InitializeAsync();
	}

	private async Task InitializeAsync()
	{
		await LoadUserConfigAsync();
		if (!string.IsNullOrEmpty(_myUid))
		{
			UidTextBox.Text = _myUid;
			await LoadCachedDataAsync();
		}
	}

	private async Task LoadUserConfigAsync()
	{
		try
		{
			if (File.Exists(_userConfigPath))
			{
				Config config = JsonSerializer.Deserialize<Config>(await File.ReadAllTextAsync(_userConfigPath));
				if (config?.Display != null && !string.IsNullOrEmpty(config.Display.GameUid))
				{
					_myUid = config.Display.GameUid;
				}
			}
		}
		catch
		{
		}
	}

	private async Task LoadCachedDataAsync()
	{
		_ = 1;
		try
		{
			if (File.Exists(_cacheFilePath))
			{
				List<RoleData> list = JsonSerializer.Deserialize<List<RoleData>>(await File.ReadAllTextAsync(_cacheFilePath));
				if (list != null && list.Count > 0)
				{
					DisplayData(list);
				}
			}
			else if (!string.IsNullOrEmpty(_myUid))
			{
				await FetchDataAsync(_myUid, isSave: true);
			}
		}
		catch
		{
		}
	}

	private async Task FetchDataAsync(string uid, bool isSave)
	{
		if (string.IsNullOrEmpty(uid))
		{
			return;
		}
		LoadingRing.IsActive = true;
		RoleListView.IsEnabled = false;
		try
		{
			string requestUri = $"https://api.lelaer.com/ys/getPlayerRecord.php?uid={uid}";
			PlayerRecordResponse playerRecordResponse = JsonSerializer.Deserialize<PlayerRecordResponse>(await _httpClient.GetStringAsync(requestUri));
			if (playerRecordResponse != null && playerRecordResponse.Result != null && playerRecordResponse.Result.RoleData != null)
			{
				List<RoleData> roleData = playerRecordResponse.Result.RoleData;
				DisplayData(roleData);
				if (isSave)
				{
					await SaveToCacheAsync(roleData);
				}
			}
		}
		catch (Exception)
		{
		}
		finally
		{
			LoadingRing.IsActive = false;
			RoleListView.IsEnabled = true;
		}
	}

	private void DisplayData(List<RoleData> roles)
	{
		RoleListView.ItemsSource = roles;
		if (roles.Count > 0)
		{
			RoleListView.SelectedIndex = 0;
		}
	}

	private async Task SaveToCacheAsync(List<RoleData> roles)
	{
		try
		{
			string directoryName = Path.GetDirectoryName(_cacheFilePath);
			if (!Directory.Exists(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
			string contents = JsonSerializer.Serialize(roles);
			await File.WriteAllTextAsync(_cacheFilePath, contents);
		}
		catch
		{
		}
	}

	private async void OnQueryClick(object sender, RoutedEventArgs e)
	{
		string text = UidTextBox.Text.Trim();
		if (!string.IsNullOrEmpty(text))
		{
			await FetchDataAsync(text, isSave: false);
		}
	}

	private async void OnRefreshMyDataClick(object sender, RoutedEventArgs e)
	{
		if (!string.IsNullOrEmpty(_myUid))
		{
			UidTextBox.Text = _myUid;
			await FetchDataAsync(_myUid, isSave: true);
		}
	}

	private void OnRoleSelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (RoleListView.SelectedItem is RoleData currentRole)
		{
			CurrentRole = currentRole;
			EmptyTipText.Visibility = Visibility.Collapsed;
			DetailContainer.Visibility = Visibility.Visible;
		}
	}

	public Visibility IsNotZero(string val)
	{
		if (string.IsNullOrEmpty(val) || val == "0%" || val == "0")
		{
			return Visibility.Collapsed;
		}
		return Visibility.Visible;
	}

	private async void OnTeamWikiClick(object sender, RoutedEventArgs e)
	{
		try
		{
			await Launcher.LaunchUriAsync(new Uri("https://webstatic.mihoyo.com/ys/event/lineup-fe/index.html#/m/index"));
		}
		catch (Exception)
		{
		}
	}

	private async void OnArtifactSearchClick(object sender, RoutedEventArgs e)
	{
		if (sender is FrameworkElement { DataContext: ArtifactDetail dataContext } && !string.IsNullOrEmpty(dataContext.Name))
		{
			await Launcher.LaunchUriAsync(new Uri("https://www.miyoushe.com/ys/search?keyword=" + Uri.EscapeDataString(dataContext.Name)));
		}
	}

	private async Task UpdateRoleGradientAsync(string imageUrl)
	{
		if (string.IsNullOrEmpty(imageUrl))
		{
			return;
		}
		try
		{
			byte[] source = await _httpClient.GetByteArrayAsync(imageUrl);
			using InMemoryRandomAccessStream stream = new InMemoryRandomAccessStream();
			await stream.WriteAsync(source.AsBuffer());
			stream.Seek(0uL);
			BitmapDecoder obj = await BitmapDecoder.CreateAsync(stream);
			BitmapTransform transform = new BitmapTransform
			{
				ScaledWidth = 50u,
				ScaledHeight = 50u,
				InterpolationMode = BitmapInterpolationMode.NearestNeighbor
			};
			byte[] array = (await obj.GetPixelDataAsync(BitmapPixelFormat.Rgba8, BitmapAlphaMode.Premultiplied, transform, ExifOrientationMode.IgnoreExifOrientation, ColorManagementMode.DoNotColorManage)).DetachPixelData();
			Dictionary<uint, int> dictionary = new Dictionary<uint, int>();
			for (int i = 0; i < array.Length; i += 4)
			{
				byte b = array[i];
				byte b2 = array[i + 1];
				byte b3 = array[i + 2];
				if (array[i + 3] < 100)
				{
					continue;
				}
				int num = b + b2 + b3;
				if (num >= 50 && num <= 700)
				{
					uint key = (uint)((b / 32 << 16) | (b2 / 32 << 8) | (b3 / 32));
					if (dictionary.ContainsKey(key))
					{
						dictionary[key]++;
					}
					else
					{
						dictionary[key] = 1;
					}
				}
			}
			List<uint> list = (from x in dictionary.OrderByDescending((KeyValuePair<uint, int> x) => x.Value).Take(3)
				select x.Key).ToList();
			while (list.Count < 3)
			{
				if (list.Count > 0)
				{
					list.Add(list[0]);
				}
				else
				{
					list.Add(8421504u);
				}
			}
			Color color = GetColorFromUint(list[0]);
			Color color2 = GetColorFromUint(list[1]);
			Color color3 = GetColorFromUint(list[2]);
			LinearGradientBrush linearGradientBrush = new LinearGradientBrush
			{
				StartPoint = new Point(0f, 0f),
				EndPoint = new Point(1f, 1f)
			};
			linearGradientBrush.GradientStops.Add(new GradientStop
			{
				Color = color,
				Offset = 0.0
			});
			linearGradientBrush.GradientStops.Add(new GradientStop
			{
				Color = color2,
				Offset = 0.5
			});
			linearGradientBrush.GradientStops.Add(new GradientStop
			{
				Color = color3,
				Offset = 1.0
			});
			CurrentRoleGradient = linearGradientBrush;
		}
		catch
		{
			CurrentRoleGradient = new SolidColorBrush(Color.FromArgb(50, 128, 128, 128));
		}
		static Color GetColorFromUint(uint c)
		{
			byte b4 = (byte)((c >> 16) & 0xFF);
			byte b5 = (byte)((c >> 8) & 0xFF);
			byte b6 = (byte)(c & 0xFF);
			return Color.FromArgb(120, (byte)(b4 * 32), (byte)(b5 * 32), (byte)(b6 * 32));
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///Views/Windows/PlayerInfoWindow.xaml");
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
			EmptyTipText = target.As<TextBlock>();
			break;
		case 4:
			DetailContainer = target.As<Grid>();
			break;
		case 6:
			target.As<Button>().Click += OnTeamWikiClick;
			break;
		case 23:
			target.As<HyperlinkButton>().Click += OnArtifactSearchClick;
			break;
		case 37:
			RoleListView = target.As<ListView>();
			RoleListView.SelectionChanged += OnRoleSelectionChanged;
			break;
		case 38:
			LoadingRing = target.As<ProgressRing>();
			break;
		case 44:
			UidTextBox = target.As<TextBox>();
			break;
		case 45:
			target.As<Button>().Click += OnQueryClick;
			break;
		case 46:
			target.As<Button>().Click += OnRefreshMyDataClick;
			break;
		}
		_contentLoaded = true;
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public IComponentConnector GetBindingConnector(int connectionId, object target)
	{
		IComponentConnector result = null;
		switch (connectionId)
		{
		case 1:
		{
			Window obj = (Window)target;
			PlayerInfoWindow_obj1_Bindings playerInfoWindow_obj1_Bindings = new PlayerInfoWindow_obj1_Bindings();
			result = playerInfoWindow_obj1_Bindings;
			playerInfoWindow_obj1_Bindings.SetDataRoot(this);
			Bindings = playerInfoWindow_obj1_Bindings;
			obj.Activated += playerInfoWindow_obj1_Bindings.Activated;
			break;
		}
		case 15:
		{
			Grid grid2 = (Grid)target;
			PlayerInfoWindow_obj15_Bindings playerInfoWindow_obj15_Bindings = new PlayerInfoWindow_obj15_Bindings();
			result = playerInfoWindow_obj15_Bindings;
			playerInfoWindow_obj15_Bindings.SetDataRoot(grid2.DataContext);
			grid2.DataContextChanged += playerInfoWindow_obj15_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(grid2, playerInfoWindow_obj15_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(grid2, playerInfoWindow_obj15_Bindings);
			break;
		}
		case 40:
		{
			Grid grid = (Grid)target;
			PlayerInfoWindow_obj40_Bindings playerInfoWindow_obj40_Bindings = new PlayerInfoWindow_obj40_Bindings();
			result = playerInfoWindow_obj40_Bindings;
			playerInfoWindow_obj40_Bindings.SetDataRoot(grid.DataContext);
			grid.DataContextChanged += playerInfoWindow_obj40_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(grid, playerInfoWindow_obj40_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(grid, playerInfoWindow_obj40_Bindings);
			break;
		}
		}
		return result;
	}
}
