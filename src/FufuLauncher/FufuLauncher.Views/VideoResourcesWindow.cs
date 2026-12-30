using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.Media;
using Microsoft.Web.WebView2.Core;
using WinRT;
using WinRT.FufuLauncherVtableClasses;
using Windows.System;
using Windows.UI;

namespace FufuLauncher.Views;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.Data.INotifyPropertyChanged")]
[WinRTExposedType(typeof(FufuLauncher_Views_AchievementWindowWinRTTypeDetails))]
public sealed class VideoResourcesWindow : Window, INotifyPropertyChanged, IComponentConnector
{
	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private interface IVideoResourcesWindow_Bindings
	{
		void Initialize();

		void Update();

		void StopTracking();

		void DisconnectUnloadedObject(int connectionId);
	}

	private interface IVideoResourcesWindow_BindingsScopeConnector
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
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.Markup.IComponentConnector")]
	[WinRTExposedType(typeof(FufuLauncher_Views_AboutPage_AboutPage_obj1_BindingsWinRTTypeDetails))]
	private class VideoResourcesWindow_obj1_Bindings : IComponentConnector, IVideoResourcesWindow_Bindings
	{
		private delegate void InvokeFunctionDelegate(int phase);

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		private class VideoResourcesWindow_obj1_BindingsTracking
		{
			private WeakReference<VideoResourcesWindow_obj1_Bindings> weakRefToBindingObj;

			public VideoResourcesWindow_obj1_BindingsTracking(VideoResourcesWindow_obj1_Bindings obj)
			{
				weakRefToBindingObj = new WeakReference<VideoResourcesWindow_obj1_Bindings>(obj);
			}

			public VideoResourcesWindow_obj1_Bindings TryGetBindingObject()
			{
				VideoResourcesWindow_obj1_Bindings target = null;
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
				VideoResourcesWindow_obj1_Bindings videoResourcesWindow_obj1_Bindings = TryGetBindingObject();
				if (videoResourcesWindow_obj1_Bindings == null)
				{
					return;
				}
				string propertyName = e.PropertyName;
				VideoResourcesWindow videoResourcesWindow = sender as VideoResourcesWindow;
				if (string.IsNullOrEmpty(propertyName))
				{
					if (videoResourcesWindow != null)
					{
						videoResourcesWindow_obj1_Bindings.Update_IsLoading(videoResourcesWindow.IsLoading, 1073741824);
						videoResourcesWindow_obj1_Bindings.Update_M_ToVisibility_561864398(1073741824);
					}
				}
				else if (!(propertyName == "IsLoading"))
				{
					if (propertyName == "ToVisibility" && videoResourcesWindow != null)
					{
						videoResourcesWindow_obj1_Bindings.Update_M_ToVisibility_561864398(1073741824);
					}
				}
				else if (videoResourcesWindow != null)
				{
					videoResourcesWindow_obj1_Bindings.Update_IsLoading(videoResourcesWindow.IsLoading, 1073741824);
				}
				videoResourcesWindow_obj1_Bindings.CompleteUpdate(1073741824);
			}

			public void UpdateChildListeners_(VideoResourcesWindow obj)
			{
				VideoResourcesWindow_obj1_Bindings videoResourcesWindow_obj1_Bindings = TryGetBindingObject();
				if (videoResourcesWindow_obj1_Bindings != null)
				{
					if (videoResourcesWindow_obj1_Bindings.dataRoot != null)
					{
						((INotifyPropertyChanged)videoResourcesWindow_obj1_Bindings.dataRoot).PropertyChanged -= PropertyChanged_;
					}
					if (obj != null)
					{
						videoResourcesWindow_obj1_Bindings.dataRoot = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_;
					}
				}
			}
		}

		private VideoResourcesWindow dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private ProgressBar obj5;

		private GridView obj6;

		private ProgressBar obj10;

		private GridView obj11;

		private VideoResourcesWindow_obj1_BindingsTracking bindingsTracking;

