using TuttiBot.Application.Channels;

namespace TuttiBot.Host.Background;

public sealed class DeliveryService(ChannelRouter router, SystemNotices system, HostSettings options, ILogger<DeliveryService> logger)
    : RepeatingService(logger)
{
    protected override Task RunOnceAsync(CancellationToken stopping) 
    {
        system.Run();
        return router.DeliverAsync(stopping);
    }

    protected override Task PauseAsync(CancellationToken stopping) => Task.Delay(options.PollInterval, stopping);
}
