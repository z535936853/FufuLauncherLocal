using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
using FufuLauncher.Helpers;
using Microsoft.UI;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.Media;
using Microsoft.Web.WebView2.Core;
using WinRT;
using WinRT.FufuLauncherVtableClasses;
using WinRT.Interop;
using Windows.Graphics;
using Windows.UI.Text;

namespace FufuLauncher.Views;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.Markup.IComponentConnector")]
[WinRTExposedType(typeof(FufuLauncher_Views_AboutPage_AboutPage_obj1_BindingsWinRTTypeDetails))]
public sealed class AchievementUpdaterWindow : Window, IComponentConnector
{
	private ContentDialog _progressDialog;

	private ProgressBar _dialogProgressBar;

	private TextBlock _dialogStatusText;

	private TextBlock _currentAchievementText;

	private JsonArray _allCategoriesData;

	private Window _browserWindow;

	private WebView2 _scraperWebView;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button StartButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private bool _contentLoaded;

	public AchievementUpdaterWindow()
	{
		InitializeComponent();
	}

	private async void OnStartClick(object sender, RoutedEventArgs e)
	{
		StartButton.IsEnabled = false;
		_allCategoriesData = new JsonArray();
		InitializeBrowserWindow();
		CreateProgressDialog();
		_progressDialog.ShowAsync();
		await Task.Delay(2000);
		await RunUpdateScript();
	}

	private async void InitializeBrowserWindow()
	{
		_browserWindow = new Window();
		_browserWindow.Title = "AchievementUpdater_DoNotTouch".GetLocalized();
		_browserWindow.SystemBackdrop = new MicaBackdrop();
		_scraperWebView = new WebView2();
		_browserWindow.Content = _scraperWebView;
		AppWindow fromWindowId = AppWindow.GetFromWindowId(Win32Interop.GetWindowIdFromWindow(WindowNative.GetWindowHandle(_browserWindow)));
		fromWindowId.SetIcon("WindowIcon.ico");
		fromWindowId.Resize(new SizeInt32(1280, 800));
		_browserWindow.Closed += delegate
		{
			if (!StartButton.IsEnabled && _progressDialog != null)
			{
				_progressDialog.Hide();
				StartButton.IsEnabled = true;
			}
		};
		_browserWindow.Activate();
		await _scraperWebView.EnsureCoreWebView2Async();
		LocalWebPolicy.Attach(_scraperWebView.CoreWebView2);
		_scraperWebView.WebMessageReceived += ScraperWebView_WebMessageReceived;
		_scraperWebView.Source = new Uri("https://seelie.me/achievements");
	}

	private void CreateProgressDialog()
	{
		StackPanel stackPanel = new StackPanel
		{
			Spacing = 10.0,
			Width = 400.0
		};
		_dialogStatusText = new TextBlock
		{
			Text = "AchievementUpdater_Initializing".GetLocalized(),
			TextWrapping = TextWrapping.Wrap
		};
		_dialogProgressBar = new ProgressBar
		{
			Minimum = 0.0,
			Maximum = 100.0,
			Value = 0.0,
			IsIndeterminate = true
		};
		_currentAchievementText = new TextBlock
		{
			Text = "AchievementUpdater_WaitingPage".GetLocalized(),
			FontSize = 12.0,
			Opacity = 0.6,
			FontStyle = FontStyle.Italic
		};
		stackPanel.Children.Add(_dialogStatusText);
		stackPanel.Children.Add(_dialogProgressBar);
		stackPanel.Children.Add(new TextBlock
		{
			Text = "AchievementUpdater_CurrentProgress".GetLocalized(),
			FontSize = 12.0,
			Margin = new Thickness(0.0, 10.0, 0.0, 0.0)
		});
		stackPanel.Children.Add(_currentAchievementText);
		_progressDialog = new ContentDialog
		{
			Title = "AchievementUpdater_FetchingTitle".GetLocalized(),
			Content = stackPanel,
			CloseButtonText = "CancelBtn".GetLocalized(),
			XamlRoot = base.Content.XamlRoot
		};
	}

