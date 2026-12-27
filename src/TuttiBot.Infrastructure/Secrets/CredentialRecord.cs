using System.Runtime.InteropServices;

namespace TuttiBot.Infrastructure.Secrets;

[StructLayout(LayoutKind.Sequential)]
public struct CredentialRecord
{
    public uint Flags, Type;
    public nint TargetName, Comment;
    public uint LastWrittenLow, LastWrittenHigh, BlobSize;
    public nint Blob;
    public uint Persist, AttributeCount;
    public nint Attributes, TargetAlias, UserName;
}
