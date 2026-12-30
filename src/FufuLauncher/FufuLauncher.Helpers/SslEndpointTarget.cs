using System.Collections.Generic;

namespace FufuLauncher.Helpers;

public sealed record SslEndpointTarget(string Host, int Port, string DisplayHost, IReadOnlyList<SslStackedEndpoint> StackedEndpoints);
