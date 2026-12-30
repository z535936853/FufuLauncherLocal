using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using FufuLauncher.Contracts.Services;
using FufuLauncher.Helpers;
using FufuLauncher.Models.GameServer;
using FufuLauncher.Services;
using FufuLauncher.Services.GameServer;
using Microsoft.UI;
using Microsoft.UI.Composition.SystemBackdrops;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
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
public sealed class CutsceneResourcesWindow : Window, IComponentConnector
{
	private sealed record MediaTool(string FileName, string Setting, string TitleKey, string HintKey, string DownloadKey, string Website);

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private interface ICutsceneResourcesWindow_Bindings
	{
		void Initialize();

		void Update();

		void StopTracking();

		void DisconnectUnloadedObject(int connectionId);
	}

	private interface ICutsceneResourcesWindow_BindingsScopeConnector
	{
		WeakReference Parent { get; set; }

		bool ContainsElement(int connectionId);

		void RegisterForElementConnection(int connectionId, IComponentConnector connector);
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	private static class XamlBindingSetters
	{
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

		public static void Set_Microsoft_UI_Xaml_Controls_Control_IsEnabled(Control obj, bool value)
		{
			obj.IsEnabled = value;
		}

		public static void Set_Microsoft_UI_Xaml_Automation_AutomationProperties_Name(DependencyObject obj, string value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = targetNullValue;
			}
			AutomationProperties.SetName(obj, value);
		}

