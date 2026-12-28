using TuttiBot.Application.Actions;

namespace TuttiBot.Application.Channels;

public sealed class WhatsAppChannel(IWhatsAppSidecar sidecar, OwnerNumber owner, WhatsAppDecisions decisions) : IDeliveryChannel
{
    public NoticeChannel Channel => NoticeChannel.WhatsApp;

    public async Task<DeliveryState> SendAsync(Delivery delivery, CancellationToken cancellation)
    {
        if (owner.Value is not { } to)
        {
            return DeliveryState.Failed;
        }

        try
        {
            await sidecar.SendAsync(delivery.Id.ToString("N"), delivery.OutgoingId, to, $"{delivery.BotName}: {Words(delivery)}", cancellation);
            return DeliveryState.Sent;
        }
        catch (SidecarUnavailableException failure)
        {
            return failure.Unclear ? DeliveryState.Unclear : DeliveryState.Failed;
        }
    }

    private string Words(Delivery delivery) => delivery.Text
        ?? decisions.Offer(delivery)
        ?? $"An approval is waiting: “{ActionTitle.Of(delivery.Request!.Kind, delivery.Request.Values)}”. Decide in the Tutti Bot app on your computer.";
}
