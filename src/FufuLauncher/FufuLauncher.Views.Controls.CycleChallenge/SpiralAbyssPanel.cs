using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using FufuLauncher.Helpers;
using FufuLauncher.Models.CycleChallenge;
using FufuLauncher.Models.CycleChallenge.Dto;
using FufuLauncher.Models.CycleChallenge.Mapping;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Markup;
using WinRT;
using WinRT.FufuLauncherVtableClasses;

namespace FufuLauncher.Views.Controls.CycleChallenge;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.IUIElementOverrides")]
[WinRTExposedType(typeof(FufuLauncher_Views_Controls_CycleChallenge_SpiralAbyssPanelWinRTTypeDetails))]
public sealed class SpiralAbyssPanel : UserControl, IComponentConnector
{
	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private interface ISpiralAbyssPanel_Bindings
	{
		void Initialize();

		void Update();

		void StopTracking();

		void DisconnectUnloadedObject(int connectionId);
	}

	private interface ISpiralAbyssPanel_BindingsScopeConnector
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

		public static void Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(TextBlock obj, string value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = targetNullValue;
			}
			obj.Text = value ?? string.Empty;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_ItemsRepeater_ItemsSource(ItemsRepeater obj, object value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = XamlBindingHelper.ConvertValue(typeof(object), targetNullValue);
			}
			obj.ItemsSource = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(ItemsControl obj, object value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = XamlBindingHelper.ConvertValue(typeof(object), targetNullValue);
			}
			obj.ItemsSource = value;
		}

		public static void Set_FufuLauncher_Views_Controls_CycleChallenge_AvatarCard_AvatarId(AvatarCard obj, int value)
		{
			obj.AvatarId = value;
		}

		public static void Set_FufuLauncher_Views_Controls_CycleChallenge_AvatarCard_IconUrl(AvatarCard obj, string value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = targetNullValue;
			}
			obj.IconUrl = value ?? string.Empty;
		}

		public static void Set_FufuLauncher_Views_Controls_CycleChallenge_AvatarCard_Rarity(AvatarCard obj, int value)
		{
			obj.Rarity = value;
		}

		public static void Set_FufuLauncher_Views_Controls_CycleChallenge_RemoteImage_Source(RemoteImage obj, string value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = targetNullValue;
			}
			obj.Source = value ?? string.Empty;
		}

		public static void Set_FufuLauncher_Views_Controls_CycleChallenge_AvatarCard_Level(AvatarCard obj, int value)
		{
			obj.Level = value;
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(FufuLauncher_Views_GachaAnalysisWindow_GachaAnalysisWindow_obj30_BindingsWinRTTypeDetails))]
	private class SpiralAbyssPanel_obj3_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, ISpiralAbyssPanel_Bindings
	{
		private SpiralAbyssRankSectionView dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private ResourceDictionary localResources;

		private WeakReference<FrameworkElement> converterLookupRoot;

		private bool removedDataContextHandler;

		private WeakReference obj3;

		private TextBlock obj4;

		private ItemsControl obj5;

		private TextBlock obj6;

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 3:
				obj3 = new WeakReference(target.As<Grid>());
				break;
			case 4:
				obj4 = target.As<TextBlock>();
				break;
			case 5:
				obj5 = target.As<ItemsControl>();
				break;
			case 6:
				obj6 = target.As<TextBlock>();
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
					Grid grid = obj3.Target as Grid;
					if (grid != null)
					{
						grid.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<SpiralAbyssRankSectionView>(), 1 << phase);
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
				dataRoot = newDataRoot.As<SpiralAbyssRankSectionView>();
				return true;
			}
			return false;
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

		private void Update_(SpiralAbyssRankSectionView obj, int phase)
		{
			if (obj != null && (phase & -2147483647) != 0)
			{
				Update_Title(obj.Title, phase);
				Update_Rows(obj.Rows, phase);
				Update_HasRows(obj.HasRows, phase);
			}
		}

		private void Update_Title(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj4, obj, null);
			}
		}

		private void Update_Rows(IReadOnlyList<SpiralAbyssRankRow> obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj5, obj, null);
			}
		}

		private void Update_HasRows(bool obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj5, (Visibility)LookupConverter("BoolToVisibilityConverter").Convert(obj, typeof(Visibility), null, null));
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj6, (Visibility)LookupConverter("BoolToVisibilityConverter").Convert(obj, typeof(Visibility), "Inverse", null));
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(FufuLauncher_Views_GachaAnalysisWindow_GachaAnalysisWindow_obj30_BindingsWinRTTypeDetails))]
	private class SpiralAbyssPanel_obj8_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, ISpiralAbyssPanel_Bindings
	{
		private SpiralAbyssRankRow dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private bool removedDataContextHandler;

		private WeakReference obj8;

		private AvatarCard obj9;

		private TextBlock obj10;

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 8:
				obj8 = new WeakReference(target.As<StackPanel>());
				break;
			case 9:
				obj9 = target.As<AvatarCard>();
				break;
			case 10:
				obj10 = target.As<TextBlock>();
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
					StackPanel stackPanel = obj8.Target as StackPanel;
					if (stackPanel != null)
					{
						stackPanel.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<SpiralAbyssRankRow>(), 1 << phase);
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
				dataRoot = newDataRoot.As<SpiralAbyssRankRow>();
				return true;
			}
			return false;
		}

		private void Update_(SpiralAbyssRankRow obj, int phase)
		{
			if (obj != null && (phase & -2147483647) != 0)
			{
				Update_AvatarId(obj.AvatarId, phase);
				Update_IconUrl(obj.IconUrl, phase);
				Update_Rarity(obj.Rarity, phase);
				Update_ValueText(obj.ValueText, phase);
			}
		}

		private void Update_AvatarId(int obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_FufuLauncher_Views_Controls_CycleChallenge_AvatarCard_AvatarId(obj9, obj);
			}
		}

		private void Update_IconUrl(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_FufuLauncher_Views_Controls_CycleChallenge_AvatarCard_IconUrl(obj9, obj, null);
			}
		}

		private void Update_Rarity(int obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_FufuLauncher_Views_Controls_CycleChallenge_AvatarCard_Rarity(obj9, obj);
			}
		}

		private void Update_ValueText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj10, obj, null);
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(FufuLauncher_Views_GachaAnalysisWindow_GachaAnalysisWindow_obj30_BindingsWinRTTypeDetails))]
	private class SpiralAbyssPanel_obj12_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, ISpiralAbyssPanel_Bindings
	{
		private SpiralAbyssFloor dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private ResourceDictionary localResources;

		private WeakReference<FrameworkElement> converterLookupRoot;

		private bool removedDataContextHandler;

		private WeakReference obj12;

		private StackPanel obj13;

		private StackPanel obj14;

		private ItemsControl obj15;

		private TextBlock obj16;

		private TextBlock obj17;

		private StackPanel obj18;

		private StackPanel obj19;

		private TextBlock obj20;

		private TextBlock obj21;

		private TextBlock obj22;

		private TextBlock obj23;

		private RemoteImage obj24;

		private TextBlock obj25;

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 12:
				obj12 = new WeakReference(target.As<Border>());
				break;
			case 13:
				obj13 = target.As<StackPanel>();
				break;
			case 14:
				obj14 = target.As<StackPanel>();
				break;
			case 15:
				obj15 = target.As<ItemsControl>();
				break;
			case 16:
				obj16 = target.As<TextBlock>();
				break;
			case 17:
				obj17 = target.As<TextBlock>();
				break;
			case 18:
				obj18 = target.As<StackPanel>();
				break;
			case 19:
				obj19 = target.As<StackPanel>();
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
			case 23:
				obj23 = target.As<TextBlock>();
				break;
			case 24:
				obj24 = target.As<RemoteImage>();
				break;
			case 25:
				obj25 = target.As<TextBlock>();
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
					Border border = obj12.Target as Border;
					if (border != null)
					{
						border.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<SpiralAbyssFloor>(), 1 << phase);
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
				dataRoot = newDataRoot.As<SpiralAbyssFloor>();
				return true;
			}
			return false;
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

		private void Update_(SpiralAbyssFloor obj, int phase)
		{
			if (obj != null && (phase & -2147483647) != 0)
			{
				Update_ShowSplitLeyLine(obj.ShowSplitLeyLine, phase);
				Update_ShowCommonLeyLine(obj.ShowCommonLeyLine, phase);
				Update_Levels(obj.Levels, phase);
				Update_HasLevels(obj.HasLevels, phase);
				Update_LeyLineText(obj.LeyLineText, phase);
				Update_HasUpperLeyLine(obj.HasUpperLeyLine, phase);
				Update_HasLowerLeyLine(obj.HasLowerLeyLine, phase);
				Update_LowerLeyLineText(obj.LowerLeyLineText, phase);
				Update_UpperLeyLineText(obj.UpperLeyLineText, phase);
				Update_IsLocked(obj.IsLocked, phase);
				Update_IndexText(obj.IndexText, phase);
				Update_AbyssStar(obj.AbyssStar, phase);
				Update_StarText(obj.StarText, phase);
			}
		}

		private void Update_ShowSplitLeyLine(bool obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj13, (Visibility)LookupConverter("BoolToVisibilityConverter").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_ShowCommonLeyLine(bool obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj14, (Visibility)LookupConverter("BoolToVisibilityConverter").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_Levels(IReadOnlyList<SpiralAbyssLevel> obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj15, obj, null);
			}
		}

		private void Update_HasLevels(bool obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj16, (Visibility)LookupConverter("BoolToVisibilityConverter").Convert(obj, typeof(Visibility), "Inverse", null));
			}
		}

		private void Update_LeyLineText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj17, obj, null);
			}
		}

		private void Update_HasUpperLeyLine(bool obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj18, (Visibility)LookupConverter("BoolToVisibilityConverter").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_HasLowerLeyLine(bool obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj19, (Visibility)LookupConverter("BoolToVisibilityConverter").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_LowerLeyLineText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj20, obj, null);
			}
		}

		private void Update_UpperLeyLineText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj21, obj, null);
			}
		}

		private void Update_IsLocked(bool obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj22, (Visibility)LookupConverter("BoolToVisibilityConverter").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_IndexText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj23, obj, null);
			}
		}

		private void Update_AbyssStar(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_FufuLauncher_Views_Controls_CycleChallenge_RemoteImage_Source(obj24, obj, null);
			}
		}

		private void Update_StarText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj25, obj, null);
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(FufuLauncher_Views_GachaAnalysisWindow_GachaAnalysisWindow_obj30_BindingsWinRTTypeDetails))]
	private class SpiralAbyssPanel_obj27_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, ISpiralAbyssPanel_Bindings
	{
		private SpiralAbyssLevel dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private bool removedDataContextHandler;

		private WeakReference obj27;

		private ItemsControl obj28;

		private TextBlock obj29;

		private ItemsControl obj30;

		private TextBlock obj31;

		private TextBlock obj32;

		private TextBlock obj33;

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 27:
				obj27 = new WeakReference(target.As<Border>());
				break;
			case 28:
				obj28 = target.As<ItemsControl>();
				break;
			case 29:
				obj29 = target.As<TextBlock>();
				break;
			case 30:
				obj30 = target.As<ItemsControl>();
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
					Border border = obj27.Target as Border;
					if (border != null)
					{
						border.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<SpiralAbyssLevel>(), 1 << phase);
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
				dataRoot = newDataRoot.As<SpiralAbyssLevel>();
				return true;
			}
			return false;
		}

		private void Update_(SpiralAbyssLevel obj, int phase)
		{
			if (obj != null && (phase & -2147483647) != 0)
			{
				Update_LowerAvatars(obj.LowerAvatars, phase);
				Update_LowerTimeText(obj.LowerTimeText, phase);
				Update_UpperAvatars(obj.UpperAvatars, phase);
				Update_UpperTimeText(obj.UpperTimeText, phase);
				Update_IndexText(obj.IndexText, phase);
				Update_StarText(obj.StarText, phase);
			}
		}

		private void Update_LowerAvatars(IReadOnlyList<SpiralAbyssAvatar> obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj28, obj, null);
			}
		}

		private void Update_LowerTimeText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj29, obj, null);
			}
		}

		private void Update_UpperAvatars(IReadOnlyList<SpiralAbyssAvatar> obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj30, obj, null);
			}
		}

		private void Update_UpperTimeText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj31, obj, null);
			}
		}

		private void Update_IndexText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj32, obj, null);
			}
		}

		private void Update_StarText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj33, obj, null);
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(FufuLauncher_Views_GachaAnalysisWindow_GachaAnalysisWindow_obj30_BindingsWinRTTypeDetails))]
	private class SpiralAbyssPanel_obj35_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, ISpiralAbyssPanel_Bindings
	{
		private SpiralAbyssAvatar dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private bool removedDataContextHandler;

		private WeakReference obj35;

		public void Connect(int connectionId, object target)
		{
			if (connectionId == 35)
			{
				obj35 = new WeakReference(target.As<AvatarCard>());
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
					AvatarCard avatarCard = obj35.Target as AvatarCard;
					if (avatarCard != null)
					{
						avatarCard.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<SpiralAbyssAvatar>(), 1 << phase);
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
				dataRoot = newDataRoot.As<SpiralAbyssAvatar>();
				return true;
			}
			return false;
		}

		private void Update_(SpiralAbyssAvatar obj, int phase)
		{
			if (obj != null && (phase & -2147483647) != 0)
			{
				Update_AvatarId(obj.AvatarId, phase);
				Update_IconUrl(obj.IconUrl, phase);
				Update_Level(obj.Level, phase);
				Update_Rarity(obj.Rarity, phase);
			}
		}

		private void Update_AvatarId(int obj, int phase)
		{
			if ((phase & -2147483647) != 0 && obj35.Target as AvatarCard != null)
			{
				XamlBindingSetters.Set_FufuLauncher_Views_Controls_CycleChallenge_AvatarCard_AvatarId(obj35.Target as AvatarCard, obj);
			}
		}

		private void Update_IconUrl(string obj, int phase)
		{
			if ((phase & -2147483647) != 0 && obj35.Target as AvatarCard != null)
			{
				XamlBindingSetters.Set_FufuLauncher_Views_Controls_CycleChallenge_AvatarCard_IconUrl(obj35.Target as AvatarCard, obj, null);
			}
		}

		private void Update_Level(int obj, int phase)
		{
			if ((phase & -2147483647) != 0 && obj35.Target as AvatarCard != null)
			{
				XamlBindingSetters.Set_FufuLauncher_Views_Controls_CycleChallenge_AvatarCard_Level(obj35.Target as AvatarCard, obj);
			}
		}

		private void Update_Rarity(int obj, int phase)
		{
			if ((phase & -2147483647) != 0 && obj35.Target as AvatarCard != null)
			{
				XamlBindingSetters.Set_FufuLauncher_Views_Controls_CycleChallenge_AvatarCard_Rarity(obj35.Target as AvatarCard, obj);
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(FufuLauncher_Views_GachaAnalysisWindow_GachaAnalysisWindow_obj30_BindingsWinRTTypeDetails))]
	private class SpiralAbyssPanel_obj37_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, ISpiralAbyssPanel_Bindings
	{
		private SpiralAbyssKpiCard dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private bool removedDataContextHandler;

		private WeakReference obj37;

		private TextBlock obj38;

		private TextBlock obj39;

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 37:
				obj37 = new WeakReference(target.As<Border>());
				break;
			case 38:
				obj38 = target.As<TextBlock>();
				break;
			case 39:
				obj39 = target.As<TextBlock>();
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
					Border border = obj37.Target as Border;
					if (border != null)
					{
						border.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<SpiralAbyssKpiCard>(), 1 << phase);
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
				dataRoot = newDataRoot.As<SpiralAbyssKpiCard>();
				return true;
			}
			return false;
		}

		private void Update_(SpiralAbyssKpiCard obj, int phase)
		{
			if (obj != null && (phase & -2147483647) != 0)
			{
				Update_Title(obj.Title, phase);
				Update_ValueText(obj.ValueText, phase);
			}
		}

		private void Update_Title(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj38, obj, null);
			}
		}

		private void Update_ValueText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj39, obj, null);
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.Markup.IComponentConnector")]
	[WinRTExposedType(typeof(FufuLauncher_Views_AboutPage_AboutPage_obj1_BindingsWinRTTypeDetails))]
	private class SpiralAbyssPanel_obj1_Bindings : IComponentConnector, ISpiralAbyssPanel_Bindings
	{
		private SpiralAbyssPanel dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private ResourceDictionary localResources;

		private WeakReference<FrameworkElement> converterLookupRoot;

		private Border obj40;

		private StackPanel obj41;

		private Border obj42;

		private Border obj43;

		private Border obj44;

		private TextBlock obj45;

		private TextBlock obj46;

		private TextBlock obj47;

		private ItemsRepeater obj48;

		private Border obj49;

		private ItemsRepeater obj50;

		private ItemsControl obj51;

		private TextBlock obj52;

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 40:
				obj40 = target.As<Border>();
				break;
			case 41:
				obj41 = target.As<StackPanel>();
				break;
			case 42:
				obj42 = target.As<Border>();
				break;
			case 43:
				obj43 = target.As<Border>();
				break;
			case 44:
				obj44 = target.As<Border>();
				break;
			case 45:
				obj45 = target.As<TextBlock>();
				break;
			case 46:
				obj46 = target.As<TextBlock>();
				break;
			case 47:
				obj47 = target.As<TextBlock>();
				break;
			case 48:
				obj48 = target.As<ItemsRepeater>();
				break;
			case 49:
				obj49 = target.As<Border>();
				break;
			case 50:
				obj50 = target.As<ItemsRepeater>();
				break;
			case 51:
				obj51 = target.As<ItemsControl>();
				break;
			case 52:
				obj52 = target.As<TextBlock>();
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
		}

		public void DisconnectUnloadedObject(int connectionId)
		{
			throw new ArgumentException("No unloadable elements to disconnect.");
		}

		public bool SetDataRoot(object newDataRoot)
		{
			if (newDataRoot != null)
			{
				dataRoot = newDataRoot.As<SpiralAbyssPanel>();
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

		private void Update_(SpiralAbyssPanel obj, int phase)
		{
			if (obj != null && (phase & -2147483647) != 0)
			{
				Update_ShowSkippedFloor(obj.ShowSkippedFloor, phase);
				Update_ShowContent(obj.ShowContent, phase);
				Update_ShowEmpty(obj.ShowEmpty, phase);
				Update_ShowLocked(obj.ShowLocked, phase);
				Update_ShowError(obj.ShowError, phase);
				Update_ErrorText(obj.ErrorText, phase);
				Update_LockedText(obj.LockedText, phase);
				Update_EmptyText(obj.EmptyText, phase);
				Update_KpiCards(obj.KpiCards, phase);
				Update_ShowRanks(obj.ShowRanks, phase);
				Update_Floors(obj.Floors, phase);
				Update_RankSections(obj.RankSections, phase);
				Update_SkippedFloorText(obj.SkippedFloorText, phase);
			}
		}

		private void Update_ShowSkippedFloor(bool obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj40, (Visibility)LookupConverter("BoolToVisibilityConverter").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_ShowContent(bool obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj41, (Visibility)LookupConverter("BoolToVisibilityConverter").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_ShowEmpty(bool obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj42, (Visibility)LookupConverter("BoolToVisibilityConverter").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_ShowLocked(bool obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj43, (Visibility)LookupConverter("BoolToVisibilityConverter").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_ShowError(bool obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj44, (Visibility)LookupConverter("BoolToVisibilityConverter").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_ErrorText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj45, obj, null);
			}
		}

		private void Update_LockedText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj46, obj, null);
			}
		}

		private void Update_EmptyText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj47, obj, null);
			}
		}

		private void Update_KpiCards(IReadOnlyList<SpiralAbyssKpiCard> obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsRepeater_ItemsSource(obj48, obj, null);
			}
		}

		private void Update_ShowRanks(bool obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj49, (Visibility)LookupConverter("BoolToVisibilityConverter").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_Floors(IReadOnlyList<SpiralAbyssFloor> obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsRepeater_ItemsSource(obj50, obj, null);
			}
		}

		private void Update_RankSections(IReadOnlyList<SpiralAbyssRankSectionView> obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj51, obj, null);
			}
		}

		private void Update_SkippedFloorText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj52, obj, null);
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private bool _contentLoaded;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ISpiralAbyssPanel_Bindings Bindings;

	public SpiralAbyssDisplay? Display { get; private set; }

	public IReadOnlyList<SpiralAbyssKpiCard> KpiCards { get; private set; } = Array.Empty<SpiralAbyssKpiCard>();

	public IReadOnlyList<SpiralAbyssFloor> Floors { get; private set; } = Array.Empty<SpiralAbyssFloor>();

	public IReadOnlyList<SpiralAbyssRankSectionView> RankSections { get; private set; } = Array.Empty<SpiralAbyssRankSectionView>();

	public bool ShowContent { get; private set; }

	public bool ShowEmpty { get; private set; }

	public bool ShowLocked { get; private set; }

	public bool ShowError { get; private set; }

	public bool ShowRanks { get; private set; }

	public bool ShowSkippedFloor { get; private set; }

	public string SkippedFloorText { get; private set; } = string.Empty;

	public string EmptyText { get; private set; } = "CycleChallenge_NotParticipated".GetLocalized();

	public string LockedText { get; private set; } = "CycleChallenge_NotUnlocked".GetLocalized();

	public string ErrorText { get; private set; } = "CycleChallenge_LoadFailed".GetLocalized();

	public string? Region { get; set; }

	public SpiralAbyssPanel()
	{
		InitializeComponent();
		base.Loaded += OnPanelLoaded;
	}

	public void Show(string payloadJson)
	{
		try
		{
			SpiralAbyssDto dto = SpiralAbyssPayloadParser.Parse(payloadJson);
			Apply(dto);
		}
		catch (Exception)
		{
			ApplyError();
		}
	}

	private void Apply(SpiralAbyssDto? dto)
	{
		if (dto == null)
		{
			ApplyEmpty();
			return;
		}
		SpiralAbyssDisplay spiralAbyssDisplay = (Display = SpiralAbyssMapper.Map(dto, CycleChallengeTime.CreateContext(Region)));
		KpiCards = BuildKpiCards(spiralAbyssDisplay);
		Floors = spiralAbyssDisplay.Floors;
		RankSections = BuildRankSections(spiralAbyssDisplay);
		ShowRanks = spiralAbyssDisplay.HasAnyRank;
		ShowSkippedFloor = spiralAbyssDisplay.ShowSkippedFloorHint;
		SkippedFloorText = spiralAbyssDisplay.SkippedFloorText;
		if (!spiralAbyssDisplay.IsUnlocked)
		{
			SetState(content: false, empty: false, locked: true, error: false);
		}
		else if (!spiralAbyssDisplay.HasFloors)
		{
			SetState(content: false, empty: true, locked: false, error: false);
		}
		else
		{
			SetState(content: true, empty: false, locked: false, error: false);
		}
		RefreshBindings();
	}

	private void ApplyEmpty()
	{
		Display = SpiralAbyssDisplay.Empty(null, null, CycleChallengeTime.CreateContext(Region));
		KpiCards = Array.Empty<SpiralAbyssKpiCard>();
		Floors = Array.Empty<SpiralAbyssFloor>();
		RankSections = Array.Empty<SpiralAbyssRankSectionView>();
		ShowRanks = false;
		ShowSkippedFloor = false;
		SkippedFloorText = string.Empty;
		SetState(content: false, empty: true, locked: false, error: false);
		RefreshBindings();
	}

	private void ApplyError()
	{
		Display = null;
		KpiCards = Array.Empty<SpiralAbyssKpiCard>();
		Floors = Array.Empty<SpiralAbyssFloor>();
		RankSections = Array.Empty<SpiralAbyssRankSectionView>();
		ShowRanks = false;
		ShowSkippedFloor = false;
		SkippedFloorText = string.Empty;
		SetState(content: false, empty: false, locked: false, error: true);
		RefreshBindings();
	}

	private void SetState(bool content, bool empty, bool locked, bool error)
	{
		ShowContent = content;
		ShowEmpty = empty;
		ShowLocked = locked;
		ShowError = error;
	}

	private void RefreshBindings()
	{
		if (base.IsLoaded)
		{
			Bindings.Update();
		}
	}

	private void OnPanelLoaded(object sender, RoutedEventArgs e)
	{
		Bindings.Update();
	}

	private static IReadOnlyList<SpiralAbyssKpiCard> BuildKpiCards(SpiralAbyssDisplay display)
	{
		return new global::_003C_003Ez__ReadOnlyArray<SpiralAbyssKpiCard>(new SpiralAbyssKpiCard[5]
		{
			new SpiralAbyssKpiCard("Abyss_TotalStar".GetLocalized(), display.StarText),
			new SpiralAbyssKpiCard("Abyss_MaxFloor".GetLocalized(), display.MaxFloorDisplay),
			new SpiralAbyssKpiCard("Abyss_BattleTimes".GetLocalized(), display.BattleTimesText),
			new SpiralAbyssKpiCard("Abyss_WinTimes".GetLocalized(), display.WinTimesText),
			new SpiralAbyssKpiCard("Abyss_StrongestHit".GetLocalized(), display.StrongestHitText)
		});
	}

	private static IReadOnlyList<SpiralAbyssRankSectionView> BuildRankSections(SpiralAbyssDisplay display)
	{
		return new global::_003C_003Ez__ReadOnlyArray<SpiralAbyssRankSectionView>(new SpiralAbyssRankSectionView[6]
		{
			new SpiralAbyssRankSectionView("Abyss_RevealRank".GetLocalized(), display.RevealRank.Rows),
			new SpiralAbyssRankSectionView("Abyss_DefeatRank".GetLocalized(), display.DefeatRank.Rows),
			new SpiralAbyssRankSectionView("Abyss_DamageRank".GetLocalized(), display.DamageRank.Rows),
			new SpiralAbyssRankSectionView("Abyss_TakeDamageRank".GetLocalized(), display.TakeDamageRank.Rows),
			new SpiralAbyssRankSectionView("Abyss_NormalSkillRank".GetLocalized(), display.NormalSkillRank.Rows),
			new SpiralAbyssRankSectionView("Abyss_EnergySkillRank".GetLocalized(), display.EnergySkillRank.Rows)
		});
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///Views/Controls/CycleChallenge/SpiralAbyssPanel.xaml");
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
		switch (connectionId)
		{
		case 1:
		{
			UserControl obj = (UserControl)target;
			SpiralAbyssPanel_obj1_Bindings spiralAbyssPanel_obj1_Bindings = new SpiralAbyssPanel_obj1_Bindings();
			result = spiralAbyssPanel_obj1_Bindings;
			spiralAbyssPanel_obj1_Bindings.SetDataRoot(this);
			spiralAbyssPanel_obj1_Bindings.SetConverterLookupRoot(this);
			Bindings = spiralAbyssPanel_obj1_Bindings;
			obj.Loading += spiralAbyssPanel_obj1_Bindings.Loading;
			break;
		}
		case 3:
		{
			Grid grid = (Grid)target;
			SpiralAbyssPanel_obj3_Bindings spiralAbyssPanel_obj3_Bindings = new SpiralAbyssPanel_obj3_Bindings();
			result = spiralAbyssPanel_obj3_Bindings;
			spiralAbyssPanel_obj3_Bindings.SetDataRoot(grid.DataContext);
			spiralAbyssPanel_obj3_Bindings.SetConverterLookupRoot(this);
			grid.DataContextChanged += spiralAbyssPanel_obj3_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(grid, spiralAbyssPanel_obj3_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(grid, spiralAbyssPanel_obj3_Bindings);
			break;
		}
		case 8:
		{
			StackPanel stackPanel = (StackPanel)target;
			SpiralAbyssPanel_obj8_Bindings spiralAbyssPanel_obj8_Bindings = new SpiralAbyssPanel_obj8_Bindings();
			result = spiralAbyssPanel_obj8_Bindings;
			spiralAbyssPanel_obj8_Bindings.SetDataRoot(stackPanel.DataContext);
			stackPanel.DataContextChanged += spiralAbyssPanel_obj8_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(stackPanel, spiralAbyssPanel_obj8_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(stackPanel, spiralAbyssPanel_obj8_Bindings);
			break;
		}
		case 12:
		{
			Border border3 = (Border)target;
			SpiralAbyssPanel_obj12_Bindings spiralAbyssPanel_obj12_Bindings = new SpiralAbyssPanel_obj12_Bindings();
			result = spiralAbyssPanel_obj12_Bindings;
			spiralAbyssPanel_obj12_Bindings.SetDataRoot(border3.DataContext);
			spiralAbyssPanel_obj12_Bindings.SetConverterLookupRoot(this);
			border3.DataContextChanged += spiralAbyssPanel_obj12_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(border3, spiralAbyssPanel_obj12_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(border3, spiralAbyssPanel_obj12_Bindings);
			break;
		}
		case 27:
		{
			Border border2 = (Border)target;
			SpiralAbyssPanel_obj27_Bindings spiralAbyssPanel_obj27_Bindings = new SpiralAbyssPanel_obj27_Bindings();
			result = spiralAbyssPanel_obj27_Bindings;
			spiralAbyssPanel_obj27_Bindings.SetDataRoot(border2.DataContext);
			border2.DataContextChanged += spiralAbyssPanel_obj27_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(border2, spiralAbyssPanel_obj27_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(border2, spiralAbyssPanel_obj27_Bindings);
			break;
		}
		case 35:
		{
			AvatarCard avatarCard = (AvatarCard)target;
			SpiralAbyssPanel_obj35_Bindings spiralAbyssPanel_obj35_Bindings = new SpiralAbyssPanel_obj35_Bindings();
			result = spiralAbyssPanel_obj35_Bindings;
			spiralAbyssPanel_obj35_Bindings.SetDataRoot(avatarCard.DataContext);
			avatarCard.DataContextChanged += spiralAbyssPanel_obj35_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(avatarCard, spiralAbyssPanel_obj35_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(avatarCard, spiralAbyssPanel_obj35_Bindings);
			break;
		}
		case 37:
		{
			Border border = (Border)target;
			SpiralAbyssPanel_obj37_Bindings spiralAbyssPanel_obj37_Bindings = new SpiralAbyssPanel_obj37_Bindings();
			result = spiralAbyssPanel_obj37_Bindings;
			spiralAbyssPanel_obj37_Bindings.SetDataRoot(border.DataContext);
			border.DataContextChanged += spiralAbyssPanel_obj37_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(border, spiralAbyssPanel_obj37_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(border, spiralAbyssPanel_obj37_Bindings);
			break;
		}
		}
		return result;
	}
}
