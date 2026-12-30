using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using FufuLauncher.Constants;
using FufuLauncher.Helpers;
using FufuLauncher.Models.Miyoushe;
using HtmlAgilityPack;

namespace FufuLauncher.Services.Miyoushe;

public static class CommunityContent
{
	private static readonly Regex BareUrl = new Regex("https?://[A-Za-z0-9\\-._~:/?#\\[\\]@!$&()*+,;=%]+", RegexOptions.Compiled);

	private static readonly HashSet<string> Tags = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
	{
		"p", "br", "div", "span", "strong", "b", "em", "i", "u", "s",
		"blockquote", "pre", "code", "ul", "ol", "li", "h1", "h2", "h3", "h4",
		"hr", "a", "img", "table", "tbody", "thead", "tr", "td", "th", "sub",
		"sup"
	};

	public static string RenderComments(IEnumerable<CommunityReply> replies, CommunityCommentOptions options)
	{
		StringBuilder stringBuilder = new StringBuilder("<div class=\"comments-header\"><div class=\"comments-heading\"><h2>").Append(Encode(options.Title)).Append("</h2>");
		Action(stringBuilder, options, "only-author", options.OnlyAuthor, options.OnlyAuthorEnabled);
		stringBuilder.Append("</div><nav aria-label=\"").Append(Encode(options.Title)).Append("\">");
		(int, string)[] array = new(int, string)[3]
		{
			(0, options.Hot),
			(2, options.Latest),
			(1, options.Oldest)
		};
		for (int i = 0; i < array.Length; i++)
		{
			var (num, label) = array[i];
			Action(stringBuilder, options, "sort/" + num, label, options.Order == num);
		}
		stringBuilder.Append("</nav></div>");
		bool flag = false;
		foreach (CommunityReply reply in replies)
		{
			flag = true;
			RenderReply(stringBuilder, reply, options, child: false);
		}
		if (options.IsLoading)
		{
			stringBuilder.Append("<p class=\"muted\" role=\"status\">").Append(Encode(options.Loading)).Append("</p>");
		}
		else if (!flag)
		{
			stringBuilder.Append("<p class=\"muted\">").Append(Encode(options.Empty)).Append("</p>");
		}
		if (options.HasMore && !options.IsLoading)
		{
			Action(stringBuilder, options, "more", options.More, selected: false);
		}
		return stringBuilder.ToString();
	}

	private static void Action(StringBuilder html, CommunityCommentOptions options, string path, string label, bool selected)
	{
		if (label.Length != 0 && TryWebUri(options.ActionRoot + path, out Uri uri))
		{
			html.Append("<a class=\"comment-pill").Append(selected ? " selected" : "").Append("\" href=\"")
				.Append(Encode(uri.AbsoluteUri))
				.Append("\" aria-pressed=\"")
				.Append(selected ? "true" : "false")
				.Append("\">")
				.Append(Encode(label))
				.Append("</a>");
		}
	}

	private static void LikeAction(StringBuilder html, CommunityCommentOptions options, CommunityReply reply)
	{
		if (TryWebUri(options.ActionRoot + "like/" + reply.Id, out Uri uri))
		{
			string value = (reply.IsLiked ? options.Liked : options.Like) + " " + reply.LikeCount;
			html.Append("<a class=\"comment-pill comment-like").Append(reply.IsLiked ? " selected" : "").Append("\" href=\"")
				.Append(Encode(uri.AbsoluteUri))
				.Append("\" aria-pressed=\"")
				.Append(reply.IsLiked ? "true" : "false")
				.Append("\" aria-label=\"")
				.Append(Encode(value))
				.Append("\" title=\"")
				.Append(Encode(value))
				.Append("\"><svg aria-hidden=\"true\" viewBox=\"0 0 24 24\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"1.8\" stroke-linecap=\"round\" stroke-linejoin=\"round\"><path d=\"")
				.Append("M8 10 L11.5 3 C12.3 1.3 14.7 2.1 14.7 4 L14 10 H19 C20.8 10 21.7 11.6 21.3 13.2 L19.8 19.2 C19.5 20.3 18.5 21 17.4 21 H8 M8 10 H3 V21 H8 V10")
				.Append("\"/></svg><span>")
				.Append(reply.LikeCount)
				.Append("</span></a>");
		}
	}

