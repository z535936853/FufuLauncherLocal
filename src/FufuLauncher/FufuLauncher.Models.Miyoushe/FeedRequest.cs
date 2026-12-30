namespace FufuLauncher.Models.Miyoushe;

public sealed record FeedRequest(CommunityFeed Kind, int GameId = 2, string Target = "", int Sort = 3, int ForumId = 26);
