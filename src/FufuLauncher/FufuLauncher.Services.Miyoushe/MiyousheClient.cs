using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using FufuLauncher.Helpers;
using FufuLauncher.Models.MiHoYo.Identity;
using FufuLauncher.Models.Miyoushe;
using WinRT;
using WinRT.FufuLauncherVtableClasses;

namespace FufuLauncher.Services.Miyoushe;

[WinRTRuntimeClassName("Windows.Foundation.IClosable")]
[WinRTExposedType(typeof(FufuLauncher_Services_Miyoushe_MiyousheClientWinRTTypeDetails))]
public sealed class MiyousheClient : IDisposable
{
	private enum Profile
	{
		Web,
		WebSign,
		X4,
		X4Sign,
		K2Sign,
		K2
	}

	private const string BaseUrl = "https://bbs-api.miyoushe.com/";

	private const string Version = "2.115.0";

	private const string K2Salt = "09d39d16528ca0e4900a39ecc07d5062";

	private const string X4Salt = "xV8v4Qu54lUKrEYFZkJhB8cuOh9Asafs";

	private const string WebSalt = "r3KppdID2yT6ht6P7MxzQykauJj0Cmtg";

	private const string WebVersion = "2.102.0";

	private static readonly SemaphoreSlim RequestGate = new SemaphoreSlim(1, 1);

	private static DateTimeOffset _lastRequest;

	private readonly HttpClient _http;

	private readonly AccountContext? _context;

	private CommunityApiException? _blocked;

	private DateTimeOffset _cooldown;

	private Profile _blockedProfile;

	private string? _challenge;

	private string? _aigis;

	private string _currentRequestKey = "";

	private string _verificationRequestKey = "";

	private string[] LTokenCookies => LTokens(_context?.Cookies, AccountUid);

	private string[] CookieTokenCookies => CookieTokens(_context?.Cookies, AccountUid);

	public bool IsAuthenticated
	{
		get
		{
			if (_context != null)
			{
				return BuildCookies(ltokenOnly: false).Length > 0;
			}
			return false;
		}
	}

	public bool NeedsVerification => _blocked?.NeedsVerification ?? false;

	public string AccountUid
	{
		get
		{
			if (!(_context == null))
			{
				if (_context.Stuid.Length <= 0)
				{
					return FirstCookie("account_id_v2", "ltuid_v2", "account_id", "ltuid", "stuid");
				}
				return _context.Stuid;
			}
			return "";
		}
	}

	private static string[] LTokens(IReadOnlyDictionary<string, string>? cookies, string uid)
	{
		return CredentialCookies(cookies, uid, "ltoken", "ltuid", "ltoken_v2", "ltuid_v2", "ltmid_v2");
	}

	private static string[] CookieTokens(IReadOnlyDictionary<string, string>? cookies, string uid)
	{
		return CredentialCookies(cookies, uid, "cookie_token", "account_id", "cookie_token_v2", "account_id_v2", "account_mid_v2");
	}

	internal static string BuildShopCookies(IReadOnlyDictionary<string, string> cookies, string uid)
	{
		return string.Join("; ", CookieTokens(cookies, uid).Concat(LTokens(cookies, uid)));
	}

	private static string[] CredentialCookies(IReadOnlyDictionary<string, string>? cookies, string accountUid, string tokenV1, string uidV1, string tokenV2, string uidV2, string midV2)
	{
		if (cookies == null || accountUid.Length == 0)
		{
			return Array.Empty<string>();
		}
		string text = Cookie(tokenV2);
		string text2 = Cookie(uidV2);
		string text3 = Cookie(midV2);
		if (text.Length > 0 && text3.Length > 0 && text2 == accountUid)
		{
			return new string[3]
			{
				tokenV2 + "=" + text,
				uidV2 + "=" + text2,
				midV2 + "=" + text3
			};
		}
		text = Cookie(tokenV1);
		text2 = Cookie(uidV1);
		if (text.Length > 0 && text2 == accountUid)
		{
			return new string[2]
			{
				tokenV1 + "=" + text,
				uidV1 + "=" + text2
			};
		}
		return Array.Empty<string>();
		string Cookie(string key)
		{
			return cookies.GetValueOrDefault(key) ?? "";
		}
	}

