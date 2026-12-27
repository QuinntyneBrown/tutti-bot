using TuttiBot.Application.Engine;

namespace TuttiBot.Host.Background;

public sealed class EngineFollowerService(EngineFollower follower, HostSettings options, ILogger<EngineFollowerService> logger)
    : RepeatingService(logger)
{
    protected override Task RunOnceAsync(CancellationToken stopping) => follower.FollowAsync(stopping);

    protected override Task PauseAsync(CancellationToken stopping) => Task.Delay(options.PollInterval, stopping);
}
