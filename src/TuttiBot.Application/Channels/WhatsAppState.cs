using TuttiBot.Application.Changes;
using TuttiBot.Application.Settings;

namespace TuttiBot.Application.Channels;

/// <summary>What the sidecar last said of the WhatsApp connection, and whether an account is linked.</summary>
public sealed class WhatsAppState(ChangeFeed changes, ISettingStore settings, TimeProvider clock)
{
    private readonly Lock turn = new();
    private volatile string state = "notRunning";
    private volatile string? ended;
    private SidecarEvent? code;

    public string State => state;

    private DateTimeOffset? disconnectedAt;

    public DateTimeOffset? DisconnectedAt
    {
        get
        {
            lock (turn)
            {
                return disconnectedAt;
            }
        }
    }

    /// <summary>The pairing code to show, while one is offered.</summary>
    public SidecarEvent? PairingCode => Volatile.Read(ref code);

    /// <summary>How pairing ended without a link: "expired" after a code was shown, "unreachable" before one.</summary>
    public string? Ended => ended;

    /// <summary>An account was linked and has not been unlinked since, also before a restart.</summary>
    public bool Linked => settings.Get(SettingKeys.WhatsAppLinked) == "1";

    /// <summary>When the stopped sidecar is started again; null while it runs or is not expected to.</summary>
    public DateTimeOffset? RestartsAt { get; private set; }

    public void Is(string next)
    {
        lock (turn)
        {
            // Unlinking the old account may be reported after pairing the next one began.
            if (next == "loggedOut" && state == "pairing" && code is null)
            {
                return;
            }

            if (next == "disconnected" && state == "pairing")
            {
                ended = code is null ? "unreachable" : "expired";
            }

            if (next is "connected" or "loggedOut")
            {
                Link(next == "connected");
            }

            if (next is "disconnected" or "notRunning" && Linked)
            {
                disconnectedAt ??= clock.GetUtcNow();
            }
            else
            {
                disconnectedAt = null;
            }

            state = next;
            if (next != "pairing")
            {
                Volatile.Write(ref code, null);
            }
        }

        changes.Publish("health");
    }

    public void Offer(SidecarEvent pairing)
    {
        lock (turn)
        {
            // A code may arrive after the owner has cancelled.
            if (state != "pairing")
            {
                return;
            }

            Volatile.Write(ref code, pairing);
        }

        changes.Publish("health");
    }

    /// <summary>The old account is unlinked and a new code is on its way.</summary>
    public void PairingBegins()
    {
        lock (turn)
        {
            Link(false);
            disconnectedAt = null;
            (state, ended) = ("pairing", null);
            Volatile.Write(ref code, null);
        }

        changes.Publish("health");
    }

    /// <summary>The owner stopped it, or the sidecar refused.</summary>
    public void PairingStops()
    {
        lock (turn)
        {
            ended = null;
            if (state == "pairing")
            {
                state = "loggedOut";
                Volatile.Write(ref code, null);
            }
        }

        changes.Publish("health");
    }

    public void WillRestart(DateTimeOffset? at)
    {
        RestartsAt = at;
        changes.Publish("health");
    }

    private void Link(bool linked)
    {
        if (linked != Linked)
        {
            settings.Set(SettingKeys.WhatsAppLinked, linked ? "1" : "0");
        }
    }
}
