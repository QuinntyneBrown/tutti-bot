using System.Collections.Concurrent;
using TuttiBot.Application.Wake;

namespace TuttiBot.Host.Background;

/// <summary>One task for each bot: its wake-ups are handled one at a time, and bots run side by side.</summary>
public sealed partial class BotRunner(
    WakeQueue queue, WakeUpHandler handler, IWakeStore wakes, TimeProvider clock, ILogger<BotRunner> logger) : BackgroundService
{
    private const int MostTries = 3;
    private readonly ConcurrentDictionary<Guid, int> failures = new();

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var runners = new List<Task>();
        try
        {
            await foreach (var botId in queue.NewBots.ReadAllAsync(stoppingToken))
            {
                runners.Add(Task.Run(() => RunAsync(botId, stoppingToken), stoppingToken));
            }
        }
        catch (OperationCanceledException)
        {
            // Stopping.
        }

        await Task.WhenAll(runners);
    }

    private async Task RunAsync(Guid botId, CancellationToken stopping)
    {
        try
        {
            await foreach (var wakeUpId in queue.For(botId).ReadAllAsync(stopping))
            {
                try
                {
                    await handler.HandleAsync(wakeUpId, stopping);
                }
                catch (Exception failure) when (failure is not OperationCanceledException)
                {
                    // The wake-up keeps its saved stage; the others go on.
                    LogFailed(logger, failure, wakeUpId);
                    _ = TryAgainAsync(wakeUpId, stopping);
                }
            }
        }
        catch (OperationCanceledException)
        {
            // Stopping.
        }
    }

    /// <summary>Queues it again after a while, a few times; after that it waits for the next start.</summary>
    private async Task TryAgainAsync(Guid wakeUpId, CancellationToken stopping)
    {
        if (failures.AddOrUpdate(wakeUpId, 1, (_, times) => times + 1) > MostTries)
        {
            return;
        }

        try
        {
            await Task.Delay(TimeSpan.FromMinutes(1), clock, stopping);
            if (wakes.Find(wakeUpId) is { } wakeUp)
            {
                queue.Enqueue(wakeUp);
            }
        }
        catch (OperationCanceledException)
        {
            // Stopping.
        }
    }

    [LoggerMessage(1, LogLevel.Error, "Wake-up {WakeUpId} could not be handled")]
    private static partial void LogFailed(ILogger logger, Exception failure, Guid wakeUpId);
}
