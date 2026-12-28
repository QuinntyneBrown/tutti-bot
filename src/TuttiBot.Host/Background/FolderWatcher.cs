using System.Collections.Concurrent;
using TuttiBot.Application.Bots;
using TuttiBot.Application.Changes;
using TuttiBot.Domain.Bots;

namespace TuttiBot.Host.Background;

/// <summary>
/// Has a bot's folders checked as soon as something in them has been quiet for a moment (L2-006). What it misses,
/// such as files added while the host is off, the heartbeat finds.
/// </summary>
public sealed partial class FolderWatcher(IBotStore bots, IWatchedFolders folders, CheckSignals signals, ILogger<FolderWatcher> logger)
    : RepeatingService(logger)
{
    private static readonly TimeSpan Tick = TimeSpan.FromMilliseconds(100);
    private static readonly TimeSpan Quiet = TimeSpan.FromMilliseconds(200);
    private const int TicksPerRead = 10;

    private readonly Dictionary<(Guid Bot, string Folder), FileSystemWatcher> watchers = [];
    private readonly ConcurrentDictionary<Guid, long> touched = new();
    private readonly HashSet<string> unwatched = [];
    private int ticks;

    public override void Dispose()
    {
        foreach (var watcher in watchers.Values)
        {
            watcher.Dispose();
        }

        base.Dispose();
    }

    protected override Task RunOnceAsync(CancellationToken stopping)
    {
        if (ticks++ % TicksPerRead == 0)
        {
            Follow();
        }

        foreach (var (bot, at) in touched)
        {
            if (TimeProvider.System.GetElapsedTime(at) >= Quiet && touched.TryRemove(new(bot, at)))
            {
                signals.Raise(bot, NewFileCheck.CheckName);
            }
        }

        return Task.CompletedTask;
    }

    protected override Task PauseAsync(CancellationToken stopping) => Task.Delay(Tick, stopping);

    /// <summary>Watches the folders of the active bots as they are now.</summary>
    private void Follow()
    {
        var wanted = bots.List().Where(bot => bot.Status == BotStatus.Active)
            .SelectMany(bot => folders.Of(bot.Id).Select(folder => (bot.Id, folder))).Where(watch => Directory.Exists(watch.folder)).ToHashSet();
        foreach (var watch in watchers.Keys.Except(wanted).ToList())
        {
            Drop(watch);
        }

        foreach (var watch in wanted.Except(watchers.Keys).ToList())
        {
            Watch(watch);
        }
    }

    private void Watch((Guid Bot, string Folder) watch)
    {
        FileSystemWatcher? watcher = null;
        try
        {
            watcher = new FileSystemWatcher(watch.Folder) { IncludeSubdirectories = true };
            watcher.Created += (_, _) => Touch(watch.Bot);
            watcher.Changed += (_, _) => Touch(watch.Bot);
            watcher.Renamed += (_, _) => Touch(watch.Bot);
            // Events were lost, so the whole folder is looked at.
            watcher.Error += (_, _) => Touch(watch.Bot);
            watcher.EnableRaisingEvents = true;
            watchers[watch] = watcher;
            unwatched.Remove(watch.Folder);
            Touch(watch.Bot);
        }
        catch (Exception failure) when (failure is IOException or ArgumentException or UnauthorizedAccessException)
        {
            watcher?.Dispose();
            if (unwatched.Add(watch.Folder))
            {
                LogUnwatched(logger, failure, watch.Folder);
            }
        }
    }

    private void Touch(Guid bot) => touched[bot] = TimeProvider.System.GetTimestamp();

    private void Drop((Guid Bot, string Folder) watch)
    {
        watchers[watch].Dispose();
        watchers.Remove(watch);
    }

    [LoggerMessage(1, LogLevel.Warning, "The folder {Folder} is only looked at with each heartbeat, because it cannot be watched")]
    private static partial void LogUnwatched(ILogger logger, Exception failure, string folder);
}
