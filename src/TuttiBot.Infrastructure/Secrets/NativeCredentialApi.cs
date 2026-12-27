using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace TuttiBot.Infrastructure.Secrets;

/// <summary>Generic credentials of the signed-in user, kept on this computer and not roamed.</summary>
[SupportedOSPlatform("windows")]
public sealed class NativeCredentialApi : ICredentialApi
{
    private const uint Generic = 1;
    private const uint LocalMachine = 2;

    public int Read(string target, out byte[] secret)
    {
        secret = [];
        if (!CredReadW(target, Generic, 0, out var found))
        {
            return Marshal.GetLastPInvokeError();
        }

        try
        {
            var record = Marshal.PtrToStructure<CredentialRecord>(found);
            secret = new byte[record.BlobSize];
            if (record.BlobSize > 0)
            {
                Marshal.Copy(record.Blob, secret, 0, secret.Length);
            }

            return 0;
        }
        finally
        {
            CredFree(found);
        }
    }

    public int Write(string target, byte[] secret)
    {
        nint name = 0, user = 0;
        var pinned = GCHandle.Alloc(secret, GCHandleType.Pinned);
        try
        {
            name = Marshal.StringToHGlobalUni(target);
            user = Marshal.StringToHGlobalUni("TuttiBot");
            var record = new CredentialRecord
            {
                Type = Generic,
                TargetName = name,
                BlobSize = (uint)secret.Length,
                Blob = pinned.AddrOfPinnedObject(),
                Persist = LocalMachine,
                UserName = user,
            };
            return CredWriteW(in record, 0) ? 0 : Marshal.GetLastPInvokeError();
        }
        finally
        {
            pinned.Free();
            Marshal.FreeHGlobal(name);
            Marshal.FreeHGlobal(user);
        }
    }

    public int Delete(string target) => CredDeleteW(target, Generic, 0) ? 0 : Marshal.GetLastPInvokeError();

    [DllImport("advapi32", SetLastError = true)]
    private static extern bool CredReadW(
        [MarshalAs(UnmanagedType.LPWStr)] string target, uint type, uint flags, out nint credential);

    [DllImport("advapi32", SetLastError = true)]
    private static extern bool CredWriteW(in CredentialRecord credential, uint flags);

    [DllImport("advapi32", SetLastError = true)]
    private static extern bool CredDeleteW([MarshalAs(UnmanagedType.LPWStr)] string target, uint type, uint flags);

    [DllImport("advapi32")]
    private static extern void CredFree(nint buffer);
}
