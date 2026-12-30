using System.Net.Http;
using FufuLauncher.Models.MiHoYo.Identity;

namespace FufuLauncher.Contracts.Services;

public interface IBbsRequestBuilder
{
	HttpRequestMessage Build(AccountContext ctx, BbsRequestScene scene, HttpMethod method, string url, string? body = null, string? challenge = null, BbsRequestOptions? options = null);
}