		private Dictionary<string, InvokeFunctionDelegate> PendingFunctionBindings = new Dictionary<string, InvokeFunctionDelegate>();

		public VideoResourcesWindow_obj1_Bindings()
		{
			bindingsTracking = new VideoResourcesWindow_obj1_BindingsTracking(this);
		}

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 5:
				obj5 = target.As<ProgressBar>();
				break;
			case 6:
				obj6 = target.As<GridView>();
				break;
			case 10:
				obj10 = target.As<ProgressBar>();
				break;
			case 11:
				obj11 = target.As<GridView>();
				break;
			case 7:
			case 8:
			case 9:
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
				dataRoot = newDataRoot.As<VideoResourcesWindow>();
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

		private bool TryGet_IsLoading(out bool val)
		{
			if (TryGet_(out var val2) && val2 != null)
			{
				val = val2.IsLoading;
				return true;
			}
			val = false;
			return false;
		}

		private bool TryGet_(out VideoResourcesWindow val)
		{
			val = dataRoot;
			return true;
		}

		private void Invoke_M_ToVisibility_561864398(int phase)
		{
			if (TryGet_IsLoading(out var val))
			{
				Visibility value = dataRoot.ToVisibility(val);
				if ((phase & -1073741823) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj5, value);
					XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj10, value);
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

		private void Update_(VideoResourcesWindow obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_(obj);
			if (obj != null)
			{
				if ((phase & -1073741823) != 0)
				{
					Update_IsLoading(obj.IsLoading, phase);
					Update_M_ToVisibility_561864398(phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_CutsceneVideos(obj.CutsceneVideos, phase);
					Update_CharacterVideos(obj.CharacterVideos, phase);
				}
			}
			CompleteUpdate(phase);
		}

		private void Update_IsLoading(bool obj, int phase)
		{
			Update_M_ToVisibility_561864398(phase);
		}

		private void Update_M_ToVisibility_561864398(int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				PendingFunctionBindings["M_ToVisibility_561864398"] = Invoke_M_ToVisibility_561864398;
				PendingFunctionBindings["M_ToVisibility_561864398"] = Invoke_M_ToVisibility_561864398;
			}
		}

		private void Update_CutsceneVideos(ObservableCollection<VideoItem> obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj6, obj, null);
			}
		}

