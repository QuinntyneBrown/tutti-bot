namespace TuttiBot.Application.Channels;

/// <summary>Stands until messages are routed to bots, so that none is accepted and lost.</summary>
public sealed class NoInboundWhatsApp : IInboundWhatsApp
{
    public bool TryAccept(SidecarEvent message) => false;
}