	private static void RenderReply(StringBuilder html, CommunityReply reply, CommunityCommentOptions options, bool child)
	{
		html.Append("<div class=\"comment").Append(child ? " child-comment" : "").Append("\"><div class=\"comment-author\">");
		bool flag = CommunityUser.IsValidId(reply.AuthorId);
		if (flag)
		{
			html.Append("<a class=\"comment-user\" href=\"https://www.miyoushe.com/ys/accountCenter/postList?id=").Append(Encode(reply.AuthorId)).Append("\">");
		}
		else
		{
			html.Append("<span class=\"comment-user\">");
		}
		html.Append("<span class=\"comment-avatar\" aria-hidden=\"true\"><svg viewBox=\"0 0 24 24\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"1.8\" stroke-linecap=\"round\" stroke-linejoin=\"round\"><path d=\"").Append("M16 7 A4 4 0 1 1 8 7 A4 4 0 1 1 16 7 M4 21 V19 A8 8 0 0 1 20 19 V21").Append("\"/></svg>");
		if (TryWebUri(reply.Avatar, out Uri uri))
		{
			html.Append("<img loading=\"lazy\" alt=\"\" src=\"").Append(Encode(uri.AbsoluteUri)).Append("\">");
		}
		html.Append("</span><span class=\"comment-name\">").Append(Encode(reply.Author)).Append("</span>")
			.Append(flag ? "</a>" : "</span>");
		html.Append("<span class=\"muted\">").Append(Encode(reply.Meta)).Append("</span></div><p>")
			.Append(Linkify(reply.Content).Replace("\r\n", "\n").Replace("\n", "<br>"))
			.Append("</p>");
		foreach (string item in reply.Images.Take(9))
		{
			if (TryWebUri(item, out Uri uri2))
			{
				html.Append("<a href=\"").Append(Encode(uri2.AbsoluteUri)).Append("\"><img class=\"comment-image\" loading=\"lazy\" src=\"")
					.Append(Encode(uri2.AbsoluteUri))
					.Append("\"></a>");
			}
		}
		if (reply.Id.Length > 0 && reply.Id.All(char.IsAsciiDigit))
		{
			html.Append("<div class=\"comment-actions\">");
			Action(html, options, "reply/" + reply.Id, options.Reply, selected: false);
			LikeAction(html, options, reply);
			html.Append("</div>");
		}
		if (!child)
		{
			foreach (CommunityReply item2 in reply.Children.Take(2))
			{
				RenderReply(html, item2, options, child: true);
			}
			if (reply.ChildCount > 0 && reply.FloorId.Length > 0)
			{
				Action(html, options, "floor/" + Uri.EscapeDataString(reply.FloorId), string.Format(options.SubReplies, reply.ChildCount), selected: false);
			}
		}
		html.Append("</div>");
	}

	public static string ToDocumentUri(string html)
	{
		return "data:text/html;charset=utf-8;base64," + Convert.ToBase64String(Encoding.UTF8.GetBytes(html));
	}

	public static bool TryWebUri(string? value, out Uri uri)
	{
		uri = null;
		bool flag = Uri.TryCreate(WebUtility.HtmlDecode(value), UriKind.Absolute, out uri);
		if (flag)
		{
			string scheme = uri.Scheme;
			bool flag2 = ((scheme == "https" || scheme == "http") ? true : false);
			flag = flag2;
		}
		if (flag)
		{
			return uri.UserInfo.Length == 0;
		}
		return false;
	}