	private async Task RunUpdateScript()
	{
		string javascriptCode = "\r\n                (async function() {\r\n                    const wait = ms => new Promise(res => setTimeout(res, ms));\r\n                    const sendMsg = (obj) => window.chrome.webview.postMessage(obj);\r\n\r\n                    const waitForSelector = async (sel, timeout=15000) => {\r\n                        let time = 0;\r\n                        while(!document.querySelector(sel) && time < timeout) {\r\n                            await wait(500);\r\n                            time += 500;\r\n                        }\r\n                        return document.querySelector(sel);\r\n                    };\r\n\r\n                    const URL_ICON_SINGLE = 'https://act-upload.mihoyo.com/wiki-user-upload/2024/09/16/76362111/27ec1c00c5bb06745e16039a10ff3aaa_145617018918069405.png';\r\n                    const URL_ICON_MULTI = 'https://act-upload.mihoyo.com/wiki-user-upload/2024/09/16/76362111/42fd361ea1336daf7cd33bf187e62fa2_8745920187606549502.png';\r\n                    const URL_ICON_PRIMO = 'https://upload-bbs.mihoyo.com/upload/2022/12/26/300350281/fb334cf8fd21e669ed6e7aa95890e2b5_2523388253479178875.png';\r\n\r\n                    async function md5_short(str) {\r\n                        const encoder = new TextEncoder();\r\n                        const data = encoder.encode(str);\r\n                        const hashBuffer = await crypto.subtle.digest('SHA-256', data);\r\n                        const hashArray = Array.from(new Uint8Array(hashBuffer));\r\n                        return hashArray.map(b => b.toString(16).padStart(2, '0')).join('').substring(0, 8);\r\n                    }\r\n\r\n                    try {\r\n                        if (!location.pathname.includes('/achievements')) {\r\n                            location.href = 'https://seelie.me/achievements';\r\n                            let initWait = 0;\r\n                            while (!location.pathname.endsWith('/achievements') && initWait < 10000) {\r\n                                await wait(500);\r\n                                initWait += 500;\r\n                            }\r\n                            await wait(2000);\r\n                        }\r\n                        \r\n                        await waitForSelector('div[role=\"link\"]');\r\n                        let catElements = Array.from(document.querySelectorAll('div[role=\"link\"]'));\r\n                        \r\n                        let categories = catElements.map(el => {\r\n                            let title = el.querySelector('p.text-xl')?.textContent.trim() || '未知分类';\r\n                            let imgSrc = el.querySelector('img')?.getAttribute('src') || '';\r\n                            if (imgSrc && !imgSrc.startsWith('http')) imgSrc = 'https://seelie.me' + imgSrc;\r\n                            return { title, icon_url: imgSrc, achievements: [] };\r\n                        });\r\n\r\n                        for (let idx = 0; idx < categories.length; idx++) {\r\n                            let cat = categories[idx];\r\n                            \r\n                            if (location.pathname !== '/achievements') {\r\n                                let backBtn = document.querySelector('button[aria-label=\"Back\"]');\r\n                                if (backBtn) {\r\n                                    backBtn.click();\r\n                                } else {\r\n                                    window.history.back();\r\n                                }\r\n                                \r\n                                let backWaitTime = 0;\r\n                                while (location.pathname !== '/achievements' && backWaitTime < 10000) {\r\n                                    await wait(500);\r\n                                    backWaitTime += 500;\r\n                                }\r\n                                await wait(1500);\r\n                                await waitForSelector('div[role=\"link\"]');\r\n                            }\r\n                            \r\n                            let links = document.querySelectorAll('div[role=\"link\"]');\r\n                            if (!links[idx]) continue;\r\n\r\n                            sendMsg({ \r\n                                type: 'progress', \r\n                                val: Math.floor((idx / categories.length) * 100), \r\n                                msg: `正在处理主分类: ${cat.title} (${idx + 1}/${categories.length})`,\r\n                                current: '读取节点数据...' \r\n                            });\r\n\r\n                            let previousUrl = location.href;\r\n                            links[idx].click();\r\n                            \r\n                            let forwardWaitTime = 0;\r\n                            while (location.href === previousUrl && forwardWaitTime < 10000) {\r\n                                await wait(500);\r\n                                forwardWaitTime += 500;\r\n                            }\r\n                            await wait(2000);\r\n                            \r\n                            let cardContainer = await waitForSelector('div.rounded-3xl', 10000);\r\n                            if (cardContainer) {\r\n                                await wait(500); \r\n                                let cards = document.querySelectorAll('div.rounded-3xl');\r\n                                \r\n                                for (let card of cards) {\r\n\r\n                                    let rows = Array.from(card.querySelectorAll('div[class*=\"justify-between\"]'));\r\n                                    \r\n                                    let series_achievements = [];\r\n                                    for (let row of rows) {\r\n                                        let titleEl = row.querySelector('p.font-semibold');\r\n                                        if (!titleEl) continue;\r\n                                        \r\n                                        let version = titleEl.querySelector('span')?.textContent || '';\r\n                                        let title = titleEl.textContent.replace(version, '').trim();\r\n                                        \r\n                                        if (!title) continue;\r\n\r\n                                        series_achievements.push({\r\n                                            title, version,\r\n                                            description: row.querySelector('p.opacity-75')?.textContent?.trim() || '',\r\n                                            reward: row.querySelector('div.font-semibold.text-lg')?.textContent?.trim() || '0',\r\n                                            is_completed: false,\r\n                                            status: 'Incomplete',\r\n                                            primogem_icon: URL_ICON_PRIMO\r\n                                        });\r\n                                    }\r\n\r\n                                    if (series_achievements.length > 0) {\r\n                                        let masterTitle = series_achievements[0].title;\r\n                                        let sid = await md5_short(masterTitle);\r\n                                        series_achievements.forEach((ach, i) => {\r\n                                            ach.series_id = sid;\r\n                                            ach.series_master_title = masterTitle;\r\n                                            ach.stage_index = i + 1;\r\n                                            ach.stage_total = series_achievements.length;\r\n                                            ach.is_sub_stage = i > 0;\r\n                                            ach.parent_ref = i > 0 ? masterTitle : null;\r\n                                            ach.sibling_refs = series_achievements.map(x => x.title).filter(t => t !== ach.title);\r\n                                            ach.icon_url = series_achievements.length > 1 ? URL_ICON_MULTI : URL_ICON_SINGLE;\r\n                                            cat.achievements.push(ach);\r\n                                        });\r\n                                    }\r\n                                }\r\n                            }\r\n                            \r\n                            sendMsg({ type: 'category_data', data: cat });\r\n                        }\r\n                        \r\n                        sendMsg({ type: 'done' });\r\n                    } catch (err) {\r\n                        sendMsg({ type: 'error', msg: err.message });\r\n                    }\r\n                })();\r\n            ";
		if (_scraperWebView != null)
		{
			await _scraperWebView.ExecuteScriptAsync(javascriptCode);
		}
	}

