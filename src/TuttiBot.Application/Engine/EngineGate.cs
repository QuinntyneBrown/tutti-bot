using TuttiBot.Application.Settings;

namespace TuttiBot.Application.Engine;

/// <summary>
/// Whether Tutti may be called at all (L2-027). A rejected token closes it until the owner enters one that works,
/// also after a restart, and a <c>Retry-After</c> closes it for that long.
/// </summary>
public sealed class EngineGate(ISettingStore settings, TimeProvider clock)
{
    private readonly Lock one = new();
    private bool? rejected;
    private DateTimeOffset waitUntil;

    public bool TokenRejected
    {
        get
        {
            lock (one)
            {
                return rejected ??= settings.Get(SettingKeys.EngineTokenRejected) == "1";
            }
        }
    }

    public bool Closed => TokenRejected || clock.GetUtcNow() < waitUntil;

    /// <summary>Rises with each accepted token, so that a late refusal of the old one closes nothing.</summary>
    public int Token { get; private set; }

    /// <exception cref="EngineUnavailableException">Tutti may not be called now.</exception>
    public void Check()
    {
        if (TokenRejected)
        {
            throw new EngineUnavailableException("Tutti refused the token.", EngineState.TokenRejected);
        }

        if (waitUntil - clock.GetUtcNow() is { Ticks: > 0 } wait)
        {
            throw new EngineUnavailableException("Tutti asked to wait.", retryAfter: wait);
        }
    }

    public void Learn(EngineUnavailableException failure, int token)
    {
        lock (one)
        {
            if (failure.State == EngineState.TokenRejected && token == Token)
            {
                Save(true);
            }
            else if (failure.RetryAfter is { } wait && clock.GetUtcNow() + wait is var until && until > waitUntil)
            {
                waitUntil = until;
            }
        }
    }

    /// <summary>Tutti accepted a token.</summary>
    public void Open()
    {
        lock (one)
        {
            Token++;
            waitUntil = default;
            Save(false);
        }
    }

    private void Save(bool value)
    {
        rejected = value;
        settings.Set(SettingKeys.EngineTokenRejected, value ? "1" : "0");
    }
}
