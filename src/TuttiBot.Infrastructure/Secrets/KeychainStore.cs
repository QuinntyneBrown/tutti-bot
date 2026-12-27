using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.Text;
using TuttiBot.Application.Secrets;

namespace TuttiBot.Infrastructure.Secrets;

/// <summary>Secrets in the default keychain, or the file given (L2-050). A locked one is refused.</summary>
[SupportedOSPlatform("macos")]
public sealed class KeychainStore(string? path = null) : ISecretStore
{
    private const string Security = "/System/Library/Frameworks/Security.framework/Security";
    private const int NoSuchKeychain = -25294;
    private const int ItemNotFound = -25300;
    private const uint Unlocked = 1;
    private static readonly byte[] Account = "TuttiBot"u8.ToArray();

    public string? Get(string name)
    {
        string? value = null;
        Use(name, (_, _, item, secret) => value = item == 0 ? null : Encoding.UTF8.GetString(secret));
        return value;
    }

    public void Set(string name, string value) => Use(name, (keychain, service, item, _) =>
    {
        var secret = Encoding.UTF8.GetBytes(value);
        Check(item == 0
            ? SecKeychainAddGenericPassword(
                keychain, (uint)service.Length, service, (uint)Account.Length, Account, (uint)secret.Length, secret, 0)
            : SecKeychainItemModifyAttributesAndData(item, 0, (uint)secret.Length, secret));
    });

    public void Delete(string name) => Use(name, (_, _, item, _) =>
    {
        if (item != 0)
        {
            Check(SecKeychainItemDelete(item));
        }
    });

    private void Use(string name, Action<nint, byte[], nint, byte[]> use)
    {
        nint keychain = 0, item = 0, password = 0;
        try
        {
            if (path is not null)
            {
                Check(SecKeychainOpen(path, out keychain));
            }

            Check(SecKeychainGetStatus(keychain, out var status));
            if ((status & Unlocked) == 0)
            {
                throw new SecretStoreUnavailableException("The keychain is locked.");
            }

            var service = Encoding.UTF8.GetBytes(name);
            var found = SecKeychainFindGenericPassword(
                keychain, (uint)service.Length, service, (uint)Account.Length, Account,
                out var length, out password, out item);
            var secret = Array.Empty<byte>();
            if (found != ItemNotFound)
            {
                Check(found);
                secret = new byte[length];
                Marshal.Copy(password, secret, 0, secret.Length);
            }

            use(keychain, service, item, secret);
        }
        finally
        {
            if (password != 0)
            {
                _ = SecKeychainItemFreeContent(0, password);
            }

            if (item != 0)
            {
                CFRelease(item);
            }

            if (keychain != 0)
            {
                CFRelease(keychain);
            }
        }
    }

    private static void Check(int result)
    {
        if (result != 0)
        {
            throw new SecretStoreUnavailableException(result == NoSuchKeychain
                ? "The keychain cannot be found."
                : $"The keychain refused the request (error {result}).");
        }
    }

    // The file keychain calls. Apple's newer keychain needs a signed program with entitlements.
    [DllImport(Security)]
    private static extern int SecKeychainOpen([MarshalAs(UnmanagedType.LPUTF8Str)] string path, out nint keychain);
    [DllImport(Security)]
    private static extern int SecKeychainGetStatus(nint keychain, out uint status);
    [DllImport(Security)]
    private static extern int SecKeychainFindGenericPassword(
        nint keychain, uint nameLength, byte[] name, uint userLength, byte[] user,
        out uint passwordLength, out nint password, out nint item);
    [DllImport(Security)]
    private static extern int SecKeychainAddGenericPassword(
        nint keychain, uint nameLength, byte[] name, uint userLength, byte[] user,
        uint passwordLength, byte[] password, nint item);
    [DllImport(Security)]
    private static extern int SecKeychainItemModifyAttributesAndData(nint item, nint attributes, uint length, byte[] data);
    [DllImport(Security)]
    private static extern int SecKeychainItemDelete(nint item);
    [DllImport(Security)]
    private static extern int SecKeychainItemFreeContent(nint attributes, nint data);
    [DllImport("/System/Library/Frameworks/CoreFoundation.framework/CoreFoundation")]
    private static extern void CFRelease(nint reference);
}
