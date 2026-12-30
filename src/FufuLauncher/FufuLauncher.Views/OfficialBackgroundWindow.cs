using System;
using System.CodeDom.Compiler;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Input;
using CommunityToolkit.Mvvm.Input;
using FufuLauncher.Contracts.Services;
using FufuLauncher.Helpers;
using FufuLauncher.Models;
using FufuLauncher.ViewModels;
using Microsoft.UI;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.Media;
using WinRT;
using WinRT.FufuLauncherVtableClasses;
using Windows.Graphics;
using Windows.UI;

namespace FufuLauncher.Views;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.Markup.IComponentConnector")]
[WinRTExposedType(typeof(FufuLauncher_Views_AboutPage_AboutPage_obj1_BindingsWinRTTypeDetails))]
public sealed class OfficialBackgroundWindow : Window, IComponentConnector
{
	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private interface IOfficialBackgroundWindow_Bindings
	{
		void Initialize();

		void Update();

		void StopTracking();

		void DisconnectUnloadedObject(int connectionId);
	}

	private interface IOfficialBackgroundWindow_BindingsScopeConnector
	{
		WeakReference Parent { get; set; }

		bool ContainsElement(int connectionId);

		void RegisterForElementConnection(int connectionId, IComponentConnector connector);
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	private static class XamlBindingSetters
	{
		public static void Set_Microsoft_UI_Xaml_Controls_InfoBar_IsOpen(InfoBar obj, bool value)
		{
			obj.IsOpen = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_InfoBar_Message(InfoBar obj, string value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = targetNullValue;
			}
			obj.Message = value ?? string.Empty;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_InfoBar_Severity(InfoBar obj, InfoBarSeverity value)
		{
			obj.Severity = value;
		}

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

		public static void Set_Microsoft_UI_Xaml_Controls_ToolTipService_ToolTip(DependencyObject obj, object value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = XamlBindingHelper.ConvertValue(typeof(object), targetNullValue);
			}
			ToolTipService.SetToolTip(obj, value);
		}

		public static void Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_Command(ButtonBase obj, ICommand value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = (ICommand)XamlBindingHelper.ConvertValue(typeof(ICommand), targetNullValue);
			}
			obj.Command = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_CommandParameter(ButtonBase obj, object value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = XamlBindingHelper.ConvertValue(typeof(object), targetNullValue);
			}
			obj.CommandParameter = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_Image_Source(Image obj, ImageSource value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = (ImageSource)XamlBindingHelper.ConvertValue(typeof(ImageSource), targetNullValue);
			}
			obj.Source = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(ItemsControl obj, object value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = XamlBindingHelper.ConvertValue(typeof(object), targetNullValue);
			}
			obj.ItemsSource = value;
		}