	private void ScraperWebView_WebMessageReceived(object sender, CoreWebView2WebMessageReceivedEventArgs e)
	{
		try
		{
			using JsonDocument jsonDocument = JsonDocument.Parse(e.WebMessageAsJson);
			JsonElement rootElement = jsonDocument.RootElement;
			switch (rootElement.GetProperty("type").GetString())
			{
			case "progress":
				_dialogProgressBar.IsIndeterminate = false;
				_dialogProgressBar.Value = rootElement.GetProperty("val").GetInt32();
				_dialogStatusText.Text = rootElement.GetProperty("msg").GetString();
				_currentAchievementText.Text = rootElement.GetProperty("current").GetString();
				break;
			case "category_data":
			{
				JsonNode item = JsonNode.Parse(rootElement.GetProperty("data").GetRawText());
				_allCategoriesData.Add(item);
				break;
			}
			case "done":
				_dialogProgressBar.IsIndeterminate = true;
				_dialogStatusText.Text = "AchievementUpdater_StructureDone".GetLocalized();
				_currentAchievementText.Text = "AchievementUpdater_WaitingNetwork".GetLocalized();
				FetchAndMergeGithubDataAsync().ContinueWith(delegate(Task t)
				{
					_ = t.IsFaulted;
				}, TaskScheduler.Default);
				break;
			case "error":
			{
				_progressDialog.Hide();
				StartButton.IsEnabled = true;
				string arg = rootElement.GetProperty("msg").GetString();
				if (_browserWindow != null)
				{
					_browserWindow.Close();
				}
				ContentDialog contentDialog = new ContentDialog();
				contentDialog.Title = "AchievementUpdater_ExecError".GetLocalized();
				contentDialog.Content = string.Format("AchievementUpdater_ScriptError_Format".GetLocalized(), arg);
				contentDialog.CloseButtonText = "CloseBtn".GetLocalized();
				contentDialog.XamlRoot = base.Content.XamlRoot;
				contentDialog.ShowAsync();
				break;
			}
			}
		}
		catch
		{
		}
	}

