using TuttiBot.Application.Changes;

namespace TuttiBot.Infrastructure.Data;

public sealed class SqliteWatchedFolders(Database database) : IWatchedFolders
{
    public IReadOnlyList<string> Of(Guid botId) =>
        database.Query("SELECT path FROM watched_folders WHERE bot_id = $bot ORDER BY path", r => r.GetString(0), ("$bot", botId));

    public string? Resolve(Guid botId, string path) =>
        RealPath.Of(path) is { } real && File.Exists(real)
        && Of(botId).Select(RealPath.Of).Any(folder => folder is not null && RealPath.IsInside(folder, real))
            ? real
            : null;
}
