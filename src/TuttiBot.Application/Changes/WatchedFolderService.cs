using TuttiBot.Application.Bots;
using TuttiBot.Domain;

namespace TuttiBot.Application.Changes;

/// <summary>What the owner does to the folders that a bot watches.</summary>
public sealed class WatchedFolderService(IWatchedFolders folders, IBotStore bots, ChangeFeed changes)
{
    public const int MostPerBot = 20;

    /// <summary>The path as it is kept, if a bot may watch it.</summary>
    /// <exception cref="DomainException">Says what is wrong with the path.</exception>
    public string Check(string? path)
    {
        var typed = (path ?? "").Trim();
        if (!Path.IsPathFullyQualified(typed))
        {
            throw Refused("Enter the full path of a folder.");
        }

        if (folders.RealFolder(typed) is not { } real)
        {
            throw Refused("No folder is at this path. Check the spelling.");
        }

        if (folders.TouchesData(real))
        {
            throw Refused("Tutti Bot keeps its own data here. Choose another folder.");
        }

        // The owner sees and chooses the folder itself, never a link whose end can be moved later.
        return string.Equals(real, Path.TrimEndingDirectorySeparator(typed), StringComparison.OrdinalIgnoreCase)
            ? real
            : throw Refused($"This path is a link. Enter where it leads: {real}");
    }

    /// <summary>Keeps these folders and no others. One that is watched already stays, also while it is missing.</summary>
    /// <returns>False when there is no such bot.</returns>
    /// <exception cref="DomainException">Says what is wrong with a path, and nothing is changed.</exception>
    public bool Replace(Guid botId, IReadOnlyList<string> paths)
    {
        if (bots.Find(botId) is null)
        {
            return false;
        }

        var watched = folders.Of(botId);
        var kept = paths.Select(path => watched.Contains(path) ? path : Check(path)).Distinct().ToList();
        if (kept.Count > MostPerBot)
        {
            throw Refused($"A bot can watch {MostPerBot} folders. Remove one first.");
        }

        folders.Replace(botId, kept);
        changes.Publish("bots", botId);
        return true;
    }

    private static DomainException Refused(string why) => new("path", why);
}
