using TuttiBot.Application.Bots;
using TuttiBot.Application.Changes;
using TuttiBot.Application.Engine;
using TuttiBot.Application.Research;
using TuttiBot.Domain.Bots;
using TuttiBot.Domain.Wake;

namespace TuttiBot.Host.Background;

/// <summary>Looks for due research times more often than the heartbeat does, and at once after a start (L2-061).</summary>
public sealed class ResearchScheduler(IBotStore bots, CheckRunner checks, AgentStateMonitor agent, TimeProvider clock, ILogger<ResearchScheduler> logger)
    : RepeatingService(logger)
{
    protected override async Task RunOnceAsync(CancellationToken stopping)
    {
        if (agent.Pause is not null)
        {
            return; // A time that passes meanwhile runs once afterwards.
        }

        foreach (var bot in bots.List().Where(bot => bot.Status == BotStatus.Active))
        {
            await checks.RunAsync(bot, WakeOrigin.Research, stopping, ResearchTimeCheck.CheckName);
        }
    }

    protected override Task PauseAsync(CancellationToken stopping) => Task.Delay(TimeSpan.FromSeconds(15), clock, stopping);
}