	public static string Render(CommunityPost post, bool dark)
	{
		JsonElement raw = post.Raw;
		StringBuilder stringBuilder = new StringBuilder();
		if (!TryRenderJson(stringBuilder, raw.Get("post").Text("structured_content"), raw) && !TryRenderJson(stringBuilder, raw.Get("post").Text("content"), raw))
		{
			string text = raw.Get("post").Text("content");
			if (text.Length > 0)
			{
				stringBuilder.Append(Sanitize(text));
			}
			else
			{
				stringBuilder.Append("<p>" + Encode(post.Summary) + "</p>");
			}
			foreach (JsonElement item in raw.Get("image_list").Items())
			{
				if (!stringBuilder.ToString().Contains(Encode(item.Text("url")), StringComparison.Ordinal))
				{
					AddImage(stringBuilder, item.Text("url"));
				}
			}
		}
		StringBuilder stringBuilder2 = new StringBuilder();
		foreach (JsonElement item2 in raw.Get("image_list").Items())
		{
			string text2 = item2.Text("url");
			if (text2.Length > 0 && !stringBuilder.ToString().Contains(Encode(text2), StringComparison.Ordinal))
			{
				AddImage(stringBuilder2, text2);
			}
		}
		if (raw.Get("post").Number("view_type") == 2)
		{
			stringBuilder.Insert(0, stringBuilder2);
		}
		else
		{
			stringBuilder.Append(stringBuilder2);
		}
		foreach (JsonElement item3 in raw.Get("vod_list").Items())
		{
			if (!stringBuilder.ToString().Contains("data-vod=\"" + Encode(item3.Text("id")) + "\"", StringComparison.Ordinal))
			{
				AddVideo(stringBuilder, item3);
			}
		}
		string value = (dark ? "#15171a" : "#ffffff");
		string value2 = (dark ? "#e8ecef" : "#242424");
		return $"<!doctype html><html><head><meta charset=\"utf-8\">\n<meta name=\"viewport\" content=\"width=device-width,initial-scale=1\">\n<meta http-equiv=\"Content-Security-Policy\" content=\"default-src 'none'; img-src https: http:; media-src https: http:; style-src 'unsafe-inline'; base-uri 'none'; form-action 'none'; frame-src 'none'\">\n<meta name=\"referrer\" content=\"no-referrer\">\n<style>\n:root {{ color-scheme: {(dark ? "dark" : "light")}; }} * {{ box-sizing:border-box; }}\nbody {{ margin:0 auto; max-width:940px; padding:26px 28px 48px; background:{value}; color:{value2}; font:16px/1.9 'Segoe UI','Microsoft YaHei UI',sans-serif; overflow-wrap:anywhere; }}\np {{ margin:0 0 14px; }} h1,h2,h3 {{ line-height:1.45; }} a {{ color:{(dark ? "#8dd6ff" : "#006db1")}; text-decoration:none; }} a:hover {{ text-decoration:underline; }}\nimg,video {{ max-width:100%; height:auto; border-radius:8px; }} img {{ display:block; margin:12px auto; }} video {{ width:100%; margin:16px 0; }}\na:has(img) {{ cursor:zoom-in; }} a:has(img):hover {{ filter:brightness(1.06); }}\nblockquote {{ border-left:3px solid #6693ad; padding:8px 16px; margin:12px 0; background:#80808018; }}\npre,code {{ white-space:pre-wrap; background:#80808018; border-radius:6px; }} pre {{ padding:14px; }}\ntable {{ border-collapse:collapse; max-width:100%; }} td,th {{ border:1px solid #80808060; padding:6px 10px; }}\n.card {{ display:block; border:1px solid #80808040; border-radius:8px; padding:12px; margin:12px 0; }} .muted {{ opacity:.65; }} hr {{ border:0; border-top:1px solid #80808050; margin:20px 0; }}\n#community-comments:empty {{ display:none; }} #community-comments {{ border-top:1px solid #80808040; margin-top:32px; padding-top:24px; }}\n.comments-header {{ display:flex; align-items:center; justify-content:space-between; gap:16px; margin-bottom:20px; }}\n.comments-heading {{ display:flex; align-items:center; gap:12px; flex-shrink:0; }}\n.comments-header h2 {{ margin:0; font-size:20px; white-space:nowrap; }} .comments-header nav {{ display:flex; gap:8px; overflow-x:auto; min-width:0; margin-left:auto; }}\n.comment-pill {{ display:inline-block; padding:6px 14px; border-radius:20px; background:{(dark ? "#282b30" : "#eff1f3")}; color:{value2}; font-size:13px; white-space:nowrap; text-decoration:none; }}\n.comment-pill.selected {{ background:{(dark ? "#e8ecef" : "#23272b")}; color:{(dark ? "#14191e" : "#ffffff")}; }}\n.comment {{ border-bottom:1px solid #80808028; padding:16px 0; }} .comment-author {{ display:flex; gap:12px; align-items:center; flex-wrap:wrap; font-size:13px; }}\n.comment-author .muted {{ font-size:11px; }} .comment p {{ margin:10px 0; font-size:15px; line-height:1.75; }}\n.comment-user {{ display:inline-flex; align-items:center; gap:10px; }}\na.comment-user:has(img) {{ cursor:pointer; }} a.comment-user:hover {{ text-decoration:none; }} a.comment-user:hover .comment-name {{ text-decoration:underline; }}\n.comment-avatar {{ display:inline-flex; align-items:center; justify-content:center; position:relative; width:32px; height:32px; flex-shrink:0; overflow:hidden; border-radius:50%; background:#80808028; color:{value2}; }}\n.comment-avatar svg {{ width:18px; height:18px; }} .comment-avatar img {{ position:absolute; inset:0; display:block; width:100%; height:100%; margin:0; object-fit:cover; border-radius:50%; }}\n.child-comment .comment-avatar {{ width:24px; height:24px; }} .child-comment .comment-avatar svg {{ width:14px; height:14px; }}\n.comment-actions {{ display:flex; align-items:center; gap:8px; margin:8px 0; }} .comment-actions .comment-pill {{ font-size:12px; padding:4px 12px; }}\n.comment-like {{ display:inline-flex; align-items:center; gap:5px; margin-left:auto; }} .comment-like svg {{ width:14px; height:14px; flex-shrink:0; }}\n.child-comment {{ margin-left:20px; padding-left:16px; border-left:2px solid #80808030; }}\n.comment-image {{ display:inline-block; width:auto; max-width:250px; max-height:160px; object-fit:contain; margin:8px 8px 8px 0; vertical-align:top; }}\n</style></head><body><article>{stringBuilder}</article><section id=\"community-comments\" aria-live=\"polite\"></section></body></html>";
	}

