using Microsoft.Extensions.Logging;
using TuttiBot.Domain.Bots;
using TuttiBot.Domain.Wake;

namespace TuttiBot.Application.Changes;

/// <summary>Reports each new file in a watched folder once, when two looks a second apart are the same (L2-005).</summary>
public sealed partial class NewFileCheck(IWatchedFolders folders, ISeenFileStore seen, TimeProvider clock, ILogger<NewFileCheck> logger) : ICheck
{
    public const string CheckName = "new-file";

    /// <summary>The files named of one run; the rest are counted.</summary>
    public const int MostNamed = 20;

    // Real time and not the clock's: it is the disk that is waited for.
    private static readonly TimeSpan BetweenLooks = TimeSpan.FromSeconds(1);

    public string Name => CheckName;

    public async Task<CheckResult?> RunAsync(Bot bot, string? marker, CancellationToken cancellation)
    {
        var first = New(bot);
        if (first.Count == 0)
        {
            return null;
        }

        await Task.Delay(BetweenLooks, cancellation);
        var settled = first.Intersect(New(bot)).ToList();
        if (settled.Count == 0)
        {
            return null;
        }

        foreach (var link in settled.Where(file => file.LeadsOutside))
        {
            LogOutside(logger, link.Path, bot.Id);
        }

        var files = settled.Where(file => !file.LeadsOutside).ToList();
        var changes = files.Take(MostNamed)
            .Select(file => new DetectedChange("A new file is in a folder you watch.", file.Path, "file name")).ToList();
        if (files.Count > MostNamed)
        {
            changes.Add(new($"{files.Count - MostNamed} more new files are in the folders you watch."));
        }

        return new(changes, $"{clock.GetUtcNow():O}") { SeenFiles = settled };
    }

    private List<FoundFile> New(Bot bot)
    {
        var known = seen.Paths(bot.Id);
        return [.. folders.Of(bot.Id).SelectMany(folders.Files).DistinctBy(file => file.Path).Where(file => !known.Contains(file.Path))];
    }

    [LoggerMessage(1, LogLevel.Warning, "Ignored {Link}, which leads outside the folder that bot {BotId} watches")]
    private static partial void LogOutside(ILogger logger, string link, Guid botId);
}
