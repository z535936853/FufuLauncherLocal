using System.Collections.Generic;

namespace FufuLauncher.Helpers;

public sealed record SslCertificateInfo(string Host, int Port, string DisplayHost, int StackedCount, IReadOnlyList<SslStackedEndpoint> StackedEndpoints, bool HasCertificate, bool IsValid, string StatusSummary, string? CertificateSummary, string? ErrorMessage, IReadOnlyList<SslCertificateDetail> Details);