	private static bool TryRenderJson(StringBuilder body, string content, JsonElement raw)
	{
		if (content.Length == 0)
		{
			return false;
		}
		try
		{
			using JsonDocument jsonDocument = JsonDocument.Parse(content);
			JsonElement rootElement = jsonDocument.RootElement;
			JsonElement ops = ((rootElement.ValueKind == JsonValueKind.Array) ? rootElement : rootElement.Get("ops"));
			if (ops.ValueKind == JsonValueKind.Array)
			{
				RenderStructured(body, ops, raw);
			}
			else
			{
				if (rootElement.Text("describe").Length > 0 || rootElement.Get("imgs").ValueKind == JsonValueKind.Array)
				{
					string text = rootElement.Text("describe");
					if (text.Length > 0)
					{
						body.Append("<p>" + Linkify(text).Replace("\n", "<br>") + "</p>");
					}
					foreach (JsonElement item in rootElement.Get("imgs").Items())
					{
						AddImage(body, (item.ValueKind == JsonValueKind.String) ? item.GetString() : item.Text("url"));
					}
					return true;
				}
				if (rootElement.Get("text").ValueKind == JsonValueKind.Array)
				{
					RenderStructured(body, rootElement.Get("text"), raw);
					foreach (JsonElement item2 in rootElement.Get("images").Items())
					{
						AddImage(body, item2.Text("image_url"));
					}
					foreach (JsonElement item3 in rootElement.Get("vods").Items())
					{
						AddVideo(body, item3.Get("vod"));
					}
				}
			}
			return body.Length > 0;
		}
		catch (JsonException)
		{
			return false;
		}
	}

