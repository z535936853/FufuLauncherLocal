using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using FufuLauncher.Constants;
using FufuLauncher.Helpers;
using FufuLauncher.Models;
using FufuLauncher.Models.MiHoYo.Identity;
using FufuLauncher.Models.Miyoushe;
using FufuLauncher.Services;
using FufuLauncher.Services.MiHoYo;
using FufuLauncher.Services.Miyoushe;
using Microsoft.UI;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using Microsoft.Web.WebView2.Core;
using WinRT;
using WinRT.FufuLauncherVtableClasses;
using WinUIEx;
using Windows.ApplicationModel.DataTransfer;
using Windows.Graphics;
using Windows.System;

namespace FufuLauncher.Views;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.Markup.IComponentConnector")]
[WinRTExposedType(typeof(FufuLauncher_Views_AboutPage_AboutPage_obj1_BindingsWinRTTypeDetails))]
public sealed class MiyousheWindow : WindowEx, IComponentConnector
{
	private sealed record CommentDraft(string Text, bool Uncertain = false);

	private sealed record PageState(FeedRequest Feed, string Title, CommunityPost? Post, CommunityPost[] Posts, string Cursor, Visibility More, string Description, double ScrollOffset, bool Loading);

	private sealed record ProfileTarget(string Id, string Name, int Game);

	private sealed record Choice(string Id, string Label)
	{
		public override string ToString()
		{
			return Label;
		}
	}

	private sealed record SortChoice(int Value, string Label)
	{
		public override string ToString()
		{
			return Label;
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private interface IMiyousheWindow_Bindings
	{
		void Initialize();

		void Update();

		void StopTracking();

		void DisconnectUnloadedObject(int connectionId);
	}

	private interface IMiyousheWindow_BindingsScopeConnector
	{
		WeakReference Parent { get; set; }

		bool ContainsElement(int connectionId);

		void RegisterForElementConnection(int connectionId, IComponentConnector connector);
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	private static class XamlBindingSetters
	{
		public static void Set_FufuLauncher_Views_MiyoushePostCounters_Post(MiyoushePostCounters obj, CommunityPost value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = (CommunityPost)XamlBindingHelper.ConvertValue(typeof(CommunityPost), targetNullValue);
			}
			obj.Post = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(TextBlock obj, string value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = targetNullValue;
			}
			obj.Text = value ?? string.Empty;
		}

		public static void Set_FufuLauncher_Views_MiyousheAvatar_Avatar(MiyousheAvatar obj, string value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = targetNullValue;
			}
			obj.Avatar = value ?? string.Empty;
		}

		public static void Set_FufuLauncher_Views_MiyousheAvatar_DisplayName(MiyousheAvatar obj, string value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = targetNullValue;
			}
			obj.DisplayName = value ?? string.Empty;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_Control_IsEnabled(Control obj, bool value)
		{
			obj.IsEnabled = value;
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(FufuLauncher_Views_GachaAnalysisWindow_GachaAnalysisWindow_obj30_BindingsWinRTTypeDetails))]
	private class MiyousheWindow_obj59_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, IMiyousheWindow_Bindings
	{
		private CommunityPost dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private bool removedDataContextHandler;

		private WeakReference obj59;

		private TextBlock obj60;

		private TextBlock obj61;

		private TextBlock obj62;

		private MiyoushePostCounters obj63;

		private MiyousheAvatar obj65;

		private TextBlock obj66;

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 59:
				obj59 = new WeakReference(target.As<Border>());
				break;
			case 60:
				obj60 = target.As<TextBlock>();
				break;
			case 61:
				obj61 = target.As<TextBlock>();
				break;
			case 62:
				obj62 = target.As<TextBlock>();
				break;
			case 63:
				obj63 = target.As<MiyoushePostCounters>();
				break;
			case 65:
				obj65 = target.As<MiyousheAvatar>();
				break;
			case 66:
				obj66 = target.As<TextBlock>();
				break;
			case 64:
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
					Border border = obj59.Target as Border;
					if (border != null)
					{
						border.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<CommunityPost>(), 1 << phase);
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
				dataRoot = newDataRoot.As<CommunityPost>();
				return true;
			}
			return false;
		}

