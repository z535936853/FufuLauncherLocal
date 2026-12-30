using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text.Json;

namespace FufuLauncher.Models.Miyoushe;

public sealed record CommunityReply(string Id, string FloorId, string AuthorId, string Author, string Meta, string Content, IReadOnlyList<string> Images, IReadOnlyList<CommunityReply> Children, int ChildCount, long LikeCount = 0L, bool IsLiked = false)
{
	public string Avatar { get; init; } = "";

	public static CommunityReply Parse(JsonElement full)
	{
		JsonElement element = full.Get("reply");
		JsonElement jsonElement = full.Get("user");
		string text = WebUtility.HtmlDecode(element.Text("content"));
		string text2 = full.Get("r_user").Text("nickname");
		if (text2.Length > 0)
		{
			text = "@" + text2 + "  " + text;
		}
		long seconds = element.Number("created_at");
		string text3 = "";
		try
		{
			text3 = DateTimeOffset.FromUnixTimeSeconds(seconds).LocalDateTime.ToString("MM-dd HH:mm");
		}
		catch (ArgumentOutOfRangeException)
		{
		}
		return new CommunityReply(element.Text("reply_id"), element.Text("floor_id"), CommunityUser.IsValidId(jsonElement.Text("uid")) ? jsonElement.Text("uid") : element.Text("uid"), jsonElement.Text("nickname"), text3 + (full.Flag("is_lz") ? "  · 楼主" : ""), text, (from i in full.Get("images").Items()
			select i.Text("url") into i
			where i.Length > 0
			select i).ToArray(), full.Get("sub_replies").Items().Select(Parse)
			.ToArray(), (int)full.Number("sub_reply_count"), full.Get("stat").Number("like_num"), full.Get("self_operation").Number("attitude") == 1)
		{
			Avatar = CommunityUser.AvatarUrl(jsonElement)
		};
	}
}
