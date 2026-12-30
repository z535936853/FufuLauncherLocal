using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using FufuLauncher.Helpers;
using FufuLauncher.Models;
using FufuLauncher.Services.Help;
using FufuLauncher.ViewModels;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.Media.Animation;
using Microsoft.Web.WebView2.Core;
using WinRT;
using WinRT.FufuLauncherVtableClasses;
using Windows.System;
using Windows.UI;

namespace FufuLauncher.Views;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.IUIElementOverrides")]
[WinRTExposedType(typeof(FufuLauncher_Views_PluginPageWinRTTypeDetails))]
public sealed class HelpPage : Page, IComponentConnector
{
	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private interface IHelpPage_Bindings
	{
		void Initialize();

		void Update();

		void StopTracking();

		void DisconnectUnloadedObject(int connectionId);
	}

	private interface IHelpPage_BindingsScopeConnector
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

		public static void Set_Microsoft_UI_Xaml_Controls_ProgressRing_IsActive(ProgressRing obj, bool value)
		{
			obj.IsActive = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(TextBlock obj, string value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = targetNullValue;
			}
			obj.Text = value ?? string.Empty;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_ContentControl_Content(ContentControl obj, object value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = XamlBindingHelper.ConvertValue(typeof(object), targetNullValue);
			}
			obj.Content = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(ItemsControl obj, object value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = XamlBindingHelper.ConvertValue(typeof(object), targetNullValue);
			}
			obj.ItemsSource = value;
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(FufuLauncher_Views_GachaAnalysisWindow_GachaAnalysisWindow_obj30_BindingsWinRTTypeDetails))]
	private class HelpPage_obj18_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, IHelpPage_Bindings
	{
		private DocSearchHit dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private bool removedDataContextHandler;

		private WeakReference obj18;

		private TextBlock obj19;

		private TextBlock obj20;

		private TextBlock obj21;

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 18:
				obj18 = new WeakReference(target.As<StackPanel>());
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
					StackPanel stackPanel = obj18.Target as StackPanel;
					if (stackPanel != null)
					{
						stackPanel.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<DocSearchHit>(), 1 << phase);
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
				dataRoot = newDataRoot.As<DocSearchHit>();
				return true;
			}
			return false;
		}

		private void Update_(DocSearchHit obj, int phase)
		{
			if (obj != null && (phase & -2147483647) != 0)
			{
				Update_Title(obj.Title, phase);
				Update_Subtitle(obj.Subtitle, phase);
				Update_Preview(obj.Preview, phase);
			}
		}

		private void Update_Title(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj19, obj, null);
			}
		}

		private void Update_Subtitle(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj20, obj, null);
			}
		}

		private void Update_Preview(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj21, obj, null);
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.Markup.IComponentConnector")]
	[WinRTExposedType(typeof(FufuLauncher_Views_AboutPage_AboutPage_obj1_BindingsWinRTTypeDetails))]
	private class HelpPage_obj1_Bindings : IComponentConnector, IHelpPage_Bindings
	{
		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		private class HelpPage_obj1_BindingsTracking
		{
			private WeakReference<HelpPage_obj1_Bindings> weakRefToBindingObj;

			private HelpViewModel cache_ViewModel;

			private ObservableCollection<DocSearchHit> cache_ViewModel_SearchHits;

			public HelpPage_obj1_BindingsTracking(HelpPage_obj1_Bindings obj)
			{
				weakRefToBindingObj = new WeakReference<HelpPage_obj1_Bindings>(obj);
			}

			public HelpPage_obj1_Bindings TryGetBindingObject()
			{
				HelpPage_obj1_Bindings target = null;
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
				UpdateChildListeners_ViewModel_SearchHits(null);
			}

			public void PropertyChanged_ViewModel(object sender, PropertyChangedEventArgs e)
			{
				HelpPage_obj1_Bindings helpPage_obj1_Bindings = TryGetBindingObject();
				if (helpPage_obj1_Bindings == null)
				{
					return;
				}
				string propertyName = e.PropertyName;
				HelpViewModel helpViewModel = sender as HelpViewModel;
				if (string.IsNullOrEmpty(propertyName))
				{
					if (helpViewModel != null)
					{
						helpPage_obj1_Bindings.Update_ViewModel_ShowTranslateButton(helpViewModel.ShowTranslateButton, 1073741824);
						helpPage_obj1_Bindings.Update_ViewModel_IsTranslating(helpViewModel.IsTranslating, 1073741824);
						helpPage_obj1_Bindings.Update_ViewModel_TranslationProgress(helpViewModel.TranslationProgress, 1073741824);
						helpPage_obj1_Bindings.Update_ViewModel_TranslateButtonText(helpViewModel.TranslateButtonText, 1073741824);
						helpPage_obj1_Bindings.Update_ViewModel_IsLoading(helpViewModel.IsLoading, 1073741824);
						helpPage_obj1_Bindings.Update_ViewModel_SearchHits(helpViewModel.SearchHits, 1073741824);
					}
					return;
				}
				switch (propertyName)
				{
				case "ShowTranslateButton":
					if (helpViewModel != null)
					{
						helpPage_obj1_Bindings.Update_ViewModel_ShowTranslateButton(helpViewModel.ShowTranslateButton, 1073741824);
					}
					break;
				case "IsTranslating":
					if (helpViewModel != null)
					{
						helpPage_obj1_Bindings.Update_ViewModel_IsTranslating(helpViewModel.IsTranslating, 1073741824);
					}
					break;
				case "TranslationProgress":
					if (helpViewModel != null)
					{
						helpPage_obj1_Bindings.Update_ViewModel_TranslationProgress(helpViewModel.TranslationProgress, 1073741824);
					}
					break;
				case "TranslateButtonText":
					if (helpViewModel != null)
					{
						helpPage_obj1_Bindings.Update_ViewModel_TranslateButtonText(helpViewModel.TranslateButtonText, 1073741824);
					}
					break;
				case "IsLoading":
					if (helpViewModel != null)
					{
						helpPage_obj1_Bindings.Update_ViewModel_IsLoading(helpViewModel.IsLoading, 1073741824);
					}
					break;
				case "SearchHits":
					if (helpViewModel != null)
					{
						helpPage_obj1_Bindings.Update_ViewModel_SearchHits(helpViewModel.SearchHits, 1073741824);
					}
					break;
				}
			}

			public void UpdateChildListeners_ViewModel(HelpViewModel obj)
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

			public void PropertyChanged_ViewModel_SearchHits(object sender, PropertyChangedEventArgs e)
			{
				if (TryGetBindingObject() != null)
				{
					string.IsNullOrEmpty(e.PropertyName);
				}
			}

			public void CollectionChanged_ViewModel_SearchHits(object sender, NotifyCollectionChangedEventArgs e)
			{
				TryGetBindingObject();
			}

			public void UpdateChildListeners_ViewModel_SearchHits(ObservableCollection<DocSearchHit> obj)
			{
				if (obj != cache_ViewModel_SearchHits)
				{
					if (cache_ViewModel_SearchHits != null)
					{
						((INotifyPropertyChanged)cache_ViewModel_SearchHits).PropertyChanged -= PropertyChanged_ViewModel_SearchHits;
						((INotifyCollectionChanged)cache_ViewModel_SearchHits).CollectionChanged -= CollectionChanged_ViewModel_SearchHits;
						cache_ViewModel_SearchHits = null;
					}
					if (obj != null)
					{
						cache_ViewModel_SearchHits = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_ViewModel_SearchHits;
						((INotifyCollectionChanged)obj).CollectionChanged += CollectionChanged_ViewModel_SearchHits;
					}
				}
			}
		}

		private HelpPage dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private StackPanel obj5;

		private ProgressRing obj7;

		private TextBlock obj8;

		private Button obj9;

		private ProgressRing obj12;

		private ListView obj16;

		private HelpPage_obj1_BindingsTracking bindingsTracking;

		public HelpPage_obj1_Bindings()
		{
			bindingsTracking = new HelpPage_obj1_BindingsTracking(this);
		}

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 5:
				obj5 = target.As<StackPanel>();
				break;
			case 7:
				obj7 = target.As<ProgressRing>();
				break;
			case 8:
				obj8 = target.As<TextBlock>();
				break;
			case 9:
				obj9 = target.As<Button>();
				break;
			case 12:
				obj12 = target.As<ProgressRing>();
				break;
			case 16:
				obj16 = target.As<ListView>();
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
				dataRoot = newDataRoot.As<HelpPage>();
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

		private void Update_(HelpPage obj, int phase)
		{
			if (obj != null && (phase & -1073741823) != 0)
			{
				Update_ViewModel(obj.ViewModel, phase);
			}
		}

		private void Update_ViewModel(HelpViewModel obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_ViewModel(obj);
			if (obj != null && (phase & -1073741823) != 0)
			{
				Update_ViewModel_ShowTranslateButton(obj.ShowTranslateButton, phase);
				Update_ViewModel_IsTranslating(obj.IsTranslating, phase);
				Update_ViewModel_TranslationProgress(obj.TranslationProgress, phase);
				Update_ViewModel_TranslateButtonText(obj.TranslateButtonText, phase);
				Update_ViewModel_IsLoading(obj.IsLoading, phase);
				Update_ViewModel_SearchHits(obj.SearchHits, phase);
			}
		}

		private void Update_ViewModel_ShowTranslateButton(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				Update_ViewModel_ShowTranslateButton_Cast_ShowTranslateButton_To_Visibility((!obj) ? Visibility.Collapsed : Visibility.Visible, phase);
			}
		}

		private void Update_ViewModel_ShowTranslateButton_Cast_ShowTranslateButton_To_Visibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj5, obj);
			}
		}

		private void Update_ViewModel_IsTranslating(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ProgressRing_IsActive(obj7, obj);
			}
		}

		private void Update_ViewModel_TranslationProgress(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj8, obj, null);
			}
		}

		private void Update_ViewModel_TranslateButtonText(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ContentControl_Content(obj9, obj, null);
			}
		}

		private void Update_ViewModel_IsLoading(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ProgressRing_IsActive(obj12, obj);
			}
		}

		private void Update_ViewModel_SearchHits(ObservableCollection<DocSearchHit> obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_ViewModel_SearchHits(obj);
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj16, obj, null);
			}
		}
	}

	private readonly Dictionary<TreeViewNode, DocItem> _nodeToDocItemMap = new Dictionary<TreeViewNode, DocItem>();

	private Microsoft.UI.Dispatching.DispatcherQueueTimer? _searchFlyoutDebounce;

	private Microsoft.UI.Dispatching.DispatcherQueueTimer? _renderDebounce;

	private Task? _webInitialization;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Storyboard EntranceStoryboard;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Storyboard ExitStoryboard;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid RootLayoutGrid;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private WebView2 HelpWebView;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button TranslateToggleButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBox SearchBox;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TreeView DirectoryTreeView;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Flyout DocSearchResultsFlyout;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock SearchFlyoutSummary;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ListView SearchHitsList;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private bool _contentLoaded;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private IHelpPage_Bindings Bindings;

	public HelpViewModel ViewModel { get; } = new HelpViewModel();

	private string AccentColor
	{
		get
		{
			if (Application.Current.Resources.TryGetValue("SystemAccentColor", out var value) && value is Color color)
			{
				return $"#{color.R:X2}{color.G:X2}{color.B:X2}";
			}
			if (base.ActualTheme != ElementTheme.Dark)
			{
				return "#005FB8";
			}
			return "#4CC2FF";
		}
	}

	public HelpPage()
	{
		InitializeComponent();
		base.Loaded += HelpPage_Loaded;
		ViewModel.PropertyChanged += ViewModel_PropertyChanged;
		base.ActualThemeChanged += delegate
		{
			RequestRender();
		};
	}

	private void ViewModel_PropertyChanged(object? sender, PropertyChangedEventArgs e)
	{
		bool flag;
		switch (e.PropertyName)
		{
		case "MarkdownContent":
		case "MarkdownUriPrefix":
		case "CurrentTitle":
		case "CurrentCategory":
		case "CurrentAuthor":
		case "CurrentDate":
			flag = true;
			break;
		default:
			flag = false;
			break;
		}
		if (flag)
		{
			RequestRender();
		}
	}

	private void RequestRender()
	{
		if ((object)_renderDebounce == null)
		{
			RenderAsync();
			return;
		}
		_renderDebounce.Stop();
		_renderDebounce.Start();
	}

	private async void RenderDebounce_Tick()
	{
		await RenderAsync();
	}

	private async Task RenderAsync()
	{
		CoreWebView2 coreWebView = await EnsureCoreWebViewAsync();
		if ((object)coreWebView != null)
		{
			bool dark = base.ActualTheme == ElementTheme.Dark;
			HelpDocumentMeta meta = new HelpDocumentMeta(ViewModel.CurrentTitle, ViewModel.CurrentCategory, ViewModel.CurrentAuthor, ViewModel.CurrentDate);
			string htmlContent = HelpDocumentRenderer.Render(ViewModel.MarkdownContent, meta, ViewModel.MarkdownUriPrefix, dark, AccentColor);
			coreWebView.NavigateToString(htmlContent);
		}
	}

	private async Task<CoreWebView2?> EnsureCoreWebViewAsync()
	{
		try
		{
			if (_webInitialization == null)
			{
				_webInitialization = InitializeWebViewAsync();
			}
			await _webInitialization;
			return HelpWebView.CoreWebView2;
		}
		catch
		{
			_webInitialization = null;
			return null;
		}
	}

	private async Task InitializeWebViewAsync()
	{
		await HelpWebView.EnsureCoreWebView2Async();
		LocalWebPolicy.Attach(HelpWebView.CoreWebView2);
		CoreWebView2 coreWebView = HelpWebView.CoreWebView2;
		CoreWebView2Settings settings = coreWebView.Settings;
		settings.IsWebMessageEnabled = false;
		settings.AreHostObjectsAllowed = false;
		settings.AreDevToolsEnabled = false;
		settings.AreDefaultScriptDialogsEnabled = false;
		settings.IsStatusBarEnabled = false;
		HelpWebView.DefaultBackgroundColor = ((base.ActualTheme == ElementTheme.Dark) ? Color.FromArgb(byte.MaxValue, 28, 28, 30) : Color.FromArgb(byte.MaxValue, 251, 251, 251));
		if (HelpDocumentRenderer.HasCustomFont)
		{
			coreWebView.SetVirtualHostNameToFolderMapping("fufu.fonts", HelpDocumentRenderer.CustomFontDirectory, CoreWebView2HostResourceAccessKind.Allow);
		}
		coreWebView.NavigationStarting += delegate(CoreWebView2 sender, CoreWebView2NavigationStartingEventArgs e)
		{
			if (HelpDocumentRenderer.TryExternalUri(e.Uri, out Uri uri))
			{
				e.Cancel = true;
				Launcher.LaunchUriAsync(uri);
			}
		};
		coreWebView.NewWindowRequested += delegate(CoreWebView2 sender, CoreWebView2NewWindowRequestedEventArgs e)
		{
			e.Handled = true;
			if (HelpDocumentRenderer.TryExternalUri(e.Uri, out Uri uri))
			{
				Launcher.LaunchUriAsync(uri);
			}
		};
		coreWebView.PermissionRequested += delegate(CoreWebView2 _, CoreWebView2PermissionRequestedEventArgs e)
		{
			e.State = CoreWebView2PermissionState.Deny;
		};
	}

	private async void HelpPage_Loaded(object sender, RoutedEventArgs e)
	{
		EntranceStoryboard.Begin();
		if ((object)_searchFlyoutDebounce == null)
		{
			_searchFlyoutDebounce = CreateDebounceTimer(320, SearchFlyoutDebounce_Tick);
		}
		if ((object)_renderDebounce == null)
		{
			_renderDebounce = CreateDebounceTimer(180, RenderDebounce_Tick);
		}
		RenderAsync();
		await ViewModel.InitializeAsync();
		BuildTree(string.Empty);
	}

	private static Microsoft.UI.Dispatching.DispatcherQueueTimer? CreateDebounceTimer(int intervalMs, Action onTick)
	{
		Microsoft.UI.Dispatching.DispatcherQueue forCurrentThread = Microsoft.UI.Dispatching.DispatcherQueue.GetForCurrentThread();
		if ((object)forCurrentThread == null)
		{
			return null;
		}
		Microsoft.UI.Dispatching.DispatcherQueueTimer dispatcherQueueTimer = forCurrentThread.CreateTimer();
		dispatcherQueueTimer.Interval = TimeSpan.FromMilliseconds(intervalMs);
		dispatcherQueueTimer.IsRepeating = false;
		dispatcherQueueTimer.Tick += delegate
		{
			onTick();
		};
		return dispatcherQueueTimer;
	}

	private void BuildTree(string? filter)
	{
		string text = (filter ?? string.Empty).Trim();
		DirectoryTreeView.RootNodes.Clear();
		_nodeToDocItemMap.Clear();
		ViewModel.UpdateSearchHits(text);
		if (string.IsNullOrEmpty(text))
		{
			foreach (DocCategory allCategory in ViewModel.AllCategories)
			{
				TreeViewNode treeViewNode = new TreeViewNode
				{
					Content = allCategory.CategoryName,
					IsExpanded = true
				};
				foreach (DocItem item in allCategory.Items)
				{
					TreeViewNode treeViewNode2 = new TreeViewNode
					{
						Content = item.Title
					};
					_nodeToDocItemMap[treeViewNode2] = item;
					treeViewNode.Children.Add(treeViewNode2);
				}
				DirectoryTreeView.RootNodes.Add(treeViewNode);
			}
			return;
		}
		foreach (IGrouping<string, DocSearchHit> item2 in from h in ViewModel.SearchHits
			group h by h.CategoryName)
		{
			TreeViewNode treeViewNode3 = new TreeViewNode
			{
				Content = item2.Key,
				IsExpanded = true
			};
			foreach (DocSearchHit item3 in item2)
			{
				TreeViewNode treeViewNode4 = new TreeViewNode
				{
					Content = item3.Item.Title
				};
				_nodeToDocItemMap[treeViewNode4] = item3.Item;
				treeViewNode3.Children.Add(treeViewNode4);
			}
			if (treeViewNode3.Children.Count > 0)
			{
				DirectoryTreeView.RootNodes.Add(treeViewNode3);
			}
		}
	}

	private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
	{
		string text = (SearchBox.Text ?? string.Empty).Trim();
		if (string.IsNullOrEmpty(text))
		{
			_searchFlyoutDebounce?.Stop();
			HideSearchFlyout();
			BuildTree(string.Empty);
		}
		else
		{
			BuildTree(text);
			_searchFlyoutDebounce?.Stop();
			_searchFlyoutDebounce?.Start();
		}
	}

	private void SearchFlyoutDebounce_Tick()
	{
		string text = (SearchBox.Text ?? string.Empty).Trim();
		if (string.IsNullOrEmpty(text))
		{
			HideSearchFlyout();
			return;
		}
		ViewModel.UpdateSearchHits(text);
		int count = ViewModel.SearchHits.Count;
		SearchFlyoutSummary.Text = ((count > 0) ? string.Format("HelpPage_SearchResults".GetLocalized(), count) : "HelpPage_NoResults".GetLocalized());
		FlyoutBase.ShowAttachedFlyout(SearchBox);
	}

	private void HideSearchFlyout()
	{
		if (FlyoutBase.GetAttachedFlyout(SearchBox) is Flyout flyout)
		{
			flyout.Hide();
		}
	}

	private async void SearchHitsList_ItemClick(object sender, ItemClickEventArgs e)
	{
		if (e.ClickedItem is DocSearchHit docSearchHit)
		{
			await ViewModel.LoadDocumentAsync(docSearchHit.Item);
			HideSearchFlyout();
		}
	}

	private async void DirectoryTreeView_ItemInvoked(TreeView sender, TreeViewItemInvokedEventArgs args)
	{
		if (args.InvokedItem is TreeViewNode treeViewNode)
		{
			if (_nodeToDocItemMap.TryGetValue(treeViewNode, out DocItem value))
			{
				await ViewModel.LoadDocumentAsync(value);
			}
			else
			{
				treeViewNode.IsExpanded = !treeViewNode.IsExpanded;
			}
		}
	}

	private void TranslateToggleButton_Click(object sender, RoutedEventArgs e)
	{
		if (ViewModel.ToggleTranslationCommand.CanExecute(null))
		{
			ViewModel.ToggleTranslationCommand.Execute(null);
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///Views/Pages/HelpPage.xaml");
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
			EntranceStoryboard = target.As<Storyboard>();
			break;
		case 3:
			ExitStoryboard = target.As<Storyboard>();
			break;
		case 4:
			RootLayoutGrid = target.As<Grid>();
			break;
		case 6:
			HelpWebView = target.As<WebView2>();
			break;
		case 9:
			TranslateToggleButton = target.As<Button>();
			TranslateToggleButton.Click += TranslateToggleButton_Click;
			break;
		case 10:
			SearchBox = target.As<TextBox>();
			SearchBox.TextChanged += SearchBox_TextChanged;
			break;
		case 11:
			DirectoryTreeView = target.As<TreeView>();
			DirectoryTreeView.ItemInvoked += DirectoryTreeView_ItemInvoked;
			break;
		case 14:
			DocSearchResultsFlyout = target.As<Flyout>();
			break;
		case 15:
			SearchFlyoutSummary = target.As<TextBlock>();
			break;
		case 16:
			SearchHitsList = target.As<ListView>();
			SearchHitsList.ItemClick += SearchHitsList_ItemClick;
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
			Page obj = (Page)target;
			HelpPage_obj1_Bindings helpPage_obj1_Bindings = new HelpPage_obj1_Bindings();
			result = helpPage_obj1_Bindings;
			helpPage_obj1_Bindings.SetDataRoot(this);
			Bindings = helpPage_obj1_Bindings;
			obj.Loading += helpPage_obj1_Bindings.Loading;
			break;
		}
		case 18:
		{
			StackPanel stackPanel = (StackPanel)target;
			HelpPage_obj18_Bindings helpPage_obj18_Bindings = new HelpPage_obj18_Bindings();
			result = helpPage_obj18_Bindings;
			helpPage_obj18_Bindings.SetDataRoot(stackPanel.DataContext);
			stackPanel.DataContextChanged += helpPage_obj18_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(stackPanel, helpPage_obj18_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(stackPanel, helpPage_obj18_Bindings);
			break;
		}
		}
		return result;
	}
}
