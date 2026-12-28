using TuttiBot.Application.Bots;
using TuttiBot.Application.Changes;
using TuttiBot.Application.Engine;
using TuttiBot.Domain.Bots;
using TuttiBot.Domain.Wake;

namespace TuttiBot.Host.Background;

/// <summary>Runs a check as soon as something signals it (L2-006). The heartbeat finds what a stop or a pause misses.</summary>
public sealed partial class CheckSignalService(
    CheckSignals signals, CheckRunner checks, AgentStateMonitor agent, IBotStore bots, ILogger<CheckSignalService> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            await foreach (var (botId, check) in signals.ReadAllAsync(stoppingToken))
            {
                try
                {
                    if (agent.Pause is null && bots.Find(botId) is { Status: BotStatus.Active } bot)
                    {
                        await checks.RunAsync(bot, WakeOrigin.Event, stoppingToken, check);
                    }
                }
                catch (Exception failure) when (failure is not OperationCanceledException)
                {
                    LogFailed(logger, failure, check, botId);
                }
            }
        }
        catch (OperationCanceledException)
        {
            // Stopping.
        }
    }

    [LoggerMessage(1, LogLevel.Error, "The signalled check {Check} failed for bot {BotId}")]
    private static partial void LogFailed(ILogger logger, Exception failure, string check, Guid botId);
}
