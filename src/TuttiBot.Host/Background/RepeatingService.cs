namespace TuttiBot.Host.Background;

/// <summary>Does one thing again and again. A failure is logged and the next round runs.</summary>
public abstract partial class RepeatingService(ILogger logger) : BackgroundService
{
    protected abstract Task RunOnceAsync(CancellationToken stopping);

    protected abstract Task PauseAsync(CancellationToken stopping);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await Task.Yield();
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await RunOnceAsync(stoppingToken);
                await PauseAsync(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                return;
            }
            catch (Exception failure)
            {
                LogFailed(logger, failure, GetType().Name);
                await Task.Delay(TimeSpan.FromSeconds(1), stoppingToken);
            }
        }
    }

    [LoggerMessage(1, LogLevel.Error, "{Service} failed and will run again")]
    private static partial void LogFailed(ILogger logger, Exception failure, string service);
}
