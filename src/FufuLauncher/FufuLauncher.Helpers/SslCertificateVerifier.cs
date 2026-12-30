using System;
using System.Buffers.Binary;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Formats.Asn1;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Security;
using System.Net.Sockets;
using System.Reflection;
using System.Security.Authentication;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.RegularExpressions;
using System.Text.RegularExpressions.Generated;
using System.Threading;
using System.Threading.Tasks;
using FufuLauncher.Constants;

namespace FufuLauncher.Helpers;

public static class SslCertificateVerifier
{
	private sealed record CapturedCertificateData(string Subject, string SubjectCommonName, string Issuer, string IssuerShortName, string ChainSummary, string? SanSummary, string SerialNumber, string Sha256Thumbprint, DateTime NotBeforeUtc, DateTime NotAfterUtc, string SignatureAlgorithm, string PublicKeyDescription, string CertificateTypeCode, string CertificateType, IReadOnlyList<string> ValidationErrors);

	private sealed record QuicProbeOutcome(bool IsSupported, bool TimedOut, string? Summary);

	private sealed record TlsProbeOutcome(CapturedCertificateData? Capture, string? ProtocolDisplay, string? CipherSuiteDisplay, QuicProbeOutcome? QuicOutcome, string? Error);

	private static readonly HashSet<string> EvPolicyOids = new HashSet<string>(StringComparer.Ordinal)
	{
		"2.23.140.1.1", "2.16.840.1.114412.2.1", "2.16.840.1.113733.1.7.23.6", "2.16.840.1.113733.1.7.48.1", "1.3.6.1.4.1.14370.1.6", "1.3.6.1.4.1.6449.1.2.1.5.1", "1.3.6.1.4.1.4146.1.1", "2.16.840.1.114028.10.1.2", "2.16.840.1.114413.1.7.23.3", "2.16.840.1.114414.1.7.23.3",
		"1.3.6.1.4.1.8024.0.2.100.1.2", "2.16.756.1.89.1.2.1.1", "1.2.616.1.113527.2.5.1.1", "2.16.578.1.26.1.3.3", "1.3.159.1.17.1", "2.16.840.1.114404.1.1.2.4.1", "1.2.392.200091.100.721.1", "1.3.6.1.4.1.34697.2.1", "1.3.6.1.4.1.34697.2.2", "1.3.6.1.4.1.34697.2.3",
		"1.3.6.1.4.1.34697.2.4", "1.3.6.1.4.1.4788.2.202.1", "1.3.6.1.4.1.14777.6.1.1", "1.3.6.1.4.1.14777.6.1.2", "2.16.156.112554.3"
	};

	private const int DefaultHttpsPort = 443;

	private const int MaxConcurrency = 8;

	private const int MaxDisplayIps = 6;

	private const int MaxDisplaySans = 10;

	private static readonly TimeSpan DnsTimeout = TimeSpan.FromSeconds(4.0);

	private static readonly TimeSpan ConnectTimeout = TimeSpan.FromSeconds(7.0);

	private static readonly TimeSpan AltSvcProbeTimeout = TimeSpan.FromMilliseconds(2200.0);

	private static readonly TimeSpan QuicUdpProbeTimeout = TimeSpan.FromMilliseconds(900.0);

	private static SslClientAuthenticationOptions CreateSslOptions(string targetHost, Action<CapturedCertificateData> onCaptured)
	{
		return new SslClientAuthenticationOptions
		{
			TargetHost = targetHost,
			EnabledSslProtocols = SslProtocols.None,
			CertificateRevocationCheckMode = X509RevocationMode.NoCheck,
			RemoteCertificateValidationCallback = delegate(object _, X509Certificate? certificate, X509Chain? chain, SslPolicyErrors sslPolicyErrors)
			{
				if (certificate != null)
				{
					onCaptured(ExtractCertificateData(certificate, chain, sslPolicyErrors));
				}
				return true;
			}
		};
	}

	private static CapturedCertificateData ExtractCertificateData(X509Certificate certificate, X509Chain? chain, SslPolicyErrors sslPolicyErrors)
	{
		using X509Certificate2 x509Certificate = (certificate as X509Certificate2) ?? new X509Certificate2(certificate);
		X509Chain x509Chain = null;
		X509Chain x509Chain2 = chain;
		if (x509Chain2 == null)
		{
			x509Chain = new X509Chain();
			x509Chain.ChainPolicy.RevocationMode = X509RevocationMode.NoCheck;
			x509Chain.Build(x509Certificate);
			x509Chain2 = x509Chain;
		}
		try
		{
			IReadOnlyList<string> validationErrors = CollectValidationErrors(x509Certificate, x509Chain2, sslPolicyErrors);
			string chainSummary = BuildChainSummary(x509Certificate, x509Chain2);
			string sanSummary = ExtractSanDisplay(x509Certificate);
			string nameInfo = x509Certificate.GetNameInfo(X509NameType.SimpleName, forIssuer: false);
			string text = x509Certificate.GetNameInfo(X509NameType.SimpleName, forIssuer: true);
			if (string.IsNullOrWhiteSpace(text))
			{
				text = x509Certificate.Issuer;
			}
			var (certificateTypeCode, certificateType) = DetectCertificateType(x509Certificate);
			return new CapturedCertificateData(x509Certificate.Subject, nameInfo, x509Certificate.Issuer, text, chainSummary, sanSummary, x509Certificate.SerialNumber, x509Certificate.GetCertHashString(HashAlgorithmName.SHA256), x509Certificate.NotBefore.ToUniversalTime(), x509Certificate.NotAfter.ToUniversalTime(), x509Certificate.SignatureAlgorithm.FriendlyName ?? x509Certificate.SignatureAlgorithm.Value ?? "-", FormatPublicKey(x509Certificate), certificateTypeCode, certificateType, validationErrors);
		}
		finally
		{
			x509Chain?.Dispose();
		}
	}

