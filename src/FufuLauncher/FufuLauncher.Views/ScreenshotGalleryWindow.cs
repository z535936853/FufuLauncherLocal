using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FufuLauncher.Activation;
using FufuLauncher.Helpers;
using FufuLauncher.Models;
using Microsoft.UI;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Animation;
using Microsoft.UI.Xaml.Media.Imaging;
using Microsoft.VisualBasic.FileIO;
using WinRT;
using WinRT.FufuLauncherVtableClasses;
using WinRT.Interop;
using Windows.ApplicationModel.DataTransfer;
using Windows.Storage;
using Windows.System;

namespace FufuLauncher.Views;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.Markup.IComponentConnector")]
[WinRTExposedType(typeof(FufuLauncher_Views_AboutPage_AboutPage_obj1_BindingsWinRTTypeDetails))]
public sealed class ScreenshotGalleryWindow : Window, IComponentConnector
{
	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private interface IScreenshotGalleryWindow_Bindings
	{
		void Initialize();

		void Update();

		void StopTracking();

		void DisconnectUnloadedObject(int connectionId);
	}

	private interface IScreenshotGalleryWindow_BindingsScopeConnector
	{
		WeakReference Parent { get; set; }

		bool ContainsElement(int connectionId);

		void RegisterForElementConnection(int connectionId, IComponentConnector connector);
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	private static class XamlBindingSetters
	{
		public static void Set_Microsoft_UI_Xaml_Controls_Image_Source(Image obj, ImageSource value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = (ImageSource)XamlBindingHelper.ConvertValue(typeof(ImageSource), targetNullValue);
			}
			obj.Source = value;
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
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(FufuLauncher_Views_GachaAnalysisWindow_GachaAnalysisWindow_obj30_BindingsWinRTTypeDetails))]
	private class ScreenshotGalleryWindow_obj11_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, IScreenshotGalleryWindow_Bindings
	{
		private ScreenshotItem dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private bool removedDataContextHandler;

		private WeakReference obj11;

