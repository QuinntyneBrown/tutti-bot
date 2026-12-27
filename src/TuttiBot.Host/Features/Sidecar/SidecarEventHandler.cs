using TuttiBot.Application.Channels;

namespace TuttiBot.Host.Features.Sidecar;

public sealed class SidecarEventHandler(WhatsAppState whatsApp, IInboundWhatsApp inbound)
{
    public IResult Handle(SidecarEvent sent)
    {
        switch (sent.Type)
        {
            case "message" when sent is { Id: not null, From: not null, Chat: not null, Text: not null }:
                return inbound.TryAccept(sent) ? Results.Accepted() : Results.StatusCode(StatusCodes.Status503ServiceUnavailable);
            case "status" when sent.State is "pairing" or "connected" or "disconnected" or "loggedOut":
                whatsApp.Is(sent.State);
                return Results.Accepted();
            case "qr" when sent is { Code: not null, ExpiresAt: not null }:
                whatsApp.Offer(sent);
                return Results.Accepted();
            default:
                return Results.BadRequest();
        }
    }
}
