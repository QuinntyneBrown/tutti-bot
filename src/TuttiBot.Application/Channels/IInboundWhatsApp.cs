namespace TuttiBot.Application.Channels;

/// <summary>Takes a message from WhatsApp.</summary>
public interface IInboundWhatsApp
{
    /// <summary>False when it cannot be taken yet; the sidecar then keeps it and tries again.</summary>
    bool TryAccept(SidecarEvent message);
}
