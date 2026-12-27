using System.Collections.Concurrent;

namespace TuttiBot.Host.Security;

/// <summary>Single-use addresses, valid for 60 s, that start a session. Only their hashes are kept.</summary>
public sealed class SignInLinks(HostAddress address, TimeProvider clock)
{
    public static readonly TimeSpan Lifetime = TimeSpan.FromSeconds(60);
    private readonly ConcurrentDictionary<string, DateTimeOffset> codes = new();

    public string Create()
    {
        var code = Hashes.NewSecret();
        codes[Hashes.Of(code)] = clock.GetUtcNow() + Lifetime;
        return $"{address.Url}/api/auth/link?code={code}";
    }

    public bool Redeem(string code) => codes.TryRemove(Hashes.Of(code), out var until) && clock.GetUtcNow() < until;
}
