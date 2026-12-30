using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Messaging;
using FufuLauncher.Contracts.Services;
using FufuLauncher.Helpers;
using FufuLauncher.Messages;
using FufuLauncher.Models;
using FufuLauncher.Services;
using FufuLauncher.Services.CycleChallenge;
using Microsoft.UI;
using Microsoft.UI.Composition.SystemBackdrops;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Animation;
using Microsoft.UI.Xaml.Shapes;
using WinRT;
using WinRT.FufuLauncherVtableClasses;
using Windows.Foundation;
using Windows.Storage.Pickers;
using Windows.System;
using Windows.UI;

namespace FufuLauncher.Views;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.Markup.IComponentConnector")]
[WinRTExposedType(typeof(FufuLauncher_Views_AboutPage_AboutPage_obj1_BindingsWinRTTypeDetails))]
public sealed class CloudSyncWindow : Window, IComponentConnector
{
	private enum SlideChannel
	{
		MainTab,
		HutaoSubTab,
		AccountAuth,
		HutaoAuth
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private interface ICloudSyncWindow_Bindings
	{
		void Initialize();

		void Update();

		void StopTracking();

		void DisconnectUnloadedObject(int connectionId);
	}

	private interface ICloudSyncWindow_BindingsScopeConnector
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

		public static void Set_Microsoft_UI_Xaml_Controls_Primitives_ToggleButton_IsChecked(ToggleButton obj, bool? value, string targetNullValue)
		{
			if (!value.HasValue && targetNullValue != null)
			{
				value = (bool)XamlBindingHelper.ConvertValue(typeof(bool), targetNullValue);
			}
			obj.IsChecked = value;
		}

