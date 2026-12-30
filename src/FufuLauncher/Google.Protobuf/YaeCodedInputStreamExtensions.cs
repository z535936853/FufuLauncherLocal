using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Google.Protobuf;

[EditorBrowsable(EditorBrowsableState.Never)]
internal static class YaeCodedInputStreamExtensions
{
	[UnsafeAccessor(UnsafeAccessorKind.Method)]
	private static extern byte[] ReadRawBytes(CodedInputStream stream, int size);

	public static CodedInputStream ReadLengthDelimitedAsStream(this CodedInputStream stream)
	{
		return new CodedInputStream(ReadRawBytes(stream, stream.ReadLength()));
	}
}
