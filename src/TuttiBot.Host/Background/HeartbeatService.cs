using TuttiBot.Application.Bots;
using TuttiBot.Application.Changes;
using TuttiBot.Application.Engine;
using TuttiBot.Domain.Bots;
using TuttiBot.Domain.Wake;

namespace TuttiBot.Host.Background;

/// <summary>
/// Runs each active bot's checks at its heartbeat interval. After a start they run at once, to find what changed
/// while the host was off.
/// </summary>
public sealed class HeartbeatService(
    IBotStore bots, CheckRunner checks, AgentStateMonitor agent, TimeProvider clock, HostSettings options, ILogger<HeartbeatService> logger)
    : RepeatingService(logger)
{
    private Dictionary<Guid, DateTimeOffset>? lastRuns;

    protected override async Task RunOnceAsync(CancellationToken stopping)
    {
        var active = bots.List().Where(bot => bot.Status == BotStatus.Active).ToList();
        var before = lastRuns;
        lastRuns = active.ToDictionary(
            bot => bot.Id,
            bot => before is null ? DateTimeOffset.MinValue : before.GetValueOrDefault(bot.Id, clock.GetUtcNow()));
        if (agent.Pause is not null)
        {
            // The markers stay, so the first run afterwards finds all that changed and raises one wake-up.
            return;
        }

        foreach (var bot in active)
        {
            var now = clock.GetUtcNow();
            if (now - lastRuns[bot.Id] >= TimeSpan.FromMinutes(bot.Limits.HeartbeatMinutes))
            {
                lastRuns[bot.Id] = now;
                await checks.RunAsync(bot, WakeOrigin.Timer, stopping);
            }
        }
    }

    protected override Task PauseAsync(CancellationToken stopping) => Task.Delay(options.PollInterval, stopping);
}