		public static void Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(TextBlock obj, string value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = targetNullValue;
			}
			obj.Text = value ?? string.Empty;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_FontIcon_Glyph(FontIcon obj, string value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = targetNullValue;
			}
			obj.Glyph = value ?? string.Empty;
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(FufuLauncher_Views_GachaAnalysisWindow_GachaAnalysisWindow_obj30_BindingsWinRTTypeDetails))]
	private class CutsceneResourcesWindow_obj22_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, ICutsceneResourcesWindow_Bindings
	{
		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		private class CutsceneResourcesWindow_obj22_BindingsTracking
		{
			private WeakReference<CutsceneResourcesWindow_obj22_Bindings> weakRefToBindingObj;

			public CutsceneResourcesWindow_obj22_BindingsTracking(CutsceneResourcesWindow_obj22_Bindings obj)
			{
				weakRefToBindingObj = new WeakReference<CutsceneResourcesWindow_obj22_Bindings>(obj);
			}

			public CutsceneResourcesWindow_obj22_Bindings TryGetBindingObject()
			{
				CutsceneResourcesWindow_obj22_Bindings target = null;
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
				CutsceneResourcesWindow_obj22_Bindings cutsceneResourcesWindow_obj22_Bindings = TryGetBindingObject();
				if (cutsceneResourcesWindow_obj22_Bindings == null)
				{
					return;
				}
				string propertyName = e.PropertyName;
				CutsceneChapterRow cutsceneChapterRow = sender as CutsceneChapterRow;
				if (string.IsNullOrEmpty(propertyName))
				{
					if (cutsceneChapterRow != null)
					{
						cutsceneResourcesWindow_obj22_Bindings.Update_ProtectionHint(cutsceneChapterRow.ProtectionHint, 1073741824);
						cutsceneResourcesWindow_obj22_Bindings.Update_RowsVisibility(cutsceneChapterRow.RowsVisibility, 1073741824);
						cutsceneResourcesWindow_obj22_Bindings.Update_IsKept(cutsceneChapterRow.IsKept, 1073741824);
						cutsceneResourcesWindow_obj22_Bindings.Update_CanToggle(cutsceneChapterRow.CanToggle, 1073741824);
						cutsceneResourcesWindow_obj22_Bindings.Update_ExportChapterVisibility(cutsceneChapterRow.ExportChapterVisibility, 1073741824);
						cutsceneResourcesWindow_obj22_Bindings.Update_ExpandChevronGlyph(cutsceneChapterRow.ExpandChevronGlyph, 1073741824);
						cutsceneResourcesWindow_obj22_Bindings.Update_ReleaseVisibility(cutsceneChapterRow.ReleaseVisibility, 1073741824);
						cutsceneResourcesWindow_obj22_Bindings.Update_CountVisibility(cutsceneChapterRow.CountVisibility, 1073741824);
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
					case 14:
						switch (propertyName[0])
						{
						case 'P':
							if (propertyName == "ProtectionHint" && cutsceneChapterRow != null)
							{
								cutsceneResourcesWindow_obj22_Bindings.Update_ProtectionHint(cutsceneChapterRow.ProtectionHint, 1073741824);
							}
							break;
						case 'R':
							if (propertyName == "RowsVisibility" && cutsceneChapterRow != null)
							{
								cutsceneResourcesWindow_obj22_Bindings.Update_RowsVisibility(cutsceneChapterRow.RowsVisibility, 1073741824);
							}
							break;
						}
						break;
					case 6:
						if (propertyName == "IsKept" && cutsceneChapterRow != null)
						{
							cutsceneResourcesWindow_obj22_Bindings.Update_IsKept(cutsceneChapterRow.IsKept, 1073741824);
						}
						break;
					case 9:
						if (propertyName == "CanToggle" && cutsceneChapterRow != null)
						{
							cutsceneResourcesWindow_obj22_Bindings.Update_CanToggle(cutsceneChapterRow.CanToggle, 1073741824);
						}
						break;
					case 23:
						if (propertyName == "ExportChapterVisibility" && cutsceneChapterRow != null)
						{
							cutsceneResourcesWindow_obj22_Bindings.Update_ExportChapterVisibility(cutsceneChapterRow.ExportChapterVisibility, 1073741824);
						}
						break;
					case 18:
						if (propertyName == "ExpandChevronGlyph" && cutsceneChapterRow != null)
						{
							cutsceneResourcesWindow_obj22_Bindings.Update_ExpandChevronGlyph(cutsceneChapterRow.ExpandChevronGlyph, 1073741824);
						}
						break;
					case 17:
						if (propertyName == "ReleaseVisibility" && cutsceneChapterRow != null)
						{
							cutsceneResourcesWindow_obj22_Bindings.Update_ReleaseVisibility(cutsceneChapterRow.ReleaseVisibility, 1073741824);
						}
						break;
					case 15:
						if (propertyName == "CountVisibility" && cutsceneChapterRow != null)
						{
							cutsceneResourcesWindow_obj22_Bindings.Update_CountVisibility(cutsceneChapterRow.CountVisibility, 1073741824);
						}
						break;
					}
				}
			}

			public void UpdateChildListeners_(CutsceneChapterRow obj)
			{
				CutsceneResourcesWindow_obj22_Bindings cutsceneResourcesWindow_obj22_Bindings = TryGetBindingObject();
				if (cutsceneResourcesWindow_obj22_Bindings != null)
				{
					if (cutsceneResourcesWindow_obj22_Bindings.dataRoot != null)
					{
						((INotifyPropertyChanged)cutsceneResourcesWindow_obj22_Bindings.dataRoot).PropertyChanged -= PropertyChanged_;
					}
					if (obj != null)
					{
						cutsceneResourcesWindow_obj22_Bindings.dataRoot = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_;
					}
				}
			}
		}

		private CutsceneChapterRow dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private bool removedDataContextHandler;

		private WeakReference obj22;

		private Grid obj23;

		private CheckBox obj27;

		private Button obj28;

		private Button obj29;

		private FontIcon obj30;

		private TextBlock obj31;

		private TextBlock obj32;

		private TextBlock obj33;

		private TextBlock obj34;

		private TextBlock obj35;

		private CutsceneResourcesWindow_obj22_BindingsTracking bindingsTracking;

		public CutsceneResourcesWindow_obj22_Bindings()
		{
			bindingsTracking = new CutsceneResourcesWindow_obj22_BindingsTracking(this);
		}

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 22:
				obj22 = new WeakReference(target.As<Grid>());
				break;
			case 23:
				obj23 = target.As<Grid>();
				break;
			case 27:
				obj27 = target.As<CheckBox>();
				break;
			case 28:
				obj28 = target.As<Button>();
				break;
			case 29:
				obj29 = target.As<Button>();
				break;
			case 30:
				obj30 = target.As<FontIcon>();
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
			case 24:
			case 25:
			case 26:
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
					Grid grid = obj22.Target as Grid;
					if (grid != null)
					{
						grid.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<CutsceneChapterRow>(), 1 << phase);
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
				dataRoot = newDataRoot.As<CutsceneChapterRow>();
				return true;
			}
			return false;
		}

		private void Update_(CutsceneChapterRow obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_(obj);
			if (obj != null)
			{
				if ((phase & -1073741823) != 0)
				{
					Update_ProtectionHint(obj.ProtectionHint, phase);
					Update_RowsVisibility(obj.RowsVisibility, phase);
					Update_IsKept(obj.IsKept, phase);
					Update_CanToggle(obj.CanToggle, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_Title(obj.Title, phase);
				}
				if ((phase & -1073741823) != 0)
				{
					Update_ExportChapterVisibility(obj.ExportChapterVisibility, phase);
					Update_ExpandChevronGlyph(obj.ExpandChevronGlyph, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_ReleaseLabel(obj.ReleaseLabel, phase);
				}
				if ((phase & -1073741823) != 0)
				{
					Update_ReleaseVisibility(obj.ReleaseVisibility, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_TypeLabel(obj.TypeLabel, phase);
					Update_SizeLabel(obj.SizeLabel, phase);
					Update_CountLabel(obj.CountLabel, phase);
				}
				if ((phase & -1073741823) != 0)
				{
					Update_CountVisibility(obj.CountVisibility, phase);
				}
			}
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_FrameworkElement_Tag(obj28, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_FrameworkElement_Tag(obj29, obj, null);
			}
		}

		private void Update_ProtectionHint(string obj, int phase)
		{
			if ((phase & -1073741823) != 0 && obj22.Target as Grid != null)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToolTipService_ToolTip(obj22.Target as Grid, obj, null);
			}
		}

		private void Update_RowsVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj23, obj);
			}
		}

		private void Update_IsKept(bool? obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ToggleButton_IsChecked(obj27, obj, null);
			}
		}

		private void Update_CanToggle(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Control_IsEnabled(obj27, obj);
			}
		}

		private void Update_Title(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Automation_AutomationProperties_Name(obj27, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Automation_AutomationProperties_Name(obj28, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj31, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToolTipService_ToolTip(obj31, obj, null);
			}
		}

		private void Update_ExportChapterVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj29, obj);
			}
		}

		private void Update_ExpandChevronGlyph(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_FontIcon_Glyph(obj30, obj, null);
			}
		}

		private void Update_ReleaseLabel(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj32, obj, null);
			}
		}

		private void Update_ReleaseVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj32, obj);
			}
		}

		private void Update_TypeLabel(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj33, obj, null);
			}
		}

		private void Update_SizeLabel(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj34, obj, null);
			}
		}

		private void Update_CountLabel(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj35, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToolTipService_ToolTip(obj35, obj, null);
			}
		}

		private void Update_CountVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj35, obj);
			}
		}
	}

	private static readonly MediaTool Charlotte = new MediaTool("charlotte-cli.exe", "CutsceneDecoderPath", "Cutscene_ChooseDecoder", "Cutscene_DecoderHint", "Cutscene_DecoderDownloads", "https://github.com/The-Steambird/charlotte/releases");

	private static readonly MediaTool Ffmpeg = new MediaTool("ffmpeg.exe", "CutsceneFfmpegPath", "Cutscene_ChooseFfmpeg", "Cutscene_FfmpegHint", "Cutscene_FfmpegDownloads", "https://ffmpeg.org/download.html#build-windows");

	private static CutsceneResourcesWindow? _instance;

	private readonly GameUpdateService _service = App.GetService<GameUpdateService>();

	private CutsceneCatalog? _catalog;

	private CutsceneNameCatalog? _nameCatalog;

	private List<CutsceneResourceRow> _items = new List<CutsceneResourceRow>();

	private List<CutsceneChapterRow> _chapters = new List<CutsceneChapterRow>();

	private CutsceneCategory? _category;

	private CancellationTokenSource? _work;

	private bool _busy;

	private bool _closed;

	private bool _batchSelection;

	private bool _updatingFilters;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid RootGrid;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid AppTitleBar;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid ManagementHeader;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid CatalogSetup;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid ManagementList;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private InfoBar Notice;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Border Footer;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid ChangeActions;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid OperationProgress;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button CancelButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ProgressBar WorkProgress;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock WorkStatus;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button ApplyButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private CheckBox StubLockProtectionCheck;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock DownloadText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock RemovalText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ListView ChapterList;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock EmptyText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private CheckBox KeepVisible;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button ExpandButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private FontIcon ExpandButtonIcon;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock ExpandButtonText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock VisibleSummary;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button FetchCatalogButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button ImportCatalogButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private SelectorBar Filters;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ComboBox ResourceScopeFilter;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ComboBox AudioLanguageFilter;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ComboBox SortDirection;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ToggleButton PendingOnlyButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private CheckBox ShowReleaseVersion;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private CheckBox ShowClipCount;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private CheckBox ShowPlaybackExport;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private AutoSuggestBox SearchBox;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private DropDownButton TravelerButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private DropDownButton ResourceActionsButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private MenuFlyoutItem LockCleanedItem;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private MenuFlyoutItem UnlockCleanedItem;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private MenuFlyoutSeparator MediaToolsSeparator;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private MenuFlyoutItem AutoSetupToolsItem;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private MenuFlyoutItem ChooseDecoderItem;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private MenuFlyoutItem ChooseFfmpegItem;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private MenuFlyoutItem ClearPreviewCacheItem;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private MenuFlyoutItem RemoveAetherItem;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private MenuFlyoutItem RemoveLumineItem;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private MenuFlyoutItem ClearTravelerItem;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private MenuFlyoutItem QueueLinkedAudioItem;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private MenuFlyoutSubItem QueueAudioByLangSubMenu;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private MenuFlyoutItem QueueChineseAudioItem;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private MenuFlyoutItem QueueEnglishAudioItem;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private MenuFlyoutItem QueueJapaneseAudioItem;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private MenuFlyoutItem QueueKoreanAudioItem;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ColumnDefinition RetainedColumn;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ColumnDefinition RemovalColumn;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ColumnDefinition DownloadColumn;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ColumnDefinition AbsentColumn;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button QuickCatalogUpdateLink;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button RefreshButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock GameVersionText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock InstallSummary;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock NetChangeText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private bool _contentLoaded;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ICutsceneResourcesWindow_Bindings Bindings;

	private bool ShowMediaActions => ShowPlaybackExport.IsChecked == true;

	private async void OnUpdateNameCatalogClick(object sender, RoutedEventArgs args)
	{
		await RunResourceActionAsync("Cutscene_CatalogUpdating", ((object)_nameCatalog == null) ? "Cutscene_CatalogFetchFailed" : "Cutscene_CatalogUpdateFailed", async delegate(CancellationToken token)
		{
			Progress<string> status = new Progress<string>(delegate(string stage)
			{
				if (!_closed && _busy && !token.IsCancellationRequested)
				{
					WorkStatus.Text = stage;
				}
			});
			CutsceneCatalogUpdateResult result = await CutsceneNameCatalogStore.UpdateAsync(App.GetService<SophonBuildClient>(), _catalog?.Scheme, status, token);
			if (!_closed)
			{
				bool flag = result.Updated || (object)_nameCatalog == null || result.Catalog.IsNewerThan(_nameCatalog);
				if (flag)
				{
					flag = !(await RefreshAfterCatalogChangeAsync(result.Catalog, token));
				}
				if (!flag)
				{
					string resourceKey = (result.Updated ? "Cutscene_CatalogUpdated" : "Cutscene_CatalogCurrent");
					ShowNotice(result.Updated ? InfoBarSeverity.Success : InfoBarSeverity.Informational, string.Format(resourceKey.GetLocalized(), result.Catalog.GameVersion));
				}
			}
		});
	}

	private async void OnImportCatalogClick(object sender, RoutedEventArgs args)
	{
		await RunResourceActionAsync(null, "Cutscene_CatalogImportFailed", async delegate(CancellationToken token)
		{
			(string, string[])[] filters = new(string, string[])[1] { ("Cutscene_CatalogImport".GetLocalized(), new string[1] { "*.json" }) };
			string text = await FilePickerService.PickOpenFileAsync(this, filters, null, delegate
			{
				ShowNotice(InfoBarSeverity.Error, "FilePicker_CannotOpen".GetLocalized());
			});
			if (text != null && !_closed)
			{
				CutsceneCatalogUpdateResult result = await CutsceneNameCatalogStore.ImportFromFileAsync(text, token);
				bool flag = _closed;
				if (!flag)
				{
					flag = !(await RefreshAfterCatalogChangeAsync(result.Catalog, token));
				}
				if (!flag)
				{
					ShowNotice(InfoBarSeverity.Success, string.Format("Cutscene_CatalogUpdated".GetLocalized(), result.Catalog.GameVersion));
				}
			}
		});
	}

	private async Task<bool> RefreshAfterCatalogChangeAsync(CutsceneNameCatalog names, CancellationToken token)
	{
		_nameCatalog = names;
		SetBusy(busy: true, "Cutscene_Scanning".GetLocalized());
		try
		{
			CutsceneCatalog refreshed = null;
			CutsceneCatalog current = _catalog;
			if ((object)current != null)
			{
				refreshed = await Task.Run(() => _service.RebuildCutsceneAssociations(current, names, token), token);
			}
			else
			{
				string gameDir = await GetGameDirectoryAsync();
				if (gameDir != null)
				{
					refreshed = await Task.Run(() => _service.ScanCutscenesAsync(gameDir, names, token), token);
				}
			}
			if (_closed)
			{
				return false;
			}
			BindCatalog(refreshed);
			return true;
		}
		catch (OperationCanceledException) when (token.IsCancellationRequested)
		{
			if (!_closed)
			{
				BindCatalog(null);
			}
			throw;
		}
		catch (Exception)
		{
			if (!_closed)
			{
				BindCatalog(null);
				ShowNotice(InfoBarSeverity.Warning, "Cutscene_CatalogRefreshFailed".GetLocalized());
			}
			return false;
		}
	}

	private async void OnVoicePacksClick(object sender, RoutedEventArgs args)
	{
		CutsceneNameCatalog names = _nameCatalog;
		if ((object)names == null)
		{
			return;
		}
		await RunResourceActionAsync("Cutscene_VoiceScanning", "Cutscene_VoiceScanFailed", async delegate(CancellationToken token)
		{
			string gameDir = (await GetGameDirectoryAsync()) ?? throw new InvalidOperationException("Err_GamePathNotFound".GetLocalized());
			IReadOnlyList<CutsceneVoicePack> packs = await Task.Run(() => _service.ScanLocalVoicePacks(gameDir, names, token), token);
			if (!_closed)
			{
				if (packs.Count == 0)
				{
					ShowNotice(InfoBarSeverity.Informational, "Cutscene_NoVoicePacks".GetLocalized());
				}
				else
				{
					ComboBox languages = new ComboBox
					{
						ItemsSource = packs.Select(delegate(CutsceneVoicePack pack)
						{
							long bytes = pack.Packages.Sum((CutsceneVoicePackage p) => p.Bytes + p.PersistentBytes);
							int num = pack.Packages.Count((CutsceneVoicePackage p) => p.LinkedChapters.Count > 0);
							int num2 = pack.Packages.Count((CutsceneVoicePackage p) => p.IsStubbedLocked);
							return string.Format("Cutscene_VoicePackDetailedSummary".GetLocalized(), pack.LanguageKey.GetLocalized(), pack.Packages.Count, num, num2, FormatSize(bytes));
						}).ToArray(),
						HorizontalAlignment = HorizontalAlignment.Stretch
					};
					ListView packages = new ListView
					{
						SelectionMode = ListViewSelectionMode.None,
						Height = Math.Clamp(RootGrid.ActualHeight - 300.0, 140.0, 360.0)
					};
					languages.SelectionChanged += delegate
					{
						if (languages.SelectedIndex >= 0)
						{
							packages.ItemsSource = (from @group in (from package in packs[languages.SelectedIndex].Packages
									group package by (package.LinkedChapters.Count <= 0) ? "Cutscene_VoiceCoreProtected".GetLocalized() : string.Join(" · ", package.LinkedChapters.Select((CutsceneChapter chapter) => chapter.Title).Distinct())).OrderBy<IGrouping<string, CutsceneVoicePackage>, string>((IGrouping<string, CutsceneVoicePackage> @group) => @group.Key, StringComparer.CurrentCulture)
								select new TextBlock
								{
									Text = @group.Key + " · " + FormatSize(@group.Sum((CutsceneVoicePackage package) => package.Bytes + package.PersistentBytes)),
									TextWrapping = TextWrapping.Wrap,
									Margin = new Thickness(0.0, 4.0, 0.0, 4.0)
								}).ToArray();
						}
					};
					languages.SelectedIndex = 0;
					StackPanel stackPanel = new StackPanel
					{
						Spacing = 10.0
					};
					stackPanel.Children.Add(new TextBlock
					{
						Text = "Cutscene_VoicePackTracedHint".GetLocalized(),
						TextWrapping = TextWrapping.Wrap
					});
					stackPanel.Children.Add(languages);
					stackPanel.Children.Add(packages);
					SetBusy(busy: true);
					await new ContentDialog
					{
						XamlRoot = RootGrid.XamlRoot,
						Title = "Cutscene_VoicePacks".GetLocalized(),
						Content = stackPanel,
						CloseButtonText = "CloseBtn".GetLocalized()
					}.ShowAsync();
				}
			}
		});
	}

	private async void OnLockCleanedClick(object sender, RoutedEventArgs args)
	{
		CutsceneCatalog catalog = _catalog;
		if ((object)catalog == null)
		{
			return;
		}
		await RunResourceActionAsync("Cutscene_LockingCleaned", "Cutscene_ApplyFailed", async delegate(CancellationToken token)
		{
			int lockedCount = (await Task.Run(() => _service.SyncCleanedProtectionLocksAsync(catalog, lockCleaned: true, token), token)).Item1;
			if (!_closed)
			{
				CutsceneCatalog catalog2 = await Task.Run(() => _service.RefreshCutscenes(catalog), token);
				if (!_closed)
				{
					BindCatalog(catalog2);
					ShowNotice(InfoBarSeverity.Success, string.Format("Cutscene_LockCleanedDone".GetLocalized(), lockedCount));
				}
			}
		});
	}

	private async void OnUnlockCleanedClick(object sender, RoutedEventArgs args)
	{
		CutsceneCatalog catalog = _catalog;
		if ((object)catalog == null)
		{
			return;
		}
		await RunResourceActionAsync("Cutscene_UnlockingCleaned", "Cutscene_ApplyFailed", async delegate(CancellationToken token)
		{
			int unlockedCount = (await Task.Run(() => _service.SyncCleanedProtectionLocksAsync(catalog, lockCleaned: false, token), token)).Item2;
			if (!_closed)
			{
				CutsceneCatalog catalog2 = await Task.Run(() => _service.RefreshCutscenes(catalog), token);
				if (!_closed)
				{
					BindCatalog(catalog2);
					ShowNotice(InfoBarSeverity.Success, string.Format("Cutscene_UnlockCleanedDone".GetLocalized(), unlockedCount));
				}
			}
		});
	}

	private async void OnPersistentBypassClick(object sender, RoutedEventArgs args)
	{
		await RunResourceActionAsync(null, "Cutscene_BypassFailed", async delegate(CancellationToken token)
		{
			string gameDir = (await GetGameDirectoryAsync()) ?? throw new InvalidOperationException("Err_GamePathNotFound".GetLocalized());
			GameServerConfigurationService service = App.GetService<GameServerConfigurationService>();
			GameServerScheme scheme = service.TryDetectCurrentScheme(gameDir) ?? throw new InvalidOperationException("Err_GamePathNotFound".GetLocalized());
			CutscenePersistentStatus cutscenePersistentStatus = await Task.Run(() => CutsceneProtectionService.InspectPersistent(gameDir, scheme.IsOversea), token);
			if (!_closed)
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.AppendLine(string.Format("Cutscene_BypassDirStatus".GetLocalized(), cutscenePersistentStatus.Exists ? cutscenePersistentStatus.PersistentDirectory : "Cutscene_BypassDirMissing".GetLocalized()));
				if (cutscenePersistentStatus.Exists)
				{
					stringBuilder.AppendLine(string.Format("Cutscene_BypassFilesStatus".GetLocalized(), FormatCheckMark(cutscenePersistentStatus.HasResRemote), FormatCheckMark(cutscenePersistentStatus.HasDataRemote), FormatCheckMark(cutscenePersistentStatus.HasSilenceRemote), cutscenePersistentStatus.HasBaseRevision ? "1" : "0", cutscenePersistentStatus.CacheVersionsCount));
				}
				if (!string.IsNullOrEmpty(cutscenePersistentStatus.DetectedLogVersionTag))
				{
					stringBuilder.AppendLine(string.Format("Cutscene_BypassDetectedLogTag".GetLocalized(), cutscenePersistentStatus.DetectedLogVersionTag));
				}
				TextBox tagPasteBox = new TextBox
				{
					Header = "Cutscene_BypassPasteTagHeader".GetLocalized(),
					PlaceholderText = "CNRELWin7.2.0_R12345678_S12345678_D12345678",
					Text = (cutscenePersistentStatus.DetectedLogVersionTag ?? string.Empty)
				};
				TextBox resBox = new TextBox
				{
					Header = "Res Version (R)",
					PlaceholderText = "res_revision",
					Text = (cutscenePersistentStatus.DetectedLogRes ?? cutscenePersistentStatus.CurrentResRevision ?? string.Empty)
				};
				TextBox silenceBox = new TextBox
				{
					Header = "Silence Version (S)",
					PlaceholderText = "silence_revision",
					Text = (cutscenePersistentStatus.DetectedLogSilence ?? cutscenePersistentStatus.CurrentSilenceRevision ?? string.Empty)
				};
				TextBox dataBox = new TextBox
				{
					Header = "Data Version (D)",
					PlaceholderText = "data_revision",
					Text = (cutscenePersistentStatus.DetectedLogData ?? cutscenePersistentStatus.CurrentDataRevision ?? string.Empty)
				};
				tagPasteBox.TextChanged += delegate
				{
					if (CutsceneProtectionService.TryParseVersionString(tagPasteBox.Text, out string res, out string silence, out string data))
					{
						resBox.Text = res;
						silenceBox.Text = silence;
						dataBox.Text = data;
					}
				};
				StackPanel stackPanel = new StackPanel
				{
					Spacing = 10.0
				};
				stackPanel.Children.Add(new InfoBar
				{
					IsOpen = true,
					IsClosable = false,
					Severity = InfoBarSeverity.Warning,
					Message = "Cutscene_BypassRiskWarning".GetLocalized()
				});
				stackPanel.Children.Add(new TextBlock
				{
					Text = stringBuilder.ToString().TrimEnd(),
					Style = (Style)Application.Current.Resources["CaptionTextBlockStyle"],
					TextWrapping = TextWrapping.Wrap
				});
				stackPanel.Children.Add(tagPasteBox);
				Grid grid = new Grid
				{
					ColumnSpacing = 8.0
				};
				grid.ColumnDefinitions.Add(new ColumnDefinition
				{
					Width = new GridLength(1.0, GridUnitType.Star)
				});
				grid.ColumnDefinitions.Add(new ColumnDefinition
				{
					Width = new GridLength(1.0, GridUnitType.Star)
				});
				grid.ColumnDefinitions.Add(new ColumnDefinition
				{
					Width = new GridLength(1.0, GridUnitType.Star)
				});
				Grid.SetColumn(resBox, 0);
				Grid.SetColumn(silenceBox, 1);
				Grid.SetColumn(dataBox, 2);
				grid.Children.Add(resBox);
				grid.Children.Add(silenceBox);
				grid.Children.Add(dataBox);
				stackPanel.Children.Add(grid);
				ContentDialog obj = new ContentDialog
				{
					XamlRoot = RootGrid.XamlRoot,
					Title = "Cutscene_BypassCheck".GetLocalized(),
					Content = stackPanel,
					PrimaryButtonText = "Cutscene_BypassApplyBtn".GetLocalized(),
					SecondaryButtonText = (cutscenePersistentStatus.HasBackup ? "Cutscene_BypassRestoreBtn".GetLocalized() : string.Empty),
					IsSecondaryButtonEnabled = cutscenePersistentStatus.HasBackup,
					CloseButtonText = "CancelBtn".GetLocalized(),
					DefaultButton = ContentDialogButton.Primary,
					IsPrimaryButtonEnabled = cutscenePersistentStatus.Exists
				};
				SetBusy(busy: true);
				ContentDialogResult contentDialogResult = await obj.ShowAsync();
				if (!_closed)
				{
					switch (contentDialogResult)
					{
					case ContentDialogResult.None:
						break;
					case ContentDialogResult.Secondary:
					{
						SetBusy(busy: true, "Cutscene_BypassRestoring".GetLocalized());
						int num = await Task.Run(() => CutsceneProtectionService.RestorePersistentBackupAsync(gameDir, scheme.IsOversea, token), token);
						if (!_closed)
						{
							ShowNotice(InfoBarSeverity.Success, string.Format("Cutscene_BypassRestored".GetLocalized(), num));
						}
						break;
					}
					default:
					{
						SetBusy(busy: true, "Cutscene_BypassApplying".GetLocalized());
						string resRevision = resBox.Text;
						string silenceRevision = silenceBox.Text;
						string dataRevision = dataBox.Text;
						CutscenePersistentBypassReport cutscenePersistentBypassReport = await Task.Run(() => CutsceneProtectionService.ApplyPersistentBypassAsync(gameDir, scheme.IsOversea, resRevision, silenceRevision, dataRevision, token), token);
						if (!_closed)
						{
							string text = string.Format("Cutscene_BypassApplied".GetLocalized(), cutscenePersistentBypassReport.DeletedFiles.Count, cutscenePersistentBypassReport.PromotedFiles.Count, string.Join(", ", cutscenePersistentBypassReport.WrittenRevisions));
							if (cutscenePersistentBypassReport.Notes.Count > 0)
							{
								text = text + " · " + string.Join("；", cutscenePersistentBypassReport.Notes);
							}
							ShowNotice(InfoBarSeverity.Success, text);
						}
						break;
					}
					}
				}
			}
		});
		static string FormatCheckMark(bool ok)
		{
			if (!ok)
			{
				return "—";
			}
			return "✓";
		}
	}

	private async void OnAutoSetupToolsClick(object sender, RoutedEventArgs args)
	{
		if (!ShowMediaActions)
		{
			return;
		}
		await RunResourceActionAsync("Cutscene_ToolDownloading", "Cutscene_ToolDownloadFailed", async delegate(CancellationToken token)
		{
			Progress<string> progress = new Progress<string>(delegate(string msg)
			{
				if (!_closed && _busy)
				{
					WorkStatus.Text = msg;
				}
			});
			var (value, ffmpegPath) = await Task.Run(() => CutsceneMediaService.DownloadAndInstallCharlotteAsync(progress, token), token);
			if (!_closed)
			{
				ILocalSettingsService settings = App.GetService<ILocalSettingsService>();
				await settings.SaveSettingAsync(Charlotte.Setting, value);
				if (ffmpegPath != null)
				{
					await settings.SaveSettingAsync(Ffmpeg.Setting, ffmpegPath);
				}
				ShowNotice(InfoBarSeverity.Success, (ffmpegPath != null) ? "Cutscene_ToolsAutoConfiguredAll".GetLocalized() : "Cutscene_DecoderSelected".GetLocalized());
			}
		});
	}

	private async void OnChooseDecoderClick(object sender, RoutedEventArgs args)
	{
		await ConfigureMediaToolAsync(Charlotte);
	}

	private async void OnChooseFfmpegClick(object sender, RoutedEventArgs args)
	{
		await ConfigureMediaToolAsync(Ffmpeg);
	}

	private void OnClearPreviewCacheClick(object sender, RoutedEventArgs args)
	{
		if (ShowMediaActions && !_busy)
		{
			long bytes = CutsceneMediaService.ClearPreviewCache();
			ShowNotice(InfoBarSeverity.Success, string.Format("Cutscene_PreviewCacheCleared".GetLocalized(), FormatSize(bytes)));
		}
	}

	private async Task ConfigureMediaToolAsync(MediaTool tool)
	{
		await RunResourceActionAsync(null, "Cutscene_DecoderSetupFailed", async delegate(CancellationToken token)
		{
			if (await ChooseMediaToolAsync(tool, token) != null && !_closed)
			{
				ShowNotice(InfoBarSeverity.Success, "Cutscene_DecoderSelected".GetLocalized());
			}
		});
	}

	private async void OnPlayLocalCutsceneClick(object sender, RoutedEventArgs args)
	{
		if (ShowMediaActions && sender is Button { Tag: CutsceneResourceRow { IsVideo: not false } tag })
		{
			await PlayLocalCutsceneAsync(tag);
		}
	}

	private async void OnExportLocalCutsceneClick(object sender, RoutedEventArgs args)
	{
		if (ShowMediaActions && sender is Button { Tag: CutsceneResourceRow { IsVideo: not false } tag })
		{
			await ExportSingleCutsceneAsync(tag);
		}
	}

	private async void OnExportChapterClick(object sender, RoutedEventArgs args)
	{
		if (ShowMediaActions && sender is Button { Tag: CutsceneChapterRow tag })
		{
			await ExportChapterAsync(tag);
		}
	}

	private async Task PlayLocalCutsceneAsync(CutsceneResourceRow row)
	{
		CutsceneCatalog catalog = _catalog;
		if ((object)catalog == null)
		{
			return;
		}
		CutsceneAsset video = row.Video;
		if ((object)video == null || !video.IsInstalled)
		{
			return;
		}
		await RunResourceActionAsync("Cutscene_PreparingMedia", "Cutscene_PlayFailed", async delegate(CancellationToken token)
		{
			string decoder = await ResolveOrSetupDecoderAsync(token);
			if (decoder != null && !_closed)
			{
				string ffmpeg = await ResolveMediaToolAsync(Ffmpeg, decoder);
				string cacheDir = CutsceneMediaService.GetPreviewCacheDirectory(video.Asset.AssetHashMd5);
				string cachedMkv = Path.Combine(cacheDir, Path.GetFileNameWithoutExtension(video.Name) + ".mkv");
				if (!File.Exists(cachedMkv) || new FileInfo(cachedMkv).Length == 0L)
				{
					string inputCopy = Path.Combine(cacheDir, video.Name);
					if (!File.Exists(inputCopy) || new FileInfo(inputCopy).Length != video.Asset.AssetSize)
					{
						if (File.Exists(inputCopy))
						{
							File.Delete(inputCopy);
						}
						inputCopy = await _service.CopyLocalCutsceneAsync(catalog, video, cacheDir, token);
					}
					cachedMkv = await CutsceneMediaService.DecodeAsync(decoder, inputCopy, cacheDir, token);
					try
					{
						if (File.Exists(inputCopy))
						{
							File.Delete(inputCopy);
						}
					}
					catch
					{
					}
				}
				if (!_closed)
				{
					CutsceneMediaTracks mediaTracks = await Task.Run(() => CutsceneAudioTracks.ReadMediaTracks(cachedMkv), token);
					IReadOnlyList<CutsceneExtractedSubtitleTrack> subtitleTracks = await Task.Run(() => CutsceneMediaService.ExtractSubtitlesAsync(ffmpeg, cachedMkv, mediaTracks.SubtitleTracks, cacheDir, token), token);
					if (!_closed)
					{
						new CutscenePlayerWindow(row.DisplayName, video.Chapter.Title + " · " + row.DisplayName, cachedMkv, cacheDir, ffmpeg, mediaTracks.AudioTracks, subtitleTracks, delegate
						{
							if (!_closed && !_busy)
							{
								base.DispatcherQueue.TryEnqueue(delegate
								{
									ExportSingleCutsceneAsync(row);
								});
							}
							return Task.CompletedTask;
						}).Activate();
					}
				}
			}
		});
	}

	private async Task ExportSingleCutsceneAsync(CutsceneResourceRow row)
	{
		CutsceneCatalog catalog = _catalog;
		if ((object)catalog == null)
		{
			return;
		}
		CutsceneAsset video = row.Video;
		if ((object)video == null || !video.IsInstalled)
		{
			return;
		}
		await RunResourceActionAsync("Cutscene_PreparingMedia", "Cutscene_ExportFailed", async delegate(CancellationToken token)
		{
			(string, string[])[] filters = new(string, string[])[3]
			{
				("MP4 (*.mp4)", new string[1] { "*.mp4" }),
				("Matroska (*.mkv)", new string[1] { "*.mkv" }),
				("Cutscene USM (*.usm)", new string[1] { "*.usm" })
			};
			string destination = await FilePickerService.PickSaveFileAsync(this, filters, Path.GetFileNameWithoutExtension(row.Name), null, delegate
			{
				ShowNotice(InfoBarSeverity.Error, "FilePicker_CannotOpen".GetLocalized());
			});
			if (destination != null && !_closed)
			{
				EnsureDestinationOutsideGame(catalog.GameDirectory, destination);
				string ext = Path.GetExtension(destination).ToLowerInvariant();
				if (ext == ".usm")
				{
					SetBusy(busy: true, "Cutscene_Exporting".GetLocalized());
					DirectoryInfo rawWorkspace = Directory.CreateTempSubdirectory("FufuLauncher-CutsceneUsm-");
					try
					{
						await CutsceneMediaService.ExportRawUsmAsync(await _service.CopyLocalCutsceneAsync(catalog, video, rawWorkspace.FullName, token), destination, token);
					}
					finally
					{
						try
						{
							rawWorkspace.Delete(recursive: true);
						}
						catch
						{
						}
					}
					if (!_closed)
					{
						ShowNotice(InfoBarSeverity.Success, "Cutscene_Exported".GetLocalized());
					}
				}
				else
				{
					string decoder = await ResolveOrSetupDecoderAsync(token);
					if (decoder != null && !_closed)
					{
						DirectoryInfo workspace = Directory.CreateTempSubdirectory("FufuLauncher-Cutscene-");
						try
						{
							string decodedMkv = await CutsceneMediaService.DecodeAsync(decoder, await _service.CopyLocalCutsceneAsync(catalog, video, workspace.FullName, token), workspace.FullName, token);
							if (!_closed)
							{
								CutsceneMediaTracks tracks = await Task.Run(() => CutsceneAudioTracks.ReadMediaTracks(decodedMkv), token);
								if (!_closed)
								{
									(IReadOnlyList<int> AudioTracks, CutsceneSubtitleExportMode SubtitleMode, int? SubtitleIndex)? exportOptions = await ChooseExportOptionsAsync(tracks, ext == ".mp4");
									if (exportOptions.HasValue && !_closed)
									{
										IReadOnlyList<int> audioTracks = ((exportOptions.Value.AudioTracks.Count == tracks.AudioTracks.Count) ? null : exportOptions.Value.AudioTracks);
										string text = await ResolveMediaToolAsync(Ffmpeg, decoder);
										if (audioTracks != null || ext == ".mp4")
										{
											if (text == null)
											{
												text = await ChooseMediaToolAsync(Ffmpeg, token);
											}
											if (text == null || _closed)
											{
												return;
											}
										}
										SetBusy(busy: true, "Cutscene_Exporting".GetLocalized());
										await CutsceneMediaService.ExportAsync(decodedMkv, destination, text, audioTracks, exportOptions.Value.SubtitleMode, exportOptions.Value.SubtitleIndex, token);
										if (!_closed)
										{
											ShowNotice(InfoBarSeverity.Success, "Cutscene_Exported".GetLocalized());
										}
									}
								}
							}
						}
						finally
						{
							try
							{
								workspace.Delete(recursive: true);
							}
							catch
							{
							}
						}
					}
				}
			}
		});
	}

	private async Task ExportChapterAsync(CutsceneChapterRow chapter)
	{
		CutsceneCatalog catalog = _catalog;
		if ((object)catalog == null)
		{
			return;
		}
		CutsceneResourceRow[] videos = chapter.Rows.Where((CutsceneResourceRow r) => r.IsVideo && r.IsInstalled).ToArray();
		if (videos.Length == 0)
		{
			return;
		}
		await RunResourceActionAsync("Cutscene_PreparingMedia", "Cutscene_ExportFailed", async delegate(CancellationToken token)
		{
			ComboBox formatCombo = new ComboBox
			{
				Header = "Cutscene_BatchExportFormat".GetLocalized(),
				HorizontalAlignment = HorizontalAlignment.Stretch,
				SelectedIndex = 0
			};
			formatCombo.Items.Add(new ComboBoxItem
			{
				Content = "MP4 (*.mp4)",
				Tag = ".mp4"
			});
			formatCombo.Items.Add(new ComboBoxItem
			{
				Content = "Matroska (*.mkv)",
				Tag = ".mkv"
			});
			formatCombo.Items.Add(new ComboBoxItem
			{
				Content = "Cutscene USM (*.usm)",
				Tag = ".usm"
			});
			CheckBox subCheck = new CheckBox
			{
				Content = "Cutscene_BatchExportBurnSub".GetLocalized(),
				IsChecked = true
			};
			formatCombo.SelectionChanged += delegate
			{
				string text3 = ((formatCombo.SelectedItem as ComboBoxItem)?.Tag as string) ?? ".mp4";
				subCheck.IsEnabled = text3 == ".mp4";
			};
			StackPanel stackPanel = new StackPanel
			{
				Spacing = 10.0
			};
			stackPanel.Children.Add(new TextBlock
			{
				Text = string.Format("Cutscene_BatchExportHint".GetLocalized(), chapter.Title, videos.Length),
				TextWrapping = TextWrapping.Wrap
			});
			stackPanel.Children.Add(formatCombo);
			stackPanel.Children.Add(subCheck);
			ContentDialog obj = new ContentDialog
			{
				XamlRoot = RootGrid.XamlRoot,
				Title = "Cutscene_ExportChapter".GetLocalized(),
				Content = stackPanel,
				PrimaryButtonText = "Cutscene_ExportPickFolder".GetLocalized(),
				CloseButtonText = "CancelBtn".GetLocalized(),
				DefaultButton = ContentDialogButton.Primary
			};
			SetBusy(busy: true);
			if (await obj.ShowAsync() == ContentDialogResult.Primary && !_closed)
			{
				string ext = ((formatCombo.SelectedItem as ComboBoxItem)?.Tag as string) ?? ".mp4";
				bool burnSub = subCheck.IsChecked == true;
				string folder = await FilePickerService.PickFolderAsync(this, null, delegate
				{
					ShowNotice(InfoBarSeverity.Error, "FilePicker_CannotOpen".GetLocalized());
				});
				if (folder != null && !_closed)
				{
					EnsureDestinationOutsideGame(catalog.GameDirectory, Path.Combine(folder, "probe.tmp"));
					string decoder = null;
					string ffmpeg = null;
					if (ext != ".usm")
					{
						decoder = await ResolveOrSetupDecoderAsync(token);
						if (decoder == null || _closed)
						{
							return;
						}
						ffmpeg = await ResolveMediaToolAsync(Ffmpeg, decoder);
						if (ext == ".mp4")
						{
							if (ffmpeg == null)
							{
								ffmpeg = await ChooseMediaToolAsync(Ffmpeg, token);
							}
							if (ffmpeg == null || _closed)
							{
								return;
							}
						}
					}
					SetBusy(busy: true, "Cutscene_Exporting".GetLocalized());
					int exportedCount = 0;
					for (int i = 0; i < videos.Length; i++)
					{
						token.ThrowIfCancellationRequested();
						CutsceneResourceRow cutsceneResourceRow = videos[i];
						CutsceneAsset video = cutsceneResourceRow.Video;
						WorkStatus.Text = string.Format("Cutscene_BatchExportProgress".GetLocalized(), i + 1, videos.Length, cutsceneResourceRow.DisplayName);
						WorkProgress.IsIndeterminate = false;
						WorkProgress.Maximum = videos.Length;
						WorkProgress.Value = i;
						string text = SanitizeFileName(cutsceneResourceRow.DisplayName) + "_" + Path.GetFileNameWithoutExtension(video.Name);
						string destPath = Path.Combine(folder, text + ext);
						DirectoryInfo workspace = Directory.CreateTempSubdirectory("FufuLauncher-CutsceneBatch-");
						try
						{
							string text2 = await _service.CopyLocalCutsceneAsync(catalog, video, workspace.FullName, token);
							if (ext == ".usm")
							{
								await CutsceneMediaService.ExportRawUsmAsync(text2, destPath, token);
							}
							else
							{
								string decodedMkv = await CutsceneMediaService.DecodeAsync(decoder, text2, workspace.FullName, token);
								CutsceneMediaTracks cutsceneMediaTracks = await Task.Run(() => CutsceneAudioTracks.ReadMediaTracks(decodedMkv), token);
								int? subtitleTrackIndex = (burnSub ? PickDefaultSubtitleIndex(cutsceneMediaTracks.SubtitleTracks) : ((int?)null));
								CutsceneSubtitleExportMode subtitleMode = (subtitleTrackIndex.HasValue ? CutsceneSubtitleExportMode.BurnIn : CutsceneSubtitleExportMode.None);
								await CutsceneMediaService.ExportAsync(decodedMkv, destPath, ffmpeg, null, subtitleMode, subtitleTrackIndex, token);
							}
							exportedCount++;
						}
						finally
						{
							try
							{
								workspace.Delete(recursive: true);
							}
							catch
							{
							}
						}
					}
					if (!_closed)
					{
						ShowNotice(InfoBarSeverity.Success, string.Format("Cutscene_BatchExported".GetLocalized(), exportedCount));
					}
				}
			}
		});
	}

	private static void EnsureDestinationOutsideGame(string gameDirectory, string destination)
	{
		string relativePath = Path.GetRelativePath(gameDirectory, destination);
		if (!Path.IsPathRooted(relativePath) && relativePath != ".." && !relativePath.StartsWith(".." + Path.DirectorySeparatorChar, StringComparison.Ordinal))
		{
			throw new InvalidOperationException("Cutscene_ExportOutsideGame".GetLocalized());
		}
	}

	private static string SanitizeFileName(string name)
	{
		char[] invalidFileNameChars = Path.GetInvalidFileNameChars();
		StringBuilder stringBuilder = new StringBuilder(name.Length);
		foreach (char c in name)
		{
			stringBuilder.Append(((ReadOnlySpan<char>)invalidFileNameChars).Contains(c) ? '_' : c);
		}
		return stringBuilder.ToString().Trim();
	}

	private static async Task<string?> ResolveMediaToolAsync(MediaTool tool, string? companionToolPath = null)
	{
		ILocalSettingsService settings = App.GetService<ILocalSettingsService>();
		string text = (await settings.ReadSettingAsync(tool.Setting))?.ToString();
		string resolved = CutsceneMediaService.ResolveToolPath(text, tool.FileName, companionToolPath);
		if (resolved != null && !string.Equals(text, resolved, StringComparison.OrdinalIgnoreCase))
		{
			await settings.SaveSettingAsync(tool.Setting, resolved);
		}
		return resolved;
	}

	private async Task<string?> ResolveOrSetupDecoderAsync(CancellationToken token)
	{
		string text = await ResolveMediaToolAsync(Charlotte);
		if (text != null)
		{
			return text;
		}
		StackPanel stackPanel = new StackPanel
		{
			Spacing = 8.0
		};
		stackPanel.Children.Add(new TextBlock
		{
			Text = "Cutscene_DecoderAutoHint".GetLocalized(),
			TextWrapping = TextWrapping.Wrap
		});
		stackPanel.Children.Add(new HyperlinkButton
		{
			Content = Charlotte.DownloadKey.GetLocalized(),
			NavigateUri = new Uri(Charlotte.Website)
		});
		ContentDialog obj = new ContentDialog
		{
			XamlRoot = RootGrid.XamlRoot,
			Title = Charlotte.TitleKey.GetLocalized(),
			Content = stackPanel,
			PrimaryButtonText = "Cutscene_AutoInstallBtn".GetLocalized(),
			SecondaryButtonText = "Cutscene_PickDecoder".GetLocalized(),
			CloseButtonText = "CancelBtn".GetLocalized(),
			DefaultButton = ContentDialogButton.Primary
		};
		SetBusy(busy: true);
		ContentDialogResult contentDialogResult = await obj.ShowAsync();
		if (!_closed)
		{
			switch (contentDialogResult)
			{
			case ContentDialogResult.None:
				break;
			case ContentDialogResult.Secondary:
				return await PickAndSaveToolAsync(Charlotte, token);
			default:
			{
				SetBusy(busy: true, "Cutscene_ToolDownloading".GetLocalized());
				Progress<string> progress = new Progress<string>(delegate(string msg)
				{
					if (!_closed && _busy)
					{
						WorkStatus.Text = msg;
					}
				});
				var (decoderPath, ffmpegPath) = await Task.Run(() => CutsceneMediaService.DownloadAndInstallCharlotteAsync(progress, token), token);
				if (_closed)
				{
					return null;
				}
				ILocalSettingsService settings = App.GetService<ILocalSettingsService>();
				await settings.SaveSettingAsync(Charlotte.Setting, decoderPath);
				if (ffmpegPath != null)
				{
					await settings.SaveSettingAsync(Ffmpeg.Setting, ffmpegPath);
				}
				return decoderPath;
			}
			}
		}
		return null;
	}

	private async Task<string?> ChooseMediaToolAsync(MediaTool tool, CancellationToken token)
	{
		StackPanel stackPanel = new StackPanel
		{
			Spacing = 6.0
		};
		stackPanel.Children.Add(new TextBlock
		{
			Text = tool.HintKey.GetLocalized(),
			TextWrapping = TextWrapping.Wrap
		});
		stackPanel.Children.Add(new HyperlinkButton
		{
			Content = tool.DownloadKey.GetLocalized(),
			NavigateUri = new Uri(tool.Website)
		});
		ContentDialog obj = new ContentDialog
		{
			XamlRoot = RootGrid.XamlRoot,
			Title = tool.TitleKey.GetLocalized(),
			Content = stackPanel,
			PrimaryButtonText = "Cutscene_PickDecoder".GetLocalized(),
			CloseButtonText = "CancelBtn".GetLocalized(),
			DefaultButton = ContentDialogButton.Primary
		};
		SetBusy(busy: true);
		if (await obj.ShowAsync() != ContentDialogResult.Primary || _closed)
		{
			return null;
		}
		return await PickAndSaveToolAsync(tool, token);
	}

	private async Task<string?> PickAndSaveToolAsync(MediaTool tool, CancellationToken token)
	{
		(string, string[])[] filters = new(string, string[])[1] { (tool.FileName, new string[1] { "*.exe" }) };
		string path = await FilePickerService.PickOpenFileAsync(this, filters, null, delegate
		{
			ShowNotice(InfoBarSeverity.Error, "FilePicker_CannotOpen".GetLocalized());
		});
		if (path == null || _closed)
		{
			return null;
		}
		token.ThrowIfCancellationRequested();
		if (!CutsceneMediaService.IsToolPath(path, tool.FileName))
		{
			throw new InvalidOperationException(string.Format("Cutscene_InvalidDecoder".GetLocalized(), tool.FileName));
		}
		ILocalSettingsService settings = App.GetService<ILocalSettingsService>();
		await settings.SaveSettingAsync(tool.Setting, path);
		if (tool == Charlotte)
		{
			string text = CutsceneMediaService.ResolveToolPath(null, Ffmpeg.FileName, path);
			if (text != null)
			{
				await settings.SaveSettingAsync(Ffmpeg.Setting, text);
			}
		}
		return path;
	}

	private async Task<(IReadOnlyList<int> AudioTracks, CutsceneSubtitleExportMode SubtitleMode, int? SubtitleIndex)?> ChooseExportOptionsAsync(CutsceneMediaTracks mediaTracks, bool isMp4)
	{
		IReadOnlyList<CutsceneAudioTrack> audioTracks = mediaTracks.AudioTracks;
		if (audioTracks.Count == 0)
		{
			return (Array.Empty<int>(), CutsceneSubtitleExportMode.None, null);
		}
		(int TrackIndex, CheckBox Control)[] checkBoxes = new(int, CheckBox)[audioTracks.Count];
		StackPanel stackPanel = new StackPanel
		{
			Spacing = 4.0
		};
		for (int i = 0; i < audioTracks.Count; i++)
		{
			CutsceneAudioTrack cutsceneAudioTrack = audioTracks[i];
			CheckBox checkBox = new CheckBox
			{
				Content = GetAudioTrackLabel(cutsceneAudioTrack),
				IsChecked = true
			};
			stackPanel.Children.Add(checkBox);
			checkBoxes[i] = (TrackIndex: cutsceneAudioTrack.Index, Control: checkBox);
		}
		InfoBar selectionHint = new InfoBar
		{
			IsClosable = false,
			Severity = InfoBarSeverity.Informational,
			Message = "Cutscene_ExportAudioRequired".GetLocalized()
		};
		StackPanel stackPanel2 = new StackPanel
		{
			Spacing = 8.0
		};
		stackPanel2.Children.Add(new ScrollViewer
		{
			Content = stackPanel,
			MaxHeight = 220.0,
			HorizontalScrollMode = ScrollMode.Disabled,
			HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled
		});
		stackPanel2.Children.Add(selectionHint);
		ComboBox subtitleModeBox = null;
		ComboBox subtitleLangBox = null;
		if (isMp4 && mediaTracks.SubtitleTracks.Count > 0)
		{
			subtitleModeBox = new ComboBox
			{
				Header = "Cutscene_ExportSubtitleMode".GetLocalized(),
				HorizontalAlignment = HorizontalAlignment.Stretch,
				SelectedIndex = 1
			};
			subtitleModeBox.Items.Add(new ComboBoxItem
			{
				Content = "Cutscene_ExportSubNone".GetLocalized(),
				Tag = CutsceneSubtitleExportMode.None
			});
			subtitleModeBox.Items.Add(new ComboBoxItem
			{
				Content = "Cutscene_ExportSubBurnIn".GetLocalized(),
				Tag = CutsceneSubtitleExportMode.BurnIn
			});
			subtitleModeBox.Items.Add(new ComboBoxItem
			{
				Content = "Cutscene_ExportSubSoft".GetLocalized(),
				Tag = CutsceneSubtitleExportMode.SoftText
			});
			subtitleLangBox = new ComboBox
			{
				Header = "Cutscene_PlayerSubtitleTrack".GetLocalized(),
				HorizontalAlignment = HorizontalAlignment.Stretch
			};
			foreach (CutsceneSubtitleTrack subtitleTrack in mediaTracks.SubtitleTracks)
			{
				subtitleLangBox.Items.Add(new ComboBoxItem
				{
					Content = GetSubtitleTrackLabel(subtitleTrack),
					Tag = subtitleTrack.Index
				});
			}
			subtitleLangBox.SelectedIndex = PickDefaultSubtitleIndex(mediaTracks.SubtitleTracks).GetValueOrDefault();
			subtitleModeBox.SelectionChanged += delegate
			{
				CutsceneSubtitleExportMode cutsceneSubtitleExportMode2 = (((subtitleModeBox.SelectedItem as ComboBoxItem)?.Tag is CutsceneSubtitleExportMode cutsceneSubtitleExportMode3) ? cutsceneSubtitleExportMode3 : CutsceneSubtitleExportMode.None);
				subtitleLangBox.IsEnabled = cutsceneSubtitleExportMode2 != CutsceneSubtitleExportMode.None;
			};
			stackPanel2.Children.Add(subtitleModeBox);
			stackPanel2.Children.Add(subtitleLangBox);
		}
		ContentDialog dialog = new ContentDialog
		{
			XamlRoot = RootGrid.XamlRoot,
			Title = "Cutscene_ExportAudioTracks".GetLocalized(),
			Content = stackPanel2,
			PrimaryButtonText = "Cutscene_ExportLocal".GetLocalized(),
			CloseButtonText = "CancelBtn".GetLocalized(),
			DefaultButton = ContentDialogButton.Primary
		};
		(int, CheckBox)[] array = checkBoxes;
		for (int num = 0; num < array.Length; num++)
		{
			CheckBox item = array[num].Item2;
			item.Checked += UpdateSelection;
			item.Unchecked += UpdateSelection;
		}
		SetBusy(busy: true);
		if (await dialog.ShowAsync() != ContentDialogResult.Primary)
		{
			return null;
		}
		int[] item2 = (from entry in checkBoxes
			where entry.Control.IsChecked == true
			select entry.TrackIndex).ToArray();
		CutsceneSubtitleExportMode item3 = (((subtitleModeBox?.SelectedItem as ComboBoxItem)?.Tag is CutsceneSubtitleExportMode cutsceneSubtitleExportMode) ? cutsceneSubtitleExportMode : CutsceneSubtitleExportMode.None);
		int? item4 = (((subtitleLangBox?.SelectedItem as ComboBoxItem)?.Tag is int value) ? new int?(value) : ((int?)null));
		return (item2, item3, item4);
		void UpdateSelection(object sender, RoutedEventArgs args)
		{
			bool flag = checkBoxes.Any(((int TrackIndex, CheckBox Control) entry) => entry.Control.IsChecked == true);
			selectionHint.IsOpen = !flag;
			dialog.IsPrimaryButtonEnabled = flag;
		}
	}

	internal static string GetAudioTrackLabel(CutsceneAudioTrack track)
	{
		string? language = track.Language;
		string text = ((language != null) ? language.Split('-')[0].ToLowerInvariant() : null);
		if (text != null)
		{
			int length = text.Length;
			if (length != 2)
			{
				if (length == 3)
				{
					char c = text[0];
					if ((uint)c <= 101u)
					{
						if (c != 'c')
						{
							if (c == 'e' && text == "eng")
							{
								goto IL_0133;
							}
						}
						else if (text == "chi")
						{
							goto IL_012b;
						}
					}
					else if (c != 'j')
					{
						if (c != 'k')
						{
							if (c == 'z' && text == "zho")
							{
								goto IL_012b;
							}
						}
						else if (text == "kor")
						{
							goto IL_0143;
						}
					}
					else if (text == "jpn")
					{
						goto IL_013b;
					}
				}
			}
			else
			{
				char c = text[0];
				if ((uint)c <= 106u)
				{
					if (c != 'e')
					{
						if (c == 'j' && text == "ja")
						{
							goto IL_013b;
						}
					}
					else if (text == "en")
					{
						goto IL_0133;
					}
				}
				else if (c != 'k')
				{
					if (c == 'z' && text == "zh")
					{
						goto IL_012b;
					}
				}
				else if (text == "ko")
				{
					goto IL_0143;
				}
			}
		}
		string text2 = null;
		goto IL_014d;
		IL_0133:
		text2 = "Cutscene_VoiceEnglish";
		goto IL_014d;
		IL_014d:
		return text2?.GetLocalized() ?? track.Name ?? string.Format("Cutscene_AudioTrackNumber".GetLocalized(), track.Index + 1);
		IL_0143:
		text2 = "Cutscene_VoiceKorean";
		goto IL_014d;
		IL_013b:
		text2 = "Cutscene_VoiceJapanese";
		goto IL_014d;
		IL_012b:
		text2 = "Cutscene_VoiceChinese";
		goto IL_014d;
	}

	private static string GetSubtitleTrackLabel(CutsceneSubtitleTrack track)
	{
		switch (track.Language?.ToLowerInvariant())
		{
		case "chs":
		case "zh-hans":
		case "zh-cn":
			return "简体中文";
		case "cht":
		case "zh-hant":
		case "zh-tw":
			return "繁體中文";
		case "zho":
		case "chi":
		case "zh":
			return "Cutscene_VoiceChinese".GetLocalized();
		case "eng":
		case "en-us":
		case "en":
			return "Cutscene_VoiceEnglish".GetLocalized();
		case "jpn":
		case "ja":
		case "jp":
			return "Cutscene_VoiceJapanese".GetLocalized();
		case "kor":
		case "ko":
		case "kr":
			return "Cutscene_VoiceKorean".GetLocalized();
		default:
			return track.Name ?? track.Language ?? $"字幕 {track.Index + 1}";
		}
	}

	private static int? PickDefaultSubtitleIndex(IReadOnlyList<CutsceneSubtitleTrack> tracks)
	{
		if (tracks.Count == 0)
		{
			return null;
		}
		string[] array = (ResourceExtensions.CurrentCulture ?? "zh-CN") switch
		{
			"zh-TW" => new string[3] { "cht", "zh-hant", "zh" }, 
			"zh-CN" => new string[3] { "chs", "zh-hans", "zh" }, 
			"ja-JP" => new string[3] { "jp", "ja", "jpn" }, 
			"ko-KR" => new string[3] { "kr", "ko", "kor" }, 
			_ => new string[2] { "en", "eng" }, 
		};
		foreach (string text in array)
		{
			for (int j = 0; j < tracks.Count; j++)
			{
				string text2 = tracks[j].Language?.ToLowerInvariant();
				if (text2 != null && (text2 == text || text2.StartsWith(text, StringComparison.Ordinal)))
				{
					return j;
				}
			}
		}
		return 0;
	}

	private async Task RunResourceActionAsync(string? status, string failureKey, Func<CancellationToken, Task> action)
	{
		if (_busy)
		{
			return;
		}
		using CancellationTokenSource work = new CancellationTokenSource();
		_work = work;
		SetBusy(busy: true, status?.GetLocalized());
		Notice.IsOpen = false;
		try
		{
			await action(work.Token);
		}
		catch (OperationCanceledException) when (work.IsCancellationRequested)
		{
		}
		catch (Exception ex2)
		{
			if (!_closed)
			{
				ShowNotice(InfoBarSeverity.Error, (ex2 is InvalidOperationException) ? ex2.Message : failureKey.GetLocalized());
			}
		}
		finally
		{
			_work = null;
			if (!_closed)
			{
				SetBusy(busy: false);
			}
		}
	}

	private CutsceneResourcesWindow()
	{
		InitializeComponent();
		base.ExtendsContentIntoTitleBar = true;
		SetTitleBar(AppTitleBar);
		ConfigureWindow();
		ApplyThemeAndTitleBar();
		ApplyWindowBackdrop();
		base.Closed += delegate
		{
			_closed = true;
			_work?.Cancel();
			_instance = null;
		};
	}

	internal static void Show()
	{
		if ((object)_instance == null)
		{
			_instance = new CutsceneResourcesWindow();
		}
		if (_instance.AppWindow?.Presenter is OverlappedPresenter { State: OverlappedPresenterState.Minimized } overlappedPresenter)
		{
			overlappedPresenter.Restore();
		}
		_instance.Activate();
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
				RectInt32 workArea = DisplayArea.GetFromWindowId(appWindow.Id, DisplayAreaFallback.Primary).WorkArea;
				double scaleFactor = WindowManagerHelper.GetScaleFactor(this);
				int num = Math.Min((int)Math.Round(1240.0 * scaleFactor), workArea.Width - 32);
				int num2 = Math.Min((int)Math.Round(900.0 * scaleFactor), workArea.Height - 32);
				appWindow.MoveAndResize(new RectInt32(workArea.X + (workArea.Width - num) / 2, workArea.Y + (workArea.Height - num2) / 2, num, num2));
				if (appWindow.Presenter is OverlappedPresenter overlappedPresenter)
				{
					overlappedPresenter.PreferredMinimumWidth = (int)Math.Round(960.0 * scaleFactor);
					overlappedPresenter.PreferredMinimumHeight = (int)Math.Round(600.0 * scaleFactor);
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

	private async void OnLoaded(object sender, RoutedEventArgs args)
	{
		RootGrid.Loaded -= OnLoaded;
		await ScanAsync();
	}

	private async void OnRefreshClick(object sender, RoutedEventArgs args)
	{
		await ScanAsync();
	}

	private async Task ScanAsync()
	{
		if (_busy)
		{
			return;
		}
		CancellationTokenSource work = new CancellationTokenSource();
		try
		{
			_work = work;
			SetBusy(busy: true, "Cutscene_Scanning".GetLocalized());
			Notice.IsOpen = false;
			try
			{
				_nameCatalog = await Task.Run((Func<CutsceneNameCatalog>)CutsceneNameCatalogStore.LoadCurrent, work.Token);
				if (_closed)
				{
					return;
				}
				UpdateCatalogAvailability();
				CutsceneNameCatalog names = _nameCatalog;
				if ((object)names == null)
				{
					BindCatalog(null);
					return;
				}
				string gameDir = await GetGameDirectoryAsync();
				if (gameDir == null)
				{
					if (!_closed)
					{
						BindCatalog(null);
						ShowNotice(InfoBarSeverity.Warning, "Err_GamePathNotFound".GetLocalized());
					}
					return;
				}
				CutsceneCatalog cutsceneCatalog = await Task.Run(() => _service.ScanCutscenesAsync(gameDir, names, work.Token), work.Token);
				if (!_closed)
				{
					BindCatalog(cutsceneCatalog);
					if (!cutsceneCatalog.HasHistory)
					{
						ShowNotice(InfoBarSeverity.Informational, "Cutscene_HistoryUnavailable".GetLocalized());
					}
				}
			}
			catch (OperationCanceledException) when (work.IsCancellationRequested)
			{
			}
			catch (Exception)
			{
				if (!_closed)
				{
					BindCatalog(null);
					ShowNotice(InfoBarSeverity.Error, "Cutscene_ScanFailed".GetLocalized());
				}
			}
			finally
			{
				_work = null;
				if (!_closed)
				{
					SetBusy(busy: false);
				}
			}
		}
		finally
		{
			if (work != null)
			{
				((IDisposable)work).Dispose();
			}
		}
	}

	private static async Task<string?> GetGameDirectoryAsync()
	{
		string text = await App.GetService<IGameConfigService>().GetSavedGamePathAsync();
		if (string.IsNullOrWhiteSpace(text))
		{
			return null;
		}
		text = Path.GetFullPath(text);
		return File.Exists(text) ? Path.GetDirectoryName(text) : Path.TrimEndingDirectorySeparator(text);
	}

	private void BindCatalog(CutsceneCatalog? catalog)
	{
		_catalog = catalog;
		if ((object)catalog != null)
		{
			CutsceneNameCatalog names = _nameCatalog;
			if ((object)names != null)
			{
				_items = catalog.Videos.Select((CutsceneAsset video) => new CutsceneResourceRow(video, OnSelectionChanged)).Concat(catalog.Audios.Select((CutsceneAudioAsset audio) => new CutsceneResourceRow(audio, names, OnSelectionChanged))).ToList();
				goto IL_0076;
			}
		}
		_items = new List<CutsceneResourceRow>();
		goto IL_0076;
		IL_0076:
		PendingOnlyButton.IsChecked = false;
		UpdateCatalogAvailability();
		UpdateGameVersionHeader();
		BuildFilters();
		RefreshChapters();
	}

	private void UpdateCatalogAvailability()
	{
		bool flag = (object)_nameCatalog != null;
		CatalogSetup.Visibility = (flag ? Visibility.Collapsed : Visibility.Visible);
		ManagementHeader.Visibility = ((!flag) ? Visibility.Collapsed : Visibility.Visible);
		ManagementList.Visibility = ManagementHeader.Visibility;
		ChangeActions.Visibility = (((object)_catalog == null) ? Visibility.Collapsed : Visibility.Visible);
		Footer.Visibility = ((ChangeActions.Visibility != Visibility.Visible && OperationProgress.Visibility != Visibility.Visible) ? Visibility.Collapsed : Visibility.Visible);
	}

	private void UpdateGameVersionHeader()
	{
		CutsceneNameCatalog nameCatalog = _nameCatalog;
		string text = (((object)nameCatalog != null) ? string.Format("Cutscene_CatalogStatusCached".GetLocalized(), nameCatalog.GameVersion.ToString()) : string.Empty);
		string text2 = _catalog?.EarlierVersion;
		string value = ((text2 != null) ? (" · " + string.Format("Cutscene_HistoryBaseline".GetLocalized(), text2)) : string.Empty);
		TextBlock gameVersionText = GameVersionText;
		CutsceneCatalog catalog = _catalog;
		gameVersionText.Text = (((object)catalog != null) ? $"{catalog.Scheme.DisplayName} · {catalog.Version}{value} · {text}" : text);
	}

	private string GetSelectedResourceScope()
	{
		return ((ResourceScopeFilter?.SelectedItem as ComboBoxItem)?.Tag as string) ?? "All";
	}

	private string GetSelectedAudioLanguage()
	{
		return ((AudioLanguageFilter?.SelectedItem as ComboBoxItem)?.Tag as string) ?? string.Empty;
	}

	private IEnumerable<CutsceneResourceRow> GetScopeFilteredItems()
	{
		string scope = GetSelectedResourceScope();
		string lang = GetSelectedAudioLanguage();
		return _items.Where(delegate(CutsceneResourceRow row)
		{
			if (scope == "Video" && !row.IsVideo)
			{
				return false;
			}
			if (scope == "Audio" && !row.IsAudio)
			{
				return false;
			}
			return (!row.IsAudio || lang.Length <= 0 || string.Equals(row.AudioLanguageFolder, lang, StringComparison.OrdinalIgnoreCase)) ? true : false;
		});
	}

	private void BuildFilters()
	{
		_updatingFilters = true;
		try
		{
			Filters.Items.Clear();
			CutsceneResourceRow[] array = GetScopeFilteredItems().ToArray();
			ILookup<CutsceneCategory, CutsceneResourceRow> lookup = array.SelectMany((CutsceneResourceRow row) => row.Chapters.Select((CutsceneChapter chapter) => (row: row, Category: chapter.Category))).ToLookup(((CutsceneResourceRow row, CutsceneCategory Category) link) => link.Category, ((CutsceneResourceRow row, CutsceneCategory Category) link) => link.row);
			CutsceneCategory? category = _category;
			if (category.HasValue)
			{
				CutsceneCategory valueOrDefault = category.GetValueOrDefault();
				if (!lookup.Contains(valueOrDefault))
				{
					_category = null;
				}
			}
			SelectorBarItem selectorBarItem = AddFilter(null, "Cutscene_All".GetLocalized(), array.Length);
			foreach (IGrouping<CutsceneCategory, CutsceneResourceRow> item in lookup.OrderBy((IGrouping<CutsceneCategory, CutsceneResourceRow> group) => group.Key))
			{
				selectorBarItem = AddFilter(item.Key, $"Cutscene_Category_{item.Key}".GetLocalized(), item.Distinct().Count()) ?? selectorBarItem;
			}
			Filters.SelectedItem = selectorBarItem ?? Filters.Items.FirstOrDefault();
		}
		finally
		{
			_updatingFilters = false;
		}
	}

	private SelectorBarItem? AddFilter(CutsceneCategory? category, string label, int count)
	{
		bool flag = _category == category;
		SelectorBarItem selectorBarItem = new SelectorBarItem
		{
			Text = $"{label} {count}",
			IsSelected = flag,
			IsEnabled = !_busy,
			Tag = category
		};
		Filters.Items.Add(selectorBarItem);
		if (!flag)
		{
			return null;
		}
		return selectorBarItem;
	}

	private void OnCategoryFilterChanged(SelectorBar sender, SelectorBarSelectionChangedEventArgs args)
	{
		if (!_updatingFilters && (object)sender.SelectedItem != null)
		{
			CutsceneCategory? cutsceneCategory = ((sender.SelectedItem.Tag is CutsceneCategory value) ? new CutsceneCategory?(value) : ((CutsceneCategory?)null));
			if (_category != cutsceneCategory)
			{
				_category = cutsceneCategory;
				RefreshChapters();
			}
		}
	}

	private void OnSearchChanged(AutoSuggestBox sender, AutoSuggestBoxTextChangedEventArgs args)
	{
		if ((object)_catalog != null)
		{
			RefreshChapters();
		}
	}

	private void OnSortChanged(object sender, SelectionChangedEventArgs args)
	{
		if ((object)_catalog != null)
		{
			RefreshChapters();
		}
	}

	private void OnResourceScopeChanged(object sender, SelectionChangedEventArgs args)
	{
		if ((object)AudioLanguageFilter != null)
		{
			AudioLanguageFilter.IsEnabled = !_busy && (object)_nameCatalog != null && GetSelectedResourceScope() != "Video";
		}
		if ((object)_catalog != null)
		{
			BuildFilters();
			RefreshChapters();
		}
	}

	private void OnAudioLanguageChanged(object sender, SelectionChangedEventArgs args)
	{
		if ((object)_catalog != null)
		{
			BuildFilters();
			RefreshChapters();
		}
	}

	private void OnPendingOnlyClick(object sender, RoutedEventArgs args)
	{
		RefreshChapters();
	}

	private void OnDisplayOptionsChanged(object sender, RoutedEventArgs args)
	{
		UpdateDisplayOptions();
	}

	private void UpdateDisplayOptions()
	{
		bool valueOrDefault = ShowReleaseVersion.IsChecked == true;
		bool valueOrDefault2 = ShowClipCount.IsChecked == true;
		bool showMediaActions = ShowMediaActions;
		foreach (CutsceneResourceRow item in _items)
		{
			item.SetMediaActionsVisibility(showMediaActions);
		}
		foreach (CutsceneChapterRow chapter in _chapters)
		{
			chapter.SetDisplayOptions(valueOrDefault, valueOrDefault2, showMediaActions);
		}
		Visibility visibility = ((!showMediaActions) ? Visibility.Collapsed : Visibility.Visible);
		MediaToolsSeparator.Visibility = visibility;
		AutoSetupToolsItem.Visibility = visibility;
		ChooseDecoderItem.Visibility = visibility;
		ChooseFfmpegItem.Visibility = visibility;
		ClearPreviewCacheItem.Visibility = visibility;
	}

	private void RefreshChapters()
	{
		string[] terms = SearchBox.Text.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
		HashSet<CutsceneChapter> expanded = (from chapter in _chapters
			where chapter.IsExpanded
			select chapter.Chapter).ToHashSet();
		bool pendingOnly = PendingOnlyButton.IsChecked == true;
		IEnumerable<CutsceneChapterRow> chapters = from link in (from row in GetScopeFilteredItems()
				where !pendingOnly || row.IsRemovalPending || row.IsDownloadPending
				select row).SelectMany((CutsceneResourceRow row) => row.Chapters.Select((CutsceneChapter chapter) => (row: row, chapter: chapter))).Where(delegate((CutsceneResourceRow row, CutsceneChapter chapter) link)
			{
				CutsceneCategory? category = _category;
				return (!category.HasValue || link.chapter.Category == _category) && MatchesSearch(link.row, link.chapter, terms);
			})
			group link.row by link.chapter into @group
			select new CutsceneChapterRow(@group.Key, (from row in @group
				orderby row.IsAudio, row.Name
				select row).ToArray())
			{
				IsExpanded = (terms.Length != 0 || expanded.Contains(@group.Key))
			};
		_chapters = OrderChaptersByRelease(chapters, SortDirection.SelectedIndex == 1).ToList();
		UpdateDisplayOptions();
		ChapterList.ItemsSource = _chapters;
		EmptyText.Text = (((object)_catalog == null) ? "Cutscene_NothingLoaded" : (pendingOnly ? "Cutscene_PendingEmpty" : "Cutscene_Empty")).GetLocalized();
		EmptyText.Visibility = ((_chapters.Count != 0) ? Visibility.Collapsed : Visibility.Visible);
		UpdateExpandButton();
		UpdateSummary();
	}

	private static bool MatchesSearch(CutsceneResourceRow row, CutsceneChapter chapter, string[] terms)
	{
		if (terms.Length == 0)
		{
			return true;
		}
		string search = $"{row.SearchText} {row.KindTagText} {chapter.Title} {chapter.Label}";
		return terms.All((string term) => search.Contains(term, StringComparison.CurrentCultureIgnoreCase));
	}

	private static IOrderedEnumerable<CutsceneChapterRow> OrderChaptersByRelease(IEnumerable<CutsceneChapterRow> chapters, bool descending)
	{
		IOrderedEnumerable<CutsceneChapterRow> source = chapters.OrderBy((CutsceneChapterRow row) => (object)row.Chapter.ReleaseVersion == null);
		IOrderedEnumerable<CutsceneChapterRow> source2 = (descending ? source.ThenByDescending((CutsceneChapterRow row) => row.Chapter.ReleaseVersion) : source.ThenBy((CutsceneChapterRow row) => row.Chapter.ReleaseVersion)).ThenBy((CutsceneChapterRow row) => row.Chapter.Category);
		return (descending ? source2.ThenByDescending((CutsceneChapterRow row) => row.Chapter.QuestChapterId) : source2.ThenBy((CutsceneChapterRow row) => row.Chapter.QuestChapterId)).ThenBy<CutsceneChapterRow, string>((CutsceneChapterRow row) => row.Title, StringComparer.CurrentCulture);
	}

	private void OnKeepVisibleClick(object sender, RoutedEventArgs args)
	{
		SetKept(_chapters.SelectMany((CutsceneChapterRow chapter) => chapter.Rows).Distinct(), KeepVisible.IsChecked == true);
	}

	private void OnKeepChapterClick(object sender, RoutedEventArgs args)
	{
		if (sender is CheckBox { DataContext: CutsceneChapterRow dataContext } checkBox)
		{
			SetKept(dataContext.Rows, checkBox.IsChecked == true);
		}
	}

	private void OnChapterBadgeContextChanged(FrameworkElement sender, DataContextChangedEventArgs args)
	{
		sender.Style = ((args.NewValue is CutsceneChapterRow cutsceneChapterRow) ? GetCategoryTextStyle(cutsceneChapterRow.Chapter.Category) : ((Style)RootGrid.Resources["CutsceneCategoryTextStyle"]));
	}

	private Style GetCategoryTextStyle(CutsceneCategory category)
	{
		return (Style)RootGrid.Resources[$"Cutscene{category}TextStyle"];
	}

	private void OnToggleChapterExpandClick(object sender, RoutedEventArgs args)
	{
		if (sender is Button { Tag: CutsceneChapterRow tag })
		{
			tag.IsExpanded = !tag.IsExpanded;
			UpdateExpandButton();
		}
	}

	private void OnRemoveAetherClick(object sender, RoutedEventArgs args)
	{
		SetTravelerRemoval(CutsceneTraveler.Aether);
	}

	private void OnRemoveLumineClick(object sender, RoutedEventArgs args)
	{
		SetTravelerRemoval(CutsceneTraveler.Lumine);
	}

	private void OnClearTravelerClick(object sender, RoutedEventArgs args)
	{
		SetTravelerRemoval(null);
	}

	private void SetTravelerRemoval(CutsceneTraveler? traveler)
	{
		if (_busy)
		{
			return;
		}
		_batchSelection = true;
		foreach (CutsceneResourceRow item in _items)
		{
			item.SetTravelerRemoval(traveler);
		}
		_batchSelection = false;
		OnSelectionChanged();
	}

	private void OnQueueLinkedAudioClick(object sender, RoutedEventArgs args)
	{
		if (_busy)
		{
			return;
		}
		Dictionary<string, bool> videoKeptMap = _items.Where((CutsceneResourceRow row) => row.IsVideo).ToDictionary<CutsceneResourceRow, string, bool>((CutsceneResourceRow row) => row.Name, (CutsceneResourceRow row) => row.IsKept, StringComparer.OrdinalIgnoreCase);
		int num = 0;
		_batchSelection = true;
		foreach (CutsceneResourceRow item in _items.Where((CutsceneResourceRow r) => r.IsAudio && r.IsInstalled && r.CanRemove && r.IsKept))
		{
			CutsceneAudioAsset audio = item.Audio;
			if (audio.LinkedVideoNames.Count != 0 && audio.LinkedVideoNames.All((string vid) => !videoKeptMap.TryGetValue(vid, out var value) || !value))
			{
				item.IsKept = false;
				num++;
			}
		}
		_batchSelection = false;
		OnSelectionChanged();
		ShowNotice((num > 0) ? InfoBarSeverity.Success : InfoBarSeverity.Informational, (num > 0) ? string.Format("Cutscene_QueueLinkedAudioDone".GetLocalized(), num) : "Cutscene_QueueLinkedAudioNone".GetLocalized());
	}

	private void OnQueueAudioByLanguageClick(object sender, RoutedEventArgs args)
	{
		if (_busy || !(sender is MenuFlyoutItem { Tag: var tag }))
		{
			return;
		}
		string languageFolder = tag as string;
		if (languageFolder == null)
		{
			return;
		}
		int num = 0;
		_batchSelection = true;
		foreach (CutsceneResourceRow item in _items.Where((CutsceneResourceRow r) => r.IsAudio && string.Equals(r.AudioLanguageFolder, languageFolder, StringComparison.OrdinalIgnoreCase) && r.IsInstalled && r.CanRemove && r.IsKept))
		{
			item.IsKept = false;
			num++;
		}
		_batchSelection = false;
		OnSelectionChanged();
		ShowNotice((num > 0) ? InfoBarSeverity.Success : InfoBarSeverity.Informational, (num > 0) ? string.Format("Cutscene_QueueAudioByLangDone".GetLocalized(), num) : "Cutscene_QueueAudioByLangNone".GetLocalized());
	}

	private void OnExpandClick(object sender, RoutedEventArgs args)
	{
		bool isExpanded = _chapters.Any((CutsceneChapterRow chapter) => !chapter.IsExpanded);
		foreach (CutsceneChapterRow chapter in _chapters)
		{
			chapter.IsExpanded = isExpanded;
		}
		UpdateExpandButton();
	}

	private void UpdateExpandButton()
	{
		bool flag = _chapters.Count > 0 && _chapters.All((CutsceneChapterRow chapter) => chapter.IsExpanded);
		ExpandButton.IsEnabled = _chapters.Count > 0 && !_busy;
		ExpandButtonText.Text = (flag ? "Cutscene_CollapseAll" : "Cutscene_ExpandAll").GetLocalized();
		ExpandButtonIcon.Glyph = (flag ? "\uf2b6" : "\uf2a3");
	}

	private void SetKept(IEnumerable<CutsceneResourceRow> rows, bool keep)
	{
		_batchSelection = true;
		foreach (CutsceneResourceRow row in rows)
		{
			row.IsKept = keep;
		}
		_batchSelection = false;
		OnSelectionChanged();
	}

	private void OnSelectionChanged()
	{
		if (_batchSelection)
		{
			return;
		}
		if (PendingOnlyButton.IsChecked == true)
		{
			RefreshChapters();
			return;
		}
		foreach (CutsceneChapterRow chapter in _chapters)
		{
			chapter.RefreshSelection();
		}
		UpdateSummary();
	}

	private void UpdateSummary()
	{
		CutsceneResourceRow[] array = _items.Where((CutsceneResourceRow row) => row.IsVideo).ToArray();
		CutsceneResourceRow[] array2 = _items.Where((CutsceneResourceRow row) => row.IsAudio).ToArray();
		long num = _items.Sum((CutsceneResourceRow row) => row.AssetSize);
		int num2 = array.Count((CutsceneResourceRow row) => row.IsInstalled);
		int num3 = array2.Count((CutsceneResourceRow row) => row.IsInstalled);
		long num4 = _items.Sum((CutsceneResourceRow row) => row.DiskBytes);
		CutsceneResourceRow[] array3 = _items.Where((CutsceneResourceRow row) => row.IsRemovalPending).ToArray();
		CutsceneResourceRow[] array4 = _items.Where((CutsceneResourceRow row) => row.IsDownloadPending).ToArray();
		long num5 = array3.Sum((CutsceneResourceRow row) => row.DiskBytes);
		long bytes = array4.Sum((CutsceneResourceRow row) => row.DownloadBytes);
		long num6 = array4.Sum((CutsceneResourceRow row) => row.AssetSize - row.DiskBytes);
		long num7 = num6 - num5;
		InstallSummary.Text = ((array2.Length != 0) ? string.Format("Cutscene_InstallSummaryWithAudio".GetLocalized(), num2, array.Length, num3, array2.Length, FormatSize(num4), FormatSize(num)) : string.Format("Cutscene_InstallSummary".GetLocalized(), num2, array.Length, FormatSize(num4), FormatSize(num)));
		NetChangeText.Text = ((num7 == 0L) ? string.Empty : (((num7 < 0) ? "−" : "+") + FormatSize(Math.Abs(num7))));
		RetainedColumn.Width = Star(num4 - num5);
		RemovalColumn.Width = Star(num5);
		DownloadColumn.Width = Star(num6);
		AbsentColumn.Width = Star((num == 0L) ? 1 : (num - num4 - num6));
		RemovalText.Text = string.Format("Cutscene_DeleteSummary".GetLocalized(), FormatSize(num5));
		DownloadText.Text = string.Format("Cutscene_DownloadSummary".GetLocalized(), FormatSize(bytes));
		ApplyButton.IsEnabled = !_busy && (array3.Length != 0 || array4.Length != 0);
		int num8 = array3.Length + array4.Length;
		PendingOnlyButton.Content = string.Format("Cutscene_PendingFilter".GetLocalized(), num8);
		PendingOnlyButton.Visibility = ((num8 <= 0 && PendingOnlyButton.IsChecked != true) ? Visibility.Collapsed : Visibility.Visible);
		RemoveAetherItem.IsEnabled = array.Any((CutsceneResourceRow row) => row.IsInstalled && row.Video.Traveler == CutsceneTraveler.Aether);
		RemoveLumineItem.IsEnabled = array.Any((CutsceneResourceRow row) => row.IsInstalled && row.Video.Traveler == CutsceneTraveler.Lumine);
		ClearTravelerItem.IsEnabled = array.Any((CutsceneResourceRow row) => row.RemoveUnusedTraveler);
		bool flag = array2.Any((CutsceneResourceRow row) => row.IsInstalled && row.CanRemove);
		QueueLinkedAudioItem.IsEnabled = flag;
		QueueChineseAudioItem.IsEnabled = array2.Any((CutsceneResourceRow r) => r.AudioLanguageFolder == "Chinese" && r.IsInstalled && r.CanRemove);
		QueueEnglishAudioItem.IsEnabled = array2.Any((CutsceneResourceRow r) => r.AudioLanguageFolder == "English(US)" && r.IsInstalled && r.CanRemove);
		QueueJapaneseAudioItem.IsEnabled = array2.Any((CutsceneResourceRow r) => r.AudioLanguageFolder == "Japanese" && r.IsInstalled && r.CanRemove);
		QueueKoreanAudioItem.IsEnabled = array2.Any((CutsceneResourceRow r) => r.AudioLanguageFolder == "Korean" && r.IsInstalled && r.CanRemove);
		TravelerButton.IsEnabled = !_busy && (RemoveAetherItem.IsEnabled || RemoveLumineItem.IsEnabled || flag);
		LockCleanedItem.IsEnabled = !_busy && _items.Any((CutsceneResourceRow row) => !row.IsInstalled);
		UnlockCleanedItem.IsEnabled = !_busy && _items.Any((CutsceneResourceRow row) => row.IsStubbedLocked);
		CutsceneResourceRow[] array5 = _chapters.SelectMany((CutsceneChapterRow chapter) => chapter.Rows).Distinct().ToArray();
		KeepVisible.IsEnabled = !_busy && array5.Any((CutsceneResourceRow row) => row.CanToggle);
		KeepVisible.IsChecked = CutsceneChapterRow.GetKeepState(array5);
		VisibleSummary.Text = string.Format("Cutscene_VisibleSummary".GetLocalized(), array5.Count((CutsceneResourceRow row) => row.IsKept), array5.Length);
	}

	private async void OnApplyClick(object sender, RoutedEventArgs args)
	{
		CutsceneCatalog catalog = _catalog;
		if (_busy || (object)catalog == null)
		{
			return;
		}
		CutsceneChange[] videoChanges = (from row in _items
			where row.IsVideo && (row.IsRemovalPending || row.IsDownloadPending)
			select new CutsceneChange(row.Video, row.IsKept, row.RemoveUnusedTraveler)).ToArray();
		CutsceneAudioChange[] audioChanges = (from row in _items
			where row.IsAudio && (row.IsRemovalPending || row.IsDownloadPending)
			select new CutsceneAudioChange(row.Audio, row.IsKept)).ToArray();
		bool useStubLock = StubLockProtectionCheck.IsChecked == true;
		CancellationTokenSource work = new CancellationTokenSource();
		try
		{
			_work = work;
			SetBusy(busy: true);
			try
			{
				_ = 2;
				try
				{
					string text = ((videoChanges.Any((CutsceneChange c) => !c.Keep && !c.RemoveUnusedTraveler) || audioChanges.Any((CutsceneAudioChange c) => !c.Keep)) ? string.Format((useStubLock ? "Cutscene_ConfirmStubLock" : "Cutscene_Confirm").GetLocalized(), RemovalText.Text, DownloadText.Text) : (RemovalText.Text + " · " + DownloadText.Text));
					CutsceneTraveler? cutsceneTraveler = videoChanges.FirstOrDefault((CutsceneChange change) => change.RemoveUnusedTraveler)?.Video.Traveler;
					if (cutsceneTraveler.HasValue)
					{
						CutsceneTraveler valueOrDefault = cutsceneTraveler.GetValueOrDefault();
						text = text + "\n\n" + string.Format("Cutscene_ConfirmTraveler".GetLocalized(), valueOrDefault.DisplayName());
					}
					if (audioChanges.Any((CutsceneAudioChange c) => !c.Keep && c.Audio.IsSharedAcrossChapters))
					{
						text = text + "\n\n" + "Cutscene_ConfirmSharedAudio".GetLocalized();
					}
					if (await new ContentDialog
					{
						Title = "Cutscene_Apply".GetLocalized(),
						Content = new TextBlock
						{
							Text = text,
							TextWrapping = TextWrapping.Wrap
						},
						PrimaryButtonText = "Cutscene_Apply".GetLocalized(),
						CloseButtonText = "CancelBtn".GetLocalized(),
						DefaultButton = ContentDialogButton.Close,
						XamlRoot = RootGrid.XamlRoot
					}.ShowAsync() != ContentDialogResult.Primary || _closed)
					{
						goto end_IL_0191;
					}
					if (!string.Equals(await GetGameDirectoryAsync(), catalog.GameDirectory, StringComparison.OrdinalIgnoreCase))
					{
						ShowNotice(InfoBarSeverity.Warning, "Cutscene_RescanRequired".GetLocalized());
						goto end_IL_0191;
					}
					Notice.IsOpen = false;
					SetBusy(busy: true, "Cutscene_Apply".GetLocalized());
					Progress<GameServerConversionProgress> progress = new Progress<GameServerConversionProgress>(UpdateWorkProgress);
					await Task.Run(() => _service.ApplyResourceChangesAsync(catalog, videoChanges, audioChanges, useStubLock, progress, work.Token), work.Token);
					if (!_closed)
					{
						ShowNotice(InfoBarSeverity.Success, "Cutscene_Applied".GetLocalized());
					}
					goto end_IL_017a;
					end_IL_0191:;
				}
				catch (OperationCanceledException) when (work.IsCancellationRequested)
				{
					if (!_closed)
					{
						ShowNotice(InfoBarSeverity.Informational, "Cutscene_Stopped".GetLocalized());
					}
					goto end_IL_017a;
				}
				catch (Exception ex2)
				{
					if (!_closed)
					{
						string message = (ex2.Message.Contains("://", StringComparison.Ordinal) ? "Cutscene_ApplyFailed".GetLocalized() : ex2.Message);
						ShowNotice(InfoBarSeverity.Error, message);
					}
					goto end_IL_017a;
				}
				return;
				end_IL_017a:;
			}
			finally
			{
				_work = null;
				if (!_closed)
				{
					if (OperationProgress.Visibility == Visibility.Visible)
					{
						try
						{
							CutsceneCatalog catalog2 = await Task.Run(() => _service.RefreshCutscenes(catalog));
							if (!_closed)
							{
								BindCatalog(catalog2);
							}
						}
						catch (Exception)
						{
							if (!_closed)
							{
								BindCatalog(null);
								ShowNotice(InfoBarSeverity.Warning, "Cutscene_RescanRequired".GetLocalized());
							}
						}
					}
					if (!_closed)
					{
						SetBusy(busy: false);
					}
				}
			}
		}
		finally
		{
			if (work != null)
			{
				((IDisposable)work).Dispose();
			}
		}
	}

	private void OnCancelClick(object sender, RoutedEventArgs args)
	{
		_work?.Cancel();
	}

	private void UpdateWorkProgress(GameServerConversionProgress value)
	{
		if (!_closed && _busy)
		{
			WorkStatus.Text = value.Stage;
			WorkProgress.IsIndeterminate = value.TotalChunks == 0;
			WorkProgress.Value = value.Percent;
		}
	}

	private void SetBusy(bool busy, string? status = null)
	{
		_busy = busy;
		ChapterList.IsEnabled = !busy;
		bool isEnabled = !busy && (object)_nameCatalog != null;
		ResourceActionsButton.IsEnabled = isEnabled;
		RefreshButton.IsEnabled = isEnabled;
		QuickCatalogUpdateLink.IsEnabled = isEnabled;
		FetchCatalogButton.IsEnabled = !busy;
		ImportCatalogButton.IsEnabled = !busy;
		SearchBox.IsEnabled = isEnabled;
		ShowReleaseVersion.IsEnabled = isEnabled;
		ShowClipCount.IsEnabled = isEnabled;
		ShowPlaybackExport.IsEnabled = isEnabled;
		ResourceScopeFilter.IsEnabled = !busy;
		AudioLanguageFilter.IsEnabled = !busy && GetSelectedResourceScope() != "Video";
		SortDirection.IsEnabled = !busy;
		PendingOnlyButton.IsEnabled = !busy;
		StubLockProtectionCheck.IsEnabled = !busy;
		Filters.IsEnabled = !busy;
		foreach (SelectorBarItem item in Filters.Items)
		{
			item.IsEnabled = !busy;
		}
		OperationProgress.Visibility = ((status == null) ? Visibility.Collapsed : Visibility.Visible);
		CancelButton.Visibility = OperationProgress.Visibility;
		WorkStatus.Text = status ?? string.Empty;
		WorkProgress.IsIndeterminate = busy;
		UpdateCatalogAvailability();
		UpdateExpandButton();
		UpdateSummary();
	}

	private void ShowNotice(InfoBarSeverity severity, string message)
	{
		Notice.Severity = severity;
		Notice.Message = message;
		Notice.IsOpen = true;
	}

	private static GridLength Star(long bytes)
	{
		return new GridLength(Math.Max(0L, bytes), GridUnitType.Star);
	}

	internal static string FormatSize(long bytes)
	{
		if (bytes >= 1073741824)
		{
			return $"{(double)bytes / 1073741824.0:0.##} GB";
		}
		return $"{(double)bytes / 1048576.0:0.##} MB";
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///Views/Windows/CutsceneResourcesWindow.xaml");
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
			RootGrid.Loaded += OnLoaded;
			break;
		case 4:
			AppTitleBar = target.As<Grid>();
			break;
		case 5:
			ManagementHeader = target.As<Grid>();
			break;
		case 6:
			CatalogSetup = target.As<Grid>();
			break;
		case 7:
			ManagementList = target.As<Grid>();
			break;
		case 8:
			Notice = target.As<InfoBar>();
			break;
		case 9:
			Footer = target.As<Border>();
			break;
		case 10:
			ChangeActions = target.As<Grid>();
			break;
		case 11:
			OperationProgress = target.As<Grid>();
			break;
		case 12:
			CancelButton = target.As<Button>();
			CancelButton.Click += OnCancelClick;
			break;
		case 13:
			WorkProgress = target.As<ProgressBar>();
			break;
		case 14:
			WorkStatus = target.As<TextBlock>();
			break;
		case 15:
			ApplyButton = target.As<Button>();
			ApplyButton.Click += OnApplyClick;
			break;
		case 16:
			StubLockProtectionCheck = target.As<CheckBox>();
			break;
		case 17:
			DownloadText = target.As<TextBlock>();
			break;
		case 18:
			RemovalText = target.As<TextBlock>();
			break;
		case 19:
			ChapterList = target.As<ListView>();
			break;
		case 20:
			EmptyText = target.As<TextBlock>();
			break;
		case 25:
			target.As<Button>().Click += OnPlayLocalCutsceneClick;
			break;
		case 26:
			target.As<Button>().Click += OnExportLocalCutsceneClick;
			break;
		case 27:
			target.As<CheckBox>().Click += OnKeepChapterClick;
			break;
		case 28:
			target.As<Button>().Click += OnToggleChapterExpandClick;
			break;
		case 29:
			target.As<Button>().Click += OnExportChapterClick;
			break;
		case 33:
			target.As<TextBlock>().DataContextChanged += OnChapterBadgeContextChanged;
			break;
		case 36:
			KeepVisible = target.As<CheckBox>();
			KeepVisible.Click += OnKeepVisibleClick;
			break;
		case 37:
			ExpandButton = target.As<Button>();
			ExpandButton.Click += OnExpandClick;
			break;
		case 38:
			ExpandButtonIcon = target.As<FontIcon>();
			break;
		case 39:
			ExpandButtonText = target.As<TextBlock>();
			break;
		case 40:
			VisibleSummary = target.As<TextBlock>();
			break;
		case 41:
			FetchCatalogButton = target.As<Button>();
			FetchCatalogButton.Click += OnUpdateNameCatalogClick;
			break;
		case 42:
			ImportCatalogButton = target.As<Button>();
			ImportCatalogButton.Click += OnImportCatalogClick;
			break;
		case 43:
			Filters = target.As<SelectorBar>();
			Filters.SelectionChanged += OnCategoryFilterChanged;
			break;
		case 44:
			ResourceScopeFilter = target.As<ComboBox>();
			ResourceScopeFilter.SelectionChanged += OnResourceScopeChanged;
			break;
		case 45:
			AudioLanguageFilter = target.As<ComboBox>();
			AudioLanguageFilter.SelectionChanged += OnAudioLanguageChanged;
			break;
		case 46:
			SortDirection = target.As<ComboBox>();
			SortDirection.SelectionChanged += OnSortChanged;
			break;
		case 47:
			PendingOnlyButton = target.As<ToggleButton>();
			PendingOnlyButton.Click += OnPendingOnlyClick;
			break;
		case 48:
			ShowReleaseVersion = target.As<CheckBox>();
			ShowReleaseVersion.Click += OnDisplayOptionsChanged;
			break;
		case 49:
			ShowClipCount = target.As<CheckBox>();
			ShowClipCount.Click += OnDisplayOptionsChanged;
			break;
		case 50:
			ShowPlaybackExport = target.As<CheckBox>();
			ShowPlaybackExport.Click += OnDisplayOptionsChanged;
			break;
		case 51:
			SearchBox = target.As<AutoSuggestBox>();
			SearchBox.TextChanged += OnSearchChanged;
			break;
		case 52:
			TravelerButton = target.As<DropDownButton>();
			break;
		case 53:
			ResourceActionsButton = target.As<DropDownButton>();
			break;
		case 54:
			target.As<MenuFlyoutItem>().Click += OnUpdateNameCatalogClick;
			break;
		case 55:
			target.As<MenuFlyoutItem>().Click += OnImportCatalogClick;
			break;
		case 56:
			target.As<MenuFlyoutItem>().Click += OnVoicePacksClick;
			break;
		case 57:
			LockCleanedItem = target.As<MenuFlyoutItem>();
			LockCleanedItem.Click += OnLockCleanedClick;
			break;
		case 58:
			UnlockCleanedItem = target.As<MenuFlyoutItem>();
			UnlockCleanedItem.Click += OnUnlockCleanedClick;
			break;
		case 59:
			target.As<MenuFlyoutItem>().Click += OnPersistentBypassClick;
			break;
		case 60:
			MediaToolsSeparator = target.As<MenuFlyoutSeparator>();
			break;
		case 61:
			AutoSetupToolsItem = target.As<MenuFlyoutItem>();
			AutoSetupToolsItem.Click += OnAutoSetupToolsClick;
			break;
		case 62:
			ChooseDecoderItem = target.As<MenuFlyoutItem>();
			ChooseDecoderItem.Click += OnChooseDecoderClick;
			break;
		case 63:
			ChooseFfmpegItem = target.As<MenuFlyoutItem>();
			ChooseFfmpegItem.Click += OnChooseFfmpegClick;
			break;
		case 64:
			ClearPreviewCacheItem = target.As<MenuFlyoutItem>();
			ClearPreviewCacheItem.Click += OnClearPreviewCacheClick;
			break;
		case 65:
			RemoveAetherItem = target.As<MenuFlyoutItem>();
			RemoveAetherItem.Click += OnRemoveAetherClick;
			break;
		case 66:
			RemoveLumineItem = target.As<MenuFlyoutItem>();
			RemoveLumineItem.Click += OnRemoveLumineClick;
			break;
		case 67:
			ClearTravelerItem = target.As<MenuFlyoutItem>();
			ClearTravelerItem.Click += OnClearTravelerClick;
			break;
		case 68:
			QueueLinkedAudioItem = target.As<MenuFlyoutItem>();
			QueueLinkedAudioItem.Click += OnQueueLinkedAudioClick;
			break;
		case 69:
			QueueAudioByLangSubMenu = target.As<MenuFlyoutSubItem>();
			break;
		case 70:
			QueueChineseAudioItem = target.As<MenuFlyoutItem>();
			QueueChineseAudioItem.Click += OnQueueAudioByLanguageClick;
			break;
		case 71:
			QueueEnglishAudioItem = target.As<MenuFlyoutItem>();
			QueueEnglishAudioItem.Click += OnQueueAudioByLanguageClick;
			break;
		case 72:
			QueueJapaneseAudioItem = target.As<MenuFlyoutItem>();
			QueueJapaneseAudioItem.Click += OnQueueAudioByLanguageClick;
			break;
		case 73:
			QueueKoreanAudioItem = target.As<MenuFlyoutItem>();
			QueueKoreanAudioItem.Click += OnQueueAudioByLanguageClick;
			break;
		case 74:
			RetainedColumn = target.As<ColumnDefinition>();
			break;
		case 75:
			RemovalColumn = target.As<ColumnDefinition>();
			break;
		case 76:
			DownloadColumn = target.As<ColumnDefinition>();
			break;
		case 77:
			AbsentColumn = target.As<ColumnDefinition>();
			break;
		case 78:
			QuickCatalogUpdateLink = target.As<Button>();
			QuickCatalogUpdateLink.Click += OnUpdateNameCatalogClick;
			break;
		case 79:
			RefreshButton = target.As<Button>();
			RefreshButton.Click += OnRefreshClick;
			break;
		case 80:
			GameVersionText = target.As<TextBlock>();
			break;
		case 81:
			InstallSummary = target.As<TextBlock>();
			break;
		case 82:
			NetChangeText = target.As<TextBlock>();
			break;
		}
		_contentLoaded = true;
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public IComponentConnector GetBindingConnector(int connectionId, object target)
	{
		IComponentConnector result = null;
		if (connectionId == 22)
		{
			Grid grid = (Grid)target;
			CutsceneResourcesWindow_obj22_Bindings cutsceneResourcesWindow_obj22_Bindings = new CutsceneResourcesWindow_obj22_Bindings();
			result = cutsceneResourcesWindow_obj22_Bindings;
			cutsceneResourcesWindow_obj22_Bindings.SetDataRoot(grid.DataContext);
			grid.DataContextChanged += cutsceneResourcesWindow_obj22_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(grid, cutsceneResourcesWindow_obj22_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(grid, cutsceneResourcesWindow_obj22_Bindings);
		}
		return result;
	}
}
