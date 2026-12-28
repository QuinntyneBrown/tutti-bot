namespace TuttiBot.Application.Changes;

/// <summary>The folders the owner lets a bot take files from.</summary>
public interface IWatchedFolders
{
    IReadOnlyList<string> Of(Guid botId);

    /// <summary>Keeps these folders for the bot and no others.</summary>
    void Replace(Guid botId, IReadOnlyList<string> paths);

    /// <summary>The real path of a folder, with every link followed, or null when none is there.</summary>
    string? RealFolder(string path);

    /// <summary>Is this real path in the folder with the host's own data, or does it hold that folder?</summary>
    bool TouchesData(string realFolder);

    /// <summary>
    /// The real path of a file that lies in one of the bot's folders, with every link followed, or null when it is
    /// elsewhere or missing.
    /// </summary>
    string? Resolve(Guid botId, string path);
}