	private static void RenderStructured(StringBuilder body, JsonElement ops, JsonElement full)
	{
		StringBuilder line = new StringBuilder();
		foreach (JsonElement item in ops.EnumerateArray())
		{
			JsonElement jsonElement = item.Get("insert");
			JsonElement jsonElement2 = item.Get("attributes");
			if (jsonElement.ValueKind != JsonValueKind.String)
			{
				if (line.Length > 0)
				{
					Flush(default(JsonElement));
				}
				RenderInsert(body, item, full);
				continue;
			}
			string[] array = (jsonElement.GetString() ?? "").Replace("\r\n", "\n").Replace("\r", "\n").Split('\n');
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i].Length > 0)
				{
					using JsonDocument jsonDocument = JsonDocument.Parse(JsonSerializer.Serialize(new
					{
						insert = array[i],
						attributes = ((jsonElement2.ValueKind == JsonValueKind.Object) ? new JsonElement?(jsonElement2) : ((JsonElement?)null))
					}));
					RenderInsert(line, jsonDocument.RootElement, full);
				}
				if (i < array.Length - 1)
				{
					Flush(jsonElement2);
				}
			}
		}
		if (line.Length > 0)
		{
			Flush(default(JsonElement));
		}
		void Flush(JsonElement attrs)
		{
			int num = (int)attrs.Number("header");
			string value = ((num >= 1 && num <= 4) ? ("h" + num) : (attrs.Flag("blockquote") ? "blockquote" : "p"));
			string text = attrs.Text("align");
			bool flag;
			switch (text)
			{
			case "center":
			case "right":
			case "justify":
				flag = true;
				break;
			default:
				flag = false;
				break;
			}
			string value2 = (flag ? (" style=\"text-align:" + text + "\"") : "");
			string text2 = attrs.Text("list");
			if ((text2 == "bullet" || text2 == "ordered") ? true : false)
			{
				string value3 = ((attrs.Text("list") == "ordered") ? "ol" : "ul");
				body.Append('<').Append(value3).Append("><li>")
					.Append(line)
					.Append("</li></")
					.Append(value3)
					.Append('>');
			}
			else
			{
				body.Append('<').Append(value).Append(value2)
					.Append('>')
					.Append((line.Length == 0) ? "<br>" : line.ToString())
					.Append("</")
					.Append(value)
					.Append('>');
			}
			line.Clear();
		}
	}

	private static string Linkify(string text)
	{
		StringBuilder stringBuilder = new StringBuilder();
		int num = 0;
		foreach (Match item in BareUrl.Matches(text))
		{
			string text2 = item.Value.TrimEnd('.', ',', ';', ')', '!', '?');
			int num2 = num;
			stringBuilder.Append(Encode(text.Substring(num2, item.Index - num2)));
			stringBuilder.Append("<a href=\"").Append(Encode(text2)).Append("\">")
				.Append(Encode(text2))
				.Append("</a>");
			num = item.Index + text2.Length;
		}
		stringBuilder.Append(Encode(text.Substring(num)));
		return stringBuilder.ToString();
	}

	private static void RenderInsert(StringBuilder body, JsonElement op, JsonElement full)
	{
		JsonElement element = op.Get("insert");
		JsonElement element2 = op.Get("attributes");
		if (element.ValueKind == JsonValueKind.String)
		{
			string text = Linkify(element.GetString() ?? "");
			if (TryWebUri(element2.Text("link"), out Uri uri))
			{
				text = "<a href=\"" + Encode(uri.AbsoluteUri) + "\">" + Encode(element.GetString() ?? "") + "</a>";
			}
			if (element2.Flag("bold"))
			{
				text = "<strong>" + text + "</strong>";
			}
			if (element2.Flag("italic"))
			{
				text = "<em>" + text + "</em>";
			}
			if (element2.Flag("underline"))
			{
				text = "<u>" + text + "</u>";
			}
			if (element2.Flag("strike"))
			{
				text = "<s>" + text + "</s>";
			}
			string text2 = "";
			string text3 = element2.Text("size");
			bool flag;
			switch (text3)
			{
			case "small":
			case "large":
			case "huge":
				flag = true;
				break;
			default:
				flag = false;
				break;
			}
			int result;
			if (flag)
			{
				text2 += $"font-size:{((text3 == "small") ? 13 : ((text3 == "large") ? 22 : 30))}px;";
			}
			else if (Regex.IsMatch(text3, "^\\d{1,2}(px|pt)$"))
			{
				text2 = text2 + "font-size:" + text3 + ";";
			}
			else if (int.TryParse(text3, out result))
			{
				text2 = text2 + "font-size:" + Math.Clamp(result, 10, 48) + "px;";
			}
			if (text2.Length > 0)
			{
				text = "<span style=\"" + text2 + "\">" + text + "</span>";
			}
			body.Append(text.Replace("\n", "<br>"));
		}
		else
		{
			if (element.ValueKind != JsonValueKind.Object)
			{
				return;
			}
			Uri uri2;
			if (element.Text("image").Length > 0)
			{
				AddImage(body, element.Text("image"));
			}
			else if (element.Get("image").ValueKind == JsonValueKind.Object)
			{
				AddImage(body, element.Get("image").Text("url"));
			}
			else if (element.Get("custom_emoticon").ValueKind == JsonValueKind.Object)
			{
				AddImage(body, element.Get("custom_emoticon").Text("url"));
			}
			else if (element.Get("divider").ValueKind != JsonValueKind.Undefined)
			{
				body.Append("<hr>");
			}
			else if (element.Get("vod").ValueKind != JsonValueKind.Undefined)
			{
				JsonElement element3 = element.Get("vod");
				string id = ((element3.ValueKind == JsonValueKind.String) ? element3.GetString() : element3.Text("id"));
				JsonElement vod = full.Get("vod_list").Items().FirstOrDefault((JsonElement v) => v.Text("id") == id);
				if (vod.ValueKind == JsonValueKind.Object)
				{
					AddVideo(body, vod);
				}
			}
			else if (TryWebUri(element.Text("video"), out uri2))
			{
				body.Append("<video controls preload=\"none\" src=\"" + Encode(uri2.AbsoluteUri) + "\"></video>");
			}
			else if (element.Get("mention").ValueKind == JsonValueKind.Object)
			{
				JsonElement element4 = element.Get("mention");
				string text4 = element4.Text("uid");
				if (text4.All(char.IsAsciiDigit) && text4.Length > 0)
				{
					body.Append("<a href=\"https://www.miyoushe.com/ys/accountCenter/postList?id=" + Encode(text4) + "\">@" + Encode(element4.Text("nickname")) + "</a>");
				}
			}
			else if (element.Get("link_card").ValueKind == JsonValueKind.Object)
			{
				JsonElement element5 = element.Get("link_card");
				string text5 = element5.Text("link");
				if (TryWebUri((text5 != null && text5.Length > 0) ? text5 : element5.Text("url"), out Uri uri3))
				{
					body.Append("<a class=\"card\" href=\"" + Encode(uri3.AbsoluteUri) + "\">" + Encode(element5.Text("title")) + "</a>");
				}
			}
			else
			{
				string text6 = element.Text("backup_text");
				body.Append("<span class=\"muted\">" + Encode((text6 != null && text6.Length > 0) ? text6 : ((element.Get("vote").ValueKind != JsonValueKind.Undefined) ? "Miyoushe_VoteInteractiveFallback".GetLocalized() : "Miyoushe_InteractiveFallback".GetLocalized())) + "</span>");
			}
		}
	}

	private static void AddImage(StringBuilder body, string url)
	{
		if (TryWebUri(url, out Uri uri))
		{
			body.Append("<a href=\"" + Encode(uri.AbsoluteUri) + "\"><img loading=\"lazy\" src=\"" + Encode(uri.AbsoluteUri) + "\"></a>");
		}
	}

	private static void AddVideo(StringBuilder body, JsonElement vod)
	{
		if (TryWebUri((from v in vod.Get("resolutions").Items()
			orderby v.Number("height")
			select v).LastOrDefault().Text("url"), out Uri uri))
		{
			body.Append("<video data-vod=\"" + Encode(vod.Text("id")) + "\" controls preload=\"none\" src=\"" + Encode(uri.AbsoluteUri) + "\"");
			if (TryWebUri(vod.Text("cover"), out Uri uri2))
			{
				body.Append(" poster=\"" + Encode(uri2.AbsoluteUri) + "\"");
			}
			body.Append("></video>");
		}
	}

	public static string Sanitize(string html)
	{
		HtmlDocument htmlDocument = new HtmlDocument();
		htmlDocument.LoadHtml(html);
		StringBuilder stringBuilder = new StringBuilder();
		foreach (HtmlNode childNode in htmlDocument.DocumentNode.ChildNodes)
		{
			Clean(childNode, stringBuilder);
		}
		return stringBuilder.ToString();
	}

	private static void Clean(HtmlNode node, StringBuilder output)
	{
		if (node.NodeType == HtmlNodeType.Text)
		{
			output.Append(Encode(HtmlEntity.DeEntitize(node.InnerText)));
		}
		else
		{
			if (node.NodeType != HtmlNodeType.Element)
			{
				return;
			}
			string text = node.Name.ToLowerInvariant();
			bool flag;
			switch (text)
			{
			case "object":
			case "script":
			case "button":
			case "iframe":
			case "embed":
			case "input":
			case "style":
			case "svg":
			case "form":
				flag = true;
				break;
			default:
				flag = false;
				break;
			}
			if (flag)
			{
				return;
			}
			bool flag2 = Tags.Contains(text);
			if (flag2)
			{
				output.Append('<').Append(text);
				flag = ((text == "a" || text == "img") ? true : false);
				if (flag && TryWebUri(node.GetAttributeValue((text == "a") ? "href" : "src", ""), out Uri uri))
				{
					output.Append((text == "a") ? " href=\"" : " src=\"").Append(Encode(uri.AbsoluteUri)).Append('"');
				}
				string text2 = string.Join(";", from s in node.GetAttributeValue("style", "").Split(';')
					where Regex.IsMatch(s.Trim(), "^(font-size:\\s*\\d{1,2}(px|pt|em|%)|font-weight:\\s*(bold|[1-9]00)|font-style:\\s*italic|text-align:\\s*(left|right|center|justify)|text-decoration:\\s*(underline|line-through))$", RegexOptions.IgnoreCase)
					select s);
				if (text2.Length > 0)
				{
					output.Append(" style=\"").Append(Encode(text2)).Append('"');
				}
				output.Append('>');
			}
			foreach (HtmlNode childNode in node.ChildNodes)
			{
				Clean(childNode, output);
			}
			flag = flag2;
			if (flag)
			{
				bool flag3;
				switch (text)
				{
				case "img":
				case "br":
				case "hr":
					flag3 = true;
					break;
				default:
					flag3 = false;
					break;
				}
				flag = !flag3;
			}
			if (flag)
			{
				output.Append("</").Append(text).Append('>');
			}
		}
	}

	public static bool TryInternalLink(Uri uri, out CommunityFeed kind, out string id)
	{
		kind = CommunityFeed.Forum;
		id = "";
		if (!ApiEndpoints.IsMiyousheCommunityHost(uri.Host))
		{
			return false;
		}
		Match match = Regex.Match(uri.AbsolutePath, "/(?:article|detail)/(\\d+)(?:/|$)");
		if (match.Success)
		{
			kind = CommunityFeed.Forum;
			id = match.Groups[1].Value;
			return true;
		}
		Dictionary<string, string> dictionary = (from s in uri.Query.TrimStart('?').Split('&')
			select s.Split('=', 2) into s
			where s.Length == 2
			select s).GroupBy<string[], string>((string[] s) => s[0], StringComparer.OrdinalIgnoreCase).ToDictionary<IGrouping<string, string[]>, string, string>((IGrouping<string, string[]> g) => g.Key, (IGrouping<string, string[]> g) => Uri.UnescapeDataString(g.Last()[1]), StringComparer.OrdinalIgnoreCase);
		kind = (uri.AbsolutePath.Contains("accountCenter", StringComparison.OrdinalIgnoreCase) ? CommunityFeed.User : (uri.AbsolutePath.Contains("topic", StringComparison.OrdinalIgnoreCase) ? CommunityFeed.Topic : (uri.AbsolutePath.Contains("collection", StringComparison.OrdinalIgnoreCase) ? CommunityFeed.Collection : CommunityFeed.Forum)));
		id = dictionary.GetValueOrDefault((kind == CommunityFeed.User) ? "id" : ((kind == CommunityFeed.Topic) ? "topic_id" : "collection_id")) ?? dictionary.GetValueOrDefault("id") ?? "";
		if (kind == CommunityFeed.Forum)
		{
			id = dictionary.GetValueOrDefault("post_id") ?? "";
		}
		int length = id.Length;
		if (length > 0 && length <= 20)
		{
			return id.All(char.IsAsciiDigit);
		}
		return false;
	}

	private static string Encode(string value)
	{
		return WebUtility.HtmlEncode(value);
	}
}
