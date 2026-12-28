using TuttiBot.Application.Changes;
using TuttiBot.Application.Engine;
using TuttiBot.Application.Wake;
using TuttiBot.Domain.Wake;

namespace TuttiBot.Host.Background;

/// <summary>Releases wake-ups held at a daily limit once their day has passed, also if it passed while off, and
/// those held for the agent once it works again.</summary>
public sealed class HeldReleaserService(
    IWakeStore wakes, WakeQueue queue, AgentStateMonitor agent, ChangeFeed changes, TimeProvider clock, HostSettings options,
    ILogger<HeldReleaserService> logger)
    : RepeatingService(logger)
{
    protected override Task RunOnceAsync(CancellationToken stopping)
    {
        var today = DateOnly.FromDateTime(clock.GetLocalNow().DateTime);
        foreach (var held in wakes.Held(HeldReason.DailyLimit).Where(wake => wake.HeldOn < today))
        {
            Release(held);
        }

        if (agent.Changed())
        {
            changes.Publish("health");
        }

        if (agent.Pause is null)
        {
            foreach (var held in wakes.Held(HeldReason.AgentPaused))
            {
                Release(held);
            }
        }

        return Task.CompletedTask;
    }

    private void Release(WakeUp held)
    {
        wakes.SetState(held.Id, WakeState.Pending);
        queue.Enqueue(held);
    }

    protected override Task PauseAsync(CancellationToken stopping) => Task.Delay(options.PollInterval, stopping);
}