		public static void Set_Microsoft_UI_Xaml_FrameworkElement_Tag(FrameworkElement obj, object value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = XamlBindingHelper.ConvertValue(typeof(object), targetNullValue);
			}
			obj.Tag = value;
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(FufuLauncher_Views_GachaAnalysisWindow_GachaAnalysisWindow_obj30_BindingsWinRTTypeDetails))]
	private class OfficialBackgroundWindow_obj25_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, IOfficialBackgroundWindow_Bindings
	{
		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		private class OfficialBackgroundWindow_obj25_BindingsTracking
		{
			private WeakReference<OfficialBackgroundWindow_obj25_Bindings> weakRefToBindingObj;

			public OfficialBackgroundWindow_obj25_BindingsTracking(OfficialBackgroundWindow_obj25_Bindings obj)
			{
				weakRefToBindingObj = new WeakReference<OfficialBackgroundWindow_obj25_Bindings>(obj);
			}

			public OfficialBackgroundWindow_obj25_Bindings TryGetBindingObject()
			{
				OfficialBackgroundWindow_obj25_Bindings target = null;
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
				OfficialBackgroundWindow_obj25_Bindings officialBackgroundWindow_obj25_Bindings = TryGetBindingObject();
				if (officialBackgroundWindow_obj25_Bindings == null)
				{
					return;
				}
				string propertyName = e.PropertyName;
				OfficialBackgroundItem officialBackgroundItem = sender as OfficialBackgroundItem;
				if (string.IsNullOrEmpty(propertyName))
				{
					if (officialBackgroundItem != null)
					{
						officialBackgroundWindow_obj25_Bindings.Update_CurrentBadgeVisibility(officialBackgroundItem.CurrentBadgeVisibility, 1073741824);
						officialBackgroundWindow_obj25_Bindings.Update_BusyVisibility(officialBackgroundItem.BusyVisibility, 1073741824);
					}
				}
				else if (!(propertyName == "CurrentBadgeVisibility"))
				{
					if (propertyName == "BusyVisibility" && officialBackgroundItem != null)
					{
						officialBackgroundWindow_obj25_Bindings.Update_BusyVisibility(officialBackgroundItem.BusyVisibility, 1073741824);
					}
				}
				else if (officialBackgroundItem != null)
				{
					officialBackgroundWindow_obj25_Bindings.Update_CurrentBadgeVisibility(officialBackgroundItem.CurrentBadgeVisibility, 1073741824);
				}
			}

			public void UpdateChildListeners_(OfficialBackgroundItem obj)
			{
				OfficialBackgroundWindow_obj25_Bindings officialBackgroundWindow_obj25_Bindings = TryGetBindingObject();
				if (officialBackgroundWindow_obj25_Bindings != null)
				{
					if (officialBackgroundWindow_obj25_Bindings.dataRoot != null)
					{
						((INotifyPropertyChanged)officialBackgroundWindow_obj25_Bindings.dataRoot).PropertyChanged -= PropertyChanged_;
					}
					if (obj != null)
					{
						officialBackgroundWindow_obj25_Bindings.dataRoot = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_;
					}
				}
			}
		}

		private OfficialBackgroundItem dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private bool removedDataContextHandler;

		private WeakReference obj25;

		private Border obj26;

		private Button obj27;

		private ProgressRing obj28;

		private TextBlock obj29;

		private Image obj30;

		private OfficialBackgroundWindow_obj25_BindingsTracking bindingsTracking;

		public OfficialBackgroundWindow_obj25_Bindings()
		{
			bindingsTracking = new OfficialBackgroundWindow_obj25_BindingsTracking(this);
		}

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 25:
				obj25 = new WeakReference(target.As<Grid>());
				break;
			case 26:
				obj26 = target.As<Border>();
				break;
			case 27:
				obj27 = target.As<Button>();
				break;
			case 28:
				obj28 = target.As<ProgressRing>();
				break;
			case 29:
				obj29 = target.As<TextBlock>();
				break;
			case 30:
				obj30 = target.As<Image>();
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
					Grid grid = obj25.Target as Grid;
					if (grid != null)
					{
						grid.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<OfficialBackgroundItem>(), 1 << phase);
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
				dataRoot = newDataRoot.As<OfficialBackgroundItem>();
				return true;
			}
			return false;
		}

		private void Update_(OfficialBackgroundItem obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_(obj);
			if (obj != null)
			{
				if ((phase & -1073741823) != 0)
				{
					Update_CurrentBadgeVisibility(obj.CurrentBadgeVisibility, phase);
					Update_BusyVisibility(obj.BusyVisibility, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_TypeText(obj.TypeText, phase);
					Update_ThumbnailUrl(obj.ThumbnailUrl, phase);
				}
			}
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_FrameworkElement_Tag(obj27, obj, null);
			}
		}

		private void Update_CurrentBadgeVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj26, obj);
			}
		}

		private void Update_BusyVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj28, obj);
			}
		}

		private void Update_TypeText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj29, obj, null);
			}
		}

		private void Update_ThumbnailUrl(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Image_Source(obj30, (ImageSource)XamlBindingHelper.ConvertValue(typeof(ImageSource), obj), null);
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.Markup.IComponentConnector")]
	[WinRTExposedType(typeof(FufuLauncher_Views_AboutPage_AboutPage_obj1_BindingsWinRTTypeDetails))]
	private class OfficialBackgroundWindow_obj1_Bindings : IComponentConnector, IOfficialBackgroundWindow_Bindings
	{
		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		private class OfficialBackgroundWindow_obj1_BindingsTracking
		{
			private WeakReference<OfficialBackgroundWindow_obj1_Bindings> weakRefToBindingObj;

			private OfficialBackgroundViewModel cache_ViewModel;

			private OfficialBackgroundItem cache_ViewModel_SelectedItem;

			private ObservableCollection<OfficialBackgroundItem> cache_ViewModel_Backgrounds;

			public OfficialBackgroundWindow_obj1_BindingsTracking(OfficialBackgroundWindow_obj1_Bindings obj)
			{
				weakRefToBindingObj = new WeakReference<OfficialBackgroundWindow_obj1_Bindings>(obj);
			}

			public OfficialBackgroundWindow_obj1_Bindings TryGetBindingObject()
			{
				OfficialBackgroundWindow_obj1_Bindings target = null;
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
				UpdateChildListeners_ViewModel_SelectedItem(null);
				UpdateChildListeners_ViewModel_Backgrounds(null);
			}

			public void PropertyChanged_ViewModel(object sender, PropertyChangedEventArgs e)
			{
				OfficialBackgroundWindow_obj1_Bindings officialBackgroundWindow_obj1_Bindings = TryGetBindingObject();
				if (officialBackgroundWindow_obj1_Bindings == null)
				{
					return;
				}
				string propertyName = e.PropertyName;
				OfficialBackgroundViewModel officialBackgroundViewModel = sender as OfficialBackgroundViewModel;
				if (string.IsNullOrEmpty(propertyName))
				{
					if (officialBackgroundViewModel != null)
					{
						officialBackgroundWindow_obj1_Bindings.Update_ViewModel_IsStatusOpen(officialBackgroundViewModel.IsStatusOpen, 1073741824);
						officialBackgroundWindow_obj1_Bindings.Update_ViewModel_StatusMessage(officialBackgroundViewModel.StatusMessage, 1073741824);
						officialBackgroundWindow_obj1_Bindings.Update_ViewModel_StatusSeverity(officialBackgroundViewModel.StatusSeverity, 1073741824);
						officialBackgroundWindow_obj1_Bindings.Update_ViewModel_NoSelectionVisibility(officialBackgroundViewModel.NoSelectionVisibility, 1073741824);
						officialBackgroundWindow_obj1_Bindings.Update_ViewModel_DetailVisibility(officialBackgroundViewModel.DetailVisibility, 1073741824);
						officialBackgroundWindow_obj1_Bindings.Update_ViewModel_SelectedUrl(officialBackgroundViewModel.SelectedUrl, 1073741824);
						officialBackgroundWindow_obj1_Bindings.Update_ViewModel_PlayPreviewVisibility(officialBackgroundViewModel.PlayPreviewVisibility, 1073741824);
						officialBackgroundWindow_obj1_Bindings.Update_ViewModel_VideoHintVisibility(officialBackgroundViewModel.VideoHintVisibility, 1073741824);
						officialBackgroundWindow_obj1_Bindings.Update_ViewModel_PosterNoteVisibility(officialBackgroundViewModel.PosterNoteVisibility, 1073741824);
						officialBackgroundWindow_obj1_Bindings.Update_ViewModel_SelectedItem(officialBackgroundViewModel.SelectedItem, 1073741824);
						officialBackgroundWindow_obj1_Bindings.Update_ViewModel_ApplyVisibility(officialBackgroundViewModel.ApplyVisibility, 1073741824);
						officialBackgroundWindow_obj1_Bindings.Update_ViewModel_CustomBackgroundHintVisibility(officialBackgroundViewModel.CustomBackgroundHintVisibility, 1073741824);
						officialBackgroundWindow_obj1_Bindings.Update_ViewModel_PreviewButtonText(officialBackgroundViewModel.PreviewButtonText, 1073741824);
						officialBackgroundWindow_obj1_Bindings.Update_ViewModel_CurrentBadgeVisibility(officialBackgroundViewModel.CurrentBadgeVisibility, 1073741824);
						officialBackgroundWindow_obj1_Bindings.Update_ViewModel_PreviewVideoVisibility(officialBackgroundViewModel.PreviewVideoVisibility, 1073741824);
						officialBackgroundWindow_obj1_Bindings.Update_ViewModel_PreviewLoadingVisibility(officialBackgroundViewModel.PreviewLoadingVisibility, 1073741824);
						officialBackgroundWindow_obj1_Bindings.Update_ViewModel_LoadingVisibility(officialBackgroundViewModel.LoadingVisibility, 1073741824);
						officialBackgroundWindow_obj1_Bindings.Update_ViewModel_ErrorVisibility(officialBackgroundViewModel.ErrorVisibility, 1073741824);
						officialBackgroundWindow_obj1_Bindings.Update_ViewModel_EmptyVisibility(officialBackgroundViewModel.EmptyVisibility, 1073741824);
						officialBackgroundWindow_obj1_Bindings.Update_ViewModel_Backgrounds(officialBackgroundViewModel.Backgrounds, 1073741824);
						officialBackgroundWindow_obj1_Bindings.Update_ViewModel_ContentVisibility(officialBackgroundViewModel.ContentVisibility, 1073741824);
						officialBackgroundWindow_obj1_Bindings.Update_ViewModel_SummaryText(officialBackgroundViewModel.SummaryText, 1073741824);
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
						case 'I':
							if (propertyName == "IsStatusOpen" && officialBackgroundViewModel != null)
							{
								officialBackgroundWindow_obj1_Bindings.Update_ViewModel_IsStatusOpen(officialBackgroundViewModel.IsStatusOpen, 1073741824);
							}
							break;
						case 'S':
							if (propertyName == "SelectedItem" && officialBackgroundViewModel != null)
							{
								officialBackgroundWindow_obj1_Bindings.Update_ViewModel_SelectedItem(officialBackgroundViewModel.SelectedItem, 1073741824);
							}
							break;
						}
						break;
					case 21:
						switch (propertyName[0])
						{
						case 'N':
							if (propertyName == "NoSelectionVisibility" && officialBackgroundViewModel != null)
							{
								officialBackgroundWindow_obj1_Bindings.Update_ViewModel_NoSelectionVisibility(officialBackgroundViewModel.NoSelectionVisibility, 1073741824);
							}
							break;
						case 'P':
							if (propertyName == "PlayPreviewVisibility" && officialBackgroundViewModel != null)
							{
								officialBackgroundWindow_obj1_Bindings.Update_ViewModel_PlayPreviewVisibility(officialBackgroundViewModel.PlayPreviewVisibility, 1073741824);
							}
							break;
						}
						break;
					case 11:
						switch (propertyName[1])
						{
						case 'e':
							if (propertyName == "SelectedUrl" && officialBackgroundViewModel != null)
							{
								officialBackgroundWindow_obj1_Bindings.Update_ViewModel_SelectedUrl(officialBackgroundViewModel.SelectedUrl, 1073741824);
							}
							break;
						case 'a':
							if (propertyName == "Backgrounds" && officialBackgroundViewModel != null)
							{
								officialBackgroundWindow_obj1_Bindings.Update_ViewModel_Backgrounds(officialBackgroundViewModel.Backgrounds, 1073741824);
							}
							break;
						case 'u':
							if (propertyName == "SummaryText" && officialBackgroundViewModel != null)
							{
								officialBackgroundWindow_obj1_Bindings.Update_ViewModel_SummaryText(officialBackgroundViewModel.SummaryText, 1073741824);
							}
							break;
						}
						break;
					case 15:
						switch (propertyName[1])
						{
						case 'p':
							if (propertyName == "ApplyVisibility" && officialBackgroundViewModel != null)
							{
								officialBackgroundWindow_obj1_Bindings.Update_ViewModel_ApplyVisibility(officialBackgroundViewModel.ApplyVisibility, 1073741824);
							}
							break;
						case 'r':
							if (propertyName == "ErrorVisibility" && officialBackgroundViewModel != null)
							{
								officialBackgroundWindow_obj1_Bindings.Update_ViewModel_ErrorVisibility(officialBackgroundViewModel.ErrorVisibility, 1073741824);
							}
							break;
						case 'm':
							if (propertyName == "EmptyVisibility" && officialBackgroundViewModel != null)
							{
								officialBackgroundWindow_obj1_Bindings.Update_ViewModel_EmptyVisibility(officialBackgroundViewModel.EmptyVisibility, 1073741824);
							}
							break;
						}
						break;
					case 17:
						switch (propertyName[0])
						{
						case 'P':
							if (propertyName == "PreviewButtonText" && officialBackgroundViewModel != null)
							{
								officialBackgroundWindow_obj1_Bindings.Update_ViewModel_PreviewButtonText(officialBackgroundViewModel.PreviewButtonText, 1073741824);
							}
							break;
						case 'L':
							if (propertyName == "LoadingVisibility" && officialBackgroundViewModel != null)
							{
								officialBackgroundWindow_obj1_Bindings.Update_ViewModel_LoadingVisibility(officialBackgroundViewModel.LoadingVisibility, 1073741824);
							}
							break;
						case 'C':
							if (propertyName == "ContentVisibility" && officialBackgroundViewModel != null)
							{
								officialBackgroundWindow_obj1_Bindings.Update_ViewModel_ContentVisibility(officialBackgroundViewModel.ContentVisibility, 1073741824);
							}
							break;
						}
						break;
					case 22:
						switch (propertyName[0])
						{
						case 'C':
							if (propertyName == "CurrentBadgeVisibility" && officialBackgroundViewModel != null)
							{
								officialBackgroundWindow_obj1_Bindings.Update_ViewModel_CurrentBadgeVisibility(officialBackgroundViewModel.CurrentBadgeVisibility, 1073741824);
							}
							break;
						case 'P':
							if (propertyName == "PreviewVideoVisibility" && officialBackgroundViewModel != null)
							{
								officialBackgroundWindow_obj1_Bindings.Update_ViewModel_PreviewVideoVisibility(officialBackgroundViewModel.PreviewVideoVisibility, 1073741824);
							}
							break;
						}
						break;
					case 13:
						if (propertyName == "StatusMessage" && officialBackgroundViewModel != null)
						{
							officialBackgroundWindow_obj1_Bindings.Update_ViewModel_StatusMessage(officialBackgroundViewModel.StatusMessage, 1073741824);
						}
						break;
					case 14:
						if (propertyName == "StatusSeverity" && officialBackgroundViewModel != null)
						{
							officialBackgroundWindow_obj1_Bindings.Update_ViewModel_StatusSeverity(officialBackgroundViewModel.StatusSeverity, 1073741824);
						}
						break;
					case 16:
						if (propertyName == "DetailVisibility" && officialBackgroundViewModel != null)
						{
							officialBackgroundWindow_obj1_Bindings.Update_ViewModel_DetailVisibility(officialBackgroundViewModel.DetailVisibility, 1073741824);
						}
						break;
					case 19:
						if (propertyName == "VideoHintVisibility" && officialBackgroundViewModel != null)
						{
							officialBackgroundWindow_obj1_Bindings.Update_ViewModel_VideoHintVisibility(officialBackgroundViewModel.VideoHintVisibility, 1073741824);
						}
						break;
					case 20:
						if (propertyName == "PosterNoteVisibility" && officialBackgroundViewModel != null)
						{
							officialBackgroundWindow_obj1_Bindings.Update_ViewModel_PosterNoteVisibility(officialBackgroundViewModel.PosterNoteVisibility, 1073741824);
						}
						break;
					case 30:
						if (propertyName == "CustomBackgroundHintVisibility" && officialBackgroundViewModel != null)
						{
							officialBackgroundWindow_obj1_Bindings.Update_ViewModel_CustomBackgroundHintVisibility(officialBackgroundViewModel.CustomBackgroundHintVisibility, 1073741824);
						}
						break;
					case 24:
						if (propertyName == "PreviewLoadingVisibility" && officialBackgroundViewModel != null)
						{
							officialBackgroundWindow_obj1_Bindings.Update_ViewModel_PreviewLoadingVisibility(officialBackgroundViewModel.PreviewLoadingVisibility, 1073741824);
						}
						break;
					case 18:
					case 23:
					case 25:
					case 26:
					case 27:
					case 28:
					case 29:
						break;
					}
				}
			}

			public void UpdateChildListeners_ViewModel(OfficialBackgroundViewModel obj)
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

			public void PropertyChanged_ViewModel_SelectedItem(object sender, PropertyChangedEventArgs e)
			{
				OfficialBackgroundWindow_obj1_Bindings officialBackgroundWindow_obj1_Bindings = TryGetBindingObject();
				if (officialBackgroundWindow_obj1_Bindings == null)
				{
					return;
				}
				string propertyName = e.PropertyName;
				OfficialBackgroundItem officialBackgroundItem = sender as OfficialBackgroundItem;
				if (string.IsNullOrEmpty(propertyName))
				{
					if (officialBackgroundItem != null)
					{
						officialBackgroundWindow_obj1_Bindings.Update_ViewModel_SelectedItem_TypeText(officialBackgroundItem.TypeText, 1073741824);
						officialBackgroundWindow_obj1_Bindings.Update_ViewModel_SelectedItem_ThumbnailUrl(officialBackgroundItem.ThumbnailUrl, 1073741824);
					}
				}
				else if (!(propertyName == "TypeText"))
				{
					if (propertyName == "ThumbnailUrl" && officialBackgroundItem != null)
					{
						officialBackgroundWindow_obj1_Bindings.Update_ViewModel_SelectedItem_ThumbnailUrl(officialBackgroundItem.ThumbnailUrl, 1073741824);
					}
				}
				else if (officialBackgroundItem != null)
				{
					officialBackgroundWindow_obj1_Bindings.Update_ViewModel_SelectedItem_TypeText(officialBackgroundItem.TypeText, 1073741824);
				}
			}

			public void UpdateChildListeners_ViewModel_SelectedItem(OfficialBackgroundItem obj)
			{
				if (obj != cache_ViewModel_SelectedItem)
				{
					if (cache_ViewModel_SelectedItem != null)
					{
						((INotifyPropertyChanged)cache_ViewModel_SelectedItem).PropertyChanged -= PropertyChanged_ViewModel_SelectedItem;
						cache_ViewModel_SelectedItem = null;
					}
					if (obj != null)
					{
						cache_ViewModel_SelectedItem = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_ViewModel_SelectedItem;
					}
				}
			}

			public void PropertyChanged_ViewModel_Backgrounds(object sender, PropertyChangedEventArgs e)
			{
				if (TryGetBindingObject() != null)
				{
					string.IsNullOrEmpty(e.PropertyName);
				}
			}

			public void CollectionChanged_ViewModel_Backgrounds(object sender, NotifyCollectionChangedEventArgs e)
			{
				TryGetBindingObject();
			}

			public void UpdateChildListeners_ViewModel_Backgrounds(ObservableCollection<OfficialBackgroundItem> obj)
			{
				if (obj != cache_ViewModel_Backgrounds)
				{
					if (cache_ViewModel_Backgrounds != null)
					{
						((INotifyPropertyChanged)cache_ViewModel_Backgrounds).PropertyChanged -= PropertyChanged_ViewModel_Backgrounds;
						((INotifyCollectionChanged)cache_ViewModel_Backgrounds).CollectionChanged -= CollectionChanged_ViewModel_Backgrounds;
						cache_ViewModel_Backgrounds = null;
					}
					if (obj != null)
					{
						cache_ViewModel_Backgrounds = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_ViewModel_Backgrounds;
						((INotifyCollectionChanged)obj).CollectionChanged += CollectionChanged_ViewModel_Backgrounds;
					}
				}
			}

			public void RegisterTwoWayListener_4(InfoBar sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(InfoBar.IsOpenProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_4_IsOpen();
				});
			}
		}

		private OfficialBackgroundWindow dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private InfoBar obj4;

		private TextBlock obj5;

		private ScrollViewer obj6;

		private TextBlock obj7;

		private Button obj8;

		private TextBlock obj9;

		private TextBlock obj10;

		private Button obj11;

		private Button obj12;

		private TextBlock obj13;

		private TextBlock obj14;

		private Border obj15;

		private TextBlock obj16;

		private Image obj17;

		private MediaPlayerElement obj18;

		private ProgressRing obj19;

		private StackPanel obj20;

		private StackPanel obj21;

		private StackPanel obj22;

		private GridView obj23;

		private Button obj31;

		private Button obj32;

		private Button obj33;

		private TextBlock obj34;

		private OfficialBackgroundWindow_obj1_BindingsTracking bindingsTracking;

		public OfficialBackgroundWindow_obj1_Bindings()
		{
			bindingsTracking = new OfficialBackgroundWindow_obj1_BindingsTracking(this);
		}

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 4:
				obj4 = target.As<InfoBar>();
				bindingsTracking.RegisterTwoWayListener_4(obj4);
				break;
			case 5:
				obj5 = target.As<TextBlock>();
				break;
			case 6:
				obj6 = target.As<ScrollViewer>();
				break;
			case 7:
				obj7 = target.As<TextBlock>();
				break;
			case 8:
				obj8 = target.As<Button>();
				break;
			case 9:
				obj9 = target.As<TextBlock>();
				break;
			case 10:
				obj10 = target.As<TextBlock>();
				break;
			case 11:
				obj11 = target.As<Button>();
				break;
			case 12:
				obj12 = target.As<Button>();
				break;
			case 13:
				obj13 = target.As<TextBlock>();
				break;
			case 14:
				obj14 = target.As<TextBlock>();
				break;
			case 15:
				obj15 = target.As<Border>();
				break;
			case 16:
				obj16 = target.As<TextBlock>();
				break;
			case 17:
				obj17 = target.As<Image>();
				break;
			case 18:
				obj18 = target.As<MediaPlayerElement>();
				break;
			case 19:
				obj19 = target.As<ProgressRing>();
				break;
			case 20:
				obj20 = target.As<StackPanel>();
				break;
			case 21:
				obj21 = target.As<StackPanel>();
				break;
			case 22:
				obj22 = target.As<StackPanel>();
				break;
			case 23:
				obj23 = target.As<GridView>();
				break;
			case 31:
				obj31 = target.As<Button>();
				break;
			case 32:
				obj32 = target.As<Button>();
				break;
			case 33:
				obj33 = target.As<Button>();
				break;
			case 34:
				obj34 = target.As<TextBlock>();
				break;
			case 24:
			case 25:
			case 26:
			case 27:
			case 28:
			case 29:
			case 30:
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
				dataRoot = newDataRoot.As<OfficialBackgroundWindow>();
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

		private void Update_(OfficialBackgroundWindow obj, int phase)
		{
			if (obj != null && (phase & -1073741823) != 0)
			{
				Update_ViewModel(obj.ViewModel, phase);
			}
		}

		private void Update_ViewModel(OfficialBackgroundViewModel obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_ViewModel(obj);
			if (obj != null)
			{
				if ((phase & -1073741823) != 0)
				{
					Update_ViewModel_IsStatusOpen(obj.IsStatusOpen, phase);
					Update_ViewModel_StatusMessage(obj.StatusMessage, phase);
					Update_ViewModel_StatusSeverity(obj.StatusSeverity, phase);
					Update_ViewModel_NoSelectionVisibility(obj.NoSelectionVisibility, phase);
					Update_ViewModel_DetailVisibility(obj.DetailVisibility, phase);
					Update_ViewModel_SelectedUrl(obj.SelectedUrl, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_ViewModel_ToggleVideoPreviewCommand(obj.ToggleVideoPreviewCommand, phase);
				}
				if ((phase & -1073741823) != 0)
				{
					Update_ViewModel_PlayPreviewVisibility(obj.PlayPreviewVisibility, phase);
					Update_ViewModel_VideoHintVisibility(obj.VideoHintVisibility, phase);
					Update_ViewModel_PosterNoteVisibility(obj.PosterNoteVisibility, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_ViewModel_ApplyToHomepageCommand(obj.ApplyToHomepageCommand, phase);
				}
				if ((phase & -1073741823) != 0)
				{
					Update_ViewModel_SelectedItem(obj.SelectedItem, phase);
					Update_ViewModel_ApplyVisibility(obj.ApplyVisibility, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_ViewModel_SaveCommand(obj.SaveCommand, phase);
				}
				if ((phase & -1073741823) != 0)
				{
					Update_ViewModel_CustomBackgroundHintVisibility(obj.CustomBackgroundHintVisibility, phase);
					Update_ViewModel_PreviewButtonText(obj.PreviewButtonText, phase);
					Update_ViewModel_CurrentBadgeVisibility(obj.CurrentBadgeVisibility, phase);
					Update_ViewModel_PreviewVideoVisibility(obj.PreviewVideoVisibility, phase);
					Update_ViewModel_PreviewLoadingVisibility(obj.PreviewLoadingVisibility, phase);
					Update_ViewModel_LoadingVisibility(obj.LoadingVisibility, phase);
					Update_ViewModel_ErrorVisibility(obj.ErrorVisibility, phase);
					Update_ViewModel_EmptyVisibility(obj.EmptyVisibility, phase);
					Update_ViewModel_Backgrounds(obj.Backgrounds, phase);
					Update_ViewModel_ContentVisibility(obj.ContentVisibility, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_ViewModel_LoadCommand(obj.LoadCommand, phase);
				}
				if ((phase & -1073741823) != 0)
				{
					Update_ViewModel_SummaryText(obj.SummaryText, phase);
				}
			}
		}

		private void Update_ViewModel_IsStatusOpen(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_InfoBar_IsOpen(obj4, obj);
			}
		}

		private void Update_ViewModel_StatusMessage(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_InfoBar_Message(obj4, obj, null);
			}
		}

		private void Update_ViewModel_StatusSeverity(InfoBarSeverity obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_InfoBar_Severity(obj4, obj);
			}
		}

		private void Update_ViewModel_NoSelectionVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj5, obj);
			}
		}

		private void Update_ViewModel_DetailVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj6, obj);
			}
		}

		private void Update_ViewModel_SelectedUrl(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj7, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToolTipService_ToolTip(obj7, obj, null);
			}
		}

		private void Update_ViewModel_ToggleVideoPreviewCommand(IAsyncRelayCommand obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_Command(obj8, obj, null);
			}
		}

		private void Update_ViewModel_PlayPreviewVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj8, obj);
			}
		}

		private void Update_ViewModel_VideoHintVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj9, obj);
			}
		}

		private void Update_ViewModel_PosterNoteVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj10, obj);
			}
		}

		private void Update_ViewModel_ApplyToHomepageCommand(IAsyncRelayCommand<OfficialBackgroundItem> obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_Command(obj11, obj, null);
			}
		}

		private void Update_ViewModel_SelectedItem(OfficialBackgroundItem obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_ViewModel_SelectedItem(obj);
			if (obj != null && (phase & -1073741823) != 0)
			{
				Update_ViewModel_SelectedItem_TypeText(obj.TypeText, phase);
				Update_ViewModel_SelectedItem_ThumbnailUrl(obj.ThumbnailUrl, phase);
			}
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_CommandParameter(obj11, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_CommandParameter(obj12, obj, null);
			}
		}

		private void Update_ViewModel_ApplyVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj11, obj);
			}
		}

		private void Update_ViewModel_SaveCommand(IAsyncRelayCommand<OfficialBackgroundItem> obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_Command(obj12, obj, null);
			}
		}

		private void Update_ViewModel_CustomBackgroundHintVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj13, obj);
			}
		}

		private void Update_ViewModel_PreviewButtonText(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj14, obj, null);
			}
		}

		private void Update_ViewModel_CurrentBadgeVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj15, obj);
			}
		}

		private void Update_ViewModel_SelectedItem_TypeText(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj16, obj, null);
			}
		}

		private void Update_ViewModel_SelectedItem_ThumbnailUrl(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Image_Source(obj17, (ImageSource)XamlBindingHelper.ConvertValue(typeof(ImageSource), obj), null);
			}
		}

		private void Update_ViewModel_PreviewVideoVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj18, obj);
			}
		}

		private void Update_ViewModel_PreviewLoadingVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj19, obj);
			}
		}

		private void Update_ViewModel_LoadingVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj20, obj);
			}
		}

		private void Update_ViewModel_ErrorVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj21, obj);
			}
		}

		private void Update_ViewModel_EmptyVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj22, obj);
			}
		}

		private void Update_ViewModel_Backgrounds(ObservableCollection<OfficialBackgroundItem> obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_ViewModel_Backgrounds(obj);
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj23, obj, null);
			}
		}

		private void Update_ViewModel_ContentVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj23, obj);
			}
		}

		private void Update_ViewModel_LoadCommand(IAsyncRelayCommand obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_Command(obj31, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_Command(obj32, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_Command(obj33, obj, null);
			}
		}

		private void Update_ViewModel_SummaryText(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj34, obj, null);
			}
		}

		private void UpdateTwoWay_4_IsOpen()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.IsStatusOpen = obj4.IsOpen;
			}
		}
	}

	private static OfficialBackgroundWindow? _current;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid RootGrid;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid AppTitleBar;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private MediaPlayerElement VideoPreviewElement;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private bool _contentLoaded;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private IOfficialBackgroundWindow_Bindings Bindings;

	public OfficialBackgroundViewModel ViewModel { get; }

	public static void ShowOrActivate()
	{
		if (_current != null)
		{
			_current.Activate();
			return;
		}
		OfficialBackgroundWindow officialBackgroundWindow = new OfficialBackgroundWindow();
		officialBackgroundWindow.Closed += delegate
		{
			_current = null;
		};
		_current = officialBackgroundWindow;
		officialBackgroundWindow.Activate();
	}

	public OfficialBackgroundWindow()
	{
		ViewModel = new OfficialBackgroundViewModel(this);
		InitializeComponent();
		base.ExtendsContentIntoTitleBar = true;
		SetTitleBar(AppTitleBar);
		ViewModel.PropertyChanged += OnViewModelPropertyChanged;
		base.Closed += OnWindowClosed;
		ConfigureWindow();
		ApplyThemeAndTitleBar();
		ApplyBackdropFromSettingsAsync();
		ViewModel.LoadCommand.Execute(null);
	}

	private void ConfigureWindow()
	{
		try
		{
			AppWindow appWindow = base.AppWindow;
			if (!(appWindow == null))
			{
				string text = Path.Combine(AppContext.BaseDirectory, "Assets", "WindowIcon.ico");
				if (File.Exists(text))
				{
					appWindow.SetIcon(text);
				}
				SizeInt32 size = new SizeInt32(1120, 760);
				appWindow.Resize(size);
				WindowManagerHelper.CenterWindowOnScreen(appWindow, size.Width, size.Height);
				if (appWindow.Presenter is OverlappedPresenter overlappedPresenter)
				{
					overlappedPresenter.PreferredMinimumWidth = 940;
					overlappedPresenter.PreferredMinimumHeight = 620;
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

	private async Task ApplyBackdropFromSettingsAsync()
	{
		try
		{
			object obj = await App.GetService<ILocalSettingsService>().ReadSettingAsync("WindowBackdrop");
			WindowBackdropType windowBackdropType = ((obj == null) ? WindowBackdropType.Acrylic : ((WindowBackdropType)Convert.ToInt32(obj)));
			if (windowBackdropType == WindowBackdropType.None)
			{
				bool flag = RootGrid.ActualTheme == ElementTheme.Dark;
				RootGrid.Background = new SolidColorBrush(flag ? Color.FromArgb(byte.MaxValue, 32, 32, 32) : Color.FromArgb(byte.MaxValue, 243, 243, 243));
			}
			else
			{
				base.SystemBackdrop = ((windowBackdropType == WindowBackdropType.Mica) ? ((SystemBackdrop)new MicaBackdrop()) : ((SystemBackdrop)new DesktopAcrylicBackdrop()));
			}
		}
		catch (Exception)
		{
		}
	}

	private void OnViewModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName != "PreviewPlayer")
		{
			return;
		}
		try
		{
			VideoPreviewElement.SetMediaPlayer(ViewModel.PreviewPlayer);
		}
		catch (Exception)
		{
		}
	}

	private void BackgroundGridView_ItemClick(object sender, ItemClickEventArgs e)
	{
		if (e.ClickedItem is OfficialBackgroundItem selectedItem)
		{
			ViewModel.SelectedItem = selectedItem;
		}
	}

	private async void QuickSave_Click(object sender, RoutedEventArgs e)
	{
		if (sender is Button { Tag: OfficialBackgroundItem tag })
		{
			await ViewModel.SaveCommand.ExecuteAsync(tag);
		}
	}

	private void BackgroundThumbnail_ImageOpened(object sender, RoutedEventArgs e)
	{
		if (sender is Image image)
		{
			image.Visibility = Visibility.Visible;
		}
	}

	private void BackgroundThumbnail_ImageFailed(object sender, RoutedEventArgs e)
	{
		if (sender is Image image)
		{
			image.Visibility = Visibility.Collapsed;
		}
	}

	private void PreviewImage_ImageFailed(object sender, RoutedEventArgs e)
	{
		if (sender is Image image)
		{
			image.Visibility = Visibility.Collapsed;
		}
	}

	private void OnWindowClosed(object sender, WindowEventArgs args)
	{
		try
		{
			VideoPreviewElement.SetMediaPlayer(null);
		}
		catch (Exception)
		{
		}
		ViewModel.Cleanup();
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///Views/Windows/OfficialBackgroundWindow.xaml");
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
		case 17:
			target.As<Image>().ImageFailed += PreviewImage_ImageFailed;
			break;
		case 18:
			VideoPreviewElement = target.As<MediaPlayerElement>();
			break;
		case 23:
			target.As<GridView>().ItemClick += BackgroundGridView_ItemClick;
			break;
		case 27:
			target.As<Button>().Click += QuickSave_Click;
			break;
		case 30:
		{
			Image image = target.As<Image>();
			image.ImageFailed += BackgroundThumbnail_ImageFailed;
			image.ImageOpened += BackgroundThumbnail_ImageOpened;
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
		switch (connectionId)
		{
		case 1:
		{
			Window obj = (Window)target;
			OfficialBackgroundWindow_obj1_Bindings officialBackgroundWindow_obj1_Bindings = new OfficialBackgroundWindow_obj1_Bindings();
			result = officialBackgroundWindow_obj1_Bindings;
			officialBackgroundWindow_obj1_Bindings.SetDataRoot(this);
			Bindings = officialBackgroundWindow_obj1_Bindings;
			obj.Activated += officialBackgroundWindow_obj1_Bindings.Activated;
			break;
		}
		case 25:
		{
			Grid grid = (Grid)target;
			OfficialBackgroundWindow_obj25_Bindings officialBackgroundWindow_obj25_Bindings = new OfficialBackgroundWindow_obj25_Bindings();
			result = officialBackgroundWindow_obj25_Bindings;
			officialBackgroundWindow_obj25_Bindings.SetDataRoot(grid.DataContext);
			grid.DataContextChanged += officialBackgroundWindow_obj25_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(grid, officialBackgroundWindow_obj25_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(grid, officialBackgroundWindow_obj25_Bindings);
			break;
		}
		}
		return result;
	}
}
