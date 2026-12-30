using System;
using System.IO;
using System.Text.Json;
using FufuLauncher.Helpers;

namespace FufuLauncher.Services.CodeSigning;

public sealed class ModTrustGate
{
	private const string PolicyFileName = "trust-policy.json";

	private const string LegacyPolicyFileName = "mod-trust-policy.json";

	private static readonly object FileLock = new object();

	private readonly Func<string, ModTrustResult> _verify;

	public static string PolicyFilePath => Path.Combine(AppPaths.SettingsDir, "trust-policy.json");

	private static string LegacyPolicyFilePath => Path.Combine(AppPaths.SettingsDir, "mod-trust-policy.json");

	public ModTrustGate(CodeSigningTrustService trust)
	{
		ArgumentNullException.ThrowIfNull(trust, "trust");
		_verify = (string filePath) => CodeSignatureVerifier.VerifyFile(filePath, trust.GetPackage());
	}

	internal ModTrustGate(Func<string, ModTrustResult> verify)
	{
		ArgumentNullException.ThrowIfNull(verify, "verify");
		_verify = verify;
	}

	public static ModTrustEnforcement ReadMode()
	{
		try
		{
			string text = (File.Exists(PolicyFilePath) ? PolicyFilePath : (File.Exists(LegacyPolicyFilePath) ? LegacyPolicyFilePath : null));
			if (text == null)
			{
				return ModTrustEnforcement.Off;
			}
			using JsonDocument jsonDocument = JsonDocument.Parse(File.ReadAllText(text));
			if (jsonDocument.RootElement.TryGetProperty("mode", out var value))
			{
				if (value.ValueKind == JsonValueKind.Number && value.TryGetInt32(out var value2) && Enum.IsDefined(typeof(ModTrustEnforcement), value2))
				{
					return (ModTrustEnforcement)value2;
				}
				if (value.ValueKind == JsonValueKind.String && Enum.TryParse<ModTrustEnforcement>(value.GetString(), ignoreCase: true, out var result) && Enum.IsDefined(result))
				{
					return result;
				}
			}
		}
		catch (Exception)
		{
		}
		return ModTrustEnforcement.Off;
	}

	public static void WriteMode(ModTrustEnforcement mode)
	{
		TryWriteMode(mode);
	}

	public static bool TryWriteMode(ModTrustEnforcement mode)
	{
		lock (FileLock)
		{
			try
			{
				Directory.CreateDirectory(AppPaths.SettingsDir);
				string contents = JsonSerializer.Serialize(new
				{
					mode = mode.ToString(),
					updatedUtc = DateTimeOffset.UtcNow.ToString("O"),
					note = "Off=跳过校验 Warn=仅提示 Enforce=拦截（仅平台签发且符合策略的 DLL 可加载）"
				}, new JsonSerializerOptions
				{
					WriteIndented = true
				});
				string text = PolicyFilePath + ".tmp";
				File.WriteAllText(text, contents);
				if (File.Exists(PolicyFilePath))
				{
					File.Replace(text, PolicyFilePath, null, ignoreMetadataErrors: true);
				}
				else
				{
					File.Move(text, PolicyFilePath);
				}
				return true;
			}
			catch (Exception)
			{
				return false;
			}
		}
	}

	public ModTrustResult Evaluate(string filePath)
	{
		return _verify(filePath);
	}

	public ModTrustDecision EvaluateForLoading(string filePath, ModTrustEnforcement? modeOverride = null)
	{
		ModTrustEnforcement modTrustEnforcement = modeOverride ?? ReadMode();
		if (modTrustEnforcement == ModTrustEnforcement.Off)
		{
			return new ModTrustDecision
			{
				Allowed = true,
				Result = new ModTrustResult
				{
					FilePath = filePath,
					Status = ModTrustStatus.VerificationSkipped
				},
				Mode = modTrustEnforcement,
				Reason = "ModTrust_ReasonSkipped".GetLocalized()
			};
		}
		ModTrustResult modTrustResult = Evaluate(filePath);
		bool flag;
		if (modTrustEnforcement == ModTrustEnforcement.Warn)
		{
			flag = true;
		}
		else
		{
			ModTrustStatus status = modTrustResult.Status;
			bool flag2 = ((status == ModTrustStatus.TrustedPlatform || status == ModTrustStatus.TrustedAllowlisted) ? true : false);
			flag = flag2;
		}
		bool allowed = flag;
		string reason = Describe(modTrustResult, modTrustEnforcement);
		return new ModTrustDecision
		{
			Allowed = allowed,
			Result = modTrustResult,
			Mode = modTrustEnforcement,
			Reason = reason
		};
	}

	public static string Describe(ModTrustResult result, ModTrustEnforcement mode)
	{
		string arg = (string.IsNullOrWhiteSpace(result.SignerSubject) ? "ModTrust_UnsignedMarker".GetLocalized() : (result.SignerSubject + (string.IsNullOrWhiteSpace(result.SignerId) ? string.Empty : string.Format("ModTrust_SignerIdSuffix_Format".GetLocalized(), result.SignerId))));
		return result.Status switch
		{
			ModTrustStatus.VerificationSkipped => "ModTrust_ReasonSkipped".GetLocalized(), 
			ModTrustStatus.TrustedPlatform => string.Format("ModTrust_ReasonTrustedPlatform_Format".GetLocalized(), arg), 
			ModTrustStatus.TrustedAllowlisted => string.Format("ModTrust_ReasonTrustedAllowlisted_Format".GetLocalized(), arg), 
			ModTrustStatus.Unsigned => "ModTrust_ReasonUnsigned".GetLocalized(), 
			ModTrustStatus.Tampered => "ModTrust_ReasonTampered".GetLocalized(), 
			ModTrustStatus.Revoked => string.Format("ModTrust_ReasonRevoked_Format".GetLocalized(), arg), 
			ModTrustStatus.PolicyViolation => string.Format("ModTrust_ReasonPolicyViolation_Format".GetLocalized(), arg), 
			ModTrustStatus.PackageUnavailable => (mode == ModTrustEnforcement.Enforce) ? "ModTrust_ReasonPkgUnavailableEnforce".GetLocalized() : "ModTrust_ReasonPkgUnavailableWarn".GetLocalized(), 
			_ => string.Format("ModTrust_ReasonFailed_Format".GetLocalized(), arg), 
		};
	}
}
