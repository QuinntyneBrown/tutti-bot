using System.Security.Cryptography;
using System.Text;

namespace TuttiBot.Infrastructure.Channels;

/// <summary>The secret and port of the sidecar that is running now. Both change with every start.</summary>
public sealed class SidecarSession
{
    private volatile string? secret;
    private volatile int port;

    public string? Secret => secret;

    public int Port => port;

    public string Begin()
    {
        port = 0;
        return secret = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
    }

    public void Listening(int on) => port = on;

    public void End()
    {
        secret = null;
        port = 0;
    }

    /// <summary>Compared in constant time.</summary>
    public bool Accepts(string? authorization) =>
        secret is { } current && authorization is not null && CryptographicOperations.FixedTimeEquals(
            SHA256.HashData(Encoding.UTF8.GetBytes(authorization)),
            SHA256.HashData(Encoding.UTF8.GetBytes($"Bearer {current}")));
}
