using Microsoft.Extensions.Logging;

namespace TuttiBot.Application.Recovery;

/// <summary>Takes up what a stop left. Needs no other program, so the UI works whatever Tutti does.</summary>
public sealed partial class RecoveryService(IEnumerable<IRecoveryStep> steps, ILogger<RecoveryService> logger)
{
    public void Run()
    {
        foreach (var step in steps.OrderBy(step => step.Order))
        {
            try
            {
                step.Run();
            }
            catch (Exception failure)
            {
                LogFailed(logger, failure, step.GetType().Name);
            }
        }
    }

    [LoggerMessage(1, LogLevel.Error, "{Step} failed at the start; the other steps still run")]
    private static partial void LogFailed(ILogger logger, Exception failure, string step);
}