		private void Update_(CommunityPost obj, int phase)
		{
			if (obj != null && (phase & -2147483647) != 0)
			{
				Update_Title(obj.Title, phase);
				Update_Summary(obj.Summary, phase);
				Update_Published(obj.Published, phase);
				Update_Avatar(obj.Avatar, phase);
				Update_Author(obj.Author, phase);
				Update_CanOpenAuthor(obj.CanOpenAuthor, phase);
			}
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_FufuLauncher_Views_MiyoushePostCounters_Post(obj63, obj, null);
			}
		}

		private void Update_Title(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj60, obj, null);
			}
		}

		private void Update_Summary(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj61, obj, null);
			}
		}

		private void Update_Published(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj62, obj, null);
			}
		}

		private void Update_Avatar(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_FufuLauncher_Views_MiyousheAvatar_Avatar(obj65, obj, null);
			}
		}

		private void Update_Author(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_FufuLauncher_Views_MiyousheAvatar_DisplayName(obj65, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj66, obj, null);
			}
		}

		private void Update_CanOpenAuthor(bool obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Control_IsEnabled(obj65, obj);
			}
		}
	}

	private readonly Dictionary<string, CommunityPost> _postInteractionUpdates = new Dictionary<string, CommunityPost>();

	private bool _interactionBusy;

	private readonly Dictionary<string, CommentDraft> _commentDrafts = new Dictionary<string, CommentDraft>();

	private readonly Dictionary<string, (bool Liked, long Count)> _replyLikeOverrides = new Dictionary<string, (bool, long)>();

	private ContentDialog? _replyDialog;

	private CommunityReply? _queuedReply;

	private ProfileTarget? _queuedProfile;

	private int _replyOrder;

	private readonly List<CommunityReply> _replies = new List<CommunityReply>();

	private bool _commentsRight;

	private bool _changingReplyOptions;

	private bool _hasMoreReplies;

	private string _commentActionRoot = "";

	private bool _shopOpen;

	private IReadOnlyList<CommunityGame> _communityGames = Array.Empty<CommunityGame>();

	private CommunityGame? _communityGame;

	private IReadOnlyList<MiyousheShopGame> _shopGames = Array.Empty<MiyousheShopGame>();

	private string? _shopGameKey;

	private static MiyousheWindow? _instance;

	private readonly ObservableCollection<CommunityPost> _posts = new ObservableCollection<CommunityPost>();

	private readonly CommunityLibrary _library = new CommunityLibrary(Path.Combine(AppPaths.DataDir, "miyoushe_library.json"));

	private readonly CancellationTokenSource _lifetime = new CancellationTokenSource();

	private CancellationTokenSource _session = new CancellationTokenSource();

	private CancellationTokenSource _feedCancellation = new CancellationTokenSource();

	private CancellationTokenSource _readerCancellation = new CancellationTokenSource();

	private CancellationTokenSource _replyCancellation = new CancellationTokenSource();

	private MiyousheClient _client = new MiyousheClient();

	private IReadOnlyList<CommunityForum> _forums = Array.Empty<CommunityForum>();

	private FeedRequest _feed = new FeedRequest(CommunityFeed.Forum);

	private string _feedCursor = "";

	private string _replyCursor = "";

	private CommunityPost? _post;

	private bool _initializing = true;

	private bool _changingSelectors;

	private bool _feedLoading;

	private bool _replyLoading;

	private bool _commentsLoaded;

	private bool _closed;

	private bool _verifying;

	private bool _dialogOpen;

	private Func<Task>? _retry;

	private CommunityApiException? _lastApiError;

	private Task? _webInitialization;

	private string _articleDocumentUri = "";

	private int _selectedForumId = 26;

	private readonly Stack<PageState> _pageHistory = new Stack<PageState>();

	private bool _feedInitialized;

	private bool _isPostOpen;

	private bool _goingBack;

	private bool _refreshing;

	private bool _readerLoading;

	private (string Id, int Game)? _readerTarget;

	private long _refreshFeedbackVersion;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid RootGrid;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid AppTitleBar;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid CommunityContentPane;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private MiyousheShopView ShopPane;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private InfoBar StatusBar;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid FeedPane;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Border ReaderPane;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ProgressRing ReaderPlaceholder;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid ReaderGrid;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ProgressBar ReaderProgress;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid ReaderBodyGrid;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ColumnDefinition CommentsColumn;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private WebView2 ArticleView;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Border CommentsView;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ProgressBar RepliesProgress;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ScrollViewer RepliesScroll;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private StackPanel RepliesPanel;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button MoreRepliesButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock RepliesTitle;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ToggleButton OnlyAuthor;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ComboBox ReplySortSelector;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock PostTitle;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private MiyousheAvatar AuthorAvatar;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private MiyousheWrapPanel TopicLinks;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private HyperlinkButton AuthorButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock PostMeta;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private MiyoushePostCounters PostStats;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ToggleButton PostLikeButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button PostCommentButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ToggleButton BookmarkButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ToggleButton DockCommentsButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock PostLikeLabel;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock FeedDescription;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ProgressBar FeedProgress;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ListView PostsList;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock EmptyFeed;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button MorePostsButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button StatusAction;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button FeedBackButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button RefreshButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private AutoSuggestBox SearchBox;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private FontIcon RefreshIcon;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ProgressRing RefreshSpinner;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private MiyousheWrapPanel SortTabs;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock FeedTitle;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private MiyousheWrapPanel ForumTabs;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ComboBox GameSelector;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ComboBox AccountSelector;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private StackPanel NavigationButtons;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private RadioButton HomeNavigation;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private RadioButton ShopNavigation;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private RadioButton ProfileNavigation;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private bool _contentLoaded;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private IMiyousheWindow_Bindings Bindings;

	private int GameId => _communityGame?.Id ?? 2;

	private Uri OriginalUri => new Uri(ApiEndpoints.GetMiyousheArticleWebUrl(_communityGames.FirstOrDefault((CommunityGame g) => g.Id == _post?.GameId)?.Slug ?? "ys", _post.Id));

	private CommunityPost ApplyPostInteractionState(CommunityPost post)
	{
		if (!_postInteractionUpdates.TryGetValue(post.Id, out CommunityPost value))
		{
			return post;
		}
		return post with
		{
			IsLiked = value.IsLiked,
			HasLikeState = value.HasLikeState,
			LikeCount = value.LikeCount,
			ReplyCount = value.ReplyCount
		};
	}

	private CommunityPost MergePostFromServer(CommunityPost post)
	{
		if (!_postInteractionUpdates.TryGetValue(post.Id, out CommunityPost value))
		{
			return post;
		}
		if (!post.HasLikeState)
		{
			post = post with
			{
				IsLiked = value.IsLiked,
				HasLikeState = value.HasLikeState
			};
		}
		_postInteractionUpdates[post.Id] = post;
		return post;
	}

	private void RememberPostInteraction(CommunityPost post)
	{
		_postInteractionUpdates[post.Id] = post;
		for (int i = 0; i < _posts.Count; i++)
		{
			if (_posts[i].Id == post.Id)
			{
				_posts[i] = ApplyPostInteractionState(_posts[i]);
			}
		}
	}

	private static IEnumerable<MiyoushePostCounters> FeedCounters(DependencyObject root)
	{
		if (root is MiyoushePostCounters miyoushePostCounters)
		{
			yield return miyoushePostCounters;
		}
		for (int i = 0; i < VisualTreeHelper.GetChildrenCount(root); i++)
		{
			foreach (MiyoushePostCounters item in FeedCounters(VisualTreeHelper.GetChild(root, i)))
			{
				yield return item;
			}
		}
	}

	private async void OnFeedPostLike(object sender, RoutedEventArgs args)
	{
		if (sender is MiyoushePostCounters miyoushePostCounters)
		{
			CommunityPost post = miyoushePostCounters.Post;
			if ((object)post != null)
			{
				await SetFeedPostLikeAsync(post);
			}
		}
	}

	private async Task SetFeedPostLikeAsync(CommunityPost post, MiyousheClient? expectedClient = null, CancellationToken? token = null, bool? desired = null)
	{
		MiyousheClient client = expectedClient ?? _client;
		CancellationToken ct = token ?? _session.Token;
		if (_closed || _interactionBusy || ct.IsCancellationRequested || client != _client)
		{
			return;
		}
		_interactionBusy = true;
		UpdatePostInteractionState();
		try
		{
			client.RequireInteractionAccount();
			post = ApplyPostInteractionState(post);
			if (!desired.HasValue && !post.HasLikeState)
			{
				post = await client.GetPostAsync(post.Id, post.GameId, ct);
			}
			ct.ThrowIfCancellationRequested();
			_ = desired == true;
			if (!desired.HasValue)
			{
				bool value = !post.IsLiked;
				desired = value;
			}
			await client.SetPostLikeAsync(post.Id, desired.Value, ct);
			if (!_closed && !ct.IsCancellationRequested && client == _client)
			{
				CommunityPost post2 = post with
				{
					IsLiked = desired.Value,
					HasLikeState = true,
					LikeCount = Math.Max(0L, post.LikeCount.GetValueOrDefault() + ((desired != post.IsLiked) ? (desired.Value ? 1 : (-1)) : 0))
				};
				RememberPostInteraction(post2);
				if (_post?.Id == post.Id)
				{
					_post = ApplyPostInteractionState(_post);
				}
			}
		}
		catch (OperationCanceledException) when (ct.IsCancellationRequested)
		{
		}
		catch (Exception error)
		{
			if (!_closed && !ct.IsCancellationRequested && client == _client)
			{
				ReportError(error, () => SetFeedPostLikeAsync(post, client, ct, desired));
			}
		}
		finally
		{
			_interactionBusy = false;
			UpdatePostInteractionState();
		}
	}

	private async void OnFeedPostComment(object sender, RoutedEventArgs args)
	{
		if (sender is MiyoushePostCounters miyoushePostCounters)
		{
			CommunityPost post = miyoushePostCounters.Post;
			if ((object)post != null)
			{
				await OpenFeedPostCommentAsync(post);
			}
		}
	}

	private async Task OpenFeedPostCommentAsync(CommunityPost post)
	{
		if (!_closed && !_interactionBusy && !_dialogOpen)
		{
			MiyousheClient client = _client;
			try
			{
				client.RequireInteractionAccount();
			}
			catch (Exception error)
			{
				ReportError(error, null);
				return;
			}
			if (await OpenPostAsync(post.Id, post.GameId) && client == _client && _isPostOpen && _post?.Id == post.Id)
			{
				await ShowCommentComposerAsync();
			}
		}
	}

	private static string LikeLabel(bool liked, long count)
	{
		return (liked ? "Miyoushe_Liked" : "Miyoushe_Like").GetLocalized() + " " + count;
	}

	private static void UpdateReplyLikeButton(ToggleButton button, bool liked, long count)
	{
		button.IsChecked = liked;
		string value = LikeLabel(liked, count);
		AutomationProperties.SetName(button, value);
		ToolTipService.SetToolTip(button, value);
		StackPanel stackPanel = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			Spacing = 5.0
		};
		MiyousheIcon miyousheIcon = new MiyousheIcon
		{
			Kind = "Like"
		};
		miyousheIcon.SetBinding(Control.ForegroundProperty, new Binding
		{
			Source = button,
			Path = new PropertyPath("Foreground")
		});
		TextBlock textBlock = new TextBlock
		{
			Text = count.ToString(),
			FontSize = 12.0,
			VerticalAlignment = VerticalAlignment.Center
		};
		textBlock.SetBinding(TextBlock.ForegroundProperty, new Binding
		{
			Source = button,
			Path = new PropertyPath("Foreground")
		});
		stackPanel.Children.Add(miyousheIcon);
		stackPanel.Children.Add(textBlock);
		button.Content = stackPanel;
	}

	private void UpdatePostInteractionState()
	{
		UpdateRefreshButtonState();
		foreach (MiyoushePostCounters item in FeedCounters(PostsList))
		{
			item.IsInteractionEnabled = !_interactionBusy;
		}
		if (!(_post == null) && !_closed)
		{
			PostLikeButton.IsChecked = _post.IsLiked;
			PostLikeLabel.Text = LikeLabel(_post.IsLiked, _post.LikeCount.GetValueOrDefault());
			AutomationProperties.SetName(PostLikeButton, PostLikeLabel.Text);
			PostLikeButton.IsEnabled = !_interactionBusy;
			MiyoushePostCounters.SetCounters(PostStats, _post.Counters);
		}
	}

	private bool IsCurrentInteraction(MiyousheClient client, string postId, CancellationToken ct)
	{
		if (!_closed && !ct.IsCancellationRequested && client == _client && _isPostOpen)
		{
			return _post?.Id == postId;
		}
		return false;
	}

	private async void OnPostLike(object sender, RoutedEventArgs args)
	{
		if (!(_post == null))
		{
			bool liked = !_post.IsLiked;
			UpdatePostInteractionState();
			await SetPostLikeAsync(_client, _post.Id, liked, _readerCancellation.Token);
		}
	}

	private async Task SetPostLikeAsync(MiyousheClient client, string postId, bool liked, CancellationToken ct)
	{
		if (_interactionBusy || !IsCurrentInteraction(client, postId, ct))
		{
			return;
		}
		_interactionBusy = true;
		UpdatePostInteractionState();
		try
		{
			await client.SetPostLikeAsync(postId, liked, ct);
			if (IsCurrentInteraction(client, postId, ct))
			{
				CommunityPost post = _post;
				_post = post with
				{
					IsLiked = liked,
					HasLikeState = true,
					LikeCount = Math.Max(0L, post.LikeCount.GetValueOrDefault() + ((liked != post.IsLiked) ? (liked ? 1 : (-1)) : 0))
				};
				RememberPostInteraction(_post);
			}
		}
		catch (OperationCanceledException) when (ct.IsCancellationRequested)
		{
		}
		catch (Exception error)
		{
			if (IsCurrentInteraction(client, postId, ct))
			{
				ReportError(error, () => SetPostLikeAsync(client, postId, liked, ct));
			}
		}
		finally
		{
			_interactionBusy = false;
			UpdatePostInteractionState();
		}
	}

	private CommunityReply ApplyReplyLikeState(CommunityReply reply)
	{
		(bool, long) value;
		return reply with
		{
			IsLiked = (_replyLikeOverrides.TryGetValue(reply.Id, out value) ? value.Item1 : reply.IsLiked),
			LikeCount = (_replyLikeOverrides.TryGetValue(reply.Id, out value) ? value.Item2 : reply.LikeCount),
			Children = reply.Children.Select(ApplyReplyLikeState).ToArray()
		};
	}

	private CommunityReply? FindReply(string id)
	{
		foreach (CommunityReply reply in _replies)
		{
			if (reply.Id == id)
			{
				return ApplyReplyLikeState(reply);
			}
			CommunityReply communityReply = reply.Children.FirstOrDefault((CommunityReply r) => r.Id == id);
			if ((object)communityReply != null)
			{
				return ApplyReplyLikeState(communityReply);
			}
		}
		return null;
	}

	private async Task SetReplyLikeAsync(CommunityPost post, CommunityReply reply, ToggleButton? button = null, MiyousheClient? expectedClient = null, CancellationToken? token = null, bool? desired = null)
	{
		MiyousheClient client = expectedClient ?? _client;
		CancellationToken ct = token ?? _readerCancellation.Token;
		reply = ApplyReplyLikeState(reply);
		bool liked = desired ?? (!reply.IsLiked);
		if (button != null)
		{
			button.IsChecked = reply.IsLiked;
		}
		if (_interactionBusy || !IsCurrentInteraction(client, post.Id, ct))
		{
			return;
		}
		_interactionBusy = true;
		UpdatePostInteractionState();
		if (button != null)
		{
			button.IsEnabled = false;
		}
		try
		{
			await client.SetReplyLikeAsync(post.Id, reply.Id, liked, ct);
			if (IsCurrentInteraction(client, post.Id, ct))
			{
				long num = Math.Max(0L, reply.LikeCount + ((liked != reply.IsLiked) ? (liked ? 1 : (-1)) : 0));
				_replyLikeOverrides[reply.Id] = (liked, num);
				if (button != null)
				{
					UpdateReplyLikeButton(button, liked, num);
				}
				RebuildReplies();
				await UpdateInlineCommentsAsync();
			}
		}
		catch (OperationCanceledException) when (ct.IsCancellationRequested)
		{
		}
		catch (Exception error)
		{
			if (IsCurrentInteraction(client, post.Id, ct))
			{
				ReportError(error, () => SetReplyLikeAsync(post, reply, button, client, ct, liked));
			}
		}
		finally
		{
			_interactionBusy = false;
			UpdatePostInteractionState();
			if (!_closed && button != null)
			{
				button.IsEnabled = true;
			}
		}
	}

	private void RebuildReplies()
	{
		if (_post == null)
		{
			return;
		}
		RepliesPanel.Children.Clear();
		foreach (CommunityReply reply in _replies)
		{
			RepliesPanel.Children.Add(BuildReply(ApplyReplyLikeState(reply), _post, child: false));
		}
	}

	private async void OnPublishComment(object sender, RoutedEventArgs args)
	{
		await ShowCommentComposerAsync();
	}

	private async Task ReplyToAsync(CommunityPost post, CommunityReply reply)
	{
		if (_isPostOpen && !(_post?.Id != post.Id))
		{
			if (_replyDialog != null)
			{
				_queuedReply = reply;
				_replyDialog.Hide();
			}
			else
			{
				await ShowCommentComposerAsync(reply);
			}
		}
	}

	private async Task ShowCommentComposerAsync(CommunityReply? reply = null)
	{
		if (_dialogOpen || _interactionBusy || _closed || _post == null)
		{
			return;
		}
		CommunityPost post = _post;
		MiyousheClient client = _client;
		CancellationToken ct = _readerCancellation.Token;
		try
		{
			client.RequireInteractionAccount();
		}
		catch (Exception error)
		{
			ReportError(error, null);
			return;
		}
		string key = ((AccountSelector.SelectedItem as Choice)?.Id ?? client.AccountUid) + "/" + post.Id + "/" + reply?.Id;
		CommentDraft commentDraft = _commentDrafts.GetValueOrDefault(key) ?? new CommentDraft("");
		bool uncertain = commentDraft.Uncertain;
		bool posted = false;
		bool sending = false;
		TextBox editor = new TextBox
		{
			Text = commentDraft.Text,
			AcceptsReturn = true,
			TextWrapping = TextWrapping.Wrap,
			MaxLength = 1000,
			MinHeight = 150.0,
			MaxHeight = 300.0,
			PlaceholderText = "Miyoushe_CommentHint".GetLocalized()
		};
		TextBlock count = new TextBlock
		{
			Text = editor.Text.Length + "/1000",
			FontSize = 12.0,
			Opacity = 0.6,
			HorizontalAlignment = HorizontalAlignment.Right
		};
		InfoBar feedback = new InfoBar
		{
			FontFamily = (FontFamily)Application.Current.Resources["AppGlobalFont"],
			IsOpen = uncertain,
			IsClosable = false,
			Severity = InfoBarSeverity.Warning,
			Message = (uncertain ? "Miyoushe_SubmissionUncertain".GetLocalized() : "")
		};
		StackPanel stackPanel = new StackPanel
		{
			Spacing = 12.0,
			Width = 440.0
		};
		stackPanel.Children.Add(new TextBlock
		{
			Text = ((AccountSelector.SelectedItem as Choice)?.Label ?? client.AccountUid),
			Opacity = 0.7
		});
		if (reply != null)
		{
			stackPanel.Children.Add(new TextBlock
			{
				Text = string.Format("Miyoushe_ReplyTo".GetLocalized(), reply.Author),
				TextWrapping = TextWrapping.Wrap
			});
		}
		stackPanel.Children.Add(editor);
		stackPanel.Children.Add(count);
		stackPanel.Children.Add(feedback);
		HyperlinkButton hyperlinkButton = new HyperlinkButton
		{
			Content = "Miyoushe_Original".GetLocalized(),
			Padding = new Thickness(0.0)
		};
		Uri originalUri = OriginalUri;
		hyperlinkButton.Click += async delegate
		{
			await Launcher.LaunchUriAsync(originalUri);
		};
		stackPanel.Children.Add(hyperlinkButton);
		ContentDialog dialog = new ContentDialog
		{
			XamlRoot = RootGrid.XamlRoot,
			Title = ((reply == null) ? "Miyoushe_PublishComment" : "Miyoushe_Reply").GetLocalized(),
			Content = stackPanel,
			PrimaryButtonText = (uncertain ? "Miyoushe_Resubmit" : "Miyoushe_SendComment").GetLocalized(),
			CloseButtonText = "Miyoushe_Cancel".GetLocalized(),
			DefaultButton = ContentDialogButton.None
		};
		editor.TextChanged += delegate
		{
			count.Text = editor.Text.Length + "/1000";
			_commentDrafts[key] = new CommentDraft(editor.Text, uncertain);
			dialog.IsPrimaryButtonEnabled = !sending && !string.IsNullOrWhiteSpace(editor.Text);
		};
		dialog.IsPrimaryButtonEnabled = !string.IsNullOrWhiteSpace(editor.Text);
		dialog.Closing += delegate(ContentDialog _, ContentDialogClosingEventArgs args)
		{
			if (sending && !_closed)
			{
				args.Cancel = true;
			}
		};
		dialog.PrimaryButtonClick += async delegate(ContentDialog _, ContentDialogButtonClickEventArgs args)
		{
			args.Cancel = true;
			if (sending || !IsCurrentInteraction(client, post.Id, ct))
			{
				return;
			}
			ContentDialogButtonClickDeferral deferral = args.GetDeferral();
			sending = (_interactionBusy = true);
			dialog.IsPrimaryButtonEnabled = false;
			editor.IsReadOnly = true;
			UpdatePostInteractionState();
			string content = editor.Text;
			_commentDrafts[key] = new CommentDraft(content, uncertain);
			try
			{
				if (client.NeedsVerification)
				{
					await client.VerifyAsync(MiyousheVerificationWindow.ShowAsync, ct);
				}
				ct.ThrowIfCancellationRequested();
				await client.PublishReplyAsync(post, content, reply?.Id, ct);
				_commentDrafts.Remove(key);
				posted = true;
				args.Cancel = false;
				if (IsCurrentInteraction(client, post.Id, ct))
				{
					_post = _post with
					{
						ReplyCount = _post.ReplyCount.GetValueOrDefault() + 1
					};
				}
			}
			catch (CommunitySubmissionException)
			{
				uncertain = true;
				_commentDrafts[key] = new CommentDraft(content, Uncertain: true);
				if (!_closed)
				{
					feedback.Message = "Miyoushe_SubmissionUncertain".GetLocalized();
					feedback.IsOpen = true;
				}
			}
			catch (OperationCanceledException)
			{
				if (!ct.IsCancellationRequested && !_closed)
				{
					feedback.Message = "Miyoushe_VerifyCancelled".GetLocalized();
					feedback.IsOpen = true;
				}
			}
			catch (Exception ex3)
			{
				if (!_closed && !ct.IsCancellationRequested)
				{
					feedback.Message = ((ex3 is CommunityApiException { NeedsVerification: not false }) ? "Miyoushe_CommentRiskHint".GetLocalized() : ((ex3 is CommunityApiException { LoginExpired: not false }) ? "Miyoushe_LoginHint".GetLocalized() : ex3.Message));
					feedback.IsOpen = true;
				}
			}
			finally
			{
				sending = (_interactionBusy = false);
				if (!_closed)
				{
					editor.IsReadOnly = client.NeedsVerification;
					dialog.PrimaryButtonText = (client.NeedsVerification ? "Miyoushe_VerifyAndSend" : (uncertain ? "Miyoushe_Resubmit" : "Miyoushe_SendComment")).GetLocalized();
					dialog.IsPrimaryButtonEnabled = !string.IsNullOrWhiteSpace(editor.Text);
					UpdatePostInteractionState();
				}
				deferral.Complete();
			}
		};
		_dialogOpen = true;
		try
		{
			await dialog.ShowAsync();
		}
		catch (Exception error2)
		{
			if (!_closed)
			{
				ReportError(error2, null);
			}
		}
		finally
		{
			_dialogOpen = false;
		}
		if (posted && IsCurrentInteraction(client, post.Id, ct))
		{
			RememberPostInteraction(_post);
			UpdatePostInteractionState();
			_changingReplyOptions = true;
			_replyOrder = 2;
			ReplySortSelector.SelectedItem = ReplySortSelector.Items.OfType<SortChoice>().First((SortChoice s) => s.Value == 2);
			OnlyAuthor.IsChecked = false;
			_changingReplyOptions = false;
			ShowStatus("Miyoushe_CommentSent".GetLocalized(), InfoBarSeverity.Success);
			await LoadRepliesAsync(reset: true);
		}
	}

	private void InitializeBackNavigation()
	{
		KeyboardAccelerator keyboardAccelerator = new KeyboardAccelerator
		{
			Key = VirtualKey.GoBack
		};
		keyboardAccelerator.Invoked += OnBackAccelerator;
		RootGrid.KeyboardAccelerators.Add(keyboardAccelerator);
	}

	private PageState CapturePage()
	{
		return new PageState(_feed, FeedTitle.Text, _isPostOpen ? _post : null, _posts.ToArray(), _feedCursor, MorePostsButton.Visibility, FeedDescription.Text, FindFeedScroll()?.VerticalOffset ?? 0.0, _feedLoading);
	}

	private ScrollViewer? FindFeedScroll()
	{
		return FindScroll(PostsList);
	}

	private static ScrollViewer? FindScroll(DependencyObject root)
	{
		if (root is ScrollViewer result)
		{
			return result;
		}
		for (int i = 0; i < VisualTreeHelper.GetChildrenCount(root); i++)
		{
			ScrollViewer scrollViewer = FindScroll(VisualTreeHelper.GetChild(root, i));
			if ((object)scrollViewer != null)
			{
				return scrollViewer;
			}
		}
		return null;
	}

	private void SetPageMode(bool post)
	{
		_isPostOpen = post;
		FeedPane.Visibility = (post ? Visibility.Collapsed : Visibility.Visible);
		ReaderPane.Visibility = ((!post) ? Visibility.Collapsed : Visibility.Visible);
		ForumTabs.Visibility = ((post || _feed.Kind != CommunityFeed.Forum) ? Visibility.Collapsed : Visibility.Visible);
		SortTabs.Visibility = ((post || SortTabs.Children.Count <= 0) ? Visibility.Collapsed : Visibility.Visible);
		if (!post)
		{
			_readerTarget = null;
			_readerLoading = false;
			ReaderProgress.Visibility = Visibility.Collapsed;
		}
		FeedTitle.Visibility = ((!post && _feed.Kind == CommunityFeed.Forum) ? Visibility.Collapsed : Visibility.Visible);
		UpdateNavigationSelection();
		UpdateRefreshButtonState();
	}

	private void SetTabs(Panel panel, IEnumerable<(int Id, string Label)> choices, int selected, string group, RoutedEventHandler onChecked)
	{
		panel.Children.Clear();
		foreach (var choice in choices)
		{
			int item = choice.Id;
			string item2 = choice.Label;
			RadioButton radioButton = new RadioButton
			{
				Content = item2,
				Tag = item,
				GroupName = group,
				Style = (Style)RootGrid.Resources["CapsuleTabStyle"],
				IsChecked = (item == selected)
			};
			radioButton.Checked += onChecked;
			panel.Children.Add(radioButton);
		}
	}

	private void UpdateNavigationSelection()
	{
		foreach (RadioButton item in NavigationButtons.Children.OfType<RadioButton>())
		{
			item.IsChecked = (_shopOpen ? (item == ShopNavigation) : (item.Tag is string text && text == _feed.Kind.ToString() && (_feed.Kind != CommunityFeed.User || _feed.Target == _client.AccountUid)));
		}
		FeedBackButton.Visibility = ((_pageHistory.Count == 0) ? Visibility.Collapsed : Visibility.Visible);
	}

	private async void OnFeedBack(object sender, RoutedEventArgs args)
	{
		await GoBackAsync();
	}

	private async void OnBackAccelerator(KeyboardAccelerator sender, KeyboardAcceleratorInvokedEventArgs args)
	{
		if (_dialogOpen || _goingBack || (!_shopOpen && _pageHistory.Count == 0))
		{
			return;
		}
		DependencyObject dependencyObject = FocusManager.GetFocusedElement(RootGrid.XamlRoot) as DependencyObject;
		if (sender.Key == VirtualKey.Back)
		{
			DependencyObject dependencyObject2 = dependencyObject;
			while (dependencyObject2 != null)
			{
				if ((dependencyObject2 is TextBox || dependencyObject2 is RichEditBox || dependencyObject2 is PasswordBox) ? true : false)
				{
					return;
				}
				dependencyObject2 = VisualTreeHelper.GetParent(dependencyObject2);
			}
		}
		args.Handled = true;
		if (_shopOpen)
		{
			if (!ShopPane.TryClosePlans())
			{
				CloseShop();
			}
		}
		else
		{
			await GoBackAsync();
		}
	}

	private async Task GoBackAsync()
	{
		if (_dialogOpen || _goingBack || _closed || !_pageHistory.TryPop(out PageState previous))
		{
			return;
		}
		_goingBack = true;
		try
		{
			_feedCancellation.Cancel();
			_feedLoading = false;
			FeedProgress.Visibility = Visibility.Collapsed;
			await NavigateAsync(previous.Feed.Kind, previous.Feed.Target, previous.Title, previous.Feed.GameId, previous.Feed.Sort, previous.Feed.ForumId, remember: false, previous.Loading);
			if (!previous.Loading)
			{
				_posts.Clear();
				CommunityPost[] posts = previous.Posts;
				foreach (CommunityPost post in posts)
				{
					_posts.Add(ApplyPostInteractionState(post));
				}
				_feedCursor = previous.Cursor;
				MorePostsButton.Visibility = previous.More;
				FeedDescription.Text = previous.Description;
				FeedDescription.Visibility = ((previous.Description.Length == 0) ? Visibility.Collapsed : Visibility.Visible);
				EmptyFeed.Visibility = ((_posts.Count != 0) ? Visibility.Collapsed : Visibility.Visible);
			}
			CommunityPost post2 = previous.Post;
			if ((object)post2 != null)
			{
				await OpenPostAsync(post2.Id, post2.GameId, remember: false);
				return;
			}
			PostsList.Focus(FocusState.Programmatic);
			PostsList.UpdateLayout();
			FindFeedScroll()?.ChangeView(null, previous.ScrollOffset, null, disableAnimation: true);
		}
		finally
		{
			_goingBack = false;
			UpdateRefreshButtonState();
		}
	}

	private async void OnPostAuthorAvatar(object sender, RoutedEventArgs args)
	{
		if (sender is FrameworkElement { Tag: CommunityPost tag })
		{
			await OpenAuthorProfileAsync(tag.AuthorId, tag.Author, tag.GameId);
		}
	}

	private async Task OpenAuthorProfileAsync(string id, string name, int game)
	{
		if (!_closed && CommunityUser.IsValidId(id))
		{
			if (_replyDialog != null)
			{
				_queuedReply = null;
				_queuedProfile = new ProfileTarget(id, name, game);
				_replyDialog.Hide();
			}
			else
			{
				await NavigateAsync(CommunityFeed.User, id, (name.Length > 0) ? name : null, game);
			}
		}
	}

	private void UpdateRefreshButtonState()
	{
		if (!_closed)
		{
			RefreshButton.IsEnabled = !_initializing && !_refreshing && !_feedLoading && !_readerLoading && !_goingBack && !_interactionBusy;
			RefreshSpinner.IsActive = _refreshing;
			RefreshSpinner.Visibility = ((!_refreshing) ? Visibility.Collapsed : Visibility.Visible);
			RefreshIcon.Visibility = (_refreshing ? Visibility.Collapsed : Visibility.Visible);
		}
	}

	private async void OnRefreshAccelerator(KeyboardAccelerator sender, KeyboardAcceleratorInvokedEventArgs args)
	{
		if (!_dialogOpen)
		{
			args.Handled = true;
			if (_shopOpen)
			{
				await ShopPane.RefreshAsync();
			}
			else
			{
				await RefreshCurrentPageAsync();
			}
		}
	}

	private async Task<bool> RefreshCurrentPageAsync()
	{
		if (_closed || _dialogOpen || !RefreshButton.IsEnabled)
		{
			return false;
		}
		MiyousheClient client = _client;
		FeedRequest feed = _feed;
		(string, int)? readerTarget = _readerTarget;
		bool postOpen = _isPostOpen;
		_refreshing = true;
		UpdateRefreshButtonState();
		ClearNavigationError();
		try
		{
			bool flag;
			if (!postOpen)
			{
				flag = (_feedInitialized ? (await LoadFeedAsync(reset: true)) : (await ReloadNavigationAsync()));
			}
			else
			{
				(string, int) valueOrDefault = default((string, int));
				int num;
				if (readerTarget.HasValue)
				{
					valueOrDefault = readerTarget.GetValueOrDefault();
					num = 1;
				}
				else
				{
					num = 0;
				}
				bool flag2 = (byte)num != 0;
				if (flag2)
				{
					flag2 = await OpenPostAsync(valueOrDefault.Item1, valueOrDefault.Item2, remember: false);
				}
				flag = flag2;
			}
			if (!flag || _closed || client != _client || postOpen != _isPostOpen || feed != _feed)
			{
				return false;
			}
			ShowRefreshFeedback();
			return true;
		}
		catch (OperationCanceledException)
		{
			return false;
		}
		catch (Exception error)
		{
			if (!_closed)
			{
				ReportError(error, RefreshCurrentPageAsync);
			}
			return false;
		}
		finally
		{
			_refreshing = false;
			UpdateRefreshButtonState();
		}
	}

	private void ShowRefreshFeedback()
	{
		bool flag = StatusBar.IsOpen;
		if (flag)
		{
			InfoBarSeverity severity = StatusBar.Severity;
			bool flag2 = (uint)(severity - 2) <= 1u;
			flag = flag2;
		}
		if (flag)
		{
			return;
		}
		string message = string.Format("Miyoushe_Refreshed".GetLocalized(), DateTime.Now.ToString("HH:mm:ss"));
		long version = ++_refreshFeedbackVersion;
		ShowStatus(message, InfoBarSeverity.Success);
		Microsoft.UI.Dispatching.DispatcherQueueTimer dispatcherQueueTimer = base.DispatcherQueue.CreateTimer();
		dispatcherQueueTimer.Interval = TimeSpan.FromSeconds(3.0);
		dispatcherQueueTimer.IsRepeating = false;
		dispatcherQueueTimer.Tick += delegate
		{
			if (!_closed && version == _refreshFeedbackVersion && StatusBar.Severity == InfoBarSeverity.Success && StatusBar.Message == message)
			{
				StatusBar.IsOpen = false;
			}
		};
		dispatcherQueueTimer.Start();
	}

	private void InitializeCommentControls()
	{
		ReplySortSelector.ItemsSource = new SortChoice[3]
		{
			new SortChoice(0, "Miyoushe_HotReplies".GetLocalized()),
			new SortChoice(2, "Miyoushe_LatestReplies".GetLocalized()),
			new SortChoice(1, "Miyoushe_OldestReplies".GetLocalized())
		};
		ReplySortSelector.SelectedIndex = 0;
		ReaderBodyGrid.SizeChanged += delegate
		{
			ApplyCommentLayout();
		};
		ApplyCommentLayout();
	}

	private void ApplyCommentLayout()
	{
		CommentsColumn.Width = new GridLength(_commentsRight ? Math.Clamp(ReaderBodyGrid.ActualWidth * 0.3, 320.0, 420.0) : 0.0);
		CommentsView.Visibility = ((!_commentsRight) ? Visibility.Collapsed : Visibility.Visible);
	}

	private async void OnCommentsLayoutChanged(object sender, RoutedEventArgs args)
	{
		_commentsRight = DockCommentsButton.IsChecked == true;
		ApplyCommentLayout();
		await UpdateInlineCommentsAsync();
		if (_post != null && !_commentsLoaded && !_replyLoading)
		{
			await LoadRepliesAsync(reset: true);
		}
	}

	private async void OnReplySortChanged(object sender, SelectionChangedEventArgs args)
	{
		if (!_initializing && !_changingReplyOptions && ReplySortSelector.SelectedItem is SortChoice sortChoice)
		{
			_replyOrder = sortChoice.Value;
			if (_post != null && _isPostOpen)
			{
				await LoadRepliesAsync(reset: true);
			}
		}
	}

	private async void OnReplyFilterChanged(object sender, RoutedEventArgs args)
	{
		if (!_initializing && !_changingReplyOptions && _post != null && _isPostOpen)
		{
			await LoadRepliesAsync(reset: true);
		}
	}

	private async void OnMoreReplies(object sender, RoutedEventArgs args)
	{
		await LoadRepliesAsync(reset: false);
	}

	private async Task LoadRepliesAsync(bool reset)
	{
		if (_post == null || (!reset && _replyLoading))
		{
			return;
		}
		if (reset)
		{
			_replyCancellation.Cancel();
			_replyCancellation.Dispose();
			_replyCancellation = CancellationTokenSource.CreateLinkedTokenSource(_readerCancellation.Token);
		}
		CommunityPost post = _post;
		MiyousheClient client = _client;
		CancellationToken ct = _replyCancellation.Token;
		CancellationTokenSource source = _replyCancellation;
		int order = _replyOrder;
		bool onlyAuthor = OnlyAuthor.IsChecked == true;
		if (reset)
		{
			_replyCursor = "";
			_replies.Clear();
			RepliesPanel.Children.Clear();
			_commentsLoaded = false;
			_hasMoreReplies = false;
			RepliesScroll.ChangeView(null, 0.0, null);
		}
		_replyLoading = true;
		RepliesProgress.Visibility = Visibility.Visible;
		MoreRepliesButton.Visibility = Visibility.Collapsed;
		await UpdateInlineCommentsAsync();
		string cursor = _replyCursor;
		await RunAsync(async delegate(CancellationToken token)
		{
			CommunityPage<CommunityReply> communityPage = await client.GetRepliesAsync(post, cursor, order, onlyAuthor, token);
			token.ThrowIfCancellationRequested();
			foreach (CommunityReply reply in communityPage.Items)
			{
				if (!_replies.Any((CommunityReply r) => r.Id == reply.Id))
				{
					_replies.Add(reply);
					RepliesPanel.Children.Add(BuildReply(reply, post, child: false));
				}
			}
			_replyCursor = communityPage.Cursor;
			_commentsLoaded = true;
			_hasMoreReplies = !communityPage.IsLast;
			MoreRepliesButton.Visibility = (communityPage.IsLast ? Visibility.Collapsed : Visibility.Visible);
			if (RepliesPanel.Children.Count == 0)
			{
				RepliesPanel.Children.Add(new TextBlock
				{
					Text = "Miyoushe_NoComments".GetLocalized()
				});
			}
		}, ct, () => LoadRepliesAsync(reset));
		if (source == _replyCancellation && !ct.IsCancellationRequested && !_closed)
		{
			_replyLoading = false;
			RepliesProgress.Visibility = Visibility.Collapsed;
			await UpdateInlineCommentsAsync();
		}
	}

	private async Task UpdateInlineCommentsAsync()
	{
		if (_closed || _post == null || ArticleView.CoreWebView2 == null || !_isPostOpen)
		{
			return;
		}
		string document = _articleDocumentUri;
		string value = (_commentsRight ? "" : CommunityContent.RenderComments(_replies.Select(ApplyReplyLikeState), new CommunityCommentOptions
		{
			ActionRoot = _commentActionRoot,
			Title = RepliesTitle.Text,
			Hot = "Miyoushe_HotReplies".GetLocalized(),
			Latest = "Miyoushe_LatestReplies".GetLocalized(),
			Oldest = "Miyoushe_OldestReplies".GetLocalized(),
			OnlyAuthor = "Miyoushe_OnlyAuthor".GetLocalized(),
			Empty = (_commentsLoaded ? "Miyoushe_NoComments".GetLocalized() : "Miyoushe_CommentsUnavailable".GetLocalized()),
			More = "Miyoushe_More".GetLocalized(),
			SubReplies = "Miyoushe_SubReplies".GetLocalized(),
			Loading = "Miyoushe_LoadingComments".GetLocalized(),
			Like = "Miyoushe_Like".GetLocalized(),
			Liked = "Miyoushe_Liked".GetLocalized(),
			Reply = "Miyoushe_Reply".GetLocalized(),
			Order = _replyOrder,
			OnlyAuthorEnabled = (OnlyAuthor.IsChecked == true),
			IsLoading = _replyLoading,
			HasMore = _hasMoreReplies
		}));
		try
		{
			await ArticleView.CoreWebView2.ExecuteScriptAsync("(() => { if (location.href !== " + JsonSerializer.Serialize(document) + ") return; const section = document.getElementById('community-comments'); if (!section) return; section.innerHTML = " + JsonSerializer.Serialize(value) + "; section.querySelectorAll('.comment-avatar img').forEach(img => { const fallback = () => img.remove(); img.addEventListener('error', fallback, { once: true }); if (img.complete && !img.naturalWidth) fallback(); }); })();");
		}
		catch (Exception error)
		{
			if (!_closed && document == _articleDocumentUri)
			{
				ReportError(error, UpdateInlineCommentsAsync);
			}
		}
	}

	private async Task<bool> HandleCommentActionAsync(Uri uri)
	{
		if (uri.Host != "miyoushe-native.invalid")
		{
			return false;
		}
		if (!_isPostOpen || _post == null || _commentActionRoot.Length == 0 || !uri.AbsoluteUri.StartsWith(_commentActionRoot, StringComparison.Ordinal))
		{
			return true;
		}
		string text = uri.AbsoluteUri.Substring(_commentActionRoot.Length);
		int order = default(int);
		bool flag = text.StartsWith("sort/", StringComparison.Ordinal) && int.TryParse(text.Substring(5), out order);
		if (flag)
		{
			int num = order;
			bool flag2 = (uint)num <= 2u;
			flag = flag2;
		}
		if (flag)
		{
			_replyOrder = order;
			_changingReplyOptions = true;
			ReplySortSelector.SelectedItem = ReplySortSelector.Items.OfType<SortChoice>().First((SortChoice s) => s.Value == order);
			_changingReplyOptions = false;
			await LoadRepliesAsync(reset: true);
		}
		else if (text == "only-author")
		{
			OnlyAuthor.IsChecked = OnlyAuthor.IsChecked != true;
			await LoadRepliesAsync(reset: true);
		}
		else if (text == "more" && _hasMoreReplies)
		{
			await LoadRepliesAsync(reset: false);
		}
		else
		{
			if (text.StartsWith("like/", StringComparison.Ordinal))
			{
				CommunityReply communityReply = FindReply(text.Substring(5));
				if ((object)communityReply != null)
				{
					await SetReplyLikeAsync(_post, communityReply);
					goto IL_04a2;
				}
			}
			if (text.StartsWith("reply/", StringComparison.Ordinal))
			{
				CommunityReply communityReply2 = FindReply(text.Substring(6));
				if ((object)communityReply2 != null)
				{
					await ReplyToAsync(_post, communityReply2);
					goto IL_04a2;
				}
			}
			if (text.StartsWith("floor/", StringComparison.Ordinal))
			{
				string floor = Uri.UnescapeDataString(text.Substring(6));
				if (_replies.Any((CommunityReply r) => r.FloorId == floor && r.ChildCount > 0))
				{
					await ShowSubRepliesAsync(_post, floor);
				}
			}
		}
		goto IL_04a2;
		IL_04a2:
		return true;
	}

	private StackPanel BuildReply(CommunityReply reply, CommunityPost post, bool child)
	{
		reply = ApplyReplyLikeState(reply);
		StackPanel stackPanel = new StackPanel
		{
			Spacing = 10.0,
			Padding = new Thickness(child ? 14 : 0, 8.0, 0.0, 14.0)
		};
		StackPanel stackPanel2 = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			Spacing = 10.0
		};
		MiyousheAvatar miyousheAvatar = new MiyousheAvatar
		{
			Avatar = reply.Avatar,
			DisplayName = reply.Author,
			Width = (child ? 22 : 28),
			Height = (child ? 22 : 28),
			IsEnabled = CommunityUser.IsValidId(reply.AuthorId)
		};
		miyousheAvatar.Click += async delegate
		{
			await OpenAuthorProfileAsync(reply.AuthorId, reply.Author, post.GameId);
		};
		stackPanel2.Children.Add(miyousheAvatar);
		HyperlinkButton hyperlinkButton = new HyperlinkButton
		{
			Content = reply.Author,
			Padding = new Thickness(0.0),
			FontSize = 13.0,
			IsEnabled = CommunityUser.IsValidId(reply.AuthorId)
		};
		hyperlinkButton.Click += async delegate
		{
			await OpenAuthorProfileAsync(reply.AuthorId, reply.Author, post.GameId);
		};
		stackPanel2.Children.Add(hyperlinkButton);
		stackPanel.Children.Add(stackPanel2);
		stackPanel.Children.Add(new TextBlock
		{
			Text = reply.Meta,
			FontSize = 11.0,
			Opacity = 0.55
		});
		stackPanel.Children.Add(new TextBlock
		{
			Text = reply.Content,
			FontSize = 15.0,
			LineHeight = 26.0,
			TextWrapping = TextWrapping.Wrap,
			IsTextSelectionEnabled = true
		});
		foreach (string item in reply.Images.Take(9))
		{
			if (CommunityContent.TryWebUri(item, out Uri uri))
			{
				Button button = new Button
				{
					Padding = new Thickness(0.0),
					HorizontalAlignment = HorizontalAlignment.Left,
					Content = new Image
					{
						Source = new BitmapImage(uri),
						MaxWidth = 250.0,
						MaxHeight = 160.0,
						Stretch = Stretch.Uniform
					}
				};
				button.Click += async delegate
				{
					await ShowImageAsync(uri);
				};
				stackPanel.Children.Add(button);
			}
		}
		if (reply.Id.Length > 0 && reply.Id.All(char.IsAsciiDigit))
		{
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
				Width = GridLength.Auto
			});
			ToggleButton like = new ToggleButton
			{
				CornerRadius = new CornerRadius(18.0),
				Padding = new Thickness(12.0, 5.0, 12.0, 5.0),
				FontSize = 12.0
			};
			UpdateReplyLikeButton(like, reply.IsLiked, reply.LikeCount);
			Grid.SetColumn(like, 1);
			like.Click += async delegate
			{
				await SetReplyLikeAsync(post, reply, like);
			};
			Button button2 = new Button
			{
				Content = "Miyoushe_Reply".GetLocalized(),
				CornerRadius = new CornerRadius(18.0),
				Padding = new Thickness(12.0, 5.0, 12.0, 5.0),
				FontSize = 12.0,
				HorizontalAlignment = HorizontalAlignment.Left
			};
			button2.Click += async delegate
			{
				await ReplyToAsync(post, reply);
			};
			grid.Children.Add(button2);
			grid.Children.Add(like);
			stackPanel.Children.Add(grid);
		}
		if (!child)
		{
			foreach (CommunityReply item2 in reply.Children.Take(2))
			{
				stackPanel.Children.Add(BuildReply(item2, post, child: true));
			}
			if (reply.ChildCount > 0)
			{
				HyperlinkButton hyperlinkButton2 = new HyperlinkButton
				{
					Content = string.Format("Miyoushe_SubReplies".GetLocalized(), reply.ChildCount),
					Padding = new Thickness(0.0)
				};
				hyperlinkButton2.Click += async delegate
				{
					await ShowSubRepliesAsync(post, reply.FloorId);
				};
				stackPanel.Children.Add(hyperlinkButton2);
			}
		}
		return stackPanel;
	}

	private async Task ShowSubRepliesAsync(CommunityPost post, string floor)
	{
		if (_dialogOpen)
		{
			return;
		}
		_dialogOpen = true;
		try
		{
			CancellationTokenSource cancel = CancellationTokenSource.CreateLinkedTokenSource(_readerCancellation.Token);
			Button more;
			StackPanel list;
			string cursor;
			MiyousheClient client;
			try
			{
				StackPanel stackPanel = new StackPanel
				{
					Spacing = 12.0,
					Width = 450.0
				};
				more = new Button
				{
					Content = "Miyoushe_More".GetLocalized(),
					HorizontalAlignment = HorizontalAlignment.Stretch
				};
				list = new StackPanel
				{
					Spacing = 8.0
				};
				stackPanel.Children.Add(list);
				stackPanel.Children.Add(more);
				ContentDialog dialog = new ContentDialog
				{
					XamlRoot = RootGrid.XamlRoot,
					Title = "Miyoushe_Comments".GetLocalized(),
					CloseButtonText = "Miyoushe_Close".GetLocalized(),
					Content = new ScrollViewer
					{
						Content = stackPanel,
						MaxHeight = 520.0
					}
				};
				cursor = "";
				client = _client;
				more.Click += async delegate
				{
					await Load();
				};
				await Load();
				if (!cancel.IsCancellationRequested && list.Children.Count > 0)
				{
					_replyDialog = dialog;
					await dialog.ShowAsync();
				}
				cancel.Cancel();
			}
			finally
			{
				if (cancel != null)
				{
					((IDisposable)cancel).Dispose();
				}
			}
			async Task Load()
			{
				more.IsEnabled = false;
				try
				{
					CommunityPage<CommunityReply> communityPage = await client.GetRepliesAsync(post, cursor, 0, onlyAuthor: false, cancel.Token, floor);
					cancel.Token.ThrowIfCancellationRequested();
					foreach (CommunityReply item in communityPage.Items)
					{
						list.Children.Add(BuildReply(item, post, child: true));
					}
					cursor = communityPage.Cursor;
					more.Visibility = (communityPage.IsLast ? Visibility.Collapsed : Visibility.Visible);
				}
				catch (OperationCanceledException) when (cancel.IsCancellationRequested)
				{
				}
				catch (Exception error2)
				{
					if (!cancel.IsCancellationRequested)
					{
						ReportError(error2, () => ShowSubRepliesAsync(post, floor));
					}
				}
				if (!cancel.IsCancellationRequested)
				{
					more.IsEnabled = true;
				}
			}
		}
		catch (Exception error)
		{
			if (!_closed)
			{
				ReportError(error, null);
			}
		}
		finally
		{
			_dialogOpen = false;
			_replyDialog = null;
		}
		ProfileTarget queuedProfile = _queuedProfile;
		_queuedProfile = null;
		if (queuedProfile != null && !_closed && _post?.Id == post.Id)
		{
			await OpenAuthorProfileAsync(queuedProfile.Id, queuedProfile.Name, queuedProfile.Game);
			return;
		}
		CommunityReply queuedReply = _queuedReply;
		_queuedReply = null;
		if (queuedReply != null && !_closed && _post?.Id == post.Id)
		{
			await ShowCommentComposerAsync(queuedReply);
		}
	}

	private async Task ShowImageAsync(Uri uri)
	{
		if (_dialogOpen || _closed)
		{
			return;
		}
		_dialogOpen = true;
		try
		{
			Image content = new Image
			{
				Source = new BitmapImage(uri),
				Stretch = Stretch.Uniform,
				MaxWidth = 850.0
			};
			if (await new ContentDialog
			{
				XamlRoot = RootGrid.XamlRoot,
				Title = "Miyoushe_Image".GetLocalized(),
				CloseButtonText = "Miyoushe_Close".GetLocalized(),
				PrimaryButtonText = "Miyoushe_OpenImage".GetLocalized(),
				Content = new ScrollViewer
				{
					Content = content,
					MaxHeight = 600.0,
					HorizontalScrollMode = ScrollMode.Disabled,
					HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
					VerticalScrollBarVisibility = ScrollBarVisibility.Auto
				}
			}.ShowAsync() == ContentDialogResult.Primary)
			{
				await Launcher.LaunchUriAsync(uri);
			}
		}
		catch (Exception error)
		{
			if (!_closed)
			{
				ReportError(error, null);
			}
		}
		finally
		{
			_dialogOpen = false;
		}
	}

	private async void OnOpenShop(object sender, RoutedEventArgs args)
	{
		if (!_shopOpen)
		{
			_shopOpen = true;
			CommunityContentPane.Visibility = Visibility.Collapsed;
			ShopPane.Visibility = Visibility.Visible;
			if (_shopGameKey == null)
			{
				_shopGameKey = _communityGame?.Slug switch
				{
					"ys" => "hk4e", 
					"sr" => "hkrpg", 
					"zzz" => "nap", 
					"bh3" => "bh3", 
					"bh2" => "bh2", 
					"wd" => "nxx", 
					_ => "all", 
				};
			}
			SetShopGames(_shopGames);
			UpdateShopAccount();
			await ShopPane.OpenAsync(_shopGameKey);
		}
	}

	private void CloseShop()
	{
		if (_shopOpen)
		{
			_shopOpen = false;
			ShopPane.Stop();
			ShopPane.Visibility = Visibility.Collapsed;
			SetCommunityGames(_communityGames, _communityGame?.Id ?? 2);
			CommunityContentPane.Visibility = Visibility.Visible;
			UpdateNavigationSelection();
		}
	}

	private void SetCommunityGames(IReadOnlyList<CommunityGame> games, int preferred)
	{
		_communityGames = games;
		_communityGame = games.FirstOrDefault((CommunityGame game) => game.Id == preferred) ?? games.FirstOrDefault();
		if (!_shopOpen)
		{
			SetGameSelector(games, _communityGame, "MiyousheShop_CommunityGame");
		}
	}

	private void SetShopGames(IReadOnlyList<MiyousheShopGame> games)
	{
		if (!_shopOpen)
		{
			return;
		}
		MiyousheShopGame miyousheShopGame = new MiyousheShopGame("all", "MiyousheShop_AllGoods".GetLocalized());
		MiyousheShopGame[] array = new MiyousheShopGame[1] { miyousheShopGame }.Concat(games.Where((MiyousheShopGame game) => game.Key != "all")).ToArray();
		if (GameSelector.SelectedItem is MiyousheShopGame && _shopGames.SequenceEqual(array))
		{
			return;
		}
		_shopGames = array;
		MiyousheShopGame miyousheShopGame2 = _shopGames.FirstOrDefault((MiyousheShopGame game) => game.Key == _shopGameKey);
		if (miyousheShopGame2 == null)
		{
			string shopGameKey = _shopGameKey;
			if (shopGameKey != null)
			{
				miyousheShopGame2 = new MiyousheShopGame(shopGameKey, _communityGame?.Name ?? miyousheShopGame.Name);
			}
		}
		IReadOnlyList<MiyousheShopGame> readOnlyList;
		if (!(miyousheShopGame2 != null) || _shopGames.Contains(miyousheShopGame2))
		{
			readOnlyList = _shopGames;
		}
		else
		{
			IReadOnlyList<MiyousheShopGame> readOnlyList2 = _shopGames.Append(miyousheShopGame2).ToArray();
			readOnlyList = readOnlyList2;
		}
		IReadOnlyList<MiyousheShopGame> items = readOnlyList;
		SetGameSelector(items, miyousheShopGame2 ?? miyousheShopGame, "MiyousheShop_GameFilter");
	}

	private void SetGameSelector(object items, object? selected, string label)
	{
		bool changingSelectors = _changingSelectors;
		_changingSelectors = true;
		GameSelector.Header = label.GetLocalized();
		GameSelector.ItemsSource = items;
		GameSelector.SelectedItem = selected;
		_changingSelectors = changingSelectors;
	}

	private void UpdateShopAccount()
	{
		if (_shopOpen && AccountSelector.SelectedItem is Choice choice)
		{
			ShopPane.SetAccount(choice.Id, choice.Label);
		}
	}

	public static void Show()
	{
		if ((object)_instance == null)
		{
			_instance = new MiyousheWindow();
		}
		_instance.Activate();
	}

	public MiyousheWindow()
	{
		InitializeComponent();
		ShopPane.GamesLoaded += SetShopGames;
		InitializeBackNavigation();
		InitializeCommentControls();
		base.ExtendsContentIntoTitleBar = true;
		SetTitleBar(AppTitleBar);
		base.AppWindow.TitleBar.ButtonBackgroundColor = Colors.Transparent;
		base.AppWindow.TitleBar.ButtonInactiveBackgroundColor = Colors.Transparent;
		RectInt32 workArea = DisplayArea.GetFromWindowId(base.AppWindow.Id, DisplayAreaFallback.Primary).WorkArea;
		double scaleFactor = WindowManagerHelper.GetScaleFactor(this);
		int num = (int)Math.Min(1440.0, (double)workArea.Width / scaleFactor - 24.0);
		int num2 = (int)Math.Min(860.0, (double)workArea.Height / scaleFactor - 24.0);
		WindowManagerHelper.ResizeWithDpi(base.AppWindow, this, num, num2);
		WindowManagerHelper.CenterWindowOnScreen(base.AppWindow, num, num2);
		base.MinWidth = 1050.0;
		base.MinHeight = 620.0;
		RootGrid.RequestedTheme = (App.MainWindow.Content as FrameworkElement)?.ActualTheme ?? ElementTheme.Default;
		ApplyCommunityTheme();
		RootGrid.ActualThemeChanged += delegate
		{
			ApplyCommunityTheme();
			RenderArticle();
		};
		PostsList.ItemsSource = _posts;
		base.Closed += delegate
		{
			_closed = true;
			ShopPane.Stop();
			if (_instance == this)
			{
				_instance = null;
			}
			_lifetime.Cancel();
			_session.Cancel();
			_feedCancellation.Cancel();
			_readerCancellation.Cancel();
			_replyCancellation.Cancel();
			ArticleView.Close();
			_client.Dispose();
		};
	}

	private async void OnLoaded(object sender, RoutedEventArgs args)
	{
		if (!_initializing)
		{
			return;
		}
		RootGrid.Loaded -= OnLoaded;
		try
		{
			try
			{
				await _library.LoadAsync(_lifetime.Token);
			}
			catch (Exception ex) when (((ex is IOException || ex is JsonException) ? 1 : 0) != 0)
			{
				ShowStatus("Miyoushe_LibraryError".GetLocalized(), InfoBarSeverity.Warning);
			}
			if (!_closed)
			{
				AccountManager manager = App.GetService<AccountManager>();
				AccountEntry[] source = (from a in manager.GetAllAccounts()
					where a.ServerType == "cn"
					select a).ToArray();
				List<Choice> list = new List<Choice>
				{
					new Choice("", "Miyoushe_Guest".GetLocalized())
				};
				list.AddRange(source.Select((AccountEntry a) => new Choice(a.Id, string.IsNullOrWhiteSpace(a.Nickname) ? a.Stuid : a.Nickname)));
				AccountSelector.ItemsSource = list;
				AccountSelector.SelectedItem = list.FirstOrDefault((Choice a) => a.Id == manager.ActiveAccountId) ?? list[0];
				await SelectAccountAsync();
				UpdateShopAccount();
				(IReadOnlyList<CommunityGame>, IReadOnlyList<CommunityForum>) tuple = await _client.GetNavigationAsync(_session.Token);
				if (!_closed)
				{
					_forums = tuple.Item2;
					SetCommunityGames(tuple.Item1, 2);
					SetForums();
					_initializing = false;
					await NavigateAsync(CommunityFeed.Forum);
				}
			}
		}
		catch (OperationCanceledException)
		{
		}
		catch (Exception error)
		{
			_initializing = false;
			_changingSelectors = true;
			SetCommunityGames(new CommunityGame[3]
			{
				new CommunityGame(2, "MiyousheQr_Genshin".GetLocalized(), "ys"),
				new CommunityGame(6, "MiyousheQr_StarRail".GetLocalized(), "sr"),
				new CommunityGame(8, "MiyousheQr_Zzz".GetLocalized(), "zzz")
			}, 2);
			_changingSelectors = false;
			ReportError(error, () => ReloadNavigationAsync());
			UpdateRefreshButtonState();
		}
	}

	private async Task<bool> ReloadNavigationAsync()
	{
		bool completed = false;
		await RunAsync(async delegate(CancellationToken ct)
		{
			(IReadOnlyList<CommunityGame>, IReadOnlyList<CommunityForum>) tuple = await _client.GetNavigationAsync(ct);
			_changingSelectors = true;
			_forums = tuple.Item2;
			SetCommunityGames(tuple.Item1, _feed.GameId);
			SetForums();
			_changingSelectors = false;
			completed = await NavigateAsync(CommunityFeed.Forum);
		}, _session.Token);
		return completed;
	}

	private async Task SelectAccountAsync()
	{
		_session.Cancel();
		_feedCancellation.Cancel();
		_readerCancellation.Cancel();
		_session.Dispose();
		_session = CancellationTokenSource.CreateLinkedTokenSource(_lifetime.Token);
		CancellationToken ct = _session.Token;
		string text = (AccountSelector.SelectedItem as Choice)?.Id ?? "";
		_client.Dispose();
		_client = new MiyousheClient();
		_retry = null;
		_lastApiError = null;
		StatusBar.IsOpen = false;
		_pageHistory.Clear();
		_feedInitialized = false;
		_postInteractionUpdates.Clear();
		SetPageMode(post: false);
		_post = null;
		ReaderGrid.Visibility = Visibility.Collapsed;
		ReaderPlaceholder.Visibility = Visibility.Visible;
		if (ArticleView.CoreWebView2 != null)
		{
			SetArticleDocument("<html></html>");
		}
		if (text.Length == 0)
		{
			return;
		}
		try
		{
			AccountContext accountContext = await App.GetService<AccountIdentityService>().BuildAsync(text);
			ct.ThrowIfCancellationRequested();
			if (accountContext.ServerType == FufuLauncher.Models.MiHoYo.Identity.ServerType.Cn)
			{
				_client.Dispose();
				_client = new MiyousheClient(accountContext);
			}
		}
		catch (OperationCanceledException)
		{
			throw;
		}
		catch (Exception)
		{
			ct.ThrowIfCancellationRequested();
			_changingSelectors = true;
			AccountSelector.SelectedIndex = 0;
			_changingSelectors = false;
			ShowStatus("Miyoushe_IdentityError".GetLocalized(), InfoBarSeverity.Warning);
		}
	}

	private async void OnAccountChanged(object sender, SelectionChangedEventArgs e)
	{
		if (_initializing || _changingSelectors || _closed)
		{
			return;
		}
		UpdateShopAccount();
		try
		{
			await SelectAccountAsync();
			UpdateShopAccount();
			CommunityFeed kind = _feed.Kind;
			bool flag = (uint)(kind - 3) <= 1u;
			await NavigateAsync(flag ? _feed.Kind : CommunityFeed.Forum);
		}
		catch (OperationCanceledException)
		{
		}
	}

	private void SetForums()
	{
		CommunityForum[] source = _forums.Where((CommunityForum f) => f.GameId == GameId).ToArray();
		_selectedForumId = (source.FirstOrDefault((CommunityForum f) => f.Id == _selectedForumId) ?? source.FirstOrDefault())?.Id ?? 26;
		SetTabs(ForumTabs, source.Select((CommunityForum f) => (Id: f.Id, Name: f.Name)), _selectedForumId, "ForumTabs", OnForumChanged);
	}

	private async void OnGameChanged(object sender, SelectionChangedEventArgs e)
	{
		if (_changingSelectors)
		{
			return;
		}
		if (_shopOpen)
		{
			if (GameSelector.SelectedItem is MiyousheShopGame miyousheShopGame)
			{
				_shopGameKey = miyousheShopGame.Key;
				await ShopPane.SetGameAsync(miyousheShopGame.Key);
			}
		}
		else if (!_initializing && GameSelector.SelectedItem is CommunityGame communityGame)
		{
			_communityGame = communityGame;
			_changingSelectors = true;
			SetForums();
			_changingSelectors = false;
			await NavigateAsync((_feed.Kind == CommunityFeed.News) ? CommunityFeed.News : CommunityFeed.Forum);
		}
	}

	private async void OnForumChanged(object sender, RoutedEventArgs e)
	{
		if (!_initializing && !_changingSelectors && _feed.Kind == CommunityFeed.Forum)
		{
			_selectedForumId = (int)((RadioButton)sender).Tag;
			_feed = _feed with
			{
				ForumId = _selectedForumId
			};
			await LoadFeedAsync(reset: true);
		}
	}

	private async void OnSortChanged(object sender, RoutedEventArgs e)
	{
		if (!_initializing && !_changingSelectors)
		{
			_feed = _feed with
			{
				Sort = (int)((RadioButton)sender).Tag
			};
			await LoadFeedAsync(reset: true);
		}
	}

	private async void OnNavigate(object sender, RoutedEventArgs args)
	{
		CloseShop();
		await NavigateAsync(Enum.Parse<CommunityFeed>((string)((RadioButton)sender).Tag));
	}

	private async Task<bool> NavigateAsync(CommunityFeed kind, string target = "", string? title = null, int? gameId = null, int? sort = null, int? forum = null, bool remember = true, bool load = true)
	{
		PageState item = CapturePage();
		_changingSelectors = true;
		if (gameId.HasValue)
		{
			int relatedGame = gameId.GetValueOrDefault();
			CommunityGame communityGame = _communityGames.FirstOrDefault((CommunityGame g) => g.Id == relatedGame);
			if (communityGame != null)
			{
				_communityGame = communityGame;
				if (!_shopOpen)
				{
					GameSelector.SelectedItem = communityGame;
				}
				SetForums();
			}
		}
		SortChoice[] source = kind switch
		{
			CommunityFeed.News => new SortChoice[3]
			{
				new SortChoice(3, "Miyoushe_News".GetLocalized()),
				new SortChoice(1, "Miyoushe_Notices".GetLocalized()),
				new SortChoice(2, "Miyoushe_Events".GetLocalized())
			}, 
			CommunityFeed.Search => new SortChoice[2]
			{
				new SortChoice(1, "Miyoushe_Hot".GetLocalized()),
				new SortChoice(2, "Miyoushe_Latest".GetLocalized())
			}, 
			CommunityFeed.Topic => new SortChoice[3]
			{
				new SortChoice(0, "Miyoushe_Latest".GetLocalized()),
				new SortChoice(2, "Miyoushe_Hot".GetLocalized()),
				new SortChoice(1, "Miyoushe_Featured".GetLocalized())
			}, 
			CommunityFeed.Forum => new SortChoice[3]
			{
				new SortChoice(3, "Miyoushe_Hot".GetLocalized()),
				new SortChoice(2, "Miyoushe_Latest".GetLocalized()),
				new SortChoice(1, "Miyoushe_LatestReplies".GetLocalized())
			}, 
			_ => Array.Empty<SortChoice>(), 
		};
		int num = source.FirstOrDefault((SortChoice s) => s.Value == sort)?.Value ?? source.FirstOrDefault()?.Value ?? 3;
		if (forum.HasValue)
		{
			_selectedForumId = forum.Value;
			SetForums();
		}
		FeedRequest feedRequest = new FeedRequest(kind, GameId, target, num, _selectedForumId);
		ClearNavigationError();
		if (remember && _feedInitialized && (_isPostOpen || feedRequest != _feed))
		{
			_pageHistory.Push(item);
		}
		SetTabs(SortTabs, source.Select((SortChoice s) => (Value: s.Value, Label: s.Label)), num, "SortTabs", OnSortChanged);
		_feed = feedRequest;
		_feedInitialized = true;
		_readerCancellation.Cancel();
		_replyCancellation.Cancel();
		_post = null;
		SetPageMode(post: false);
		UpdateNavigationSelection();
		FeedTitle.Text = title ?? ("Miyoushe_" + kind).GetLocalized();
		FeedDescription.Text = "";
		FeedDescription.Visibility = Visibility.Collapsed;
		_changingSelectors = false;
		if (load)
		{
			return await LoadFeedAsync(reset: true);
		}
		_feedCancellation.Cancel();
		_feedCancellation.Dispose();
		_feedCancellation = CancellationTokenSource.CreateLinkedTokenSource(_session.Token);
		_feedLoading = false;
		FeedProgress.Visibility = Visibility.Collapsed;
		UpdateRefreshButtonState();
		return true;
	}

	private async Task<bool> LoadFeedAsync(bool reset)
	{
		if (_closed || (!reset && _feedLoading))
		{
			return false;
		}
		if (reset)
		{
			_feedCancellation.Cancel();
			_feedCancellation.Dispose();
			_feedCancellation = CancellationTokenSource.CreateLinkedTokenSource(_session.Token);
			_feedCursor = "";
			_posts.Clear();
			FindFeedScroll()?.ChangeView(null, 0.0, null, disableAnimation: true);
		}
		CancellationTokenSource source = _feedCancellation;
		FeedRequest feed = _feed;
		MiyousheClient client = _client;
		string cursor = _feedCursor;
		_feedLoading = true;
		FeedProgress.Visibility = Visibility.Visible;
		EmptyFeed.Visibility = Visibility.Collapsed;
		UpdateRefreshButtonState();
		MorePostsButton.Visibility = Visibility.Collapsed;
		bool completed = false;
		await RunAsync(async delegate(CancellationToken ct)
		{
			CommunityFeed kind = feed.Kind;
			if ((uint)(kind - 8) <= 1u)
			{
				foreach (CommunityPost item in (feed.Kind == CommunityFeed.Bookmarks) ? _library.Bookmarks : _library.History)
				{
					_posts.Add(ApplyPostInteractionState(item));
				}
			}
			else
			{
				CommunityPage<CommunityPost> communityPage = await client.GetFeedAsync(feed, cursor, ct);
				ct.ThrowIfCancellationRequested();
				foreach (CommunityPost post in communityPage.Items)
				{
					if (!_posts.Any((CommunityPost p) => p.Id == post.Id))
					{
						_posts.Add(MergePostFromServer(post));
					}
				}
				_feedCursor = communityPage.Cursor;
				MorePostsButton.Visibility = (communityPage.IsLast ? Visibility.Collapsed : Visibility.Visible);
				bool flag = reset;
				if (flag)
				{
					kind = feed.Kind;
					bool flag2 = (uint)(kind - 5) <= 2u;
					flag = flag2;
				}
				if (flag)
				{
					string text = await client.GetDescriptionAsync(feed, ct);
					ct.ThrowIfCancellationRequested();
					FeedDescription.Text = text;
					FeedDescription.Visibility = ((text.Length == 0) ? Visibility.Collapsed : Visibility.Visible);
				}
			}
			EmptyFeed.Visibility = ((_posts.Count != 0) ? Visibility.Collapsed : Visibility.Visible);
			completed = true;
		}, source.Token, () => LoadFeedAsync(reset));
		if (source == _feedCancellation && !_closed)
		{
			_feedLoading = false;
			FeedProgress.Visibility = Visibility.Collapsed;
			UpdateRefreshButtonState();
		}
		return completed && source == _feedCancellation && !source.IsCancellationRequested && !_closed;
	}

	private async void OnRefresh(object sender, RoutedEventArgs args)
	{
		await RefreshCurrentPageAsync();
	}

	private async void OnMorePosts(object sender, RoutedEventArgs args)
	{
		await LoadFeedAsync(reset: false);
	}

	private async void OnPostClicked(object sender, ItemClickEventArgs e)
	{
		await OpenPostAsync(((CommunityPost)e.ClickedItem).Id, ((CommunityPost)e.ClickedItem).GameId);
	}

	private void OnCoverFailed(object sender, ExceptionRoutedEventArgs args)
	{
		((Image)sender).Visibility = Visibility.Collapsed;
	}

	private async void OnSearch(AutoSuggestBox sender, AutoSuggestBoxQuerySubmittedEventArgs args)
	{
		string text = args.QueryText.Trim();
		if (text.Length != 0)
		{
			Uri uri;
			CommunityFeed kind;
			string id;
			if (text.Length > 200)
			{
				ShowStatus("Miyoushe_SearchTooLong".GetLocalized(), InfoBarSeverity.Warning);
			}
			else if (text.All(char.IsAsciiDigit))
			{
				await OpenPostAsync(text, GameId);
			}
			else if (!CommunityContent.TryWebUri(text, out uri) || !CommunityContent.TryInternalLink(uri, out kind, out id))
			{
				await NavigateAsync(CommunityFeed.Search, text, "Miyoushe_Search".GetLocalized() + " · " + text);
			}
			else
			{
				await OpenInternalAsync(kind, id);
			}
		}
	}

	private async Task<bool> OpenPostAsync(string id, int game, bool remember = true)
	{
		ClearNavigationError();
		if (remember && _feedInitialized)
		{
			if (_isPostOpen)
			{
				CommunityPost post = _post;
				if ((object)post == null || !(post.Id != id))
				{
					goto IL_00a3;
				}
			}
			_pageHistory.Push(CapturePage());
		}
		goto IL_00a3;
		IL_00a3:
		_feedCancellation.Cancel();
		_feedLoading = false;
		FeedProgress.Visibility = Visibility.Collapsed;
		_readerCancellation.Cancel();
		_readerCancellation.Dispose();
		_readerCancellation = CancellationTokenSource.CreateLinkedTokenSource(_session.Token);
		CancellationTokenSource source = _readerCancellation;
		MiyousheClient client = _client;
		_readerTarget = (id, game);
		_readerLoading = true;
		_post = null;
		_commentsLoaded = false;
		_replyLoading = false;
		RepliesPanel.Children.Clear();
		MoreRepliesButton.Visibility = Visibility.Collapsed;
		_replies.Clear();
		_hasMoreReplies = false;
		_commentActionRoot = "https://miyoushe-native.invalid/" + Guid.NewGuid().ToString("N") + "/";
		ReaderGrid.Visibility = Visibility.Collapsed;
		ReaderPlaceholder.Visibility = Visibility.Visible;
		SetPageMode(post: true);
		ApplyCommentLayout();
		ReaderProgress.Visibility = Visibility.Visible;
		bool completed = false;
		await RunAsync(async delegate(CancellationToken ct)
		{
			CommunityPost post2 = await client.GetPostAsync(id, game, ct);
			ct.ThrowIfCancellationRequested();
			post2 = MergePostFromServer(post2);
			_post = post2;
			ReaderGrid.Visibility = Visibility.Visible;
			ReaderPlaceholder.Visibility = Visibility.Collapsed;
			PostTitle.Text = post2.Title;
			AuthorButton.Content = post2.Author;
			AuthorButton.IsEnabled = post2.CanOpenAuthor;
			AuthorAvatar.Avatar = post2.Avatar;
			AuthorAvatar.Tag = post2;
			AuthorAvatar.IsEnabled = post2.CanOpenAuthor;
			AuthorAvatar.DisplayName = post2.Author;
			PostMeta.Text = post2.Published;
			MiyoushePostCounters.SetCounters(PostStats, post2.Counters);
			_replyLikeOverrides.Clear();
			UpdatePostInteractionState();
			RepliesTitle.Text = "Miyoushe_Comments".GetLocalized();
			BookmarkButton.IsChecked = _library.Contains(post2.Id);
			TopicLinks.Children.Clear();
			foreach (CommunityLink topic in post2.Topics.Take(3))
			{
				HyperlinkButton hyperlinkButton = new HyperlinkButton
				{
					Content = "#" + topic.Name,
					Padding = new Thickness(0.0),
					FontSize = 12.0
				};
				hyperlinkButton.Click += async delegate
				{
					await NavigateAsync(CommunityFeed.Topic, topic.Id, "#" + topic.Name, post2.GameId);
				};
				TopicLinks.Children.Add(hyperlinkButton);
			}
			if (post2.Collection != null)
			{
				CommunityLink collection = post2.Collection;
				HyperlinkButton hyperlinkButton2 = new HyperlinkButton
				{
					Content = "Miyoushe_Collection".GetLocalized(),
					Padding = new Thickness(0.0),
					FontSize = 12.0
				};
				hyperlinkButton2.Click += async delegate
				{
					await NavigateAsync(CommunityFeed.Collection, collection.Id, collection.Name, post2.GameId);
				};
				TopicLinks.Children.Add(hyperlinkButton2);
			}
			TopicLinks.Visibility = ((TopicLinks.Children.Count == 0) ? Visibility.Collapsed : Visibility.Visible);
			if (_webInitialization == null)
			{
				_webInitialization = InitializeArticleViewAsync();
			}
			await _webInitialization;
			ct.ThrowIfCancellationRequested();
			RenderArticle();
			try
			{
				await _library.VisitAsync(post2, ct);
			}
			catch (IOException)
			{
				ShowStatus("Miyoushe_LibraryError".GetLocalized(), InfoBarSeverity.Warning);
			}
			await LoadRepliesAsync(reset: true);
			completed = true;
		}, source.Token, () => OpenPostAsync(id, game, remember: false));
		if (source == _readerCancellation && !_closed)
		{
			_readerLoading = false;
			ReaderProgress.Visibility = Visibility.Collapsed;
			UpdateRefreshButtonState();
		}
		return completed && source == _readerCancellation && !source.IsCancellationRequested && !_closed;
	}

	private async Task InitializeArticleViewAsync()
	{
		try
		{
			await ArticleView.EnsureCoreWebView2Async();
			LocalWebPolicy.Attach(ArticleView.CoreWebView2);
			if (_closed)
			{
				return;
			}
			CoreWebView2 coreWebView = ArticleView.CoreWebView2;
			coreWebView.Settings.IsScriptEnabled = false;
			coreWebView.Settings.IsWebMessageEnabled = false;
			coreWebView.Settings.AreHostObjectsAllowed = false;
			coreWebView.Settings.AreDevToolsEnabled = false;
			coreWebView.Settings.AreDefaultScriptDialogsEnabled = false;
			coreWebView.Settings.IsStatusBarEnabled = false;
			coreWebView.NavigationStarting += async delegate(CoreWebView2 _, CoreWebView2NavigationStartingEventArgs e)
			{
				if (!(e.Uri == _articleDocumentUri) && (e.IsUserInitiated || !(e.Uri == "about:blank")))
				{
					e.Cancel = true;
					if (CommunityContent.TryWebUri(e.Uri, out Uri uri))
					{
						await OpenLinkAsync(uri);
					}
				}
			};
			coreWebView.NewWindowRequested += async delegate(CoreWebView2 _, CoreWebView2NewWindowRequestedEventArgs e)
			{
				e.Handled = true;
				if (CommunityContent.TryWebUri(e.Uri, out Uri uri))
				{
					await OpenLinkAsync(uri);
				}
			};
			coreWebView.PermissionRequested += delegate(CoreWebView2 _, CoreWebView2PermissionRequestedEventArgs e)
			{
				e.State = CoreWebView2PermissionState.Deny;
			};
			coreWebView.NavigationCompleted += async delegate(CoreWebView2 _, CoreWebView2NavigationCompletedEventArgs e)
			{
				if (e.IsSuccess)
				{
					await UpdateInlineCommentsAsync();
				}
			};
		}
		catch
		{
			_webInitialization = null;
			throw;
		}
	}

	private void RenderArticle()
	{
		if (!(_post == null) && !(ArticleView.CoreWebView2 == null) && !_closed)
		{
			SetArticleDocument(CommunityContent.Render(_post, RootGrid.ActualTheme == ElementTheme.Dark));
		}
	}

	private void ApplyCommunityTheme()
	{
		ResourceDictionary resourceDictionary = (ResourceDictionary)RootGrid.Resources.ThemeDictionaries[(RootGrid.ActualTheme == ElementTheme.Light) ? "Light" : "Default"];
		RootGrid.Background = (Brush)resourceDictionary["CommunityCanvasBrush"];
	}

	private void SetArticleDocument(string html)
	{
		_articleDocumentUri = CommunityContent.ToDocumentUri(html);
		ArticleView.CoreWebView2.Navigate(_articleDocumentUri);
	}

	private async Task OpenInternalAsync(CommunityFeed kind, string id)
	{
		switch (kind)
		{
		case CommunityFeed.Forum:
			await OpenPostAsync(id, GameId);
			break;
		case CommunityFeed.User:
		{
			CommunityReply communityReply = _replies.SelectMany((CommunityReply r) => new CommunityReply[1] { r }.Concat(r.Children)).FirstOrDefault((CommunityReply r) => r.AuthorId == id);
			await OpenAuthorProfileAsync(id, communityReply?.Author ?? ((_post?.AuthorId == id) ? _post.Author : ""), _post?.GameId ?? GameId);
			break;
		}
		default:
			await NavigateAsync(kind, id);
			break;
		}
	}

	private async Task OpenLinkAsync(Uri uri)
	{
		if (!(await HandleCommentActionAsync(uri)))
		{
			if (CommunityContent.TryInternalLink(uri, out CommunityFeed kind, out string id))
			{
				await OpenInternalAsync(kind, id);
			}
			else if ((_post?.Raw.Get("image_list").Items().Any((JsonElement i) => i.Text("url") == uri.AbsoluteUri) ?? false) || Regex.IsMatch(uri.AbsolutePath, "\\.(png|jpe?g|webp|gif)$", RegexOptions.IgnoreCase))
			{
				await ShowImageAsync(uri);
			}
			else
			{
				await Launcher.LaunchUriAsync(uri);
			}
		}
	}

	private async void OnAuthor(object sender, RoutedEventArgs args)
	{
		if (_post != null)
		{
			await OpenAuthorProfileAsync(_post.AuthorId, _post.Author, _post.GameId);
		}
	}

	private async void OnMyProfile(object sender, RoutedEventArgs args)
	{
		CloseShop();
		if (_client.AccountUid.Length == 0)
		{
			UpdateNavigationSelection();
			ShowStatus("Miyoushe_LoginHint".GetLocalized(), InfoBarSeverity.Warning);
		}
		else
		{
			await NavigateAsync(CommunityFeed.User, _client.AccountUid, "Miyoushe_MyProfile".GetLocalized());
		}
	}

	private async void OnBookmark(object sender, RoutedEventArgs args)
	{
		if (_post == null)
		{
			return;
		}
		await RunAsync(async delegate(CancellationToken ct)
		{
			await _library.ToggleAsync(_post, ct);
			BookmarkButton.IsChecked = _library.Contains(_post.Id);
			if (_feed.Kind == CommunityFeed.Bookmarks)
			{
				await LoadFeedAsync(reset: true);
			}
		}, _readerCancellation.Token);
	}

	private void OnCopyLink(object sender, RoutedEventArgs args)
	{
		if (!(_post == null))
		{
			DataPackage dataPackage = new DataPackage();
			dataPackage.SetText(OriginalUri.AbsoluteUri);
			Clipboard.SetContent(dataPackage);
			ShowStatus("Miyoushe_LinkCopied".GetLocalized(), InfoBarSeverity.Success);
		}
	}

	private async void OnOriginal(object sender, RoutedEventArgs args)
	{
		if (_post != null)
		{
			await Launcher.LaunchUriAsync(OriginalUri);
		}
	}

	private async Task RunAsync(Func<CancellationToken, Task> operation, CancellationToken ct, Func<Task>? retry = null)
	{
		try
		{
			ct.ThrowIfCancellationRequested();
			await operation(ct);
		}
		catch (OperationCanceledException) when (ct.IsCancellationRequested)
		{
		}
		catch (Exception error)
		{
			if (!ct.IsCancellationRequested && !_closed)
			{
				ReportError(error, retry ?? ((Func<Task>)(() => RunAsync(operation, ct))));
			}
		}
	}

	private void ReportError(Exception error, Func<Task>? retry)
	{
		_retry = retry;
		_lastApiError = error as CommunityApiException;
		string text = ((error is OperationCanceledException) ? "Miyoushe_Timeout".GetLocalized() : error.Message);
		CommunityApiException? lastApiError = _lastApiError;
		if (lastApiError != null && lastApiError.NeedsVerification)
		{
			text = "Miyoushe_RiskHint".GetLocalized();
		}
		CommunityApiException? lastApiError2 = _lastApiError;
		if (lastApiError2 != null && lastApiError2.LoginExpired)
		{
			text = "Miyoushe_LoginHint".GetLocalized();
		}
		ShowStatus((text.Length > 400) ? text.Substring(0, 400) : text, InfoBarSeverity.Warning);
		StatusAction.Content = (_client.NeedsVerification ? "Miyoushe_Verify" : "Miyoushe_Retry").GetLocalized();
		StatusAction.Visibility = ((retry == null) ? Visibility.Collapsed : Visibility.Visible);
	}

	private void ClearNavigationError()
	{
		_retry = null;
		_lastApiError = null;
		StatusAction.Visibility = Visibility.Collapsed;
		if (!_client.NeedsVerification)
		{
			StatusBar.IsOpen = false;
		}
	}

	private void ShowStatus(string message, InfoBarSeverity severity)
	{
		if (!_closed)
		{
			StatusBar.Message = message;
			StatusBar.Severity = severity;
			StatusBar.IsOpen = true;
			StatusAction.Visibility = Visibility.Collapsed;
		}
	}

	private void OnStatusClosed(InfoBar sender, InfoBarClosedEventArgs args)
	{
	}

	private async void OnStatusAction(object sender, RoutedEventArgs args)
	{
		if (_verifying || _retry == null)
		{
			return;
		}
		Func<Task> retry = _retry;
		MiyousheClient client = _client;
		CancellationToken ct = _session.Token;
		if (client.NeedsVerification)
		{
			_verifying = true;
			StatusAction.IsEnabled = false;
			try
			{
				await client.VerifyAsync(MiyousheVerificationWindow.ShowAsync, ct);
				ct.ThrowIfCancellationRequested();
				StatusBar.IsOpen = false;
				await retry();
				return;
			}
			catch (OperationCanceledException)
			{
				if (!ct.IsCancellationRequested)
				{
					ShowStatus("Miyoushe_VerifyCancelled".GetLocalized(), InfoBarSeverity.Informational);
					StatusAction.Content = "Miyoushe_Verify".GetLocalized();
					StatusAction.Visibility = Visibility.Visible;
				}
				return;
			}
			catch (Exception error)
			{
				if (!ct.IsCancellationRequested)
				{
					ReportError(error, retry);
				}
				return;
			}
			finally
			{
				_verifying = false;
				if (!_closed)
				{
					StatusAction.IsEnabled = true;
				}
			}
		}
		StatusBar.IsOpen = false;
		await retry();
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///Views/Windows/MiyousheWindow.xaml");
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
		case 16:
			target.As<KeyboardAccelerator>().Invoked += OnBackAccelerator;
			break;
		case 17:
			target.As<KeyboardAccelerator>().Invoked += OnBackAccelerator;
			break;
		case 18:
			target.As<KeyboardAccelerator>().Invoked += OnBackAccelerator;
			break;
		case 19:
			target.As<KeyboardAccelerator>().Invoked += OnRefreshAccelerator;
			break;
		case 20:
			AppTitleBar = target.As<Grid>();
			break;
		case 21:
			CommunityContentPane = target.As<Grid>();
			break;
		case 22:
			ShopPane = target.As<MiyousheShopView>();
			break;
		case 23:
			StatusBar = target.As<InfoBar>();
			StatusBar.Closed += OnStatusClosed;
			break;
		case 24:
			FeedPane = target.As<Grid>();
			break;
		case 25:
			ReaderPane = target.As<Border>();
			break;
		case 26:
			ReaderPlaceholder = target.As<ProgressRing>();
			break;
		case 27:
			ReaderGrid = target.As<Grid>();
			break;
		case 28:
			ReaderProgress = target.As<ProgressBar>();
			break;
		case 29:
			ReaderBodyGrid = target.As<Grid>();
			break;
		case 30:
			CommentsColumn = target.As<ColumnDefinition>();
			break;
		case 31:
			ArticleView = target.As<WebView2>();
			break;
		case 32:
			CommentsView = target.As<Border>();
			break;
		case 33:
			RepliesProgress = target.As<ProgressBar>();
			break;
		case 34:
			RepliesScroll = target.As<ScrollViewer>();
			break;
		case 35:
			RepliesPanel = target.As<StackPanel>();
			break;
		case 36:
			MoreRepliesButton = target.As<Button>();
			MoreRepliesButton.Click += OnMoreReplies;
			break;
		case 37:
			RepliesTitle = target.As<TextBlock>();
			break;
		case 38:
			OnlyAuthor = target.As<ToggleButton>();
			OnlyAuthor.Click += OnReplyFilterChanged;
			break;
		case 39:
			ReplySortSelector = target.As<ComboBox>();
			ReplySortSelector.SelectionChanged += OnReplySortChanged;
			break;
		case 40:
			PostTitle = target.As<TextBlock>();
			break;
		case 41:
			AuthorAvatar = target.As<MiyousheAvatar>();
			AuthorAvatar.Click += OnPostAuthorAvatar;
			break;
		case 42:
			TopicLinks = target.As<MiyousheWrapPanel>();
			break;
		case 43:
			AuthorButton = target.As<HyperlinkButton>();
			AuthorButton.Click += OnAuthor;
			break;
		case 44:
			PostMeta = target.As<TextBlock>();
			break;
		case 45:
			PostStats = target.As<MiyoushePostCounters>();
			break;
		case 46:
			PostLikeButton = target.As<ToggleButton>();
			PostLikeButton.Click += OnPostLike;
			break;
		case 47:
			PostCommentButton = target.As<Button>();
			PostCommentButton.Click += OnPublishComment;
			break;
		case 48:
			BookmarkButton = target.As<ToggleButton>();
			BookmarkButton.Click += OnBookmark;
			break;
		case 49:
			target.As<Button>().Click += OnCopyLink;
			break;
		case 50:
			target.As<Button>().Click += OnOriginal;
			break;
		case 51:
			DockCommentsButton = target.As<ToggleButton>();
			DockCommentsButton.Click += OnCommentsLayoutChanged;
			break;
		case 52:
			PostLikeLabel = target.As<TextBlock>();
			break;
		case 53:
			FeedDescription = target.As<TextBlock>();
			break;
		case 54:
			FeedProgress = target.As<ProgressBar>();
			break;
		case 55:
			PostsList = target.As<ListView>();
			PostsList.ItemClick += OnPostClicked;
			break;
		case 56:
			EmptyFeed = target.As<TextBlock>();
			break;
		case 57:
			MorePostsButton = target.As<Button>();
			MorePostsButton.Click += OnMorePosts;
			break;
		case 63:
		{
			MiyoushePostCounters miyoushePostCounters = target.As<MiyoushePostCounters>();
			miyoushePostCounters.LikeRequested += OnFeedPostLike;
			miyoushePostCounters.CommentRequested += OnFeedPostComment;
			break;
		}
		case 64:
			target.As<Image>().ImageFailed += OnCoverFailed;
			break;
		case 65:
			target.As<MiyousheAvatar>().Click += OnPostAuthorAvatar;
			break;
		case 67:
			StatusAction = target.As<Button>();
			StatusAction.Click += OnStatusAction;
			break;
		case 68:
			FeedBackButton = target.As<Button>();
			FeedBackButton.Click += OnFeedBack;
			break;
		case 69:
			RefreshButton = target.As<Button>();
			RefreshButton.Click += OnRefresh;
			break;
		case 70:
			SearchBox = target.As<AutoSuggestBox>();
			SearchBox.QuerySubmitted += OnSearch;
			break;
		case 71:
			RefreshIcon = target.As<FontIcon>();
			break;
		case 72:
			RefreshSpinner = target.As<ProgressRing>();
			break;
		case 73:
			SortTabs = target.As<MiyousheWrapPanel>();
			break;
		case 74:
			FeedTitle = target.As<TextBlock>();
			break;
		case 75:
			ForumTabs = target.As<MiyousheWrapPanel>();
			break;
		case 76:
			GameSelector = target.As<ComboBox>();
			GameSelector.SelectionChanged += OnGameChanged;
			break;
		case 77:
			AccountSelector = target.As<ComboBox>();
			AccountSelector.SelectionChanged += OnAccountChanged;
			break;
		case 78:
			NavigationButtons = target.As<StackPanel>();
			break;
		case 79:
			HomeNavigation = target.As<RadioButton>();
			HomeNavigation.Click += OnNavigate;
			break;
		case 80:
			target.As<RadioButton>().Click += OnNavigate;
			break;
		case 81:
			target.As<RadioButton>().Click += OnNavigate;
			break;
		case 82:
			target.As<RadioButton>().Click += OnNavigate;
			break;
		case 83:
			ShopNavigation = target.As<RadioButton>();
			ShopNavigation.Click += OnOpenShop;
			break;
		case 84:
			target.As<RadioButton>().Click += OnNavigate;
			break;
		case 85:
			target.As<RadioButton>().Click += OnNavigate;
			break;
		case 86:
			ProfileNavigation = target.As<RadioButton>();
			ProfileNavigation.Click += OnMyProfile;
			break;
		}
		_contentLoaded = true;
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public IComponentConnector GetBindingConnector(int connectionId, object target)
	{
		IComponentConnector result = null;
		if (connectionId == 59)
		{
			Border border = (Border)target;
			MiyousheWindow_obj59_Bindings miyousheWindow_obj59_Bindings = new MiyousheWindow_obj59_Bindings();
			result = miyousheWindow_obj59_Bindings;
			miyousheWindow_obj59_Bindings.SetDataRoot(border.DataContext);
			border.DataContextChanged += miyousheWindow_obj59_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(border, miyousheWindow_obj59_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(border, miyousheWindow_obj59_Bindings);
		}
		return result;
	}
}
