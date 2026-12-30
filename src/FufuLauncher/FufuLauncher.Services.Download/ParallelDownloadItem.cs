using FufuLauncher.Models.Download;

namespace FufuLauncher.Services.Download;

public sealed record ParallelDownloadItem(string Url, string DestinationPath, ParallelDownloadOptions? Options = null);
