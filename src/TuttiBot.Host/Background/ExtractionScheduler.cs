using TuttiBot.Application.Memory;

namespace TuttiBot.Host.Background;

/// <summary>Looks for conversations that went quiet.</summary>
public sealed class ExtractionScheduler(ExtractionService extraction, TimeProvider clock, ILogger<ExtractionScheduler> logger)
    : RepeatingService(logger)
{
    protected override Task RunOnceAsync(CancellationToken stopping)
    {
        extraction.StartDue();
        return Task.CompletedTask;
    }

    protected override Task PauseAsync(CancellationToken stopping) => Task.Delay(TimeSpan.FromSeconds(30), clock, stopping);
}
