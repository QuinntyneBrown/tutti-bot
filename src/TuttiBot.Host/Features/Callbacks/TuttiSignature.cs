using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace TuttiBot.Host.Features.Callbacks;

/// <summary>Checks <c>Tutti-Signature: t=&lt;unix seconds&gt;,v1=&lt;hex&gt;</c> over <c>t.body</c>, in constant time.</summary>
public static class TuttiSignature
{
    private const long MostSeconds = 300;

    public static bool Fits(string? header, ReadOnlySpan<byte> body, string secret, DateTimeOffset now)
    {
        var parts = (header ?? "").Split(',').Select(part => part.Split('=', 2)).Where(part => part.Length == 2).ToList();
        var time = parts.Find(part => part[0] == "t")?[1];
        var signature = parts.Find(part => part[0] == "v1")?[1];
        if (signature is null || !long.TryParse(time, NumberStyles.None, CultureInfo.InvariantCulture, out var at)
            || at < now.ToUnixTimeSeconds() - MostSeconds || at > now.ToUnixTimeSeconds() + MostSeconds)
        {
            return false;
        }

        byte[] signed = [.. Encoding.UTF8.GetBytes($"{time}."), .. body];
        var expected = Convert.ToHexStringLower(HMACSHA256.HashData(Encoding.UTF8.GetBytes(secret), signed));
        return CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(expected), Encoding.UTF8.GetBytes(signature));
    }
}
