using TuttiBot.Application.Engine;

namespace TuttiBot.Host.Background;

public sealed class EngineFollowerService(
    EngineFollower follower, RequestSignals signals, HostSettings options, ILogger<EngineFollowerService> logger)
    : RepeatingService(logger)
{
    protected override Task RunOnceAsync(CancellationToken stopping) => follower.FollowAsync(stopping);

    protected override Task PauseAsync(CancellationToken stopping) => 
        signals.WaitForFollowAsync(options.PollInterval, stopping);

    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        await base.StopAsync(cancellationToken);
        await follower.CloseAsync();
    }
}
