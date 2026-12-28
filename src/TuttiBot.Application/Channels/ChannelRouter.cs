using Microsoft.Extensions.Logging;
using TuttiBot.Application.Changes;
using TuttiBot.Application.Recovery;

namespace TuttiBot.Application.Channels;

/// <summary>Sends each saved delivery on its channel, once (L2-045). This app shows everything without it.</summary>
public sealed partial class ChannelRouter(
    IDeliveryStore deliveries, IEnumerable<IDeliveryChannel> channels, ChangeFeed changes, ICrashPoint crash, ILogger<ChannelRouter> logger)
{
    public async Task DeliverAsync(CancellationToken cancellation)
    {
        foreach (var delivery in deliveries.Pending())
        {
            crash.Reach(CrashPoints.BeforeNotice);
            if (!deliveries.Claim(delivery))
            {
                continue;
            }

            crash.Reach(CrashPoints.DuringNotice);
            var state = await SendAsync(delivery, cancellation);
            crash.Reach(CrashPoints.AfterNotice);
            deliveries.End(delivery.Id, state);
            changes.Publish("messages");
        }
    }

    private async Task<DeliveryState> SendAsync(Delivery delivery, CancellationToken cancellation)
    {
        try
        {
            return await channels.Single(channel => channel.Channel == delivery.Channel).SendAsync(delivery, cancellation);
        }
        catch (Exception failure) when (!cancellation.IsCancellationRequested)
        {
            LogFailed(logger, failure, delivery.Channel);
            return DeliveryState.Unclear;
        }
    }

    [LoggerMessage(1, LogLevel.Error, "A delivery by {Channel} failed, and it is not known if it went out")]
    private static partial void LogFailed(ILogger logger, Exception failure, NoticeChannel channel);
}
