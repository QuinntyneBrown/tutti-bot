using TuttiBot.Application.Wake;
using TuttiBot.Domain.Wake;

namespace TuttiBot.Host.Background;

/// <summary>Releases wake-ups held at a daily limit once their day has passed, also if it passed while off.</summary>
public sealed class HeldReleaserService(
    IWakeStore wakes, WakeQueue queue, TimeProvider clock, HostSettings options, ILogger<HeldReleaserService> logger)
    : RepeatingService(logger)
{
    protected override Task RunOnceAsync(CancellationToken stopping)
    {
        var today = DateOnly.FromDateTime(clock.GetLocalNow().DateTime);
        foreach (var held in wakes.Held(HeldReason.DailyLimit).Where(wake => wake.HeldOn < today))
        {
            wakes.SetState(held.Id, WakeState.Pending);
            queue.Enqueue(held);
        }

        return Task.CompletedTask;
    }

    protected override Task PauseAsync(CancellationToken stopping) => Task.Delay(options.PollInterval, stopping);
}
