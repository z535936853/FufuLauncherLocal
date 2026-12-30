using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using FufuLauncher.Helpers;

namespace FufuLauncher.Services.CodeSigning;

public static class CodeSigningPolicy
{
	public const string CodeSigningEku = "1.3.6.1.5.5.7.3.3";

	public const string AnyExtendedKeyUsage = "2.5.29.37.0";

	public const string CaBrowserForumPolicyArc = "2.23.140";

	public const string SignerIdOuPrefixDefault = "SignerId-";

	public const int MaxLeafValidityDaysDefault = 1185;

	public static bool IsCaBrowserForumPolicyOid(string? oid)
	{
		if (!string.IsNullOrWhiteSpace(oid))
		{
			if (!oid.Equals("2.23.140", StringComparison.Ordinal))
			{
				return oid.StartsWith("2.23.140.", StringComparison.Ordinal);
			}
			return true;
		}
		return false;
	}

	public static string? TryReadSignerId(X509Certificate2 certificate, string prefix)
	{
		try
		{
			foreach (X500RelativeDistinguishedName item in certificate.SubjectName.EnumerateRelativeDistinguishedNames())
			{
				if (!(item.GetSingleElementType().Value != "2.5.4.11"))
				{
					string singleElementValue = item.GetSingleElementValue();
					if (singleElementValue != null && singleElementValue.StartsWith(prefix, StringComparison.Ordinal))
					{
						return singleElementValue.Substring(prefix.Length);
					}
				}
			}
		}
		catch (Exception)
		{
		}
		return null;
	}

	public static bool IsLeafPolicyCompliant(X509Certificate2 leaf, int maxValidityDays, out IReadOnlyList<string> violations)
	{
		List<string> list = new List<string>();
		string[] array = (from Oid o in leaf.Extensions.OfType<X509EnhancedKeyUsageExtension>().FirstOrDefault()?.EnhancedKeyUsages
			select o.Value into v
			where !string.IsNullOrEmpty(v)
			select v).ToArray() ?? Array.Empty<string>();
		if (array.Length == 0)
		{
			list.Add("ModTrust_Policy_NoEku".GetLocalized());
		}
		else
		{
			string[] array2 = array;
			foreach (string text in array2)
			{
				if (!(text == "1.3.6.1.5.5.7.3.3"))
				{
					list.Add((text == "2.5.29.37.0") ? "ModTrust_Policy_AnyEku".GetLocalized() : string.Format("ModTrust_Policy_NonCodeEku_Format".GetLocalized(), text));
				}
			}
		}
		X509BasicConstraintsExtension x509BasicConstraintsExtension = leaf.Extensions.OfType<X509BasicConstraintsExtension>().FirstOrDefault();
		if (x509BasicConstraintsExtension != null && x509BasicConstraintsExtension.CertificateAuthority)
		{
			list.Add("ModTrust_Policy_IsCa".GetLocalized());
		}
		X509KeyUsageExtension x509KeyUsageExtension = leaf.Extensions.OfType<X509KeyUsageExtension>().FirstOrDefault();
		if (x509KeyUsageExtension != null)
		{
			if ((x509KeyUsageExtension.KeyUsages & X509KeyUsageFlags.KeyCertSign) != X509KeyUsageFlags.None)
			{
				list.Add("ModTrust_Policy_KeyCertSign".GetLocalized());
			}
			if ((x509KeyUsageExtension.KeyUsages & X509KeyUsageFlags.DigitalSignature) == 0)
			{
				list.Add("ModTrust_Policy_NoDigitalSig".GetLocalized());
			}
		}
		foreach (X509Extension extension in leaf.Extensions)
		{
			string text2 = extension.Oid?.Value;
			if (text2 != null && IsCaBrowserForumPolicyOid(text2))
			{
				list.Add(string.Format("ModTrust_Policy_CabForumOid_Format".GetLocalized(), text2));
			}
		}
		double totalDays = (leaf.NotAfter - leaf.NotBefore).TotalDays;
		if (totalDays > (double)(maxValidityDays + 1))
		{
			list.Add(string.Format("ModTrust_Policy_ValidityExceeded_Format".GetLocalized(), totalDays, maxValidityDays));
		}
		violations = list;
		return list.Count == 0;
	}
}
