using Microsoft.Extensions.Logging;
using TuttiBot.Application.Recovery;
using TuttiBot.Application.Wake;
using TuttiBot.Domain.Bots;
using TuttiBot.Domain.Wake;

namespace TuttiBot.Application.Changes;

/// <summary>Runs a bot's checks and raises one wake-up that lists everything they found (L2-004).</summary>
public sealed partial class CheckRunner(
    IEnumerable<ICheck> checks,
    ICheckMarkerStore markers,
    WakeQueue queue,
    ICrashPoint crash,
    TimeProvider clock,
    ILogger<CheckRunner> logger)
{
    // Two runs side by side would compare with the same marker and report a change twice.
    private readonly SemaphoreSlim one = new(1, 1);

    /// <summary>Runs the checks of a heartbeat, or only the one named.</summary>
    public async Task RunAsync(Bot bot, WakeOrigin origin, CancellationToken cancellation, string? only = null)
    {
        await one.WaitAsync(cancellation);
        try
        {
            var changes = new List<DetectedChange>();
            var moved = new Dictionary<string, string>();
            var nextChecks = new Dictionary<Guid, DateTimeOffset>();
            foreach (var check in checks.Where(check => only is null ? check.OnHeartbeat : check.Name == only))
            {
                try
                {
                    if (await check.RunAsync(bot, markers.Find(bot.Id, check.Name), cancellation) is { } found)
                    {
                        changes.AddRange(found.Changes);
                        moved[check.Name] = found.Marker;
                        foreach (var (item, next) in found.NextChecks)
                        {
                            nextChecks[item] = next;
                        }
                    }
                }
                catch (Exception failure) when (failure is not OperationCanceledException || !cancellation.IsCancellationRequested)
                {
                    LogFailed(logger, failure, check.Name, bot.Id);
                }
            }

            if (moved.Count > 0)
            {
                Save(bot, origin, changes, moved, nextChecks);
            }
        }
        finally
        {
            one.Release();
        }
    }

    private void Save(
        Bot bot, WakeOrigin origin, List<DetectedChange> changes, Dictionary<string, string> moved, Dictionary<Guid, DateTimeOffset> nextChecks)
    {
        var id = Guid.NewGuid();
        var wakeUp = changes.Count == 0
            ? null
            : new WakeUp(id, bot.Id, origin, WakeState.Pending, $"changes:{id:N}", clock.GetUtcNow()) { Changes = changes };
        crash.Reach(CrashPoints.BeforeChangesSaved);
        markers.Save(bot.Id, wakeUp, moved, nextChecks);
        crash.Reach(CrashPoints.AfterChangesSaved);
        if (wakeUp is not null)
        {
            queue.Enqueue(wakeUp);
        }
    }

    [LoggerMessage(1, LogLevel.Error, "The check {Check} failed for bot {BotId}; its marker stays")]
    private static partial void LogFailed(ILogger logger, Exception failure, string check, Guid botId);
}
