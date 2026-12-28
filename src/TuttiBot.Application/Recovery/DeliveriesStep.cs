using TuttiBot.Application.Channels;

namespace TuttiBot.Application.Recovery;

/// <summary>What a stop cut off while it was sent may have gone out, so it is not sent again (L2-045).</summary>
public sealed class DeliveriesStep(IDeliveryStore deliveries) : IRecoveryStep
{
    public int Order => 10;

    public void Run() => deliveries.EndSendingAsUnclear();
}