	private async Task FetchAndMergeGithubDataAsync()
	{
		string requestUri = "https://api.github.com/repos/dvaJi/genshin-data/contents/src/data/chinese-simplified/achievements";
		using HttpClient client = new HttpClient();
		client.DefaultRequestHeaders.Add("User-Agent", "FufuLauncher-AchievementUpdater");
		try
		{
			JsonArray jsonArray = JsonNode.Parse(await client.GetStringAsync(requestUri)).AsArray();
			Dictionary<string, List<JsonNode>> githubDict = new Dictionary<string, List<JsonNode>>();
			int totalFiles = jsonArray.Count;
			int currentIndex = 0;
			_dialogProgressBar.IsIndeterminate = false;
			foreach (JsonNode item in jsonArray)
			{
				string text = item["name"]?.ToString();
				if (!string.IsNullOrEmpty(text) && text.EndsWith(".json"))
				{
					string requestUri2 = item["download_url"]?.ToString();
					_dialogStatusText.Text = string.Format("AchievementUpdater_FetchingGithub_Format".GetLocalized(), text);
					_dialogProgressBar.Value = (double)currentIndex / (double)totalFiles * 100.0;
					_currentAchievementText.Text = string.Format("AchievementUpdater_Progress_Format".GetLocalized(), currentIndex + 1, totalFiles);
					JsonArray jsonArray2 = JsonNode.Parse(await client.GetStringAsync(requestUri2))["achievements"]?.AsArray();
					if (jsonArray2 != null)
					{
						foreach (JsonNode item2 in jsonArray2)
						{
							string text2 = item2["name"]?.ToString();
							if (!string.IsNullOrEmpty(text2))
							{
								if (!githubDict.ContainsKey(text2))
								{
									githubDict[text2] = new List<JsonNode>();
								}
								githubDict[text2].Add(item2);
							}
						}
					}
				}
				currentIndex++;
			}
			_dialogStatusText.Text = "AchievementUpdater_Sorting".GetLocalized();
			_dialogProgressBar.IsIndeterminate = true;
			foreach (List<JsonNode> value3 in githubDict.Values)
			{
				value3.Sort(delegate(JsonNode a, JsonNode b)
				{
					int num2 = a["id"]?.GetValue<int>() ?? 0;
					int value2 = b["id"]?.GetValue<int>() ?? 0;
					return num2.CompareTo(value2);
				});
			}
			_currentAchievementText.Text = "AchievementUpdater_MergingFields".GetLocalized();
			foreach (JsonNode allCategoriesDatum in _allCategoriesData)
			{
				JsonArray jsonArray3 = allCategoriesDatum["achievements"]?.AsArray();
				if (jsonArray3 == null)
				{
					continue;
				}
				Dictionary<string, int> dictionary = new Dictionary<string, int>();
				foreach (JsonNode item3 in jsonArray3)
				{
					string text3 = item3["title"]?.ToString();
					if (string.IsNullOrEmpty(text3) || !githubDict.TryGetValue(text3, out List<JsonNode> value))
					{
						continue;
					}
					if (!dictionary.ContainsKey(text3))
					{
						dictionary[text3] = 0;
					}
					int num = dictionary[text3];
					if (num < value.Count)
					{
						JsonNode jsonNode = value[num];
						item3["id"] = jsonNode["id"]?.GetValue<int>();
						item3["hidden"] = jsonNode["hidden"]?.GetValue<bool>();
						item3["order"] = jsonNode["order"]?.GetValue<int>();
						if (jsonNode["preStage"] != null)
						{
							item3["preStage"] = jsonNode["preStage"]?.GetValue<int>();
						}
						dictionary[text3]++;
					}
				}
			}
			_dialogProgressBar.IsIndeterminate = false;
			_dialogProgressBar.Value = 100.0;
			_dialogStatusText.Text = "AchievementUpdater_WritingDisk".GetLocalized();
			_currentAchievementText.Text = "AchievementUpdater_Done".GetLocalized();
			JsonSerializerOptions options = new JsonSerializerOptions
			{
				WriteIndented = true,
				Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
			};
			string contents = _allCategoriesData.ToJsonString(options);
			string text4 = Path.Combine(AppContext.BaseDirectory, "Assets");
			if (!Directory.Exists(text4))
			{
				Directory.CreateDirectory(text4);
			}
			await File.WriteAllTextAsync(Path.Combine(text4, "achievements.json"), contents);
			_progressDialog.Hide();
			StartButton.IsEnabled = true;
			if (_browserWindow != null)
			{
				_browserWindow.Close();
			}
			await new ContentDialog
			{
				Title = "AchievementUpdater_ExecComplete".GetLocalized(),
				Content = "AchievementUpdater_CompleteContent".GetLocalized(),
				CloseButtonText = "AchievementUpdater_ConfirmExit".GetLocalized(),
				XamlRoot = base.Content.XamlRoot
			}.ShowAsync();
		}
		catch (Exception ex)
		{
			try
			{
				_progressDialog.Hide();
				StartButton.IsEnabled = true;
				if (_browserWindow != null)
				{
					_browserWindow.Close();
				}
				if (base.Content?.XamlRoot == null)
				{
					return;
				}
				await new ContentDialog
				{
					Title = "AchievementUpdater_ExecError".GetLocalized(),
					Content = string.Format("AchievementUpdater_FetchMergeError_Format".GetLocalized(), ex.Message),
					CloseButtonText = "CloseBtn".GetLocalized(),
					XamlRoot = base.Content.XamlRoot
				}.ShowAsync();
			}
			catch (Exception)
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
			Uri resourceLocator = new Uri("ms-appx:///Views/Windows/AchievementUpdaterWindow.xaml");
			Application.LoadComponent(this, resourceLocator, ComponentResourceLocation.Application);
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public void Connect(int connectionId, object target)
	{
		if (connectionId == 2)
		{
			StartButton = target.As<Button>();
			StartButton.Click += OnStartClick;
		}
		_contentLoaded = true;
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public IComponentConnector GetBindingConnector(int connectionId, object target)
	{
		return null;
	}
}
