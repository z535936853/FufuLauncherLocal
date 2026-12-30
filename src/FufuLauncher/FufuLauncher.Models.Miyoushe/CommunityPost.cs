using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace FufuLauncher.Models.Miyoushe;

public sealed record CommunityPost
{
	public string Id { get; init; } = "";

	public int GameId { get; init; } = 2;

	public string Title { get; init; } = "";

	public string AuthorId { get; init; } = "";

	public string Author { get; init; } = "";

	public string Avatar { get; init; } = "";

	[JsonIgnore]
	public bool CanOpenAuthor => CommunityUser.IsValidId(AuthorId);

	public string Cover { get; init; } = "";

	[JsonIgnore]
	public bool HasCover => Cover.Length > 0;

	public string Summary { get; init; } = "";

	public string Meta { get; init; } = "";

	public long CreatedAt { get; init; }

	public long? ViewCount { get; init; }

	public long? LikeCount { get; init; }

	public long? ReplyCount { get; init; }

	[JsonIgnore]
	public bool IsLiked { get; init; }

	[JsonIgnore]
	public bool HasLikeState { get; init; }

	[JsonIgnore]
	public string Published => FormatDate(CreatedAt);

	[JsonIgnore]
	public string Counters
	{
		get
		{
			if (!ViewCount.HasValue)
			{
				return Regex.Match(Meta, "◉.*").Value;
			}
			return $"◉ {ViewCount}   ♡ {LikeCount}   ☏ {ReplyCount}";
		}
	}

	public bool IsOfficial { get; init; }

	public IReadOnlyList<CommunityLink> Topics { get; init; } = Array.Empty<CommunityLink>();

	public CommunityLink? Collection { get; init; }

	[JsonIgnore]
	public JsonElement Raw { get; init; }

	public override string ToString()
	{
		return Title;
	}

	private static string FormatDate(long created)
	{
		try
		{
			return DateTimeOffset.FromUnixTimeSeconds(created).LocalDateTime.ToString("MM-dd HH:mm");
		}
		catch (ArgumentOutOfRangeException)
		{
			return "";
		}
	}

	public static CommunityPost Parse(JsonElement full, int fallbackGame = 2)
	{
		JsonElement element = full.Get("post");
		JsonElement jsonElement = full.Get("user");
		JsonElement element2 = full.Get("stat");
		string text = element.Text("subject");
		string text2 = element.Text("summary");
		if (text2.Length == 0)
		{
			text2 = full.Text("text_summary");
		}
		string text3 = full.Get("cover").Text("url");
		if (text3.Length == 0)
		{
			text3 = element.Text("cover");
		}
		if (text3.Length == 0)
		{
			text3 = full.Get("image_list").Items().FirstOrDefault()
				.Text("url");
		}
		int num = (int)element.Number("game_id");
		JsonElement element3 = full.Get("collection");
		long num2 = element.Number("created_at");
		string value = FormatDate(num2);
		string text4 = jsonElement.Text("nickname");
		CommunityPost communityPost = new CommunityPost();
		communityPost.Id = element.Text("post_id");
		communityPost.GameId = ((num > 0) ? num : fallbackGame);
		communityPost.Title = WebUtility.HtmlDecode((text.Length > 0) ? text : text2);
		communityPost.AuthorId = (CommunityUser.IsValidId(jsonElement.Text("uid")) ? jsonElement.Text("uid") : element.Text("uid"));
		communityPost.Author = text4;
		communityPost.Avatar = CommunityUser.AvatarUrl(jsonElement);
		communityPost.Cover = text3;
		communityPost.Summary = WebUtility.HtmlDecode(text2);
		communityPost.CreatedAt = num2;
		communityPost.ViewCount = element2.Number("view_num");
		communityPost.LikeCount = element2.Number("like_num");
		communityPost.ReplyCount = element2.Number("reply_num");
		communityPost.IsLiked = full.Get("self_operation").Number("attitude") == 1;
		CommunityPost communityPost2 = communityPost;
		JsonValueKind valueKind = full.Get("self_operation").Get("attitude").ValueKind;
		bool hasLikeState = valueKind - 3 <= JsonValueKind.Object;
		communityPost2.HasLikeState = hasLikeState;
		communityPost.IsOfficial = full.Flag("is_official_master") || element.Get("post_status").Flag("is_official");
		communityPost.Meta = $"{text4}   {value}   ◉ {element2.Number("view_num")}   ♡ {element2.Number("like_num")}   ☏ {element2.Number("reply_num")}".Trim();
		communityPost.Topics = (from t in full.Get("topics").Items()
			select new CommunityLink(t.Text("id"), t.Text("name"))).ToArray();
		string text5 = element3.Text("id");
		communityPost.Collection = ((text5 != null && text5.Length > 0) ? new CommunityLink(text5, element3.Text("title")) : null);
		communityPost.Raw = full.Clone();
		return communityPost;
	}
}