		private void Update_CharacterVideos(ObservableCollection<VideoItem> obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj11, obj, null);
			}
		}
	}

	private bool _isLoading;

	private const string CHAR_VIDEO_URL = "https://baike.mihoyo.com/ys/obc/channel/map/80/212?bbs_presentation_style=no_header&visit_device=pc";

	private const string CUTSCENE_URL = "https://baike.mihoyo.com/ys/obc/channel/map/80/81?bbs_presentation_style=no_header&visit_device=pc";

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid AppTitleBar;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private WebView2 CrawlerWebView;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private bool _contentLoaded;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private IVideoResourcesWindow_Bindings Bindings;

	public ObservableCollection<VideoItem> CharacterVideos { get; } = new ObservableCollection<VideoItem>();

	public ObservableCollection<VideoItem> CutsceneVideos { get; } = new ObservableCollection<VideoItem>();

	public bool IsLoading
	{
		get
		{
			return _isLoading;
		}
		set
		{
			if (_isLoading != value)
			{
				_isLoading = value;
				OnPropertyChanged("IsLoading");
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public Visibility ToVisibility(bool isLoading)
	{
		if (!isLoading)
		{
			return Visibility.Collapsed;
		}
		return Visibility.Visible;
	}

	public VideoResourcesWindow()
	{
		InitializeComponent();
		base.ExtendsContentIntoTitleBar = true;
		SetTitleBar(AppTitleBar);
		InitializeAsync();
	}

	private void OnPropertyChanged([CallerMemberName] string propertyName = null)
	{
		this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	private async Task InitializeAsync()
	{
		_ = 1;
		try
		{
			await CrawlerWebView.EnsureCoreWebView2Async();
			LocalWebPolicy.Attach(CrawlerWebView.CoreWebView2);
			await LoadVideosAsync("https://baike.mihoyo.com/ys/obc/channel/map/80/212?bbs_presentation_style=no_header&visit_device=pc", CharacterVideos);
		}
		catch (Exception)
		{
		}
	}

	private async void OnPivotSelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		PivotItem pivotItem = (sender as Pivot).SelectedItem as PivotItem;
		if (pivotItem?.Tag?.ToString() == "Cutscene" && CutsceneVideos.Count == 0)
		{
			await LoadVideosAsync("https://baike.mihoyo.com/ys/obc/channel/map/80/81?bbs_presentation_style=no_header&visit_device=pc", CutsceneVideos);
		}
		else if (pivotItem?.Tag?.ToString() == "Character" && CharacterVideos.Count == 0)
		{
			await LoadVideosAsync("https://baike.mihoyo.com/ys/obc/channel/map/80/212?bbs_presentation_style=no_header&visit_device=pc", CharacterVideos);
		}
	}

	private async Task LoadVideosAsync(string url, ObservableCollection<VideoItem> targetCollection)
	{
		if (IsLoading)
		{
			return;
		}
		IsLoading = true;
		try
		{
			await CrawlerWebView.EnsureCoreWebView2Async();
			LocalWebPolicy.Attach(CrawlerWebView.CoreWebView2);
			TaskCompletionSource<bool> tcs = new TaskCompletionSource<bool>();
			CrawlerWebView.CoreWebView2.NavigationCompleted += OnNav;
			CrawlerWebView.CoreWebView2.Navigate(url);
			await tcs.Task;
			CrawlerWebView.CoreWebView2.NavigationCompleted -= OnNav;
			await Task.Delay(4000);
			string javascriptCode = "\r\n    (function() {\r\n        var items = [];\r\n        var nodes = document.querySelectorAll('a[href*=\"/ys/obc/content/\"]');\r\n        nodes.forEach(function(a) {\r\n            var img = a.querySelector('.item__img');\r\n            var title = a.querySelector('h5');\r\n            if(img && title) {\r\n                var link = a.getAttribute('href');\r\n                if(link && !link.startsWith('http')) {\r\n                    link = 'https://baike.mihoyo.com' + link;\r\n                }\r\n                \r\n                var cover = img.getAttribute('data-src');\r\n                var text = title.innerText || title.textContent;\r\n                \r\n                if(text && link) {\r\n                    items.push({\r\n                        Title: text.trim(),\r\n                        Cover: cover ? cover.trim() : '',\r\n                        PageUrl: link.trim()\r\n                    });\r\n                }\r\n            }\r\n        });\r\n        return JSON.stringify(items);\r\n    })();\r\n";
			string text = await CrawlerWebView.ExecuteScriptAsync(javascriptCode);
			if (string.IsNullOrEmpty(text) || !(text != "null"))
			{
				return;
			}
			List<VideoItem> list = JsonSerializer.Deserialize<List<VideoItem>>(JsonSerializer.Deserialize<string>(text));
			if (list == null)
			{
				return;
			}
			targetCollection.Clear();
			foreach (VideoItem item in list)
			{
				targetCollection.Add(item);
			}
			void OnNav(CoreWebView2 s, CoreWebView2NavigationCompletedEventArgs a)
			{
				tcs.TrySetResult(result: true);
			}
		}
		catch (Exception)
		{
		}
		finally
		{
			IsLoading = false;
		}
	}

	private async Task<string> GetVideoSourceUrlAsync(string pageUrl)
	{
		_ = 6;
		try
		{
			await CrawlerWebView.EnsureCoreWebView2Async();
			LocalWebPolicy.Attach(CrawlerWebView.CoreWebView2);
			TaskCompletionSource<bool> tcs = new TaskCompletionSource<bool>();
			CrawlerWebView.CoreWebView2.NavigationCompleted += OnNav;
			CrawlerWebView.CoreWebView2.Navigate(pageUrl);
			await tcs.Task;
			CrawlerWebView.CoreWebView2.NavigationCompleted -= OnNav;
			await Task.Delay(2500);
			string jsExtract = "\r\n                (function() {\r\n                    var v = document.querySelector('video');\r\n                    if(v && v.src) return v.src;\r\n                    var src = document.querySelector('source');\r\n                    if(src && src.src) return src.src;\r\n                    return '';\r\n                })();\r\n            ";
			string text = JsonSerializer.Deserialize<string>(await CrawlerWebView.ExecuteScriptAsync(jsExtract));
			if (string.IsNullOrEmpty(text))
			{
				await CrawlerWebView.ExecuteScriptAsync("document.querySelector('.custom-video-wrapper')?.click()");
				await Task.Delay(1000);
				text = JsonSerializer.Deserialize<string>(await CrawlerWebView.ExecuteScriptAsync(jsExtract));
			}
			return text;
			void OnNav(CoreWebView2 s, CoreWebView2NavigationCompletedEventArgs a)
			{
				tcs.TrySetResult(result: true);
			}
		}
		catch (Exception)
		{
			return null;
		}
	}

	private async void OnPlayClick(object sender, RoutedEventArgs e)
	{
		if (!(sender is Button { Tag: var tag }) || !(tag is VideoItem item) || IsLoading)
		{
			return;
		}
		IsLoading = true;
		try
		{
			string text = await GetVideoSourceUrlAsync(item.PageUrl);
			if (!string.IsNullOrEmpty(text))
			{
				OpenImmersivePlayer(item.Title, text);
			}
		}
		finally
		{
			IsLoading = false;
		}
	}

	private async void OpenImmersivePlayer(string title, string videoUrl)
	{
		Window obj = new Window
		{
			Title = title,
			ExtendsContentIntoTitleBar = true
		};
		Grid grid = new Grid
		{
			Background = new SolidColorBrush(Colors.Black),
			RowDefinitions = 
			{
				new RowDefinition
				{
					Height = new GridLength(32.0)
				},
				new RowDefinition
				{
					Height = new GridLength(1.0, GridUnitType.Star)
				}
			}
		};
		Grid grid2 = new Grid
		{
			Background = new SolidColorBrush(Color.FromArgb(100, 0, 0, 0)),
			ColumnDefinitions = 
			{
				new ColumnDefinition
				{
					Width = new GridLength(16.0)
				},
				new ColumnDefinition
				{
					Width = GridLength.Auto
				},
				new ColumnDefinition
				{
					Width = GridLength.Auto
				}
			}
		};
		TextBlock textBlock = new TextBlock
		{
			Text = title,
			VerticalAlignment = VerticalAlignment.Center,
			FontSize = 12.0,
			Foreground = new SolidColorBrush(Colors.White)
		};
		Grid.SetColumn(textBlock, 2);
		grid2.Children.Add(textBlock);
		grid.Children.Add(grid2);
		obj.SetTitleBar(grid2);
		WebView2 webView = new WebView2
		{
			DefaultBackgroundColor = Colors.Black
		};
		Grid.SetRow(webView, 1);
		grid.Children.Add(webView);
		obj.Content = grid;
		obj.Activate();
		await webView.EnsureCoreWebView2Async();
		LocalWebPolicy.Attach(webView.CoreWebView2);
		string htmlContent = "\r\n            <!DOCTYPE html>\r\n            <html>\r\n            <head>\r\n                <meta charset='utf-8'>\r\n                <style>\r\n                    body { \r\n                        margin:0; \r\n                        background-color:black; \r\n                        display:flex; \r\n                        justify-content:center; \r\n                        align-items:center; \r\n                        height:100vh; \r\n                        overflow:hidden; \r\n                        user-select: none;\r\n                        font-family: 'Segoe UI', sans-serif;\r\n                    }\r\n                    video { \r\n                        max-width:100%; \r\n                        max-height:100%; \r\n                        outline:none; \r\n                        box-shadow: 0 0 20px rgba(0,0,0,0.5);\r\n                    }\r\n                    #speed-overlay {\r\n                        position: absolute;\r\n                        top: 10%;\r\n                        background: rgba(0, 0, 0, 0.6);\r\n                        color: white;\r\n                        padding: 8px 16px;\r\n                        border-radius: 20px;\r\n                        font-size: 14px;\r\n                        display: none;\r\n                        pointer-events: none;\r\n                        backdrop-filter: blur(5px);\r\n                        z-index: 999;\r\n                        transition: opacity 0.2s;\r\n                    }\r\n                </style>\r\n            </head>\r\n            <body>\r\n                <div id='speed-overlay'>3.0x速进中</div>\r\n                \r\n                <video controls autoplay loop name='media' id='player'>\r\n                    <source src='" + videoUrl + "' type='video/mp4'>\r\n                </video>\r\n\r\n                <script>\r\n                    const v = document.getElementById('player');\r\n                    const overlay = document.getElementById('speed-overlay');\r\n                    let isLongPress = false;\r\n                    let pressTimer = null;\r\n                    let lastRate = 1.0;\r\n\r\n                    document.addEventListener('keydown', (e) => {\r\n                        if (e.code === 'Space' && !e.repeat) {\r\n                            \r\n                            pressTimer = setTimeout(() => {\r\n                                isLongPress = true;\r\n                                lastRate = v.playbackRate;\r\n                                v.playbackRate = 3.0;\r\n                                overlay.style.display = 'block';\r\n                            }, 200);\r\n                        }\r\n                    });\r\n\r\n                    document.addEventListener('keyup', (e) => {\r\n                        if (e.code === 'Space') {\r\n                            clearTimeout(pressTimer);\r\n                           \r\n                            if (isLongPress) {\r\n                                v.playbackRate = (lastRate === 3.0) ? 1.0 : lastRate;\r\n                                overlay.style.display = 'none';\r\n                                isLongPress = false;\r\n                            } else {\r\n                                // if(v.paused) v.play(); else v.pause();\r\n                            }\r\n                        }\r\n                    });\r\n\r\n                    window.addEventListener('keydown', function(e) {\r\n                        if(e.code === 'Space' && e.target == document.body) {\r\n                            e.preventDefault();\r\n                        }\r\n                    });\r\n                </script>\r\n            </body>\r\n            </html>";
		webView.NavigateToString(htmlContent);
	}

	private async void OnDownloadClick(object sender, RoutedEventArgs e)
	{
		if (!(sender is Button { Tag: VideoItem tag }) || IsLoading)
		{
			return;
		}
		IsLoading = true;
		try
		{
			string text = await GetVideoSourceUrlAsync(tag.PageUrl);
			if (!string.IsNullOrEmpty(text))
			{
				await Launcher.LaunchUriAsync(new Uri(text));
			}
		}
		finally
		{
			IsLoading = false;
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///Views/Windows/VideoResourcesWindow.xaml");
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
			target.As<Pivot>().SelectionChanged += OnPivotSelectionChanged;
			break;
		case 4:
			CrawlerWebView = target.As<WebView2>();
			break;
		case 8:
			target.As<Button>().Click += OnPlayClick;
			break;
		case 9:
			target.As<Button>().Click += OnDownloadClick;
			break;
		case 13:
			target.As<Button>().Click += OnPlayClick;
			break;
		case 14:
			target.As<Button>().Click += OnDownloadClick;
			break;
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
			VideoResourcesWindow_obj1_Bindings videoResourcesWindow_obj1_Bindings = new VideoResourcesWindow_obj1_Bindings();
			result = videoResourcesWindow_obj1_Bindings;
			videoResourcesWindow_obj1_Bindings.SetDataRoot(this);
			Bindings = videoResourcesWindow_obj1_Bindings;
			obj.Activated += videoResourcesWindow_obj1_Bindings.Activated;
		}
		return result;
	}
}
