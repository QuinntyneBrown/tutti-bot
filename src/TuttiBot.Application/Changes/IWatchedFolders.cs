namespace TuttiBot.Application.Changes;

/// <summary>The folders the owner lets a bot take files from.</summary>
public interface IWatchedFolders
{
    IReadOnlyList<string> Of(Guid botId);

    /// <summary>
    /// The real path of a file that lies in one of the bot's folders, with every link followed, or null when it is
    /// elsewhere or missing.
    /// </summary>
    string? Resolve(Guid botId, string path);
}
