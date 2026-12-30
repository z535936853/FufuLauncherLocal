using System;
using System.Runtime.InteropServices;

namespace FufuLauncher.Services.CodeSigning;

public static class WinTrustInterop
{
	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	private struct WinTrustFileInfo
	{
		public uint StructSize;

		public nint FilePath;

		public nint FileHandle;

		public nint KnownSubject;
	}

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	private struct WinTrustData
	{
		public uint StructSize;

		public nint PolicyCallbackData;

		public nint SipClientData;

		public uint UiChoice;

		public uint RevocationChecks;

		public uint UnionChoice;

		public nint FileInfo;

		public uint StateAction;

		public nint StateData;

		public nint UrlReference;

		public uint ProvFlags;

		public uint UiContext;
	}

	public const uint TRUST_E_NOSIGNATURE = 2148204800u;

	public const uint TRUST_E_BAD_DIGEST = 2148098064u;

	public const uint CERT_E_EXPIRED = 2148204801u;

	public const uint CERT_E_UNTRUSTEDTESTROOT = 2148204802u;

	public const uint CERT_E_CHAINING = 2148204810u;

	public const uint CERT_E_REVOKED = 2148204812u;

	public const uint CERT_E_UNTRUSTEDROOT = 2148204809u;

	private const uint WTD_UI_NONE = 2u;

	private const uint WTD_REVOKE_NONE = 0u;

	private const uint WTD_CHOICE_FILE = 1u;

	private const uint WTD_STATEACTION_IGNORE = 0u;

	private const uint WTD_REVOCATION_CHECK_NONE = 16u;

	private const uint WTD_CACHE_ONLY_URL_RETRIEVAL = 4096u;

	private static readonly Guid WINTRUST_ACTION_GENERIC_VERIFY_V2 = new Guid("00AAC56B-CD44-11d0-8CC2-00C04FC295EE");

	[DllImport("wintrust.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
	private static extern uint WinVerifyTrust(nint hwnd, [MarshalAs(UnmanagedType.LPStruct)] Guid actionId, nint data);

	public static bool IsContentDigestVerified(uint trustResult)
	{
		bool flag = trustResult == 0;
		if (!flag)
		{
			bool flag2 = (((uint)((int)trustResult - -2146762495) <= 1u || (uint)((int)trustResult - -2146762487) <= 1u || trustResult == 2148204812u) ? true : false);
			flag = flag2;
		}
		return flag;
	}

	public static uint VerifyFileIntegrity(string filePath)
	{
		nint num = IntPtr.Zero;
		nint num2 = IntPtr.Zero;
		nint num3 = IntPtr.Zero;
		try
		{
			num = Marshal.StringToHGlobalUni(filePath);
			WinTrustFileInfo structure = new WinTrustFileInfo
			{
				StructSize = (uint)Marshal.SizeOf<WinTrustFileInfo>(),
				FilePath = num,
				FileHandle = IntPtr.Zero,
				KnownSubject = IntPtr.Zero
			};
			num2 = Marshal.AllocHGlobal(Marshal.SizeOf<WinTrustFileInfo>());
			Marshal.StructureToPtr(structure, num2, fDeleteOld: false);
			WinTrustData structure2 = new WinTrustData
			{
				StructSize = (uint)Marshal.SizeOf<WinTrustData>(),
				PolicyCallbackData = IntPtr.Zero,
				SipClientData = IntPtr.Zero,
				UiChoice = 2u,
				RevocationChecks = 0u,
				UnionChoice = 1u,
				FileInfo = num2,
				StateAction = 0u,
				StateData = IntPtr.Zero,
				UrlReference = IntPtr.Zero,
				ProvFlags = 4112u,
				UiContext = 0u
			};
			num3 = Marshal.AllocHGlobal(Marshal.SizeOf<WinTrustData>());
			Marshal.StructureToPtr(structure2, num3, fDeleteOld: false);
			return WinVerifyTrust(IntPtr.Zero, WINTRUST_ACTION_GENERIC_VERIFY_V2, num3);
		}
		catch (Exception)
		{
			return 2148204800u;
		}
		finally
		{
			if (num3 != IntPtr.Zero)
			{
				Marshal.FreeHGlobal(num3);
			}
			if (num2 != IntPtr.Zero)
			{
				Marshal.FreeHGlobal(num2);
			}
			if (num != IntPtr.Zero)
			{
				Marshal.FreeHGlobal(num);
			}
		}
	}
}
