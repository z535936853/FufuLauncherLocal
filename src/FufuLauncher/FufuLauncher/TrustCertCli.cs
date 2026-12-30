using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using FufuLauncher.Helpers;
using FufuLauncher.Services.CodeSigning;

namespace FufuLauncher;

public static class TrustCertCli
{
	private const int AttachParentProcess = -1;

	[DllImport("kernel32.dll")]
	private static extern bool AttachConsole(int processId);

	public static bool IsTrustCertCommand(string[] args)
	{
		if (args.Length != 0)
		{
			return string.Equals(args[0], "--trust-cert", StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	public static bool IsTrustDiagCommand(string[] args)
	{
		if (args.Length != 0)
		{
			return string.Equals(args[0], "--trust-diag", StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	public static int Run(string[] args)
	{
		string text = ((args.Length > 1) ? args[1].ToLowerInvariant() : string.Empty);
		string text2 = ((args.Length > 2 && !args[2].StartsWith("--", StringComparison.Ordinal)) ? args[2] : "user");
		string option = GetOption(args, "--result-file");
		CodeSigningTrustService codeSigningTrustService = new CodeSigningTrustService();
		try
		{
			TrustOperationResult trustOperationResult;
			switch (text)
			{
			case "install":
			case "uninstall":
			{
				TrustStoreScope scope = (text2.Equals("machine", StringComparison.OrdinalIgnoreCase) ? TrustStoreScope.LocalMachine : TrustStoreScope.CurrentUser);
				trustOperationResult = ((text == "install") ? codeSigningTrustService.InstallRoot(scope) : codeSigningTrustService.UninstallRoot(scope));
				break;
			}
			case "status":
			{
				TrustServiceStatus status = codeSigningTrustService.GetStatus();
				trustOperationResult = new TrustOperationResult
				{
					Ok = status.PackageVerified,
					Message = JsonSerializer.Serialize(status, new JsonSerializerOptions
					{
						WriteIndented = true
					})
				};
				break;
			}
			case "sync":
			{
				string option2 = GetOption(args, "--url");
				trustOperationResult = codeSigningTrustService.SyncFromEndpointAsync(option2).GetAwaiter().GetResult();
				break;
			}
			default:
				trustOperationResult = new TrustOperationResult
				{
					Ok = false,
					Message = string.Format("ModTrust_UnknownAction_Format".GetLocalized(), text)
				};
				break;
			}
			WriteResult(option, trustOperationResult);
			WriteConsole($"{(trustOperationResult.Ok ? "OK" : "FAIL")} {text} {text2}: {trustOperationResult.Message}");
			return (!trustOperationResult.Ok) ? 2 : 0;
		}
		catch (Exception ex)
		{
			TrustOperationResult result = new TrustOperationResult
			{
				Ok = false,
				Message = ex.ToString()
			};
			WriteResult(option, result);
			WriteConsole("FAIL " + text + ": " + ex.Message);
			return 1;
		}
	}

	public static int RunDiagnostics(string[] args)
	{
		StringBuilder stringBuilder = new StringBuilder();
		string text = GetOption(args, "--out") ?? Path.Combine(Path.GetTempPath(), "fufu-trust-diag.txt");
		CodeSigningTrustService codeSigningTrustService = new CodeSigningTrustService();
		TrustServiceStatus status = codeSigningTrustService.GetStatus();
		VerifiedTrustPackage package = codeSigningTrustService.GetPackage(forceReload: true);
		stringBuilder.AppendLine("FufuLauncher Code Signing Trust Diagnostics");
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder3 = stringBuilder2;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(23, 1, stringBuilder2);
		handler.AppendLiteral("Time                 : ");
		handler.AppendFormatted(DateTimeOffset.Now, "u");
		stringBuilder3.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder4 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(23, 1, stringBuilder2);
		handler.AppendLiteral("Pinned root file     : ");
		handler.AppendFormatted(CodeSigningTrustService.PinnedRootCertificatePath ?? "(not shipped with the app)");
		stringBuilder4.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder5 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(23, 1, stringBuilder2);
		handler.AppendLiteral("Pinned root SHA-256  : ");
		handler.AppendFormatted(status.PinnedRootThumbprintSha256 ?? "(none)");
		stringBuilder5.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder6 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(23, 1, stringBuilder2);
		handler.AppendLiteral("Trust package dir    : ");
		handler.AppendFormatted(status.PackageDirectory ?? "(none)");
		stringBuilder6.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder7 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(24, 2, stringBuilder2);
		handler.AppendLiteral("Package verified     : ");
		handler.AppendFormatted(status.PackageVerified ? "yes" : "no");
		handler.AppendLiteral(" ");
		handler.AppendFormatted(status.PackageError);
		stringBuilder7.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder8 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(23, 1, stringBuilder2);
		handler.AppendLiteral("Root subject         : ");
		handler.AppendFormatted(status.RootSubject ?? "(none)");
		stringBuilder8.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder9 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(23, 1, stringBuilder2);
		handler.AppendLiteral("Root SHA-256         : ");
		handler.AppendFormatted(status.RootThumbprintSha256 ?? "(none)");
		stringBuilder9.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder10 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(23, 1, stringBuilder2);
		handler.AppendLiteral("Root not after       : ");
		handler.AppendFormatted(status.RootNotAfter, "u");
		stringBuilder10.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder11 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(23, 1, stringBuilder2);
		handler.AppendLiteral("Revoked entries      : ");
		handler.AppendFormatted(status.RevokedCount);
		stringBuilder11.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder12 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(23, 1, stringBuilder2);
		handler.AppendLiteral("Installed (user)     : ");
		handler.AppendFormatted(status.InstalledForCurrentUser);
		stringBuilder12.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder13 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(23, 1, stringBuilder2);
		handler.AppendLiteral("Installed (machine)  : ");
		handler.AppendFormatted(status.InstalledForLocalMachine);
		stringBuilder13.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder14 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(23, 1, stringBuilder2);
		handler.AppendLiteral("Sync endpoint        : ");
		handler.AppendFormatted(status.SyncEndpoint);
		stringBuilder14.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder15 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(23, 1, stringBuilder2);
		handler.AppendLiteral("Trust mode           : ");
		handler.AppendFormatted(ModTrustGate.ReadMode());
		stringBuilder15.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder16 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(23, 1, stringBuilder2);
		handler.AppendLiteral("Trust policy file    : ");
		handler.AppendFormatted(ModTrustGate.PolicyFilePath);
		stringBuilder16.AppendLine(ref handler);
		stringBuilder.AppendLine();
		List<string> options = GetOptions(args, "--file");
		bool flag = true;
		foreach (string item in options)
		{
			ModTrustResult modTrustResult = CodeSignatureVerifier.VerifyFile(item, package);
			flag &= modTrustResult.IsAllowed;
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder17 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(23, 1, stringBuilder2);
			handler.AppendLiteral("File                 : ");
			handler.AppendFormatted(item);
			stringBuilder17.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder18 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(23, 1, stringBuilder2);
			handler.AppendLiteral("  Status             : ");
			handler.AppendFormatted(modTrustResult.Status);
			stringBuilder18.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder19 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(23, 1, stringBuilder2);
			handler.AppendLiteral("  Signer             : ");
			handler.AppendFormatted(modTrustResult.SignerSubject);
			stringBuilder19.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder20 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(23, 1, stringBuilder2);
			handler.AppendLiteral("  Signer ID          : ");
			handler.AppendFormatted(modTrustResult.SignerId ?? "(none)");
			stringBuilder20.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder21 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(23, 1, stringBuilder2);
			handler.AppendLiteral("  Serial number      : ");
			handler.AppendFormatted(modTrustResult.SerialNumberHex);
			stringBuilder21.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder22 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(23, 1, stringBuilder2);
			handler.AppendLiteral("  OS chain trusted   : ");
			handler.AppendFormatted(modTrustResult.OsChainTrusted);
			stringBuilder22.AppendLine(ref handler);
			foreach (string detail in modTrustResult.Details)
			{
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder23 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(4, 1, stringBuilder2);
				handler.AppendLiteral("  - ");
				handler.AppendFormatted(detail);
				stringBuilder23.AppendLine(ref handler);
			}
			stringBuilder.AppendLine();
		}
		string text2 = stringBuilder.ToString();
		try
		{
			File.WriteAllText(text, text2, Encoding.UTF8);
		}
		catch (Exception)
		{
		}
		WriteConsole(text2);
		WriteConsole("Report written to: " + text);
		if (!(options.Count == 0 || flag))
		{
			return 3;
		}
		return 0;
	}

	private static void WriteResult(string? path, TrustOperationResult result)
	{
		if (string.IsNullOrWhiteSpace(path))
		{
			return;
		}
		try
		{
			File.WriteAllText(path, JsonSerializer.Serialize(new
			{
				ok = result.Ok,
				message = result.Message,
				needsElevation = result.NeedsElevation,
				timestampUtc = DateTimeOffset.UtcNow.ToString("O")
			}, new JsonSerializerOptions
			{
				WriteIndented = true
			}));
		}
		catch (Exception)
		{
		}
	}

	private static void WriteConsole(string message)
	{
		AttachConsole(-1);
		try
		{
			Console.Out.WriteLine(message);
			Console.Out.Flush();
		}
		catch (Exception)
		{
		}
	}

	private static string? GetOption(string[] args, string name)
	{
		for (int i = 0; i < args.Length - 1; i++)
		{
			if (string.Equals(args[i], name, StringComparison.OrdinalIgnoreCase))
			{
				return args[i + 1];
			}
		}
		return null;
	}

	private static List<string> GetOptions(string[] args, string name)
	{
		List<string> list = new List<string>();
		for (int i = 0; i < args.Length - 1; i++)
		{
			if (string.Equals(args[i], name, StringComparison.OrdinalIgnoreCase))
			{
				list.Add(args[i + 1]);
			}
		}
		return list;
	}
}
