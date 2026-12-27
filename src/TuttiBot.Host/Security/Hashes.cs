using System.Buffers.Text;
using System.Security.Cryptography;
using System.Text;

namespace TuttiBot.Host.Security;

public static class Hashes
{
    /// <summary>32 random bytes as URL-safe text.</summary>
    public static string NewSecret() => Base64Url.EncodeToString(RandomNumberGenerator.GetBytes(32));

    public static string Of(string value) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value)));

    public static bool Match(string left, string right) =>
        CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(left), Encoding.UTF8.GetBytes(right));
}
