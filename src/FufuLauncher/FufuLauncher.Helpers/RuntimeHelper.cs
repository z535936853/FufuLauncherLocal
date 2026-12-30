using System.Runtime.InteropServices;
using System.Text;

namespace FufuLauncher.Helpers;

public class RuntimeHelper
{
	public static bool IsMSIX
	{
		get
		{
			int packageFullNameLength = 0;
			return (long)GetCurrentPackageFullName(ref packageFullNameLength, null) != 15700;
		}
	}

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern int GetCurrentPackageFullName(ref int packageFullNameLength, StringBuilder? packageFullName);
}