	private string BuildCookies(bool ltokenOnly)
	{
		IEnumerable<string> values;
		if (!ltokenOnly)
		{
			values = CookieTokenCookies.Concat(LTokenCookies);
		}
		else
		{
			IEnumerable<string> lTokenCookies = LTokenCookies;
			values = lTokenCookies;
		}
		return string.Join("; ", values);
	}

	public MiyousheClient(AccountContext? context = null, HttpMessageHandler? handler = null)
	{
		if (context != null && (context.ServerType != ServerType.Cn || string.IsNullOrEmpty(context.Device.BbsDeviceId) || string.IsNullOrEmpty(context.Device.DeviceFp)))
		{
			throw new InvalidOperationException("Miyoushe_DeviceIdentityIncomplete".GetLocalized());
		}
		_context = context;
		_http = new HttpClient(handler ?? new HttpClientHandler
		{
			AllowAutoRedirect = false,
			UseCookies = false,
			AutomaticDecompression = DecompressionMethods.All
		})
		{
			Timeout = TimeSpan.FromSeconds(25.0)
		};
	}

	public async Task<(IReadOnlyList<CommunityGame> Games, IReadOnlyList<CommunityForum> Forums)> GetNavigationAsync(CancellationToken ct)
	{
		JsonElement games = await SendAsync("apihub/wapi/getGameList", new Dictionary<string, string>(), Profile.Web, ct);
		JsonElement element = await SendAsync("apihub/wapi/getAllGamesForums", new Dictionary<string, string>(), Profile.Web, ct);
		return (Games: (from g in games.Get("list").Items()
			select new CommunityGame((int)g.Number("id"), g.Text("name"), g.Text("en_name"))).ToArray(), Forums: (from f in element.Get("list").Items().SelectMany((JsonElement g) => g.Get("forums").Items())
			where f.Number("visible") == 1
			select new CommunityForum((int)f.Number("id"), (int)f.Number("game_id"), f.Text("name"))).ToArray());
	}