		private Image obj12;

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 11:
				obj11 = new WeakReference(target.As<ScrollViewer>());
				break;
			case 12:
				obj12 = target.As<Image>();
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
					ScrollViewer scrollViewer = obj11.Target as ScrollViewer;
					if (scrollViewer != null)
					{
						scrollViewer.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<ScreenshotItem>(), 1 << phase);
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
				dataRoot = newDataRoot.As<ScreenshotItem>();
				return true;
			}
			return false;
		}

		private void Update_(ScreenshotItem obj, int phase)
		{
			if (obj != null && (phase & -2147483647) != 0)
			{
				Update_ImageSource(obj.ImageSource, phase);
			}
		}

		private void Update_ImageSource(BitmapImage obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Image_Source(obj12, obj, null);
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(FufuLauncher_Views_GachaAnalysisWindow_GachaAnalysisWindow_obj30_BindingsWinRTTypeDetails))]
	private class ScreenshotGalleryWindow_obj23_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, IScreenshotGalleryWindow_Bindings
	{
		private ScreenshotGroup dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private bool removedDataContextHandler;

		private WeakReference obj23;

		public void Connect(int connectionId, object target)
		{
			if (connectionId == 23)
			{
				obj23 = new WeakReference(target.As<TextBlock>());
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
					TextBlock textBlock = obj23.Target as TextBlock;
					if (textBlock != null)
					{
						textBlock.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<ScreenshotGroup>(), 1 << phase);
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
				dataRoot = newDataRoot.As<ScreenshotGroup>();
				return true;
			}
			return false;
		}

		private void Update_(ScreenshotGroup obj, int phase)
		{
			if (obj != null && (phase & -2147483647) != 0)
			{
				Update_DateKey(obj.DateKey, phase);
			}
		}

		private void Update_DateKey(string obj, int phase)
		{
			if ((phase & -2147483647) != 0 && obj23.Target as TextBlock != null)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj23.Target as TextBlock, obj, null);
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(FufuLauncher_Views_GachaAnalysisWindow_GachaAnalysisWindow_obj30_BindingsWinRTTypeDetails))]
	private class ScreenshotGalleryWindow_obj25_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, IScreenshotGalleryWindow_Bindings
	{
		private ScreenshotItem dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private bool removedDataContextHandler;

		private WeakReference obj25;

		private Image obj27;

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 25:
				obj25 = new WeakReference(target.As<Grid>());
				break;
			case 27:
				obj27 = target.As<Image>();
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
			Update_(item.As<ScreenshotItem>(), 1 << phase);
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
				dataRoot = newDataRoot.As<ScreenshotItem>();
				return true;
			}
			return false;
		}

		private void Update_(ScreenshotItem obj, int phase)
		{
			if (obj != null && (phase & -2147483647) != 0)
			{
				Update_ImageSource(obj.ImageSource, phase);
			}
		}

		private void Update_ImageSource(BitmapImage obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Image_Source(obj27, obj, null);
			}
		}
	}

	private readonly string _gameScreenshotDirectory;

	private readonly string _customScreenshotDirectory;

	private readonly ObservableCollection<ScreenshotGroup> _galleryData = new ObservableCollection<ScreenshotGroup>();

	private readonly ObservableCollection<ScreenshotItem> _flatItems = new ObservableCollection<ScreenshotItem>();

	private ScreenshotItem? _currentDetailItem;

	private AppWindow _appWindow;

	private FileSystemWatcher? _gameFileWatcher;

	private FileSystemWatcher? _customFileWatcher;

	private Timer? _debounceTimer;

	private const string ConnectedAnimationKey = "ForwardConnectedAnimation";

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid RootGrid;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private RowDefinition AppTitleBarRow;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private CollectionViewSource GalleryViewSource;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid AppTitleBar;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private GridView GalleryGridView;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid EmptyStateGrid;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid DetailOverlayGrid;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private FlipView DetailImageViewer;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private bool _contentLoaded;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private IScreenshotGalleryWindow_Bindings Bindings;

	public ScreenshotGalleryWindow(string gameScreenshotDirectory, string customScreenshotDirectory)
	{
		InitializeComponent();
		_gameScreenshotDirectory = gameScreenshotDirectory;
		_customScreenshotDirectory = customScreenshotDirectory;
		base.ExtendsContentIntoTitleBar = true;
		SetTitleBar(null);
		CustomizeTitleBar();
		DetailImageViewer.ItemsSource = _flatItems;
		RootGrid.Loaded += async delegate
		{
			await RefreshViewAfterDataChangedAsync();
			if (Directory.Exists(_gameScreenshotDirectory))
			{
				_gameFileWatcher = new FileSystemWatcher(_gameScreenshotDirectory, "*.png")
				{
					NotifyFilter = (NotifyFilters.FileName | NotifyFilters.CreationTime),
					EnableRaisingEvents = true
				};
				_gameFileWatcher.Created += delegate
				{
					DebounceRefresh();
				};
				_gameFileWatcher.Deleted += delegate
				{
					DebounceRefresh();
				};
				_gameFileWatcher.Renamed += delegate
				{
					DebounceRefresh();
				};
			}
			if (Directory.Exists(_customScreenshotDirectory))
			{
				_customFileWatcher = new FileSystemWatcher(_customScreenshotDirectory, "*.png")
				{
					NotifyFilter = (NotifyFilters.FileName | NotifyFilters.CreationTime),
					EnableRaisingEvents = true
				};
				_customFileWatcher.Created += delegate
				{
					DebounceRefresh();
				};
				_customFileWatcher.Deleted += delegate
				{
					DebounceRefresh();
				};
				_customFileWatcher.Renamed += delegate
				{
					DebounceRefresh();
				};
			}
		};
		base.Closed += delegate
		{
			_gameFileWatcher?.Dispose();
			_customFileWatcher?.Dispose();
			_debounceTimer?.Dispose();
		};
	}

	private void DebounceRefresh()
	{
		if (_debounceTimer == null)
		{
			_debounceTimer = new Timer(async delegate
			{
				await base.DispatcherQueue.EnqueueAsync(async delegate
				{
					await RefreshViewAfterDataChangedAsync();
				});
			}, null, TimeSpan.FromMilliseconds(500.0), Timeout.InfiniteTimeSpan);
		}
		else
		{
			_debounceTimer.Change(TimeSpan.FromMilliseconds(500.0), Timeout.InfiniteTimeSpan);
		}
	}

	private void CustomizeTitleBar()
	{
		WindowId windowIdFromWindow = Win32Interop.GetWindowIdFromWindow(WindowNative.GetWindowHandle(this));
		_appWindow = AppWindow.GetFromWindowId(windowIdFromWindow);
		if (_appWindow != null)
		{
			AppTitleBarRow.Height = new GridLength(_appWindow.TitleBar.Height);
			_appWindow.TitleBar.ExtendsContentIntoTitleBar = true;
			_appWindow.TitleBar.ButtonBackgroundColor = Colors.Transparent;
			_appWindow.TitleBar.ButtonInactiveBackgroundColor = Colors.Transparent;
		}
	}

	private async Task LoadScreenshotsAsync()
	{
		_galleryData.Clear();
		_flatItems.Clear();
		List<(FileInfo file, string sourceLabel)> allFiles = new List<(FileInfo, string)>();
		if (Directory.Exists(_gameScreenshotDirectory))
		{
			allFiles.AddRange((await Task.Run(delegate
			{
				try
				{
					return (from f in Directory.GetFiles(_gameScreenshotDirectory, "*.png", System.IO.SearchOption.TopDirectoryOnly)
						select new FileInfo(f)).ToList();
				}
				catch
				{
					return new List<FileInfo>();
				}
			})).Select((FileInfo f) => (f: f, "Screenshot_SourceGame".GetLocalized())));
		}
		if (Directory.Exists(_customScreenshotDirectory))
		{
			allFiles.AddRange((await Task.Run(delegate
			{
				try
				{
					return (from f in Directory.GetFiles(_customScreenshotDirectory, "*.png", System.IO.SearchOption.TopDirectoryOnly)
						select new FileInfo(f)).ToList();
				}
				catch
				{
					return new List<FileInfo>();
				}
			})).Select((FileInfo f) => (f: f, "Screenshot_SourceLauncher".GetLocalized())));
		}
		if (!allFiles.Any())
		{
			return;
		}
		foreach (IGrouping<string, (FileInfo, string)> item4 in from x in allFiles.OrderByDescending<(FileInfo, string), DateTime>(((FileInfo file, string sourceLabel) x) => x.file.CreationTime).ToList()
			group x by x.file.CreationTime.ToString("Screenshot_DateGroupFormat".GetLocalized()))
		{
			ScreenshotGroup screenshotGroup = new ScreenshotGroup
			{
				DateKey = item4.Key
			};
			foreach (var item5 in item4)
			{
				FileInfo item = item5.Item1;
				string item2 = item5.Item2;
				BitmapImage imageSource = new BitmapImage(new Uri(item.FullName));
				ScreenshotItem item3 = new ScreenshotItem
				{
					FilePath = item.FullName,
					FileName = item.Name,
					CreationTime = item.CreationTime,
					ImageSource = imageSource,
					SourceLabel = item2
				};
				screenshotGroup.Items.Add(item3);
				_flatItems.Add(item3);
			}
			_galleryData.Add(screenshotGroup);
		}
		GalleryViewSource.Source = _galleryData;
	}

	private void GridItem_PointerEntered(object sender, PointerRoutedEventArgs e)
	{
		if (sender is Grid { RenderTransform: ScaleTransform renderTransform })
		{
			AnimateScale(renderTransform, 1.05);
		}
	}

	private void GridItem_PointerExited(object sender, PointerRoutedEventArgs e)
	{
		if (sender is Grid { RenderTransform: ScaleTransform renderTransform })
		{
			AnimateScale(renderTransform, 1.0);
		}
	}

	private void AnimateScale(ScaleTransform target, double toScale)
	{
		Storyboard storyboard = new Storyboard();
		DoubleAnimation doubleAnimation = new DoubleAnimation
		{
			To = toScale,
			Duration = new Duration(TimeSpan.FromMilliseconds(200.0)),
			EasingFunction = new QuadraticEase
			{
				EasingMode = EasingMode.EaseOut
			}
		};
		DoubleAnimation doubleAnimation2 = new DoubleAnimation
		{
			To = toScale,
			Duration = new Duration(TimeSpan.FromMilliseconds(200.0)),
			EasingFunction = new QuadraticEase
			{
				EasingMode = EasingMode.EaseOut
			}
		};
		Storyboard.SetTarget(doubleAnimation, target);
		Storyboard.SetTargetProperty(doubleAnimation, "ScaleX");
		Storyboard.SetTarget(doubleAnimation2, target);
		Storyboard.SetTargetProperty(doubleAnimation2, "ScaleY");
		storyboard.Children.Add(doubleAnimation);
		storyboard.Children.Add(doubleAnimation2);
		storyboard.Begin();
	}

	private async void GalleryGridView_ItemClick(object sender, ItemClickEventArgs e)
	{
		if (!(e.ClickedItem is ScreenshotItem screenshotItem))
		{
			return;
		}
		_currentDetailItem = screenshotItem;
		GridViewItem gridViewItem = GalleryGridView.ContainerFromItem(screenshotItem) as GridViewItem;
		if (gridViewItem != null)
		{
			Image image = (Image)FindDescendantByName(gridViewItem, "GridImage");
			if (image != null)
			{
				ConnectedAnimationService.GetForCurrentView().PrepareToAnimate("ForwardConnectedAnimation", image);
			}
		}
		DetailImageViewer.SelectedItem = screenshotItem;
		DetailOverlayGrid.Opacity = 0.0;
		GalleryGridView.Visibility = Visibility.Collapsed;
		DetailOverlayGrid.Visibility = Visibility.Visible;
		DetailOverlayGrid.UpdateLayout();
		await Task.Yield();
		ConnectedAnimation animation = ConnectedAnimationService.GetForCurrentView().GetAnimation("ForwardConnectedAnimation");
		if (animation != null)
		{
			animation.Configuration = new BasicConnectedAnimationConfiguration();
			animation.TryStart(DetailImageViewer);
		}
		DetailOverlayGrid.Opacity = 1.0;
	}

	private async void CloseDetailView_Click(object sender, RoutedEventArgs e)
	{
		if (_currentDetailItem != null)
		{
			ConnectedAnimationService.GetForCurrentView().PrepareToAnimate("ForwardConnectedAnimation", DetailImageViewer);
			DetailOverlayGrid.Visibility = Visibility.Collapsed;
			GalleryGridView.Visibility = Visibility.Visible;
			GridViewItem gridViewItem = GalleryGridView.ContainerFromItem(_currentDetailItem) as GridViewItem;
			if (gridViewItem != null)
			{
				GalleryGridView.ScrollIntoView(_currentDetailItem);
				await Task.Delay(1);
				ConnectedAnimationService.GetForCurrentView().GetAnimation("ForwardConnectedAnimation").TryStart(gridViewItem);
			}
			_currentDetailItem = null;
			DetailImageViewer.SelectedItem = null;
		}
	}

	private async void CopyImage_Click(object sender, RoutedEventArgs e)
	{
		if (_currentDetailItem != null)
		{
			await SetClipboardDataAsync(DataPackageOperation.Copy);
		}
	}

	private async void CutImage_Click(object sender, RoutedEventArgs e)
	{
		if (_currentDetailItem != null)
		{
			await SetClipboardDataAsync(DataPackageOperation.Move);
		}
	}

	private async Task SetClipboardDataAsync(DataPackageOperation operation)
	{
		try
		{
			if (_currentDetailItem != null && File.Exists(_currentDetailItem.FilePath))
			{
				StorageFile item = await StorageFile.GetFileFromPathAsync(_currentDetailItem.FilePath);
				DataPackage dataPackage = new DataPackage();
				dataPackage.SetStorageItems(new List<IStorageItem> { item });
				dataPackage.RequestedOperation = operation;
				Clipboard.SetContent(dataPackage);
			}
		}
		catch (Exception)
		{
		}
	}

	private async void DeleteImage_Click(object sender, RoutedEventArgs e)
	{
		if (_currentDetailItem == null || !File.Exists(_currentDetailItem.FilePath))
		{
			return;
		}
		try
		{
			if (await new ContentDialog
			{
				Title = "Title_ConfirmDelete".GetLocalized(),
				Content = "Screenshot_ConfirmDeleteToRecycle".GetLocalized(),
				PrimaryButtonText = "DeleteLabel".GetLocalized(),
				CloseButtonText = "CancelBtn".GetLocalized(),
				DefaultButton = ContentDialogButton.Close,
				XamlRoot = RootGrid.XamlRoot
			}.ShowAsync() == ContentDialogResult.Primary)
			{
				try
				{
					FileSystem.DeleteFile(_currentDetailItem.FilePath, UIOption.OnlyErrorDialogs, RecycleOption.SendToRecycleBin);
					return;
				}
				catch (Exception)
				{
					return;
				}
			}
		}
		catch (Exception)
		{
		}
	}

	private async Task RefreshViewAfterDataChangedAsync()
	{
		await LoadScreenshotsAsync();
		bool num = Directory.Exists(_gameScreenshotDirectory);
		bool flag = Directory.Exists(_customScreenshotDirectory);
		if (!num && !flag)
		{
			EmptyStateGrid.Visibility = Visibility.Visible;
			GalleryGridView.Visibility = Visibility.Collapsed;
			return;
		}
		bool flag2 = _galleryData.Count > 0;
		EmptyStateGrid.Visibility = (flag2 ? Visibility.Collapsed : Visibility.Visible);
		GalleryGridView.Visibility = ((!flag2) ? Visibility.Collapsed : Visibility.Visible);
		if (DetailOverlayGrid.Visibility != Visibility.Visible)
		{
			_currentDetailItem = null;
			DetailImageViewer.SelectedItem = null;
			return;
		}
		if (_flatItems.Count == 0)
		{
			DetailOverlayGrid.Visibility = Visibility.Collapsed;
			GalleryGridView.Visibility = Visibility.Visible;
			_currentDetailItem = null;
			DetailImageViewer.SelectedItem = null;
			return;
		}
		ScreenshotItem screenshotItem = null;
		if (_currentDetailItem != null && !string.IsNullOrWhiteSpace(_currentDetailItem.FilePath))
		{
			int index = Math.Clamp(_flatItems.IndexOf(_currentDetailItem) + 1, 0, _flatItems.Count - 1);
			screenshotItem = _flatItems[index];
		}
		_currentDetailItem = screenshotItem;
		DetailImageViewer.SelectedItem = screenshotItem;
		DetailOverlayGrid.Visibility = Visibility.Visible;
		GalleryGridView.Visibility = Visibility.Collapsed;
	}

	private async void OpenWithSystemApp_Click(object sender, RoutedEventArgs e)
	{
		if (_currentDetailItem != null && File.Exists(_currentDetailItem.FilePath))
		{
			try
			{
				StorageFile file = await StorageFile.GetFileFromPathAsync(_currentDetailItem.FilePath);
				LauncherOptions options = new LauncherOptions
				{
					DisplayApplicationPicker = true
				};
				await Launcher.LaunchFileAsync(file, options);
			}
			catch (Exception)
			{
			}
		}
	}

	private void DetailImageViewer_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (DetailImageViewer.SelectedItem is ScreenshotItem screenshotItem)
		{
			_currentDetailItem = screenshotItem;
			DependencyObject dependencyObject = DetailImageViewer.ContainerFromItem(screenshotItem);
			if ((object)dependencyObject != null && FindDescendantByName(dependencyObject, "DetailScrollViewer") is ScrollViewer scrollViewer)
			{
				scrollViewer.ChangeView(0.0, 0.0, 1f, disableAnimation: true);
			}
		}
	}

	private void OpenFolder_Click(object sender, RoutedEventArgs e)
	{
		if (_currentDetailItem != null && File.Exists(_currentDetailItem.FilePath))
		{
			try
			{
				string arguments = "/select, \"" + _currentDetailItem.FilePath + "\"";
				Process.Start("explorer.exe", arguments);
			}
			catch (Exception)
			{
			}
		}
	}

	private DependencyObject FindDescendantByName(DependencyObject parent, string name)
	{
		for (int i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
		{
			DependencyObject child = VisualTreeHelper.GetChild(parent, i);
			if (child is FrameworkElement frameworkElement && frameworkElement.Name == name)
			{
				return child;
			}
			DependencyObject dependencyObject = FindDescendantByName(child, name);
			if (dependencyObject != null)
			{
				return dependencyObject;
			}
		}
		return null;
	}

	private void OpenEmptyFolder_Click(object sender, RoutedEventArgs e)
	{
		if (Directory.Exists(_gameScreenshotDirectory))
		{
			try
			{
				Process.Start("explorer.exe", _gameScreenshotDirectory);
				return;
			}
			catch
			{
				return;
			}
		}
		if (Directory.Exists(_customScreenshotDirectory))
		{
			try
			{
				Process.Start("explorer.exe", _customScreenshotDirectory);
			}
			catch
			{
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///Views/Windows/ScreenshotGalleryWindow.xaml");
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
			AppTitleBarRow = target.As<RowDefinition>();
			break;
		case 4:
			GalleryViewSource = target.As<CollectionViewSource>();
			break;
		case 5:
			AppTitleBar = target.As<Grid>();
			break;
		case 6:
			GalleryGridView = target.As<GridView>();
			GalleryGridView.ItemClick += GalleryGridView_ItemClick;
			break;
		case 7:
			EmptyStateGrid = target.As<Grid>();
			break;
		case 8:
			DetailOverlayGrid = target.As<Grid>();
			break;
		case 9:
			DetailImageViewer = target.As<FlipView>();
			DetailImageViewer.SelectionChanged += DetailImageViewer_SelectionChanged;
			break;
		case 13:
			target.As<AppBarButton>().Click += CopyImage_Click;
			break;
		case 14:
			target.As<AppBarButton>().Click += CutImage_Click;
			break;
		case 15:
			target.As<AppBarButton>().Click += DeleteImage_Click;
			break;
		case 16:
			target.As<AppBarButton>().Click += OpenFolder_Click;
			break;
		case 17:
			target.As<AppBarButton>().Click += OpenWithSystemApp_Click;
			break;
		case 18:
			target.As<AppBarButton>().Click += CloseDetailView_Click;
			break;
		case 19:
			target.As<Button>().Click += OpenEmptyFolder_Click;
			break;
		case 25:
		{
			Grid grid = target.As<Grid>();
			grid.PointerEntered += GridItem_PointerEntered;
			grid.PointerExited += GridItem_PointerExited;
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
		case 11:
		{
			ScrollViewer scrollViewer = (ScrollViewer)target;
			ScreenshotGalleryWindow_obj11_Bindings screenshotGalleryWindow_obj11_Bindings = new ScreenshotGalleryWindow_obj11_Bindings();
			result = screenshotGalleryWindow_obj11_Bindings;
			screenshotGalleryWindow_obj11_Bindings.SetDataRoot(scrollViewer.DataContext);
			scrollViewer.DataContextChanged += screenshotGalleryWindow_obj11_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(scrollViewer, screenshotGalleryWindow_obj11_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(scrollViewer, screenshotGalleryWindow_obj11_Bindings);
			break;
		}
		case 23:
		{
			TextBlock textBlock = (TextBlock)target;
			ScreenshotGalleryWindow_obj23_Bindings screenshotGalleryWindow_obj23_Bindings = new ScreenshotGalleryWindow_obj23_Bindings();
			result = screenshotGalleryWindow_obj23_Bindings;
			screenshotGalleryWindow_obj23_Bindings.SetDataRoot(textBlock.DataContext);
			textBlock.DataContextChanged += screenshotGalleryWindow_obj23_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(textBlock, screenshotGalleryWindow_obj23_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(textBlock, screenshotGalleryWindow_obj23_Bindings);
			break;
		}
		case 25:
		{
			Grid grid = (Grid)target;
			ScreenshotGalleryWindow_obj25_Bindings screenshotGalleryWindow_obj25_Bindings = new ScreenshotGalleryWindow_obj25_Bindings();
			result = screenshotGalleryWindow_obj25_Bindings;
			screenshotGalleryWindow_obj25_Bindings.SetDataRoot(grid.DataContext);
			grid.DataContextChanged += screenshotGalleryWindow_obj25_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(grid, screenshotGalleryWindow_obj25_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(grid, screenshotGalleryWindow_obj25_Bindings);
			break;
		}
		}
		return result;
	}
}