	private static IReadOnlyList<string> CollectValidationErrors(X509Certificate2 cert2, X509Chain effectiveChain, SslPolicyErrors sslPolicyErrors)
	{
		List<string> list = new List<string>();
		DateTime utcNow = DateTime.UtcNow;
		if (sslPolicyErrors.HasFlag(SslPolicyErrors.RemoteCertificateNotAvailable))
		{
			AddDistinct(list, "SslCheck_ErrNoCertificate".GetLocalized());
		}
		if (sslPolicyErrors.HasFlag(SslPolicyErrors.RemoteCertificateNameMismatch))
		{
			AddDistinct(list, "SslCheck_ErrNameMismatch".GetLocalized());
		}
		if (utcNow < cert2.NotBefore.ToUniversalTime() || utcNow > cert2.NotAfter.ToUniversalTime())
		{
			AddDistinct(list, "SslCheck_ErrExpiredOrNotYetValid".GetLocalized());
		}
		List<X509ChainStatus> list2 = new List<X509ChainStatus>();
		list2.AddRange(effectiveChain.ChainStatus);
		foreach (X509ChainElement chainElement in effectiveChain.ChainElements)
		{
			list2.AddRange(chainElement.ChainElementStatus);
		}
		foreach (X509ChainStatus item in list2)
		{
			X509ChainStatusFlags status = item.Status;
			if ((status != X509ChainStatusFlags.NoError && status != X509ChainStatusFlags.RevocationStatusUnknown && status != X509ChainStatusFlags.OfflineRevocation) || 1 == 0)
			{
				AddDistinct(list, MapChainStatusFlag(item));
			}
		}
		if (sslPolicyErrors.HasFlag(SslPolicyErrors.RemoteCertificateChainErrors) && list.Count == 0 && (effectiveChain.ChainStatus.Length == 0 || !effectiveChain.ChainStatus.All(delegate(X509ChainStatus s)
		{
			X509ChainStatusFlags status2 = s.Status;
			return (status2 == X509ChainStatusFlags.NoError || status2 == X509ChainStatusFlags.RevocationStatusUnknown || status2 == X509ChainStatusFlags.OfflineRevocation) ? true : false;
		})))
		{
			AddDistinct(list, "SslCheck_ErrChainError".GetLocalized());
		}
		return list;
	}

	private static string MapChainStatusFlag(X509ChainStatus status)
	{
		X509ChainStatusFlags status2 = status.Status;
		if (status2.HasFlag(X509ChainStatusFlags.NotTimeValid) || status2.HasFlag(X509ChainStatusFlags.NotTimeNested))
		{
			return "SslCheck_ErrExpiredOrNotYetValid".GetLocalized();
		}
		if (status2.HasFlag(X509ChainStatusFlags.UntrustedRoot))
		{
			return "SslCheck_ErrUntrustedRoot".GetLocalized();
		}
		if (status2.HasFlag(X509ChainStatusFlags.PartialChain))
		{
			return "SslCheck_ErrPartialChain".GetLocalized();
		}
		if (status2.HasFlag(X509ChainStatusFlags.Revoked))
		{
			return "SslCheck_ErrRevoked".GetLocalized();
		}
		string text = status.StatusInformation?.Trim();
		if (!string.IsNullOrEmpty(text))
		{
			return text;
		}
		return status2.ToString();
	}

	private static string BuildChainSummary(X509Certificate2 leafCert, X509Chain? chain)
	{
		if (chain != null && chain.ChainElements.Count > 0)
		{
			List<string> list = new List<string>(chain.ChainElements.Count);
			foreach (X509ChainElement chainElement in chain.ChainElements)
			{
				string nameInfo = chainElement.Certificate.GetNameInfo(X509NameType.SimpleName, forIssuer: false);
				list.Add(string.IsNullOrWhiteSpace(nameInfo) ? chainElement.Certificate.Subject : nameInfo);
			}
			return string.Join(" → ", list);
		}
		string nameInfo2 = leafCert.GetNameInfo(X509NameType.SimpleName, forIssuer: false);
		string nameInfo3 = leafCert.GetNameInfo(X509NameType.SimpleName, forIssuer: true);
		if (!string.IsNullOrWhiteSpace(nameInfo3))
		{
			return nameInfo2 + " → " + nameInfo3;
		}
		if (!string.IsNullOrWhiteSpace(nameInfo2))
		{
			return nameInfo2;
		}
		return leafCert.Subject;
	}

	private static string? ExtractSanDisplay(X509Certificate2 cert2)
	{
		List<string> list = new List<string>();
		foreach (X509Extension extension in cert2.Extensions)
		{
			X509SubjectAlternativeNameExtension x509SubjectAlternativeNameExtension = extension as X509SubjectAlternativeNameExtension;
			if (x509SubjectAlternativeNameExtension == null && string.Equals(extension.Oid?.Value, "2.5.29.17", StringComparison.Ordinal))
			{
				x509SubjectAlternativeNameExtension = new X509SubjectAlternativeNameExtension(extension.RawData, extension.Critical);
			}
			if (x509SubjectAlternativeNameExtension == null)
			{
				continue;
			}
			foreach (string item in x509SubjectAlternativeNameExtension.EnumerateDnsNames())
			{
				list.Add(item);
			}
			foreach (IPAddress item2 in x509SubjectAlternativeNameExtension.EnumerateIPAddresses())
			{
				list.Add(item2.ToString());
			}
		}
		if (list.Count == 0)
		{
			return null;
		}
		if (list.Count <= 10)
		{
			return string.Join(", ", list);
		}
		string arg = string.Join(", ", list.Take(10));
		return string.Format("SslCheck_MoreItemsFormat".GetLocalized(), arg, list.Count);
	}

	private static string FormatPublicKey(X509Certificate2 cert2)
	{
		string text = cert2.PublicKey.Oid.FriendlyName ?? cert2.PublicKey.Oid.Value ?? "Unknown";
		using RSA rSA = cert2.GetRSAPublicKey();
		if (rSA == null)
		{
			using ECDsa eCDsa = cert2.GetECDsaPublicKey();
			if (eCDsa == null)
			{
				using DSA dSA = cert2.GetDSAPublicKey();
				if (dSA != null)
				{
					return $"{text} ({dSA.KeySize} bit)";
				}
				return text;
			}
			return $"{text} ({eCDsa.KeySize} bit)";
		}
		return $"{text} ({rSA.KeySize} bit)";
	}

