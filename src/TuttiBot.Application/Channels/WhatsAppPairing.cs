namespace TuttiBot.Application.Channels;

/// <summary>Links the sidecar to a WhatsApp account by a code that the owner scans (L2-046).</summary>
public sealed class WhatsAppPairing(IWhatsAppSidecar sidecar, WhatsAppState whatsApp, OwnerNumber owner)
{
    /// <summary>Unlinks what was linked and asks for a new code. The code arrives as an event.</summary>
    /// <exception cref="SidecarUnavailableException">Nothing is being paired.</exception>
    public async Task StartAsync(CancellationToken cancellation)
    {
        owner.Require();
        await sidecar.ReadyAsync(cancellation);
        await sidecar.UnpairAsync(cancellation);
        whatsApp.PairingBegins();
        try
        {
            await sidecar.PairAsync(cancellation);
        }
        catch
        {
            whatsApp.PairingStops();
            throw;
        }
    }

    public async Task CancelAsync(CancellationToken cancellation)
    {
        await sidecar.UnpairAsync(cancellation);
        whatsApp.PairingStops();
    }
}
