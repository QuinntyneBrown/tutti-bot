using TuttiBot.Application.Wake;

namespace TuttiBot.Host.Background;

/// <summary>One task for each bot: its wake-ups are handled one at a time, and bots run side by side.</summary>
public sealed partial class BotRunner(WakeQueue queue, WakeUpHandler handler, ILogger<BotRunner> logger) : BackgroundService
{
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
                    // The wake-up keeps its saved stage and is taken up again at the next start.
                    LogFailed(logger, failure, wakeUpId);
                }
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