	private static (string Code, string Display) DetectCertificateType(X509Certificate2 cert2)
	{
		HashSet<string> hashSet = ExtractCertificatePolicyOids(cert2);
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		bool flag4 = false;
		foreach (X500RelativeDistinguishedName item in cert2.SubjectName.EnumerateRelativeDistinguishedNames())
		{
			if (item.HasMultipleElements)
			{
				continue;
			}
			string value = item.GetSingleElementType().Value;
			string singleElementValue = item.GetSingleElementValue();
			if (!string.IsNullOrWhiteSpace(value) && !string.IsNullOrWhiteSpace(singleElementValue))
			{
				switch (value)
				{
				case "2.5.4.10":
					flag = true;
					break;
				case "2.5.4.15":
					flag3 = true;
					break;
				case "2.5.4.5":
					flag4 = true;
					break;
				case "1.3.6.1.4.1.311.60.2.1.1":
				case "1.3.6.1.4.1.311.60.2.1.2":
				case "1.3.6.1.4.1.311.60.2.1.3":
					flag2 = true;
					break;
				}
			}
		}
		if (hashSet.Any(EvPolicyOids.Contains) || flag2 || (flag && flag3 && flag4))
		{
			return (Code: "EV", Display: "SslCheck_CertType_EV".GetLocalized());
		}
		if (hashSet.Contains("2.23.140.1.2.2") || flag)
		{
			return (Code: "OV", Display: "SslCheck_CertType_OV".GetLocalized());
		}
		if (hashSet.Contains("2.23.140.1.2.3"))
		{
			return (Code: "IV", Display: "SslCheck_CertType_IV".GetLocalized());
		}
		if (hashSet.Contains("2.23.140.1.2.1"))
		{
			return (Code: "DV", Display: "SslCheck_CertType_DV".GetLocalized());
		}
		if (string.Equals(cert2.Subject, cert2.Issuer, StringComparison.Ordinal))
		{
			return (Code: "SslCheck_CertTypeShort_SelfSigned".GetLocalized(), Display: "SslCheck_CertType_SelfSigned".GetLocalized());
		}
		return (Code: "SslCheck_CertTypeShort_Unknown".GetLocalized(), Display: "SslCheck_CertType_Unknown".GetLocalized());
	}

	private static HashSet<string> ExtractCertificatePolicyOids(X509Certificate2 cert2)
	{
		HashSet<string> hashSet = new HashSet<string>(StringComparer.Ordinal);
		foreach (X509Extension extension in cert2.Extensions)
		{
			if (!string.Equals(extension.Oid?.Value, "2.5.29.32", StringComparison.Ordinal))
			{
				continue;
			}
			try
			{
				AsnReader asnReader = new AsnReader(extension.RawData, AsnEncodingRules.DER).ReadSequence();
				while (asnReader.HasData)
				{
					string text = asnReader.ReadSequence().ReadObjectIdentifier();
					if (!string.IsNullOrWhiteSpace(text))
					{
						hashSet.Add(text);
					}
				}
			}
			catch (AsnContentException)
			{
			}
		}
		return hashSet;
	}

