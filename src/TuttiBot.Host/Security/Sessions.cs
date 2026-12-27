using TuttiBot.Application.Security;

namespace TuttiBot.Host.Security;

/// <summary>Sessions end after 12 hours without use (ADR 0012).</summary>
public sealed class Sessions(ISessionStore store, TimeProvider clock)
{
    public const string Cookie = "tuttibot_session";
    public const string Header = "X-Tutti-Bot-Token";
    private static readonly TimeSpan Idle = TimeSpan.FromHours(12);

    public (string Id, string Token) Start()
    {
        var id = Hashes.NewSecret();
        var token = Hashes.NewSecret();
        store.Add(new Session(Hashes.Of(id), Hashes.Of(token), clock.GetUtcNow()));
        return (id, token);
    }

    public bool Accepts(string? id, string? token)
    {
        if (id is null || token is null || store.Find(Hashes.Of(id)) is not { } session)
        {
            return false;
        }

        var now = clock.GetUtcNow();
        if (now - session.LastUsedAt > Idle)
        {
            store.Remove(session.IdHash);
            return false;
        }

        if (!Hashes.Match(session.TokenHash, Hashes.Of(token)))
        {
            return false;
        }

        if (now - session.LastUsedAt > TimeSpan.FromMinutes(1))
        {
            store.Touch(session.IdHash, now);
        }

        return true;
    }
}
