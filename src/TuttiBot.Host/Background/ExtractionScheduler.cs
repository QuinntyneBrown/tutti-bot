using TuttiBot.Application.Engine;
using TuttiBot.Application.Memory;

namespace TuttiBot.Host.Background;

/// <summary>Looks for conversations that went quiet and comparisons to ask again.</summary>
public sealed class ExtractionScheduler(
    ExtractionService extraction, ComparisonService comparison, AgentStateMonitor agent, TimeProvider clock, ILogger<ExtractionScheduler> logger)
    : RepeatingService(logger)
{
    protected override Task RunOnceAsync(CancellationToken stopping)
    {
        if (agent.Pause is null)
        {
            comparison.StartDue();
            extraction.StartDue();
        }

        return Task.CompletedTask;
    }

    protected override Task PauseAsync(CancellationToken stopping) => Task.Delay(TimeSpan.FromSeconds(30), clock, stopping);
}
