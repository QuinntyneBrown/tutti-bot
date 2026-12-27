using TuttiBot.Application.Changes;

namespace TuttiBot.Application.Channels;

/// <summary>What the sidecar last said of the WhatsApp connection. It lasts as long as the process.</summary>
public sealed class WhatsAppState(ChangeFeed changes)
{
    private volatile string state = "notRunning";
    private SidecarEvent? code;

    public string State => state;

    /// <summary>The pairing code to show, while one is offered.</summary>
    public SidecarEvent? PairingCode => Volatile.Read(ref code);

    public void Is(string next)
    {
        state = next;
        if (next != "pairing")
        {
            Volatile.Write(ref code, null);
        }

        changes.Publish("health");
    }

    public void Offer(SidecarEvent pairing)
    {
        Volatile.Write(ref code, pairing);
        changes.Publish("health");
    }
}