	[GeneratedRegex("^https://(?:[^/@\\s]+@)?(?<host>\\[[0-9a-fA-F:]+\\]|[^/:?#\\s]+)(?::(?<port>\\d+))?", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
	[GeneratedCode("System.Text.RegularExpressions.Generator", "8.0.14.42015")]
	private static Regex HttpsPrefixRegex()
	{
		return _003CRegexGenerator_g_003EFA4DF73EECA42E695AD319D8DAA8435F11D21999C32D412968179D54BD0FE5F38__HttpsPrefixRegex_0.Instance;
	}

	public static IReadOnlyList<SslEndpointTarget> DiscoverHttpsEndpoints()
	{
		Dictionary<(string, int), List<SslStackedEndpoint>> dictionary = new Dictionary<(string, int), List<SslStackedEndpoint>>();
		Dictionary<(string, int), HashSet<(string, string)>> seenPerHost = new Dictionary<(string, int), HashSet<(string, string)>>();
		Queue<Type> queue = new Queue<Type>();
		HashSet<Type> hashSet = new HashSet<Type>();
		queue.Enqueue(typeof(ApiEndpoints));
		while (queue.Count > 0)
		{
			Type type = queue.Dequeue();
			if (!hashSet.Add(type))
			{
				continue;
			}
			Type[] nestedTypes = type.GetNestedTypes(BindingFlags.Public);
			foreach (Type item in nestedTypes)
			{
				queue.Enqueue(item);
			}
			FieldInfo[] fields = type.GetFields(BindingFlags.Static | BindingFlags.Public | BindingFlags.FlattenHierarchy);
			foreach (FieldInfo fieldInfo in fields)
			{
				object value;
				try
				{
					value = fieldInfo.GetValue(null);
				}
				catch
				{
					continue;
				}
				CollectEndpointValues(fieldInfo.Name, value, dictionary, seenPerHost);
			}
			PropertyInfo[] properties = type.GetProperties(BindingFlags.Static | BindingFlags.Public | BindingFlags.FlattenHierarchy);
			foreach (PropertyInfo propertyInfo in properties)
			{
				if (propertyInfo.GetIndexParameters().Length != 0)
				{
					continue;
				}
				MethodInfo getMethod = propertyInfo.GetMethod;
				if ((object)getMethod != null && getMethod.IsPublic)
				{
					object value2;
					try
					{
						value2 = propertyInfo.GetValue(null);
					}
					catch
					{
						continue;
					}
					CollectEndpointValues(propertyInfo.Name, value2, dictionary, seenPerHost);
				}
			}
		}
		return (from kv in dictionary.OrderBy<KeyValuePair<(string, int), List<SslStackedEndpoint>>, string>((KeyValuePair<(string Host, int Port), List<SslStackedEndpoint>> kv) => kv.Key.Host, StringComparer.OrdinalIgnoreCase).ThenBy<KeyValuePair<(string, int), List<SslStackedEndpoint>>, int>((KeyValuePair<(string Host, int Port), List<SslStackedEndpoint>> kv) => kv.Key.Port)
			select new SslEndpointTarget(kv.Key.Host, kv.Key.Port, FormatDisplayHost(kv.Key.Host, kv.Key.Port), kv.Value.OrderBy<SslStackedEndpoint, string>((SslStackedEndpoint sslStackedEndpoint) => sslStackedEndpoint.FieldName, StringComparer.Ordinal).ThenBy<SslStackedEndpoint, string>((SslStackedEndpoint sslStackedEndpoint) => sslStackedEndpoint.Url, StringComparer.OrdinalIgnoreCase).ToList())).ToList();
	}

	public static async Task<IReadOnlyList<SslCertificateInfo>> VerifyAllAsync(Action<int, int, string>? onProgress = null, CancellationToken cancellationToken = default(CancellationToken))
	{
		IReadOnlyList<SslEndpointTarget> targets = DiscoverHttpsEndpoints();
		if (targets.Count == 0)
		{
			return Array.Empty<SslCertificateInfo>();
		}
		ConcurrentDictionary<(string Host, int Port), Lazy<Task<SslCertificateInfo>>> inFlightByEndpoint = new ConcurrentDictionary<(string, int), Lazy<Task<SslCertificateInfo>>>();
		SslCertificateInfo[] results = new SslCertificateInfo[targets.Count];
		int completed = 0;
		SemaphoreSlim gate = new SemaphoreSlim(8, 8);
		try
		{
			await Task.WhenAll(((IEnumerable<SslEndpointTarget>)targets).Select((Func<SslEndpointTarget, int, Task>)async delegate(SslEndpointTarget target, int index)
			{
				(string, int) key = (target.Host.ToLowerInvariant(), target.Port);
				Lazy<Task<SslCertificateInfo>> orAdd = inFlightByEndpoint.GetOrAdd(key, ((string Host, int Port) _) => new Lazy<Task<SslCertificateInfo>>(async delegate
				{
					await gate.WaitAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
					try
					{
						cancellationToken.ThrowIfCancellationRequested();
						return await VerifyEndpointAsync(target, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
					}
					finally
					{
						gate.Release();
					}
				}, LazyThreadSafetyMode.ExecutionAndPublication));
				SslCertificateInfo[] array = results;
				array[index] = await orAdd.Value.ConfigureAwait(continueOnCapturedContext: false);
				int arg = Interlocked.Increment(ref completed);
				onProgress?.Invoke(arg, targets.Count, target.DisplayHost);
			}).ToArray()).ConfigureAwait(continueOnCapturedContext: false);
			return (from r in results
				orderby r.IsValid, !r.HasCertificate
				select r).ThenBy<SslCertificateInfo, string>((SslCertificateInfo r) => r.Host, StringComparer.OrdinalIgnoreCase).ThenBy((SslCertificateInfo r) => r.Port).ToList();
		}
		finally
		{
			if (gate != null)
			{
				((IDisposable)gate).Dispose();
			}
		}
	}

	private static void CollectEndpointValues(string memberName, object? rawValue, Dictionary<(string Host, int Port), List<SslStackedEndpoint>> grouped, Dictionary<(string Host, int Port), HashSet<(string FieldName, string Url)>> seenPerHost)
	{
		if (rawValue is string rawUrl)
		{
			TryAddEndpoint(memberName, rawUrl, grouped, seenPerHost);
		}
		else
		{
			if (!(rawValue is IEnumerable enumerable))
			{
				return;
			}
			foreach (object item in enumerable)
			{
				if (item is string rawUrl2)
				{
					TryAddEndpoint(memberName, rawUrl2, grouped, seenPerHost);
				}
			}
		}
	}

	private static void TryAddEndpoint(string memberName, string? rawUrl, Dictionary<(string Host, int Port), List<SslStackedEndpoint>> grouped, Dictionary<(string Host, int Port), HashSet<(string FieldName, string Url)>> seenPerHost)
	{
		if (string.IsNullOrWhiteSpace(rawUrl))
		{
			return;
		}
		string text = rawUrl.Trim();
		if (!text.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
		{
			return;
		}
		string rawHost;
		int result2;
		if (Uri.TryCreate(text, UriKind.Absolute, out Uri result) && string.Equals(result.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase))
		{
			rawHost = result.IdnHost;
			result2 = ((result.Port > 0) ? result.Port : 443);
		}
		else
		{
			Match match = HttpsPrefixRegex().Match(text);
			if (!match.Success)
			{
				return;
			}
			rawHost = match.Groups["host"].Value;
			result2 = 443;
			bool flag = match.Groups["port"].Success;
			if (flag)
			{
				bool flag2 = !int.TryParse(match.Groups["port"].Value, NumberStyles.None, CultureInfo.InvariantCulture, out result2);
				if (!flag2)
				{
					bool flag3 = ((result2 < 1 || result2 > 65535) ? true : false);
					flag2 = flag3;
				}
				flag = flag2;
			}
			if (flag)
			{
				return;
			}
		}
		if (TryNormalizePublicHost(rawHost, out string normalizedHost))
		{
			(string, int) key = (normalizedHost, result2);
			if (!grouped.TryGetValue(key, out List<SslStackedEndpoint> value))
			{
				value = (grouped[key] = new List<SslStackedEndpoint>());
				seenPerHost[key] = new HashSet<(string, string)>();
			}
			if (seenPerHost[key].Add((memberName, text)))
			{
				value.Add(new SslStackedEndpoint(memberName, text));
			}
		}
	}

	private static bool TryNormalizePublicHost(string rawHost, out string normalizedHost)
	{
		normalizedHost = string.Empty;
		if (string.IsNullOrWhiteSpace(rawHost))
		{
			return false;
		}
		string text = rawHost.Trim();
		if (text.StartsWith('[') && text.EndsWith(']'))
		{
			string text2 = text;
			text = text2.Substring(1, text2.Length - 1 - 1);
		}
		text = text.TrimEnd('.');
		if (string.IsNullOrWhiteSpace(text) || text.Contains('*') || text.Contains('{') || text.Contains('}') || text.Contains('$'))
		{
			return false;
		}
		if (IPAddress.TryParse(text, out IPAddress address))
		{
			if (IPAddress.IsLoopback(address))
			{
				return false;
			}
			normalizedHost = address.ToString();
			return true;
		}
		string text3;
		try
		{
			text3 = new IdnMapping().GetAscii(text).ToLowerInvariant();
		}
		catch (ArgumentException)
		{
			return false;
		}
		if (!text3.Contains('.'))
		{
			return false;
		}
		if (text3.Equals("localhost", StringComparison.OrdinalIgnoreCase) || text3.Equals("127.0.0.1", StringComparison.OrdinalIgnoreCase) || text3.Equals("fufu.fonts", StringComparison.OrdinalIgnoreCase) || text3.EndsWith(".invalid", StringComparison.OrdinalIgnoreCase) || text3.EndsWith(".local", StringComparison.OrdinalIgnoreCase) || text3.EndsWith(".localhost", StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		normalizedHost = text3;
		return true;
	}

	private static string FormatDisplayHost(string host, int port)
	{
		string text = (host.Contains(':') ? ("[" + host + "]") : host);
		if (port != 443)
		{
			return $"{text}:{port}";
		}
		return text;
	}

	private static void AddDistinct(List<string> list, string message)
	{
		if (!string.IsNullOrWhiteSpace(message) && !list.Contains<string>(message, StringComparer.Ordinal))
		{
			list.Add(message);
		}
	}

	private static SslCertificateInfo BuildResult(SslEndpointTarget target, IPAddress[] resolvedAddresses, string? dnsError, string? viaProxyDisplay, TlsProbeOutcome? outcome, string? connectError)
	{
		List<SslCertificateDetail> list = new List<SslCertificateDetail>();
		string value = FormatResolvedIpDisplay(resolvedAddresses, dnsError, viaProxyDisplay);
		CapturedCertificateData capturedCertificateData = outcome?.Capture;
		if (capturedCertificateData == null)
		{
			string text = outcome?.Error ?? connectError ?? "SslCheck_ErrNoCertificate".GetLocalized();
			string localized = "SslCheck_ConnectFailed".GetLocalized();
			list.Add(new SslCertificateDetail("SslCheck_ValidationStatus".GetLocalized(), localized));
			list.Add(new SslCertificateDetail("SslCheck_ResolvedIp".GetLocalized(), value));
			list.Add(new SslCertificateDetail("SslCheck_FailureReason".GetLocalized(), text));
			list.Add(new SslCertificateDetail("SslCheck_StackedEndpoints".GetLocalized(), FormatStackedEndpoints(target.StackedEndpoints)));
			return new SslCertificateInfo(target.Host, target.Port, target.DisplayHost, target.StackedEndpoints.Count, target.StackedEndpoints, HasCertificate: false, IsValid: false, localized, null, text, list);
		}
		bool flag = capturedCertificateData.ValidationErrors.Count == 0 && outcome?.Error == null;
		List<string> list2 = new List<string>(capturedCertificateData.ValidationErrors);
		if ((object)outcome != null && outcome.Error != null)
		{
			AddDistinct(list2, outcome.Error);
		}
		string text2 = (flag ? "SslCheck_Valid".GetLocalized() : string.Format("SslCheck_Invalid".GetLocalized(), string.Join("; ", list2)));
		list.Add(new SslCertificateDetail("SslCheck_ValidationStatus".GetLocalized(), text2));
		list.Add(new SslCertificateDetail("SslCheck_ResolvedIp".GetLocalized(), value));
		if (!string.IsNullOrWhiteSpace(outcome?.ProtocolDisplay))
		{
			string value2 = (string.IsNullOrWhiteSpace(outcome.CipherSuiteDisplay) ? outcome.ProtocolDisplay : (outcome.ProtocolDisplay + " (" + outcome.CipherSuiteDisplay + ")"));
			list.Add(new SslCertificateDetail("SslCheck_TlsProtocol".GetLocalized(), value2));
		}
		list.Add(new SslCertificateDetail("SslCheck_CertType".GetLocalized(), capturedCertificateData.CertificateType));
		list.Add(new SslCertificateDetail("SslCheck_QuicSupport".GetLocalized(), FormatQuicSupport(outcome?.QuicOutcome)));
		list.Add(new SslCertificateDetail("SslCheck_Subject".GetLocalized(), capturedCertificateData.Subject));
		list.Add(new SslCertificateDetail("SslCheck_Issuer".GetLocalized(), capturedCertificateData.Issuer));
		list.Add(new SslCertificateDetail("SslCheck_CertChain".GetLocalized(), capturedCertificateData.ChainSummary));
		if (!string.IsNullOrWhiteSpace(capturedCertificateData.SanSummary))
		{
			list.Add(new SslCertificateDetail("SslCheck_San".GetLocalized(), capturedCertificateData.SanSummary));
		}
		list.Add(new SslCertificateDetail("PluginSignature_SerialNumber".GetLocalized(), capturedCertificateData.SerialNumber));
		list.Add(new SslCertificateDetail("SslCheck_Sha256Thumbprint".GetLocalized(), capturedCertificateData.Sha256Thumbprint));
		list.Add(new SslCertificateDetail("PluginSignature_ValidFrom".GetLocalized(), capturedCertificateData.NotBeforeUtc.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss")));
		list.Add(new SslCertificateDetail("PluginSignature_ValidTo".GetLocalized(), FormatValidTo(capturedCertificateData.NotBeforeUtc, capturedCertificateData.NotAfterUtc)));
		list.Add(new SslCertificateDetail("PluginSignature_SignatureAlgorithm".GetLocalized(), capturedCertificateData.SignatureAlgorithm));
		list.Add(new SslCertificateDetail("PluginSignature_PublicKey".GetLocalized(), capturedCertificateData.PublicKeyDescription));
		list.Add(new SslCertificateDetail("SslCheck_StackedEndpoints".GetLocalized(), FormatStackedEndpoints(target.StackedEndpoints)));
		return new SslCertificateInfo(target.Host, target.Port, target.DisplayHost, target.StackedEndpoints.Count, target.StackedEndpoints, HasCertificate: true, flag, text2, FormatCertificateSummary(capturedCertificateData, outcome?.QuicOutcome), (list2.Count > 0) ? string.Join("; ", list2) : null, list);
	}

	private static string FormatResolvedIpDisplay(IPAddress[] addresses, string? dnsError, string? viaProxyDisplay)
	{
		string text;
		if (addresses.Length != 0)
		{
			List<string> values = (from ip in addresses
				orderby ip.AddressFamily != AddressFamily.InterNetwork
				select ip.ToString()).Take(6).ToList();
			text = ((addresses.Length > 6) ? string.Format("SslCheck_MoreItemsFormat".GetLocalized(), string.Join(", ", values), addresses.Length) : string.Join(", ", values));
		}
		else
		{
			text = dnsError ?? "SslCheck_NoDnsIp".GetLocalized();
		}
		if (string.IsNullOrWhiteSpace(viaProxyDisplay))
		{
			return text;
		}
		if (addresses.Length == 0)
		{
			return string.Format("SslCheck_ViaProxyOnlyFormat".GetLocalized(), viaProxyDisplay);
		}
		return string.Format("SslCheck_ViaProxyFormat".GetLocalized(), text, viaProxyDisplay);
	}

	private static string FormatStackedEndpoints(IReadOnlyList<SslStackedEndpoint> endpoints)
	{
		return string.Join(Environment.NewLine, endpoints.Select((SslStackedEndpoint endpoint) => endpoint.FieldName + ": " + endpoint.Url));
	}

	private static string FormatValidTo(DateTime notBeforeUtc, DateTime notAfterUtc)
	{
		string arg = notAfterUtc.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss");
		DateTime utcNow = DateTime.UtcNow;
		if (utcNow < notBeforeUtc)
		{
			return string.Format("SslCheck_NotYetValidFormat".GetLocalized(), arg);
		}
		if (utcNow > notAfterUtc)
		{
			int num = Math.Max(0, (int)(utcNow - notAfterUtc).TotalDays);
			return string.Format("SslCheck_ExpiredFormat".GetLocalized(), arg, num);
		}
		int num2 = Math.Max(0, (int)Math.Ceiling((notAfterUtc - utcNow).TotalDays));
		return string.Format("SslCheck_DaysRemainingFormat".GetLocalized(), arg, num2);
	}

	private static string? FormatProtocol(SslProtocols protocol)
	{
		return protocol switch
		{
			SslProtocols.Tls13 => "TLS 1.3", 
			SslProtocols.Tls12 => "TLS 1.2", 
			SslProtocols.Tls11 => "TLS 1.1", 
			SslProtocols.Tls => "TLS 1.0", 
			SslProtocols.None => null, 
			_ => protocol.ToString(), 
		};
	}

	private static string? TryGetCipherSuite(SslStream sslStream)
	{
		try
		{
			return sslStream.NegotiatedCipherSuite.ToString();
		}
		catch
		{
			return null;
		}
	}

	private static string FormatCertificateSummary(CapturedCertificateData capture, QuicProbeOutcome? quic)
	{
		List<string> list = new List<string>(3);
		if (!string.IsNullOrWhiteSpace(capture.IssuerShortName))
		{
			list.Add(capture.IssuerShortName);
		}
		if (!string.IsNullOrWhiteSpace(capture.CertificateTypeCode))
		{
			list.Add(capture.CertificateTypeCode);
		}
		string text = (((object)quic != null && !quic.TimedOut) ? ((!quic.IsSupported) ? "SslCheck_QuicSummary_Unsupported".GetLocalized() : "SslCheck_QuicSummary_Supported".GetLocalized()) : "SslCheck_QuicSummary_Timeout".GetLocalized());
		string item = text;
		list.Add(item);
		return string.Join("  ·  ", list);
	}

	private static string FormatQuicSupport(QuicProbeOutcome? quic)
	{
		if (quic == null || quic.TimedOut)
		{
			return "SslCheck_QuicTimeout".GetLocalized();
		}
		if (quic.IsSupported && !string.IsNullOrWhiteSpace(quic.Summary))
		{
			return string.Format("SslCheck_QuicSupportedFormat".GetLocalized(), quic.Summary);
		}
		return "SslCheck_QuicUnsupported".GetLocalized();
	}

	[GeneratedRegex("(?:^|,)\\s*(?<token>h3(?:-[a-z0-9]+)?\\s*=\\s*\"[^\"]+\")", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
	[GeneratedCode("System.Text.RegularExpressions.Generator", "8.0.14.42015")]
	private static Regex AltSvcH3Regex()
	{
		return _003CRegexGenerator_g_003EFA4DF73EECA42E695AD319D8DAA8435F11D21999C32D412968179D54BD0FE5F38__AltSvcH3Regex_1.Instance;
	}

	private static async Task<SslCertificateInfo> VerifyEndpointAsync(SslEndpointTarget target, CancellationToken cancellationToken)
	{
		IPAddress[] resolvedAddresses = Array.Empty<IPAddress>();
		string dnsError = null;
		if (IPAddress.TryParse(target.Host, out IPAddress address))
		{
			resolvedAddresses = new IPAddress[1] { address };
		}
		else
		{
			using CancellationTokenSource dnsCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
			dnsCts.CancelAfter(DnsTimeout);
			try
			{
				resolvedAddresses = (await Dns.GetHostAddressesAsync(target.Host, dnsCts.Token).ConfigureAwait(continueOnCapturedContext: false)).Distinct().ToArray();
			}
			catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
			{
				dnsError = "SslCheck_ErrTimeout".GetLocalized();
			}
			catch (Exception ex2) when (!(ex2 is OperationCanceledException))
			{
				dnsError = string.Format("SslCheck_ErrDnsFailed".GetLocalized(), ex2.Message);
			}
		}
		TlsProbeOutcome outcome = null;
		string connectError = null;
		string viaProxyDisplay = null;
		if (resolvedAddresses.Length != 0)
		{
			TlsProbeOutcome tlsProbeOutcome = await ProbeDirectAsync(target, resolvedAddresses, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			if (tlsProbeOutcome.Capture != null || tlsProbeOutcome.Error == null)
			{
				outcome = tlsProbeOutcome;
			}
			else
			{
				connectError = tlsProbeOutcome.Error;
			}
		}
		else
		{
			connectError = dnsError ?? string.Format("SslCheck_ErrDnsFailed".GetLocalized(), "SslCheck_NoDnsIp".GetLocalized());
		}
		if ((outcome == null || outcome.Capture == null) && !cancellationToken.IsCancellationRequested && TryGetSystemHttpProxy(target, out Uri proxyUri))
		{
			TlsProbeOutcome tlsProbeOutcome2 = await ProbeViaHttpProxyAsync(target, proxyUri, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			if (tlsProbeOutcome2.Capture != null || outcome == null)
			{
				outcome = tlsProbeOutcome2;
				if (tlsProbeOutcome2.Error != null && tlsProbeOutcome2.Capture == null)
				{
					connectError = tlsProbeOutcome2.Error;
				}
			}
			if (tlsProbeOutcome2.Capture != null)
			{
				viaProxyDisplay = FormatDisplayHost(proxyUri.IdnHost.Trim('[', ']'), proxyUri.Port);
			}
		}
		return BuildResult(target, resolvedAddresses, dnsError, viaProxyDisplay, outcome, connectError);
	}

	private static async Task<TlsProbeOutcome> ProbeDirectAsync(SslEndpointTarget target, IPAddress[] addresses, CancellationToken cancellationToken)
	{
		using CancellationTokenSource timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
		timeoutCts.CancelAfter(ConnectTimeout);
		CapturedCertificateData capture = null;
		try
		{
			using TcpClient tcpClient = new TcpClient();
			await tcpClient.ConnectAsync(addresses, target.Port, timeoutCts.Token).ConfigureAwait(continueOnCapturedContext: false);
			using SslStream sslStream = new SslStream(tcpClient.GetStream(), leaveInnerStreamOpen: false);
			SslClientAuthenticationOptions sslClientAuthenticationOptions = CreateSslOptions(target.Host, delegate(CapturedCertificateData captured)
			{
				capture = captured;
			});
			await sslStream.AuthenticateAsClientAsync(sslClientAuthenticationOptions, timeoutCts.Token).ConfigureAwait(continueOnCapturedContext: false);
			IPAddress remoteAddress = (tcpClient.Client.RemoteEndPoint as IPEndPoint)?.Address;
			return await CompleteTlsProbeAsync(sslStream, target, capture, remoteAddress, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
		{
			throw;
		}
		catch (OperationCanceledException)
		{
			return new TlsProbeOutcome(capture, null, null, null, "SslCheck_ErrTimeout".GetLocalized());
		}
		catch (Exception ex3)
		{
			string error = ex3.InnerException?.Message ?? ex3.Message;
			return new TlsProbeOutcome(capture, null, null, null, error);
		}
	}

	private static async Task<TlsProbeOutcome> ProbeViaHttpProxyAsync(SslEndpointTarget target, Uri proxyUri, CancellationToken cancellationToken)
	{
		using CancellationTokenSource timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
		timeoutCts.CancelAfter(ConnectTimeout);
		CapturedCertificateData capture = null;
		try
		{
			using TcpClient tcpClient = new TcpClient();
			await tcpClient.ConnectAsync(proxyUri.IdnHost.Trim('[', ']'), proxyUri.Port, timeoutCts.Token).ConfigureAwait(continueOnCapturedContext: false);
			NetworkStream networkStream = tcpClient.GetStream();
			string value = (target.Host.Contains(':') ? $"[{target.Host}]:{target.Port}" : $"{target.Host}:{target.Port}");
			StringBuilder stringBuilder = new StringBuilder();
			StringBuilder stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder3 = stringBuilder2;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(19, 1, stringBuilder2);
			handler.AppendLiteral("CONNECT ");
			handler.AppendFormatted(value);
			handler.AppendLiteral(" HTTP/1.1\r\n");
			stringBuilder3.Append(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder4 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(8, 1, stringBuilder2);
			handler.AppendLiteral("Host: ");
			handler.AppendFormatted(value);
			handler.AppendLiteral("\r\n");
			stringBuilder4.Append(ref handler);
			NetworkCredential networkCredential = HttpClient.DefaultProxy.Credentials?.GetCredential(proxyUri, "Basic");
			if (networkCredential != null && !string.IsNullOrEmpty(networkCredential.UserName))
			{
				string value2 = Convert.ToBase64String(Encoding.UTF8.GetBytes(networkCredential.UserName + ":" + networkCredential.Password));
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder5 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(29, 1, stringBuilder2);
				handler.AppendLiteral("Proxy-Authorization: Basic ");
				handler.AppendFormatted(value2);
				handler.AppendLiteral("\r\n");
				stringBuilder5.Append(ref handler);
			}
			stringBuilder.Append("\r\n");
			byte[] bytes = Encoding.ASCII.GetBytes(stringBuilder.ToString());
			await networkStream.WriteAsync(bytes, timeoutCts.Token).ConfigureAwait(continueOnCapturedContext: false);
			await networkStream.FlushAsync(timeoutCts.Token).ConfigureAwait(continueOnCapturedContext: false);
			string text = await ReadHttpHeaderLineAndConsumeHeadersAsync(networkStream, timeoutCts.Token).ConfigureAwait(continueOnCapturedContext: false);
			if (!IsHttpSuccessStatusLine(text))
			{
				return new TlsProbeOutcome(null, null, null, null, text);
			}
			using SslStream sslStream = new SslStream(networkStream, leaveInnerStreamOpen: false);
			SslClientAuthenticationOptions sslClientAuthenticationOptions = CreateSslOptions(target.Host, delegate(CapturedCertificateData captured)
			{
				capture = captured;
			});
			await sslStream.AuthenticateAsClientAsync(sslClientAuthenticationOptions, timeoutCts.Token).ConfigureAwait(continueOnCapturedContext: false);
			return await CompleteTlsProbeAsync(sslStream, target, capture, null, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
		{
			throw;
		}
		catch (OperationCanceledException)
		{
			return new TlsProbeOutcome(capture, null, null, null, "SslCheck_ErrTimeout".GetLocalized());
		}
		catch (Exception ex3)
		{
			string error = ex3.InnerException?.Message ?? ex3.Message;
			return new TlsProbeOutcome(capture, null, null, null, error);
		}
	}

	private static async Task<TlsProbeOutcome> CompleteTlsProbeAsync(SslStream sslStream, SslEndpointTarget target, CapturedCertificateData? capture, IPAddress? remoteAddress, CancellationToken cancellationToken)
	{
		string protocolDisplay = FormatProtocol(sslStream.SslProtocol);
		string cipherSuiteDisplay = TryGetCipherSuite(sslStream);
		return new TlsProbeOutcome(capture, protocolDisplay, cipherSuiteDisplay, await ProbeQuicSupportAsync(sslStream, target, remoteAddress, cancellationToken).ConfigureAwait(continueOnCapturedContext: false), null);
	}

	private static async Task<QuicProbeOutcome> ProbeQuicSupportAsync(SslStream sslStream, SslEndpointTarget target, IPAddress? remoteAddress, CancellationToken cancellationToken)
	{
		(bool GotResponse, bool TimedOut, string? AdvertisedProtocols) altSvc = await ProbeHttpAltSvcAsync(sslStream, target, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		if (!string.IsNullOrWhiteSpace(altSvc.AdvertisedProtocols))
		{
			return new QuicProbeOutcome(IsSupported: true, TimedOut: false, "Alt-Svc: " + altSvc.AdvertisedProtocols);
		}
		if (remoteAddress != null)
		{
			(bool, string) tuple = await ProbeUdpQuicAsync(remoteAddress, target.Port, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			if (!string.IsNullOrWhiteSpace(tuple.Item2))
			{
				return new QuicProbeOutcome(IsSupported: true, TimedOut: false, tuple.Item2);
			}
			if (!altSvc.GotResponse && (altSvc.TimedOut || tuple.Item1))
			{
				return new QuicProbeOutcome(IsSupported: false, TimedOut: true, null);
			}
			return new QuicProbeOutcome(IsSupported: false, TimedOut: false, null);
		}
		return new QuicProbeOutcome(IsSupported: false, altSvc.TimedOut && !altSvc.GotResponse, null);
	}

	private static async Task<(bool GotResponse, bool TimedOut, string? AdvertisedProtocols)> ProbeHttpAltSvcAsync(SslStream sslStream, SslEndpointTarget target, CancellationToken cancellationToken)
	{
		using CancellationTokenSource httpCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
		httpCts.CancelAfter(AltSvcProbeTimeout);
		try
		{
			string text = FormatDisplayHost(target.Host, target.Port);
			string s = "HEAD / HTTP/1.1\r\nHost: " + text + "\r\nUser-Agent: Mozilla/5.0 (Windows NT 10.0; Win64; x64)\r\nAccept: */*\r\nConnection: close\r\n\r\n";
			byte[] bytes = Encoding.ASCII.GetBytes(s);
			await sslStream.WriteAsync(bytes, httpCts.Token).ConfigureAwait(continueOnCapturedContext: false);
			await sslStream.FlushAsync(httpCts.Token).ConfigureAwait(continueOnCapturedContext: false);
			byte[] buffer = new byte[16384];
			int totalRead = 0;
			while (totalRead < 16384)
			{
				int num = await sslStream.ReadAsync(buffer.AsMemory(totalRead, 16384 - totalRead), httpCts.Token).ConfigureAwait(continueOnCapturedContext: false);
				if (num == 0)
				{
					break;
				}
				totalRead += num;
				if (buffer.AsSpan(0, totalRead).IndexOf("\r\n\r\n"u8) >= 0)
				{
					break;
				}
			}
			if (totalRead == 0)
			{
				return (GotResponse: false, TimedOut: false, AdvertisedProtocols: null);
			}
			string text2 = Encoding.Latin1.GetString(buffer, 0, totalRead);
			int num2 = text2.IndexOf("\r\n\r\n", StringComparison.Ordinal);
			if (num2 >= 0)
			{
				text2 = text2.Substring(0, num2);
			}
			string item = ParseAltSvcH3Tokens(text2);
			return (GotResponse: true, TimedOut: false, AdvertisedProtocols: item);
		}
		catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
		{
			throw;
		}
		catch (OperationCanceledException)
		{
			return (GotResponse: false, TimedOut: true, AdvertisedProtocols: null);
		}
		catch
		{
			return (GotResponse: false, TimedOut: false, AdvertisedProtocols: null);
		}
	}

	private static string? ParseAltSvcH3Tokens(string headerSection)
	{
		List<string> list = new List<string>();
		string[] array = headerSection.Split("\r\n", StringSplitOptions.RemoveEmptyEntries);
		foreach (string text in array)
		{
			if (!text.StartsWith("alt-svc:", StringComparison.OrdinalIgnoreCase))
			{
				continue;
			}
			string text2 = text.Substring(8).Trim();
			if (string.IsNullOrWhiteSpace(text2) || text2.Equals("clear", StringComparison.OrdinalIgnoreCase))
			{
				continue;
			}
			foreach (Match item in AltSvcH3Regex().Matches(text2))
			{
				AddDistinct(list, item.Groups["token"].Value.Trim());
			}
		}
		if (list.Count <= 0)
		{
			return null;
		}
		return string.Join(", ", list);
	}

	private static async Task<(bool TimedOut, string? Versions)> ProbeUdpQuicAsync(IPAddress remoteAddress, int port, CancellationToken cancellationToken)
	{
		bool flag = IPAddress.IsLoopback(remoteAddress);
		if (!flag)
		{
			bool flag2 = ((port < 1 || port > 65535) ? true : false);
			flag = flag2;
		}
		if (flag)
		{
			return (TimedOut: false, Versions: null);
		}
		using CancellationTokenSource udpCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
		udpCts.CancelAfter(QuicUdpProbeTimeout);
		try
		{
			using UdpClient udpClient = new UdpClient(remoteAddress.AddressFamily);
			udpClient.Connect(remoteAddress, port);
			byte[] array = new byte[1200];
			array[0] = 192;
			array[1] = 10;
			array[2] = 10;
			array[3] = 10;
			array[4] = 10;
			array[5] = 8;
			RandomNumberGenerator.Fill(array.AsSpan(6, 8));
			array[14] = 8;
			byte[] clientScid = new byte[8];
			RandomNumberGenerator.Fill(clientScid);
			clientScid.CopyTo(array.AsSpan(15, 8));
			await udpClient.SendAsync(array, udpCts.Token).ConfigureAwait(continueOnCapturedContext: false);
			return (TimedOut: false, Versions: ParseQuicVersionNegotiation((await udpClient.ReceiveAsync(udpCts.Token).ConfigureAwait(continueOnCapturedContext: false)).Buffer, clientScid));
		}
		catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
		{
			throw;
		}
		catch (OperationCanceledException)
		{
			return (TimedOut: true, Versions: null);
		}
		catch
		{
			return (TimedOut: false, Versions: null);
		}
	}

	private static string? ParseQuicVersionNegotiation(byte[] data, ReadOnlySpan<byte> expectedDcid)
	{
		if (data.Length < 11 || (data[0] & 0x80) == 0 || data[1] != 0 || data[2] != 0 || data[3] != 0 || data[4] != 0)
		{
			return null;
		}
		int num = data[5];
		if (6 + num >= data.Length)
		{
			return null;
		}
		if (num != expectedDcid.Length || !data.AsSpan(6, num).SequenceEqual(expectedDcid))
		{
			return null;
		}
		int num2 = data[6 + num];
		int num3 = 7 + num + num2;
		if (num3 + 4 > data.Length)
		{
			return null;
		}
		List<string> list = new List<string>();
		for (int i = num3; i + 4 <= data.Length; i += 4)
		{
			uint num4 = BinaryPrimitives.ReadUInt32BigEndian(data.AsSpan(i, 4));
			if (num4 != 0 && (num4 & 0xF0F0F0F) != 168430090)
			{
				AddDistinct(list, num4 switch
				{
					1u => "QUIC v1", 
					1798521807u => "QUIC v2", 
					4278190109u => "QUIC draft-29", 
					_ => $"QUIC 0x{num4:x8}", 
				});
			}
		}
		if (list.Count <= 0)
		{
			return "QUIC";
		}
		return string.Join(", ", list);
	}

	private static bool TryGetSystemHttpProxy(SslEndpointTarget target, out Uri proxyUri)
	{
		proxyUri = null;
		try
		{
			IWebProxy defaultProxy = HttpClient.DefaultProxy;
			Uri uri = new UriBuilder(Uri.UriSchemeHttps, target.Host, target.Port).Uri;
			if (defaultProxy.IsBypassed(uri))
			{
				return false;
			}
			Uri proxy = defaultProxy.GetProxy(uri);
			if (proxy == null || proxy == uri)
			{
				return false;
			}
			if (!string.Equals(proxy.Scheme, Uri.UriSchemeHttp, StringComparison.OrdinalIgnoreCase))
			{
				return false;
			}
			proxyUri = proxy;
			return true;
		}
		catch
		{
			return false;
		}
	}

	private static async Task<string> ReadHttpHeaderLineAndConsumeHeadersAsync(NetworkStream stream, CancellationToken cancellationToken)
	{
		List<byte> buffer = new List<byte>(256);
		byte[] singleByte = new byte[1];
		while (buffer.Count < 16384)
		{
			if (await stream.ReadAsync(singleByte.AsMemory(0, 1), cancellationToken).ConfigureAwait(continueOnCapturedContext: false) == 0)
			{
				throw new IOException("Proxy closed connection before completing CONNECT handshake.");
			}
			buffer.Add(singleByte[0]);
			int count = buffer.Count;
			if (count >= 4 && buffer[count - 4] == 13 && buffer[count - 3] == 10 && buffer[count - 2] == 13 && buffer[count - 1] == 10)
			{
				break;
			}
		}
		string text = Encoding.ASCII.GetString(buffer.ToArray());
		int num = text.IndexOf("\r\n", StringComparison.Ordinal);
		return (num >= 0) ? text.Substring(0, num) : text.Trim();
	}

	private static bool IsHttpSuccessStatusLine(string statusLine)
	{
		if (string.IsNullOrWhiteSpace(statusLine))
		{
			return false;
		}
		string[] array = statusLine.Split(' ', StringSplitOptions.RemoveEmptyEntries);
		if (array.Length >= 2 && array[0].StartsWith("HTTP/", StringComparison.OrdinalIgnoreCase) && int.TryParse(array[1], NumberStyles.None, CultureInfo.InvariantCulture, out var result))
		{
			if (result >= 200)
			{
				return result < 300;
			}
			return false;
		}
		return false;
	}
}