	public async Task<CommunityPage<CommunityPost>> GetFeedAsync(FeedRequest feed, string cursor, CancellationToken ct)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>
		{
			["gids"] = feed.GameId.ToString(),
			["size"] = "20"
		};
		Profile profile = Profile.Web;
		string endpoint;
		switch (feed.Kind)
		{
		case CommunityFeed.Forum:
			endpoint = ((feed.Sort == 3) ? "painter/wapi/getHotForumPostList" : "painter/wapi/getRecentForumPostList");
			dictionary = new Dictionary<string, string>
			{
				["forum_id"] = feed.ForumId.ToString(),
				["gids"] = feed.GameId.ToString(),
				["is_good"] = "false",
				["page_size"] = "20",
				["last_id"] = cursor
			};
			if (feed.Sort != 3)
			{
				dictionary["sort_type"] = feed.Sort.ToString();
			}
			profile = ((!(_context == null)) ? Profile.X4 : Profile.Web);
			break;
		case CommunityFeed.News:
			endpoint = "painter/wapi/getNewsList";
			dictionary = new Dictionary<string, string>
			{
				["gids"] = feed.GameId.ToString(),
				["type"] = feed.Sort.ToString(),
				["page_size"] = "20",
				["last_id"] = ((cursor.Length == 0) ? "0" : cursor)
			};
			break;
		case CommunityFeed.Search:
			endpoint = "post/wapi/searchPosts";
			dictionary["keyword"] = feed.Target;
			dictionary["last_id"] = cursor;
			dictionary["order_type"] = feed.Sort.ToString();
			break;
		case CommunityFeed.Following:
			RequireLogin("ltoken", "ltoken_v2");
			endpoint = "painter/wapi/timeline/list";
			dictionary["gids"] = "0";
			if (cursor.Length > 0)
			{
				dictionary["offset"] = cursor;
			}
			profile = Profile.X4Sign;
			break;
		case CommunityFeed.Favorites:
			RequireLogin("cookie_token", "cookie_token_v2");
			endpoint = "post/wapi/userFavouritePost";
			dictionary = new Dictionary<string, string>
			{
				["uid"] = AccountUid,
				["size"] = "20",
				["offset"] = cursor
			};
			profile = Profile.X4;
			break;
		case CommunityFeed.User:
			endpoint = "post/wapi/userPost";
			dictionary["uid"] = feed.Target;
			if (cursor.Length > 0)
			{
				dictionary["offset"] = cursor;
			}
			break;
		case CommunityFeed.Topic:
			endpoint = "post/wapi/getTopicPostList";
			dictionary = new Dictionary<string, string>
			{
				["gids"] = feed.GameId.ToString(),
				["game_id"] = feed.GameId.ToString(),
				["topic_id"] = feed.Target,
				["list_type"] = feed.Sort.ToString(),
				["last_id"] = cursor,
				["page_size"] = "20"
			};
			break;
		case CommunityFeed.Collection:
			endpoint = "post/wapi/getPostFullInCollection";
			dictionary = new Dictionary<string, string> { ["collection_id"] = feed.Target };
			break;
		default:
			throw new ArgumentOutOfRangeException("feed");
		}
		JsonElement element = await SendAsync(endpoint, dictionary, profile, ct, null, verificationRequest: false, feed.Kind == CommunityFeed.Following);
		JsonElement element2 = element.Get("list");
		if (element2.ValueKind != JsonValueKind.Array)
		{
			element2 = element.Get("posts");
		}
		CommunityPost[] array = (from p in element2.Items()
			select CommunityPost.Parse(p, feed.GameId) into p
			where p.Id.Length > 0
			select p).ToArray();
		string text = element.Text("next_offset");
		if (text.Length == 0)
		{
			text = element.Text("last_id");
		}
		return new CommunityPage<CommunityPost>(array, text, feed.Kind == CommunityFeed.Collection || element.Flag("is_last") || array.Length == 0 || text.Length == 0 || text == cursor);
	}

	public async Task<CommunityPost> GetPostAsync(string id, int gameId, CancellationToken ct)
	{
		ValidateId(id);
		CommunityPost communityPost = CommunityPost.Parse((await SendAsync("post/wapi/getPostFull", new Dictionary<string, string>
		{
			["post_id"] = id,
			["read"] = "1"
		}, (!(_context == null)) ? Profile.K2Sign : Profile.Web, ct)).Get("post"), gameId);
		if (communityPost.Id.Length == 0)
		{
			throw new CommunityApiException("Miyoushe_PostUnavailable".GetLocalized());
		}
		return communityPost;
	}

	public async Task<CommunityPage<CommunityReply>> GetRepliesAsync(CommunityPost post, string cursor, int order, bool onlyAuthor, CancellationToken ct, string? floor = null)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>
		{
			["post_id"] = post.Id,
			["gids"] = post.GameId.ToString(),
			["size"] = "20",
			["last_id"] = cursor
		};
		if (floor != null)
		{
			dictionary["floor_id"] = floor;
		}
		else
		{
			dictionary["is_hot"] = ((order == 0 && !onlyAuthor) ? "true" : "false");
			if (order > 0 || onlyAuthor)
			{
				dictionary["order_type"] = (onlyAuthor ? 1 : order).ToString();
			}
			if (onlyAuthor)
			{
				dictionary["only_master"] = "true";
			}
		}
		JsonElement element = await SendAsync((floor == null) ? "post/wapi/getPostReplies" : "post/wapi/getSubReplies", dictionary, (!(_context == null)) ? Profile.X4Sign : Profile.Web, ct);
		CommunityReply[] array = element.Get("list").Items().Select(CommunityReply.Parse)
			.ToArray();
		string text = element.Text("last_id");
		return new CommunityPage<CommunityReply>(array, text, element.Flag("is_last") || array.Length == 0 || text.Length == 0 || text == cursor);
	}

	public async Task<string> GetDescriptionAsync(FeedRequest feed, CancellationToken ct)
	{
		string text = feed.Kind switch
		{
			CommunityFeed.User => "user/wapi/getUserFullInfo", 
			CommunityFeed.Topic => "topic/wapi/getTopicFullInfo", 
			CommunityFeed.Collection => "collection/wapi/collection/detail", 
			_ => "", 
		};
		if (text.Length == 0)
		{
			return "";
		}
		Dictionary<string, string> query = new Dictionary<string, string>
		{
			["gids"] = feed.GameId.ToString(),
			[(feed.Kind == CommunityFeed.User) ? "uid" : "id"] = feed.Target
		};
		JsonElement jsonElement = await SendAsync(text, query, (feed.Kind != CommunityFeed.Topic && !(_context == null)) ? Profile.X4Sign : Profile.Web, ct);
		JsonElement element = feed.Kind switch
		{
			CommunityFeed.User => jsonElement.Get("user_info"), 
			CommunityFeed.Topic => jsonElement.Get("topic"), 
			_ => jsonElement.Get("collection_info"), 
		};
		if (element.ValueKind != JsonValueKind.Object)
		{
			element = jsonElement;
		}
		return string.Join("\n", new string[6]
		{
			element.Text("nickname"),
			element.Text("name"),
			element.Text("title"),
			element.Text("introduce"),
			element.Text("desc"),
			element.Text("description")
		}.Where((string s) => s.Length > 0));
	}

	public async Task VerifyAsync(Func<JsonElement, string?, CancellationToken, Task<JsonElement?>> showCaptcha, CancellationToken ct)
	{
		CommunityApiException ex = _blocked ?? throw new InvalidOperationException("Miyoushe_NoPendingVerify".GetLocalized());
		if (!ex.NeedsVerification)
		{
			throw ex;
		}
		string aigis = ex.Aigis;
		if (aigis != null && aigis.Length > 0)
		{
			MiyousheAigisChallenge challenge = MiyousheAigisChallenge.Parse(aigis);
			if (challenge == null)
			{
				throw new CommunityApiException("Miyoushe_VerifyParamsIncomplete".GetLocalized());
			}
			JsonElement result = (await showCaptcha(challenge.Parameters, challenge.SessionId, ct)) ?? throw new OperationCanceledException(ct);
			_aigis = challenge.CreateProof(result);
		}
		else
		{
			Profile profile;
			switch (_blockedProfile)
			{
			case Profile.WebSign:
				profile = Profile.WebSign;
				break;
			case Profile.K2Sign:
			case Profile.K2:
				profile = Profile.K2Sign;
				break;
			default:
				profile = Profile.X4Sign;
				break;
			}
			Profile profile2 = profile;
			JsonElement jsonElement = await SendAsync("misc/api/createVerification", new Dictionary<string, string> { ["is_high"] = "true" }, profile2, ct, null, verificationRequest: true);
			if (jsonElement.Text("gt").Length == 0)
			{
				throw new CommunityApiException("Miyoushe_VerifyNoCaptchaProvided".GetLocalized());
			}
			JsonElement jsonElement2 = (await showCaptcha(jsonElement, null, ct)) ?? throw new OperationCanceledException(ct);
			Dictionary<string, string> query = new Dictionary<string, string>();
			_challenge = (await SendAsync("misc/api/verifyVerification", query, profile2 switch
			{
				Profile.WebSign => Profile.WebSign, 
				Profile.K2Sign => Profile.K2, 
				_ => Profile.X4, 
			}, ct, jsonElement2.GetRawText(), verificationRequest: true)).Text("challenge");
			if (_challenge.Length == 0)
			{
				throw new CommunityApiException("Miyoushe_VerifyFailedRetry".GetLocalized());
			}
		}
		_blocked = null;
	}

	private async Task<JsonElement> SendAsync(string endpoint, Dictionary<string, string> query, Profile profile, CancellationToken ct, string? body = null, bool verificationRequest = false, bool ltokenOnly = false, bool submission = false)
	{
		if (!verificationRequest && _blocked != null)
		{
			throw _blocked;
		}
		if (_cooldown > DateTimeOffset.UtcNow)
		{
			throw new CommunityApiException(string.Format("Miyoushe_RateLimitedWait_Format".GetLocalized(), Math.Ceiling((_cooldown - DateTimeOffset.UtcNow).TotalSeconds)), 429);
		}
		using (CancellationTokenSource deadline = CancellationTokenSource.CreateLinkedTokenSource(ct))
		{
			deadline.CancelAfter(TimeSpan.FromSeconds(25.0));
			ct = deadline.Token;
			await RequestGate.WaitAsync(ct);
			bool sent = false;
			try
			{
				TimeSpan timeSpan = TimeSpan.FromMilliseconds(650.0) - (DateTimeOffset.UtcNow - _lastRequest);
				if (timeSpan > TimeSpan.Zero)
				{
					await Task.Delay(timeSpan, ct);
				}
				ct.ThrowIfCancellationRequested();
				if (!verificationRequest && _blocked != null)
				{
					throw _blocked;
				}
				_lastRequest = DateTimeOffset.UtcNow;
				string text = endpoint + "|" + string.Join("&", from p in query.OrderBy<KeyValuePair<string, string>, string>((KeyValuePair<string, string> p) => p.Key, StringComparer.Ordinal)
					select p.Key + "=" + p.Value) + "|" + body;
				if (!verificationRequest)
				{
					_currentRequestKey = text;
				}
				using (HttpRequestMessage request = new HttpRequestMessage((body == null) ? HttpMethod.Get : HttpMethod.Post, "https://bbs-api.miyoushe.com/" + endpoint + ((query.Count == 0) ? "" : ("?" + string.Join("&", from p in query.OrderBy<KeyValuePair<string, string>, string>((KeyValuePair<string, string> p) => p.Key, StringComparer.Ordinal)
					select Uri.EscapeDataString(p.Key) + "=" + Uri.EscapeDataString(p.Value))))))
				{
					request.Headers.Referrer = new Uri("https://bbs.mihoyo.com/");
					request.Headers.TryAddWithoutValidation("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) FufuLauncher/1.7");
					if (profile != Profile.Web)
					{
						if (profile == Profile.WebSign)
						{
							request.Headers.Referrer = new Uri("https://www.miyoushe.com/");
							request.Headers.TryAddWithoutValidation("Origin", "https://www.miyoushe.com");
							request.Headers.TryAddWithoutValidation("x-rpc-app_version", "2.102.0");
							request.Headers.TryAddWithoutValidation("x-rpc-client_type", "4");
							request.Headers.TryAddWithoutValidation("DS", CreateDs("r3KppdID2yT6ht6P7MxzQykauJj0Cmtg", ds1: true, query, body ?? ""));
						}
						else
						{
							request.Headers.Remove("User-Agent");
							request.Headers.TryAddWithoutValidation("User-Agent", (_context == null) ? "Mozilla/5.0 (Linux; Android 12) Mobile miHoYoBBS/2.115.0" : Regex.Replace(_context.UserAgent.Mobile, "miHoYoBBS/[\\d.]+", "miHoYoBBS/2.115.0"));
							request.Headers.TryAddWithoutValidation("x-rpc-app_version", "2.115.0");
							HttpRequestHeaders headers = request.Headers;
							Profile profile2 = profile;
							bool flag = (uint)(profile2 - 4) <= 1u;
							headers.TryAddWithoutValidation("x-rpc-client_type", flag ? "2" : "5");
							request.Headers.TryAddWithoutValidation("x-requested-with", "com.mihoyo.hyperion");
							headers = request.Headers;
							profile2 = profile;
							flag = (uint)(profile2 - 4) <= 1u;
							string salt = (flag ? "09d39d16528ca0e4900a39ecc07d5062" : "xV8v4Qu54lUKrEYFZkJhB8cuOh9Asafs");
							profile2 = profile;
							bool ds = (uint)(profile2 - 3) <= 1u;
							headers.TryAddWithoutValidation("DS", CreateDs(salt, ds, query, body ?? ""));
						}
						if (_context != null)
						{
							request.Headers.TryAddWithoutValidation("x-rpc-device_id", _context.Device.BbsDeviceId);
							request.Headers.TryAddWithoutValidation("x-rpc-device_fp", _context.Device.DeviceFp);
							request.Headers.TryAddWithoutValidation("Cookie", BuildCookies(ltokenOnly));
						}
					}
					if (!verificationRequest && text == _verificationRequestKey)
					{
						if (_challenge != null)
						{
							request.Headers.TryAddWithoutValidation("x-rpc-challenge", _challenge);
						}
						if (_aigis != null)
						{
							request.Headers.TryAddWithoutValidation("x-rpc-aigis", _aigis);
						}
						_challenge = (_aigis = null);
					}
					if (body != null)
					{
						request.Content = new StringContent(body, Encoding.UTF8, "application/json");
					}
					sent = true;
					using HttpResponseMessage response = await _http.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, ct);
					IEnumerable<string> values;
					string text2 = (response.Headers.TryGetValues("x-rpc-aigis", out values) ? values.FirstOrDefault() : null);
					if (response.StatusCode == HttpStatusCode.TooManyRequests)
					{
						TimeSpan timeSpan2 = response.Headers.RetryAfter?.Delta ?? (response.Headers.RetryAfter?.Date - DateTimeOffset.UtcNow) ?? TimeSpan.FromSeconds(30.0);
						_cooldown = DateTimeOffset.UtcNow + TimeSpan.FromSeconds(Math.Clamp(timeSpan2.TotalSeconds, 1.0, 300.0));
						throw new CommunityApiException("Miyoushe_RateLimitedManual".GetLocalized(), 429);
					}
					bool ds = text2 != null;
					if (!ds)
					{
						HttpStatusCode statusCode = response.StatusCode;
						bool flag = ((statusCode == HttpStatusCode.Forbidden || statusCode == HttpStatusCode.PreconditionFailed) ? true : false);
						ds = flag;
					}
					if (ds)
					{
						throw Block(new CommunityApiException("Miyoushe_SecurityVerifyRequired".GetLocalized(), (int)response.StatusCode, verification: true, loginExpired: false, text2), profile, verificationRequest);
					}
					response.EnsureSuccessStatusCode();
					if (response.Content.Headers.ContentLength > 8388608)
					{
						throw new InvalidDataException("Miyoushe_ResponseTooLarge".GetLocalized());
					}
					JsonElement result;
					await using (Stream stream = await response.Content.ReadAsStreamAsync(ct))
					{
						using MemoryStream buffer = new MemoryStream();
						byte[] chunk = new byte[16384];
						int num;
						while ((num = await stream.ReadAsync(chunk, ct)) > 0)
						{
							if (buffer.Length + num > 8388608)
							{
								throw new InvalidDataException("Miyoushe_ResponseTooLarge".GetLocalized());
							}
							buffer.Write(chunk, 0, num);
						}
						using JsonDocument jsonDocument = JsonDocument.Parse(buffer.ToArray());
						JsonElement rootElement = jsonDocument.RootElement;
						JsonElement jsonElement = rootElement.Get("retcode");
						if (jsonElement.ValueKind != JsonValueKind.Number || !jsonElement.TryGetInt32(out var value))
						{
							throw new InvalidDataException("Miyoushe_UnrecognizedResponse".GetLocalized());
						}
						if (value != 0)
						{
							string salt = rootElement.Text("message");
							int code = value;
							ds = ((value == 1028 || value == 1034) ? true : false);
							bool flag = ds;
							bool loginExpired = (((uint)(value - -101) <= 1u || value == 10001) ? true : false);
							throw Block(new CommunityApiException(salt, code, flag, loginExpired), profile, verificationRequest);
						}
						result = rootElement.Get("data").Clone();
					}
					return result;
				}
				IL_0cd4:;
			}
			catch (Exception ex) when (((Func<bool>)delegate
			{
				// Could not convert BlockContainer to single expression
				bool loginExpired = submission && sent;
				if (loginExpired)
				{
					loginExpired = ((ex is HttpRequestException || ex is OperationCanceledException || ex is JsonException || ex is IOException || ex is InvalidDataException || ex is ObjectDisposedException) ? true : false);
				}
				return loginExpired;
			}).Invoke())
			{
				throw new CommunitySubmissionException(ex);
			}
			finally
			{
				RequestGate.Release();
			}
		}
		throw null;
	}

	private CommunityApiException Block(CommunityApiException error, Profile profile, bool verificationRequest)
	{
		if (!verificationRequest && error.NeedsVerification)
		{
			_blocked = error;
			_blockedProfile = profile;
			_verificationRequestKey = _currentRequestKey;
			_challenge = (_aigis = null);
		}
		return error;
	}

	internal static string CreateDs(string salt, bool ds1, IReadOnlyDictionary<string, string> query, string body, long? timestamp = null, string? nonce = null)
	{
		long value = timestamp ?? DateTimeOffset.UtcNow.ToUnixTimeSeconds();
		string value2 = nonce ?? (ds1 ? Convert.ToHexString(RandomNumberGenerator.GetBytes(3)).ToLowerInvariant() : RandomNumberGenerator.GetInt32(100000, 200001).ToString());
		string text = $"salt={salt}&t={value}&r={value2}";
		if (!ds1)
		{
			text = text + "&b=" + body + "&q=" + string.Join("&", from p in query.OrderBy<KeyValuePair<string, string>, string>((KeyValuePair<string, string> p) => p.Key, StringComparer.Ordinal)
				select p.Key + "=" + p.Value);
		}
		return $"{value},{value2},{Convert.ToHexString(MD5.HashData(Encoding.UTF8.GetBytes(text))).ToLowerInvariant()}";
	}

	private string FirstCookie(params string[] keys)
	{
		return keys.Select((string k) => _context?.Cookies.GetValueOrDefault(k)).FirstOrDefault((string v) => !string.IsNullOrEmpty(v)) ?? "";
	}

	private void RequireLogin(params string[] keys)
	{
		bool flag = keys.Any((string k) => (k == "ltoken" || k == "ltoken_v2") ? true : false) && LTokenCookies.Length != 0;
		bool flag2 = keys.Any((string k) => (k == "cookie_token" || k == "cookie_token_v2") ? true : false) && CookieTokenCookies.Length != 0;
		if (_context == null || (!flag && !flag2))
		{
			throw new CommunityApiException("Miyoushe_LoginCnAccountFirst".GetLocalized(), -100, verification: false, loginExpired: true);
		}
	}

	public static void ValidateId(string id)
	{
		int length = id.Length;
		bool flag = ((length < 1 || length > 20) ? true : false);
		if (flag || !id.All(char.IsAsciiDigit))
		{
			throw new ArgumentException("Miyoushe_InvalidId".GetLocalized());
		}
	}

	public void Dispose()
	{
		_http.Dispose();
	}

	public void RequireInteractionAccount()
	{
		RequireLogin("ltoken", "ltoken_v2", "cookie_token", "cookie_token_v2");
		if (AccountUid.Length == 0)
		{
			throw new CommunityApiException("Miyoushe_ReloginRequired".GetLocalized(), -100, verification: false, loginExpired: true);
		}
	}

	public async Task SetPostLikeAsync(string postId, bool liked, CancellationToken ct)
	{
		RequireInteractionAccount();
		ValidateId(postId);
		string body = JsonSerializer.Serialize(new
		{
			is_cancel = !liked,
			post_id = postId
		});
		await SendAsync("apihub/api/upvotePost", new Dictionary<string, string>(), Profile.K2Sign, ct, body);
	}

	public async Task SetReplyLikeAsync(string postId, string replyId, bool liked, CancellationToken ct)
	{
		RequireInteractionAccount();
		ValidateId(postId);
		ValidateId(replyId);
		string body = JsonSerializer.Serialize(new
		{
			is_cancel = !liked,
			post_id = postId,
			reply_id = replyId
		});
		await SendAsync("apihub/api/upvoteReply", new Dictionary<string, string>(), Profile.K2Sign, ct, body);
	}

	public async Task PublishReplyAsync(CommunityPost post, string content, string? replyId, CancellationToken ct)
	{
		RequireInteractionAccount();
		ValidateId(post.Id);
		if (replyId != null)
		{
			ValidateId(replyId);
		}
		if (string.IsNullOrWhiteSpace(content) || content.Length > 1000)
		{
			throw new ArgumentException("Miyoushe_CommentLengthLimit".GetLocalized());
		}
		content = content.Replace("\r\n", "\n").Replace("\r", "\n");
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary["gids"] = post.GameId.ToString();
		dictionary["post_id"] = post.Id;
		dictionary["content"] = content;
		dictionary["structured_content"] = JsonSerializer.Serialize(new[]
		{
			new
			{
				insert = content + "\n"
			}
		});
		Dictionary<string, object> dictionary2 = dictionary;
		if (replyId != null)
		{
			dictionary2["reply_id"] = replyId;
		}
		await SendAsync("post/wapi/releaseReply", new Dictionary<string, string>(), Profile.WebSign, ct, JsonSerializer.Serialize(dictionary2), verificationRequest: false, ltokenOnly: false, submission: true);
	}

	public async Task<IReadOnlyList<MiyoushePendant>> GetPendantsAsync(CancellationToken ct)
	{
		RequireLogin("cookie_token", "ltoken");
		return (from pendant in (await SendAsync("pendant/wapi/getUserPendantList", new Dictionary<string, string> { ["gids"] = "2" }, Profile.WebSign, ct)).Get("list").Items().Select(MiyoushePendant.Parse)
			where pendant.Id.Length > 0 && pendant.Url.Length > 0
			select pendant).ToArray();
	}

	public async Task<string> GetMyAvatarAsync(CancellationToken ct)
	{
		RequireLogin("cookie_token", "ltoken");
		return (await SendAsync("user/wapi/getUserFullInfo", new Dictionary<string, string> { ["gids"] = "2" }, Profile.WebSign, ct)).Get("user_info").Text("avatar_url");
	}

	public async Task SetPendantAsync(string pendantId, CancellationToken ct)
	{
		ValidateId(pendantId);
		RequireLogin("cookie_token", "ltoken");
		await SendAsync("pendant/wapi/setUserPendant", new Dictionary<string, string>(), Profile.WebSign, ct, JsonSerializer.Serialize(new Dictionary<string, string> { ["pendant_id"] = pendantId }));
	}
}