		public static void Set_Microsoft_UI_Xaml_FrameworkElement_Tag(FrameworkElement obj, object value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = XamlBindingHelper.ConvertValue(typeof(object), targetNullValue);
			}
			obj.Tag = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_ToolTipService_ToolTip(DependencyObject obj, object value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = XamlBindingHelper.ConvertValue(typeof(object), targetNullValue);
			}
			ToolTipService.SetToolTip(obj, value);
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(FufuLauncher_Views_GachaAnalysisWindow_GachaAnalysisWindow_obj30_BindingsWinRTTypeDetails))]
	private class CloudSyncWindow_obj30_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, ICloudSyncWindow_Bindings
	{
		private HutaoRankDisplayItem dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private bool removedDataContextHandler;

		private WeakReference obj30;

		private TextBlock obj31;

		private TextBlock obj32;

		private TextBlock obj33;

		private TextBlock obj34;

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 30:
				obj30 = new WeakReference(target.As<Grid>());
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
					Grid grid = obj30.Target as Grid;
					if (grid != null)
					{
						grid.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<HutaoRankDisplayItem>(), 1 << phase);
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
				dataRoot = newDataRoot.As<HutaoRankDisplayItem>();
				return true;
			}
			return false;
		}

		private void Update_(HutaoRankDisplayItem obj, int phase)
		{
			if (obj != null && (phase & -2147483647) != 0)
			{
				Update_RankNumberText(obj.RankNumberText, phase);
				Update_PrimaryText(obj.PrimaryText, phase);
				Update_SecondaryText(obj.SecondaryText, phase);
				Update_MetricText(obj.MetricText, phase);
			}
		}

		private void Update_RankNumberText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj31, obj, null);
			}
		}

		private void Update_PrimaryText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj32, obj, null);
			}
		}

		private void Update_SecondaryText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj33, obj, null);
			}
		}

		private void Update_MetricText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj34, obj, null);
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(FufuLauncher_Views_GachaAnalysisWindow_GachaAnalysisWindow_obj30_BindingsWinRTTypeDetails))]
	private class CloudSyncWindow_obj38_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, ICloudSyncWindow_Bindings
	{
		private HutaoUidRankDisplayItem dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private bool removedDataContextHandler;

		private WeakReference obj38;

		private Grid obj39;

		private TextBlock obj40;

		private TextBlock obj41;

		private TextBlock obj42;

		private TextBlock obj43;

		private TextBlock obj44;

		private TextBlock obj45;

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 38:
				obj38 = new WeakReference(target.As<StackPanel>());
				break;
			case 39:
				obj39 = target.As<Grid>();
				break;
			case 40:
				obj40 = target.As<TextBlock>();
				break;
			case 41:
				obj41 = target.As<TextBlock>();
				break;
			case 42:
				obj42 = target.As<TextBlock>();
				break;
			case 43:
				obj43 = target.As<TextBlock>();
				break;
			case 44:
				obj44 = target.As<TextBlock>();
				break;
			case 45:
				obj45 = target.As<TextBlock>();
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
					StackPanel stackPanel = obj38.Target as StackPanel;
					if (stackPanel != null)
					{
						stackPanel.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<HutaoUidRankDisplayItem>(), 1 << phase);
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
				dataRoot = newDataRoot.As<HutaoUidRankDisplayItem>();
				return true;
			}
			return false;
		}

		private void Update_(HutaoUidRankDisplayItem obj, int phase)
		{
			if (obj != null && (phase & -2147483647) != 0)
			{
				Update_RankGridVisibility(obj.RankGridVisibility, phase);
				Update_NoRecordHintText(obj.NoRecordHintText, phase);
				Update_NoRecordVisibility(obj.NoRecordVisibility, phase);
				Update_DamageLabel(obj.DamageLabel, phase);
				Update_DamageText(obj.DamageText, phase);
				Update_TakeDamageLabel(obj.TakeDamageLabel, phase);
				Update_TakeDamageText(obj.TakeDamageText, phase);
				Update_RoleTitle(obj.RoleTitle, phase);
			}
		}

		private void Update_RankGridVisibility(Visibility obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj39, obj);
			}
		}

		private void Update_NoRecordHintText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj40, obj, null);
			}
		}

		private void Update_NoRecordVisibility(Visibility obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj40, obj);
			}
		}

		private void Update_DamageLabel(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj41, obj, null);
			}
		}

		private void Update_DamageText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj42, obj, null);
			}
		}

		private void Update_TakeDamageLabel(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj43, obj, null);
			}
		}

		private void Update_TakeDamageText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj44, obj, null);
			}
		}

		private void Update_RoleTitle(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj45, obj, null);
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(FufuLauncher_Views_GachaAnalysisWindow_GachaAnalysisWindow_obj30_BindingsWinRTTypeDetails))]
	private class CloudSyncWindow_obj62_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, ICloudSyncWindow_Bindings
	{
		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		private class CloudSyncWindow_obj62_BindingsTracking
		{
			private WeakReference<CloudSyncWindow_obj62_Bindings> weakRefToBindingObj;

			public CloudSyncWindow_obj62_BindingsTracking(CloudSyncWindow_obj62_Bindings obj)
			{
				weakRefToBindingObj = new WeakReference<CloudSyncWindow_obj62_Bindings>(obj);
			}

			public CloudSyncWindow_obj62_Bindings TryGetBindingObject()
			{
				CloudSyncWindow_obj62_Bindings target = null;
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
				CloudSyncWindow_obj62_Bindings cloudSyncWindow_obj62_Bindings = TryGetBindingObject();
				if (cloudSyncWindow_obj62_Bindings == null)
				{
					return;
				}
				string propertyName = e.PropertyName;
				FufuCloudChallengeItem fufuCloudChallengeItem = sender as FufuCloudChallengeItem;
				if (string.IsNullOrEmpty(propertyName))
				{
					if (fufuCloudChallengeItem != null)
					{
						cloudSyncWindow_obj62_Bindings.Update_IsSelected(fufuCloudChallengeItem.IsSelected, 1073741824);
						cloudSyncWindow_obj62_Bindings.Update_TitleText(fufuCloudChallengeItem.TitleText, 1073741824);
					}
				}
				else if (!(propertyName == "IsSelected"))
				{
					if (propertyName == "TitleText" && fufuCloudChallengeItem != null)
					{
						cloudSyncWindow_obj62_Bindings.Update_TitleText(fufuCloudChallengeItem.TitleText, 1073741824);
					}
				}
				else if (fufuCloudChallengeItem != null)
				{
					cloudSyncWindow_obj62_Bindings.Update_IsSelected(fufuCloudChallengeItem.IsSelected, 1073741824);
				}
			}

			public void UpdateChildListeners_(FufuCloudChallengeItem obj)
			{
				CloudSyncWindow_obj62_Bindings cloudSyncWindow_obj62_Bindings = TryGetBindingObject();
				if (cloudSyncWindow_obj62_Bindings != null)
				{
					if (cloudSyncWindow_obj62_Bindings.dataRoot != null)
					{
						((INotifyPropertyChanged)cloudSyncWindow_obj62_Bindings.dataRoot).PropertyChanged -= PropertyChanged_;
					}
					if (obj != null)
					{
						cloudSyncWindow_obj62_Bindings.dataRoot = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_;
					}
				}
			}

			public void RegisterTwoWayListener_63(CheckBox sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(ToggleButton.IsCheckedProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_63_IsChecked();
				});
			}
		}

		private FufuCloudChallengeItem dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private bool removedDataContextHandler;

		private WeakReference obj62;

		private CheckBox obj63;

		private TextBlock obj64;

		private TextBlock obj65;

		private TextBlock obj66;

		private TextBlock obj67;

		private CloudSyncWindow_obj62_BindingsTracking bindingsTracking;

		public CloudSyncWindow_obj62_Bindings()
		{
			bindingsTracking = new CloudSyncWindow_obj62_BindingsTracking(this);
		}

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 62:
				obj62 = new WeakReference(target.As<Grid>());
				break;
			case 63:
				obj63 = target.As<CheckBox>();
				bindingsTracking.RegisterTwoWayListener_63(obj63);
				break;
			case 64:
				obj64 = target.As<TextBlock>();
				break;
			case 65:
				obj65 = target.As<TextBlock>();
				break;
			case 66:
				obj66 = target.As<TextBlock>();
				break;
			case 67:
				obj67 = target.As<TextBlock>();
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
					Grid grid = obj62.Target as Grid;
					if (grid != null)
					{
						grid.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<FufuCloudChallengeItem>(), 1 << phase);
		}

		public void Recycle()
		{
			bindingsTracking.ReleaseAllListeners();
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
				dataRoot = newDataRoot.As<FufuCloudChallengeItem>();
				return true;
			}
			return false;
		}

		private void Update_(FufuCloudChallengeItem obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_(obj);
			if (obj != null)
			{
				if ((phase & -1073741823) != 0)
				{
					Update_IsSelected(obj.IsSelected, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_PeriodText(obj.PeriodText, phase);
					Update_StatusBadgeText(obj.StatusBadgeText, phase);
				}
				if ((phase & -1073741823) != 0)
				{
					Update_TitleText(obj.TitleText, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_SummaryText(obj.SummaryText, phase);
				}
			}
		}

		private void Update_IsSelected(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ToggleButton_IsChecked(obj63, obj, null);
			}
		}

		private void Update_PeriodText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj64, obj, null);
			}
		}

		private void Update_StatusBadgeText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj65, obj, null);
			}
		}

		private void Update_TitleText(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj66, obj, null);
			}
		}

		private void Update_SummaryText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj67, obj, null);
			}
		}

		private void UpdateTwoWay_63_IsChecked()
		{
			if (initialized && dataRoot != null)
			{
				dataRoot.IsSelected = obj63.IsChecked.Value;
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(FufuLauncher_Views_GachaAnalysisWindow_GachaAnalysisWindow_obj30_BindingsWinRTTypeDetails))]
	private class CloudSyncWindow_obj77_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, ICloudSyncWindow_Bindings
	{
		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		private class CloudSyncWindow_obj77_BindingsTracking
		{
			private WeakReference<CloudSyncWindow_obj77_Bindings> weakRefToBindingObj;

			public CloudSyncWindow_obj77_BindingsTracking(CloudSyncWindow_obj77_Bindings obj)
			{
				weakRefToBindingObj = new WeakReference<CloudSyncWindow_obj77_Bindings>(obj);
			}

			public CloudSyncWindow_obj77_Bindings TryGetBindingObject()
			{
				CloudSyncWindow_obj77_Bindings target = null;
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
				CloudSyncWindow_obj77_Bindings cloudSyncWindow_obj77_Bindings = TryGetBindingObject();
				if (cloudSyncWindow_obj77_Bindings == null)
				{
					return;
				}
				string propertyName = e.PropertyName;
				FufuCloudUigfUidItem fufuCloudUigfUidItem = sender as FufuCloudUigfUidItem;
				if (string.IsNullOrEmpty(propertyName))
				{
					if (fufuCloudUigfUidItem != null)
					{
						cloudSyncWindow_obj77_Bindings.Update_IsSelected(fufuCloudUigfUidItem.IsSelected, 1073741824);
						cloudSyncWindow_obj77_Bindings.Update_DisplayTitle(fufuCloudUigfUidItem.DisplayTitle, 1073741824);
					}
				}
				else if (!(propertyName == "IsSelected"))
				{
					if (propertyName == "DisplayTitle" && fufuCloudUigfUidItem != null)
					{
						cloudSyncWindow_obj77_Bindings.Update_DisplayTitle(fufuCloudUigfUidItem.DisplayTitle, 1073741824);
					}
				}
				else if (fufuCloudUigfUidItem != null)
				{
					cloudSyncWindow_obj77_Bindings.Update_IsSelected(fufuCloudUigfUidItem.IsSelected, 1073741824);
				}
			}

			public void UpdateChildListeners_(FufuCloudUigfUidItem obj)
			{
				CloudSyncWindow_obj77_Bindings cloudSyncWindow_obj77_Bindings = TryGetBindingObject();
				if (cloudSyncWindow_obj77_Bindings != null)
				{
					if (cloudSyncWindow_obj77_Bindings.dataRoot != null)
					{
						((INotifyPropertyChanged)cloudSyncWindow_obj77_Bindings.dataRoot).PropertyChanged -= PropertyChanged_;
					}
					if (obj != null)
					{
						cloudSyncWindow_obj77_Bindings.dataRoot = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_;
					}
				}
			}

			public void RegisterTwoWayListener_78(CheckBox sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(ToggleButton.IsCheckedProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_78_IsChecked();
				});
			}
		}

		private FufuCloudUigfUidItem dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private bool removedDataContextHandler;

		private WeakReference obj77;

		private CheckBox obj78;

		private TextBlock obj79;

		private TextBlock obj80;

		private CloudSyncWindow_obj77_BindingsTracking bindingsTracking;

		public CloudSyncWindow_obj77_Bindings()
		{
			bindingsTracking = new CloudSyncWindow_obj77_BindingsTracking(this);
		}

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 77:
				obj77 = new WeakReference(target.As<Grid>());
				break;
			case 78:
				obj78 = target.As<CheckBox>();
				bindingsTracking.RegisterTwoWayListener_78(obj78);
				break;
			case 79:
				obj79 = target.As<TextBlock>();
				break;
			case 80:
				obj80 = target.As<TextBlock>();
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
					Grid grid = obj77.Target as Grid;
					if (grid != null)
					{
						grid.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<FufuCloudUigfUidItem>(), 1 << phase);
		}

		public void Recycle()
		{
			bindingsTracking.ReleaseAllListeners();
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
				dataRoot = newDataRoot.As<FufuCloudUigfUidItem>();
				return true;
			}
			return false;
		}

		private void Update_(FufuCloudUigfUidItem obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_(obj);
			if (obj != null)
			{
				if ((phase & -1073741823) != 0)
				{
					Update_IsSelected(obj.IsSelected, phase);
					Update_DisplayTitle(obj.DisplayTitle, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_DetailText(obj.DetailText, phase);
				}
			}
		}

		private void Update_IsSelected(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ToggleButton_IsChecked(obj78, obj, null);
			}
		}

		private void Update_DisplayTitle(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj79, obj, null);
			}
		}

		private void Update_DetailText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj80, obj, null);
			}
		}

		private void UpdateTwoWay_78_IsChecked()
		{
			if (initialized && dataRoot != null)
			{
				dataRoot.IsSelected = obj78.IsChecked.Value;
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(FufuLauncher_Views_GachaAnalysisWindow_GachaAnalysisWindow_obj30_BindingsWinRTTypeDetails))]
	private class CloudSyncWindow_obj92_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, ICloudSyncWindow_Bindings
	{
		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		private class CloudSyncWindow_obj92_BindingsTracking
		{
			private WeakReference<CloudSyncWindow_obj92_Bindings> weakRefToBindingObj;

			public CloudSyncWindow_obj92_BindingsTracking(CloudSyncWindow_obj92_Bindings obj)
			{
				weakRefToBindingObj = new WeakReference<CloudSyncWindow_obj92_Bindings>(obj);
			}

			public CloudSyncWindow_obj92_Bindings TryGetBindingObject()
			{
				CloudSyncWindow_obj92_Bindings target = null;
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
				CloudSyncWindow_obj92_Bindings cloudSyncWindow_obj92_Bindings = TryGetBindingObject();
				if (cloudSyncWindow_obj92_Bindings == null)
				{
					return;
				}
				string propertyName = e.PropertyName;
				HutaoGachaEntrySelectionItem hutaoGachaEntrySelectionItem = sender as HutaoGachaEntrySelectionItem;
				if (string.IsNullOrEmpty(propertyName))
				{
					if (hutaoGachaEntrySelectionItem != null)
					{
						cloudSyncWindow_obj92_Bindings.Update_IsSelected(hutaoGachaEntrySelectionItem.IsSelected, 1073741824);
						cloudSyncWindow_obj92_Bindings.Update_DisplayTitle(hutaoGachaEntrySelectionItem.DisplayTitle, 1073741824);
					}
				}
				else if (!(propertyName == "IsSelected"))
				{
					if (propertyName == "DisplayTitle" && hutaoGachaEntrySelectionItem != null)
					{
						cloudSyncWindow_obj92_Bindings.Update_DisplayTitle(hutaoGachaEntrySelectionItem.DisplayTitle, 1073741824);
					}
				}
				else if (hutaoGachaEntrySelectionItem != null)
				{
					cloudSyncWindow_obj92_Bindings.Update_IsSelected(hutaoGachaEntrySelectionItem.IsSelected, 1073741824);
				}
			}

			public void UpdateChildListeners_(HutaoGachaEntrySelectionItem obj)
			{
				CloudSyncWindow_obj92_Bindings cloudSyncWindow_obj92_Bindings = TryGetBindingObject();
				if (cloudSyncWindow_obj92_Bindings != null)
				{
					if (cloudSyncWindow_obj92_Bindings.dataRoot != null)
					{
						((INotifyPropertyChanged)cloudSyncWindow_obj92_Bindings.dataRoot).PropertyChanged -= PropertyChanged_;
					}
					if (obj != null)
					{
						cloudSyncWindow_obj92_Bindings.dataRoot = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_;
					}
				}
			}

			public void RegisterTwoWayListener_93(CheckBox sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(ToggleButton.IsCheckedProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_93_IsChecked();
				});
			}
		}

		private HutaoGachaEntrySelectionItem dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private bool removedDataContextHandler;

		private WeakReference obj92;

		private CheckBox obj93;

		private TextBlock obj94;

		private TextBlock obj95;

		private Button obj96;

		private CloudSyncWindow_obj92_BindingsTracking bindingsTracking;

		public CloudSyncWindow_obj92_Bindings()
		{
			bindingsTracking = new CloudSyncWindow_obj92_BindingsTracking(this);
		}

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 92:
				obj92 = new WeakReference(target.As<Grid>());
				break;
			case 93:
				obj93 = target.As<CheckBox>();
				bindingsTracking.RegisterTwoWayListener_93(obj93);
				break;
			case 94:
				obj94 = target.As<TextBlock>();
				break;
			case 95:
				obj95 = target.As<TextBlock>();
				break;
			case 96:
				obj96 = target.As<Button>();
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
					Grid grid = obj92.Target as Grid;
					if (grid != null)
					{
						grid.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<HutaoGachaEntrySelectionItem>(), 1 << phase);
		}

		public void Recycle()
		{
			bindingsTracking.ReleaseAllListeners();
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
				dataRoot = newDataRoot.As<HutaoGachaEntrySelectionItem>();
				return true;
			}
			return false;
		}

		private void Update_(HutaoGachaEntrySelectionItem obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_(obj);
			if (obj != null)
			{
				if ((phase & -1073741823) != 0)
				{
					Update_IsSelected(obj.IsSelected, phase);
					Update_DisplayTitle(obj.DisplayTitle, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_CountSummary(obj.CountSummary, phase);
					Update_Uid(obj.Uid, phase);
				}
			}
		}

		private void Update_IsSelected(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ToggleButton_IsChecked(obj93, obj, null);
			}
		}

		private void Update_DisplayTitle(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj94, obj, null);
			}
		}

		private void Update_CountSummary(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj95, obj, null);
			}
		}

		private void Update_Uid(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_FrameworkElement_Tag(obj96, obj, null);
			}
		}

		private void UpdateTwoWay_93_IsChecked()
		{
			if (initialized && dataRoot != null)
			{
				dataRoot.IsSelected = obj93.IsChecked.Value;
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(FufuLauncher_Views_GachaAnalysisWindow_GachaAnalysisWindow_obj30_BindingsWinRTTypeDetails))]
	private class CloudSyncWindow_obj112_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, ICloudSyncWindow_Bindings
	{
		private HutaoDeviceListItem dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private bool removedDataContextHandler;

		private WeakReference obj112;

		private Button obj113;

		private TextBlock obj114;

		private TextBlock obj115;

		private TextBlock obj116;

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 112:
				obj112 = new WeakReference(target.As<Grid>());
				break;
			case 113:
				obj113 = target.As<Button>();
				break;
			case 114:
				obj114 = target.As<TextBlock>();
				break;
			case 115:
				obj115 = target.As<TextBlock>();
				break;
			case 116:
				obj116 = target.As<TextBlock>();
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
					Grid grid = obj112.Target as Grid;
					if (grid != null)
					{
						grid.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<HutaoDeviceListItem>(), 1 << phase);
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
				dataRoot = newDataRoot.As<HutaoDeviceListItem>();
				return true;
			}
			return false;
		}

		private void Update_(HutaoDeviceListItem obj, int phase)
		{
			if (obj != null && (phase & -2147483647) != 0)
			{
				Update_DeviceId(obj.DeviceId, phase);
				Update_SubtitleText(obj.SubtitleText, phase);
				Update_TitleText(obj.TitleText, phase);
				Update_BadgeText(obj.BadgeText, phase);
			}
		}

		private void Update_DeviceId(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_FrameworkElement_Tag(obj113, obj, null);
			}
		}

		private void Update_SubtitleText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj114, obj, null);
			}
		}

		private void Update_TitleText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj115, obj, null);
			}
		}

		private void Update_BadgeText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj116, obj, null);
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(FufuLauncher_Views_GachaAnalysisWindow_GachaAnalysisWindow_obj30_BindingsWinRTTypeDetails))]
	private class CloudSyncWindow_obj120_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, ICloudSyncWindow_Bindings
	{
		private HutaoAccountExtraFieldItem dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private bool removedDataContextHandler;

		private WeakReference obj120;

		private TextBlock obj121;

		private TextBlock obj122;

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 120:
				obj120 = new WeakReference(target.As<Grid>());
				break;
			case 121:
				obj121 = target.As<TextBlock>();
				break;
			case 122:
				obj122 = target.As<TextBlock>();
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
					Grid grid = obj120.Target as Grid;
					if (grid != null)
					{
						grid.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<HutaoAccountExtraFieldItem>(), 1 << phase);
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
				dataRoot = newDataRoot.As<HutaoAccountExtraFieldItem>();
				return true;
			}
			return false;
		}

		private void Update_(HutaoAccountExtraFieldItem obj, int phase)
		{
			if (obj != null && (phase & -2147483647) != 0)
			{
				Update_Value(obj.Value, phase);
				Update_Label(obj.Label, phase);
			}
		}

		private void Update_Value(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj121, obj, null);
			}
		}

		private void Update_Label(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj122, obj, null);
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(FufuLauncher_Views_GachaAnalysisWindow_GachaAnalysisWindow_obj30_BindingsWinRTTypeDetails))]
	private class CloudSyncWindow_obj150_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, ICloudSyncWindow_Bindings
	{
		private CloudArchiveItem dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private bool removedDataContextHandler;

		private WeakReference obj150;

		private TextBlock obj151;

		private TextBlock obj152;

		private TextBlock obj153;

		private Button obj154;

		private Button obj155;

		private Button obj156;

		private Button obj157;

		private Button obj158;

		private TextBlock obj159;

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 150:
				obj150 = new WeakReference(target.As<Grid>());
				break;
			case 151:
				obj151 = target.As<TextBlock>();
				break;
			case 152:
				obj152 = target.As<TextBlock>();
				break;
			case 153:
				obj153 = target.As<TextBlock>();
				break;
			case 154:
				obj154 = target.As<Button>();
				break;
			case 155:
				obj155 = target.As<Button>();
				break;
			case 156:
				obj156 = target.As<Button>();
				break;
			case 157:
				obj157 = target.As<Button>();
				break;
			case 158:
				obj158 = target.As<Button>();
				break;
			case 159:
				obj159 = target.As<TextBlock>();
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
					Grid grid = obj150.Target as Grid;
					if (grid != null)
					{
						grid.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<CloudArchiveItem>(), 1 << phase);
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
				dataRoot = newDataRoot.As<CloudArchiveItem>();
				return true;
			}
			return false;
		}

		private void Update_(CloudArchiveItem obj, int phase)
		{
			if (obj != null && (phase & -2147483647) != 0)
			{
				Update_Slot(obj.Slot, phase);
				Update_SizeSummary(obj.SizeSummary, phase);
				Update_UpdatedAtLocalText(obj.UpdatedAtLocalText, phase);
				Update_MergeToLocalVisibility(obj.MergeToLocalVisibility, phase);
				Update_TypeBadge(obj.TypeBadge, phase);
			}
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_FrameworkElement_Tag(obj154, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_FrameworkElement_Tag(obj155, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_FrameworkElement_Tag(obj156, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_FrameworkElement_Tag(obj157, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_FrameworkElement_Tag(obj158, obj, null);
			}
		}

		private void Update_Slot(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj151, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToolTipService_ToolTip(obj151, obj, null);
			}
		}

		private void Update_SizeSummary(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj152, obj, null);
			}
		}

		private void Update_UpdatedAtLocalText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj153, obj, null);
			}
		}

		private void Update_MergeToLocalVisibility(Visibility obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj154, obj);
			}
		}

		private void Update_TypeBadge(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj159, obj, null);
			}
		}
	}

	private readonly ObservableCollection<HutaoGachaEntrySelectionItem> _hutaoGachaEntries = new ObservableCollection<HutaoGachaEntrySelectionItem>();

	private readonly ObservableCollection<FufuCloudUigfUidItem> _fufuUigfUids = new ObservableCollection<FufuCloudUigfUidItem>();

	private readonly ObservableCollection<FufuCloudChallengeItem> _fufuChallengeItems = new ObservableCollection<FufuCloudChallengeItem>();

	private readonly ObservableCollection<HutaoAccountExtraFieldItem> _hutaoExtraFields = new ObservableCollection<HutaoAccountExtraFieldItem>();

	private readonly ObservableCollection<HutaoDeviceListItem> _hutaoDevices = new ObservableCollection<HutaoDeviceListItem>();

	private readonly ObservableCollection<HutaoRankDisplayItem> _hutaoStatsRows = new ObservableCollection<HutaoRankDisplayItem>();

	private readonly ObservableCollection<HutaoUidRankDisplayItem> _hutaoUidRankRows = new ObservableCollection<HutaoUidRankDisplayItem>();

	private readonly List<HutaoGachaEntrySelectionItem> _allHutaoGachaEntries = new List<HutaoGachaEntrySelectionItem>();

	private readonly List<FufuCloudUigfUidItem> _allFufuUigfUids = new List<FufuCloudUigfUidItem>();

	private readonly List<FufuCloudChallengeItem> _allFufuChallengeItems = new List<FufuCloudChallengeItem>();

	private readonly List<AccountBoundRoleOption> _accountRoles = new List<AccountBoundRoleOption>();

	private readonly List<string> _fufuUigfSlots = new List<string>();

	private readonly List<string> _fufuChallengeSlots = new List<string>();

	private Microsoft.UI.Dispatching.DispatcherQueueTimer? _hutaoOtpTimer;

	private int _currentHutaoSubTabIndex;

	private bool _hutaoInitialized;

	private bool _suppressHutaoSlotComboSync;

	private bool _suppressHutaoRoleSync;

	private bool _suppressHutaoSaveModeSync;

	private bool _suppressHutaoStatsFilterSync;

	private string _currentHutaoSubTab = "HutaoAccount";

	private string _selectedRoleUid = string.Empty;

	private string? _hutaoDevicesLoadedForEmail;

	private string? _hutaoEntriesLoadedForEmail;

	private bool _hutaoDevicesLoading;

	private bool _hutaoEntriesLoading;

	private bool _hutaoStatsLoaded;

	private bool _hutaoStatsLoading;

	private string _hutaoStatsLoadedForRoleUid = string.Empty;

	private HutaoStatisticsBundle? _hutaoStatsBundle;

	private bool _hutaoStatsLastPeriod;

	private string _hutaoStatsCategory = "Util";

	private int _hutaoStatsFloor = 12;

	private string? _lastInspectedUigfSlot;

	private string? _lastInspectedChallengeSlot;

	private long _uigfInspectVersion;

	private long _challengeInspectVersion;

	private long _hutaoStatsRequestVersion;

	private static readonly TimeSpan DefaultAuthOtpCooldown = TimeSpan.FromSeconds(30.0);

	private static CloudSyncWindow? _current;

	private readonly ICloudSyncService _cloudSync;

	private readonly IHutaoCloudService _hutaoCloud;

	private readonly AccountManager? _accountManager;

	private readonly GameRoleService? _gameRoleService;

	private readonly ObservableCollection<CloudArchiveItem> _archives = new ObservableCollection<CloudArchiveItem>();

	private readonly Microsoft.UI.Dispatching.DispatcherQueueTimer _authOtpTimer;

	private readonly Dictionary<(int Mode, string Email), DateTimeOffset> _authOtpResendAt = new Dictionary<(int, string), DateTimeOffset>();

	private readonly Dictionary<SlideChannel, Storyboard> _slideStoryboards = new Dictionary<SlideChannel, Storyboard>();

	private int _currentMainTabIndex;

	private bool _isSendingAuthOtp;

	private bool _statusIsAuthOtpFeedback;

	private bool _closed;

	private bool _isWindowContentLoaded;

	private int _busyOperations;

	private long _archiveRequestVersion;

	private bool _archiveLoadPending;

	private string? _archiveAccountEmail;

	private string? _displayedArchiveFilter;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid RootGrid;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid AppTitleBar;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ScrollViewer ContentScrollViewer;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private InfoBar StatusInfoBar;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid ContentViewport;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid AccountTabPanel;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid QuotaTabPanel;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid ArchivesTabPanel;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid HutaoTabPanel;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private InfoBar HutaoFufuRequiredBanner;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid HutaoSubTabViewport;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private StackPanel HutaoSubAccountPanel;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid HutaoSubPullPanel;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid HutaoSubPushGachaPanel;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid HutaoSubChallengePanel;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private StackPanel HutaoSubStatsPanel;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private StackPanel HutaoSubSponsorPanel;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock HutaoSponsorSignInHintText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBox HutaoRedeemCodeBox;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button HutaoRedeemButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button HutaoSponsorActionBtn;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock HutaoSponsorAccountText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock HutaoSponsorGachaText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock HutaoSponsorCdnText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock HutaoStatsEmptyText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ItemsRepeater HutaoStatsRowsRepeater;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock HutaoStatsUidRankEmptyText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ItemsRepeater HutaoStatsUidRanksRepeater;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock HutaoStatsOverviewScheduleText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock HutaoStatsOverviewRecordsText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock HutaoStatsOverviewFullStarText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock HutaoStatsOverviewAvgText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock HutaoStatsOverviewTheaterText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock HutaoStatsOverviewUpdatedText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ComboBox HutaoStatsPeriodCombo;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ComboBox HutaoStatsCategoryCombo;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ComboBox HutaoStatsFloorCombo;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ComboBox HutaoStatsRoleFilterCombo;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button HutaoStatsRefreshButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button HutaoChallengeActionButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock FufuChallengeItemsEmptyText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ItemsRepeater FufuChallengeItemsRepeater;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ComboBox FufuChallengeArchiveComboBox;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ComboBox HutaoChallengeRoleFilterCombo;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button HutaoPushGachaActionButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock FufuUigfUidsEmptyText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ItemsRepeater FufuUigfUidsRepeater;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ComboBox FufuUigfArchiveComboBox;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ComboBox HutaoPushRoleFilterCombo;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button HutaoPullActionButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private CheckBox HutaoMergeExistingCheckBox;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock HutaoPullNoExistingHintText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock HutaoGachaEntriesEmptyText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ItemsRepeater HutaoGachaEntriesRepeater;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ComboBox HutaoPullSaveModeCombo;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private StackPanel HutaoPullNewSlotPanel;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private StackPanel HutaoPullExistingSlotPanel;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ComboBox HutaoPullExistingSlotCombo;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBox HutaoPullTargetSlotBox;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ComboBox HutaoPullRoleFilterCombo;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private StackPanel HutaoUnauthPanel;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private StackPanel HutaoLoggedInPanel;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ItemsRepeater HutaoExtraFieldsRepeater;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock HutaoDevicesEmptyText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ItemsRepeater HutaoDevicesRepeater;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock HutaoCurrentEmailText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock HutaoNormalizedNameText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock HutaoAccountRoleText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock HutaoPlanStatusText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock HutaoCdnStatusText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock HutaoCurrentDeviceIdText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private RadioButtons HutaoAuthModeSelector;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBox HutaoEmailTextBox;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private CloudPasswordInput HutaoPasswordInput;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private CloudPasswordInput HutaoConfirmPasswordInput;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid HutaoOtpRow;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button HutaoAuthSubmitButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBox HutaoOtpTextBox;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button HutaoSendOtpButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private SelectorBar HutaoSubTabSelector;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private SelectorBarItem HutaoSubAccountTab;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private SelectorBarItem HutaoSubPullTab;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private SelectorBarItem HutaoSubPushGachaTab;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private SelectorBarItem HutaoSubChallengeTab;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private SelectorBarItem HutaoSubStatsTab;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private SelectorBarItem HutaoSubSponsorTab;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock ArchivesEmptyText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ItemsRepeater ArchivesRepeater;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ComboBox ArchiveFilterComboBox;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock ArchivesSummaryText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock QuotaNotReadyHintText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid QuotaDetailsPanel;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBox ActivationCodeTextBox;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock UpgradeStatusText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ProgressBar QuotaDeletesBar;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock QuotaDeletesValueText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ProgressBar QuotaUploadsBar;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock QuotaUploadsValueText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ProgressBar QuotaOpsBar;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock QuotaOpsValueText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ProgressBar QuotaFilesBar;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock QuotaFilesValueText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ProgressBar QuotaStorageBar;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock QuotaStorageValueText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock QuotaResetInfoText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid UnauthPanel;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid LoggedInAccountPanel;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button AccountHutaoActionButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock AccountHutaoStatusText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button DeleteAccountButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button LockAccountButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button UnlockAccountButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock AccountLockActionTitleText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock AccountLockActionDescText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock AccountLockedAtText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Ellipse AccountStatusIndicator;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock AccountLockStatusText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock AccountEmailValueText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private RadioButtons AuthModeSelector;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBox EmailTextBox;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private CloudPasswordInput PasswordInput;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private CloudPasswordInput ConfirmPasswordInput;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid OtpInputRow;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button AuthSubmitButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBox OtpTextBox;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button SendAuthOtpButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private NavigationView MainNavView;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ProgressBar GlobalProgressBar;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private bool _contentLoaded;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ICloudSyncWindow_Bindings Bindings;

	private bool IsBusy
	{
		get
		{
			if (!_isSendingAuthOtp && _busyOperations <= 0)
			{
				return _archiveLoadPending;
			}
			return true;
		}
	}

	private void RefreshAccountUiState()
	{
		if (_closed)
		{
			return;
		}
		bool isLoggedIn = _cloudSync.IsLoggedIn;
		if (isLoggedIn)
		{
			MaskAuthPasswords();
			DismissAuthOtpFeedback();
		}
		UIElement[] array = new UIElement[2] { UnauthPanel, LoggedInAccountPanel };
		int num = (isLoggedIn ? 1 : 0);
		UIElement uIElement = array[num];
		int direction = (isLoggedIn ? 1 : (-1));
		int num2;
		if (_isWindowContentLoaded)
		{
			Grid accountTabPanel = AccountTabPanel;
			if ((object)accountTabPanel != null && accountTabPanel.Visibility == Visibility.Visible)
			{
				num2 = ((uIElement.Visibility != Visibility.Visible) ? 1 : 0);
				goto IL_007a;
			}
		}
		num2 = 0;
		goto IL_007a;
		IL_007a:
		bool animate = (byte)num2 != 0;
		SwitchSlidePanel(SlideChannel.AccountAuth, array, num, direction, ContentViewport, animate);
		UpdateAuthOtpButton();
		if (!isLoggedIn)
		{
			QuotaResetInfoText.Text = "CloudSync_QuotaDefaultSubtitle".GetLocalized();
			QuotaDetailsPanel.Visibility = Visibility.Collapsed;
			QuotaNotReadyHintText.Text = "CloudSync_QuotaNotReadySignIn".GetLocalized();
			QuotaNotReadyHintText.Visibility = Visibility.Visible;
			ResetArchiveList();
			ArchivesSummaryText.Text = "CloudSync_ArchivesDefaultSubtitle".GetLocalized();
			ArchivesEmptyText.Text = "CloudSync_ArchivesSignInEmpty".GetLocalized();
			ArchivesEmptyText.Visibility = Visibility.Visible;
			RefreshHutaoUiState();
			return;
		}
		if (string.IsNullOrWhiteSpace(EmailTextBox.Text) && !string.IsNullOrWhiteSpace(_cloudSync.CurrentEmail))
		{
			EmailTextBox.Text = _cloudSync.CurrentEmail;
		}
		bool isLocked = _cloudSync.IsLocked;
		Brush brush = (isLocked ? ((Brush)Application.Current.Resources["SystemFillColorCriticalBrush"]) : ((Brush)Application.Current.Resources["SystemFillColorSuccessBrush"]));
		AccountEmailValueText.Text = (string.IsNullOrWhiteSpace(_cloudSync.CurrentEmail) ? "-" : _cloudSync.CurrentEmail);
		AccountStatusIndicator.Fill = brush;
		AccountLockStatusText.Text = (isLocked ? "CloudSync_StatusLocked" : "CloudSync_StatusNormal").GetLocalized();
		AccountLockStatusText.Foreground = brush;
		AccountLockedAtText.Text = (isLocked ? CloudArchiveItem.FormatIsoTimestamp(_cloudSync.LockedAt) : "CloudSync_NotLockedText".GetLocalized());
		AccountLockActionTitleText.Text = (isLocked ? "CloudSync_UnlockTitle" : "CloudSync_LockTitle").GetLocalized();
		AccountLockActionDescText.Text = (isLocked ? "CloudSync_UnlockDesc" : "CloudSync_LockDesc").GetLocalized();
		LockAccountButton.Visibility = (isLocked ? Visibility.Collapsed : Visibility.Visible);
		UnlockAccountButton.Visibility = ((!isLocked) ? Visibility.Collapsed : Visibility.Visible);
		DeleteAccountButton.IsEnabled = !isLocked;
		if (isLocked)
		{
			QuotaResetInfoText.Text = "CloudSync_QuotaDefaultSubtitle".GetLocalized();
			QuotaDetailsPanel.Visibility = Visibility.Collapsed;
			QuotaNotReadyHintText.Text = "CloudSync_QuotaNotReadyLocked".GetLocalized();
			QuotaNotReadyHintText.Visibility = Visibility.Visible;
			ResetArchiveList();
			ArchivesSummaryText.Text = "CloudSync_ArchivesLockedHint".GetLocalized();
			ArchivesEmptyText.Text = "CloudSync_ArchivesLockedEmpty".GetLocalized();
			ArchivesEmptyText.Visibility = Visibility.Visible;
		}
		else
		{
			if (_archiveAccountEmail != null && _archiveAccountEmail != _cloudSync.CurrentEmail)
			{
				ResetArchiveList();
			}
			QuotaNotReadyHintText.Visibility = Visibility.Collapsed;
			QuotaDetailsPanel.Visibility = Visibility.Visible;
		}
		RefreshHutaoUiState();
	}

	private void OnAuthModeChanged(object sender, SelectionChangedEventArgs e)
	{
		if (!(AuthModeSelector == null) && !(PasswordInput == null) && !(ConfirmPasswordInput == null) && !(OtpInputRow == null) && !(AuthSubmitButton == null) && !(_authOtpTimer == null))
		{
			int selectedIndex = AuthModeSelector.SelectedIndex;
			MaskAuthPasswords();
			ResetAuthOtpFeedback();
			switch (selectedIndex)
			{
			case 0:
				PasswordInput.Label = "CloudSync_PasswordHeader".GetLocalized();
				ConfirmPasswordInput.Visibility = Visibility.Collapsed;
				OtpInputRow.Visibility = Visibility.Collapsed;
				AuthSubmitButton.Content = "CloudSync_SubmitLogin".GetLocalized();
				break;
			case 1:
				PasswordInput.Label = "CloudSync_PasswordSetHeader".GetLocalized();
				ConfirmPasswordInput.Label = "CloudSync_ConfirmPasswordHeader".GetLocalized();
				ConfirmPasswordInput.Visibility = Visibility.Visible;
				OtpInputRow.Visibility = Visibility.Visible;
				AuthSubmitButton.Content = "CloudSync_SubmitRegister".GetLocalized();
				break;
			default:
				PasswordInput.Label = "CloudSync_PasswordNewHeader".GetLocalized();
				ConfirmPasswordInput.Label = "CloudSync_ConfirmNewPasswordHeader".GetLocalized();
				ConfirmPasswordInput.Visibility = Visibility.Visible;
				OtpInputRow.Visibility = Visibility.Visible;
				AuthSubmitButton.Content = "CloudSync_SubmitReset".GetLocalized();
				break;
			}
		}
	}

	private void MaskAuthPasswords()
	{
		PasswordInput?.MaskPassword();
		ConfirmPasswordInput?.MaskPassword();
	}

	private async void OnSendAuthOtpClick(object sender, RoutedEventArgs e)
	{
		if (IsBusy || _closed || _cloudSync.IsLoggedIn)
		{
			return;
		}
		(int Mode, string Email) context = GetAuthOtpContext();
		int item = context.Mode;
		bool flag = (uint)(item - 1) <= 1u;
		if (!flag || GetAuthOtpSecondsRemaining(context) > 0.0)
		{
			return;
		}
		string email = EmailTextBox.Text.Trim();
		if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
		{
			ShowMessage(InfoBarSeverity.Warning, "CloudSync_HintTitle".GetLocalized(), "CloudSync_ErrInvalidEmail".GetLocalized(), isAuthOtpFeedback: true);
			EmailTextBox.Focus(FocusState.Programmatic);
			return;
		}
		_isSendingAuthOtp = true;
		DismissAuthOtpFeedback();
		EmailTextBox.IsReadOnly = true;
		AuthModeSelector.IsEnabled = false;
		AuthSubmitButton.IsEnabled = false;
		UpdateAuthOtpButton();
		try
		{
			CloudApiResult<CloudChallengeInfo> cloudApiResult = ((context.Mode != 1) ? (await _cloudSync.StartResetPasswordSendCodeAsync(email)) : (await _cloudSync.StartRegisterSendCodeAsync(email)));
			CloudApiResult<CloudChallengeInfo> cloudApiResult2 = cloudApiResult;
			if (_closed || _cloudSync.IsLoggedIn)
			{
				return;
			}
			if (cloudApiResult2.RequiresCaptcha)
			{
				CloudChallengeInfo challenge = cloudApiResult2.Challenge;
				if (challenge != null)
				{
					CloudApiResult<CloudOtpSentData> cloudApiResult3 = await CloudCaptchaWindow.ShowChallengeAsync<CloudOtpSentData>(_cloudSync, challenge);
					if (_closed || _cloudSync.IsLoggedIn)
					{
						return;
					}
					if (cloudApiResult3 == null)
					{
						(int, string) tuple = context;
						(int, string) authOtpContext = GetAuthOtpContext();
						if (tuple.Item1 == authOtpContext.Item1 && tuple.Item2 == authOtpContext.Item2)
						{
							ShowMessage(InfoBarSeverity.Informational, "CloudSync_MsgCancelled".GetLocalized(), "CloudSync_MsgCaptchaCancelled".GetLocalized(), isAuthOtpFeedback: true);
						}
					}
					else
					{
						ApplyAuthOtpResult(cloudApiResult3, context, email);
					}
					return;
				}
			}
			ApplyAuthOtpResult(cloudApiResult2, context, email);
		}
		catch (Exception)
		{
			if (!_closed && !_cloudSync.IsLoggedIn)
			{
				(int, string) authOtpContext = context;
				(int, string) tuple = GetAuthOtpContext();
				if (authOtpContext.Item1 == tuple.Item1 && authOtpContext.Item2 == tuple.Item2)
				{
					ShowMessage(InfoBarSeverity.Error, "CloudSync_SendFailedTitle".GetLocalized(), "CloudSync_ErrGeneric".GetLocalized(), isAuthOtpFeedback: true);
				}
			}
		}
		finally
		{
			_isSendingAuthOtp = false;
			if (!_closed)
			{
				EmailTextBox.IsReadOnly = false;
				AuthModeSelector.IsEnabled = true;
				AuthSubmitButton.IsEnabled = true;
				UpdateAuthOtpButton();
			}
		}
	}

	private (int Mode, string Email) GetAuthOtpContext()
	{
		return (Mode: AuthModeSelector.SelectedIndex, Email: EmailTextBox.Text.Trim().ToLowerInvariant());
	}

	private void ApplyAuthOtpResult<T>(CloudApiResult<T> result, (int Mode, string Email) context, string email)
	{
		string text = ((result.Code == "CAPTCHA_REQUIRED") ? "CHALLENGE_INVALID" : result.Code);
		bool flag = result.Ok && text != "CHALLENGE_INVALID";
		TimeSpan timeSpan = result.RetryAfter ?? ((flag || text == "OTP_COOLDOWN") ? DefaultAuthOtpCooldown : TimeSpan.Zero);
		if (timeSpan > TimeSpan.Zero)
		{
			DateTimeOffset now = DateTimeOffset.UtcNow;
			KeyValuePair<(int, string), DateTimeOffset>[] array = _authOtpResendAt.Where<KeyValuePair<(int, string), DateTimeOffset>>((KeyValuePair<(int Mode, string Email), DateTimeOffset> entry) => entry.Value <= now).ToArray();
			foreach (KeyValuePair<(int, string), DateTimeOffset> keyValuePair in array)
			{
				_authOtpResendAt.Remove(keyValuePair.Key);
			}
			_authOtpResendAt[context] = now + timeSpan;
		}
		(int, string) tuple = context;
		(int, string) authOtpContext = GetAuthOtpContext();
		if (tuple.Item1 != authOtpContext.Item1 || tuple.Item2 != authOtpContext.Item2)
		{
			return;
		}
		if (flag)
		{
			ShowMessage(InfoBarSeverity.Success, "CloudSync_OtpSentTitle".GetLocalized(), string.Format("CloudSync_EmailOtpSentDetail".GetLocalized(), email), isAuthOtpFeedback: true);
			if (AccountTabPanel.Visibility == Visibility.Visible)
			{
				OtpTextBox.Focus(FocusState.Programmatic);
			}
		}
		else
		{
			ShowMessage(InfoBarSeverity.Error, "CloudSync_SendFailedTitle".GetLocalized(), _cloudSync.FormatFriendlyError(text, result.Message, result.HttpStatusCode), isAuthOtpFeedback: true);
		}
	}

	private void DismissAuthOtpFeedback()
	{
		if (_statusIsAuthOtpFeedback)
		{
			_statusIsAuthOtpFeedback = false;
			StatusInfoBar.IsOpen = false;
		}
	}

	private void ResetAuthOtpFeedback()
	{
		DismissAuthOtpFeedback();
		UpdateAuthOtpButton();
	}

	private double GetAuthOtpSecondsRemaining((int Mode, string Email) context)
	{
		if (!_authOtpResendAt.TryGetValue(context, out var value))
		{
			return 0.0;
		}
		return Math.Max(0.0, Math.Ceiling((value - DateTimeOffset.UtcNow).TotalSeconds));
	}

	private void UpdateAuthOtpButton()
	{
		if (_closed)
		{
			return;
		}
		(int, string) authOtpContext = GetAuthOtpContext();
		int item = authOtpContext.Item1;
		bool flag = (uint)(item - 1) <= 1u;
		double num = ((flag && !_cloudSync.IsLoggedIn) ? GetAuthOtpSecondsRemaining(authOtpContext) : 0.0);
		if (num > 0.0)
		{
			if (!_authOtpTimer.IsRunning)
			{
				_authOtpTimer.Start();
			}
		}
		else if (_authOtpTimer.IsRunning)
		{
			_authOtpTimer.Stop();
		}
		SendAuthOtpButton.IsEnabled = !IsBusy && !_cloudSync.IsLoggedIn && num == 0.0;
		SendAuthOtpButton.Content = (_isSendingAuthOtp ? "CloudSync_OtpSendingBtn".GetLocalized() : ((num > 0.0) ? string.Format("CloudSync_OtpResendIn".GetLocalized(), num) : "CloudSync_SendOtpBtn".GetLocalized()));
	}

	private async void OnAuthSubmitClick(object sender, RoutedEventArgs e)
	{
		if (IsBusy)
		{
			return;
		}
		string email = EmailTextBox.Text.Trim();
		string password = PasswordInput.Password;
		int selectedIndex = AuthModeSelector.SelectedIndex;
		if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
		{
			ShowMessage(InfoBarSeverity.Warning, "CloudSync_HintTitle".GetLocalized(), "CloudSync_ErrInvalidEmail".GetLocalized());
			EmailTextBox.Focus(FocusState.Programmatic);
			return;
		}
		if (string.IsNullOrEmpty(password) || password.Length < 8)
		{
			ShowMessage(InfoBarSeverity.Warning, "CloudSync_HintTitle".GetLocalized(), "CloudSync_ErrPasswordLength".GetLocalized());
			PasswordInput.FocusInput();
			return;
		}
		string text = OtpTextBox.Text.Trim();
		if (selectedIndex != 0)
		{
			if (password != ConfirmPasswordInput.Password)
			{
				ShowMessage(InfoBarSeverity.Warning, "CloudSync_HintTitle".GetLocalized(), "CloudSync_ErrPasswordMismatch".GetLocalized());
				ConfirmPasswordInput.FocusInput();
				return;
			}
			if (string.IsNullOrWhiteSpace(text))
			{
				ShowMessage(InfoBarSeverity.Warning, "CloudSync_HintTitle".GetLocalized(), "CloudSync_ErrEnterCodeFirst".GetLocalized());
				OtpTextBox.Focus(FocusState.Programmatic);
				return;
			}
		}
		MaskAuthPasswords();
		SetBusy(busy: true);
		try
		{
			switch (selectedIndex)
			{
			case 0:
			{
				CloudApiResult<CloudChallengeInfo> cloudApiResult3 = await _cloudSync.StartLoginAsync(email, password);
				if (!cloudApiResult3.RequiresCaptcha || cloudApiResult3.Challenge == null)
				{
					ShowMessage(InfoBarSeverity.Error, "CloudSync_LoginFailedTitle".GetLocalized(), _cloudSync.FormatFriendlyError(cloudApiResult3.Code, cloudApiResult3.Message, cloudApiResult3.HttpStatusCode));
					break;
				}
				CloudApiResult<CloudLoginSessionData> cloudApiResult4 = await CloudCaptchaWindow.ShowChallengeAsync<CloudLoginSessionData>(_cloudSync, cloudApiResult3.Challenge);
				if (cloudApiResult4 == null)
				{
					ShowMessage(InfoBarSeverity.Informational, "CloudSync_MsgCancelled".GetLocalized(), "CloudSync_MsgCaptchaCancelled".GetLocalized());
				}
				else if (cloudApiResult4.Ok && cloudApiResult4.Data != null)
				{
					_cloudSync.ApplyLoginSession(email, cloudApiResult4.Data);
					PasswordInput.Password = string.Empty;
					ShowMessage((!cloudApiResult4.Data.Locked) ? InfoBarSeverity.Success : InfoBarSeverity.Warning, (cloudApiResult4.Data.Locked ? "CloudSync_MsgLoginLockedTitle" : "CloudSync_MsgLoginSuccess").GetLocalized(), (cloudApiResult4.Data.Locked ? "CloudSync_MsgLoginLockedDetail" : "CloudSync_MsgLoginSuccessDetail").GetLocalized());
					RefreshAccountUiState();
				}
				else
				{
					ShowMessage(InfoBarSeverity.Error, "CloudSync_LoginFailedTitle".GetLocalized(), _cloudSync.FormatFriendlyError(cloudApiResult4.Code, cloudApiResult4.Message, cloudApiResult4.HttpStatusCode));
				}
				break;
			}
			case 1:
			{
				CloudApiResult<CloudLoginSessionData> cloudApiResult2 = await _cloudSync.ConfirmRegisterAsync(email, password, text);
				if (cloudApiResult2.Ok)
				{
					PasswordInput.Password = string.Empty;
					ConfirmPasswordInput.Password = string.Empty;
					OtpTextBox.Text = string.Empty;
					ShowMessage(InfoBarSeverity.Success, "CloudSync_MsgRegisterSuccess".GetLocalized(), "CloudSync_MsgRegisterSuccessDetail".GetLocalized());
					RefreshAccountUiState();
				}
				else
				{
					ShowMessage(InfoBarSeverity.Error, "CloudSync_RegisterFailedTitle".GetLocalized(), _cloudSync.FormatFriendlyError(cloudApiResult2.Code, cloudApiResult2.Message, cloudApiResult2.HttpStatusCode));
				}
				break;
			}
			default:
			{
				CloudApiResult<object> cloudApiResult = await _cloudSync.ConfirmResetPasswordAsync(email, text, password);
				if (cloudApiResult.Ok)
				{
					PasswordInput.Password = string.Empty;
					ConfirmPasswordInput.Password = string.Empty;
					OtpTextBox.Text = string.Empty;
					AuthModeSelector.SelectedIndex = 0;
					ShowMessage(InfoBarSeverity.Success, "CloudSync_MsgResetSuccess".GetLocalized(), "CloudSync_MsgResetSuccessDetail".GetLocalized());
				}
				else
				{
					ShowMessage(InfoBarSeverity.Error, "CloudSync_ResetFailedTitle".GetLocalized(), _cloudSync.FormatFriendlyError(cloudApiResult.Code, cloudApiResult.Message, cloudApiResult.HttpStatusCode));
				}
				break;
			}
			}
		}
		finally
		{
			SetBusy(busy: false);
		}
	}

	private async void OnRefreshAccountStatusClick(object sender, RoutedEventArgs e)
	{
		if (IsBusy)
		{
			return;
		}
		SetBusy(busy: true);
		try
		{
			CloudApiResult<CloudAccountStatusData> cloudApiResult = await _cloudSync.GetAccountStatusAsync();
			if (cloudApiResult.Ok)
			{
				string localized = (_cloudSync.IsLocked ? "CloudSync_StatusLocked" : "CloudSync_StatusNormal").GetLocalized();
				ShowMessage(InfoBarSeverity.Success, "CloudSync_RefreshDoneTitle".GetLocalized(), string.Format("CloudSync_RefreshStatusResultFormat".GetLocalized(), localized));
			}
			else
			{
				ShowMessage(InfoBarSeverity.Error, "CloudSync_RefreshFailedTitle".GetLocalized(), _cloudSync.FormatFriendlyError(cloudApiResult.Code, cloudApiResult.Message, cloudApiResult.HttpStatusCode));
			}
		}
		finally
		{
			SetBusy(busy: false);
			RefreshAccountUiState();
		}
	}

	private async void OnLockAccountClick(object sender, RoutedEventArgs e)
	{
		await ShowLockOrUnlockDialogAsync(lockAccount: true);
	}

	private async void OnUnlockAccountClick(object sender, RoutedEventArgs e)
	{
		await ShowLockOrUnlockDialogAsync(lockAccount: false);
	}

	private async Task ShowLockOrUnlockDialogAsync(bool lockAccount)
	{
		string actionName = (lockAccount ? "CloudSync_LockTitle" : "CloudSync_UnlockTitle").GetLocalized();
		string localized = (lockAccount ? "CloudSync_LockDesc" : "CloudSync_UnlockDesc").GetLocalized();
		Button sendBtn = new Button
		{
			Content = "CloudSync_SendOtpBtn".GetLocalized()
		};
		TextBox codeBox = new TextBox
		{
			Header = "CloudSync_OtpHeader".GetLocalized(),
			PlaceholderText = "CloudSync_OtpPlaceholder".GetLocalized(),
			MaxLength = 16
		};
		TextBlock feedbackText = new TextBlock
		{
			FontSize = 12.0,
			TextWrapping = TextWrapping.Wrap,
			Foreground = (Brush)Application.Current.Resources["TextFillColorSecondaryBrush"]
		};
		StackPanel stackPanel = new StackPanel
		{
			Spacing = 10.0,
			MinWidth = 360.0
		};
		stackPanel.Children.Add(new TextBlock
		{
			Text = localized,
			TextWrapping = TextWrapping.Wrap,
			FontSize = 13.0
		});
		stackPanel.Children.Add(sendBtn);
		stackPanel.Children.Add(codeBox);
		stackPanel.Children.Add(feedbackText);
		bool dialogClosed = false;
		ContentDialog dialog = new ContentDialog
		{
			Title = actionName,
			Content = stackPanel,
			PrimaryButtonText = (lockAccount ? "CloudSync_ConfirmLockBtn" : "CloudSync_ConfirmUnlockBtn").GetLocalized(),
			CloseButtonText = "CloudSync_CancelBtn".GetLocalized(),
			DefaultButton = ContentDialogButton.Primary,
			XamlRoot = RootGrid.XamlRoot
		};
		dialog.Closed += delegate
		{
			dialogClosed = true;
		};
		sendBtn.Click += async delegate
		{
			sendBtn.IsEnabled = false;
			dialog.IsPrimaryButtonEnabled = false;
			try
			{
				feedbackText.Foreground = (Brush)Application.Current.Resources["TextFillColorSecondaryBrush"];
				feedbackText.Text = "CloudSync_SendingEmail".GetLocalized();
				CloudApiResult<CloudOtpSentData> cloudApiResult = ((!lockAccount) ? (await _cloudSync.SendUnlockCodeAsync()) : (await _cloudSync.SendLockCodeAsync()));
				CloudApiResult<CloudOtpSentData> cloudApiResult2 = cloudApiResult;
				if (!dialogClosed)
				{
					if (cloudApiResult2.RequiresCaptcha && cloudApiResult2.Challenge != null)
					{
						CloudApiResult<CloudOtpSentData> cloudApiResult3 = await CloudCaptchaWindow.ShowChallengeAsync<CloudOtpSentData>(_cloudSync, cloudApiResult2.Challenge);
						if (dialogClosed)
						{
							return;
						}
						if (cloudApiResult3 == null)
						{
							feedbackText.Foreground = (Brush)Application.Current.Resources["TextFillColorSecondaryBrush"];
							feedbackText.Text = "CloudSync_MsgCaptchaCancelled".GetLocalized();
							return;
						}
						cloudApiResult2 = cloudApiResult3;
					}
					else if (!cloudApiResult2.Ok || string.Equals(cloudApiResult2.Code, "CAPTCHA_REQUIRED", StringComparison.Ordinal))
					{
						feedbackText.Foreground = (Brush)Application.Current.Resources["SystemFillColorCriticalBrush"];
						feedbackText.Text = (string.Equals(cloudApiResult2.Code, "CAPTCHA_REQUIRED", StringComparison.Ordinal) ? _cloudSync.FormatFriendlyError("CHALLENGE_INVALID", cloudApiResult2.Message, cloudApiResult2.HttpStatusCode) : _cloudSync.FormatFriendlyError(cloudApiResult2.Code, cloudApiResult2.Message, cloudApiResult2.HttpStatusCode));
						return;
					}
					if (!dialogClosed)
					{
						if (cloudApiResult2.Ok)
						{
							feedbackText.Foreground = (Brush)Application.Current.Resources["SystemFillColorSuccessBrush"];
							feedbackText.Text = string.Format("CloudSync_EmailOtpSentDetail".GetLocalized(), _cloudSync.CurrentEmail);
							codeBox.Focus(FocusState.Programmatic);
						}
						else
						{
							feedbackText.Foreground = (Brush)Application.Current.Resources["SystemFillColorCriticalBrush"];
							feedbackText.Text = _cloudSync.FormatFriendlyError(cloudApiResult2.Code, cloudApiResult2.Message, cloudApiResult2.HttpStatusCode);
						}
					}
				}
			}
			finally
			{
				if (!dialogClosed)
				{
					sendBtn.IsEnabled = true;
					dialog.IsPrimaryButtonEnabled = true;
				}
			}
		};
		dialog.PrimaryButtonClick += async delegate(ContentDialog _, ContentDialogButtonClickEventArgs args)
		{
			string text = codeBox.Text.Trim();
			if (string.IsNullOrWhiteSpace(text))
			{
				args.Cancel = true;
				feedbackText.Foreground = (Brush)Application.Current.Resources["SystemFillColorCriticalBrush"];
				feedbackText.Text = "CloudSync_InputOtpRequired".GetLocalized();
				return;
			}
			ContentDialogButtonClickDeferral deferral = args.GetDeferral();
			try
			{
				CloudApiResult<CloudAccountStatusData> cloudApiResult = ((!lockAccount) ? (await _cloudSync.ConfirmUnlockAsync(text)) : (await _cloudSync.ConfirmLockAsync(text)));
				CloudApiResult<CloudAccountStatusData> cloudApiResult2 = cloudApiResult;
				if (!cloudApiResult2.Ok)
				{
					args.Cancel = true;
					feedbackText.Foreground = (Brush)Application.Current.Resources["SystemFillColorCriticalBrush"];
					feedbackText.Text = _cloudSync.FormatFriendlyError(cloudApiResult2.Code, cloudApiResult2.Message, cloudApiResult2.HttpStatusCode);
				}
				else
				{
					ShowMessage((!lockAccount) ? InfoBarSeverity.Success : InfoBarSeverity.Warning, string.Format("CloudSync_ActionSuccessTitleFormat".GetLocalized(), actionName), (lockAccount ? "CloudSync_MsgLockedSuccess" : "CloudSync_MsgUnlockedSuccess").GetLocalized());
				}
			}
			finally
			{
				deferral.Complete();
			}
		};
		await dialog.ShowAsync();
		RefreshAccountUiState();
	}

	private async void OnLogoutClick(object sender, RoutedEventArgs e)
	{
		CheckBox revokeCheck = new CheckBox
		{
			Content = "CloudSync_LogoutRevokeAllCheck".GetLocalized(),
			IsChecked = true
		};
		StackPanel stackPanel = new StackPanel
		{
			Spacing = 8.0
		};
		stackPanel.Children.Add(new TextBlock
		{
			Text = "CloudSync_LogoutConfirmText".GetLocalized(),
			TextWrapping = TextWrapping.Wrap
		});
		stackPanel.Children.Add(revokeCheck);
		if (await new ContentDialog
		{
			Title = "CloudSync_LogoutBtn".GetLocalized(),
			Content = stackPanel,
			PrimaryButtonText = "CloudSync_LogoutBtn".GetLocalized(),
			CloseButtonText = "CloudSync_CancelBtn".GetLocalized(),
			DefaultButton = ContentDialogButton.Close,
			XamlRoot = RootGrid.XamlRoot
		}.ShowAsync() != ContentDialogResult.Primary)
		{
			return;
		}
		SetBusy(busy: true);
		try
		{
			await _cloudSync.LogoutAsync(revokeCheck.IsChecked == true);
			ShowMessage(InfoBarSeverity.Informational, "CloudSync_LogoutSuccessTitle".GetLocalized(), "CloudSync_LogoutSuccessDetail".GetLocalized());
			RefreshAccountUiState();
		}
		finally
		{
			SetBusy(busy: false);
		}
	}

	private async void OnDeleteAccountClick(object sender, RoutedEventArgs e)
	{
		if (_cloudSync.IsLocked)
		{
			ShowMessage(InfoBarSeverity.Warning, "CloudSync_CannotOperateTitle".GetLocalized(), "CloudSync_LockBlockedDelete".GetLocalized());
			return;
		}
		CloudPasswordInput passwordInput = new CloudPasswordInput
		{
			Label = "CloudSync_PasswordHeader".GetLocalized(),
			PlaceholderText = "CloudSync_InputCurrentPwd".GetLocalized()
		};
		TextBlock errText = new TextBlock
		{
			FontSize = 12.0,
			TextWrapping = TextWrapping.Wrap,
			Foreground = (Brush)Application.Current.Resources["SystemFillColorCriticalBrush"]
		};
		StackPanel stackPanel = new StackPanel
		{
			Spacing = 10.0,
			MinWidth = 360.0
		};
		stackPanel.Children.Add(new TextBlock
		{
			Text = "CloudSync_DeleteAccountWarning".GetLocalized(),
			TextWrapping = TextWrapping.Wrap,
			Foreground = (Brush)Application.Current.Resources["SystemFillColorCriticalBrush"]
		});
		stackPanel.Children.Add(passwordInput);
		stackPanel.Children.Add(errText);
		ContentDialog contentDialog = new ContentDialog
		{
			Title = "CloudSync_DeleteAccountTitle".GetLocalized(),
			Content = stackPanel,
			PrimaryButtonText = "CloudSync_ConfirmBtn".GetLocalized(),
			CloseButtonText = "CloudSync_CancelBtn".GetLocalized(),
			DefaultButton = ContentDialogButton.Close,
			XamlRoot = RootGrid.XamlRoot
		};
		contentDialog.PrimaryButtonClick += async delegate(ContentDialog _, ContentDialogButtonClickEventArgs args)
		{
			string password = passwordInput.Password;
			if (string.IsNullOrEmpty(password))
			{
				args.Cancel = true;
				errText.Text = "CloudSync_PasswordRequired".GetLocalized();
				passwordInput.FocusInput();
				return;
			}
			passwordInput.MaskPassword();
			ContentDialogButtonClickDeferral deferral = args.GetDeferral();
			try
			{
				CloudApiResult<object> cloudApiResult = await _cloudSync.DeleteAccountAsync(password);
				if (!cloudApiResult.Ok)
				{
					args.Cancel = true;
					errText.Text = _cloudSync.FormatFriendlyError(cloudApiResult.Code, cloudApiResult.Message, cloudApiResult.HttpStatusCode);
				}
				else
				{
					ShowMessage(InfoBarSeverity.Informational, "CloudSync_DeleteAccountDoneTitle".GetLocalized(), "CloudSync_DeleteAccountDoneDetail".GetLocalized());
				}
			}
			finally
			{
				deferral.Complete();
			}
		};
		base.Activated += OnDeleteDialogWindowActivated;
		try
		{
			await contentDialog.ShowAsync();
		}
		finally
		{
			base.Activated -= OnDeleteDialogWindowActivated;
		}
		RefreshAccountUiState();
		void OnDeleteDialogWindowActivated(object obj, WindowActivatedEventArgs args)
		{
			if (args.WindowActivationState == WindowActivationState.Deactivated)
			{
				passwordInput.MaskPassword();
			}
		}
	}

	private void OnArchiveFilterChanged(object sender, SelectionChangedEventArgs e)
	{
		if (ArchivesRepeater != null && _cloudSync.IsLoggedIn && !_cloudSync.IsLocked)
		{
			RefreshArchivesInternalAsync(silent: false);
		}
	}

	private async void OnRefreshArchivesClick(object sender, RoutedEventArgs e)
	{
		await RefreshArchivesInternalAsync(silent: false);
	}

	private async Task RefreshArchivesInternalAsync(bool silent)
	{
		if (_closed)
		{
			return;
		}
		if (!_cloudSync.IsLoggedIn || _cloudSync.IsLocked)
		{
			RefreshAccountUiState();
			return;
		}
		string filter = (ArchiveFilterComboBox.SelectedItem as ComboBoxItem)?.Tag?.ToString() ?? "all";
		string email = _cloudSync.CurrentEmail;
		bool num = _archiveAccountEmail != email;
		_archiveAccountEmail = email;
		long version = ++_archiveRequestVersion;
		_archiveLoadPending = true;
		UpdateBusyUi();
		if (num || _displayedArchiveFilter != filter)
		{
			_displayedArchiveFilter = null;
			_archives.Clear();
			ArchivesSummaryText.Text = "CloudSync_ArchivesSubtitle".GetLocalized();
		}
		ArchivesEmptyText.Text = "CloudSync_LoadingArchivesText".GetLocalized();
		ArchivesEmptyText.Visibility = ((_archives.Count != 0) ? Visibility.Collapsed : Visibility.Visible);
		try
		{
			CloudApiResult<CloudArchiveListData> cloudApiResult = await _cloudSync.ListArchivesAsync(filter);
			if (_closed || version != _archiveRequestVersion)
			{
				return;
			}
			if (!_cloudSync.IsLoggedIn || _cloudSync.IsLocked || email != _cloudSync.CurrentEmail)
			{
				ResetArchiveList();
				RefreshAccountUiState();
				return;
			}
			if (!cloudApiResult.Ok || cloudApiResult.Data == null)
			{
				if (!silent || _archives.Count == 0)
				{
					ArchivesEmptyText.Text = _cloudSync.FormatFriendlyError(cloudApiResult.Code, cloudApiResult.Message, cloudApiResult.HttpStatusCode);
					ArchivesEmptyText.Visibility = Visibility.Visible;
				}
				return;
			}
			_displayedArchiveFilter = filter;
			_archives.Clear();
			bool flag = string.Equals(filter, "all", StringComparison.OrdinalIgnoreCase);
			if (flag)
			{
				_fufuUigfSlots.Clear();
				_fufuChallengeSlots.Clear();
			}
			foreach (CloudArchiveItem archive in cloudApiResult.Data.Archives)
			{
				_archives.Add(archive);
				if (flag)
				{
					if (archive.IsUigf)
					{
						_fufuUigfSlots.Add(archive.Slot);
					}
					else if (archive.IsChallenge)
					{
						_fufuChallengeSlots.Add(archive.Slot);
					}
				}
			}
			if (flag)
			{
				SyncHutaoArchivePickers();
			}
			ArchivesSummaryText.Text = string.Format("CloudSync_ArchivesSummary".GetLocalized(), cloudApiResult.Data.FileCount, cloudApiResult.Data.FileCountLimit, CloudArchiveItem.FormatBytes(cloudApiResult.Data.R2BytesUsed), CloudArchiveItem.FormatBytes(cloudApiResult.Data.R2BytesLimit));
			ArchivesEmptyText.Text = ((filter == "all") ? "CloudSync_ArchivesEmpty" : "CloudSync_ArchivesFilteredEmpty").GetLocalized();
			ArchivesEmptyText.Visibility = ((_archives.Count != 0) ? Visibility.Collapsed : Visibility.Visible);
		}
		finally
		{
			if (version == _archiveRequestVersion)
			{
				_archiveLoadPending = false;
				UpdateBusyUi();
			}
		}
	}

	private void ResetArchiveList()
	{
		_archiveRequestVersion++;
		_archiveLoadPending = false;
		_archiveAccountEmail = null;
		_displayedArchiveFilter = null;
		_archives.Clear();
		ArchivesSummaryText.Text = "CloudSync_ArchivesSubtitle".GetLocalized();
		ArchivesEmptyText.Visibility = Visibility.Collapsed;
		UpdateBusyUi();
	}

	private async void OnUploadLocalJsonClick(object sender, RoutedEventArgs e)
	{
		if (!_cloudSync.IsLoggedIn || _cloudSync.IsLocked)
		{
			ShowMessage(InfoBarSeverity.Warning, "CloudSync_CannotOperateTitle".GetLocalized(), (_cloudSync.IsLocked ? "CloudSync_ErrLocked" : "CloudSync_MsgLoginRequiredFirst").GetLocalized());
			return;
		}
		string path = await FilePickerService.PickOpenFileAsync(this, new(string, string[])[1] { ("CloudSync_FileFilterJson".GetLocalized(), new string[1] { ".json" }) }, PickerLocationId.DocumentsLibrary, delegate
		{
			ShowMessage(InfoBarSeverity.Error, "CloudSync_OpenFileFailedTitle".GetLocalized(), "CloudSync_OpenFileFailedTitle".GetLocalized());
		});
		if (string.IsNullOrEmpty(path))
		{
			return;
		}
		string jsonContent;
		try
		{
			jsonContent = await File.ReadAllTextAsync(path);
		}
		catch (Exception)
		{
			ShowMessage(InfoBarSeverity.Error, "CloudSync_ReadFileFailedTitle".GetLocalized(), "CloudSync_ReadFileFailedTitle".GetLocalized());
			return;
		}
		string text = DetectArchiveType(jsonContent);
		ComboBox comboBox = new ComboBox();
		comboBox.Header = "CloudSync_UploadDataTypeHeader".GetLocalized();
		comboBox.HorizontalAlignment = HorizontalAlignment.Stretch;
		comboBox.Items.Add("CloudSync_UploadTypeUiafOption".GetLocalized());
		comboBox.Items.Add("CloudSync_UploadTypeUigfOption".GetLocalized());
		comboBox.Items.Add("CloudSync_UploadTypePlayTimeOption".GetLocalized());
		comboBox.Items.Add("CloudSync_UploadTypeChallengeOption".GetLocalized());
		ComboBox comboBox2 = comboBox;
		comboBox2.SelectedIndex = text switch
		{
			"uigf" => 1, 
			"playtime" => 2, 
			"challenge" => 3, 
			_ => 0, 
		};
		ComboBox typeCombo = comboBox;
		TextBox slotBox = new TextBox
		{
			Header = "CloudSync_ArchiveNameHeader".GetLocalized(),
			Text = _cloudSync.SuggestValidSlot(System.IO.Path.GetFileNameWithoutExtension(path), text),
			MaxLength = 64,
			PlaceholderText = "CloudSync_ArchiveNamePlaceholder".GetLocalized()
		};
		CheckBox overwriteCheck = new CheckBox
		{
			Content = "CloudSync_OverwriteExistingCheck".GetLocalized(),
			IsChecked = true
		};
		StackPanel stackPanel = new StackPanel
		{
			Spacing = 10.0,
			MinWidth = 360.0
		};
		stackPanel.Children.Add(new TextBlock
		{
			Text = string.Format("CloudSync_SelectedFileFormat".GetLocalized(), System.IO.Path.GetFileName(path)),
			FontSize = 12.0,
			TextTrimming = TextTrimming.CharacterEllipsis
		});
		stackPanel.Children.Add(typeCombo);
		stackPanel.Children.Add(slotBox);
		stackPanel.Children.Add(overwriteCheck);
		if (await new ContentDialog
		{
			Title = "CloudSync_UploadFileDialogTitle".GetLocalized(),
			Content = stackPanel,
			PrimaryButtonText = "CloudSync_StartUploadBtn".GetLocalized(),
			CloseButtonText = "CloudSync_CancelBtn".GetLocalized(),
			DefaultButton = ContentDialogButton.Primary,
			XamlRoot = RootGrid.XamlRoot
		}.ShowAsync() != ContentDialogResult.Primary)
		{
			return;
		}
		string dataType = typeCombo.SelectedIndex switch
		{
			1 => "uigf", 
			2 => "playtime", 
			3 => "challenge", 
			_ => "uiaf", 
		};
		string slot = slotBox.Text.Trim();
		bool valueOrDefault = overwriteCheck.IsChecked == true;
		string text2 = TryPrepareArchiveUploadJson(dataType, jsonContent);
		if (text2 == null)
		{
			ShowMessage(InfoBarSeverity.Error, "CloudSync_MsgUploadFailedTitle".GetLocalized(), "CloudSync_ErrInvalidFormat".GetLocalized());
			return;
		}
		SetBusy(busy: true);
		try
		{
			CloudApiResult<CloudUploadResultData> cloudApiResult = await _cloudSync.UploadArchiveAsync(dataType, slot, text2, valueOrDefault);
			if (cloudApiResult.Ok)
			{
				string resourceKey = ((cloudApiResult.Data?.Overwritten ?? false) ? "CloudSync_MsgOverwritten" : "CloudSync_MsgUploadedNew");
				ShowMessage(InfoBarSeverity.Success, "CloudSync_MsgUploadSuccess".GetLocalized(), string.Format(resourceKey.GetLocalized(), slot));
				await RefreshArchivesInternalAsync(silent: true);
			}
			else
			{
				ShowMessage(InfoBarSeverity.Error, "CloudSync_MsgUploadFailedTitle".GetLocalized(), _cloudSync.FormatFriendlyError(cloudApiResult.Code, cloudApiResult.Message, cloudApiResult.HttpStatusCode));
			}
		}
		finally
		{
			SetBusy(busy: false);
		}
	}

	private async void OnMergeArchiveToLocalClick(object sender, RoutedEventArgs e)
	{
		if (!(sender is FrameworkElement { Tag: var tag }) || !(tag is CloudArchiveItem { CanMergeToLocal: not false } item))
		{
			return;
		}
		if (!_cloudSync.IsLoggedIn || _cloudSync.IsLocked)
		{
			ShowMessage(InfoBarSeverity.Warning, "CloudSync_CannotOperateTitle".GetLocalized(), (_cloudSync.IsLocked ? "CloudSync_ErrLocked" : "CloudSync_MsgLoginRequiredFirst").GetLocalized());
			return;
		}
		SetBusy(busy: true);
		CloudPullResult pullRes;
		try
		{
			pullRes = await _cloudSync.PullArchiveAsync(item.DataType, item.Slot);
		}
		finally
		{
			SetBusy(busy: false);
		}
		if (!pullRes.Ok)
		{
			ShowMessage(InfoBarSeverity.Error, "CloudSync_DownloadFailedTitle".GetLocalized(), _cloudSync.FormatFriendlyError(pullRes.Code, pullRes.Message, pullRes.HttpStatusCode));
			return;
		}
		if (item.IsChallenge)
		{
			try
			{
				CycleChallengeMergeResult cycleChallengeMergeResult = await App.GetService<CycleChallengeService>().MergeCloudChallengeJsonAsync(pullRes.JsonContent);
				if (!cycleChallengeMergeResult.Ok)
				{
					ShowMessage(InfoBarSeverity.Error, "CloudSync_CycleChallengeMergeFailedTitle".GetLocalized(), "CloudSync_ErrInvalidFormat".GetLocalized());
				}
				else
				{
					ShowMessage(InfoBarSeverity.Success, "CloudSync_CycleChallengeMergeSuccessTitle".GetLocalized(), CycleChallengeService.FormatMergeSummary(item.Slot, cycleChallengeMergeResult));
				}
				return;
			}
			catch (Exception)
			{
				ShowMessage(InfoBarSeverity.Error, "CloudSync_CycleChallengeMergeFailedTitle".GetLocalized(), "CloudSync_ErrInvalidFormat".GetLocalized());
				return;
			}
		}
		if (item.IsUiaf)
		{
			await MergeUiafArchiveToLocalAsync(item.Slot, pullRes.JsonContent);
			return;
		}
		if (!item.IsUigf)
		{
			try
			{
				GamePlayTimeStore store = App.GetService<GamePlayTimeStore>();
				await store.EnsureInitializedAsync();
				PlayTimeMergeResult playTimeMergeResult = await store.MergeCloudPlayTimeJsonAsync(pullRes.JsonContent);
				if (!playTimeMergeResult.Ok)
				{
					ShowMessage(InfoBarSeverity.Error, "CloudSync_PlayTimeMergeFailedTitle".GetLocalized(), "CloudSync_ErrInvalidFormat".GetLocalized());
				}
				else
				{
					ShowMessage(InfoBarSeverity.Success, "CloudSync_PlayTimeMergeSuccessTitle".GetLocalized(), GamePlayTimeStore.FormatMergeSummary(item.Slot, playTimeMergeResult));
				}
				return;
			}
			catch (Exception)
			{
				ShowMessage(InfoBarSeverity.Error, "CloudSync_PlayTimeMergeFailedTitle".GetLocalized(), "CloudSync_ErrInvalidFormat".GetLocalized());
				return;
			}
		}
		await MergeUigfArchiveToLocalAsync(item.Slot, pullRes.JsonContent);
	}

	private async void OnSaveArchiveToDiskClick(object sender, RoutedEventArgs e)
	{
		if (!(sender is FrameworkElement { Tag: var tag }) || !(tag is CloudArchiveItem item))
		{
			return;
		}
		SetBusy(busy: true);
		CloudPullResult pullRes;
		try
		{
			pullRes = await _cloudSync.PullArchiveAsync(item.DataType, item.Slot);
		}
		finally
		{
			SetBusy(busy: false);
		}
		if (!pullRes.Ok)
		{
			ShowMessage(InfoBarSeverity.Error, "CloudSync_DownloadFailedTitle".GetLocalized(), _cloudSync.FormatFriendlyError(pullRes.Code, pullRes.Message, pullRes.HttpStatusCode));
			return;
		}
		string defaultFileName = (item.Slot.EndsWith(".json", StringComparison.OrdinalIgnoreCase) ? System.IO.Path.GetFileNameWithoutExtension(item.Slot) : item.Slot);
		string savePath = await FilePickerService.PickSaveFileAsync(this, new(string, string[])[1] { ("CloudSync_FileFilterJson".GetLocalized(), new string[1] { ".json" }) }, defaultFileName, PickerLocationId.DocumentsLibrary, delegate
		{
			ShowMessage(InfoBarSeverity.Error, "CloudSync_SaveFileFailedTitle".GetLocalized(), "CloudSync_SaveFileFailedTitle".GetLocalized());
		});
		if (string.IsNullOrEmpty(savePath))
		{
			return;
		}
		try
		{
			await File.WriteAllTextAsync(savePath, pullRes.JsonContent);
			ShowMessage(InfoBarSeverity.Success, "CloudSync_SaveSuccessTitle".GetLocalized(), string.Format("CloudSync_SaveSuccessDetail".GetLocalized(), item.Slot, System.IO.Path.GetFileName(savePath)));
		}
		catch (Exception)
		{
			ShowMessage(InfoBarSeverity.Error, "CloudSync_SaveFileFailedTitle".GetLocalized(), "CloudSync_SaveFileFailedTitle".GetLocalized());
		}
	}

	private async void OnOverwriteArchiveFromDiskClick(object sender, RoutedEventArgs e)
	{
		if (!(sender is FrameworkElement { Tag: var tag }) || !(tag is CloudArchiveItem item))
		{
			return;
		}
		string path = await FilePickerService.PickOpenFileAsync(this, new(string, string[])[1] { ("CloudSync_FileFilterJson".GetLocalized(), new string[1] { ".json" }) }, PickerLocationId.DocumentsLibrary, delegate
		{
			ShowMessage(InfoBarSeverity.Error, "CloudSync_OpenFileFailedTitle".GetLocalized(), "CloudSync_OpenFileFailedTitle".GetLocalized());
		});
		if (string.IsNullOrEmpty(path) || await new ContentDialog
		{
			Title = "CloudSync_ConfirmOverwriteTitle".GetLocalized(),
			Content = string.Format("CloudSync_ConfirmOverwriteDiskMsg".GetLocalized(), System.IO.Path.GetFileName(path), item.Slot),
			PrimaryButtonText = "CloudSync_ConfirmOverwriteBtn".GetLocalized(),
			CloseButtonText = "CloudSync_CancelBtn".GetLocalized(),
			DefaultButton = ContentDialogButton.Close,
			XamlRoot = RootGrid.XamlRoot
		}.ShowAsync() != ContentDialogResult.Primary)
		{
			return;
		}
		SetBusy(busy: true);
		try
		{
			string rawJson = await File.ReadAllTextAsync(path);
			string text = TryPrepareArchiveUploadJson(item.DataType, rawJson);
			if (text == null)
			{
				ShowMessage(InfoBarSeverity.Error, "CloudSync_OverwriteFailedTitle".GetLocalized(), "CloudSync_ErrInvalidFormat".GetLocalized());
				return;
			}
			CloudApiResult<CloudUploadResultData> cloudApiResult = await _cloudSync.UploadArchiveAsync(item.DataType, item.Slot, text);
			if (cloudApiResult.Ok)
			{
				ShowMessage(InfoBarSeverity.Success, "CloudSync_OverwriteSuccessTitle".GetLocalized(), string.Format("CloudSync_MsgOverwritten".GetLocalized(), item.Slot));
				await RefreshArchivesInternalAsync(silent: true);
			}
			else
			{
				ShowMessage(InfoBarSeverity.Error, "CloudSync_OverwriteFailedTitle".GetLocalized(), _cloudSync.FormatFriendlyError(cloudApiResult.Code, cloudApiResult.Message, cloudApiResult.HttpStatusCode));
			}
		}
		catch (Exception)
		{
			ShowMessage(InfoBarSeverity.Error, "CloudSync_ReadFileFailedTitle".GetLocalized(), "CloudSync_ReadFileFailedTitle".GetLocalized());
		}
		finally
		{
			SetBusy(busy: false);
		}
	}

	private async void OnRenameArchiveClick(object sender, RoutedEventArgs e)
	{
		if (!(sender is FrameworkElement { Tag: var tag }) || !(tag is CloudArchiveItem item))
		{
			return;
		}
		TextBox newNameBox = new TextBox
		{
			Header = "CloudSync_RenameNewHeader".GetLocalized(),
			PlaceholderText = "CloudSync_ArchiveNamePlaceholder".GetLocalized(),
			Text = item.Slot,
			MaxLength = 64
		};
		CheckBox overwriteCheck = new CheckBox
		{
			Content = "CloudSync_RenameOverwriteCheck".GetLocalized(),
			IsChecked = false
		};
		StackPanel stackPanel = new StackPanel
		{
			Spacing = 10.0,
			MinWidth = 340.0
		};
		stackPanel.Children.Add(new TextBlock
		{
			Text = string.Format("CloudSync_RenameOldName".GetLocalized(), item.Slot),
			FontSize = 12.0,
			Foreground = (Brush)Application.Current.Resources["TextFillColorSecondaryBrush"]
		});
		stackPanel.Children.Add(newNameBox);
		stackPanel.Children.Add(overwriteCheck);
		if (await new ContentDialog
		{
			Title = "CloudSync_RenameTitle".GetLocalized(),
			Content = stackPanel,
			PrimaryButtonText = "CloudSync_RenameConfirmBtn".GetLocalized(),
			CloseButtonText = "CloudSync_CancelBtn".GetLocalized(),
			DefaultButton = ContentDialogButton.Primary,
			XamlRoot = RootGrid.XamlRoot
		}.ShowAsync() != ContentDialogResult.Primary)
		{
			return;
		}
		string newSlot = newNameBox.Text.Trim();
		if (string.IsNullOrWhiteSpace(newSlot) || newSlot == item.Slot)
		{
			return;
		}
		SetBusy(busy: true);
		try
		{
			CloudApiResult<CloudRenameResultData> cloudApiResult = await _cloudSync.RenameArchiveAsync(item.DataType, item.Slot, newSlot, overwriteCheck.IsChecked == true);
			if (cloudApiResult.Ok)
			{
				ShowMessage(InfoBarSeverity.Success, "CloudSync_RenameSuccessTitle".GetLocalized(), string.Format("CloudSync_MsgRenameSuccess".GetLocalized(), newSlot));
				await RefreshArchivesInternalAsync(silent: true);
			}
			else
			{
				ShowMessage(InfoBarSeverity.Error, "CloudSync_RenameFailedTitle".GetLocalized(), _cloudSync.FormatFriendlyError(cloudApiResult.Code, cloudApiResult.Message, cloudApiResult.HttpStatusCode));
			}
		}
		finally
		{
			SetBusy(busy: false);
		}
	}

	private async void OnDeleteSingleArchiveClick(object sender, RoutedEventArgs e)
	{
		if (!(sender is FrameworkElement { Tag: var tag }) || !(tag is CloudArchiveItem item) || await new ContentDialog
		{
			Title = "CloudSync_DeleteArchiveTitle".GetLocalized(),
			Content = string.Format("CloudSync_DeleteArchiveMsg".GetLocalized(), item.Slot),
			PrimaryButtonText = "CloudSync_DeleteConfirmBtn".GetLocalized(),
			CloseButtonText = "CloudSync_CancelBtn".GetLocalized(),
			DefaultButton = ContentDialogButton.Close,
			XamlRoot = RootGrid.XamlRoot
		}.ShowAsync() != ContentDialogResult.Primary)
		{
			return;
		}
		SetBusy(busy: true);
		try
		{
			CloudApiResult<CloudDeleteResultData> cloudApiResult = await _cloudSync.DeleteArchiveAsync(item.DataType, item.Slot);
			if (cloudApiResult.Ok)
			{
				ShowMessage(InfoBarSeverity.Success, "CloudSync_DeleteSuccessTitle".GetLocalized(), string.Format("CloudSync_MsgDeleteSuccess".GetLocalized(), item.Slot));
				await RefreshArchivesInternalAsync(silent: true);
			}
			else
			{
				ShowMessage(InfoBarSeverity.Error, "CloudSync_DeleteFailedTitle".GetLocalized(), _cloudSync.FormatFriendlyError(cloudApiResult.Code, cloudApiResult.Message, cloudApiResult.HttpStatusCode));
			}
		}
		finally
		{
			SetBusy(busy: false);
		}
	}

	private async void OnDeleteAllDataClick(object sender, RoutedEventArgs e)
	{
		if (!_cloudSync.IsLoggedIn || _cloudSync.IsLocked)
		{
			ShowMessage(InfoBarSeverity.Warning, "CloudSync_CannotOperateTitle".GetLocalized(), (_cloudSync.IsLocked ? "CloudSync_ErrLocked" : "CloudSync_MsgLoginRequiredFirst").GetLocalized());
		}
		else
		{
			if (await new ContentDialog
			{
				Title = "CloudSync_DeleteAllTitle".GetLocalized(),
				Content = "CloudSync_DeleteAllMsg".GetLocalized(),
				PrimaryButtonText = "CloudSync_DeleteAllConfirmBtn".GetLocalized(),
				CloseButtonText = "CloudSync_CancelBtn".GetLocalized(),
				DefaultButton = ContentDialogButton.Close,
				XamlRoot = RootGrid.XamlRoot
			}.ShowAsync() != ContentDialogResult.Primary)
			{
				return;
			}
			SetBusy(busy: true);
			try
			{
				CloudApiResult<CloudDeleteAllResultData> cloudApiResult = await _cloudSync.DeleteAllDataAsync();
				if (cloudApiResult.Ok)
				{
					ShowMessage(InfoBarSeverity.Success, "CloudSync_DeleteAllSuccessTitle".GetLocalized(), string.Format("CloudSync_MsgDeleteAllSuccess".GetLocalized(), cloudApiResult.Data?.DeletedFiles ?? 0));
					await RefreshArchivesInternalAsync(silent: true);
				}
				else
				{
					ShowMessage(InfoBarSeverity.Error, "CloudSync_DeleteAllFailedTitle".GetLocalized(), _cloudSync.FormatFriendlyError(cloudApiResult.Code, cloudApiResult.Message, cloudApiResult.HttpStatusCode));
				}
			}
			finally
			{
				SetBusy(busy: false);
			}
		}
	}

	private static string DetectArchiveType(string json)
	{
		try
		{
			using JsonDocument jsonDocument = JsonDocument.Parse(json);
			if (jsonDocument.RootElement.ValueKind == JsonValueKind.Object)
			{
				JsonElement value = jsonDocument.RootElement;
				if (value.TryGetProperty("info", out var value2) && value2.ValueKind == JsonValueKind.Object)
				{
					if (value2.TryGetProperty("uiaf_version", out value))
					{
						return "uiaf";
					}
					if (value2.TryGetProperty("version", out value))
					{
						return "uigf";
					}
					if (value2.TryGetProperty("playtime_version", out value))
					{
						return "playtime";
					}
					if (value2.TryGetProperty("challenge_version", out value))
					{
						return "challenge";
					}
				}
				value = jsonDocument.RootElement;
				if (value.TryGetProperty("storage_key", out var value3) && value3.ValueKind == JsonValueKind.String && string.Equals(value3.GetString(), "fufu.game-play-time", StringComparison.Ordinal))
				{
					return "playtime";
				}
				if (jsonDocument.RootElement.TryGetProperty("segments", out value) && jsonDocument.RootElement.TryGetProperty("daily_seconds", out value))
				{
					return "playtime";
				}
			}
		}
		catch
		{
		}
		return "uiaf";
	}

	private static string? TryPrepareArchiveUploadJson(string dataType, string rawJson)
	{
		string text = ((!string.IsNullOrWhiteSpace(AppVersionHelper.NumericVersion)) ? AppVersionHelper.NumericVersion : "1.7.3.0");
		if (text.Length > 64)
		{
			text = text.Substring(0, 64);
		}
		if (!(dataType == "playtime"))
		{
			if (dataType == "challenge")
			{
				return CycleChallengeService.TryConvertChallengeJsonToCloudJson(rawJson, text);
			}
			return rawJson;
		}
		return GamePlayTimeStore.TryConvertPlayTimeJsonToCloudJson(rawJson, text);
	}

	private async Task MergeUiafArchiveToLocalAsync(string slot, string jsonContent)
	{
		(bool, int, int) tuple = CloudArchiveLocalBridge.InspectUiafJson(jsonContent);
		if (!tuple.Item1)
		{
			ShowMessage(InfoBarSeverity.Error, "CloudSync_UiafMergeFailedTitle".GetLocalized(), "CloudSync_ErrInvalidFormat".GetLocalized());
			return;
		}
		List<LocalAchievementProfileOption> localAchievementProfiles = CloudArchiveLocalBridge.GetLocalAchievementProfiles();
		ComboBox profileCombo = new ComboBox
		{
			Header = "CloudSync_UiafTargetHeader".GetLocalized(),
			ItemsSource = localAchievementProfiles,
			SelectedIndex = 0,
			HorizontalAlignment = HorizontalAlignment.Stretch
		};
		TextBox newNameBox = new TextBox
		{
			Header = "CloudSync_UiafNewProfileHeader".GetLocalized(),
			PlaceholderText = "CloudSync_UiafNewProfilePlaceholder".GetLocalized(),
			Visibility = Visibility.Collapsed,
			MaxLength = 64
		};
		profileCombo.SelectionChanged += delegate
		{
			LocalAchievementProfileOption localAchievementProfileOption = profileCombo.SelectedItem as LocalAchievementProfileOption;
			newNameBox.Visibility = ((localAchievementProfileOption == null || !localAchievementProfileOption.IsNewProfileOption) ? Visibility.Collapsed : Visibility.Visible);
		};
		StackPanel stackPanel = new StackPanel
		{
			Spacing = 10.0,
			MinWidth = 400.0
		};
		stackPanel.Children.Add(new TextBlock
		{
			Text = string.Format("CloudSync_UiafImportSummaryFormat".GetLocalized(), tuple.Item2, tuple.Item3),
			TextWrapping = TextWrapping.Wrap,
			FontSize = 13.0
		});
		stackPanel.Children.Add(profileCombo);
		stackPanel.Children.Add(newNameBox);
		stackPanel.Children.Add(new TextBlock
		{
			Text = "CloudSync_UiafImportTip".GetLocalized(),
			TextWrapping = TextWrapping.Wrap,
			FontSize = 12.0,
			Foreground = (Brush)Application.Current.Resources["TextFillColorSecondaryBrush"]
		});
		if (await new ContentDialog
		{
			Title = "CloudSync_UiafImportDialogTitle".GetLocalized(),
			Content = stackPanel,
			PrimaryButtonText = "CloudSync_ImportConfirmBtn".GetLocalized(),
			CloseButtonText = "CloudSync_CancelBtn".GetLocalized(),
			DefaultButton = ContentDialogButton.Primary,
			XamlRoot = RootGrid.XamlRoot
		}.ShowAsync() != ContentDialogResult.Primary || !(profileCombo.SelectedItem is LocalAchievementProfileOption targetOption))
		{
			return;
		}
		SetBusy(busy: true);
		try
		{
			(bool, int, string, string) tuple2 = await CloudArchiveLocalBridge.MergeUiafToLocalProfileAsync(jsonContent, targetOption, newNameBox.Text);
			if (!tuple2.Item1)
			{
				ShowMessage(InfoBarSeverity.Error, "CloudSync_UiafMergeFailedTitle".GetLocalized(), tuple2.Item4 ?? "CloudSync_UiafMergeFailed".GetLocalized());
			}
			else
			{
				ShowMessage(InfoBarSeverity.Success, "CloudSync_UiafMergeSuccessTitle".GetLocalized(), string.Format("CloudSync_UiafMergeSuccessFormat".GetLocalized(), slot, tuple2.Item3, tuple2.Item2));
			}
		}
		finally
		{
			SetBusy(busy: false);
		}
	}

	private async Task MergeUigfArchiveToLocalAsync(string slot, string jsonContent)
	{
		List<FufuCloudUigfUidItem> list = CloudArchiveLocalBridge.InspectUigfUids(jsonContent);
		if (list.Count == 0)
		{
			ShowMessage(InfoBarSeverity.Error, "CloudSync_UigfMergeFailedTitle".GetLocalized(), "CloudSync_ErrInvalidFormat".GetLocalized());
			return;
		}
		List<(string Uid, CheckBox Box)> checkBoxes = new List<(string, CheckBox)>();
		StackPanel stackPanel = new StackPanel
		{
			Spacing = 6.0
		};
		foreach (FufuCloudUigfUidItem item in list)
		{
			CheckBox checkBox = new CheckBox
			{
				IsChecked = true,
				Content = "UID " + item.Uid + "  ·  " + item.DetailText
			};
			checkBoxes.Add((item.Uid, checkBox));
			stackPanel.Children.Add(checkBox);
		}
		StackPanel stackPanel2 = new StackPanel
		{
			Spacing = 10.0,
			MinWidth = 400.0
		};
		stackPanel2.Children.Add(new TextBlock
		{
			Text = "CloudSync_UigfImportSummary".GetLocalized(),
			TextWrapping = TextWrapping.Wrap,
			FontSize = 13.0
		});
		stackPanel2.Children.Add(new ScrollViewer
		{
			MaxHeight = 240.0,
			Content = stackPanel
		});
		stackPanel2.Children.Add(new TextBlock
		{
			Text = "CloudSync_UigfImportTip".GetLocalized(),
			TextWrapping = TextWrapping.Wrap,
			FontSize = 12.0,
			Foreground = (Brush)Application.Current.Resources["TextFillColorSecondaryBrush"]
		});
		if (await new ContentDialog
		{
			Title = "CloudSync_UigfImportDialogTitle".GetLocalized(),
			Content = stackPanel2,
			PrimaryButtonText = "CloudSync_ImportConfirmBtn".GetLocalized(),
			CloseButtonText = "CloudSync_CancelBtn".GetLocalized(),
			DefaultButton = ContentDialogButton.Primary,
			XamlRoot = RootGrid.XamlRoot
		}.ShowAsync() != ContentDialogResult.Primary)
		{
			return;
		}
		HashSet<string> hashSet = (from x in checkBoxes
			where x.Box.IsChecked == true
			select x.Uid).ToHashSet<string>(StringComparer.Ordinal);
		if (hashSet.Count == 0)
		{
			ShowMessage(InfoBarSeverity.Warning, "HutaoSync_HintTitle".GetLocalized(), "HutaoSync_ErrSelectUidFirst".GetLocalized());
			return;
		}
		SetBusy(busy: true);
		try
		{
			(bool, int, int, string) tuple = await CloudArchiveLocalBridge.ImportUigfToLocalAsync(jsonContent, hashSet);
			if (!tuple.Item1)
			{
				ShowMessage(InfoBarSeverity.Error, "CloudSync_UigfMergeFailedTitle".GetLocalized(), "CloudSync_ErrInvalidFormat".GetLocalized());
				return;
			}
			ShowMessage(InfoBarSeverity.Success, "CloudSync_UigfMergeSuccessTitle".GetLocalized(), string.Format("CloudSync_UigfMergeSuccessFormat".GetLocalized(), slot, tuple.Item2, tuple.Item3, tuple.Item4 ?? "-"));
		}
		catch (Exception)
		{
			ShowMessage(InfoBarSeverity.Error, "CloudSync_UigfMergeFailedTitle".GetLocalized(), "CloudSync_ErrInvalidFormat".GetLocalized());
		}
		finally
		{
			SetBusy(busy: false);
		}
	}

	private void OnHutaoAuthModeChanged(object sender, SelectionChangedEventArgs e)
	{
		if (!(HutaoAuthModeSelector == null) && !(HutaoPasswordInput == null) && !(HutaoConfirmPasswordInput == null) && !(HutaoOtpRow == null) && !(HutaoAuthSubmitButton == null))
		{
			HutaoPasswordInput.MaskPassword();
			HutaoConfirmPasswordInput.MaskPassword();
			switch (HutaoAuthModeSelector.SelectedIndex)
			{
			case 0:
				HutaoConfirmPasswordInput.Visibility = Visibility.Collapsed;
				HutaoOtpRow.Visibility = Visibility.Collapsed;
				HutaoAuthSubmitButton.Content = "HutaoSync_SubmitLogin".GetLocalized();
				break;
			case 1:
				HutaoConfirmPasswordInput.Visibility = Visibility.Visible;
				HutaoOtpRow.Visibility = Visibility.Visible;
				HutaoAuthSubmitButton.Content = "HutaoSync_SubmitRegister".GetLocalized();
				break;
			default:
				HutaoConfirmPasswordInput.Visibility = Visibility.Visible;
				HutaoOtpRow.Visibility = Visibility.Visible;
				HutaoAuthSubmitButton.Content = "HutaoSync_SubmitReset".GetLocalized();
				break;
			}
		}
	}

	private void UpdateHutaoOtpButton()
	{
		if (_closed || HutaoSendOtpButton == null)
		{
			return;
		}
		DateTimeOffset? verifyCodeCooldownUntil = _hutaoCloud.VerifyCodeCooldownUntil;
		int num = (verifyCodeCooldownUntil.HasValue ? ((int)Math.Ceiling((verifyCodeCooldownUntil.Value - DateTimeOffset.UtcNow).TotalSeconds)) : 0);
		if (num > 0)
		{
			HutaoSendOtpButton.IsEnabled = false;
			HutaoSendOtpButton.Content = string.Format("HutaoSync_SendOtpCooldownFormat".GetLocalized(), num);
			Microsoft.UI.Dispatching.DispatcherQueueTimer hutaoOtpTimer = _hutaoOtpTimer;
			if ((object)hutaoOtpTimer != null && !hutaoOtpTimer.IsRunning)
			{
				_hutaoOtpTimer.Start();
			}
		}
		else
		{
			HutaoSendOtpButton.IsEnabled = !IsBusy;
			HutaoSendOtpButton.Content = "HutaoSync_SendOtpBtn".GetLocalized();
			Microsoft.UI.Dispatching.DispatcherQueueTimer hutaoOtpTimer = _hutaoOtpTimer;
			if ((object)hutaoOtpTimer != null && hutaoOtpTimer.IsRunning)
			{
				_hutaoOtpTimer.Stop();
			}
		}
	}

	private async void OnHutaoSendOtpClick(object sender, RoutedEventArgs e)
	{
		if (IsBusy)
		{
			return;
		}
		string email = HutaoEmailTextBox.Text.Trim();
		bool isResetPassword = HutaoAuthModeSelector.SelectedIndex == 2;
		SetBusy(busy: true);
		try
		{
			HutaoOperationResult<object> hutaoOperationResult = await _hutaoCloud.SendVerifyCodeAsync(email, isResetPassword);
			if (hutaoOperationResult.Ok)
			{
				ShowMessage(InfoBarSeverity.Success, "HutaoSync_SuccessTitle".GetLocalized(), hutaoOperationResult.Message);
			}
			else
			{
				ShowMessage(InfoBarSeverity.Error, "HutaoSync_FailedTitle".GetLocalized(), hutaoOperationResult.Message);
			}
		}
		finally
		{
			SetBusy(busy: false);
			UpdateHutaoOtpButton();
		}
	}

	private async void OnHutaoAuthSubmitClick(object sender, RoutedEventArgs e)
	{
		if (IsBusy)
		{
			return;
		}
		string text = HutaoEmailTextBox.Text.Trim();
		string password = HutaoPasswordInput.Password;
		string password2 = HutaoConfirmPasswordInput.Password;
		string text2 = HutaoOtpTextBox.Text.Trim();
		int selectedIndex = HutaoAuthModeSelector.SelectedIndex;
		if (string.IsNullOrWhiteSpace(text) || string.IsNullOrEmpty(password))
		{
			ShowMessage(InfoBarSeverity.Warning, "HutaoSync_HintTitle".GetLocalized(), "HutaoSync_ErrEnterAccountPassword".GetLocalized());
			return;
		}
		if (selectedIndex != 0 && password != password2)
		{
			ShowMessage(InfoBarSeverity.Warning, "HutaoSync_HintTitle".GetLocalized(), "HutaoSync_ErrPasswordMismatch".GetLocalized());
			return;
		}
		if (selectedIndex != 0 && string.IsNullOrWhiteSpace(text2))
		{
			ShowMessage(InfoBarSeverity.Warning, "HutaoSync_HintTitle".GetLocalized(), "HutaoSync_ErrEnterCompleteAuth".GetLocalized());
			return;
		}
		HutaoPasswordInput.MaskPassword();
		HutaoConfirmPasswordInput.MaskPassword();
		SetBusy(busy: true);
		try
		{
			HutaoOperationResult<HutaoUserInfo> hutaoOperationResult = selectedIndex switch
			{
				1 => await _hutaoCloud.RegisterAsync(text, password, text2), 
				2 => await _hutaoCloud.ResetPasswordAsync(text, password, text2), 
				_ => await _hutaoCloud.LoginAsync(text, password), 
			};
			if (hutaoOperationResult.Ok)
			{
				HutaoPasswordInput.Password = string.Empty;
				HutaoConfirmPasswordInput.Password = string.Empty;
				HutaoOtpTextBox.Text = string.Empty;
				ShowMessage(InfoBarSeverity.Success, "HutaoSync_SuccessTitle".GetLocalized(), hutaoOperationResult.Message);
				RefreshHutaoUiState();
			}
			else
			{
				ShowMessage(InfoBarSeverity.Error, "HutaoSync_FailedTitle".GetLocalized(), hutaoOperationResult.Message);
			}
		}
		finally
		{
			SetBusy(busy: false);
		}
	}

	private async void OnHutaoRefreshUserInfoClick(object sender, RoutedEventArgs e)
	{
		if (IsBusy)
		{
			return;
		}
		SetBusy(busy: true);
		try
		{
			HutaoOperationResult<HutaoUserInfo> hutaoOperationResult = await _hutaoCloud.RefreshUserInfoAsync();
			if (hutaoOperationResult.Ok)
			{
				await RefreshHutaoDevicesAsync(silent: true);
				ShowMessage(InfoBarSeverity.Success, "HutaoSync_SuccessTitle".GetLocalized(), "HutaoSync_MsgAccountRefreshed".GetLocalized());
			}
			else
			{
				ShowMessage(InfoBarSeverity.Error, "HutaoSync_FailedTitle".GetLocalized(), hutaoOperationResult.Message);
			}
		}
		finally
		{
			SetBusy(busy: false);
			RefreshHutaoUiState();
		}
	}

	private async void OnHutaoLogoutClick(object sender, RoutedEventArgs e)
	{
		if (IsBusy)
		{
			return;
		}
		SetBusy(busy: true);
		try
		{
			await _hutaoCloud.LogoutAsync();
			ShowMessage(InfoBarSeverity.Informational, "HutaoSync_SuccessTitle".GetLocalized(), "HutaoSync_MsgLogoutSuccess".GetLocalized());
		}
		finally
		{
			SetBusy(busy: false);
			RefreshHutaoUiState();
		}
	}

	private async void OnHutaoRefreshDevicesClick(object sender, RoutedEventArgs e)
	{
		if (IsBusy || !EnsureHutaoLoggedInForUiAction())
		{
			return;
		}
		SetBusy(busy: true);
		try
		{
			await RefreshHutaoDevicesAsync(silent: false);
		}
		finally
		{
			SetBusy(busy: false);
		}
	}

	private async Task RefreshHutaoDevicesAsync(bool silent)
	{
		if (!_hutaoCloud.IsLoggedIn || _hutaoDevicesLoading)
		{
			return;
		}
		_hutaoDevicesLoading = true;
		try
		{
			HutaoOperationResult<List<HutaoLoggedInDevice>> hutaoOperationResult = await _hutaoCloud.GetLoggedInDevicesAsync();
			if (_closed)
			{
				return;
			}
			if (!hutaoOperationResult.Ok)
			{
				if (!silent)
				{
					ShowMessage(InfoBarSeverity.Error, "HutaoSync_FailedTitle".GetLocalized(), hutaoOperationResult.Message);
				}
				return;
			}
			_hutaoDevicesLoadedForEmail = _hutaoCloud.CurrentEmail;
			_hutaoDevices.Clear();
			string localized = "HutaoSync_DeviceUnknownName".GetLocalized();
			string localized2 = "HutaoSync_DeviceCurrentBadge".GetLocalized();
			string currentDeviceId = _hutaoCloud.CurrentDeviceId;
			foreach (HutaoLoggedInDevice item in hutaoOperationResult.Data ?? new List<HutaoLoggedInDevice>())
			{
				string effectiveDeviceId = item.EffectiveDeviceId;
				string titleText = ((!string.IsNullOrWhiteSpace(item.EffectiveDeviceName)) ? item.EffectiveDeviceName : localized);
				string effectiveOs = item.EffectiveOs;
				bool flag = !string.IsNullOrWhiteSpace(effectiveDeviceId) && string.Equals(effectiveDeviceId, currentDeviceId, StringComparison.OrdinalIgnoreCase);
				List<string> list = new List<string>();
				if (!string.IsNullOrWhiteSpace(effectiveOs))
				{
					list.Add(effectiveOs);
				}
				string text = FormatHutaoDateString(item.EffectiveLoginTime);
				if (!string.IsNullOrWhiteSpace(text))
				{
					list.Add(string.Format("HutaoSync_DeviceLoginTimeFormat".GetLocalized(), text));
				}
				if (!string.IsNullOrWhiteSpace(effectiveDeviceId))
				{
					list.Add(string.Format("HutaoSync_DeviceIdFormat".GetLocalized(), effectiveDeviceId));
				}
				_hutaoDevices.Add(new HutaoDeviceListItem
				{
					DeviceId = effectiveDeviceId,
					TitleText = titleText,
					SubtitleText = string.Join(" · ", list),
					BadgeText = (flag ? localized2 : string.Empty),
					IsCurrentDevice = flag
				});
			}
			UpdateHutaoRepeaterEmptyStates();
		}
		finally
		{
			_hutaoDevicesLoading = false;
		}
	}

	private async void OnHutaoRevokeDeviceClick(object sender, RoutedEventArgs e)
	{
		if (IsBusy || !EnsureHutaoLoggedInForUiAction() || !(sender is FrameworkElement { Tag: var tag }))
		{
			return;
		}
		string deviceId = tag as string;
		if (deviceId == null || string.IsNullOrWhiteSpace(deviceId))
		{
			return;
		}
		string arg = _hutaoDevices.FirstOrDefault((HutaoDeviceListItem x) => string.Equals(x.DeviceId, deviceId, StringComparison.OrdinalIgnoreCase))?.TitleText ?? deviceId;
		if (await new ContentDialog
		{
			Title = "HutaoSync_ConfirmRevokeDeviceTitle".GetLocalized(),
			Content = string.Format("HutaoSync_ConfirmRevokeDeviceMsgFormat".GetLocalized(), arg),
			PrimaryButtonText = "HutaoSync_RevokeDeviceBtn".GetLocalized(),
			CloseButtonText = "CloudSync_CancelBtn".GetLocalized(),
			DefaultButton = ContentDialogButton.Close,
			XamlRoot = RootGrid.XamlRoot
		}.ShowAsync() != ContentDialogResult.Primary)
		{
			return;
		}
		SetBusy(busy: true);
		try
		{
			HutaoOperationResult<object> hutaoOperationResult = await _hutaoCloud.RevokeDeviceAsync(deviceId);
			if (!hutaoOperationResult.Ok)
			{
				ShowMessage(InfoBarSeverity.Error, "HutaoSync_FailedTitle".GetLocalized(), hutaoOperationResult.Message);
				return;
			}
			ShowMessage(InfoBarSeverity.Success, "HutaoSync_SuccessTitle".GetLocalized(), "HutaoSync_MsgDeviceRevoked".GetLocalized());
			if (_hutaoCloud.IsLoggedIn)
			{
				await RefreshHutaoDevicesAsync(silent: true);
			}
			RefreshHutaoUiState();
		}
		finally
		{
			SetBusy(busy: false);
		}
	}

	private async void OnHutaoRevokeAllDevicesClick(object sender, RoutedEventArgs e)
	{
		if (IsBusy || !EnsureHutaoLoggedInForUiAction() || await new ContentDialog
		{
			Title = "HutaoSync_ConfirmRevokeAllDevicesTitle".GetLocalized(),
			Content = "HutaoSync_ConfirmRevokeAllDevicesMsg".GetLocalized(),
			PrimaryButtonText = "HutaoSync_RevokeAllDevicesBtn".GetLocalized(),
			CloseButtonText = "CloudSync_CancelBtn".GetLocalized(),
			DefaultButton = ContentDialogButton.Close,
			XamlRoot = RootGrid.XamlRoot
		}.ShowAsync() != ContentDialogResult.Primary)
		{
			return;
		}
		SetBusy(busy: true);
		try
		{
			HutaoOperationResult<object> hutaoOperationResult = await _hutaoCloud.RevokeAllDevicesAsync();
			if (!hutaoOperationResult.Ok)
			{
				ShowMessage(InfoBarSeverity.Error, "HutaoSync_FailedTitle".GetLocalized(), hutaoOperationResult.Message);
				return;
			}
			ShowMessage(InfoBarSeverity.Informational, "HutaoSync_SuccessTitle".GetLocalized(), "HutaoSync_MsgAllDevicesRevoked".GetLocalized());
			RefreshHutaoUiState();
		}
		finally
		{
			SetBusy(busy: false);
		}
	}

	private void OnHutaoSponsorPrimaryActionClick(object sender, RoutedEventArgs e)
	{
		if (_hutaoCloud.IsLoggedIn)
		{
			OnHutaoRefreshUserInfoClick(sender, e);
		}
		else
		{
			SelectHutaoSubTab("HutaoAccount");
		}
	}

	private void OnHutaoOpenSponsorPageClick(object sender, RoutedEventArgs e)
	{
		Launcher.LaunchUriAsync(new Uri("https://afdian.com/item/80d3b9decf9011edb5f452540025c377"));
	}

	private async void OnHutaoRedeemCodeClick(object sender, RoutedEventArgs e)
	{
		if (IsBusy || !EnsureHutaoLoggedInForUiAction())
		{
			return;
		}
		string text = HutaoRedeemCodeBox.Text.Trim();
		if (string.IsNullOrWhiteSpace(text))
		{
			ShowMessage(InfoBarSeverity.Warning, "HutaoSync_HintTitle".GetLocalized(), "HutaoSync_ErrRedeemEmpty".GetLocalized());
			HutaoRedeemCodeBox.Focus(FocusState.Programmatic);
			return;
		}
		SetBusy(busy: true);
		HutaoRedeemButton.IsEnabled = false;
		try
		{
			HutaoOperationResult<string> hutaoOperationResult = await _hutaoCloud.RedeemCodeAsync(text);
			if (!hutaoOperationResult.Ok)
			{
				ShowMessage(InfoBarSeverity.Error, "HutaoSync_FailedTitle".GetLocalized(), hutaoOperationResult.Message);
				return;
			}
			HutaoRedeemCodeBox.Text = string.Empty;
			ShowMessage(InfoBarSeverity.Success, "HutaoSync_SuccessTitle".GetLocalized(), hutaoOperationResult.Message);
			RefreshHutaoUiState();
		}
		finally
		{
			SetBusy(busy: false);
			if (!_closed)
			{
				HutaoRedeemButton.IsEnabled = _hutaoCloud.IsLoggedIn;
			}
		}
	}

	private static string FormatHutaoRoleIdentity(HutaoUserInfo? info)
	{
		if (info == null)
		{
			return "-";
		}
		if (info.IsMaintainer)
		{
			return "HutaoSync_RoleMaintainer".GetLocalized();
		}
		if (info.IsLicensedDeveloper)
		{
			return "HutaoSync_RoleDeveloper".GetLocalized();
		}
		return "HutaoSync_RoleStandard".GetLocalized();
	}

	private static string FormatHutaoGachaPlan(HutaoUserInfo? info)
	{
		if (info == null)
		{
			return "HutaoSync_PlanExpired".GetLocalized();
		}
		if (info.IsMaintainer || info.IsLicensedDeveloper)
		{
			return "HutaoSync_PlanDeveloper".GetLocalized();
		}
		if (info.GachaLogExpireAt.HasValue && info.GachaLogExpireAt.Value > DateTimeOffset.UtcNow)
		{
			return string.Format("HutaoSync_PlanActiveFormat".GetLocalized(), info.GachaLogExpireAt.Value.ToLocalTime().ToString("yyyy-MM-dd HH:mm"));
		}
		return "HutaoSync_PlanExpired".GetLocalized();
	}

	private static string FormatHutaoCdnPlan(HutaoUserInfo? info)
	{
		if (info == null)
		{
			return "HutaoSync_AccelPlanExpired".GetLocalized();
		}
		if (info.IsMaintainer || info.IsLicensedDeveloper)
		{
			return "HutaoSync_PlanDeveloper".GetLocalized();
		}
		if (info.CdnExpireAt.HasValue && info.CdnExpireAt.Value > DateTimeOffset.UtcNow)
		{
			return string.Format("HutaoSync_PlanActiveFormat".GetLocalized(), info.CdnExpireAt.Value.ToLocalTime().ToString("yyyy-MM-dd HH:mm"));
		}
		return "HutaoSync_AccelPlanExpired".GetLocalized();
	}

	private void UpdateHutaoExtraFields(HutaoUserInfo? info)
	{
		_hutaoExtraFields.Clear();
		if (info?.ExtraFields != null)
		{
			foreach (KeyValuePair<string, JsonElement> extraField in info.ExtraFields)
			{
				string value = FormatExtraFieldValue(extraField.Value);
				if (!string.IsNullOrWhiteSpace(value))
				{
					_hutaoExtraFields.Add(new HutaoAccountExtraFieldItem
					{
						Label = extraField.Key,
						Value = value
					});
				}
			}
		}
		if (HutaoExtraFieldsRepeater != null)
		{
			HutaoExtraFieldsRepeater.Visibility = ((_hutaoExtraFields.Count <= 0) ? Visibility.Collapsed : Visibility.Visible);
		}
	}

	private static string FormatExtraFieldValue(JsonElement element)
	{
		switch (element.ValueKind)
		{
		case JsonValueKind.Undefined:
		case JsonValueKind.Null:
			return string.Empty;
		case JsonValueKind.True:
			return bool.TrueString;
		case JsonValueKind.False:
			return bool.FalseString;
		case JsonValueKind.String:
		{
			string text = element.GetString()?.Trim() ?? string.Empty;
			string text2 = FormatHutaoDateString(text);
			if (text2 == null || text2.Length <= 0)
			{
				return text;
			}
			return text2;
		}
		default:
			return element.ToString();
		}
	}

	private static string FormatHutaoDateString(string? raw)
	{
		if (string.IsNullOrWhiteSpace(raw))
		{
			return string.Empty;
		}
		if (DateTimeOffset.TryParse(raw, out var result) && result.Year > 2000)
		{
			return result.ToLocalTime().ToString("yyyy-MM-dd HH:mm");
		}
		return raw.Trim();
	}

	private void InitializeHutaoBridge()
	{
		HutaoAuthModeSelector.ItemsSource = new string[3]
		{
			"HutaoSync_ModeLogin".GetLocalized(),
			"HutaoSync_ModeRegister".GetLocalized(),
			"HutaoSync_ModeReset".GetLocalized()
		};
		HutaoAuthModeSelector.SelectedIndex = 0;
		HutaoGachaEntriesRepeater.ItemsSource = _hutaoGachaEntries;
		FufuUigfUidsRepeater.ItemsSource = _fufuUigfUids;
		FufuChallengeItemsRepeater.ItemsSource = _fufuChallengeItems;
		HutaoExtraFieldsRepeater.ItemsSource = _hutaoExtraFields;
		HutaoDevicesRepeater.ItemsSource = _hutaoDevices;
		HutaoStatsRowsRepeater.ItemsSource = _hutaoStatsRows;
		HutaoStatsUidRanksRepeater.ItemsSource = _hutaoUidRankRows;
		InitializeHutaoPullSaveModeCombo();
		InitializeHutaoStatsSelectors();
		_hutaoOtpTimer = base.DispatcherQueue.CreateTimer();
		_hutaoOtpTimer.Interval = TimeSpan.FromSeconds(1.0);
		_hutaoOtpTimer.Tick += delegate
		{
			UpdateHutaoOtpButton();
		};
		ReloadAccountBoundRoles();
		if (_accountManager != null)
		{
			WeakReferenceMessenger.Default.Register<AccountChangedMessage>(this, delegate
			{
				base.DispatcherQueue.TryEnqueue(HandleAccountRolesUpdated);
			});
			WeakReferenceMessenger.Default.Register<GameRoleChangedMessage>(this, delegate
			{
				base.DispatcherQueue.TryEnqueue(HandleAccountRolesUpdated);
			});
			WeakReferenceMessenger.Default.Register<GameRolesUpdatedMessage>(this, delegate
			{
				base.DispatcherQueue.TryEnqueue(HandleAccountRolesUpdated);
			});
		}
		SelectHutaoSubTab("HutaoAccount");
		_hutaoCloud.SessionChanged += OnHutaoSessionChanged;
		InitializeHutaoSessionAsync();
	}

	private void CleanupHutaoBridge()
	{
		_hutaoOtpTimer?.Stop();
		_hutaoCloud.SessionChanged -= OnHutaoSessionChanged;
		WeakReferenceMessenger.Default.UnregisterAll(this);
	}

	private void HandleAccountRolesUpdated()
	{
		if (!_closed)
		{
			ReloadAccountBoundRoles();
			RefreshHutaoRoleLabels();
			ApplyAllHutaoRoleFilters();
			if (_currentHutaoSubTab == "HutaoStats")
			{
				RefreshHutaoStatisticsAsync(silent: true);
			}
			else
			{
				_hutaoStatsLoaded = false;
			}
		}
	}

	private async Task InitializeHutaoSessionAsync()
	{
		await _hutaoCloud.InitializeAsync();
		if (!_closed)
		{
			_hutaoInitialized = true;
			base.DispatcherQueue.TryEnqueue(RefreshHutaoUiState);
		}
	}

	private void OnHutaoSessionChanged(object? sender, EventArgs e)
	{
		base.DispatcherQueue.TryEnqueue(RefreshHutaoUiState);
	}

	private void SelectHutaoSubTab(string tag)
	{
		_currentHutaoSubTab = (string.IsNullOrWhiteSpace(tag) ? "HutaoAccount" : tag);
		if (HutaoSubTabSelector != null)
		{
			SelectorBarItem selectorBarItem = HutaoSubTabSelector.Items.OfType<SelectorBarItem>().FirstOrDefault((SelectorBarItem i) => string.Equals(i.Tag?.ToString(), _currentHutaoSubTab, StringComparison.Ordinal));
			if (selectorBarItem != null && HutaoSubTabSelector.SelectedItem != selectorBarItem)
			{
				HutaoSubTabSelector.SelectedItem = selectorBarItem;
			}
		}
		UpdateHutaoSubTabVisibility();
	}

	private void OnHutaoSubTabSelectionChanged(SelectorBar sender, SelectorBarSelectionChangedEventArgs args)
	{
		SelectorBarItem selectedItem = sender.SelectedItem;
		if ((object)selectedItem != null && selectedItem.Tag is string currentHutaoSubTab)
		{
			_currentHutaoSubTab = currentHutaoSubTab;
			UpdateHutaoSubTabVisibility();
		}
	}

	private void UpdateHutaoSubTabVisibility()
	{
		if (!(HutaoSubAccountPanel == null) && !(HutaoSubPullPanel == null) && !(HutaoSubPushGachaPanel == null) && !(HutaoSubChallengePanel == null) && !(HutaoSubStatsPanel == null) && !(HutaoSubSponsorPanel == null))
		{
			int num = _currentHutaoSubTab switch
			{
				"HutaoAccount" => 0, 
				"HutaoPull" => 1, 
				"HutaoPushGacha" => 2, 
				"HutaoChallenge" => 3, 
				"HutaoStats" => 4, 
				"HutaoSponsor" => 5, 
				_ => 0, 
			};
			int currentHutaoSubTabIndex = _currentHutaoSubTabIndex;
			_currentHutaoSubTabIndex = num;
			UIElement[] panels = new UIElement[6] { HutaoSubAccountPanel, HutaoSubPullPanel, HutaoSubPushGachaPanel, HutaoSubChallengePanel, HutaoSubStatsPanel, HutaoSubSponsorPanel };
			int direction = ((num != currentHutaoSubTabIndex) ? ((num > currentHutaoSubTabIndex) ? 1 : (-1)) : 0);
			int num2;
			if (_isWindowContentLoaded)
			{
				Grid hutaoTabPanel = HutaoTabPanel;
				num2 = (((object)hutaoTabPanel != null && hutaoTabPanel.Visibility == Visibility.Visible) ? 1 : 0);
			}
			else
			{
				num2 = 0;
			}
			bool animate = (byte)num2 != 0;
			SwitchSlidePanel(SlideChannel.HutaoSubTab, panels, num, direction, HutaoSubTabViewport, animate);
			UpdateHutaoFufuRequiredBanner();
			if (_currentHutaoSubTab == "HutaoPull" && _hutaoCloud.IsLoggedIn && !string.Equals(_hutaoEntriesLoadedForEmail, _hutaoCloud.CurrentEmail, StringComparison.OrdinalIgnoreCase))
			{
				RefreshHutaoGachaEntriesAsync(silent: true);
			}
			else if (_currentHutaoSubTab == "HutaoPushGacha")
			{
				AutoInspectFufuUigfIfNeededAsync();
			}
			else if (_currentHutaoSubTab == "HutaoChallenge")
			{
				AutoInspectFufuChallengeIfNeededAsync();
			}
			else if (ShouldRefreshHutaoStats())
			{
				RefreshHutaoStatisticsAsync(silent: true);
			}
			else if (_currentHutaoSubTab == "HutaoAccount" && _hutaoCloud.IsLoggedIn && !string.Equals(_hutaoDevicesLoadedForEmail, _hutaoCloud.CurrentEmail, StringComparison.OrdinalIgnoreCase))
			{
				RefreshHutaoDevicesAsync(silent: true);
			}
		}
	}

	private void UpdateHutaoFufuRequiredBanner()
	{
		if (!(HutaoFufuRequiredBanner == null))
		{
			bool flag = _cloudSync.IsLoggedIn && !_cloudSync.IsLocked;
			HutaoFufuRequiredBanner.IsOpen = !flag && _currentHutaoSubTab != "HutaoAccount" && _currentHutaoSubTab != "HutaoStats" && _currentHutaoSubTab != "HutaoSponsor";
		}
	}

	private void RefreshHutaoUiState()
	{
		if (_closed || HutaoUnauthPanel == null)
		{
			return;
		}
		bool flag = _cloudSync.IsLoggedIn && !_cloudSync.IsLocked;
		bool isLoggedIn = _hutaoCloud.IsLoggedIn;
		UIElement[] array = new UIElement[2] { HutaoUnauthPanel, HutaoLoggedInPanel };
		int num = (isLoggedIn ? 1 : 0);
		UIElement uIElement = array[num];
		int direction = (isLoggedIn ? 1 : (-1));
		int num2;
		if (_isWindowContentLoaded)
		{
			Grid hutaoTabPanel = HutaoTabPanel;
			if ((object)hutaoTabPanel != null && hutaoTabPanel.Visibility == Visibility.Visible)
			{
				StackPanel hutaoSubAccountPanel = HutaoSubAccountPanel;
				if ((object)hutaoSubAccountPanel != null && hutaoSubAccountPanel.Visibility == Visibility.Visible)
				{
					num2 = ((uIElement.Visibility != Visibility.Visible) ? 1 : 0);
					goto IL_00b1;
				}
			}
		}
		num2 = 0;
		goto IL_00b1;
		IL_00b1:
		bool animate = (byte)num2 != 0;
		SwitchSlidePanel(SlideChannel.HutaoAuth, array, num, direction, HutaoSubTabViewport, animate);
		if (!isLoggedIn)
		{
			if (string.IsNullOrWhiteSpace(HutaoEmailTextBox.Text) && !string.IsNullOrWhiteSpace(_hutaoCloud.CurrentEmail))
			{
				HutaoEmailTextBox.Text = _hutaoCloud.CurrentEmail;
			}
			_allHutaoGachaEntries.Clear();
			_hutaoGachaEntries.Clear();
			_hutaoExtraFields.Clear();
			_hutaoDevices.Clear();
			_hutaoDevicesLoadedForEmail = null;
			_hutaoEntriesLoadedForEmail = null;
			if (HutaoExtraFieldsRepeater != null)
			{
				HutaoExtraFieldsRepeater.Visibility = Visibility.Collapsed;
			}
			if (HutaoSponsorAccountText != null)
			{
				HutaoSponsorAccountText.Text = "CloudSync_AccountHutaoSignedOut".GetLocalized();
				HutaoSponsorGachaText.Text = "-";
				HutaoSponsorCdnText.Text = "-";
				HutaoSponsorActionBtn.Content = "HutaoSync_SponsorGotoLoginBtn".GetLocalized();
				HutaoSponsorSignInHintText.Visibility = Visibility.Visible;
				HutaoRedeemCodeBox.IsEnabled = false;
				HutaoRedeemButton.IsEnabled = false;
			}
			UpdateHutaoRepeaterEmptyStates();
			if (AccountHutaoStatusText != null && AccountHutaoActionButton != null)
			{
				AccountHutaoStatusText.Text = "CloudSync_AccountHutaoSignedOut".GetLocalized();
				AccountHutaoActionButton.Content = "CloudSync_AccountHutaoSignInBtn".GetLocalized();
			}
		}
		else
		{
			HutaoUserInfo currentUserInfo = _hutaoCloud.CurrentUserInfo;
			string text = ((!string.IsNullOrWhiteSpace(currentUserInfo?.UserName)) ? currentUserInfo.UserName : ((!string.IsNullOrWhiteSpace(_hutaoCloud.CurrentEmail)) ? _hutaoCloud.CurrentEmail : "-"));
			string text2 = ((!string.IsNullOrWhiteSpace(currentUserInfo?.NormalizedUserName)) ? currentUserInfo.NormalizedUserName : text);
			HutaoCurrentEmailText.Text = text;
			HutaoNormalizedNameText.Text = text2;
			HutaoAccountRoleText.Text = FormatHutaoRoleIdentity(currentUserInfo);
			HutaoCurrentDeviceIdText.Text = ((!string.IsNullOrWhiteSpace(_hutaoCloud.CurrentDeviceId)) ? _hutaoCloud.CurrentDeviceId : "-");
			if (AccountHutaoStatusText != null && AccountHutaoActionButton != null)
			{
				AccountHutaoStatusText.Text = string.Format("CloudSync_AccountHutaoSignedInFormat".GetLocalized(), text);
				AccountHutaoActionButton.Content = "CloudSync_AccountHutaoManageBtn".GetLocalized();
			}
			string text3 = FormatHutaoGachaPlan(currentUserInfo);
			string text4 = FormatHutaoCdnPlan(currentUserInfo);
			HutaoPlanStatusText.Text = text3;
			HutaoCdnStatusText.Text = text4;
			UpdateHutaoExtraFields(currentUserInfo);
			if (HutaoSponsorAccountText != null)
			{
				HutaoSponsorAccountText.Text = text;
				HutaoSponsorGachaText.Text = text3;
				HutaoSponsorCdnText.Text = text4;
				HutaoSponsorActionBtn.Content = "HutaoSync_RefreshAccountBtn".GetLocalized();
				HutaoSponsorSignInHintText.Visibility = Visibility.Collapsed;
				HutaoRedeemCodeBox.IsEnabled = true;
				HutaoRedeemButton.IsEnabled = !IsBusy;
			}
			if (!string.Equals(_hutaoDevicesLoadedForEmail, _hutaoCloud.CurrentEmail, StringComparison.OrdinalIgnoreCase) && !_hutaoDevicesLoading)
			{
				RefreshHutaoDevicesAsync(silent: true);
			}
			if (_currentHutaoSubTab == "HutaoPull" && !string.Equals(_hutaoEntriesLoadedForEmail, _hutaoCloud.CurrentEmail, StringComparison.OrdinalIgnoreCase) && !_hutaoEntriesLoading)
			{
				RefreshHutaoGachaEntriesAsync(silent: true);
			}
		}
		if (!flag)
		{
			_allFufuUigfUids.Clear();
			_allFufuChallengeItems.Clear();
			_fufuUigfUids.Clear();
			_fufuChallengeItems.Clear();
			_fufuUigfSlots.Clear();
			_fufuChallengeSlots.Clear();
			_lastInspectedUigfSlot = null;
			_lastInspectedChallengeSlot = null;
			SyncHutaoArchivePickers();
		}
		HutaoPullActionButton.IsEnabled = flag && isLoggedIn;
		HutaoPushGachaActionButton.IsEnabled = flag && isLoggedIn;
		HutaoChallengeActionButton.IsEnabled = flag && isLoggedIn;
		UpdateHutaoFufuRequiredBanner();
		UpdateHutaoOtpButton();
		UpdateHutaoRepeaterEmptyStates();
	}

	private async Task RefreshHutaoTabOnSelectAsync()
	{
		ReloadAccountBoundRoles();
		RefreshHutaoUiState();
		if (!_hutaoInitialized)
		{
			await _hutaoCloud.InitializeAsync();
			_hutaoInitialized = true;
			RefreshHutaoUiState();
		}
		if (_hutaoCloud.IsLoggedIn && !string.Equals(_hutaoDevicesLoadedForEmail, _hutaoCloud.CurrentEmail, StringComparison.OrdinalIgnoreCase))
		{
			RefreshHutaoDevicesAsync(silent: true);
		}
		if (_currentHutaoSubTab == "HutaoPull" && _hutaoCloud.IsLoggedIn && !string.Equals(_hutaoEntriesLoadedForEmail, _hutaoCloud.CurrentEmail, StringComparison.OrdinalIgnoreCase))
		{
			RefreshHutaoGachaEntriesAsync(silent: true);
		}
		if (ShouldRefreshHutaoStats())
		{
			RefreshHutaoStatisticsAsync(silent: true);
		}
		if (_cloudSync.IsLoggedIn && !_cloudSync.IsLocked)
		{
			await RefreshFufuArchivePickersForHutaoAsync(silent: true);
			if (_currentHutaoSubTab == "HutaoPushGacha")
			{
				await AutoInspectFufuUigfIfNeededAsync();
			}
			else if (_currentHutaoSubTab == "HutaoChallenge")
			{
				await AutoInspectFufuChallengeIfNeededAsync();
			}
		}
	}

	private void UpdateHutaoRepeaterEmptyStates()
	{
		HutaoGachaEntriesEmptyText.Text = ((!string.IsNullOrWhiteSpace(_selectedRoleUid) && _allHutaoGachaEntries.Count > 0) ? string.Format("HutaoSync_PullFilteredEmptyHintFormat".GetLocalized(), _selectedRoleUid) : "HutaoSync_PullEmptyHint".GetLocalized());
		HutaoGachaEntriesEmptyText.Visibility = ((_hutaoGachaEntries.Count != 0) ? Visibility.Collapsed : Visibility.Visible);
		FufuUigfUidsEmptyText.Text = ((!string.IsNullOrWhiteSpace(_selectedRoleUid) && _allFufuUigfUids.Count > 0) ? string.Format("HutaoSync_PushGachaFilteredEmptyHintFormat".GetLocalized(), _selectedRoleUid) : "HutaoSync_PushGachaEmptyHint".GetLocalized());
		FufuUigfUidsEmptyText.Visibility = ((_fufuUigfUids.Count != 0) ? Visibility.Collapsed : Visibility.Visible);
		FufuChallengeItemsEmptyText.Text = ((!string.IsNullOrWhiteSpace(_selectedRoleUid) && _allFufuChallengeItems.Count > 0) ? string.Format("HutaoSync_ChallengeFilteredEmptyHintFormat".GetLocalized(), _selectedRoleUid) : "HutaoSync_ChallengeInspectEmptyHint".GetLocalized());
		FufuChallengeItemsEmptyText.Visibility = ((_fufuChallengeItems.Count != 0) ? Visibility.Collapsed : Visibility.Visible);
		if (HutaoDevicesEmptyText != null)
		{
			HutaoDevicesEmptyText.Visibility = ((_hutaoDevices.Count != 0) ? Visibility.Collapsed : Visibility.Visible);
		}
	}

	private void SyncHutaoArchivePickers()
	{
		_suppressHutaoSlotComboSync = true;
		try
		{
			string text = HutaoPullExistingSlotCombo.SelectedItem as string;
			string text2 = FufuUigfArchiveComboBox.SelectedItem as string;
			string text3 = FufuChallengeArchiveComboBox.SelectedItem as string;
			HutaoPullExistingSlotCombo.ItemsSource = _fufuUigfSlots.ToList();
			FufuUigfArchiveComboBox.ItemsSource = _fufuUigfSlots.ToList();
			FufuChallengeArchiveComboBox.ItemsSource = _fufuChallengeSlots.ToList();
			if (!string.IsNullOrEmpty(text) && _fufuUigfSlots.Contains(text))
			{
				HutaoPullExistingSlotCombo.SelectedItem = text;
			}
			else if (_fufuUigfSlots.Count > 0)
			{
				string text4 = FindPreferredSlotForRole(_fufuUigfSlots, _selectedRoleUid);
				HutaoPullExistingSlotCombo.SelectedItem = text4 ?? _fufuUigfSlots[0];
			}
			if (!string.IsNullOrEmpty(text2) && _fufuUigfSlots.Contains(text2))
			{
				FufuUigfArchiveComboBox.SelectedItem = text2;
			}
			else if (_fufuUigfSlots.Count > 0)
			{
				string text5 = FindPreferredSlotForRole(_fufuUigfSlots, _selectedRoleUid);
				FufuUigfArchiveComboBox.SelectedItem = text5 ?? _fufuUigfSlots[0];
			}
			if (!string.IsNullOrEmpty(text3) && _fufuChallengeSlots.Contains(text3))
			{
				FufuChallengeArchiveComboBox.SelectedItem = text3;
			}
			else if (_fufuChallengeSlots.Count > 0)
			{
				string text6 = FindPreferredSlotForRole(_fufuChallengeSlots, _selectedRoleUid);
				FufuChallengeArchiveComboBox.SelectedItem = text6 ?? _fufuChallengeSlots[0];
			}
		}
		finally
		{
			_suppressHutaoSlotComboSync = false;
		}
		UpdatePullSaveModeUi();
		ApplyDefaultNewPullSlotName();
		if (_currentHutaoSubTab == "HutaoPushGacha")
		{
			AutoInspectFufuUigfIfNeededAsync();
		}
		else if (_currentHutaoSubTab == "HutaoChallenge")
		{
			AutoInspectFufuChallengeIfNeededAsync();
		}
	}

	private async Task RefreshFufuArchivePickersForHutaoAsync(bool silent)
	{
		if (!_cloudSync.IsLoggedIn || _cloudSync.IsLocked)
		{
			return;
		}
		CloudApiResult<CloudArchiveListData> cloudApiResult = await _cloudSync.ListArchivesAsync("all");
		if (_closed)
		{
			return;
		}
		if (!cloudApiResult.Ok || cloudApiResult.Data == null)
		{
			if (!silent)
			{
				ShowMessage(InfoBarSeverity.Error, "CloudSync_RefreshFailedTitle".GetLocalized(), _cloudSync.FormatFriendlyError(cloudApiResult.Code, cloudApiResult.Message, cloudApiResult.HttpStatusCode));
			}
			return;
		}
		_fufuUigfSlots.Clear();
		_fufuChallengeSlots.Clear();
		foreach (CloudArchiveItem archive in cloudApiResult.Data.Archives)
		{
			if (archive.IsUigf)
			{
				_fufuUigfSlots.Add(archive.Slot);
			}
			else if (archive.IsChallenge)
			{
				_fufuChallengeSlots.Add(archive.Slot);
			}
		}
		_lastInspectedUigfSlot = null;
		_lastInspectedChallengeSlot = null;
		SyncHutaoArchivePickers();
	}

	private void OnHutaoGotoFufuAccountClick(object sender, RoutedEventArgs e)
	{
		SelectTab("Account");
	}

	private void OnAccountGotoHutaoClick(object sender, RoutedEventArgs e)
	{
		SelectHutaoSubTab("HutaoAccount");
		SelectTab("Hutao");
	}

	private bool EnsureFufuReadyForUiAction()
	{
		if (_cloudSync.IsLocked)
		{
			ShowMessage(InfoBarSeverity.Warning, "HutaoSync_HintTitle".GetLocalized(), "CloudSync_ErrLocked".GetLocalized());
			return false;
		}
		if (!_cloudSync.IsLoggedIn)
		{
			ShowMessage(InfoBarSeverity.Warning, "HutaoSync_HintTitle".GetLocalized(), "HutaoSync_ErrFufuLoginRequired".GetLocalized());
			return false;
		}
		return true;
	}

	private bool EnsureHutaoLoggedInForUiAction()
	{
		if (_hutaoCloud.IsLoggedIn)
		{
			return true;
		}
		ShowMessage(InfoBarSeverity.Warning, "HutaoSync_HintTitle".GetLocalized(), "HutaoSync_ErrHutaoLoginRequired".GetLocalized());
		return false;
	}

	private void ReloadAccountBoundRoles()
	{
		_accountRoles.Clear();
		_accountRoles.Add(new AccountBoundRoleOption
		{
			IsAllRolesOption = true,
			Uid = string.Empty,
			DisplayText = "HutaoSync_AllRolesOption".GetLocalized(),
			ShortDisplayText = "HutaoSync_AllRolesOption".GetLocalized()
		});
		if (_accountManager != null)
		{
			AccountEntry activeAcc = _accountManager.GetActiveAccountEntry();
			string text = ((activeAcc != null) ? GameRoleSelection.Current(activeAcc) : null)?.game_uid ?? string.Empty;
			List<AccountEntry> list = (from a in _accountManager.GetAllAccounts()
				orderby activeAcc != null && string.Equals(a.Id, activeAcc.Id, StringComparison.Ordinal) descending
				select a).ToList();
			HashSet<string> hashSet = new HashSet<string>(StringComparer.Ordinal);
			string localized = "HutaoSync_ActiveRoleSuffix".GetLocalized();
			List<AccountBoundRoleOption> list2 = new List<AccountBoundRoleOption>();
			foreach (AccountEntry item in list)
			{
				foreach (GameRoleInfo item2 in GameRoleSelection.Filter(item.GameRoles ?? new List<GameRoleInfo>(), item.ServerType))
				{
					if (!string.IsNullOrWhiteSpace(item2.game_uid) && hashSet.Add(item2.game_uid))
					{
						bool flag = !string.IsNullOrWhiteSpace(text) && string.Equals(item2.game_uid, text, StringComparison.Ordinal);
						string text2 = GameRoleDisplay.BoundRole(item2);
						string displayText = (flag ? (text2 + " (" + localized + ")") : text2);
						list2.Add(new AccountBoundRoleOption
						{
							IsAllRolesOption = false,
							Uid = item2.game_uid,
							Nickname = item2.nickname,
							ServerName = GameRoleDisplay.ServerName(item2.region, item2.region_name),
							Level = item2.level,
							IsActiveRole = flag,
							ShortDisplayText = text2,
							DisplayText = displayText
						});
					}
				}
			}
			foreach (AccountBoundRoleOption item3 in list2.OrderByDescending((AccountBoundRoleOption r) => r.IsActiveRole))
			{
				_accountRoles.Add(item3);
			}
		}
		if (!string.IsNullOrEmpty(_selectedRoleUid) && !_accountRoles.Any((AccountBoundRoleOption r) => string.Equals(r.Uid, _selectedRoleUid, StringComparison.Ordinal)))
		{
			_selectedRoleUid = string.Empty;
		}
		SyncHutaoRoleFilterCombos();
	}

	private void SyncHutaoRoleFilterCombos()
	{
		if (HutaoPullRoleFilterCombo == null || HutaoPushRoleFilterCombo == null || HutaoChallengeRoleFilterCombo == null || HutaoStatsRoleFilterCombo == null)
		{
			return;
		}
		_suppressHutaoRoleSync = true;
		try
		{
			List<AccountBoundRoleOption> list = _accountRoles.ToList();
			int num = list.FindIndex((AccountBoundRoleOption r) => string.Equals(r.Uid, _selectedRoleUid, StringComparison.Ordinal));
			if (num < 0)
			{
				num = 0;
			}
			HutaoPullRoleFilterCombo.ItemsSource = list;
			HutaoPullRoleFilterCombo.SelectedIndex = num;
			HutaoPushRoleFilterCombo.ItemsSource = list;
			HutaoPushRoleFilterCombo.SelectedIndex = num;
			HutaoChallengeRoleFilterCombo.ItemsSource = list;
			HutaoChallengeRoleFilterCombo.SelectedIndex = num;
			HutaoStatsRoleFilterCombo.ItemsSource = list;
			HutaoStatsRoleFilterCombo.SelectedIndex = num;
		}
		finally
		{
			_suppressHutaoRoleSync = false;
		}
	}

	private async void OnHutaoRefreshAccountRolesClick(object sender, RoutedEventArgs e)
	{
		if (IsBusy)
		{
			return;
		}
		SetBusy(busy: true);
		try
		{
			if (_gameRoleService != null)
			{
				await _gameRoleService.RefreshAsync();
			}
			ReloadAccountBoundRoles();
			RefreshHutaoRoleLabels();
			ApplyAllHutaoRoleFilters();
			if (_currentHutaoSubTab == "HutaoStats")
			{
				await RefreshHutaoStatisticsAsync(silent: true);
			}
			int num = Math.Max(0, _accountRoles.Count - 1);
			if (num == 0)
			{
				ShowMessage(InfoBarSeverity.Informational, "HutaoSync_HintTitle".GetLocalized(), "HutaoSync_NoBoundRolesHint".GetLocalized());
			}
			else
			{
				ShowMessage(InfoBarSeverity.Success, "HutaoSync_SuccessTitle".GetLocalized(), string.Format("HutaoSync_MsgRolesRefreshedFormat".GetLocalized(), num));
			}
		}
		catch
		{
			ShowMessage(InfoBarSeverity.Error, "HutaoSync_FailedTitle".GetLocalized(), "HutaoSync_ErrGeneric".GetLocalized());
		}
		finally
		{
			SetBusy(busy: false);
		}
	}

	private void OnHutaoPullRoleFilterChanged(object sender, SelectionChangedEventArgs e)
	{
		if (_suppressHutaoRoleSync)
		{
			return;
		}
		_selectedRoleUid = (HutaoPullRoleFilterCombo.SelectedItem as AccountBoundRoleOption)?.Uid ?? string.Empty;
		SyncHutaoRoleFilterCombos();
		ApplyAllHutaoRoleFilters();
		if (!string.IsNullOrWhiteSpace(_selectedRoleUid))
		{
			string text = FindPreferredSlotForRole(_fufuUigfSlots, _selectedRoleUid);
			if (!string.IsNullOrWhiteSpace(text))
			{
				HutaoPullExistingSlotCombo.SelectedItem = text;
			}
		}
		ApplyDefaultNewPullSlotName();
	}

	private void OnHutaoPushRoleFilterChanged(object sender, SelectionChangedEventArgs e)
	{
		if (_suppressHutaoRoleSync)
		{
			return;
		}
		_selectedRoleUid = (HutaoPushRoleFilterCombo.SelectedItem as AccountBoundRoleOption)?.Uid ?? string.Empty;
		SyncHutaoRoleFilterCombos();
		if (!string.IsNullOrWhiteSpace(_selectedRoleUid))
		{
			string text = FindPreferredSlotForRole(_fufuUigfSlots, _selectedRoleUid);
			if (!string.IsNullOrWhiteSpace(text) && !string.Equals(FufuUigfArchiveComboBox.SelectedItem as string, text, StringComparison.Ordinal))
			{
				FufuUigfArchiveComboBox.SelectedItem = text;
				return;
			}
		}
		ApplyAllHutaoRoleFilters();
	}

	private void OnHutaoChallengeRoleFilterChanged(object sender, SelectionChangedEventArgs e)
	{
		if (_suppressHutaoRoleSync)
		{
			return;
		}
		_selectedRoleUid = (HutaoChallengeRoleFilterCombo.SelectedItem as AccountBoundRoleOption)?.Uid ?? string.Empty;
		SyncHutaoRoleFilterCombos();
		if (!string.IsNullOrWhiteSpace(_selectedRoleUid))
		{
			string text = FindPreferredSlotForRole(_fufuChallengeSlots, _selectedRoleUid);
			if (!string.IsNullOrWhiteSpace(text) && !string.Equals(FufuChallengeArchiveComboBox.SelectedItem as string, text, StringComparison.Ordinal))
			{
				FufuChallengeArchiveComboBox.SelectedItem = text;
				return;
			}
		}
		ApplyAllHutaoRoleFilters();
	}

	private void RefreshHutaoRoleLabels()
	{
		foreach (HutaoGachaEntrySelectionItem allHutaoGachaEntry in _allHutaoGachaEntries)
		{
			allHutaoGachaEntry.RoleTitle = ResolveUidDisplayTitle(allHutaoGachaEntry.Uid);
		}
		foreach (FufuCloudUigfUidItem allFufuUigfUid in _allFufuUigfUids)
		{
			allFufuUigfUid.RoleTitle = ResolveUidDisplayTitle(allFufuUigfUid.Uid);
		}
		foreach (FufuCloudChallengeItem allFufuChallengeItem in _allFufuChallengeItems)
		{
			allFufuChallengeItem.RoleDisplayName = ResolveUidDisplayTitle(allFufuChallengeItem.Uid);
		}
	}

	private string ResolveUidDisplayTitle(string uid)
	{
		if (string.IsNullOrWhiteSpace(uid))
		{
			return string.Empty;
		}
		AccountBoundRoleOption accountBoundRoleOption = _accountRoles.FirstOrDefault((AccountBoundRoleOption r) => !r.IsAllRolesOption && string.Equals(r.Uid, uid, StringComparison.Ordinal));
		if (accountBoundRoleOption == null)
		{
			return GameRoleDisplay.Archive(uid);
		}
		return accountBoundRoleOption.ShortDisplayText;
	}

	private void ApplyAllHutaoRoleFilters()
	{
		ApplyHutaoGachaRoleFilter();
		ApplyFufuUigfRoleFilter();
		ApplyFufuChallengeRoleFilter();
	}

	private void ApplyHutaoGachaRoleFilter()
	{
		_hutaoGachaEntries.Clear();
		IEnumerable<HutaoGachaEntrySelectionItem> enumerable;
		if (!string.IsNullOrWhiteSpace(_selectedRoleUid))
		{
			enumerable = _allHutaoGachaEntries.Where((HutaoGachaEntrySelectionItem x) => string.Equals(x.Uid, _selectedRoleUid, StringComparison.Ordinal));
		}
		else
		{
			IEnumerable<HutaoGachaEntrySelectionItem> allHutaoGachaEntries = _allHutaoGachaEntries;
			enumerable = allHutaoGachaEntries;
		}
		foreach (HutaoGachaEntrySelectionItem item in enumerable)
		{
			item.RoleTitle = ResolveUidDisplayTitle(item.Uid);
			if (!string.IsNullOrWhiteSpace(_selectedRoleUid))
			{
				item.IsSelected = true;
			}
			_hutaoGachaEntries.Add(item);
		}
		UpdateHutaoRepeaterEmptyStates();
	}

	private void ApplyFufuUigfRoleFilter()
	{
		_fufuUigfUids.Clear();
		IEnumerable<FufuCloudUigfUidItem> enumerable;
		if (!string.IsNullOrWhiteSpace(_selectedRoleUid))
		{
			enumerable = _allFufuUigfUids.Where((FufuCloudUigfUidItem x) => string.Equals(x.Uid, _selectedRoleUid, StringComparison.Ordinal));
		}
		else
		{
			IEnumerable<FufuCloudUigfUidItem> allFufuUigfUids = _allFufuUigfUids;
			enumerable = allFufuUigfUids;
		}
		foreach (FufuCloudUigfUidItem item in enumerable)
		{
			item.RoleTitle = ResolveUidDisplayTitle(item.Uid);
			if (!string.IsNullOrWhiteSpace(_selectedRoleUid))
			{
				item.IsSelected = true;
			}
			_fufuUigfUids.Add(item);
		}
		UpdateHutaoRepeaterEmptyStates();
	}

	private void ApplyFufuChallengeRoleFilter()
	{
		_fufuChallengeItems.Clear();
		IEnumerable<FufuCloudChallengeItem> enumerable;
		if (!string.IsNullOrWhiteSpace(_selectedRoleUid))
		{
			enumerable = _allFufuChallengeItems.Where((FufuCloudChallengeItem x) => string.Equals(x.Uid, _selectedRoleUid, StringComparison.Ordinal));
		}
		else
		{
			IEnumerable<FufuCloudChallengeItem> allFufuChallengeItems = _allFufuChallengeItems;
			enumerable = allFufuChallengeItems;
		}
		foreach (FufuCloudChallengeItem item in enumerable)
		{
			item.RoleDisplayName = ResolveUidDisplayTitle(item.Uid);
			_fufuChallengeItems.Add(item);
		}
		UpdateHutaoRepeaterEmptyStates();
	}

	private static string? FindPreferredSlotForRole(IReadOnlyList<string> slots, string uid)
	{
		if (slots.Count == 0 || string.IsNullOrWhiteSpace(uid))
		{
			return null;
		}
		string text = slots.FirstOrDefault((string s) => string.Equals(s, "uid_" + uid, StringComparison.OrdinalIgnoreCase));
		if (text != null)
		{
			return text;
		}
		string text2 = slots.FirstOrDefault((string s) => string.Equals(s, uid, StringComparison.OrdinalIgnoreCase));
		if (text2 != null)
		{
			return text2;
		}
		return slots.FirstOrDefault((string s) => s.Contains(uid, StringComparison.OrdinalIgnoreCase));
	}

	private void InitializeHutaoStatsSelectors()
	{
		if (HutaoStatsPeriodCombo == null || HutaoStatsCategoryCombo == null || HutaoStatsFloorCombo == null)
		{
			return;
		}
		_suppressHutaoStatsFilterSync = true;
		try
		{
			HutaoStatsPeriodCombo.Items.Clear();
			HutaoStatsPeriodCombo.Items.Add(new ComboBoxItem
			{
				Tag = "current",
				Content = "HutaoSync_StatsPeriodCurrent".GetLocalized()
			});
			HutaoStatsPeriodCombo.Items.Add(new ComboBoxItem
			{
				Tag = "last",
				Content = "HutaoSync_StatsPeriodLast".GetLocalized()
			});
			HutaoStatsPeriodCombo.SelectedIndex = 0;
			HutaoStatsCategoryCombo.Items.Clear();
			HutaoStatsCategoryCombo.Items.Add(new ComboBoxItem
			{
				Tag = "Util",
				Content = "HutaoSync_StatsCatUtil".GetLocalized()
			});
			HutaoStatsCategoryCombo.Items.Add(new ComboBoxItem
			{
				Tag = "Attend",
				Content = "HutaoSync_StatsCatAttend".GetLocalized()
			});
			HutaoStatsCategoryCombo.Items.Add(new ComboBoxItem
			{
				Tag = "Hold",
				Content = "HutaoSync_StatsCatHold".GetLocalized()
			});
			HutaoStatsCategoryCombo.Items.Add(new ComboBoxItem
			{
				Tag = "Team",
				Content = "HutaoSync_StatsCatTeam".GetLocalized()
			});
			HutaoStatsCategoryCombo.Items.Add(new ComboBoxItem
			{
				Tag = "Theater",
				Content = "HutaoSync_StatsCatTheater".GetLocalized()
			});
			HutaoStatsCategoryCombo.SelectedIndex = 0;
			HutaoStatsFloorCombo.Items.Clear();
			int[] array = new int[4] { 12, 11, 10, 9 };
			for (int i = 0; i < array.Length; i++)
			{
				int num = array[i];
				HutaoStatsFloorCombo.Items.Add(new ComboBoxItem
				{
					Tag = num.ToString(CultureInfo.InvariantCulture),
					Content = string.Format("HutaoSync_StatsFloorFormat".GetLocalized(), num)
				});
			}
			HutaoStatsFloorCombo.SelectedIndex = 0;
		}
		finally
		{
			_suppressHutaoStatsFilterSync = false;
		}
	}

	private async void OnHutaoStatsRefreshClick(object sender, RoutedEventArgs e)
	{
		if (!IsBusy)
		{
			await RefreshHutaoStatisticsAsync(silent: false);
		}
	}

	private async void OnHutaoStatsRoleChanged(object sender, SelectionChangedEventArgs e)
	{
		if (!_suppressHutaoRoleSync && !_suppressHutaoStatsFilterSync)
		{
			_selectedRoleUid = (HutaoStatsRoleFilterCombo.SelectedItem as AccountBoundRoleOption)?.Uid ?? string.Empty;
			SyncHutaoRoleFilterCombos();
			ApplyAllHutaoRoleFilters();
			if (_currentHutaoSubTab == "HutaoStats")
			{
				await RefreshHutaoStatisticsAsync(silent: true);
			}
		}
	}

	private async void OnHutaoStatsPeriodChanged(object sender, SelectionChangedEventArgs e)
	{
		if (!_suppressHutaoStatsFilterSync)
		{
			string a = (HutaoStatsPeriodCombo.SelectedItem as ComboBoxItem)?.Tag?.ToString();
			_hutaoStatsLastPeriod = string.Equals(a, "last", StringComparison.Ordinal);
			await RefreshHutaoStatisticsAsync(silent: true);
		}
	}

	private void OnHutaoStatsCategoryChanged(object sender, SelectionChangedEventArgs e)
	{
		if (_suppressHutaoStatsFilterSync)
		{
			return;
		}
		_hutaoStatsCategory = (HutaoStatsCategoryCombo.SelectedItem as ComboBoxItem)?.Tag?.ToString() ?? "Util";
		if (HutaoStatsFloorCombo != null)
		{
			bool flag;
			switch (_hutaoStatsCategory)
			{
			case "Util":
			case "Attend":
			case "Team":
				flag = true;
				break;
			default:
				flag = false;
				break;
			}
			bool flag2 = flag;
			HutaoStatsFloorCombo.Visibility = ((!flag2) ? Visibility.Collapsed : Visibility.Visible);
		}
		RenderHutaoStatisticsView();
	}

	private void OnHutaoStatsFloorChanged(object sender, SelectionChangedEventArgs e)
	{
		if (!_suppressHutaoStatsFilterSync)
		{
			if (int.TryParse((HutaoStatsFloorCombo.SelectedItem as ComboBoxItem)?.Tag?.ToString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
			{
				_hutaoStatsFloor = result;
			}
			RenderHutaoStatisticsView();
		}
	}

	private async Task RefreshHutaoStatisticsAsync(bool silent)
	{
		if (_closed)
		{
			return;
		}
		long version = ++_hutaoStatsRequestVersion;
		_hutaoStatsLoading = true;
		if (HutaoStatsRefreshButton != null)
		{
			HutaoStatsRefreshButton.IsEnabled = false;
		}
		if (_hutaoStatsRows.Count == 0 && HutaoStatsEmptyText != null)
		{
			HutaoStatsEmptyText.Text = "HutaoSync_StatsLoadingHint".GetLocalized();
			HutaoStatsEmptyText.Visibility = Visibility.Visible;
		}
		string roleFilterSnapshot = _selectedRoleUid;
		List<string> hutaoStatsTargetUids = GetHutaoStatsTargetUids(roleFilterSnapshot);
		try
		{
			HutaoOperationResult<HutaoStatisticsBundle> hutaoOperationResult = await _hutaoCloud.GetHutaoStatisticsBundleAsync(_hutaoStatsLastPeriod, hutaoStatsTargetUids);
			if (_closed || version != _hutaoStatsRequestVersion)
			{
				return;
			}
			if (!hutaoOperationResult.Ok || hutaoOperationResult.Data == null)
			{
				if (!silent)
				{
					ShowMessage(InfoBarSeverity.Error, "HutaoSync_FailedTitle".GetLocalized(), hutaoOperationResult.Message);
				}
				RenderHutaoStatisticsView();
				return;
			}
			_hutaoStatsLoaded = true;
			_hutaoStatsLoadedForRoleUid = roleFilterSnapshot;
			_hutaoStatsBundle = hutaoOperationResult.Data;
			RenderHutaoStatisticsView();
			if (!silent)
			{
				ShowMessage(InfoBarSeverity.Success, "HutaoSync_SuccessTitle".GetLocalized(), "HutaoSync_StatsMsgRefreshed".GetLocalized());
			}
		}
		finally
		{
			if (version == _hutaoStatsRequestVersion)
			{
				_hutaoStatsLoading = false;
				if (HutaoStatsRefreshButton != null)
				{
					HutaoStatsRefreshButton.IsEnabled = true;
				}
			}
		}
	}

	private void RenderHutaoStatisticsView()
	{
		if (HutaoStatsOverviewScheduleText == null || HutaoStatsRowsRepeater == null)
		{
			return;
		}
		HutaoStatisticsBundle hutaoStatsBundle = _hutaoStatsBundle;
		if (hutaoStatsBundle == null)
		{
			HutaoStatsOverviewScheduleText.Text = "-";
			HutaoStatsOverviewRecordsText.Text = "-";
			HutaoStatsOverviewFullStarText.Text = "-";
			HutaoStatsOverviewAvgText.Text = "-";
			HutaoStatsOverviewTheaterText.Text = "-";
			HutaoStatsOverviewUpdatedText.Text = "-";
			RenderHutaoUidRankSection(null);
			_hutaoStatsRows.Clear();
			HutaoStatsEmptyText.Text = "HutaoSync_StatsEmptyHint".GetLocalized();
			HutaoStatsEmptyText.Visibility = Visibility.Visible;
			return;
		}
		HutaoAbyssOverview overview = hutaoStatsBundle.Overview;
		if (overview != null)
		{
			HutaoStatsOverviewScheduleText.Text = ((overview.ScheduleId > 0) ? string.Format("HutaoSync_ScheduleFallbackFormat".GetLocalized(), overview.ScheduleId) : "-");
			HutaoStatsOverviewRecordsText.Text = overview.RecordTotal.ToString("N0");
			HutaoStatsOverviewFullStarText.Text = string.Format("HutaoSync_StatsFullStarSummaryFormat".GetLocalized(), overview.SpiralAbyssFullStar.ToString("N0"), overview.SpiralAbyssTotal.ToString("N0"), overview.SpiralAbyssPassed.ToString("N0"));
			HutaoStatsOverviewAvgText.Text = ((overview.SpiralAbyssTotal > 0) ? string.Format("HutaoSync_StatsAvgSummaryFormat".GetLocalized(), (double)overview.SpiralAbyssStarTotal / (double)overview.SpiralAbyssTotal, (double)overview.SpiralAbyssBattleTotal / (double)overview.SpiralAbyssTotal) : "-");
			HutaoStatsOverviewUpdatedText.Text = ((overview.Timestamp > 0) ? ((overview.Timestamp > 10000000000L) ? DateTimeOffset.FromUnixTimeMilliseconds(overview.Timestamp) : DateTimeOffset.FromUnixTimeSeconds(overview.Timestamp)).ToLocalTime().ToString("yyyy-MM-dd HH:mm") : "-");
		}
		else
		{
			HutaoStatsOverviewScheduleText.Text = "-";
			HutaoStatsOverviewRecordsText.Text = "-";
			HutaoStatsOverviewFullStarText.Text = "-";
			HutaoStatsOverviewAvgText.Text = "-";
			HutaoStatsOverviewUpdatedText.Text = "-";
		}
		HutaoStatsOverviewTheaterText.Text = ((hutaoStatsBundle.RoleCombat != null) ? string.Format("HutaoSync_StatsRoleCombatSummaryFormat".GetLocalized(), hutaoStatsBundle.RoleCombat.ScheduleId, hutaoStatsBundle.RoleCombat.RecordTotal.ToString("N0")) : "-");
		RenderHutaoUidRankSection(hutaoStatsBundle);
		object obj = _hutaoStatsCategory switch
		{
			"Attend" => hutaoStatsBundle.AttendanceByFloor.GetValueOrDefault(_hutaoStatsFloor) ?? new List<HutaoRankDisplayItem>(), 
			"Hold" => hutaoStatsBundle.HoldingRates, 
			"Team" => hutaoStatsBundle.TeamsByFloor.GetValueOrDefault(_hutaoStatsFloor) ?? new List<HutaoRankDisplayItem>(), 
			"Theater" => hutaoStatsBundle.RoleCombatRates, 
			_ => hutaoStatsBundle.UtilizationByFloor.GetValueOrDefault(_hutaoStatsFloor) ?? new List<HutaoRankDisplayItem>(), 
		};
		_hutaoStatsRows.Clear();
		foreach (HutaoRankDisplayItem item in (IEnumerable<HutaoRankDisplayItem>)obj)
		{
			_hutaoStatsRows.Add(item);
		}
		HutaoStatsEmptyText.Text = "HutaoSync_StatsEmptyHint".GetLocalized();
		HutaoStatsEmptyText.Visibility = ((_hutaoStatsRows.Count != 0) ? Visibility.Collapsed : Visibility.Visible);
	}

	private bool ShouldRefreshHutaoStats()
	{
		if (_currentHutaoSubTab == "HutaoStats" && !_hutaoStatsLoading)
		{
			if (_hutaoStatsLoaded)
			{
				return !string.Equals(_hutaoStatsLoadedForRoleUid, _selectedRoleUid, StringComparison.Ordinal);
			}
			return true;
		}
		return false;
	}

	private List<string> GetHutaoStatsTargetUids(string roleFilterUid)
	{
		if (!string.IsNullOrWhiteSpace(roleFilterUid))
		{
			int num = 1;
			List<string> list = new List<string>(num);
			CollectionsMarshal.SetCount(list, num);
			CollectionsMarshal.AsSpan(list)[0] = roleFilterUid.Trim();
			return list;
		}
		return (from r in _accountRoles
			where !r.IsAllRolesOption && !string.IsNullOrWhiteSpace(r.Uid)
			select r.Uid.Trim() into u
			where !string.IsNullOrEmpty(u)
			select u).Distinct<string>(StringComparer.Ordinal).ToList();
	}

	private void RenderHutaoUidRankSection(HutaoStatisticsBundle? bundle)
	{
		if (HutaoStatsUidRanksRepeater == null || HutaoStatsUidRankEmptyText == null)
		{
			return;
		}
		_hutaoUidRankRows.Clear();
		if (bundle == null)
		{
			HutaoStatsUidRanksRepeater.Visibility = Visibility.Collapsed;
			HutaoStatsUidRankEmptyText.Text = "HutaoSync_StatsUidRankEmptyHint".GetLocalized();
			HutaoStatsUidRankEmptyText.Visibility = Visibility.Visible;
			return;
		}
		if (bundle.IsLastPeriod)
		{
			HutaoStatsUidRanksRepeater.Visibility = Visibility.Collapsed;
			HutaoStatsUidRankEmptyText.Text = "HutaoSync_StatsUidRankLastPeriodHint".GetLocalized();
			HutaoStatsUidRankEmptyText.Visibility = Visibility.Visible;
			return;
		}
		if (bundle.UidRanks.Count == 0)
		{
			HutaoStatsUidRanksRepeater.Visibility = Visibility.Collapsed;
			HutaoStatsUidRankEmptyText.Text = "HutaoSync_StatsUidRankEmptyHint".GetLocalized();
			HutaoStatsUidRankEmptyText.Visibility = Visibility.Visible;
			return;
		}
		string localized = "HutaoSync_StatsUidDamageLabel".GetLocalized();
		string localized2 = "HutaoSync_StatsUidTakeDamageLabel".GetLocalized();
		string localized3 = "HutaoSync_StatsUidNoRecordHint".GetLocalized();
		foreach (HutaoUidRankItem uidRank in bundle.UidRanks)
		{
			HutaoRecordRankData rank = uidRank.Rank;
			bool hasRankData = rank != null && (rank.Damage != null || rank.TakeDamage != null);
			_hutaoUidRankRows.Add(new HutaoUidRankDisplayItem
			{
				RoleTitle = FormatUidRankRoleTitle(uidRank.Uid),
				DamageLabel = localized,
				DamageText = FormatUidRankMetric(rank?.Damage, uidRank.DamageAvatarName),
				TakeDamageLabel = localized2,
				TakeDamageText = FormatUidRankMetric(rank?.TakeDamage, uidRank.TakeDamageAvatarName),
				HasRankData = hasRankData,
				NoRecordHintText = localized3
			});
		}
		HutaoStatsUidRanksRepeater.Visibility = Visibility.Visible;
		HutaoStatsUidRankEmptyText.Visibility = Visibility.Collapsed;
	}

	private string FormatUidRankRoleTitle(string uid)
	{
		AccountBoundRoleOption accountBoundRoleOption = _accountRoles.FirstOrDefault((AccountBoundRoleOption r) => !r.IsAllRolesOption && string.Equals(r.Uid, uid, StringComparison.Ordinal));
		if (accountBoundRoleOption == null)
		{
			return GameRoleDisplay.Archive(uid);
		}
		return accountBoundRoleOption.DisplayText;
	}

	private static string FormatUidRankMetric(HutaoRankValue? rankValue, string avatarName)
	{
		if (rankValue == null)
		{
			return "-";
		}
		return avatarName + " · " + string.Format("HutaoSync_StatsUidRankMetricFormat".GetLocalized(), rankValue.Value.ToString("N0"), $"{rankValue.Rate * 100.0:0.0}%", $"{rankValue.RateOnAvatar * 100.0:0.0}%");
	}

	private void OnHutaoPullSaveModeChanged(object sender, SelectionChangedEventArgs e)
	{
		if (!_suppressHutaoSaveModeSync)
		{
			UpdatePullSaveModeUi();
		}
	}

	private void OnHutaoPullExistingSlotChanged(object sender, SelectionChangedEventArgs e)
	{
	}

	private void OnHutaoToggleSelectAllPullClick(object sender, RoutedEventArgs e)
	{
		if (_hutaoGachaEntries.Count == 0)
		{
			return;
		}
		bool isSelected = _hutaoGachaEntries.Any((HutaoGachaEntrySelectionItem x) => !x.IsSelected);
		foreach (HutaoGachaEntrySelectionItem hutaoGachaEntry in _hutaoGachaEntries)
		{
			hutaoGachaEntry.IsSelected = isSelected;
		}
	}

	private async void OnHutaoLoadEntriesClick(object sender, RoutedEventArgs e)
	{
		if (IsBusy || !EnsureHutaoLoggedInForUiAction())
		{
			return;
		}
		SetBusy(busy: true);
		try
		{
			await RefreshHutaoGachaEntriesAsync(silent: false);
		}
		finally
		{
			SetBusy(busy: false);
		}
	}

	private async Task<bool> RefreshHutaoGachaEntriesAsync(bool silent)
	{
		if (_closed || !_hutaoCloud.IsLoggedIn || _hutaoEntriesLoading)
		{
			return false;
		}
		_hutaoEntriesLoading = true;
		try
		{
			HutaoOperationResult<List<HutaoGachaEntry>> hutaoOperationResult = await _hutaoCloud.GetGachaEntriesAsync();
			if (_closed)
			{
				return false;
			}
			if (!hutaoOperationResult.Ok)
			{
				if (!silent)
				{
					ShowMessage(InfoBarSeverity.Error, "HutaoSync_FailedTitle".GetLocalized(), hutaoOperationResult.Message);
				}
				return false;
			}
			_hutaoEntriesLoadedForEmail = _hutaoCloud.CurrentEmail;
			_allHutaoGachaEntries.Clear();
			foreach (HutaoGachaEntry item in (hutaoOperationResult.Data ?? new List<HutaoGachaEntry>()).OrderBy<HutaoGachaEntry, string>((HutaoGachaEntry x) => x.Uid, StringComparer.Ordinal))
			{
				_allHutaoGachaEntries.Add(new HutaoGachaEntrySelectionItem
				{
					Uid = item.Uid,
					ItemCount = item.ItemCount,
					Excluded = item.Excluded,
					IsSelected = true,
					RoleTitle = ResolveUidDisplayTitle(item.Uid)
				});
			}
			ApplyHutaoGachaRoleFilter();
			if (!silent)
			{
				ShowMessage(InfoBarSeverity.Success, "HutaoSync_SuccessTitle".GetLocalized(), string.Format("HutaoSync_MsgEntriesLoadedFormat".GetLocalized(), _allHutaoGachaEntries.Count));
			}
			return true;
		}
		finally
		{
			_hutaoEntriesLoading = false;
		}
	}

	private async void OnHutaoDeleteGachaUidClick(object sender, RoutedEventArgs e)
	{
		if (IsBusy || !(sender is FrameworkElement { Tag: var tag }))
		{
			return;
		}
		string uid = tag as string;
		if (uid == null || string.IsNullOrWhiteSpace(uid) || await new ContentDialog
		{
			Title = "HutaoSync_ConfirmDeleteUidTitle".GetLocalized(),
			Content = string.Format("HutaoSync_ConfirmDeleteUidMsgFormat".GetLocalized(), uid),
			PrimaryButtonText = "CloudSync_DeleteConfirmBtn".GetLocalized(),
			CloseButtonText = "CloudSync_CancelBtn".GetLocalized(),
			DefaultButton = ContentDialogButton.Close,
			XamlRoot = RootGrid.XamlRoot
		}.ShowAsync() != ContentDialogResult.Primary)
		{
			return;
		}
		SetBusy(busy: true);
		try
		{
			HutaoOperationResult<int> hutaoOperationResult = await _hutaoCloud.DeleteGachaUidAsync(uid);
			if (!hutaoOperationResult.Ok)
			{
				ShowMessage(InfoBarSeverity.Error, "HutaoSync_FailedTitle".GetLocalized(), hutaoOperationResult.Message);
				return;
			}
			_allHutaoGachaEntries.RemoveAll((HutaoGachaEntrySelectionItem x) => string.Equals(x.Uid, uid, StringComparison.Ordinal));
			HutaoGachaEntrySelectionItem hutaoGachaEntrySelectionItem = _hutaoGachaEntries.FirstOrDefault((HutaoGachaEntrySelectionItem x) => string.Equals(x.Uid, uid, StringComparison.Ordinal));
			if (hutaoGachaEntrySelectionItem != null)
			{
				_hutaoGachaEntries.Remove(hutaoGachaEntrySelectionItem);
			}
			UpdateHutaoRepeaterEmptyStates();
			ShowMessage(InfoBarSeverity.Success, "HutaoSync_SuccessTitle".GetLocalized(), string.Format("HutaoSync_MsgDeleteUidSuccessFormat".GetLocalized(), uid, hutaoOperationResult.Data));
		}
		finally
		{
			SetBusy(busy: false);
		}
	}

	private async void OnHutaoPullToFufuClick(object sender, RoutedEventArgs e)
	{
		if (IsBusy || !EnsureFufuReadyForUiAction() || !EnsureHutaoLoggedInForUiAction())
		{
			return;
		}
		if (_allHutaoGachaEntries.Count == 0)
		{
			SetBusy(busy: true);
			try
			{
				if (!(await RefreshHutaoGachaEntriesAsync(silent: false)))
				{
					return;
				}
			}
			finally
			{
				SetBusy(busy: false);
			}
			if (_allHutaoGachaEntries.Count == 0)
			{
				ShowMessage(InfoBarSeverity.Warning, "HutaoSync_HintTitle".GetLocalized(), "HutaoSync_ErrNoHutaoGachaData".GetLocalized());
				return;
			}
		}
		List<string> selectedUids = (from x in _hutaoGachaEntries
			where x.IsSelected && !string.IsNullOrWhiteSpace(x.Uid)
			select x.Uid).ToList();
		if (selectedUids.Count == 0)
		{
			ShowMessage(InfoBarSeverity.Warning, "HutaoSync_HintTitle".GetLocalized(), "HutaoSync_ErrSelectUidFirst".GetLocalized());
			return;
		}
		string targetSlot;
		bool mergeExistingFufuArchive;
		bool overwriteExisting;
		if ((HutaoPullSaveModeCombo.SelectedItem as ComboBoxItem)?.Tag?.ToString() == "existing")
		{
			if (!(HutaoPullExistingSlotCombo.SelectedItem is string text) || string.IsNullOrWhiteSpace(text))
			{
				ShowMessage(InfoBarSeverity.Warning, "HutaoSync_HintTitle".GetLocalized(), "HutaoSync_ErrSelectFufuArchive".GetLocalized());
				return;
			}
			targetSlot = text.Trim();
			mergeExistingFufuArchive = HutaoMergeExistingCheckBox.IsChecked == true;
			overwriteExisting = true;
		}
		else
		{
			targetSlot = HutaoPullTargetSlotBox.Text.Trim();
			if (!_cloudSync.IsValidSlotName(targetSlot))
			{
				ShowMessage(InfoBarSeverity.Warning, "HutaoSync_HintTitle".GetLocalized(), "CloudSync_ErrInvalidSlot".GetLocalized());
				HutaoPullTargetSlotBox.Focus(FocusState.Programmatic);
				return;
			}
			if (_fufuUigfSlots.Contains<string>(targetSlot, StringComparer.OrdinalIgnoreCase))
			{
				switch (await new ContentDialog
				{
					Title = "HutaoSync_PullConflictTitle".GetLocalized(),
					Content = string.Format("HutaoSync_PullConflictMsgFormat".GetLocalized(), targetSlot),
					PrimaryButtonText = "HutaoSync_PullConflictMergeBtn".GetLocalized(),
					SecondaryButtonText = "HutaoSync_PullConflictOverwriteBtn".GetLocalized(),
					CloseButtonText = "HutaoSync_PullConflictCancelBtn".GetLocalized(),
					DefaultButton = ContentDialogButton.Primary,
					XamlRoot = RootGrid.XamlRoot
				}.ShowAsync())
				{
				case ContentDialogResult.Primary:
					mergeExistingFufuArchive = true;
					overwriteExisting = true;
					break;
				case ContentDialogResult.Secondary:
					mergeExistingFufuArchive = false;
					overwriteExisting = true;
					break;
				default:
					return;
				}
			}
			else
			{
				mergeExistingFufuArchive = false;
				overwriteExisting = false;
			}
		}
		SetBusy(busy: true);
		try
		{
			HutaoOperationResult<HutaoBridgeTransferSummary> hutaoOperationResult = await _hutaoCloud.PullGachaToFufuCloudAsync(selectedUids, targetSlot, mergeExistingFufuArchive, overwriteExisting);
			if (!hutaoOperationResult.Ok)
			{
				ShowMessage(InfoBarSeverity.Error, "HutaoSync_FailedTitle".GetLocalized(), hutaoOperationResult.Message);
				return;
			}
			ShowMessage(InfoBarSeverity.Success, "HutaoSync_SuccessTitle".GetLocalized(), hutaoOperationResult.Message);
			await RefreshFufuArchivePickersForHutaoAsync(silent: true);
		}
		finally
		{
			SetBusy(busy: false);
		}
	}

	private async void OnHutaoRefreshFufuArchivesClick(object sender, RoutedEventArgs e)
	{
		if (IsBusy || !EnsureFufuReadyForUiAction())
		{
			return;
		}
		SetBusy(busy: true);
		try
		{
			await RefreshFufuArchivePickersForHutaoAsync(silent: false);
		}
		finally
		{
			SetBusy(busy: false);
		}
	}

	private async void OnHutaoPushUigfArchiveSelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (!_suppressHutaoSlotComboSync && FufuUigfArchiveComboBox.SelectedItem is string text && !string.IsNullOrWhiteSpace(text))
		{
			await InspectFufuUigfSlotAsync(text, silent: true);
		}
	}

	private async void OnHutaoInspectFufuUigfClick(object sender, RoutedEventArgs e)
	{
		if (IsBusy || !EnsureFufuReadyForUiAction())
		{
			return;
		}
		if (!(FufuUigfArchiveComboBox.SelectedItem is string text) || string.IsNullOrWhiteSpace(text))
		{
			ShowMessage(InfoBarSeverity.Warning, "HutaoSync_HintTitle".GetLocalized(), "HutaoSync_ErrSelectFufuArchive".GetLocalized());
			return;
		}
		SetBusy(busy: true);
		try
		{
			await InspectFufuUigfSlotAsync(text, silent: false);
		}
		finally
		{
			SetBusy(busy: false);
		}
	}

	private async void OnHutaoPushGachaToHutaoClick(object sender, RoutedEventArgs e)
	{
		if (IsBusy || !EnsureFufuReadyForUiAction() || !EnsureHutaoLoggedInForUiAction())
		{
			return;
		}
		object selectedItem = FufuUigfArchiveComboBox.SelectedItem;
		if (!(selectedItem is string slot) || string.IsNullOrWhiteSpace(slot))
		{
			ShowMessage(InfoBarSeverity.Warning, "HutaoSync_HintTitle".GetLocalized(), "HutaoSync_ErrSelectFufuArchive".GetLocalized());
			return;
		}
		if (_allFufuUigfUids.Count == 0 || !string.Equals(_lastInspectedUigfSlot, slot, StringComparison.Ordinal))
		{
			SetBusy(busy: true);
			try
			{
				await InspectFufuUigfSlotAsync(slot, silent: false);
			}
			finally
			{
				SetBusy(busy: false);
			}
		}
		List<string> list = (from x in _fufuUigfUids
			where x.IsSelected && !string.IsNullOrWhiteSpace(x.Uid)
			select x.Uid).ToList();
		if (list.Count == 0)
		{
			ShowMessage(InfoBarSeverity.Warning, "HutaoSync_HintTitle".GetLocalized(), "HutaoSync_ErrSelectUidFirst".GetLocalized());
			return;
		}
		SetBusy(busy: true);
		try
		{
			HutaoOperationResult<HutaoBridgeTransferSummary> hutaoOperationResult = await _hutaoCloud.PushFufuCloudGachaToHutaoAsync(slot, list);
			if (!hutaoOperationResult.Ok)
			{
				ShowMessage(InfoBarSeverity.Error, "HutaoSync_FailedTitle".GetLocalized(), hutaoOperationResult.Message);
			}
			else
			{
				ShowMessage(InfoBarSeverity.Success, "HutaoSync_SuccessTitle".GetLocalized(), hutaoOperationResult.Message);
			}
		}
		finally
		{
			SetBusy(busy: false);
		}
	}

	private async void OnHutaoChallengeArchiveSelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (!_suppressHutaoSlotComboSync && FufuChallengeArchiveComboBox.SelectedItem is string text && !string.IsNullOrWhiteSpace(text))
		{
			await InspectFufuChallengeSlotAsync(text, silent: true);
		}
	}

	private async void OnHutaoInspectFufuChallengeClick(object sender, RoutedEventArgs e)
	{
		if (IsBusy || !EnsureFufuReadyForUiAction())
		{
			return;
		}
		if (!(FufuChallengeArchiveComboBox.SelectedItem is string text) || string.IsNullOrWhiteSpace(text))
		{
			ShowMessage(InfoBarSeverity.Warning, "HutaoSync_HintTitle".GetLocalized(), "HutaoSync_ErrSelectFufuArchive".GetLocalized());
			return;
		}
		SetBusy(busy: true);
		try
		{
			await InspectFufuChallengeSlotAsync(text, silent: false);
		}
		finally
		{
			SetBusy(busy: false);
		}
	}

	private async void OnHutaoPushChallengeToHutaoClick(object sender, RoutedEventArgs e)
	{
		if (IsBusy || !EnsureFufuReadyForUiAction() || !EnsureHutaoLoggedInForUiAction())
		{
			return;
		}
		object selectedItem = FufuChallengeArchiveComboBox.SelectedItem;
		if (!(selectedItem is string slot) || string.IsNullOrWhiteSpace(slot))
		{
			ShowMessage(InfoBarSeverity.Warning, "HutaoSync_HintTitle".GetLocalized(), "HutaoSync_ErrSelectFufuArchive".GetLocalized());
			return;
		}
		if (_allFufuChallengeItems.Count == 0 || !string.Equals(_lastInspectedChallengeSlot, slot, StringComparison.Ordinal))
		{
			SetBusy(busy: true);
			try
			{
				await InspectFufuChallengeSlotAsync(slot, silent: false);
			}
			finally
			{
				SetBusy(busy: false);
			}
		}
		List<FufuCloudChallengeItem> list = _fufuChallengeItems.Where((FufuCloudChallengeItem x) => x.IsSelected).ToList();
		if (list.Count == 0)
		{
			ShowMessage(InfoBarSeverity.Warning, "HutaoSync_HintTitle".GetLocalized(), "HutaoSync_ErrSelectChallengeFirst".GetLocalized());
			return;
		}
		SetBusy(busy: true);
		try
		{
			HutaoOperationResult<HutaoChallengeUploadSummary> hutaoOperationResult = await _hutaoCloud.PushFufuCloudChallengeToHutaoAsync(slot, list);
			if (!hutaoOperationResult.Ok)
			{
				ShowMessage(InfoBarSeverity.Error, "HutaoSync_FailedTitle".GetLocalized(), hutaoOperationResult.Message);
				return;
			}
			ShowMessage(InfoBarSeverity.Success, "HutaoSync_SuccessTitle".GetLocalized(), hutaoOperationResult.Message);
			RefreshHutaoUiState();
		}
		finally
		{
			SetBusy(busy: false);
		}
	}

	private async Task AutoInspectFufuUigfIfNeededAsync()
	{
		if (!_closed && _cloudSync.IsLoggedIn && !_cloudSync.IsLocked && FufuUigfArchiveComboBox.SelectedItem is string text && !string.IsNullOrWhiteSpace(text) && (!string.Equals(text, _lastInspectedUigfSlot, StringComparison.Ordinal) || _allFufuUigfUids.Count <= 0))
		{
			await InspectFufuUigfSlotAsync(text, silent: true);
		}
	}

	private async Task InspectFufuUigfSlotAsync(string slot, bool silent)
	{
		long version = ++_uigfInspectVersion;
		if (!string.Equals(_lastInspectedUigfSlot, slot, StringComparison.Ordinal))
		{
			_allFufuUigfUids.Clear();
			ApplyFufuUigfRoleFilter();
		}
		HutaoOperationResult<List<FufuCloudUigfUidItem>> hutaoOperationResult = await _hutaoCloud.InspectFufuCloudUigfAsync(slot);
		if (_closed || version != _uigfInspectVersion || !string.Equals(FufuUigfArchiveComboBox.SelectedItem as string, slot, StringComparison.Ordinal))
		{
			return;
		}
		if (!hutaoOperationResult.Ok)
		{
			if (!silent)
			{
				ShowMessage(InfoBarSeverity.Error, "HutaoSync_FailedTitle".GetLocalized(), hutaoOperationResult.Message);
			}
			return;
		}
		_lastInspectedUigfSlot = slot;
		_allFufuUigfUids.Clear();
		foreach (FufuCloudUigfUidItem item in hutaoOperationResult.Data ?? new List<FufuCloudUigfUidItem>())
		{
			item.RoleTitle = ResolveUidDisplayTitle(item.Uid);
			item.IsSelected = true;
			_allFufuUigfUids.Add(item);
		}
		ApplyFufuUigfRoleFilter();
		if (!silent)
		{
			ShowMessage(InfoBarSeverity.Success, "HutaoSync_SuccessTitle".GetLocalized(), string.Format("HutaoSync_MsgFufuUigfLoadedFormat".GetLocalized(), _allFufuUigfUids.Count));
		}
	}

	private async Task AutoInspectFufuChallengeIfNeededAsync()
	{
		if (!_closed && _cloudSync.IsLoggedIn && !_cloudSync.IsLocked && FufuChallengeArchiveComboBox.SelectedItem is string text && !string.IsNullOrWhiteSpace(text) && (!string.Equals(text, _lastInspectedChallengeSlot, StringComparison.Ordinal) || _allFufuChallengeItems.Count <= 0))
		{
			await InspectFufuChallengeSlotAsync(text, silent: true);
		}
	}

	private async Task InspectFufuChallengeSlotAsync(string slot, bool silent)
	{
		long version = ++_challengeInspectVersion;
		if (!string.Equals(_lastInspectedChallengeSlot, slot, StringComparison.Ordinal))
		{
			_allFufuChallengeItems.Clear();
			ApplyFufuChallengeRoleFilter();
		}
		HutaoOperationResult<List<FufuCloudChallengeItem>> hutaoOperationResult = await _hutaoCloud.InspectFufuCloudChallengeAsync(slot);
		if (_closed || version != _challengeInspectVersion || !string.Equals(FufuChallengeArchiveComboBox.SelectedItem as string, slot, StringComparison.Ordinal))
		{
			return;
		}
		if (!hutaoOperationResult.Ok)
		{
			if (!silent)
			{
				ShowMessage(InfoBarSeverity.Error, "HutaoSync_FailedTitle".GetLocalized(), hutaoOperationResult.Message);
			}
			return;
		}
		_lastInspectedChallengeSlot = slot;
		_allFufuChallengeItems.Clear();
		foreach (FufuCloudChallengeItem item in hutaoOperationResult.Data ?? new List<FufuCloudChallengeItem>())
		{
			item.RoleDisplayName = ResolveUidDisplayTitle(item.Uid);
			_allFufuChallengeItems.Add(item);
		}
		ApplyFufuChallengeRoleFilter();
		if (!silent)
		{
			ShowMessage(InfoBarSeverity.Success, "HutaoSync_SuccessTitle".GetLocalized(), string.Format("HutaoSync_MsgFufuChallengeLoadedFormat".GetLocalized(), _allFufuChallengeItems.Count));
		}
	}

	private void InitializeHutaoPullSaveModeCombo()
	{
		if (!(HutaoPullSaveModeCombo == null))
		{
			_suppressHutaoSaveModeSync = true;
			try
			{
				HutaoPullSaveModeCombo.Items.Clear();
				HutaoPullSaveModeCombo.Items.Add(new ComboBoxItem
				{
					Tag = "new",
					Content = "HutaoSync_PullSaveModeNew".GetLocalized()
				});
				HutaoPullSaveModeCombo.Items.Add(new ComboBoxItem
				{
					Tag = "existing",
					Content = "HutaoSync_PullSaveModeExisting".GetLocalized()
				});
				HutaoPullSaveModeCombo.SelectedIndex = 0;
			}
			finally
			{
				_suppressHutaoSaveModeSync = false;
			}
			UpdatePullSaveModeUi();
		}
	}

	private void UpdatePullSaveModeUi()
	{
		if (HutaoPullSaveModeCombo == null || HutaoPullNewSlotPanel == null || HutaoPullExistingSlotPanel == null)
		{
			return;
		}
		bool flag = _fufuUigfSlots.Count > 0;
		if (HutaoPullSaveModeCombo.Items.Count > 1 && HutaoPullSaveModeCombo.Items[1] is ComboBoxItem comboBoxItem)
		{
			comboBoxItem.IsEnabled = flag;
		}
		if (!flag && HutaoPullSaveModeCombo.SelectedIndex != 0)
		{
			_suppressHutaoSaveModeSync = true;
			try
			{
				HutaoPullSaveModeCombo.SelectedIndex = 0;
			}
			finally
			{
				_suppressHutaoSaveModeSync = false;
			}
		}
		bool flag2 = flag && (HutaoPullSaveModeCombo.SelectedItem as ComboBoxItem)?.Tag?.ToString() == "existing";
		HutaoPullNewSlotPanel.Visibility = (flag2 ? Visibility.Collapsed : Visibility.Visible);
		HutaoPullExistingSlotPanel.Visibility = ((!flag2) ? Visibility.Collapsed : Visibility.Visible);
		if (HutaoMergeExistingCheckBox != null)
		{
			HutaoMergeExistingCheckBox.Visibility = ((!flag2) ? Visibility.Collapsed : Visibility.Visible);
		}
		if (HutaoPullNoExistingHintText != null)
		{
			HutaoPullNoExistingHintText.Visibility = ((flag2 || flag) ? Visibility.Collapsed : Visibility.Visible);
		}
	}

	private void ApplyDefaultNewPullSlotName()
	{
		if (HutaoPullTargetSlotBox == null)
		{
			return;
		}
		string text = HutaoPullTargetSlotBox.Text.Trim();
		if (!string.IsNullOrWhiteSpace(text) && !string.Equals(text, "hutao_gacha", StringComparison.Ordinal) && !text.StartsWith("hutao_gacha_", StringComparison.OrdinalIgnoreCase) && !text.StartsWith("uid_", StringComparison.OrdinalIgnoreCase))
		{
			return;
		}
		string text2 = ((!string.IsNullOrWhiteSpace(_selectedRoleUid)) ? ("uid_" + _selectedRoleUid) : "hutao_gacha");
		if (!_fufuUigfSlots.Contains<string>(text2, StringComparer.OrdinalIgnoreCase))
		{
			HutaoPullTargetSlotBox.Text = text2;
			return;
		}
		for (int i = 1; i <= 999; i++)
		{
			string text3 = $"{text2}_{i}";
			if (!_fufuUigfSlots.Contains<string>(text3, StringComparer.OrdinalIgnoreCase))
			{
				HutaoPullTargetSlotBox.Text = text3;
				break;
			}
		}
	}

	private async void OnRefreshQuotaClick(object sender, RoutedEventArgs e)
	{
		await RefreshQuotaInternalAsync(silent: false);
	}

	private async Task RefreshQuotaInternalAsync(bool silent)
	{
		if (!_cloudSync.IsLoggedIn)
		{
			RefreshAccountUiState();
			return;
		}
		SetBusy(busy: true);
		try
		{
			CloudApiResult<CloudQuotaData> cloudApiResult = await _cloudSync.GetQuotaAsync();
			if (!cloudApiResult.Ok || cloudApiResult.Data == null)
			{
				if (!silent)
				{
					ShowMessage(cloudApiResult.IsAccountLocked ? InfoBarSeverity.Warning : InfoBarSeverity.Error, "CloudSync_QuotaFailedTitle".GetLocalized(), _cloudSync.FormatFriendlyError(cloudApiResult.Code, cloudApiResult.Message, cloudApiResult.HttpStatusCode));
				}
				RefreshAccountUiState();
			}
			else
			{
				ApplyQuotaToUi(cloudApiResult.Data);
			}
		}
		finally
		{
			SetBusy(busy: false);
		}
	}

	private void ApplyQuotaToUi(CloudQuotaData q)
	{
		QuotaNotReadyHintText.Visibility = Visibility.Collapsed;
		QuotaDetailsPanel.Visibility = Visibility.Visible;
		string arg = ((q.ResetsAt > 0) ? DateTimeOffset.FromUnixTimeMilliseconds(q.ResetsAt).ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss") : "-");
		QuotaResetInfoText.Text = string.Format("CloudSync_QuotaResetInfo".GetLocalized(), q.UtcDate, arg);
		QuotaStorageValueText.Text = string.Format("CloudSync_QuotaStorageValue".GetLocalized(), CloudArchiveItem.FormatBytes(q.Storage.R2Bytes.Used), CloudArchiveItem.FormatBytes(q.Storage.R2Bytes.Limit), CloudArchiveItem.FormatBytes(q.Storage.R2Bytes.Remaining));
		QuotaStorageBar.Value = CalcPercent(q.Storage.R2Bytes.Used, q.Storage.R2Bytes.Limit);
		QuotaFilesValueText.Text = string.Format("CloudSync_QuotaFilesValue".GetLocalized(), q.Storage.Files.Used, q.Storage.Files.Limit, q.Storage.Files.Remaining);
		QuotaFilesBar.Value = CalcPercent(q.Storage.Files.Used, q.Storage.Files.Limit);
		string localized = "CloudSync_QuotaUsedRemaining".GetLocalized();
		QuotaOpsValueText.Text = string.Format(localized, q.Daily.Ops.Used, q.Daily.Ops.Limit, q.Daily.Ops.Remaining);
		QuotaOpsBar.Value = CalcPercent(q.Daily.Ops.Used, q.Daily.Ops.Limit);
		QuotaUploadsValueText.Text = string.Format(localized, q.Daily.Uploads.Used, q.Daily.Uploads.Limit, q.Daily.Uploads.Remaining);
		QuotaUploadsBar.Value = CalcPercent(q.Daily.Uploads.Used, q.Daily.Uploads.Limit);
		QuotaDeletesValueText.Text = string.Format(localized, q.Daily.Deletes.Used, q.Daily.Deletes.Limit, q.Daily.Deletes.Remaining);
		QuotaDeletesBar.Value = CalcPercent(q.Daily.Deletes.Used, q.Daily.Deletes.Limit);
		if (q.Upgrade.Active)
		{
			string arg2 = CloudArchiveItem.FormatIsoTimestamp(q.Upgrade.ExpiresAt);
			CloudQuotaLimits expandedBy = q.Upgrade.ExpandedBy;
			string arg3 = ((expandedBy == null) ? string.Empty : string.Format("CloudSync_UpgradeDeltaFormat".GetLocalized(), CloudArchiveItem.FormatBytes(expandedBy.MaxUserR2Bytes), expandedBy.MaxUserFiles, expandedBy.UserDailyMaxUploads, expandedBy.UserDailyMaxDeletes, expandedBy.UserDailyMaxOps));
			UpgradeStatusText.Text = string.Format("CloudSync_UpgradeActiveFormat".GetLocalized(), arg2, arg3);
			UpgradeStatusText.Foreground = (Brush)Application.Current.Resources["SystemFillColorSuccessBrush"];
		}
		else
		{
			UpgradeStatusText.Text = "CloudSync_UpgradeInactive".GetLocalized();
			UpgradeStatusText.Foreground = (Brush)Application.Current.Resources["TextFillColorSecondaryBrush"];
		}
	}

	private async void OnActivateCodeClick(object sender, RoutedEventArgs e)
	{
		if (IsBusy)
		{
			return;
		}
		if (!_cloudSync.IsLoggedIn)
		{
			ShowMessage(InfoBarSeverity.Warning, "CloudSync_HintTitle".GetLocalized(), "CloudSync_MsgLoginRequiredFirst".GetLocalized());
			return;
		}
		string text = ActivationCodeTextBox.Text.Trim();
		if (string.IsNullOrWhiteSpace(text))
		{
			ShowMessage(InfoBarSeverity.Warning, "CloudSync_HintTitle".GetLocalized(), "CloudSync_ActivatePromptEmpty".GetLocalized());
			return;
		}
		SetBusy(busy: true);
		try
		{
			CloudApiResult<CloudActivationResultData> cloudApiResult = await _cloudSync.ActivateCodeAsync(text);
			if (cloudApiResult.Ok)
			{
				ActivationCodeTextBox.Text = string.Empty;
				ShowMessage(InfoBarSeverity.Success, "CloudSync_MsgActivateSuccess".GetLocalized(), "CloudSync_MsgActivateSuccessDetail".GetLocalized());
				await RefreshQuotaInternalAsync(silent: true);
			}
			else
			{
				ShowMessage(InfoBarSeverity.Error, "CloudSync_ActivateFailedTitle".GetLocalized(), _cloudSync.FormatFriendlyError(cloudApiResult.Code, cloudApiResult.Message, cloudApiResult.HttpStatusCode));
			}
		}
		finally
		{
			SetBusy(busy: false);
		}
	}

	private static double CalcPercent(long used, long limit)
	{
		if (limit <= 0)
		{
			return 0.0;
		}
		return Math.Clamp((double)used / (double)limit * 100.0, 0.0, 100.0);
	}

	private static CloudSyncWindow GetOrCreateWindow(string? initialTabTag = null)
	{
		if (_current != null)
		{
			_current.SelectTab(initialTabTag);
			return _current;
		}
		CloudSyncWindow cloudSyncWindow = new CloudSyncWindow();
		cloudSyncWindow.Closed += delegate
		{
			_current = null;
		};
		_current = cloudSyncWindow;
		if (!string.IsNullOrWhiteSpace(initialTabTag))
		{
			cloudSyncWindow.SelectTab(initialTabTag);
		}
		return cloudSyncWindow;
	}

	public static void ShowOrActivate(string? initialTabTag = null)
	{
		App.MessageBox(IntPtr.Zero, "本地版不连接芙芙云服务。请在对应页面导出本地记录。", "芙芙启动器 · 本地版", 64u);
	}

	public CloudSyncWindow()
		: this(App.GetService<ICloudSyncService>(), App.GetService<IHutaoCloudService>(), TryGetService<AccountManager>(), TryGetService<GameRoleService>())
	{
	}

	internal CloudSyncWindow(ICloudSyncService cloudSync)
		: this(cloudSync, App.GetService<IHutaoCloudService>(), TryGetService<AccountManager>(), TryGetService<GameRoleService>())
	{
	}

	internal CloudSyncWindow(ICloudSyncService cloudSync, IHutaoCloudService hutaoCloud, AccountManager? accountManager = null, GameRoleService? gameRoleService = null)
	{
		_cloudSync = cloudSync;
		_hutaoCloud = hutaoCloud;
		_accountManager = accountManager ?? TryGetService<AccountManager>();
		_gameRoleService = gameRoleService ?? TryGetService<GameRoleService>();
		InitializeComponent();
		RootGrid.Loaded += OnRootGridLoaded;
		_authOtpTimer = base.DispatcherQueue.CreateTimer();
		_authOtpTimer.Interval = TimeSpan.FromSeconds(1.0);
		_authOtpTimer.Tick += delegate
		{
			UpdateAuthOtpButton();
		};
		EmailTextBox.TextChanged += delegate
		{
			ResetAuthOtpFeedback();
		};
		base.Activated += delegate(object _, WindowActivatedEventArgs args)
		{
			if (args.WindowActivationState == WindowActivationState.Deactivated)
			{
				MaskAuthPasswords();
			}
		};
		AuthModeSelector.ItemsSource = new string[3]
		{
			"CloudSync_ModeLogin".GetLocalized(),
			"CloudSync_ModeRegister".GetLocalized(),
			"CloudSync_ModeReset".GetLocalized()
		};
		AuthModeSelector.SelectedIndex = 0;
		ArchivesRepeater.ItemsSource = _archives;
		base.ExtendsContentIntoTitleBar = true;
		SetTitleBar(AppTitleBar);
		ConfigureWindow();
		ApplyThemeAndTitleBar();
		ApplyWindowBackdrop();
		_cloudSync.SessionChanged += OnSessionChanged;
		base.Closed += delegate
		{
			_closed = true;
			_authOtpTimer.Stop();
			_cloudSync.SessionChanged -= OnSessionChanged;
			StopAllSlideTransitions();
			CleanupHutaoBridge();
		};
		InitializeHutaoBridge();
		EmailTextBox.Text = _cloudSync.CurrentEmail;
		RefreshAccountUiState();
		if (_cloudSync.IsLoggedIn)
		{
			InitializeLoggedInStateAsync();
		}
	}

	public void SelectTab(string? tabTag)
	{
		if (string.IsNullOrWhiteSpace(tabTag))
		{
			return;
		}
		foreach (NavigationViewItem item in MainNavView.MenuItems.OfType<NavigationViewItem>())
		{
			if (string.Equals(item.Tag?.ToString(), tabTag, StringComparison.OrdinalIgnoreCase))
			{
				MainNavView.SelectedItem = item;
				break;
			}
		}
	}

	private void ConfigureWindow()
	{
		try
		{
			AppWindow appWindow = base.AppWindow;
			if (appWindow == null)
			{
				return;
			}
			string text = System.IO.Path.Combine(AppContext.BaseDirectory, "Assets", "WindowIcon.ico");
			if (File.Exists(text))
			{
				appWindow.SetIcon(text);
			}
			int num = 1360;
			int num2 = 768;
			bool flag = false;
			if (App.MainWindow is MainWindow { IsAgreementShowing: false } mainWindow && mainWindow.AppWindow?.Presenter is OverlappedPresenter overlappedPresenter)
			{
				if (overlappedPresenter.State == OverlappedPresenterState.Maximized)
				{
					flag = true;
				}
				else if (overlappedPresenter.State == OverlappedPresenterState.Restored && mainWindow.Width >= 900.0 && mainWindow.Height >= 580.0)
				{
					num = (int)Math.Round(mainWindow.Width);
					num2 = (int)Math.Round(mainWindow.Height);
				}
			}
			WindowManagerHelper.ResizeWithDpi(appWindow, this, num, num2);
			WindowManagerHelper.CenterWindowOnScreen(appWindow, num, num2);
			double scaleFactor = WindowManagerHelper.GetScaleFactor(this);
			if (appWindow.Presenter is OverlappedPresenter overlappedPresenter2)
			{
				overlappedPresenter2.PreferredMinimumWidth = (int)Math.Round(1000.0 * scaleFactor);
				overlappedPresenter2.PreferredMinimumHeight = (int)Math.Round(620.0 * scaleFactor);
				if (flag)
				{
					overlappedPresenter2.Maximize();
				}
			}
		}
		catch (Exception)
		{
		}
	}

	private void ApplyThemeAndTitleBar()
	{
		try
		{
			ElementTheme theme = App.GetService<IThemeSelectorService>().Theme;
			RootGrid.RequestedTheme = theme;
			bool flag = theme switch
			{
				ElementTheme.Default => Application.Current.RequestedTheme == ApplicationTheme.Dark, 
				ElementTheme.Dark => true, 
				_ => false, 
			};
			AppWindowTitleBar appWindowTitleBar = base.AppWindow?.TitleBar;
			if (!(appWindowTitleBar == null))
			{
				appWindowTitleBar.BackgroundColor = Colors.Transparent;
				appWindowTitleBar.ButtonBackgroundColor = Colors.Transparent;
				appWindowTitleBar.ButtonInactiveBackgroundColor = Colors.Transparent;
				appWindowTitleBar.ButtonForegroundColor = (flag ? Colors.White : Colors.Black);
				appWindowTitleBar.ButtonInactiveForegroundColor = (flag ? Colors.White : Colors.Black);
				appWindowTitleBar.ButtonHoverForegroundColor = (flag ? Colors.White : Colors.Black);
				appWindowTitleBar.ButtonHoverBackgroundColor = (flag ? Color.FromArgb(51, byte.MaxValue, byte.MaxValue, byte.MaxValue) : Color.FromArgb(51, 0, 0, 0));
				appWindowTitleBar.ButtonPressedBackgroundColor = (flag ? Color.FromArgb(102, byte.MaxValue, byte.MaxValue, byte.MaxValue) : Color.FromArgb(102, 0, 0, 0));
			}
		}
		catch (Exception)
		{
		}
	}

	private void ApplyWindowBackdrop()
	{
		try
		{
			if (MicaController.IsSupported())
			{
				base.SystemBackdrop = new MicaBackdrop();
				return;
			}
		}
		catch (Exception)
		{
		}
		try
		{
			base.SystemBackdrop = new DesktopAcrylicBackdrop();
		}
		catch (Exception)
		{
			bool flag = RootGrid.RequestedTheme == ElementTheme.Dark || (RootGrid.RequestedTheme == ElementTheme.Default && Application.Current.RequestedTheme == ApplicationTheme.Dark);
			RootGrid.Background = new SolidColorBrush(flag ? Color.FromArgb(byte.MaxValue, 32, 32, 32) : Color.FromArgb(byte.MaxValue, 243, 243, 243));
		}
	}

	private void OnSessionChanged(object? sender, EventArgs e)
	{
		base.DispatcherQueue.TryEnqueue(RefreshAccountUiState);
	}

	private async Task InitializeLoggedInStateAsync()
	{
		SetBusy(busy: true);
		try
		{
			if (await _cloudSync.EnsureAuthenticatedAsync())
			{
				await _cloudSync.GetAccountStatusAsync();
				RefreshAccountUiState();
				if (!_cloudSync.IsLocked)
				{
					await RefreshQuotaInternalAsync(silent: true);
					await RefreshArchivesInternalAsync(silent: true);
				}
			}
			else if (!string.IsNullOrWhiteSpace(_cloudSync.LastStartupMessage))
			{
				ShowMessage(InfoBarSeverity.Warning, "CloudSync_SessionExpiredTitle".GetLocalized(), _cloudSync.LastStartupMessage);
			}
		}
		finally
		{
			SetBusy(busy: false);
		}
	}

	private void OnNavSelectionChanged(NavigationView sender, NavigationViewSelectionChangedEventArgs args)
	{
		if (AccountTabPanel == null || QuotaTabPanel == null || ArchivesTabPanel == null || HutaoTabPanel == null || !(args.SelectedItem is NavigationViewItem { Tag: string tag }))
		{
			return;
		}
		int num = tag switch
		{
			"Account" => 0, 
			"Quota" => 1, 
			"Archives" => 2, 
			"Hutao" => 3, 
			_ => -1, 
		};
		if (num < 0)
		{
			return;
		}
		int currentMainTabIndex = _currentMainTabIndex;
		int direction = ((num >= currentMainTabIndex) ? 1 : (-1));
		_currentMainTabIndex = num;
		if (tag != "Account")
		{
			MaskAuthPasswords();
		}
		if (num != currentMainTabIndex)
		{
			ContentScrollViewer?.ChangeView(null, 0.0, null, disableAnimation: true);
		}
		UIElement[] panels = new UIElement[4] { AccountTabPanel, QuotaTabPanel, ArchivesTabPanel, HutaoTabPanel };
		bool animate = _isWindowContentLoaded && num != currentMainTabIndex;
		SwitchSlidePanel(SlideChannel.MainTab, panels, num, direction, ContentViewport, animate);
		if (_cloudSync.IsLocked && tag != "Account")
		{
			ShowMessage(InfoBarSeverity.Warning, "CloudSync_LockedBannerTitle".GetLocalized(), "CloudSync_LockedBannerDetail".GetLocalized());
		}
		if (tag == "Hutao")
		{
			RefreshHutaoTabOnSelectAsync();
		}
		else if (_cloudSync.IsLoggedIn && !_cloudSync.IsLocked)
		{
			if (tag == "Quota")
			{
				RefreshQuotaInternalAsync(silent: false);
			}
			else if (tag == "Archives")
			{
				RefreshArchivesInternalAsync(silent: false);
			}
		}
	}

	private void OnRootGridLoaded(object sender, RoutedEventArgs e)
	{
		RootGrid.Loaded -= OnRootGridLoaded;
		_isWindowContentLoaded = true;
	}

	private void OnViewportSizeChanged(object sender, SizeChangedEventArgs e)
	{
		if (sender is UIElement uIElement && e.NewSize.Width > 0.0 && e.NewSize.Height > 0.0)
		{
			uIElement.Clip = new RectangleGeometry
			{
				Rect = new Rect(0.0, 0.0, e.NewSize.Width, e.NewSize.Height)
			};
		}
	}

	private void SwitchSlidePanel(SlideChannel channel, IReadOnlyList<UIElement> panels, int targetIndex, int direction, FrameworkElement? viewport, bool animate)
	{
		if (panels.Count == 0 || targetIndex < 0 || targetIndex >= panels.Count)
		{
			return;
		}
		if (_slideStoryboards.Remove(channel, out Storyboard value))
		{
			value.Stop();
		}
		for (int i = 0; i < panels.Count; i++)
		{
			if (i != targetIndex)
			{
				UIElement uIElement = panels[i];
				uIElement.Visibility = Visibility.Collapsed;
				uIElement.Opacity = 1.0;
				EnsureSlideTranslate(uIElement).X = 0.0;
			}
		}
		UIElement targetPanel = panels[targetIndex];
		TranslateTransform targetTranslate = EnsureSlideTranslate(targetPanel);
		if (!animate || _closed)
		{
			targetPanel.Visibility = Visibility.Visible;
			targetPanel.Opacity = 1.0;
			targetTranslate.X = 0.0;
			return;
		}
		double num = (((object)viewport != null && viewport.ActualWidth > 0.0) ? viewport.ActualWidth : 640.0);
		int num2 = ((direction >= 0) ? 1 : (-1));
		double num3 = Math.Min(100.0, Math.Max(num * 0.28, 72.0)) * (double)num2;
		targetPanel.Visibility = Visibility.Visible;
		targetPanel.Opacity = 0.0;
		targetTranslate.X = num3;
		TimeSpan duration = TimeSpan.FromMilliseconds(280.0);
		TimeSpan duration2 = TimeSpan.FromMilliseconds(200.0);
		ExponentialEase easing = new ExponentialEase
		{
			Exponent = 5.0,
			EasingMode = EasingMode.EaseOut
		};
		CubicEase easing2 = new CubicEase
		{
			EasingMode = EasingMode.EaseOut
		};
		Storyboard storyboard = new Storyboard();
		storyboard.Children.Add(CreateSlideDoubleAnimation(targetTranslate, "X", num3, 0.0, duration, easing));
		storyboard.Children.Add(CreateSlideDoubleAnimation(targetPanel, "Opacity", 0.0, 1.0, duration2, easing2));
		_slideStoryboards[channel] = storyboard;
		storyboard.Completed += delegate
		{
			if (_slideStoryboards.TryGetValue(channel, out Storyboard value2) && (object)value2 == storyboard)
			{
				_slideStoryboards.Remove(channel);
				storyboard.Stop();
				if (!_closed)
				{
					targetPanel.Opacity = 1.0;
					targetTranslate.X = 0.0;
				}
			}
		};
		storyboard.Begin();
	}

	private void StopAllSlideTransitions()
	{
		Storyboard[] array = _slideStoryboards.Values.ToArray();
		for (int i = 0; i < array.Length; i++)
		{
			array[i].Stop();
		}
		_slideStoryboards.Clear();
	}

	private static TranslateTransform EnsureSlideTranslate(UIElement target)
	{
		if (target.RenderTransform is TranslateTransform result)
		{
			return result;
		}
		return (TranslateTransform)(target.RenderTransform = new TranslateTransform());
	}

	private static DoubleAnimation CreateSlideDoubleAnimation(DependencyObject target, string propertyPath, double from, double to, TimeSpan duration, EasingFunctionBase? easing)
	{
		DoubleAnimation obj = new DoubleAnimation
		{
			From = from,
			To = to,
			Duration = new Duration(duration),
			EasingFunction = easing,
			EnableDependentAnimation = true
		};
		Storyboard.SetTarget(obj, target);
		Storyboard.SetTargetProperty(obj, propertyPath);
		return obj;
	}

	private void SetBusy(bool busy)
	{
		_busyOperations += (busy ? 1 : (-1));
		UpdateBusyUi();
	}

	private void UpdateBusyUi()
	{
		if (!_closed)
		{
			GlobalProgressBar.Visibility = ((_busyOperations <= 0 && !_archiveLoadPending) ? Visibility.Collapsed : Visibility.Visible);
			UpdateAuthOtpButton();
		}
	}

	private void ShowMessage(InfoBarSeverity severity, string title, string message, bool isAuthOtpFeedback = false)
	{
		_statusIsAuthOtpFeedback = isAuthOtpFeedback;
		StatusInfoBar.Severity = severity;
		StatusInfoBar.Title = title;
		StatusInfoBar.Message = message;
		StatusInfoBar.IsOpen = true;
	}

	private static T? TryGetService<T>() where T : class
	{
		try
		{
			return App.GetService<T>();
		}
		catch
		{
			return null;
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///Views/Windows/CloudSyncWindow.xaml");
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
			ContentScrollViewer = target.As<ScrollViewer>();
			break;
		case 5:
			StatusInfoBar = target.As<InfoBar>();
			break;
		case 6:
			ContentViewport = target.As<Grid>();
			ContentViewport.SizeChanged += OnViewportSizeChanged;
			break;
		case 7:
			AccountTabPanel = target.As<Grid>();
			break;
		case 8:
			QuotaTabPanel = target.As<Grid>();
			break;
		case 9:
			ArchivesTabPanel = target.As<Grid>();
			break;
		case 10:
			HutaoTabPanel = target.As<Grid>();
			break;
		case 11:
			HutaoFufuRequiredBanner = target.As<InfoBar>();
			break;
		case 12:
			HutaoSubTabViewport = target.As<Grid>();
			HutaoSubTabViewport.SizeChanged += OnViewportSizeChanged;
			break;
		case 13:
			HutaoSubAccountPanel = target.As<StackPanel>();
			break;
		case 14:
			HutaoSubPullPanel = target.As<Grid>();
			break;
		case 15:
			HutaoSubPushGachaPanel = target.As<Grid>();
			break;
		case 16:
			HutaoSubChallengePanel = target.As<Grid>();
			break;
		case 17:
			HutaoSubStatsPanel = target.As<StackPanel>();
			break;
		case 18:
			HutaoSubSponsorPanel = target.As<StackPanel>();
			break;
		case 19:
			HutaoSponsorSignInHintText = target.As<TextBlock>();
			break;
		case 20:
			HutaoRedeemCodeBox = target.As<TextBox>();
			break;
		case 21:
			HutaoRedeemButton = target.As<Button>();
			HutaoRedeemButton.Click += OnHutaoRedeemCodeClick;
			break;
		case 22:
			target.As<Button>().Click += OnHutaoOpenSponsorPageClick;
			break;
		case 23:
			HutaoSponsorActionBtn = target.As<Button>();
			HutaoSponsorActionBtn.Click += OnHutaoSponsorPrimaryActionClick;
			break;
		case 24:
			HutaoSponsorAccountText = target.As<TextBlock>();
			break;
		case 25:
			HutaoSponsorGachaText = target.As<TextBlock>();
			break;
		case 26:
			HutaoSponsorCdnText = target.As<TextBlock>();
			break;
		case 27:
			HutaoStatsEmptyText = target.As<TextBlock>();
			break;
		case 28:
			HutaoStatsRowsRepeater = target.As<ItemsRepeater>();
			break;
		case 35:
			HutaoStatsUidRankEmptyText = target.As<TextBlock>();
			break;
		case 36:
			HutaoStatsUidRanksRepeater = target.As<ItemsRepeater>();
			break;
		case 46:
			HutaoStatsOverviewScheduleText = target.As<TextBlock>();
			break;
		case 47:
			HutaoStatsOverviewRecordsText = target.As<TextBlock>();
			break;
		case 48:
			HutaoStatsOverviewFullStarText = target.As<TextBlock>();
			break;
		case 49:
			HutaoStatsOverviewAvgText = target.As<TextBlock>();
			break;
		case 50:
			HutaoStatsOverviewTheaterText = target.As<TextBlock>();
			break;
		case 51:
			HutaoStatsOverviewUpdatedText = target.As<TextBlock>();
			break;
		case 52:
			HutaoStatsPeriodCombo = target.As<ComboBox>();
			HutaoStatsPeriodCombo.SelectionChanged += OnHutaoStatsPeriodChanged;
			break;
		case 53:
			HutaoStatsCategoryCombo = target.As<ComboBox>();
			HutaoStatsCategoryCombo.SelectionChanged += OnHutaoStatsCategoryChanged;
			break;
		case 54:
			HutaoStatsFloorCombo = target.As<ComboBox>();
			HutaoStatsFloorCombo.SelectionChanged += OnHutaoStatsFloorChanged;
			break;
		case 55:
			HutaoStatsRoleFilterCombo = target.As<ComboBox>();
			HutaoStatsRoleFilterCombo.SelectionChanged += OnHutaoStatsRoleChanged;
			break;
		case 56:
			target.As<Button>().Click += OnHutaoRefreshAccountRolesClick;
			break;
		case 57:
			HutaoStatsRefreshButton = target.As<Button>();
			HutaoStatsRefreshButton.Click += OnHutaoStatsRefreshClick;
			break;
		case 58:
			HutaoChallengeActionButton = target.As<Button>();
			HutaoChallengeActionButton.Click += OnHutaoPushChallengeToHutaoClick;
			break;
		case 59:
			FufuChallengeItemsEmptyText = target.As<TextBlock>();
			break;
		case 60:
			FufuChallengeItemsRepeater = target.As<ItemsRepeater>();
			break;
		case 68:
			FufuChallengeArchiveComboBox = target.As<ComboBox>();
			FufuChallengeArchiveComboBox.SelectionChanged += OnHutaoChallengeArchiveSelectionChanged;
			break;
		case 69:
			target.As<Button>().Click += OnHutaoRefreshFufuArchivesClick;
			break;
		case 70:
			target.As<Button>().Click += OnHutaoInspectFufuChallengeClick;
			break;
		case 71:
			HutaoChallengeRoleFilterCombo = target.As<ComboBox>();
			HutaoChallengeRoleFilterCombo.SelectionChanged += OnHutaoChallengeRoleFilterChanged;
			break;
		case 72:
			target.As<Button>().Click += OnHutaoRefreshAccountRolesClick;
			break;
		case 73:
			HutaoPushGachaActionButton = target.As<Button>();
			HutaoPushGachaActionButton.Click += OnHutaoPushGachaToHutaoClick;
			break;
		case 74:
			FufuUigfUidsEmptyText = target.As<TextBlock>();
			break;
		case 75:
			FufuUigfUidsRepeater = target.As<ItemsRepeater>();
			break;
		case 81:
			FufuUigfArchiveComboBox = target.As<ComboBox>();
			FufuUigfArchiveComboBox.SelectionChanged += OnHutaoPushUigfArchiveSelectionChanged;
			break;
		case 82:
			target.As<Button>().Click += OnHutaoRefreshFufuArchivesClick;
			break;
		case 83:
			target.As<Button>().Click += OnHutaoInspectFufuUigfClick;
			break;
		case 84:
			HutaoPushRoleFilterCombo = target.As<ComboBox>();
			HutaoPushRoleFilterCombo.SelectionChanged += OnHutaoPushRoleFilterChanged;
			break;
		case 85:
			target.As<Button>().Click += OnHutaoRefreshAccountRolesClick;
			break;
		case 86:
			HutaoPullActionButton = target.As<Button>();
			HutaoPullActionButton.Click += OnHutaoPullToFufuClick;
			break;
		case 87:
			HutaoMergeExistingCheckBox = target.As<CheckBox>();
			break;
		case 88:
			HutaoPullNoExistingHintText = target.As<TextBlock>();
			break;
		case 89:
			HutaoGachaEntriesEmptyText = target.As<TextBlock>();
			break;
		case 90:
			HutaoGachaEntriesRepeater = target.As<ItemsRepeater>();
			break;
		case 96:
			target.As<Button>().Click += OnHutaoDeleteGachaUidClick;
			break;
		case 97:
			HutaoPullSaveModeCombo = target.As<ComboBox>();
			HutaoPullSaveModeCombo.SelectionChanged += OnHutaoPullSaveModeChanged;
			break;
		case 98:
			HutaoPullNewSlotPanel = target.As<StackPanel>();
			break;
		case 99:
			HutaoPullExistingSlotPanel = target.As<StackPanel>();
			break;
		case 100:
			HutaoPullExistingSlotCombo = target.As<ComboBox>();
			HutaoPullExistingSlotCombo.SelectionChanged += OnHutaoPullExistingSlotChanged;
			break;
		case 101:
			HutaoPullTargetSlotBox = target.As<TextBox>();
			break;
		case 102:
			HutaoPullRoleFilterCombo = target.As<ComboBox>();
			HutaoPullRoleFilterCombo.SelectionChanged += OnHutaoPullRoleFilterChanged;
			break;
		case 103:
			target.As<Button>().Click += OnHutaoRefreshAccountRolesClick;
			break;
		case 104:
			target.As<Button>().Click += OnHutaoToggleSelectAllPullClick;
			break;
		case 105:
			target.As<Button>().Click += OnHutaoLoadEntriesClick;
			break;
		case 106:
			HutaoUnauthPanel = target.As<StackPanel>();
			break;
		case 107:
			HutaoLoggedInPanel = target.As<StackPanel>();
			break;
		case 108:
			HutaoExtraFieldsRepeater = target.As<ItemsRepeater>();
			break;
		case 109:
			HutaoDevicesEmptyText = target.As<TextBlock>();
			break;
		case 110:
			HutaoDevicesRepeater = target.As<ItemsRepeater>();
			break;
		case 113:
			target.As<Button>().Click += OnHutaoRevokeDeviceClick;
			break;
		case 117:
			target.As<Button>().Click += OnHutaoRefreshDevicesClick;
			break;
		case 118:
			target.As<Button>().Click += OnHutaoRevokeAllDevicesClick;
			break;
		case 123:
			target.As<Button>().Click += OnHutaoRefreshUserInfoClick;
			break;
		case 124:
			target.As<Button>().Click += OnHutaoLogoutClick;
			break;
		case 125:
			HutaoCurrentEmailText = target.As<TextBlock>();
			break;
		case 126:
			HutaoNormalizedNameText = target.As<TextBlock>();
			break;
		case 127:
			HutaoAccountRoleText = target.As<TextBlock>();
			break;
		case 128:
			HutaoPlanStatusText = target.As<TextBlock>();
			break;
		case 129:
			HutaoCdnStatusText = target.As<TextBlock>();
			break;
		case 130:
			HutaoCurrentDeviceIdText = target.As<TextBlock>();
			break;
		case 131:
			HutaoAuthModeSelector = target.As<RadioButtons>();
			HutaoAuthModeSelector.SelectionChanged += OnHutaoAuthModeChanged;
			break;
		case 132:
			HutaoEmailTextBox = target.As<TextBox>();
			break;
		case 133:
			HutaoPasswordInput = target.As<CloudPasswordInput>();
			break;
		case 134:
			HutaoConfirmPasswordInput = target.As<CloudPasswordInput>();
			break;
		case 135:
			HutaoOtpRow = target.As<Grid>();
			break;
		case 136:
			HutaoAuthSubmitButton = target.As<Button>();
			HutaoAuthSubmitButton.Click += OnHutaoAuthSubmitClick;
			break;
		case 137:
			HutaoOtpTextBox = target.As<TextBox>();
			break;
		case 138:
			HutaoSendOtpButton = target.As<Button>();
			HutaoSendOtpButton.Click += OnHutaoSendOtpClick;
			break;
		case 139:
			target.As<Button>().Click += OnHutaoGotoFufuAccountClick;
			break;
		case 140:
			HutaoSubTabSelector = target.As<SelectorBar>();
			HutaoSubTabSelector.SelectionChanged += OnHutaoSubTabSelectionChanged;
			break;
		case 141:
			HutaoSubAccountTab = target.As<SelectorBarItem>();
			break;
		case 142:
			HutaoSubPullTab = target.As<SelectorBarItem>();
			break;
		case 143:
			HutaoSubPushGachaTab = target.As<SelectorBarItem>();
			break;
		case 144:
			HutaoSubChallengeTab = target.As<SelectorBarItem>();
			break;
		case 145:
			HutaoSubStatsTab = target.As<SelectorBarItem>();
			break;
		case 146:
			HutaoSubSponsorTab = target.As<SelectorBarItem>();
			break;
		case 147:
			ArchivesEmptyText = target.As<TextBlock>();
			break;
		case 148:
			ArchivesRepeater = target.As<ItemsRepeater>();
			break;
		case 154:
			target.As<Button>().Click += OnMergeArchiveToLocalClick;
			break;
		case 155:
			target.As<Button>().Click += OnSaveArchiveToDiskClick;
			break;
		case 156:
			target.As<Button>().Click += OnOverwriteArchiveFromDiskClick;
			break;
		case 157:
			target.As<Button>().Click += OnRenameArchiveClick;
			break;
		case 158:
			target.As<Button>().Click += OnDeleteSingleArchiveClick;
			break;
		case 160:
			ArchiveFilterComboBox = target.As<ComboBox>();
			ArchiveFilterComboBox.SelectionChanged += OnArchiveFilterChanged;
			break;
		case 161:
			target.As<Button>().Click += OnRefreshArchivesClick;
			break;
		case 162:
			target.As<Button>().Click += OnUploadLocalJsonClick;
			break;
		case 163:
			target.As<Button>().Click += OnDeleteAllDataClick;
			break;
		case 164:
			ArchivesSummaryText = target.As<TextBlock>();
			break;
		case 165:
			QuotaNotReadyHintText = target.As<TextBlock>();
			break;
		case 166:
			QuotaDetailsPanel = target.As<Grid>();
			break;
		case 167:
			ActivationCodeTextBox = target.As<TextBox>();
			break;
		case 168:
			target.As<Button>().Click += OnActivateCodeClick;
			break;
		case 169:
			UpgradeStatusText = target.As<TextBlock>();
			break;
		case 170:
			QuotaDeletesBar = target.As<ProgressBar>();
			break;
		case 171:
			QuotaDeletesValueText = target.As<TextBlock>();
			break;
		case 172:
			QuotaUploadsBar = target.As<ProgressBar>();
			break;
		case 173:
			QuotaUploadsValueText = target.As<TextBlock>();
			break;
		case 174:
			QuotaOpsBar = target.As<ProgressBar>();
			break;
		case 175:
			QuotaOpsValueText = target.As<TextBlock>();
			break;
		case 176:
			QuotaFilesBar = target.As<ProgressBar>();
			break;
		case 177:
			QuotaFilesValueText = target.As<TextBlock>();
			break;
		case 178:
			QuotaStorageBar = target.As<ProgressBar>();
			break;
		case 179:
			QuotaStorageValueText = target.As<TextBlock>();
			break;
		case 180:
			target.As<Button>().Click += OnRefreshQuotaClick;
			break;
		case 181:
			QuotaResetInfoText = target.As<TextBlock>();
			break;
		case 182:
			UnauthPanel = target.As<Grid>();
			break;
		case 183:
			LoggedInAccountPanel = target.As<Grid>();
			break;
		case 184:
			AccountHutaoActionButton = target.As<Button>();
			AccountHutaoActionButton.Click += OnAccountGotoHutaoClick;
			break;
		case 185:
			AccountHutaoStatusText = target.As<TextBlock>();
			break;
		case 186:
			DeleteAccountButton = target.As<Button>();
			DeleteAccountButton.Click += OnDeleteAccountClick;
			break;
		case 187:
			target.As<Button>().Click += OnLogoutClick;
			break;
		case 188:
			LockAccountButton = target.As<Button>();
			LockAccountButton.Click += OnLockAccountClick;
			break;
		case 189:
			UnlockAccountButton = target.As<Button>();
			UnlockAccountButton.Click += OnUnlockAccountClick;
			break;
		case 190:
			AccountLockActionTitleText = target.As<TextBlock>();
			break;
		case 191:
			AccountLockActionDescText = target.As<TextBlock>();
			break;
		case 192:
			AccountLockedAtText = target.As<TextBlock>();
			break;
		case 193:
			AccountStatusIndicator = target.As<Ellipse>();
			break;
		case 194:
			AccountLockStatusText = target.As<TextBlock>();
			break;
		case 195:
			AccountEmailValueText = target.As<TextBlock>();
			break;
		case 196:
			target.As<Button>().Click += OnRefreshAccountStatusClick;
			break;
		case 197:
			AuthModeSelector = target.As<RadioButtons>();
			AuthModeSelector.SelectionChanged += OnAuthModeChanged;
			break;
		case 198:
			EmailTextBox = target.As<TextBox>();
			break;
		case 199:
			PasswordInput = target.As<CloudPasswordInput>();
			break;
		case 200:
			ConfirmPasswordInput = target.As<CloudPasswordInput>();
			break;
		case 201:
			OtpInputRow = target.As<Grid>();
			break;
		case 202:
			AuthSubmitButton = target.As<Button>();
			AuthSubmitButton.Click += OnAuthSubmitClick;
			break;
		case 203:
			OtpTextBox = target.As<TextBox>();
			break;
		case 204:
			SendAuthOtpButton = target.As<Button>();
			SendAuthOtpButton.Click += OnSendAuthOtpClick;
			break;
		case 205:
			MainNavView = target.As<NavigationView>();
			MainNavView.SelectionChanged += OnNavSelectionChanged;
			break;
		case 206:
			GlobalProgressBar = target.As<ProgressBar>();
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
		case 30:
		{
			Grid grid7 = (Grid)target;
			CloudSyncWindow_obj30_Bindings cloudSyncWindow_obj30_Bindings = new CloudSyncWindow_obj30_Bindings();
			result = cloudSyncWindow_obj30_Bindings;
			cloudSyncWindow_obj30_Bindings.SetDataRoot(grid7.DataContext);
			grid7.DataContextChanged += cloudSyncWindow_obj30_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(grid7, cloudSyncWindow_obj30_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(grid7, cloudSyncWindow_obj30_Bindings);
			break;
		}
		case 38:
		{
			StackPanel stackPanel = (StackPanel)target;
			CloudSyncWindow_obj38_Bindings cloudSyncWindow_obj38_Bindings = new CloudSyncWindow_obj38_Bindings();
			result = cloudSyncWindow_obj38_Bindings;
			cloudSyncWindow_obj38_Bindings.SetDataRoot(stackPanel.DataContext);
			stackPanel.DataContextChanged += cloudSyncWindow_obj38_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(stackPanel, cloudSyncWindow_obj38_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(stackPanel, cloudSyncWindow_obj38_Bindings);
			break;
		}
		case 62:
		{
			Grid grid6 = (Grid)target;
			CloudSyncWindow_obj62_Bindings cloudSyncWindow_obj62_Bindings = new CloudSyncWindow_obj62_Bindings();
			result = cloudSyncWindow_obj62_Bindings;
			cloudSyncWindow_obj62_Bindings.SetDataRoot(grid6.DataContext);
			grid6.DataContextChanged += cloudSyncWindow_obj62_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(grid6, cloudSyncWindow_obj62_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(grid6, cloudSyncWindow_obj62_Bindings);
			break;
		}
		case 77:
		{
			Grid grid5 = (Grid)target;
			CloudSyncWindow_obj77_Bindings cloudSyncWindow_obj77_Bindings = new CloudSyncWindow_obj77_Bindings();
			result = cloudSyncWindow_obj77_Bindings;
			cloudSyncWindow_obj77_Bindings.SetDataRoot(grid5.DataContext);
			grid5.DataContextChanged += cloudSyncWindow_obj77_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(grid5, cloudSyncWindow_obj77_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(grid5, cloudSyncWindow_obj77_Bindings);
			break;
		}
		case 92:
		{
			Grid grid4 = (Grid)target;
			CloudSyncWindow_obj92_Bindings cloudSyncWindow_obj92_Bindings = new CloudSyncWindow_obj92_Bindings();
			result = cloudSyncWindow_obj92_Bindings;
			cloudSyncWindow_obj92_Bindings.SetDataRoot(grid4.DataContext);
			grid4.DataContextChanged += cloudSyncWindow_obj92_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(grid4, cloudSyncWindow_obj92_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(grid4, cloudSyncWindow_obj92_Bindings);
			break;
		}
		case 112:
		{
			Grid grid3 = (Grid)target;
			CloudSyncWindow_obj112_Bindings cloudSyncWindow_obj112_Bindings = new CloudSyncWindow_obj112_Bindings();
			result = cloudSyncWindow_obj112_Bindings;
			cloudSyncWindow_obj112_Bindings.SetDataRoot(grid3.DataContext);
			grid3.DataContextChanged += cloudSyncWindow_obj112_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(grid3, cloudSyncWindow_obj112_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(grid3, cloudSyncWindow_obj112_Bindings);
			break;
		}
		case 120:
		{
			Grid grid2 = (Grid)target;
			CloudSyncWindow_obj120_Bindings cloudSyncWindow_obj120_Bindings = new CloudSyncWindow_obj120_Bindings();
			result = cloudSyncWindow_obj120_Bindings;
			cloudSyncWindow_obj120_Bindings.SetDataRoot(grid2.DataContext);
			grid2.DataContextChanged += cloudSyncWindow_obj120_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(grid2, cloudSyncWindow_obj120_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(grid2, cloudSyncWindow_obj120_Bindings);
			break;
		}
		case 150:
		{
			Grid grid = (Grid)target;
			CloudSyncWindow_obj150_Bindings cloudSyncWindow_obj150_Bindings = new CloudSyncWindow_obj150_Bindings();
			result = cloudSyncWindow_obj150_Bindings;
			cloudSyncWindow_obj150_Bindings.SetDataRoot(grid.DataContext);
			grid.DataContextChanged += cloudSyncWindow_obj150_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(grid, cloudSyncWindow_obj150_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(grid, cloudSyncWindow_obj150_Bindings);
			break;
		}
		}
		return result;
	}
}
